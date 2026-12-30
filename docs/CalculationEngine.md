# Calculation engine — first implementation

The engine is a pure F# library (`MassVis.Calculations`). No database, file storage, identity, default material density, regulatory decision or UI is required by its functions. The C# business layer supplies explicitly named quantities, then the web layer displays results. The preview does not save to operational registers.

## Equations and units

| Function | Equation / behaviour | Inputs and output |
| --- | --- | --- |
| Measurement.kilogramsToTonnes | kg / 1,000 | kg → t |
| Measurement.tonnesToKilograms | t × 1,000 | t → kg |
| Measurement.litresToCubicMetres | L / 1,000 | L → m³ |
| Measurement.cubicMetresToLitres | m³ × 1,000 | m³ → L |
| Measurement.netWeight | gross − tare | Same unit on both inputs and result |
| Measurement.volumeFromFill | bed capacity × fill percentage / 100 | m³, % → m³ |
| Measurement.estimateMass | volume × supplied bulk density | m³, t/m³ → t |
| Measurement.estimateVolume | mass / supplied bulk density | t, t/m³ → m³ |
| Measurement.estimateMassRange | non-negative interval product | volume range × bulk density range → mass range |
| ZoneCapacity.estimateArea | side² × (full cells + half cells / 2) | m, counts → m² |
| ZoneCapacity.estimateVolume | area × effective usable height | m², m → m³ |
| ZoneCapacity.remainingVolume | estimated capacity − occupied volume | m³ → signed m³ |
| Inventory.balance | sum incoming − sum outgoing | One normalized unit, same for all events |
| MaterialBalance.reconcile | independent surveyed stock − recorded stock | Signed candidate adjustment; never an automatic movement |
| WasteLimits.remaining | annual permitted quantity − cumulative eligible receipts | t → signed t |
| Financial.estimateValue | quantity × price per corresponding unit | units, SEK/unit → SEK |
| Financial.estimateNetSavings | explicitly supplied avoided costs − additional costs | SEK → signed SEK |
| MaterialMatching.matches | available tonnes ≥ required tonnes | Boolean quantity check only |
| StorageTime.remainingDays | deadline day number − current day number | Calendar days; signed |

The engine uses decimal arithmetic and does not round intermediate results. Format only at the UI/report boundary. A conversion between volume and mass requires a supplied, positive bulk density: moisture, compaction, composition and measurement method can affect this input. The estimator must not infer bulk density from a material type alone.

## Uncertainty

A quantity range contains an estimate and optional lower/upper bounds. A missing bound is unknown. An exact declared quantity has both bounds equal to the estimate.

- Addition: [a.low + b.low, a.high + b.high].
- Subtraction: [a.low − b.high, a.high − b.low].
- Non-negative multiplication: [a.low × b.low, a.high × b.high].
- If a required bound is missing the resulting bound is unknown.
- This is conservative interval arithmetic, not a statistical confidence interval. There is no assumed independence, probability distribution or default measurement error.
- Unknown central measurements must be resolved or flagged before invoking the inventory engine. Do not silently skip a load or represent an unknown quantity as zero.
- For incoming/outgoing events, validate non-negative event quantities in a common unit. A negative total or lower bound is retained as a discrepancy/risk indicator.

Example: 10 t with bounds [8, 12] minus 5 t with bounds [4, 6] gives 5 t with bounds [2, 8].

## Facility and origin mapping

Origin: pickup site → designated pickup zone → material classification and representative sampling evidence. Store actual addresses or coordinates; zone boundaries are optional and to be agreed. A waste code, material type, sampling result and approval remain separate traceable data.

Destination: facility → versioned layout → storage zone → full and half grid cells, boundaries and piles. Keep base map, simplified silhouette and grid as separate presentation layers sharing a calibrated coordinate system. Grid side length in metres is required; pixels are not an area unit. A map/silhouette swap must not change the zone cells or their physical dimensions. Validate cell assignments, halves, overlaps and boundaries in the future layout business service.

Capacity uses a supplied effective usable height. Boundary types, barriers, slope, compaction and other physical constraints are not converted into default heights without approved site data. Physical capacity is different from the annual receipt limit. Removing material from a pile frees physical space but does not reduce cumulative eligible receipts counted against the annual permit.

## Demonstration

Under **Mätningar → Beräkningsmotor – förhandsvisning**, the user can change explicit demonstration values. The web controller calls the business-layer `CalculationPreviewService`, which calls F#; equations are not duplicated in the Razor view. No inventory or order is updated.

| Demonstration input | Value |
| --- | --- |
| Grid side | 5 m |
| Whole / half cells | 8 / 2 |
| Effective usable height | 2 m |
| Truck bed capacity | 12 m³ |
| Fill estimate | 75% |
| Bulk density | 1.6 t/m³ |
| Unit value | 200 SEK/t |

Expected results: 225 m², 450 m³ estimated zone volume, 9 m³ estimated load volume, 14.4 t estimated load mass and 2,880 SEK estimated load value. These are illustrative inputs, not approved defaults for any municipality or material.

## Future client inputs

Confirm scale and exact layout geometry; permitted/effective heights per boundary and site; measured bulk densities and measurement uncertainty policy; representative sampling and contamination classification; valid permit groups and annual receipt accounting; applicable storage dates, quality and need matching; and the financial cost baseline. The preliminary arithmetic does not itself enforce legal, safety, acceptance or approval rules.

## Verification

Run the existing console verification project:

```powershell
dotnet build MassVis.sln
dotnet run --project MassVis.Tests
```

The added `CalculationChecks.cs` covers the equations, boundary cases, interval direction, unknown bounds, negative discrepancies, invalid quantities and the C# / F# preview integration. The .NET runtime was unavailable in the authoring environment, so execution and compilation still require verification. The preview can be started locally with `dotnet run --project MassVis.Web`.
