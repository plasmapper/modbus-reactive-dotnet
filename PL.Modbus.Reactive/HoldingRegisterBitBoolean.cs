using System.Collections.Generic;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a boolean parameter bound to a holding register bit.
    /// </summary>
    public class HoldingRegisterBitBoolean : HoldingRegisterParameter<bool>
    {
        /// <summary>
        /// Initializes a new instance of the HoldingRegisterBitBoolean class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        /// <param name="bitIndex">Bit index.</param>
        public HoldingRegisterBitBoolean(HoldingRegisters memoryArea, ushort offset, byte bitIndex)
            : base(memoryArea, offset, 1,
                  registers => (registers[0] & (1 << bitIndex)) != 0,
                  (registers, value) => new List<ushort>() { (ushort)(value ? (registers[0] | (1 << bitIndex)) : (registers[0] & ~(1 << bitIndex))) })
        { }
    }
}