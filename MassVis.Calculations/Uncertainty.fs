namespace MassVis.Calculations

module Uncertainty =
    // Exact means both bounds have explicitly been established.
    let exact (value: decimal) : QuantityRange =
        { Value = value; LowerBound = Some value; UpperBound = Some value }

    // Conservative interval arithmetic. Missing bounds remain unknown, and
    // we do not assume normal distributions or independent measurement errors.
    let add (left: QuantityRange) (right: QuantityRange) : QuantityRange =
        Validation.range "left" left
        Validation.range "right" right
        { Value = left.Value + right.Value
          LowerBound = Option.map2 (+) left.LowerBound right.LowerBound
          UpperBound = Option.map2 (+) left.UpperBound right.UpperBound }

    let subtract (left: QuantityRange) (right: QuantityRange) : QuantityRange =
        Validation.range "left" left
        Validation.range "right" right
        { Value = left.Value - right.Value
          LowerBound = Option.map2 (-) left.LowerBound right.UpperBound
          UpperBound = Option.map2 (-) left.UpperBound right.LowerBound }

    let combine (quantities: QuantityRange list) : QuantityRange =
        quantities |> List.fold add (exact 0M)

    // For non-negative quantities (e.g. volume times bulk density).
    let multiplyNonNegative (left: QuantityRange) (right: QuantityRange) : QuantityRange =
        Validation.nonNegativeRange "left" left
        Validation.nonNegativeRange "right" right
        { Value = left.Value * right.Value
          LowerBound = Option.map2 (*) left.LowerBound right.LowerBound
          UpperBound = Option.map2 (*) left.UpperBound right.UpperBound }
