' Sprint 18.1: state of one AlarmHistoryEntry. Kept as its own enum (rather
' than reusing AlarmStatus, which PLCAlarm already uses) so Alarm History
' stays a fully separate model from the live alarm engine - "The current
' Active Alarm list and Alarm History must be separate."
Public Enum AlarmHistoryState

    Active

    Cleared

End Enum
