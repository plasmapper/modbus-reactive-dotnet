namespace PL.Modbus.Reactive.Tests;

public class InputRegisterInt64LETests : NumericParameterTests<InputRegisterInt64LE, InputRegisters, long>
{
    protected override ushort RegisterCount => 4;
    protected override InputRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override InputRegisterInt64LE CreateParameter(InputRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.InputRegisters;

    protected override IEnumerable<(List<ushort> Registers, long Value)> TestVectors
    {
        get
        {
            foreach (var value in new[] { 1L, -1L, long.MaxValue, long.MinValue, 0x0102030405060708L })
                yield return (TestHelpers.ToLittleEndianRegisters(BitConverter.GetBytes(value)), value);
        }
    }
}
