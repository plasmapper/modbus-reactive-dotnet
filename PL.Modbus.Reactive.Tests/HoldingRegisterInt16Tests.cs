namespace PL.Modbus.Reactive.Tests;

public class HoldingRegisterInt16Tests : WritableNumericParameterTests<HoldingRegisterInt16, HoldingRegisters, short>
{
    protected override ushort RegisterCount => 1;
    protected override HoldingRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override HoldingRegisterInt16 CreateParameter(HoldingRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.HoldingRegisters;

    protected override IEnumerable<(List<ushort> Registers, short Value)> TestVectors
    {
        get
        {
            yield return ([1], (short)1);
            yield return ([0xFFFF], (short)-1);
            yield return ([0x7FFF], short.MaxValue);
            yield return ([0x8000], short.MinValue);
        }
    }
}
