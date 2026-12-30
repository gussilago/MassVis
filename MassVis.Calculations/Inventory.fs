namespace MassVis.Calculations

module Inventory =
    // Events must already be normalized to one unit and have a known estimate.
    // Unknown quantities must be resolved or flagged by the caller, never omitted.
    // The result may be negative: a deficit is evidence of a discrepancy.
    let balance (events: InventoryEvent list) : QuantityRange =
        let applyEvent total (movement: InventoryEvent) =
            Validation.nonNegativeRange "movement.Quantity" movement.Quantity
            if movement.IsIncoming then Uncertainty.add total movement.Quantity
            else Uncertainty.subtract total movement.Quantity

        events |> List.fold applyEvent (Uncertainty.exact 0M)
