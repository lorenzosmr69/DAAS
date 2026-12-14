# One Leg order handling test

Runs the One Leg order handling against fake sessions (no real connection). Every case comes from the
JustMarkets logs of 8 to 11 December 2026:

1. MT5 trade results that end a request without execution (MARKET_CLOSED and the others) versus the ones
   that do not (accepted, on its way, executed, placed).
2. Entry refused with MARKET_CLOSED: instrument freed, Errors column, ERROR line, not sent again, not
   counted towards MaxErrors, the next signal opens normally.
3. Close refused with MARKET_CLOSED: position kept and managed, retried at most once a second, logged once,
   closed at the reopen.
4. Fill arriving while SendOrder has not returned yet: the position is managed, not lost.
5. Entry without any answer: released after 30 s, a late fill is still taken over.
6. Close without answer for 2 minutes: the right instrument is freed, trading stays on, entries pause 60 s.
7. MaxErrors on refused entries: trading switched off with an ERROR line; Stop / Start resets the counter.
8. Price gaps: the first one and its end logged, the next ones of 15 minutes in one summary line.
9. Close refused because the position is gone: removed from management ("removed externally, order
   removed"), no endless close attempts, the instrument opens again.
10. MinSpreadSlow below 0 right after Start: no exception, the log says why it does not open.
11. Filters that stop a signal over DiffToOpen (spreads, MaxDelay, TradePause, offset, trading off): one line
    with the reason, at most once a minute; nothing when there is no signal.
12. Open orders written to the registry as soon as the list changes.
13. Trade account and fast feed quotes on two threads at once: no exception.

Not covered here: taking over a position found on a real MT5 account (needs the MT5 API), check it on demo.

It references the built `src\bin\Release\net48\DAAS.exe`, so build DAAS first:

```powershell
.\build.ps1
dotnet run --project tests\oneleg-orders -c Release
```

Expected last line: `ALL PASSED` (exit code 0).
