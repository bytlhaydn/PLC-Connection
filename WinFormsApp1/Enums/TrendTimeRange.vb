' Sprint 17.6: selectable time range presets for the Trend Chart's visible
' window. The first six values each map to a fixed duration counted backward
' from "now"; Custom lets the user pick an explicit Start/End pair via
' DateTimePicker controls on TrendControl's toolbar.
Public Enum TrendTimeRange

    Last30Seconds

    Last1Minute

    Last5Minutes

    Last15Minutes

    Last30Minutes

    Last1Hour

    Custom

End Enum
