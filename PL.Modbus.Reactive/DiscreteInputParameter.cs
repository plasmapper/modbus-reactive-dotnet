using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using PL.Reactive;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a parameter bound to a single or multiple discrete inputs.
    /// </summary>
    /// <typeparam name="T">The type of the parameter value.</typeparam>
    public class DiscreteInputParameter<T> : IReadOnlyParameter<T>
    {
        private readonly BehaviorSubject<T> _behaviousSubject;
        private readonly ISubject<T> _synchronizedSubject;

        /// <summary>
        /// Initializes a new instance of the DiscreteInputParameter class with a binding to a single discrete input.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        /// <param name="memoryToParameterConverter">Converter from memory to parameter value.</param>
        public DiscreteInputParameter(DiscreteInputs memoryArea, ushort offset, Converter<bool, T> memoryToParameterConverter)
            : this(memoryArea, offset, 1, value => memoryToParameterConverter(value[0])) { }

        /// <summary>
        /// Initializes a new instance of the DiscreteInputParameter class with a binding to multiple discrete inputs.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        /// <param name="count">Number of discrete inputs.</param>
        /// <param name="memoryToParameterConverter">Converter from memory to parameter value.</param>
        public DiscreteInputParameter(DiscreteInputs memoryArea, ushort offset, ushort count, Converter<List<bool>, T> memoryToParameterConverter)
        {
            if (count == 0)
                throw new ArgumentOutOfRangeException(nameof(count));
            if (offset + count > memoryArea.Count)
                throw new ArgumentException("Offset should be inside the memory area.");

            _behaviousSubject = new BehaviorSubject<T>(memoryToParameterConverter(Enumerable.Repeat(false, count).ToList()));
            _synchronizedSubject = Subject.Synchronize(_behaviousSubject);

            memoryArea.Select(data => memoryToParameterConverter(data.Skip(offset).Take(count).ToList())).Subscribe(_synchronizedSubject);
        }

        /// <inheritdoc />
        public T Value => _behaviousSubject.Value;

        /// <inheritdoc />
        public IDisposable Subscribe(IObserver<T> observer) => _synchronizedSubject.DistinctUntilChanged().Subscribe(observer);
    }
}