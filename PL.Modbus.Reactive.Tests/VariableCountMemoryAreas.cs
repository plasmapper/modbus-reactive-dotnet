namespace PL.Modbus.Reactive.Tests;

// Memory areas whose Count is decided at runtime, standing in for a derived class that reads the device firmware version.
public sealed class VariableCoils(IClient client, ushort address, Func<ushort> count) : Coils(client, address, 0)
{
    public override ushort Count => count();
}

public sealed class VariableDiscreteInputs(IClient client, ushort address, Func<ushort> count) : DiscreteInputs(client, address, 0)
{
    public override ushort Count => count();
}

public sealed class VariableHoldingRegisters(IClient client, ushort address, Func<ushort> count) : HoldingRegisters(client, address, 0)
{
    public override ushort Count => count();
}

public sealed class VariableInputRegisters(IClient client, ushort address, Func<ushort> count) : InputRegisters(client, address, 0)
{
    public override ushort Count => count();
}
