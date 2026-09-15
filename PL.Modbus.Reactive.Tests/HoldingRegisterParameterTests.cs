namespace PL.Modbus.Reactive.Tests;

public class HoldingRegisterParameterTests : ParameterTests<HoldingRegisterParameter<List<ushort>>, HoldingRegisters, ushort>
{
    protected override HoldingRegisters CreateMemoryArea(FakeClient client, ushort address, ushort count) => new(client, address, count);
    protected override HoldingRegisters CreateMemoryAreaWithVariableCount(FakeClient client, ushort address, Func<ushort> count) => new VariableHoldingRegisters(client, address, count);
    protected override HoldingRegisterParameter<List<ushort>> CreateParameter(HoldingRegisters memoryArea, ushort offset, ushort count) =>
        new(memoryArea, offset, count, data => data, data => data);
    protected override HoldingRegisterParameter<List<ushort>> CreateParameterWithPatcher(HoldingRegisters memoryArea, ushort offset, ushort count) =>
        new(memoryArea, offset, count, data => data, (existing, value) => value);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.HoldingRegisters;
    protected override List<ushort> CreateSampleValues(int seed, int count) =>
        Enumerable.Range(0, count).Select(i => (ushort)(seed * 100 + i)).ToList();
}
