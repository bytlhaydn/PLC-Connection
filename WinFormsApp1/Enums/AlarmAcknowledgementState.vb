' Sprint 19.1: whether an operator has confirmed seeing a specific alarm
' occurrence - entirely independent of AlarmHistoryState (Active/Cleared).
' An alarm can be Active and Acknowledged, Active and NotAcknowledged,
' Cleared and Acknowledged, or Cleared and NotAcknowledged.
Public Enum AlarmAcknowledgementState

    NotAcknowledged

    Acknowledged

End Enum
