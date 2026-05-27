namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a 16-bit signed integer parameter bound to a holding register.
    /// </summary>
    public class HoldingRegisterInt16 : HoldingRegisterParameter<short>
    {
        /// <summary>
        /// Initializes a new instance of the HoldingRegisterInt16 class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public HoldingRegisterInt16(HoldingRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, register => (short)register, value => (ushort)value) { }
    }
}