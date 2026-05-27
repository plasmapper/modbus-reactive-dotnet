using System.Collections.Generic;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a big-endian 32-bit signed integer parameter bound to holding registers.
    /// </summary>
    public class HoldingRegisterInt32BE : HoldingRegisterParameter<int>
    {
        /// <summary>
        /// Initializes a new instance of the HoldingRegisterInt32BE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public HoldingRegisterInt32BE(HoldingRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 2,
                  registers => (int)(((uint)registers[0] << 16) | registers[1]),
                  value => new List<ushort>() { (ushort)(value >> 16), (ushort)value })
        { }
    }
}