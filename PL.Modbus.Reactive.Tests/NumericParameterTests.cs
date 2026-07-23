using PL.Reactive;

namespace PL.Modbus.Reactive.Tests;

public abstract class NumericParameterTests<TParameter, TMemoryArea, TValue>
    where TParameter : IReadOnlyParameter<TValue>, IDisposable
    where TMemoryArea : IObservable<List<ushort>>, IRefreshable, IDisposable
{
    protected abstract ushort RegisterCount { get; }
    protected abstract TMemoryArea CreateMemoryArea(FakeClient client, ushort address);
    protected abstract TParameter CreateParameter(TMemoryArea memoryArea, ushort offset);
    protected abstract ushort[] GetDeviceMemory(FakeClient client);
    protected abstract IEnumerable<(List<ushort> Registers, TValue Value)> TestVectors { get; }

    [Fact]
    public void Value_DecodesKnownRegisters()
    {
        foreach (var (registers, value) in TestVectors)
        {
            var client = new FakeClient();
            using var memoryArea = CreateMemoryArea(client, 4);
            using var parameter = CreateParameter(memoryArea, 0);

            TestHelpers.SetDeviceMemory(GetDeviceMemory(client), 4, registers);
            memoryArea.Refresh();

            Assert.Equal(value, parameter.Value);
        }
    }
}
