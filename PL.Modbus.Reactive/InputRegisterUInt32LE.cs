namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a little-endian 32-bit unsigned integer parameter bound to input registers.
    /// </summary>
    public class InputRegisterUInt32LE : InputRegisterParameter<uint>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisterUInt32LE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public InputRegisterUInt32LE(InputRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 2,
                  registers => registers[0] | ((uint)registers[1] << 16))
        { }
    }
}