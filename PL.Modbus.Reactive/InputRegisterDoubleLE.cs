using System;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a little-endian double-precision floating-point parameter bound to input registers.
    /// </summary>
    public class InputRegisterDoubleLE : InputRegisterParameter<double>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisterDoubleLE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public InputRegisterDoubleLE(InputRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 4,
                  registers => BitConverter.Int64BitsToDouble((long)(registers[0] | ((ulong)registers[1] << 16) | ((ulong)registers[2] << 32) | ((ulong)registers[3] << 48))))
        { }
    }
}