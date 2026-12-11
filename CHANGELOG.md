# Changelog

All notable changes to Centazio are listed here. Each release's section becomes its GitHub release notes.

## [0.3.2] - 2026-12-11

This release fixes ComparingCtlRepository so it compares the two repositories it is given instead of comparing the first one with itself.

### Fixed
- `ComparingCtlRepository` in `Centazio.Test.Lib` now compares the two repositories you pass it. Before, some map and entity change calls compared the first repository with itself, so it never reported data that was different or missing in the second repository.

## [0.3.1] - 2026-11-13

### Fixed
- `centazio` generated Azure and AWS function projects restore again: they use the package versions Centazio is built 
  and tested with, rather than the latest on nuget.org (which had moved to EF Core 11 / net11 and an incompatible 
  ApplicationInsights). Vulnerable transitive SQLite packages are pinned to their patched versions.
- `centazio` commands no longer fail when a tool writes warnings to stderr and exits successfully (eg: `az` update 
  notices).
- `centazio` no longer hangs on Linux waiting for output held open by processes `dotnet build` leaves running.
