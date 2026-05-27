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
    public class InputRegisterParameter<T> : IReadOnlyParameter<T>
    {
        private readonly BehaviorSubject<T> _behaviorSubject;
        private readonly ISubject<T> _synchronizedSubject;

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
            if (offset + count > memoryArea.Count)
                throw new ArgumentException("Offset should be inside the memory area.");

            _behaviorSubject = new BehaviorSubject<T>(memoryToParameterConverter(Enumerable.Repeat((ushort)0, count).ToList()));
            _synchronizedSubject = Subject.Synchronize(_behaviorSubject);

            memoryArea.Select(data => memoryToParameterConverter(data.Skip(offset).Take(count).ToList())).Subscribe(_synchronizedSubject);
        }

        /// <inheritdoc />
        public T Value => _behaviorSubject.Value;

        /// <inheritdoc />
        public IDisposable Subscribe(IObserver<T> observer) => _synchronizedSubject.DistinctUntilChanged().Subscribe(observer);
    }
}
