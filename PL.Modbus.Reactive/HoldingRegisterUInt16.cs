namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a 16-bit unsigned integer parameter bound to a holding register.
    /// </summary>
    public class HoldingRegisterUInt16 : HoldingRegisterParameter<ushort>
    {
        /// <summary>
        /// Initializes a new instance of the HoldingRegisterUInt16 class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public HoldingRegisterUInt16(HoldingRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, register => register, value => value) { }
    }
}