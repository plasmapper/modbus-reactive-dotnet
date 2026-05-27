using System;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a big-endian double-precision floating-point parameter bound to input registers.
    /// </summary>
    public class InputRegisterDoubleBE : InputRegisterParameter<double>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisterDoubleBE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public InputRegisterDoubleBE(InputRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 4,
                  registers => BitConverter.Int64BitsToDouble((long)(((ulong)registers[0] << 48) | ((ulong)registers[1] << 32) | ((ulong)registers[2] << 16) | registers[3])))
        { }
    }
}