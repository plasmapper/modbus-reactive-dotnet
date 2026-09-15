using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using System.Threading.Tasks;
using PL.Reactive;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a parameter bound to a single or multiple coils.
    /// </summary>
    /// <typeparam name="T">The type of the parameter value.</typeparam>
    public class CoilParameter<T> : IParameter<T>, IAsyncParameter<T>, IDisposable
    {
        private readonly IClient _client;
        private readonly ushort _address;
        private readonly ushort _count;
        private readonly Converter<List<bool>, T> _memoryToParameterConverter;
        private readonly Converter<T, List<bool>> _parameterToMemoryConverter = null;
        private readonly Patcher<List<bool>, T> _memoryPatcher = null;
        private readonly BehaviorSubject<T> _behaviorSubject;
        private readonly ISubject<T> _synchronizedSubject;
        private readonly IDisposable _memoryAreaSubscription;
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the CoilParameter class with a binding to a single coil.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        /// <param name="memoryToParameterConverter">Converter from memory to parameter value.</param>
        /// <param name="parameterToMemoryConverter">Converter from parameter to memory value.</param>
        public CoilParameter(Coils memoryArea, ushort offset, Converter<bool, T> memoryToParameterConverter, Converter<T, bool> parameterToMemoryConverter)
            : this(memoryArea, offset, 1, value => memoryToParameterConverter(value[0]), value => new List<bool>() { parameterToMemoryConverter(value) }) { }

        /// <summary>
        /// Initializes a new instance of the CoilParameter class with a binding to multiple coils.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        /// <param name="count">Number of coils.</param>
        /// <param name="memoryToParameterConverter">Converter from memory to parameter value.</param>
        /// <param name="parameterToMemoryConverter">Converter from parameter value to memory.</param>
        public CoilParameter(Coils memoryArea, ushort offset, ushort count,
            Converter<List<bool>, T> memoryToParameterConverter, Converter<T, List<bool>> parameterToMemoryConverter)
            : this(memoryArea, offset, count, memoryToParameterConverter)
        {
            _parameterToMemoryConverter = parameterToMemoryConverter;
        }

        /// <summary>
        /// Initializes a new instance of the CoilParameter class with a binding to multiple coils.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        /// <param name="count">Number of coils.</param>
        /// <param name="memoryToParameterConverter">Converter from memory to parameter value.</param>
        /// <param name="memoryPatcher">Memory patcher.</param>
        public CoilParameter(Coils memoryArea, ushort offset, ushort count,
            Converter<List<bool>, T> memoryToParameterConverter, Patcher<List<bool>, T> memoryPatcher)
            : this(memoryArea, offset, count, memoryToParameterConverter)
        {
            _memoryPatcher = memoryPatcher;
        }

        private CoilParameter(Coils memoryArea, ushort offset, ushort count, Converter<List<bool>, T> memoryToParameterConverter)
        {
            if (count == 0)
                throw new ArgumentOutOfRangeException(nameof(count));
            if (memoryArea.Address + offset + count > 0x10000)
                throw new ArgumentException("Coil address range should be inside 0..65535.");

            _client = memoryArea.Client;
            _address = (ushort)(memoryArea.Address + offset);
            _count = count;
            _memoryToParameterConverter = memoryToParameterConverter;

            _behaviorSubject = new BehaviorSubject<T>(memoryToParameterConverter(Enumerable.Repeat(false, count).ToList()));
            _synchronizedSubject = Subject.Synchronize(_behaviorSubject);

            _memoryAreaSubscription = memoryArea
                .Where(data => offset + count <= data.Count)
                .Select(data => memoryToParameterConverter(data.GetRange(offset, count)))
                .Subscribe(_synchronizedSubject);
        }

        /// <inheritdoc />
        public T Value => _behaviorSubject.Value;

        /// <inheritdoc />
        public IDisposable Subscribe(IObserver<T> observer) => _synchronizedSubject.DistinctUntilChanged().Subscribe(observer);

        /// <inheritdoc />
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        /// <param name="disposing">Indicates whether the method call comes from a Dispose method (true) or from a finalizer (false).</param>
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                _memoryAreaSubscription.Dispose();
                _synchronizedSubject.OnCompleted();
                _behaviorSubject.Dispose();
            }

            _disposed = true;
        }

        /// <inheritdoc />
        public void SetValue(T value)
        {
            if (_disposed)
                throw new ObjectDisposedException(GetType().FullName);
            if (_parameterToMemoryConverter == null && _memoryPatcher == null)
                throw new InvalidOperationException("Neither parameter to memory converter nor memory patcher is defined.");

            using (var session = _client.CreateSession())
            {
                List<bool> coils;
                if (_parameterToMemoryConverter != null)
                    coils = _parameterToMemoryConverter(value);
                else
                    coils = _memoryPatcher(session.ReadCoils(_address, _count), value);

                if (_count == 1)
                    session.WriteSingleCoil(_address, coils[0]);
                else
                    session.WriteMultipleCoils(_address, coils);

                value = _memoryToParameterConverter(session.ReadCoils(_address, _count));
            }

            _synchronizedSubject.OnNext(value);
        }

        /// <inheritdoc />
        public async Task SetValueAsync(T value, CancellationToken cancellationToken = default)
        {
            if (_disposed)
                throw new ObjectDisposedException(GetType().FullName);
            if (_parameterToMemoryConverter == null && _memoryPatcher == null)
                throw new InvalidOperationException("Neither parameter to memory converter nor memory patcher is defined.");

            using (var session = await _client.CreateSessionAsync(cancellationToken).ConfigureAwait(false))
            {
                List<bool> coils;
                if (_parameterToMemoryConverter != null)
                    coils = _parameterToMemoryConverter(value);
                else
                    coils = _memoryPatcher(await session.ReadCoilsAsync(_address, _count, cancellationToken).ConfigureAwait(false), value);

                if (_count == 1)
                    await session.WriteSingleCoilAsync(_address, coils[0], cancellationToken).ConfigureAwait(false);
                else
                    await session.WriteMultipleCoilsAsync(_address, coils, cancellationToken).ConfigureAwait(false);

                value = _memoryToParameterConverter(await session.ReadCoilsAsync(_address, _count, cancellationToken).ConfigureAwait(false));
            }

            _synchronizedSubject.OnNext(value);
        }
    }
}