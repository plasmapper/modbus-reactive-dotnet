using PL.Reactive;

namespace PL.Modbus.Reactive.Tests;

public abstract class WritableNumericParameterTests<TParameter, TMemoryArea, TValue> : NumericParameterTests<TParameter, TMemoryArea, TValue>
    where TParameter : IParameter<TValue>, IDisposable
    where TMemoryArea : IObservable<List<ushort>>, IRefreshable, IDisposable
{
    [Fact]
    public void SetValue_EncodesToKnownRegisters()
    {
        foreach (var (registers, value) in TestVectors)
        {
            var client = new FakeClient();
            using var memoryArea = CreateMemoryArea(client, 4);
            using var parameter = CreateParameter(memoryArea, 0);

            parameter.SetValue(value);

            Assert.Equal(registers, GetDeviceMemory(client).Skip(4).Take(RegisterCount));
        }
    }
}
