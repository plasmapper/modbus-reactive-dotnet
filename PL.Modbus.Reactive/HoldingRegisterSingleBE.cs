using System.Collections.Generic;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a big-endian single-precision floating-point parameter bound to holding registers.
    /// </summary>
    public class HoldingRegisterSingleBE : HoldingRegisterParameter<float>
    {
        /// <summary>
        /// Initializes a new instance of the HoldingRegisterSingleBE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public HoldingRegisterSingleBE(HoldingRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 2,
                  registers => EndianConverter.ToSingle(new byte[] { (byte)registers[1], (byte)(registers[1] >> 8), (byte)registers[0], (byte)(registers[0] >> 8) }),
                  value =>
                  {
                      var bytes = EndianConverter.GetLittleEndianBytes(value);
                      return new List<ushort>() { (ushort)(bytes[2] | (bytes[3] << 8)), (ushort)(bytes[0] | (bytes[1] << 8)) };
                  })
        { }
    }
}