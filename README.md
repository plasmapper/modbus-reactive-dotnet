# Reactive Extensions for Modbus Client Library for .NET
Reactive extensions for the [PL.Modbus](https://github.com/plasmapper/modbus-dotnet) client library: observable memory areas and typed observable parameters bound to Modbus coils, discrete inputs, holding registers and input registers.

## Features
1. **Observable memory areas** (`Coils`, `DiscreteInputs`, `HoldingRegisters`, `InputRegisters`) — expose a contiguous block of device memory as an `IObservable<List<bool>>` / `IObservable<List<ushort>>`.
2. **Observable typed parameters** bound to a single value (or bit) within a memory area — e.g. `HoldingRegisterInt32BE`, `HoldingRegisterSingleLE`, `CoilBoolean`, `HoldingRegisterBitBoolean` — covering `Int16`/`UInt16`/`Int32`/`UInt32`/`Int64`/`UInt64`/`Single`/`Double`/`bool` in both big-endian (`BE`) and little-endian (`LE`) register order where applicable.
3. Parameters can be **written** (`SetValue`) as well as read, with the write and the confirming re-read executed as one atomic Modbus session.
4. Every memory area also supports **asynchronous refresh** (`RefreshAsync`), and every writable parameter also supports **asynchronous writes** (`SetValueAsync`) - both accepting a `CancellationToken`.
5. **Variable memory area size** - `Count` is virtual in every memory area class, so a derived class can return a size that depends on runtime client state, such as the device firmware version.

## Memory area refresh
Memory areas and parameters only produce a new value when you call `Refresh()` (or `RefreshAsync()`) on the memory area — there is no built-in polling timer. This is intentional: Modbus round trips are comparatively slow, so this library leaves the polling strategy (interval, threading, which areas to refresh and how often) entirely up to you instead of imposing one.