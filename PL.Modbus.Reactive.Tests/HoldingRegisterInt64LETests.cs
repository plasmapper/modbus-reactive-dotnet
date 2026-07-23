namespace PL.Modbus.Reactive.Tests;

public class HoldingRegisterInt64LETests : WritableNumericParameterTests<HoldingRegisterInt64LE, HoldingRegisters, long>
{
    protected override ushort RegisterCount => 4;
    protected override HoldingRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override HoldingRegisterInt64LE CreateParameter(HoldingRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.HoldingRegisters;

    protected override IEnumerable<(List<ushort> Registers, long Value)> TestVectors
    {
        get
        {
            foreach (var value in new[] { 1L, -1L, long.MaxValue, long.MinValue, 0x0102030405060708L })
                yield return (TestHelpers.ToLittleEndianRegisters(BitConverter.GetBytes(value)), value);
        }
    }
}
