namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a boolean parameter bound to a discrete input.
    /// </summary>
    public class DiscreteInputBoolean : DiscreteInputParameter<bool>
    {
        /// <summary>
        /// Initializes a new instance of the DiscreteInputBoolean class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public DiscreteInputBoolean(DiscreteInputs memoryArea, ushort offset)
            : base(memoryArea, offset, value => value) { }
    }
}