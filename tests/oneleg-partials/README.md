# One Leg partial closes test

Runs the One Leg partial-close logic against a fake broker (no real connection, no registry use
except a temporary `Software\DAAS_partials_test` key that it deletes). Scenarios: partial after N
seconds with an MT4 ticket change, MT5 same ticket, depth 2 and 3, only in profit, break-even (BUY and
SELL), refused partials capped at 3 and not counted as errors, minimum lot / lot step rules (a
partial under the minimum is skipped, never raised or turned into a full close), emulator mode,
unsupported session, settings round trip, hidden SL never suspended, repeated fill ignored,
disconnected trade session.

It references the built `src\bin\Release\net48\DAAS.exe`, so build DAAS first:

```powershell
.\build.ps1
dotnet run --project tests\oneleg-partials -c Release
```

Expected last line: `ALL PASSED` (exit code 0).
