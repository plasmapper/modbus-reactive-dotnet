using PL.Reactive;

namespace PL.Modbus.Reactive.Tests;

public abstract class MemoryAreaTests<TMemoryArea, TElement>
    where TMemoryArea : IObservable<List<TElement>>, IRefreshable, IAsyncRefreshable, IDisposable
{
    protected abstract TMemoryArea Create(FakeClient client, ushort address, ushort count);
    protected abstract TMemoryArea CreateWithVariableCount(FakeClient client, ushort address, Func<ushort> count);
    protected abstract TElement[] GetDeviceMemory(FakeClient client);
    protected abstract List<TElement> CreateSampleValues(int seed, int count);

    [Fact]
    public void Constructor_AddressPlusCountExceeds0x10000_ThrowsArgumentException()
    {
        var client = new FakeClient();

        Assert.Throws<ArgumentException>(() => Create(client, 65534, 3));
    }

    [Fact]
    public void Refresh_CountZero_DoesNotNotify()
    {
        var client = new FakeClient();
        using var memoryArea = Create(client, 4, 0);
        var receivedCount = 0;
        using var subscription = memoryArea.Subscribe(_ => receivedCount++);

        memoryArea.Refresh();

        Assert.Equal(0, receivedCount);
    }

    [Fact]
    public void Refresh_CountOverridden_ReadsOverriddenCount()
    {
        var client = new FakeClient();
        TestHelpers.SetDeviceMemory(GetDeviceMemory(client), 4, CreateSampleValues(1, 5));
        using var memoryArea = CreateWithVariableCount(client, 4, () => 3);
        List<TElement>? received = null;
        using var subscription = memoryArea.Subscribe(value => received = value);

        memoryArea.Refresh();

        Assert.Equal(CreateSampleValues(1, 3), received);
    }

    [Fact]
    public void Refresh_CountOverrideChangedBetweenRefreshes_ReadsNewCount()
    {
        var client = new FakeClient();
        TestHelpers.SetDeviceMemory(GetDeviceMemory(client), 4, CreateSampleValues(1, 5));
        ushort count = 3;
        using var memoryArea = CreateWithVariableCount(client, 4, () => count);
        var received = new List<List<TElement>>();
        using var subscription = memoryArea.Subscribe(received.Add);

        memoryArea.Refresh();
        count = 5;
        memoryArea.Refresh();

        Assert.Equal(2, received.Count);
        Assert.Equal(CreateSampleValues(1, 3), received[0]);
        Assert.Equal(CreateSampleValues(1, 5), received[1]);
    }

    [Fact]
    public void Refresh_CountOverrideExceedsAddressRange_ThrowsInvalidOperationException()
    {
        var client = new FakeClient();
        using var memoryArea = CreateWithVariableCount(client, 65535, () => 2);

        Assert.Throws<InvalidOperationException>(memoryArea.Refresh);
    }

    [Fact]
    public async Task RefreshAsync_CountOverrideExceedsAddressRange_ThrowsInvalidOperationException()
    {
        var client = new FakeClient();
        using var memoryArea = CreateWithVariableCount(client, 65535, () => 2);

        await Assert.ThrowsAsync<InvalidOperationException>(() => memoryArea.RefreshAsync());
    }

    [Fact]
    public void Refresh_ReadsFromClientAtAddressAndCount()
    {
        var client = new FakeClient();
        TestHelpers.SetDeviceMemory(GetDeviceMemory(client), 4, CreateSampleValues(1, 3));
        using var memoryArea = Create(client, 4, 3);
        List<TElement>? received = null;
        using var subscription = memoryArea.Subscribe(value => received = value);

        memoryArea.Refresh();

        Assert.Equal(CreateSampleValues(1, 3), received);
    }

    [Fact]
    public async Task RefreshAsync_ReadsFromClientAtAddressAndCount()
    {
        var client = new FakeClient();
        TestHelpers.SetDeviceMemory(GetDeviceMemory(client), 4, CreateSampleValues(1, 3));
        using var memoryArea = Create(client, 4, 3);
        List<TElement>? received = null;
        using var subscription = memoryArea.Subscribe(value => received = value);

        await memoryArea.RefreshAsync();

        Assert.Equal(CreateSampleValues(1, 3), received);
    }

    [Fact]
    public void Refresh_AfterDispose_ThrowsObjectDisposedException()
    {
        var memoryArea = Create(new FakeClient(), 4, 3);
        memoryArea.Dispose();

        Assert.Throws<ObjectDisposedException>(memoryArea.Refresh);
    }

    [Fact]
    public async Task RefreshAsync_AfterDispose_ThrowsObjectDisposedException()
    {
        var memoryArea = Create(new FakeClient(), 4, 3);
        memoryArea.Dispose();

        await Assert.ThrowsAsync<ObjectDisposedException>(() => memoryArea.RefreshAsync());
    }

    [Fact]
    public void Subscribe_DoesNotReplayValueBeforeFirstRefresh()
    {
        using var memoryArea = Create(new FakeClient(), 4, 3);
        var receivedValues = new List<List<TElement>>();

        using var subscription = memoryArea.Subscribe(receivedValues.Add);

        Assert.Empty(receivedValues);
    }

    [Fact]
    public void Subscribe_MultipleSubscribers_AllReceiveRefreshedValue()
    {
        var client = new FakeClient();
        TestHelpers.SetDeviceMemory(GetDeviceMemory(client), 4, CreateSampleValues(1, 3));
        using var memoryArea = Create(client, 4, 3);
        List<TElement>? received1 = null;
        List<TElement>? received2 = null;
        using var subscription1 = memoryArea.Subscribe(value => received1 = value);
        using var subscription2 = memoryArea.Subscribe(value => received2 = value);

        memoryArea.Refresh();

        Assert.Equal(CreateSampleValues(1, 3), received1);
        Assert.Equal(CreateSampleValues(1, 3), received2);
    }

    [Fact]
    public void Subscribe_DisposedSubscription_StopsReceivingValues()
    {
        using var memoryArea = Create(new FakeClient(), 4, 3);
        var receivedCount = 0;
        var subscription = memoryArea.Subscribe(_ => receivedCount++);
        subscription.Dispose();

        memoryArea.Refresh();

        Assert.Equal(0, receivedCount);
    }

    [Fact]
    public void Refresh_CalledTwiceWithIdenticalData_DoesNotNotifyTwice()
    {
        var client = new FakeClient();
        TestHelpers.SetDeviceMemory(GetDeviceMemory(client), 4, CreateSampleValues(1, 3));
        using var memoryArea = Create(client, 4, 3);
        var receivedCount = 0;
        using var subscription = memoryArea.Subscribe(_ => receivedCount++);

        memoryArea.Refresh();
        memoryArea.Refresh();

        Assert.Equal(1, receivedCount);
    }

    [Fact]
    public void Refresh_CalledTwiceWithDifferentData_NotifiesTwice()
    {
        var client = new FakeClient();
        var memory = GetDeviceMemory(client);
        using var memoryArea = Create(client, 4, 3);
        var receivedCount = 0;
        using var subscription = memoryArea.Subscribe(_ => receivedCount++);

        TestHelpers.SetDeviceMemory(memory, 4, CreateSampleValues(1, 3));
        memoryArea.Refresh();
        TestHelpers.SetDeviceMemory(memory, 4, CreateSampleValues(2, 3));
        memoryArea.Refresh();

        Assert.Equal(2, receivedCount);
    }

    [Fact]
    public void Dispose_CompletesSubscribers()
    {
        var memoryArea = Create(new FakeClient(), 4, 3);
        var completed = false;
        using var subscription = memoryArea.Subscribe(_ => { }, () => completed = true);

        memoryArea.Dispose();

        Assert.True(completed);
    }

    [Fact]
    public void Dispose_CalledTwice_DoesNotThrow()
    {
        var memoryArea = Create(new FakeClient(), 4, 3);

        memoryArea.Dispose();
        memoryArea.Dispose();
    }
}
