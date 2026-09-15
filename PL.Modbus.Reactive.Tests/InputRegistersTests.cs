namespace PL.Modbus.Reactive.Tests;

public class InputRegistersTests : MemoryAreaTests<InputRegisters, ushort>
{
    protected override InputRegisters Create(FakeClient client, ushort address, ushort count) => new(client, address, count);
    protected override InputRegisters CreateWithVariableCount(FakeClient client, ushort address, Func<ushort> count) => new VariableInputRegisters(client, address, count);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.InputRegisters;
    protected override List<ushort> CreateSampleValues(int seed, int count) =>
        Enumerable.Range(0, count).Select(i => (ushort)(seed * 100 + i)).ToList();
}
