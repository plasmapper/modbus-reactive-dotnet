namespace PL.Modbus.Reactive.Tests;

public class HoldingRegisterDoubleLETests : WritableNumericParameterTests<HoldingRegisterDoubleLE, HoldingRegisters, double>
{
    protected override ushort RegisterCount => 4;
    protected override HoldingRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override HoldingRegisterDoubleLE CreateParameter(HoldingRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.HoldingRegisters;

    protected override IEnumerable<(List<ushort> Registers, double Value)> TestVectors
    {
        get
        {
            foreach (var value in new[] { 2.5, -123.456, double.MaxValue })
                yield return (TestHelpers.ToLittleEndianRegisters(BitConverter.GetBytes(value)), value);
        }
    }
}
