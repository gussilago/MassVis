namespace MassVis.Calculations

module MaterialBalance =
    // Candidate signed adjustment = independent survey minus recorded stock.
    // This is a calculation, not an inventory mutation or automatic approval.
    let reconcile (recorded: QuantityRange) (surveyed: QuantityRange) : QuantityRange =
        Validation.nonNegativeRange "surveyed" surveyed
        Uncertainty.subtract surveyed recorded
