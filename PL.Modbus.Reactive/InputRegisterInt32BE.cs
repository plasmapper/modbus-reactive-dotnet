namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a big-endian 32-bit signed integer parameter bound to input registers.
    /// </summary>
    public class InputRegisterInt32BE : InputRegisterParameter<int>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisterInt32BE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public InputRegisterInt32BE(InputRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 2,
                  registers => (int)(((uint)registers[0] << 16) | registers[1]))
        { }
    }
}