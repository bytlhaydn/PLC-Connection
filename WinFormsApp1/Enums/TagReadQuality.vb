' Sprint 22.2: only Good is reachable today - Tag Read History only ever
' persists successful reads (failed reads/timeouts/communication failures
' are never given a TagRead event at all, see PLCService.ReadAllTags), so
' there is currently no code path that could produce anything else. Kept as
' its own enum, not a plain "always Good" constant, so a future quality
' state (partial/stale) has somewhere to go without a column type change.
Public Enum TagReadQuality

    Good

End Enum
