# Developing on Windows

Date: 2026-12-26

Operational guidance for a Windows workstation. Everything here is about the developer's machine;
the test rules live in `testing.md` and the gates in `quality-gates.md`.
A fresh worktree is prepared as `quality-gates.md` describes before its first gate.

This is the text of [opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet/blob/72178a459b0d0f749d11633bcba3330175e075e4/docs/engineering/developing-on-windows.md),
without what is about its server.

## Native AOT publishing

The native program publishes with ILCompiler, which links with the platform
linker: a workstation needs the Visual Studio Build Tools workload "Desktop development with C++"
(MSVC and a Windows SDK). Without it the publish fails with "Platform linker not found".

With the Visual Studio 2026 Build Tools, ILCompiler finds the linker through `VsDevCmd.bat`, which
calls `vswhere.exe` by its bare name from the Visual Studio Installer folder. A native AOT publish run by hand, from a
shell that sets `NoDefaultCurrentDirectoryInExePath` and has no Installer folder on `PATH`, fails
with "'vswhere.exe' is not recognized" inside the linker command and then MSB3073: put
`C:\Program Files (x86)\Microsoft Visual Studio\Installer` on that process's `PATH` rather than
clearing the variable.

## Driving WSL from a Windows shell

Put the WSL side in a script file and run it as `MSYS_NO_PATHCONV=1 wsl.exe -- bash
/mnt/c/<path>.sh` — Git Bash otherwise mangles the quoting and rewrites `/tmp` paths into Windows
ones.

Clone into the WSL filesystem instead of reusing the Windows checkout over `/mnt/<drive>`: one
shared `tools/jscpd/node_modules` holds the platform package of whichever OS installed last,
so the two installs clobber each other's binary.

## Only in this repository

CI publishes the native program on Linux only. A result from Windows is evidence that CI does not have; say so in the pull
request.

## Left out, and why

| Rule of opencode-sdk-dotnet | Why not here |
|---|---|
| The machine-wide opencode configuration, provider variables, live legs against a server in WSL, stopping it by pattern, the switch for another Bun | No server |
| The packed-consumer fixture that sets `PATH` itself | The packed consumer here is not published as a native program |
