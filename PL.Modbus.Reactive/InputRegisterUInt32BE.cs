namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a big-endian 32-bit unsigned integer parameter bound to input registers.
    /// </summary>
    public class InputRegisterUInt32BE : InputRegisterParameter<uint>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisterUInt32BE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public InputRegisterUInt32BE(InputRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 2,
                  registers => ((uint)registers[0] << 16) | registers[1])
        { }
    }
}