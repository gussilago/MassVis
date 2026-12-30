namespace MassVis.Calculations

module Measurement =
    let kilogramsToTonnes (kilograms: decimal) : decimal =
        Validation.nonNegative "kilograms" kilograms
        kilograms / 1000M

    let tonnesToKilograms (tonnes: decimal) : decimal =
        Validation.nonNegative "tonnes" tonnes
        tonnes * 1000M

    let litresToCubicMetres (litres: decimal) : decimal =
        Validation.nonNegative "litres" litres
        litres / 1000M

    let cubicMetresToLitres (cubicMetres: decimal) : decimal =
        Validation.nonNegative "cubicMetres" cubicMetres
        cubicMetres * 1000M

    // Gross and tare must use the same unit.
    let netWeight (grossWeight: decimal) (tareWeight: decimal) : decimal =
        Validation.nonNegative "grossWeight" grossWeight
        Validation.nonNegative "tareWeight" tareWeight
        if tareWeight > grossWeight then invalidArg "tareWeight" "Tare cannot exceed gross weight."
        grossWeight - tareWeight

    // Fill percentage estimates occupied bed volume, not mass.
    let volumeFromFill (capacityCubicMetres: decimal) (fillPercentage: decimal) : decimal =
        Validation.positive "capacityCubicMetres" capacityCubicMetres
        Validation.percentage "fillPercentage" fillPercentage
        capacityCubicMetres * (fillPercentage / 100M)

    // Density is a supplied bulk density, not a hard-coded material constant.
    let estimateMass (volumeCubicMetres: decimal) (densityTonnesPerCubicMetre: decimal) : decimal =
        Validation.nonNegative "volumeCubicMetres" volumeCubicMetres
        Validation.positive "densityTonnesPerCubicMetre" densityTonnesPerCubicMetre
        volumeCubicMetres * densityTonnesPerCubicMetre

    let estimateVolume (massTonnes: decimal) (densityTonnesPerCubicMetre: decimal) : decimal =
        Validation.nonNegative "massTonnes" massTonnes
        Validation.positive "densityTonnesPerCubicMetre" densityTonnesPerCubicMetre
        massTonnes / densityTonnesPerCubicMetre

    // An interval can include uncertain density as well as uncertain volume.
    let estimateMassRange (volumeCubicMetres: QuantityRange) (densityTonnesPerCubicMetre: QuantityRange) : QuantityRange =
        Validation.positive "densityTonnesPerCubicMetre" densityTonnesPerCubicMetre.Value
        Uncertainty.multiplyNonNegative volumeCubicMetres densityTonnesPerCubicMetre
