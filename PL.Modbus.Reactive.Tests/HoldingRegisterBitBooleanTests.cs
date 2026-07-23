namespace PL.Modbus.Reactive.Tests;

public class HoldingRegisterBitBooleanTests
{
    [Fact]
    public void Value_DecodesBitFromRegister()
    {
        var client = new FakeClient();
        using var memoryArea = new HoldingRegisters(client, 4, 1);
        using var parameter = new HoldingRegisterBitBoolean(memoryArea, 0, 2);
        client.HoldingRegisters[4] = 0b0000000000000101; // bits 0 and 2 set

        memoryArea.Refresh();

        Assert.True(parameter.Value);
    }

    [Fact]
    public void SetValue_SettingBit_PreservesOtherBits()
    {
        var client = new FakeClient();
        client.HoldingRegisters[4] = 0b0000000000001010; // bits 1 and 3 set
        using var memoryArea = new HoldingRegisters(client, 4, 1);
        using var parameter = new HoldingRegisterBitBoolean(memoryArea, 0, 2);

        parameter.SetValue(true);

        Assert.Equal(0b0000000000001110, client.HoldingRegisters[4]); // bits 1, 2, 3 set
        Assert.True(parameter.Value);
    }

    [Fact]
    public void SetValue_ClearingBit_PreservesOtherBits()
    {
        var client = new FakeClient();
        client.HoldingRegisters[4] = 0b0000000000001110; // bits 1, 2, 3 set
        using var memoryArea = new HoldingRegisters(client, 4, 1);
        using var parameter = new HoldingRegisterBitBoolean(memoryArea, 0, 2);

        parameter.SetValue(false);

        Assert.Equal(0b0000000000001010, client.HoldingRegisters[4]); // bits 1, 3 remain set, bit 2 cleared
        Assert.False(parameter.Value);
    }
}
