namespace PL.Modbus.Reactive.Tests;

public class HoldingRegisterUInt64LETests : WritableNumericParameterTests<HoldingRegisterUInt64LE, HoldingRegisters, ulong>
{
    protected override ushort RegisterCount => 4;
    protected override HoldingRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override HoldingRegisterUInt64LE CreateParameter(HoldingRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.HoldingRegisters;

    protected override IEnumerable<(List<ushort> Registers, ulong Value)> TestVectors
    {
        get
        {
            foreach (var value in new[] { 1UL, ulong.MaxValue, 0x89ABCDEF01234567UL })
                yield return (TestHelpers.ToLittleEndianRegisters(BitConverter.GetBytes(value)), value);
        }
    }
}
