namespace PL.Modbus.Reactive.Tests;

public class HoldingRegisterSingleLETests : WritableNumericParameterTests<HoldingRegisterSingleLE, HoldingRegisters, float>
{
    protected override ushort RegisterCount => 2;
    protected override HoldingRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override HoldingRegisterSingleLE CreateParameter(HoldingRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.HoldingRegisters;

    protected override IEnumerable<(List<ushort> Registers, float Value)> TestVectors
    {
        get
        {
            foreach (var value in new[] { 1.5f, -123.456f, float.MaxValue })
                yield return (TestHelpers.ToLittleEndianRegisters(BitConverter.GetBytes(value)), value);
        }
    }
}
