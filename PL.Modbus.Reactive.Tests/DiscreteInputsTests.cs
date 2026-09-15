namespace PL.Modbus.Reactive.Tests;

public class DiscreteInputsTests : MemoryAreaTests<DiscreteInputs, bool>
{
    protected override DiscreteInputs Create(FakeClient client, ushort address, ushort count) => new(client, address, count);
    protected override DiscreteInputs CreateWithVariableCount(FakeClient client, ushort address, Func<ushort> count) => new VariableDiscreteInputs(client, address, count);
    protected override bool[] GetDeviceMemory(FakeClient client) => client.DiscreteInputs;
    protected override List<bool> CreateSampleValues(int seed, int count) =>
        Enumerable.Range(0, count).Select(i => (seed + i) % 2 == 0).ToList();
}
