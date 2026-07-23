namespace PL.Modbus.Reactive.Tests;

public class FakeClientTests
{
    [Fact]
    public void ReadCoils_InitialState_ReturnsAllFalse()
    {
        var client = new FakeClient();

        Assert.Equal([false, false, false], client.ReadCoils(4, 3));
    }

    [Fact]
    public void ReadCoils_ReflectsDirectArrayMutation()
    {
        var client = new FakeClient();

        client.Coils[5] = true;

        Assert.Equal([false, true, false], client.ReadCoils(4, 3));
    }

    [Fact]
    public void WriteSingleCoil_ThenReadCoils_ReturnsWrittenValue()
    {
        var client = new FakeClient();

        client.WriteSingleCoil(5, true);

        Assert.Equal([false, true, false], client.ReadCoils(4, 3));
    }

    [Fact]
    public void WriteSingleCoil_MutatesArray()
    {
        var client = new FakeClient();

        client.WriteSingleCoil(5, true);

        Assert.Equal([false, true, false], client.Coils[4..7]);
    }

    [Fact]
    public void WriteMultipleCoils_ThenReadCoils_ReturnsWrittenValues()
    {
        var client = new FakeClient();

        client.WriteMultipleCoils(4, [true, false, true]);

        Assert.Equal([true, false, true], client.ReadCoils(4, 3));
    }

    [Fact]
    public void WriteMultipleCoils_MutatesArray()
    {
        var client = new FakeClient();

        client.WriteMultipleCoils(4, [true, false, true]);

        Assert.Equal([true, false, true], client.Coils[4..7]);
    }

    [Fact]
    public void ReadDiscreteInputs_ReflectsDirectArrayMutation()
    {
        var client = new FakeClient();

        client.DiscreteInputs[5] = true;

        Assert.Equal([false, true, false], client.ReadDiscreteInputs(4, 3));
    }

    [Fact]
    public void ReadHoldingRegisters_InitialState_ReturnsAllZero()
    {
        var client = new FakeClient();

        Assert.Equal([0, 0, 0], client.ReadHoldingRegisters(4, 3));
    }

    [Fact]
    public void ReadHoldingRegisters_ReflectsDirectArrayMutation()
    {
        var client = new FakeClient();

        client.HoldingRegisters[5] = 123;

        Assert.Equal([0, 123, 0], client.ReadHoldingRegisters(4, 3));
    }

    [Fact]
    public void WriteSingleHoldingRegister_ThenReadHoldingRegisters_ReturnsWrittenValue()
    {
        var client = new FakeClient();

        client.WriteSingleHoldingRegister(5, 123);

        Assert.Equal([0, 123, 0], client.ReadHoldingRegisters(4, 3));
    }

    [Fact]
    public void WriteSingleHoldingRegister_MutatesArray()
    {
        var client = new FakeClient();

        client.WriteSingleHoldingRegister(5, 123);

        Assert.Equal([0, 123, 0], client.HoldingRegisters[4..7]);
    }

    [Fact]
    public void WriteMultipleHoldingRegisters_ThenReadHoldingRegisters_ReturnsWrittenValues()
    {
        var client = new FakeClient();

        client.WriteMultipleHoldingRegisters(4, [1, 2, 3]);

        Assert.Equal([1, 2, 3], client.ReadHoldingRegisters(4, 3));
    }

    [Fact]
    public void WriteMultipleHoldingRegisters_MutatesArray()
    {
        var client = new FakeClient();

        client.WriteMultipleHoldingRegisters(4, [1, 2, 3]);

        Assert.Equal([1, 2, 3], client.HoldingRegisters[4..7]);
    }

    [Fact]
    public void ReadInputRegisters_ReflectsDirectArrayMutation()
    {
        var client = new FakeClient();

        client.InputRegisters[5] = 123;

        Assert.Equal([0, 123, 0], client.ReadInputRegisters(4, 3));
    }
}
