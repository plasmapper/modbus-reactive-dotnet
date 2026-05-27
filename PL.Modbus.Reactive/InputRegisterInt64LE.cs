namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a little-endian 64-bit signed integer parameter bound to input registers.
    /// </summary>
    public class InputRegisterInt64LE : InputRegisterParameter<long>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisterInt64LE class.
        /// Initializes a new instance of the InputRegisterInt64LE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public InputRegisterInt64LE(InputRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 4,
                  registers => (long)(registers[0] | ((ulong)registers[1] << 16) | ((ulong)registers[2] << 32) | ((ulong)registers[3] << 48)))
        { }
    }
}