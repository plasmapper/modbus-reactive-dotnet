namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a 16-bit signed integer parameter bound to a input register.
    /// </summary>
    public class InputRegisterInt16 : InputRegisterParameter<short>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisterInt16 class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public InputRegisterInt16(InputRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, register => (short)register) { }
    }
}