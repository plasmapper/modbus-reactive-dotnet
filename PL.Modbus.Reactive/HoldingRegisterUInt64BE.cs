using System.Collections.Generic;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a big-endian 64-bit unsigned integer parameter bound to holding registers.
    /// </summary>
    public class HoldingRegisterUInt64BE : HoldingRegisterParameter<ulong>
    {
        /// <summary>
        /// Initializes a new instance of the HoldingRegisterUInt64BE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public HoldingRegisterUInt64BE(HoldingRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 4,
                  registers => ((ulong)registers[0] << 48) | ((ulong)registers[1] << 32) | ((ulong)registers[2] << 16) | registers[3],
                  value => new List<ushort>() { (ushort)(value >> 48), (ushort)(value >> 32), (ushort)(value >> 16), (ushort)value })
        { }
    }
}