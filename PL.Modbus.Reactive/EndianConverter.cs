using System;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Converts between a single-precision floating-point value and its little-endian byte representation,
    /// independently of the host's actual endianness.
    /// </summary>
    internal static class EndianConverter
    {
        /// <summary>
        /// Converts a little-endian 4-byte array to a single-precision floating-point value.
        /// </summary>
        /// <param name="littleEndianBytes">4-byte array in little-endian order.</param>
        /// <returns>Single-precision floating-point value.</returns>
        public static float ToSingle(byte[] littleEndianBytes)
        {
            if (!BitConverter.IsLittleEndian)
                Array.Reverse(littleEndianBytes);
            return BitConverter.ToSingle(littleEndianBytes, 0);
        }

        /// <summary>
        /// Converts a single-precision floating-point value to a little-endian 4-byte array.
        /// </summary>
        /// <param name="value">Single-precision floating-point value.</param>
        /// <returns>4-byte array in little-endian order.</returns>
        public static byte[] GetLittleEndianBytes(float value)
        {
            var bytes = BitConverter.GetBytes(value);
            if (!BitConverter.IsLittleEndian)
                Array.Reverse(bytes);
            return bytes;
        }
    }
}
