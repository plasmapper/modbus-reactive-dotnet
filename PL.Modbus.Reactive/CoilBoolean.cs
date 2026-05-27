namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a boolean parameter bound to a coil.
    /// </summary>
    public class CoilBoolean : CoilParameter<bool>
    {
        /// <summary>
        /// Initializes a new instance of the CoilBoolean class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public CoilBoolean(Coils memoryArea, ushort offset)
            : base(memoryArea, offset, value => value, value => value) { }
    }
}