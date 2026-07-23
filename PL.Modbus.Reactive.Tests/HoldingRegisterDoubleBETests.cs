namespace PL.Modbus.Reactive.Tests;

public class HoldingRegisterDoubleBETests : WritableNumericParameterTests<HoldingRegisterDoubleBE, HoldingRegisters, double>
{
    protected override ushort RegisterCount => 4;
    protected override HoldingRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override HoldingRegisterDoubleBE CreateParameter(HoldingRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.HoldingRegisters;

    protected override IEnumerable<(List<ushort> Registers, double Value)> TestVectors
    {
        get
        {
            foreach (var value in new[] { 2.5, -123.456, double.MaxValue })
                yield return (TestHelpers.ToBigEndianRegisters(BitConverter.GetBytes(value)), value);
        }
    }
}
