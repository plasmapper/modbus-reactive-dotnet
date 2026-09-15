using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using PL.Reactive;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a parameter bound to a single or multiple input registers.
    /// </summary>
    /// <typeparam name="T">The type of the parameter value.</typeparam>
    public class InputRegisterParameter<T> : IReadOnlyParameter<T>, IDisposable
    {
        private readonly BehaviorSubject<T> _behaviorSubject;
        private readonly ISubject<T> _synchronizedSubject;
        private readonly IDisposable _memoryAreaSubscription;
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the InputRegisterParameter class with a binding to a single input register.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        /// <param name="memoryToParameterConverter">Converter from memory to parameter value.</param>
        public InputRegisterParameter(InputRegisters memoryArea, ushort offset, Converter<ushort, T> memoryToParameterConverter)
            : this(memoryArea, offset, 1, value => memoryToParameterConverter(value[0])) { }

        /// <summary>
        /// Initializes a new instance of the InputRegisterParameter class with a binding to multiple input registers.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        /// <param name="count">Number of input registers.</param>
        /// <param name="memoryToParameterConverter">Converter from memory to parameter value.</param>
        public InputRegisterParameter(InputRegisters memoryArea, ushort offset, ushort count, Converter<List<ushort>, T> memoryToParameterConverter)
        {
            if (count == 0)
                throw new ArgumentOutOfRangeException(nameof(count));
            if (memoryArea.Address + offset + count > 0x10000)
                throw new ArgumentException("Input register address range should be inside 0..65535.");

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
    }
}
