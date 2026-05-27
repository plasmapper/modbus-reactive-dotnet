namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a big-endian 64-bit signed integer parameter bound to input registers.
    /// </summary>
    public class InputRegisterInt64BE : InputRegisterParameter<long>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisterInt64BE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public InputRegisterInt64BE(InputRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 4,
                  registers => (long)(((ulong)registers[0] << 48) | ((ulong)registers[1] << 32) | ((ulong)registers[2] << 16) | registers[3]))
        { }
    }
}