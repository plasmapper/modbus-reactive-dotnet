using System.Collections.Generic;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a little-endian 64-bit unsigned integer parameter bound to holding registers.
    /// </summary>
    public class HoldingRegisterUInt64LE : HoldingRegisterParameter<ulong>
    {
        /// <summary>
        /// Initializes a new instance of the HoldingRegisterUInt64LE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public HoldingRegisterUInt64LE(HoldingRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 4,
                  registers => registers[0] | ((ulong)registers[1] << 16) | ((ulong)registers[2] << 32) | ((ulong)registers[3] << 48),
                  value => new List<ushort>() { (ushort)value, (ushort)(value >> 16), (ushort)(value >> 32), (ushort)(value >> 48) })
        { }
    }
}