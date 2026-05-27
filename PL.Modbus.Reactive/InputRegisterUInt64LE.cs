namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a little-endian 64-bit unsigned integer parameter bound to input registers.
    /// </summary>
    public class InputRegisterUInt64LE : InputRegisterParameter<ulong>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisterUInt64LE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public InputRegisterUInt64LE(InputRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 4,
                  registers => registers[0] | ((ulong)registers[1] << 16) | ((ulong)registers[2] << 32) | ((ulong)registers[3] << 48))
        { }
    }
}