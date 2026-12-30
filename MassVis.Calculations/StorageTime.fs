namespace MassVis.Calculations

module StorageTime =
    // The applicable deadline must be supplied by the approved business rule.
    // Zero = due today; negative = overdue. No timezone or year-length guess.
    let remainingDays (deadline: System.DateOnly) (today: System.DateOnly) : int =
        deadline.DayNumber - today.DayNumber
