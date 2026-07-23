namespace PL.Modbus.Reactive.Tests;

public class InputRegisterUInt16Tests : NumericParameterTests<InputRegisterUInt16, InputRegisters, ushort>
{
    protected override ushort RegisterCount => 1;
    protected override InputRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override InputRegisterUInt16 CreateParameter(InputRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.InputRegisters;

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
