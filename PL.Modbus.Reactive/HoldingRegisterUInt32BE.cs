using System.Collections.Generic;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a big-endian 32-bit unsigned integer parameter bound to holding registers.
    /// </summary>
    public class HoldingRegisterUInt32BE : HoldingRegisterParameter<uint>
    {
        /// <summary>
        /// Initializes a new instance of the HoldingRegisterUInt32BE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public HoldingRegisterUInt32BE(HoldingRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 2,
                  registers => ((uint)registers[0] << 16) | registers[1],
                  value => new List<ushort>() { (ushort)(value >> 16), (ushort)value })
        { }
    }
}