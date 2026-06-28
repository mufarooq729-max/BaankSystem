# BaankSystem

BaankSystem is a Windows Forms (WinForms) banking/management desktop application written in C# (.NET Framework 4.7.2).

## Summary
- Project type: WinForms desktop application
- Target framework: .NET Framework 4.7.2
- Startup: `Program.Main` launches `Form1` (main UI)

## Requirements
- Windows
- Visual Studio (2017/2019/2022) with .NET desktop development workload OR MSBuild with .NET Framework 4.7.2 developer pack

## Build
- Open the solution `BaankSystem.sln` in Visual Studio and build (Debug/Release).
- Or build from the command line using MSBuild:

```powershell
msbuild BaankSystem.sln /p:Configuration=Debug
```

## Run
- From Visual Studio: Start debugging (F5) or Start without debugging (Ctrl+F5).
- Or run the built executable:

```
bin\Debug\BaankSystem.exe
```

## Important files
- [BaankSystem.csproj](BaankSystem.csproj#L1-L40) — project configuration and target framework
- [Program.cs](Program.cs#L1-L40) — application entry point (starts `Form1`)
- UI forms: `Form1.cs`, `Main.cs`, `Dashboard.cs`, `Account.cs`, `Customer.cs`, `Employee.cs`, `Transaction.cs`, `LOANS.cs`
- `App.config` — application configuration
- `Properties\Resources.resx` and `Properties\Settings.settings` — resources and settings

## Notes
- This is a full .NET Framework (non-SDK-style) project; the `dotnet` CLI may not build it unless using MSBuild or Visual Studio.
- If you want, I can: build the solution, run the executable, or add a minimal contributing section.

---
Generated on 2026-06-28 by assistant.