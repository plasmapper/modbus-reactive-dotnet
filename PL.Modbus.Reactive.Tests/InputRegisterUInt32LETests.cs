namespace PL.Modbus.Reactive.Tests;

public class InputRegisterUInt32LETests : NumericParameterTests<InputRegisterUInt32LE, InputRegisters, uint>
{
    protected override ushort RegisterCount => 2;
    protected override InputRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override InputRegisterUInt32LE CreateParameter(InputRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.InputRegisters;

    protected override IEnumerable<(List<ushort> Registers, uint Value)> TestVectors
    {
        get
        {
            foreach (var value in new[] { 1u, uint.MaxValue, 0x89ABCDEFu })
                yield return (TestHelpers.ToLittleEndianRegisters(BitConverter.GetBytes(value)), value);
        }
    }
}
