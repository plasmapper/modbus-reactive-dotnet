namespace PL.Modbus.Reactive.Tests;

public class InputRegisterUInt64BETests : NumericParameterTests<InputRegisterUInt64BE, InputRegisters, ulong>
{
    protected override ushort RegisterCount => 4;
    protected override InputRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override InputRegisterUInt64BE CreateParameter(InputRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.InputRegisters;

    protected override IEnumerable<(List<ushort> Registers, ulong Value)> TestVectors
    {
        get
        {
            foreach (var value in new[] { 1UL, ulong.MaxValue, 0x89ABCDEF01234567UL })
                yield return (TestHelpers.ToBigEndianRegisters(BitConverter.GetBytes(value)), value);
        }
    }
}
