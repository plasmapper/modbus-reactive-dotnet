namespace PL.Modbus.Reactive.Tests;

public class InputRegisterDoubleBETests : NumericParameterTests<InputRegisterDoubleBE, InputRegisters, double>
{
    protected override ushort RegisterCount => 4;
    protected override InputRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override InputRegisterDoubleBE CreateParameter(InputRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.InputRegisters;

    protected override IEnumerable<(List<ushort> Registers, double Value)> TestVectors
    {
        get
        {
            foreach (var value in new[] { 2.5, -123.456, double.MaxValue })
                yield return (TestHelpers.ToBigEndianRegisters(BitConverter.GetBytes(value)), value);
        }
    }
}
