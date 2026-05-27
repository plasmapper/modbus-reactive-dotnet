namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a big-endian 64-bit unsigned integer parameter bound to input registers.
    /// </summary>
    public class InputRegisterUInt64BE : InputRegisterParameter<ulong>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisterUInt64BE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public InputRegisterUInt64BE(InputRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 4,
                  registers => ((ulong)registers[0] << 48) | ((ulong)registers[1] << 32) | ((ulong)registers[2] << 16) | registers[3])
        { }
    }
}