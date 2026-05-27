using System;
using System.Collections.Generic;
using PL.Reactive;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents observable discrete inputs in the Modbus device memory.
    /// </summary>
    public class DiscreteInputs : Refreshable<List<bool>>
    {
        /// <summary>
        /// Initializes a new instance of the DiscreteInputs class.
        /// </summary>
        /// <param name="client">Modbus client.</param>
        /// <param name="address">First discrete input address.</param>
        /// <param name="count">Number of discrete inputs.</param>
        public DiscreteInputs(IClient client, ushort address, ushort count) : base(() => client.ReadDiscreteInputs(address, count))
        {
            if (count == 0)
                throw new ArgumentOutOfRangeException(nameof(count));
            if (address + count > 0x10000)
                throw new ArgumentException("Discrete input address range should be inside 0..65535.");

            Client = client;
            Address = address;
            Count = count;
        }

        /// <summary>
        /// Gets the Modbus client.
        /// </summary>
        public IClient Client { get; private set; }

        /// <summary>
        /// Gets the first discrete input address.
        /// </summary>
        public ushort Address { get; private set; }

        /// <summary>
        /// Gets the number of discrete inputs.
        /// </summary>
        public ushort Count { get; private set; }
    }
}