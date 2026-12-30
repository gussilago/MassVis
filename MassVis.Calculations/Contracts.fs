namespace MassVis.Calculations

// Pure calculation input/output contracts. Units are explicit at the boundary.
type QuantityRange =
    { Value: decimal
      LowerBound: decimal option
      UpperBound: decimal option }

type InventoryEvent =
    { Quantity: QuantityRange
      IsIncoming: bool }
