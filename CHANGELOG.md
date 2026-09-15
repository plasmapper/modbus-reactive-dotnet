# Changelog
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.2.0] - 2026-09-15
### Added
- Variable memory area size support. Count in the memory area classes is now virtual, so that a derived class can return a number that depends on runtime client state, such as the device firmware version.

## [1.1.0] - 2026-07-23
### Added
- IDisposable support in Parameter classes.
- Asynchronous refresh and write support (RefreshAsync, SetValueAsync).
- Unit test project.

### Fixed
- Unsafe client locking in parameter writes.
- File name mismatches and duplicated doc comments in some parameter classes.
- Host-endianness-dependent conversion in Single parameter classes.
- Missing disposed check in SetValue/SetValueAsync in parameter classes.
- DistinctUntilChanged in memory area classes comparing List instances by reference instead of by content, so it never suppressed duplicate refreshes.

## [1.0.0] - 2026-05-27
Initial release.