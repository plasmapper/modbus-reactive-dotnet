using System;
using System.Collections.Generic;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a big-endian double-precision floating-point parameter bound to holding registers.
    /// </summary>
    public class HoldingRegisterDoubleBE : HoldingRegisterParameter<double>
    {
        /// <summary>
        /// Initializes a new instance of the HoldingRegisterDoubleBE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public HoldingRegisterDoubleBE(HoldingRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 4,
                  registers => BitConverter.Int64BitsToDouble((long)(((ulong)registers[0] << 48) | ((ulong)registers[1] << 32) | ((ulong)registers[2] << 16) | registers[3])),
                  value =>
                  {
                      long longValue = BitConverter.DoubleToInt64Bits(value);
                      return new List<ushort>() { (ushort)(longValue >> 48), (ushort)(longValue >> 32), (ushort)(longValue >> 16), (ushort)longValue };
                  })
        { }
    }
}