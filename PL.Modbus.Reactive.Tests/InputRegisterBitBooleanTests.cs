namespace PL.Modbus.Reactive.Tests;

public class InputRegisterBitBooleanTests
{
    [Fact]
    public void Value_DecodesBitFromRegister()
    {
        var client = new FakeClient();
        using var memoryArea = new InputRegisters(client, 4, 1);
        using var parameter = new InputRegisterBitBoolean(memoryArea, 0, 2);
        client.InputRegisters[4] = 0b0000000000000101; // bits 0 and 2 set

        memoryArea.Refresh();

        Assert.True(parameter.Value);
    }
}
