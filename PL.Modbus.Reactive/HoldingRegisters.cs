using System;
using System.Collections.Generic;
using PL.Reactive;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents observable holding registers in the Modbus device memory.
    /// </summary>
    public class HoldingRegisters : Refreshable<List<ushort>>
    {
        /// <summary>
        /// Initializes a new instance of the HoldingRegisters class.
        /// </summary>
        /// <param name="client">Modbus client.</param>
        /// <param name="address">First holding register address.</param>
        /// <param name="count">Number of holding registers.</param>
        public HoldingRegisters(IClient client, ushort address, ushort count) : base(() => client.ReadHoldingRegisters(address, count))
        {
            if (count == 0)
                throw new ArgumentOutOfRangeException(nameof(count));
            if (address + count > 0x10000)
                throw new ArgumentException("Holding register address range should be inside 0..65535.");

            Client = client;
            Address = address;
            Count = count;
        }

        /// <summary>
        /// Gets the Modbus client.
        /// </summary>
        public IClient Client { get; private set; }

        /// <summary>
        /// Gets the first holding register address.
        /// </summary>
        public ushort Address { get; private set; }

        /// <summary>
        /// Gets the number of holding registers.
        /// </summary>
        public ushort Count { get; private set; }
    }
}
