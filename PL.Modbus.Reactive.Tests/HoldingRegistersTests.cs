namespace PL.Modbus.Reactive.Tests;

public class HoldingRegistersTests : MemoryAreaTests<HoldingRegisters, ushort>
{
    protected override HoldingRegisters Create(FakeClient client, ushort address, ushort count) => new(client, address, count);
    protected override HoldingRegisters CreateWithVariableCount(FakeClient client, ushort address, Func<ushort> count) => new VariableHoldingRegisters(client, address, count);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.HoldingRegisters;
    protected override List<ushort> CreateSampleValues(int seed, int count) =>
        Enumerable.Range(0, count).Select(i => (ushort)(seed * 100 + i)).ToList();
}
