namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents a method that creates updated memory data from existing memory data and a new value.
    /// </summary>
    /// <typeparam name="TMemory">The type of the memory data.</typeparam>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="memoryData">Existing memory data.</param>
    /// <param name="value">New value.</param>
    /// <returns>Patched memory data.</returns>
    public delegate TMemory Patcher<TMemory, TValue>(TMemory memoryData, TValue value);
}
