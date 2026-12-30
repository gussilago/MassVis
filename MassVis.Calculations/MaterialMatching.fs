namespace MassVis.Calculations

module MaterialMatching =
    // Quantity sufficiency only. This does not certify material quality,
    // approvals, eligibility, waste classification or suitability for a project.
    let matches (availableTonnes: decimal) (requiredTonnes: decimal) : bool =
        Validation.nonNegative "availableTonnes" availableTonnes
        Validation.nonNegative "requiredTonnes" requiredTonnes
        availableTonnes >= requiredTonnes
