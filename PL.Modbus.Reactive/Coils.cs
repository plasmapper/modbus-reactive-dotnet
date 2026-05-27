using System;
using System.Collections.Generic;
using PL.Reactive;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents observable coils in the Modbus device memory.
    /// </summary>
    public class Coils : Refreshable<List<bool>>
    {
        /// <summary>
        /// Initializes a new instance of the Coils class.
        /// </summary>
        /// <param name="client">Modbus client.</param>
        /// <param name="address">First coil address.</param>
        /// <param name="count">Number of coils.</param>
        public Coils(IClient client, ushort address, ushort count) : base(() => client.ReadCoils(address, count))
        {
            if (count == 0)
                throw new ArgumentOutOfRangeException(nameof(count));
            if (address + count > 0x10000)
                throw new ArgumentException("Coil address range should be inside 0..65535.");

            Client = client;
            Address = address;
            Count = count;
        }

        /// <summary>
        /// Gets the Modbus client.
        /// </summary>
        public IClient Client { get; private set; }

        /// <summary>
        /// Gets the first coil address.
        /// </summary>
        public ushort Address { get; private set; }

        /// <summary>
        /// Gets the number of coils.
        /// </summary>
        public ushort Count { get; private set; }
    }
}