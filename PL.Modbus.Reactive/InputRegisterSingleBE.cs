using System;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a big-endian single-precision floating-point parameter bound to input registers.
    /// </summary>
    public class InputRegisterSingleBE : InputRegisterParameter<float>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisterSingleBE class.
        /// </summary>
        /// <param name="memoryArea">Memory area.</param>
        /// <param name="offset">Offset within the memory area.</param>
        public InputRegisterSingleBE(InputRegisters memoryArea, ushort offset)
            : base(memoryArea, offset, 2,
                  registers => BitConverter.ToSingle(new byte[] { (byte)registers[1], (byte)(registers[1] >> 8), (byte)registers[0], (byte)(registers[0] >> 8) }, 0))
        { }
    }
}