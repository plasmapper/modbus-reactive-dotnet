namespace PL.Modbus.Reactive.Tests;

public class DiscreteInputParameterTests : ReadOnlyParameterTests<DiscreteInputParameter<List<bool>>, DiscreteInputs, bool>
{
    protected override DiscreteInputs CreateMemoryArea(FakeClient client, ushort address, ushort count) => new(client, address, count);
    protected override DiscreteInputs CreateMemoryAreaWithVariableCount(FakeClient client, ushort address, Func<ushort> count) => new VariableDiscreteInputs(client, address, count);
    protected override DiscreteInputParameter<List<bool>> CreateParameter(DiscreteInputs memoryArea, ushort offset, ushort count) =>
        new(memoryArea, offset, count, data => data);
    protected override bool[] GetDeviceMemory(FakeClient client) => client.DiscreteInputs;
    protected override List<bool> CreateSampleValues(int seed, int count) =>
        Enumerable.Range(0, count).Select(i => (seed + i) % 2 == 0).ToList();
}
