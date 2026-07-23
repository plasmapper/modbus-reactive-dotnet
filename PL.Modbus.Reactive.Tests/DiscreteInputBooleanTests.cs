namespace PL.Modbus.Reactive.Tests;

public class DiscreteInputBooleanTests
{
    [Fact]
    public void Value_DecodesDiscreteInputState()
    {
        var client = new FakeClient();
        using var memoryArea = new DiscreteInputs(client, 4, 1);
        using var parameter = new DiscreteInputBoolean(memoryArea, 0);
        client.DiscreteInputs[4] = true;

        memoryArea.Refresh();

        Assert.True(parameter.Value);
    }
}
