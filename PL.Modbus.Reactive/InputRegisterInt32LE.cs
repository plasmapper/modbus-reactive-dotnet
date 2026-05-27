namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a little-endian 32-bit signed integer parameter bound to input registers.
    /// </summary>
    public class InputRegisterInt32LE : InputRegisterParameter<int>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisterInt32LE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public InputRegisterInt32LE(InputRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 2,
                  registers => (int)(registers[0] | ((uint)registers[1] << 16)))
        { }
    }
}