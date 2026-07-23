namespace PL.Modbus.Reactive.Tests;

public class InputRegisterInt32LETests : NumericParameterTests<InputRegisterInt32LE, InputRegisters, int>
{
    protected override ushort RegisterCount => 2;
    protected override InputRegisters CreateMemoryArea(FakeClient client, ushort address) => new(client, address, RegisterCount);
    protected override InputRegisterInt32LE CreateParameter(InputRegisters memoryArea, ushort offset) => new(memoryArea, offset);
    protected override ushort[] GetDeviceMemory(FakeClient client) => client.InputRegisters;

    protected override IEnumerable<(List<ushort> Registers, int Value)> TestVectors
    {
        get
        {
            foreach (var value in new[] { 1, -1, int.MaxValue, int.MinValue, 0x01020304 })
                yield return (TestHelpers.ToLittleEndianRegisters(BitConverter.GetBytes(value)), value);
        }
    }
}
