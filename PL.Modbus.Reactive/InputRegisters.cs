using System;
using System.Collections.Generic;
using PL.Reactive;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents observable input registers in the Modbus device memory.
    /// </summary>
    public class InputRegisters : Refreshable<List<ushort>>
    {
        /// <summary>
        /// Initializes a new instance of the InputRegisters class.
        /// </summary>
        /// <param name="client">Modbus client.</param>
        /// <param name="address">First input register address.</param>
        /// <param name="count">Number of input registers.</param>
        public InputRegisters(IClient client, ushort address, ushort count) : base(() => client.ReadInputRegisters(address, count))
        {
            if (count == 0)
                throw new ArgumentOutOfRangeException(nameof(count));
            if (address + count > 0x10000)
                throw new ArgumentException("Input register address range should be inside 0..65535.");

            Client = client;
            Address = address;
            Count = count;
        }

        /// <summary>
        /// Gets the Modbus client.
        /// </summary>
        public IClient Client { get; private set; }

        /// <summary>
        /// Gets the first input register address.
        /// </summary>
        public ushort Address { get; private set; }

        /// <summary>
        /// Gets the number of input registers.
        /// </summary>
        public ushort Count { get; private set; }
    }
}
