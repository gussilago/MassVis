namespace MassVis.Calculations

module Financial =
    // Quantity and price must refer to the same unit. No tax, costs or price
    // assumptions are made. SEK values retain decimal precision.
    let estimateValue (quantity: decimal) (unitPriceSek: decimal) : decimal =
        Validation.nonNegative "quantity" quantity
        Validation.nonNegative "unitPriceSek" unitPriceSek
        quantity * unitPriceSek

    // Gross avoided purchase cost can be calculated using estimateValue.
    // Net savings require separately supplied, non-overlapping cost estimates.
    let estimateNetSavings (avoidedCostsSek: decimal) (additionalCostsSek: decimal) : decimal =
        Validation.nonNegative "avoidedCostsSek" avoidedCostsSek
        Validation.nonNegative "additionalCostsSek" additionalCostsSek
        avoidedCostsSek - additionalCostsSek
