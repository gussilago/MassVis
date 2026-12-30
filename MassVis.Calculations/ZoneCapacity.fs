namespace MassVis.Calculations

module ZoneCapacity =
    // Grid cell counts must come from non-overlapping, validated assignments.
    let estimateArea (cellSideMetres: decimal) (fullCells: int) (halfCells: int) : decimal =
        Validation.positive "cellSideMetres" cellSideMetres
        Validation.nonNegativeCount "fullCells" fullCells
        Validation.nonNegativeCount "halfCells" halfCells
        let cellArea = cellSideMetres * cellSideMetres
        cellArea * (decimal fullCells + decimal halfCells / 2M)

    // Effective height is an external, already calibrated average usable height.
    // Wall kind, slopes, setbacks and other physical constraints are not inferred.
    let estimateVolume (areaSquareMetres: decimal) (effectiveHeightMetres: decimal) : decimal =
        Validation.nonNegative "areaSquareMetres" areaSquareMetres
        Validation.nonNegative "effectiveHeightMetres" effectiveHeightMetres
        areaSquareMetres * effectiveHeightMetres

    // Signed remaining capacity: negative means occupied volume exceeds capacity.
    let remainingVolume (capacityCubicMetres: decimal) (occupiedCubicMetres: decimal) : decimal =
        Validation.nonNegative "capacityCubicMetres" capacityCubicMetres
        Validation.nonNegative "occupiedCubicMetres" occupiedCubicMetres
        capacityCubicMetres - occupiedCubicMetres
