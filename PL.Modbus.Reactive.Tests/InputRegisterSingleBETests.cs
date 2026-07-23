namespace PL.Modbus.Reactive.Tests;

public class InputRegisterSingleBETests : NumericParameterTests<InputRegisterSingleBE, InputRegisters, float>
{
    protected override ushort RegisterCount => 2;
    protected override InputRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override InputRegisterSingleBE CreateParameter(InputRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.InputRegisters;

    protected override IEnumerable<(List<ushort> Registers, float Value)> TestVectors
    {
        get
        {
            foreach (var value in new[] { 1.5f, -123.456f, float.MaxValue })
                yield return (TestHelpers.ToBigEndianRegisters(BitConverter.GetBytes(value)), value);
        }
    }
}
