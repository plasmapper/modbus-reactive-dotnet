namespace PL.Modbus.Reactive.Tests;

public class InputRegisterParameterTests : ReadOnlyParameterTests<InputRegisterParameter<List<ushort>>, InputRegisters, ushort>
{
    protected override InputRegisters CreateMemoryArea(FakeClient client, ushort address, ushort count) => new(client, address, count);
    protected override InputRegisters CreateMemoryAreaWithVariableCount(FakeClient client, ushort address, Func<ushort> count) => new VariableInputRegisters(client, address, count);
    protected override InputRegisterParameter<List<ushort>> CreateParameter(InputRegisters memoryArea, ushort offset, ushort count) =>
        new(memoryArea, offset, count, data => data);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.InputRegisters;
    protected override List<ushort> CreateSampleValues(int seed, int count) =>
        Enumerable.Range(0, count).Select(i => (ushort)(seed * 100 + i)).ToList();
}
