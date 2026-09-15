using PL.Reactive;

namespace PL.Modbus.Reactive.Tests;

public abstract class ReadOnlyParameterTests<TParameter, TMemoryArea, TElement>
    where TParameter : IReadOnlyParameter<List<TElement>>, IDisposable
    where TMemoryArea : IObservable<List<TElement>>, IRefreshable, IDisposable
{
    protected abstract TMemoryArea CreateMemoryArea(FakeClient client, ushort address, ushort count);
    protected abstract TMemoryArea CreateMemoryAreaWithVariableCount(FakeClient client, ushort address, Func<ushort> count);
    protected abstract TParameter CreateParameter(TMemoryArea memoryArea, ushort offset, ushort count);
    protected abstract TElement[] GetDeviceMemory(FakeClient client);
    protected abstract List<TElement> CreateSampleValues(int seed, int count);

    [Fact]
    public void Constructor_CountZero_ThrowsArgumentOutOfRangeException()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);

        Assert.Throws<ArgumentOutOfRangeException>(() => CreateParameter(memoryArea, 0, 0));
    }

    [Fact]
    public void Constructor_AddressPlusOffsetPlusCountExceeds0x10000_ThrowsArgumentException()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);

        Assert.Throws<ArgumentException>(() => CreateParameter(memoryArea, 65533, 3));
    }

    [Fact]
    public void Constructor_OffsetPlusCountOutsideCurrentMemoryAreaCount_DoesNotThrow()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryAreaWithVariableCount(client, 4, () => 0);

        var exception = Record.Exception(() => CreateParameter(memoryArea, 1, 3).Dispose());

        Assert.Null(exception);
    }

    [Fact]
    public void MemoryAreaRefresh_MemoryDataDoesNotCoverParameter_DoesNotNotify()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryAreaWithVariableCount(client, 4, () => 2);
        using var parameter = CreateParameter(memoryArea, 0, 3);
        var receivedCount = 0;
        using var subscription = parameter.Subscribe(_ => receivedCount++); // +1: BehaviorSubject replays the initial (default) value

        TestHelpers.SetDeviceMemory(GetDeviceMemory(client), 4, CreateSampleValues(1, 3));
        memoryArea.Refresh(); // +0: only 2 of the 3 elements this parameter needs were read

        Assert.Equal(1, receivedCount);
    }

    [Fact]
    public void MemoryAreaRefresh_MemoryDataGrowsToCoverParameter_UpdatesValue()
    {
        var client = new FakeClient();
        ushort count = 2;
        using var memoryArea = CreateMemoryAreaWithVariableCount(client, 4, () => count);
        using var parameter = CreateParameter(memoryArea, 0, 3);

        TestHelpers.SetDeviceMemory(GetDeviceMemory(client), 4, CreateSampleValues(1, 3));
        memoryArea.Refresh();
        count = 3;
        memoryArea.Refresh();

        Assert.Equal(CreateSampleValues(1, 3), parameter.Value);
    }

    [Fact]
    public void MemoryAreaRefresh_MemoryDataDoesNotCoverParameter_StillUpdatesOtherParameters()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryAreaWithVariableCount(client, 4, () => 2);
        using var uncoveredParameter = CreateParameter(memoryArea, 0, 3);
        using var coveredParameter = CreateParameter(memoryArea, 0, 2);

        TestHelpers.SetDeviceMemory(GetDeviceMemory(client), 4, CreateSampleValues(1, 2));
        memoryArea.Refresh();

        Assert.Equal(CreateSampleValues(1, 2), coveredParameter.Value);
    }

    [Fact]
    public void Value_BeforeRefresh_ReflectsDefaultMemoryData()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);
        using var parameter = CreateParameter(memoryArea, 0, 3);

        Assert.Equal(Enumerable.Repeat(default(TElement)!, 3), parameter.Value);
    }

    [Fact]
    public void MemoryAreaRefresh_UpdatesValue()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);
        using var parameter = CreateParameter(memoryArea, 0, 3);

        TestHelpers.SetDeviceMemory(GetDeviceMemory(client), 4, CreateSampleValues(1, 3));
        memoryArea.Refresh();

        Assert.Equal(CreateSampleValues(1, 3), parameter.Value);
    }

    [Fact]
    public void Subscribe_ReplaysCurrentValueImmediately()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);
        TestHelpers.SetDeviceMemory(GetDeviceMemory(client), 4, CreateSampleValues(1, 3));
        using var parameter = CreateParameter(memoryArea, 0, 3);
        memoryArea.Refresh();

        List<TElement>? received = null;
        using var subscription = parameter.Subscribe(value => received = value);

        Assert.Equal(CreateSampleValues(1, 3), received);
    }

    [Fact]
    public void MemoryAreaRefresh_CalledTwiceWithSameConvertedValue_DoesNotNotifyTwice()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);
        using var parameter = CreateParameter(memoryArea, 0, 3);
        var receivedCount = 0;
        using var subscription = parameter.Subscribe(_ => receivedCount++); // +1: BehaviorSubject replays the initial (default) value

        TestHelpers.SetDeviceMemory(GetDeviceMemory(client), 4, CreateSampleValues(1, 3));
        memoryArea.Refresh(); // +1: value changed from default to sample data
        memoryArea.Refresh(); // +0: identical data, suppressed

        Assert.Equal(2, receivedCount);
    }

    [Fact]
    public void MemoryAreaRefresh_CalledTwiceWithDifferentConvertedValue_NotifiesTwice()
    {
        var client = new FakeClient();
        var memory = GetDeviceMemory(client);
        using var memoryArea = CreateMemoryArea(client, 4, 3);
        using var parameter = CreateParameter(memoryArea, 0, 3);
        var receivedCount = 0;
        using var subscription = parameter.Subscribe(_ => receivedCount++); // +1: initial replay

        TestHelpers.SetDeviceMemory(memory, 4, CreateSampleValues(1, 3));
        memoryArea.Refresh(); // +1
        TestHelpers.SetDeviceMemory(memory, 4, CreateSampleValues(2, 3));
        memoryArea.Refresh(); // +1

        Assert.Equal(3, receivedCount);
    }

    [Fact]
    public void Dispose_CompletesSubscribers()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);
        var parameter = CreateParameter(memoryArea, 0, 3);
        var completed = false;
        using var subscription = parameter.Subscribe(_ => { }, () => completed = true);

        parameter.Dispose();

        Assert.True(completed);
    }

    [Fact]
    public void Dispose_DetachesFromMemoryArea()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);
        var parameter = CreateParameter(memoryArea, 0, 3);
        parameter.Dispose();

        TestHelpers.SetDeviceMemory(GetDeviceMemory(client), 4, CreateSampleValues(1, 3));
        var exception = Record.Exception(() => memoryArea.Refresh());

        Assert.Null(exception);
    }

    [Fact]
    public void Dispose_CalledTwice_DoesNotThrow()
    {
        var client = new FakeClient();
        using var memoryArea = CreateMemoryArea(client, 4, 3);
        var parameter = CreateParameter(memoryArea, 0, 3);

        parameter.Dispose();
        parameter.Dispose();
    }
}
