namespace MassVis.Calculations

module WasteLimits =
    // Apply to cumulative eligible receipts in the same permit group and year.
    // Removing stock does not reduce received tonnes. Negative means exceeded.
    let remaining (annualLimitTonnes: decimal) (receivedTonnes: decimal) : decimal =
        Validation.nonNegative "annualLimitTonnes" annualLimitTonnes
        Validation.nonNegative "receivedTonnes" receivedTonnes
        annualLimitTonnes - receivedTonnes
