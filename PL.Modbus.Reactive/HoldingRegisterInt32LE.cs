using System.Collections.Generic;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a little-endian 32-bit signed integer parameter bound to holding registers.
    /// </summary>
    public class HoldingRegisterInt32LE : HoldingRegisterParameter<int>
    {
        /// <summary>
        /// Initializes a new instance of the HoldingRegisterInt32LE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public HoldingRegisterInt32LE(HoldingRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 2,
                  registers => (int)(registers[0] | ((uint)registers[1] << 16)),
                  value => new List<ushort>() { (ushort)value, (ushort)(value >> 16) })
        { }
    }
}