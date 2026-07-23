namespace PL.Modbus.Reactive.Tests;

public class FakeClient(int coilCount = 0x10000, int discreteInputCount = 0x10000, int holdingRegisterCount = 0x10000, int inputRegisterCount = 0x10000) : IClient
{
    public bool[] Coils { get; } = new bool[coilCount];
    public bool[] DiscreteInputs { get; } = new bool[discreteInputCount];
    public ushort[] HoldingRegisters { get; } = new ushort[holdingRegisterCount];
    public ushort[] InputRegisters { get; } = new ushort[inputRegisterCount];

    public void Dispose() => GC.SuppressFinalize(this);

    public Stream Stream { get; set; } = null!;
    public Protocol Protocol { get; set; }
    public byte StationAddress { get; set; }
    public int ConnectTimeout { get; set; }
    public int ReadTimeout { get; set; }
    public int WriteTimeout { get; set; }
    public int DelayAfterRead { get; set; }

    public IClientSession CreateSession() => new Session(this);

    public Task<IClientSession> CreateSessionAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IClientSession>(new Session(this));

    public byte[] Command(byte functionCode, byte[] data) =>
        throw new NotSupportedException("FakeClient operates on in-memory arrays and does not implement the wire protocol.");

    public Task<byte[]> CommandAsync(byte functionCode, byte[] data, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("FakeClient operates on in-memory arrays and does not implement the wire protocol.");

    public List<bool> ReadCoils(ushort address, ushort count) => ReadValues(Coils, address, count);
    public Task<List<bool>> ReadCoilsAsync(ushort address, ushort count, CancellationToken cancellationToken = default) =>
        Task.FromResult(ReadCoils(address, count));

    public List<bool> ReadDiscreteInputs(ushort address, ushort count) => ReadValues(DiscreteInputs, address, count);
    public Task<List<bool>> ReadDiscreteInputsAsync(ushort address, ushort count, CancellationToken cancellationToken = default) =>
        Task.FromResult(ReadDiscreteInputs(address, count));

    public List<ushort> ReadHoldingRegisters(ushort address, ushort count) => ReadValues(HoldingRegisters, address, count);
    public Task<List<ushort>> ReadHoldingRegistersAsync(ushort address, ushort count, CancellationToken cancellationToken = default) =>
        Task.FromResult(ReadHoldingRegisters(address, count));

    public List<ushort> ReadInputRegisters(ushort address, ushort count) => ReadValues(InputRegisters, address, count);
    public Task<List<ushort>> ReadInputRegistersAsync(ushort address, ushort count, CancellationToken cancellationToken = default) =>
        Task.FromResult(ReadInputRegisters(address, count));

    public void WriteSingleCoil(ushort address, bool value) => Coils[address] = value;
    public Task WriteSingleCoilAsync(ushort address, bool value, CancellationToken cancellationToken = default)
    {
        WriteSingleCoil(address, value);
        return Task.CompletedTask;
    }

    public void WriteSingleHoldingRegister(ushort address, ushort value) => HoldingRegisters[address] = value;
    public Task WriteSingleHoldingRegisterAsync(ushort address, ushort value, CancellationToken cancellationToken = default)
    {
        WriteSingleHoldingRegister(address, value);
        return Task.CompletedTask;
    }

    public void WriteMultipleCoils(ushort address, List<bool> values) => WriteValues(Coils, address, values);
    public Task WriteMultipleCoilsAsync(ushort address, List<bool> values, CancellationToken cancellationToken = default)
    {
        WriteMultipleCoils(address, values);
        return Task.CompletedTask;
    }

    public void WriteMultipleHoldingRegisters(ushort address, List<ushort> values) => WriteValues(HoldingRegisters, address, values);
    public Task WriteMultipleHoldingRegistersAsync(ushort address, List<ushort> values, CancellationToken cancellationToken = default)
    {
        WriteMultipleHoldingRegisters(address, values);
        return Task.CompletedTask;
    }

    private static List<T> ReadValues<T>(T[] memory, ushort address, ushort count)
    {
        if (count == 0)
            throw new ArgumentOutOfRangeException(nameof(count));
        if (address + count > memory.Length)
            throw new ArgumentException("Address range should be inside the memory bounds.");
        return [.. memory.Skip(address).Take(count)];
    }

    private static void WriteValues<T>(T[] memory, ushort address, List<T> values)
    {
        if (values.Count == 0)
            throw new ArgumentOutOfRangeException(nameof(values));
        if (address + values.Count > memory.Length)
            throw new ArgumentException("Address range should be inside the memory bounds.");
        for (int i = 0; i < values.Count; i++)
            memory[address + i] = values[i];
    }

    private sealed class Session(FakeClient client) : IClientSession
    {
        public byte[] Command(byte functionCode, byte[] data) => client.Command(functionCode, data);
        public Task<byte[]> CommandAsync(byte functionCode, byte[] data, CancellationToken cancellationToken = default) =>
            client.CommandAsync(functionCode, data, cancellationToken);

        public List<bool> ReadCoils(ushort address, ushort count) => client.ReadCoils(address, count);
        public Task<List<bool>> ReadCoilsAsync(ushort address, ushort count, CancellationToken cancellationToken = default) =>
            client.ReadCoilsAsync(address, count, cancellationToken);

        public List<bool> ReadDiscreteInputs(ushort address, ushort count) => client.ReadDiscreteInputs(address, count);
        public Task<List<bool>> ReadDiscreteInputsAsync(ushort address, ushort count, CancellationToken cancellationToken = default) =>
            client.ReadDiscreteInputsAsync(address, count, cancellationToken);

        public List<ushort> ReadHoldingRegisters(ushort address, ushort count) => client.ReadHoldingRegisters(address, count);
        public Task<List<ushort>> ReadHoldingRegistersAsync(ushort address, ushort count, CancellationToken cancellationToken = default) =>
            client.ReadHoldingRegistersAsync(address, count, cancellationToken);

        public List<ushort> ReadInputRegisters(ushort address, ushort count) => client.ReadInputRegisters(address, count);
        public Task<List<ushort>> ReadInputRegistersAsync(ushort address, ushort count, CancellationToken cancellationToken = default) =>
            client.ReadInputRegistersAsync(address, count, cancellationToken);

        public void WriteSingleCoil(ushort address, bool value) => client.WriteSingleCoil(address, value);
        public Task WriteSingleCoilAsync(ushort address, bool value, CancellationToken cancellationToken = default) =>
            client.WriteSingleCoilAsync(address, value, cancellationToken);

        public void WriteSingleHoldingRegister(ushort address, ushort value) => client.WriteSingleHoldingRegister(address, value);
        public Task WriteSingleHoldingRegisterAsync(ushort address, ushort value, CancellationToken cancellationToken = default) =>
            client.WriteSingleHoldingRegisterAsync(address, value, cancellationToken);

        public void WriteMultipleCoils(ushort address, List<bool> values) => client.WriteMultipleCoils(address, values);
        public Task WriteMultipleCoilsAsync(ushort address, List<bool> values, CancellationToken cancellationToken = default) =>
            client.WriteMultipleCoilsAsync(address, values, cancellationToken);

        public void WriteMultipleHoldingRegisters(ushort address, List<ushort> values) => client.WriteMultipleHoldingRegisters(address, values);
        public Task WriteMultipleHoldingRegistersAsync(ushort address, List<ushort> values, CancellationToken cancellationToken = default) =>
            client.WriteMultipleHoldingRegistersAsync(address, values, cancellationToken);

        public void Dispose() => GC.SuppressFinalize(this);
    }
}
