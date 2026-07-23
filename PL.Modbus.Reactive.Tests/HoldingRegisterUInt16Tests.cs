namespace PL.Modbus.Reactive.Tests;

public class HoldingRegisterUInt16Tests : WritableNumericParameterTests<HoldingRegisterUInt16, HoldingRegisters, ushort>
{
    protected override ushort RegisterCount => 1;
    protected override HoldingRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override HoldingRegisterUInt16 CreateParameter(HoldingRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.HoldingRegisters;

    protected override IEnumerable<(List<ushort> Registers, ushort Value)> TestVectors
    {
        get
        {
            yield return ([1], (ushort)1);
            yield return ([0xFFFF], ushort.MaxValue);
            yield return ([0x8000], (ushort)32768);
        }
    }
}
