namespace PL.Modbus.Reactive.Tests;

public class HoldingRegisterInt32BETests : WritableNumericParameterTests<HoldingRegisterInt32BE, HoldingRegisters, int>
{
    protected override ushort RegisterCount => 2;
    protected override HoldingRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override HoldingRegisterInt32BE CreateParameter(HoldingRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.HoldingRegisters;

    protected override IEnumerable<(List<ushort> Registers, int Value)> TestVectors
    {
        get
        {
            foreach (var value in new[] { 1, -1, int.MaxValue, int.MinValue, 0x01020304 })
                yield return (TestHelpers.ToBigEndianRegisters(BitConverter.GetBytes(value)), value);
        }
    }
}
