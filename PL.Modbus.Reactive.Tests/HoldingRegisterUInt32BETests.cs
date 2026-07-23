namespace PL.Modbus.Reactive.Tests;

public class HoldingRegisterUInt32BETests : WritableNumericParameterTests<HoldingRegisterUInt32BE, HoldingRegisters, uint>
{
    protected override ushort RegisterCount => 2;
    protected override HoldingRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override HoldingRegisterUInt32BE CreateParameter(HoldingRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.HoldingRegisters;

    protected override IEnumerable<(List<ushort> Registers, uint Value)> TestVectors
    {
        get
        {
            foreach (var value in new[] { 1u, uint.MaxValue, 0x89ABCDEFu })
                yield return (TestHelpers.ToBigEndianRegisters(BitConverter.GetBytes(value)), value);
        }
    }
}
