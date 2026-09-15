namespace PL.Modbus.Reactive.Tests;

public class CoilParameterTests : ParameterTests<CoilParameter<List<bool>>, Coils, bool>
{
    protected override Coils CreateMemoryArea(FakeClient client, ushort address, ushort count) => new(client, address, count);
    protected override Coils CreateMemoryAreaWithVariableCount(FakeClient client, ushort address, Func<ushort> count) => new VariableCoils(client, address, count);
    protected override CoilParameter<List<bool>> CreateParameter(Coils memoryArea, ushort offset, ushort count) =>
        new(memoryArea, offset, count, data => data, data => data);
    protected override CoilParameter<List<bool>> CreateParameterWithPatcher(Coils memoryArea, ushort offset, ushort count) =>
        new(memoryArea, offset, count, data => data, (existing, value) => value);
    protected override bool[] GetDeviceMemory(FakeClient client) => client.Coils;
    protected override List<bool> CreateSampleValues(int seed, int count) =>
        Enumerable.Range(0, count).Select(i => (seed + i) % 2 == 0).ToList();
}
