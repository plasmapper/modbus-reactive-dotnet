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
    /// Represents a parameter bound to a single or multiple holding registers.
    /// </summary>
    /// <typeparam name="T">The type of the parameter value.</typeparam>
    public class HoldingRegisterParameter<T> : IParameter<T>, IAsyncParameter<T>, IDisposable
    {
        private readonly IClient _client;
        private readonly ushort _address;
        private readonly ushort _count;
        private readonly Converter<List<ushort>, T> _memoryToParameterConverter;
        private readonly Converter<T, List<ushort>> _parameterToMemoryConverter = null;
        private readonly Patcher<List<ushort>, T> _memoryPatcher = null;
        private readonly BehaviorSubject<T> _behaviorSubject;
        private readonly ISubject<T> _synchronizedSubject;
        private readonly IDisposable _memoryAreaSubscription;
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the HoldingRegisterParameter class with a binding to a single holding register.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        /// <param name="memoryToParameterConverter">Converter from memory to parameter value.</param>
        /// <param name="parameterToMemoryConverter">Converter from parameter to memory value.</param>
        public HoldingRegisterParameter(HoldingRegisters memoryArea, ushort offset,
            Converter<ushort, T> memoryToParameterConverter, Converter<T, ushort> parameterToMemoryConverter)
            : this(memoryArea, offset, 1, value => memoryToParameterConverter(value[0]), value => new List<ushort>() { parameterToMemoryConverter(value) }) { }

        /// <summary>
        /// Initializes a new instance of the HoldingRegisterParameter class with a binding to multiple holding registers.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        /// <param name="count">Number of holding registers.</param>
        /// <param name="memoryToParameterConverter">Converter from memory to parameter value.</param>
        /// <param name="parameterToMemoryConverter">Converter from parameter value to memory.</param>
        public HoldingRegisterParameter(HoldingRegisters memoryArea, ushort offset, ushort count,
            Converter<List<ushort>, T> memoryToParameterConverter, Converter<T, List<ushort>> parameterToMemoryConverter)
            : this(memoryArea, offset, count, memoryToParameterConverter)
        {
            _parameterToMemoryConverter = parameterToMemoryConverter;
        }

        /// <summary>
        /// Initializes a new instance of the HoldingRegisterParameter class with a binding to multiple holding registers.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        /// <param name="count">Number of holding registers.</param>
        /// <param name="memoryToParameterConverter">Converter from memory to parameter value.</param>
        /// <param name="memoryPatcher">Memory patcher.</param>
        public HoldingRegisterParameter(HoldingRegisters memoryArea, ushort offset, ushort count,
            Converter<List<ushort>, T> memoryToParameterConverter, Patcher<List<ushort>, T> memoryPatcher)
            : this(memoryArea, offset, count, memoryToParameterConverter)
        {
            _memoryPatcher = memoryPatcher;
        }

        private HoldingRegisterParameter(HoldingRegisters memoryArea, ushort offset, ushort count, Converter<List<ushort>, T> memoryToParameterConverter)
        {
            if (count == 0)
                throw new ArgumentOutOfRangeException(nameof(count));
            if (memoryArea.Address + offset + count > 0x10000)
                throw new ArgumentException("Holding register address range should be inside 0..65535.");

            _client = memoryArea.Client;
            _address = (ushort)(memoryArea.Address + offset);
            _count = count;
            _memoryToParameterConverter = memoryToParameterConverter;

            _behaviorSubject = new BehaviorSubject<T>(memoryToParameterConverter(Enumerable.Repeat((ushort)0, count).ToList()));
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
                List<ushort> registers;
                if (_parameterToMemoryConverter != null)
                    registers = _parameterToMemoryConverter(value);
                else
                    registers = _memoryPatcher(session.ReadHoldingRegisters(_address, _count), value);

                if (_count == 1)
                    session.WriteSingleHoldingRegister(_address, registers[0]);
                else
                    session.WriteMultipleHoldingRegisters(_address, registers);

                value = _memoryToParameterConverter(session.ReadHoldingRegisters(_address, _count));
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
                List<ushort> registers;
                if (_parameterToMemoryConverter != null)
                    registers = _parameterToMemoryConverter(value);
                else
                    registers = _memoryPatcher(await session.ReadHoldingRegistersAsync(_address, _count, cancellationToken).ConfigureAwait(false), value);

                if (_count == 1)
                    await session.WriteSingleHoldingRegisterAsync(_address, registers[0], cancellationToken).ConfigureAwait(false);
                else
                    await session.WriteMultipleHoldingRegistersAsync(_address, registers, cancellationToken).ConfigureAwait(false);

                value = _memoryToParameterConverter(await session.ReadHoldingRegistersAsync(_address, _count, cancellationToken).ConfigureAwait(false));
            }

            _synchronizedSubject.OnNext(value);
        }
    }
}