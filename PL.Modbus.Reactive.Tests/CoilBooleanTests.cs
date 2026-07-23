namespace PL.Modbus.Reactive.Tests;

public class CoilBooleanTests
{
    [Fact]
    public void Value_DecodesCoilState()
    {
        var client = new FakeClient();
        using var memoryArea = new Coils(client, 4, 1);
        using var parameter = new CoilBoolean(memoryArea, 0);
        client.Coils[4] = true;

        memoryArea.Refresh();

        Assert.True(parameter.Value);
    }

    [Fact]
    public void SetValue_WritesAndConfirmsCoilState()
    {
        var client = new FakeClient();
        using var memoryArea = new Coils(client, 4, 1);
        using var parameter = new CoilBoolean(memoryArea, 0);

        parameter.SetValue(true);

        Assert.True(client.Coils[4]);
        Assert.True(parameter.Value);
    }
}
