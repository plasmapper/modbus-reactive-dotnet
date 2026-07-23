namespace PL.Modbus.Reactive.Tests;

internal static class TestHelpers
{
    public static void SetDeviceMemory<TElement>(TElement[] memory, ushort address, List<TElement> values)
    {
        for (int i = 0; i < values.Count; i++)
            memory[address + i] = values[i];
    }

    // Independent oracle for BE/LE register encoding: derives registers from raw bytes via BitConverter +
    // byte-array reversal, rather than mirroring the leaf classes' own bit-shift formulas.
    public static List<ushort> ToBigEndianRegisters(byte[] littleEndianBytes)
    {
        byte[] bytes = (byte[])littleEndianBytes.Clone();
        if (BitConverter.IsLittleEndian)
            Array.Reverse(bytes);

        var registers = new List<ushort>();
        for (int i = 0; i < bytes.Length; i += 2)
            registers.Add((ushort)((bytes[i] << 8) | bytes[i + 1]));
        return registers;
    }

    public static List<ushort> ToLittleEndianRegisters(byte[] littleEndianBytes)
    {
        var registers = ToBigEndianRegisters(littleEndianBytes);
        registers.Reverse();
        return registers;
    }
}
