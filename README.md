# DAAS by @MelodyTrady

Rebuilt source of the DAAS arbitrage trading application (.NET Framework 4.8, WinForms):
Hedge, Triangular, Statistical, OneLeg, Lock, MultiHedge and crypto strategies over
MT4 / MT5 / Rithmic / FIX / crypto connectors.

Compared with the original 1.71.0 binary this build:

- **removes an info-stealer** that had been injected into the distributed `DAAS.exe`
  (credential / wallet theft with HTTP exfiltration, run before the real app started);
- is rebuilt from deobfuscated source, with the obfuscator's runtime layers replaced
  (string table → `src/daas_strings.dat`, type names → `src/typemap.dat`, packed resources → `tools/`);
- fixes strategies that showed **Running** after their worker had died;
- protects saved strategies from being wiped by a failed load, with automatic `.reg` backups;
- adds **Telegram** remote control and alerts (main menu → *Telegram* → *Telegram settings…*):
  dashboard, start / stop / flatten, and a button editor for every strategy and instrument setting.

## Build

Requires the .NET SDK 8 or newer (`dotnet`). No Visual Studio needed.

```powershell
.\build.ps1                                   # -> out\DAAS.exe
.\build.ps1 -Deploy C:\path\to\DAAS-folder    # also replaces DAAS.exe there (close DAAS first)
```

`out\DAAS.exe` runs from a DAAS installation folder (it needs the connector DLLs, `daas.lic`
and the rest of the original runtime files next to it).

## Layout

| Path | What |
|------|------|
| `src/` | Application source and embedded data (`DAAS-cleaned.csproj`) |
| `src/MainForm.Telegram*.cs`, `src/TelegramControl.cs`, `src/TelegramSettingsForm.cs` | Telegram bot, settings editor, settings window |
| `lib/` | Third-party assemblies the app compiles against |
| `tools/` | Post-build resource injector (dnlib) and the extracted WinForms resources |

## Telegram

Configured from the app (*Telegram → Telegram settings…*) and stored in `telegram_config.json`
next to `DAAS.exe` — that file holds the bot token and is deliberately **not** in this repository.
Only the Telegram user IDs listed there can control DAAS; everyone else is just told their ID.
