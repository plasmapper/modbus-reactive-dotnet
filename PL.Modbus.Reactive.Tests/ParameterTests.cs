using PL.Reactive;

namespace PL.Modbus.Reactive.Tests;

public abstract class ParameterTests<TParameter, TMemoryArea, TElement> : ReadOnlyParameterTests<TParameter, TMemoryArea, TElement>
    where TParameter : IParameter<List<TElement>>, IAsyncParameter<List<TElement>>, IDisposable
    where TMemoryArea : IObservable<List<TElement>>, IRefreshable, IDisposable
{
    protected abstract TParameter CreateParameterWithPatcher(TMemoryArea memoryArea, ushort offset, ushort count);

    [Fact]
    public void SetValue_WritesToClientAndUpdatesValue()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);
        using var parameter = CreateParameter(memoryArea, 0, 3);

        parameter.SetValue(CreateSampleValues(1, 3));

        Assert.Equal(CreateSampleValues(1, 3), GetDeviceMemory(client).Skip(4).Take(3));
        Assert.Equal(CreateSampleValues(1, 3), parameter.Value);
    }

    [Fact]
    public async Task SetValueAsync_WritesToClientAndUpdatesValue()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);
        using var parameter = CreateParameter(memoryArea, 0, 3);

        await parameter.SetValueAsync(CreateSampleValues(1, 3));

        Assert.Equal(CreateSampleValues(1, 3), GetDeviceMemory(client).Skip(4).Take(3));
        Assert.Equal(CreateSampleValues(1, 3), parameter.Value);
    }

    [Fact]
    public void SetValue_WithMemoryPatcherConstructor_WritesAndConfirmsValue()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);
        using var parameter = CreateParameterWithPatcher(memoryArea, 0, 3);

        parameter.SetValue(CreateSampleValues(1, 3));

        Assert.Equal(CreateSampleValues(1, 3), GetDeviceMemory(client).Skip(4).Take(3));
        Assert.Equal(CreateSampleValues(1, 3), parameter.Value);
    }

    [Fact]
    public void SetValue_NotifiesSubscribersWithConfirmedValue()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);
        using var parameter = CreateParameter(memoryArea, 0, 3);
        List<TElement>? received = null;
        using var subscription = parameter.Subscribe(value => received = value);

        parameter.SetValue(CreateSampleValues(1, 3));

        Assert.Equal(CreateSampleValues(1, 3), received);
    }

    [Fact]
    public void SetValue_AfterDispose_ThrowsObjectDisposedException()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);
        var parameter = CreateParameter(memoryArea, 0, 3);
        parameter.Dispose();

        Assert.Throws<ObjectDisposedException>(() => parameter.SetValue(CreateSampleValues(1, 3)));
    }

    [Fact]
    public async Task SetValueAsync_AfterDispose_ThrowsObjectDisposedException()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);
        var parameter = CreateParameter(memoryArea, 0, 3);
        parameter.Dispose();

        await Assert.ThrowsAsync<ObjectDisposedException>(() => parameter.SetValueAsync(CreateSampleValues(1, 3)));
    }
}
