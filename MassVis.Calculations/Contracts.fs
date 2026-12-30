namespace MassVis.Calculations

// All three values must use the same unit. None means a bound is unknown,
// not that the estimate is exact. Use Uncertainty.exact for a known exact value.
type QuantityRange =
    { Value: decimal
      LowerBound: decimal option
      UpperBound: decimal option }

type InventoryEvent =
    { Quantity: QuantityRange
      IsIncoming: bool }

module internal Validation =
    let nonNegative parameter (value: decimal) =
        if value < 0M then invalidArg parameter "Value must be non-negative."

    let positive parameter (value: decimal) =
        if value <= 0M then invalidArg parameter "Value must be greater than zero."

    let percentage parameter (value: decimal) =
        if value < 0M || value > 100M then
            invalidArg parameter "Percentage must be between 0 and 100."

    let nonNegativeCount parameter (count: int) =
        if count < 0 then invalidArg parameter "Count must be non-negative."

    let range parameter (quantity: QuantityRange) =
        match quantity.LowerBound with
        | Some lower when lower > quantity.Value ->
            invalidArg parameter "Lower bound must not exceed the estimate."
        | _ -> ()

        match quantity.UpperBound with
        | Some upper when upper < quantity.Value ->
            invalidArg parameter "Upper bound must not be below the estimate."
        | _ -> ()

    let nonNegativeRange parameter (quantity: QuantityRange) =
        range parameter quantity
        nonNegative parameter quantity.Value
        quantity.LowerBound |> Option.iter (nonNegative parameter)
        quantity.UpperBound |> Option.iter (nonNegative parameter)
