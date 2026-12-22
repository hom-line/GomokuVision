# GomokuVision v0.4.0 Portable candidate

This is an isolated Windows x64 candidate, not a published Release. The existing v0.3.9 source Release remains frozen.

Build on Windows with .NET 10 SDK and Python 3 (build tools only):
```powershell
pwsh -File scripts/Build-Portable-Windows.ps1 -OutputDirectory C:\Temp\GomokuVision-candidate
```
The candidate executable embeds the runtime, native libraries, self-authored video and reference results. Python/MATLAB and multi-engine benchmark controls are disabled in the standalone edition; the source distribution retains them. Startup extracts demo assets to a unique per-process LocalAppData directory and removes them on normal exit. Output results are separate.

The build gate checks a single executable, SHA-256, first/middle/last frame decoding, WPF initialization, and 41-move C# recognition (961 read / 161 sampled). It launches with Python and dotnet removed from PATH outside the source tree. This is not a clean-VM or interactive GUI acceptance; verify on clean Windows x64 before public release. Native dependency license notices found in the restored packages are embedded; complete redistribution review and code signing remain separate release gates. No existing release or tag is updated by this workflow.
