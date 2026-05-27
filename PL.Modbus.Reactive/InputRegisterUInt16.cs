namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a 16-bit unsigned integer parameter bound to a input register.
    /// </summary>
    public class InputRegisterUInt16 : InputRegisterParameter<ushort>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisterUInt16 class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public InputRegisterUInt16(InputRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, register => register) { }
    }
}