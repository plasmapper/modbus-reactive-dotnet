namespace PL.Modbus.Reactive.Tests;

internal static class TestHelpers
{
    public static void SetDeviceMemory<TElement>(TElement[] memory, ushort address, List<TElement> values)
    {
        for (int i = 0; i < values.Count; i++)
            memory[address + i] = values[i];
    }
}
