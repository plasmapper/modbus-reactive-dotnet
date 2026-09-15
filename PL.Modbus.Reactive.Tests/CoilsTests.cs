namespace PL.Modbus.Reactive.Tests;

public class CoilsTests : MemoryAreaTests<Coils, bool>
{
    protected override Coils Create(FakeClient client, ushort address, ushort count) => new(client, address, count);
    protected override Coils CreateWithVariableCount(FakeClient client, ushort address, Func<ushort> count) => new VariableCoils(client, address, count);
    protected override bool[] GetDeviceMemory(FakeClient client) => client.Coils;
    protected override List<bool> CreateSampleValues(int seed, int count) =>
        Enumerable.Range(0, count).Select(i => (seed + i) % 2 == 0).ToList();
}
