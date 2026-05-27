using System;
using System.Collections.Generic;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a little-endian double-precision floating-point parameter bound to holding registers.
    /// </summary>
    public class HoldingRegisterDoubleLE : HoldingRegisterParameter<double>
    {
        /// <summary>
        /// Initializes a new instance of the HoldingRegisterDoubleLE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public HoldingRegisterDoubleLE(HoldingRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 4,
                  registers => BitConverter.Int64BitsToDouble((long)(registers[0] | ((ulong)registers[1] << 16) | ((ulong)registers[2] << 32) | ((ulong)registers[3] << 48))),
                  value =>
                  {
                      long longValue = BitConverter.DoubleToInt64Bits(value);
                      return new List<ushort>() { (ushort)longValue, (ushort)(longValue >> 16), (ushort)(longValue >> 32), (ushort)(longValue >> 48) };
                  })
        { }
    }
}