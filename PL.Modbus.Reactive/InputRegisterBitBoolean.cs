namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a boolean parameter bound to an input register bit.
    /// </summary>
    public class InputRegisterBitBoolean : InputRegisterParameter<bool>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisterBitBoolean class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        /// <param name="bitIndex">Bit index.</param>
        public InputRegisterBitBoolean(InputRegisters memoryArea, ushort offset, byte bitIndex)
            : base(memoryArea, offset, register => (register & (1 << bitIndex)) != 0) { }
    }
}
