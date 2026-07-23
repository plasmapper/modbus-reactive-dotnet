namespace PL.Modbus.Reactive.Tests;

public class InputRegisterInt16Tests : NumericParameterTests<InputRegisterInt16, InputRegisters, short>
{
    protected override ushort RegisterCount => 1;
    protected override InputRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override InputRegisterInt16 CreateParameter(InputRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.InputRegisters;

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
