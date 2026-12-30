# Preliminary domain model

## Lifecycle
Plan need and pickup zone → attach relevant samples and approvals → create transport order → individual transport trips with pickup and delivery → record quantity and its evidential source → place traceable material batches in piles → stock movements, treatment, independent stock surveys and adjustments → reuse or other removal → reports and economic follow-up.

## Relationships

| Area | Relationships |
| --- | --- |
| Facilities | Facility 1:N FacilityLayout and StorageZone; StorageZone 1:N ZoneCell, ZoneBoundary, ZoneMaterialType and Pile. Grid dimensions, cell size, halves and boundaries are provisional. |
| Source | PickupSite 1:N PickupZone; zone links to samples, sampling requirements and transport orders. |
| Orders | TransportOrder 1:N TransportTrip; each trip has driver, vehicle, actual origin and destination. Delivery links to trip where applicable; direct product receipt can be separate. |
| Inventory | Delivery → MaterialBatch; pile contains quantities through StockMovement. BatchSource links derived batches to previous batches. Treatment generates documented lineage. |
| Measurement | Separate Measurement can target one trip, delivery, movement or inventory survey. Retain method, quantity, unit, bounds, quality, verification, source, who and when. A revised measurement points to the one it supersedes; do not overwrite history. |
| Survey | Pile → InventorySurvey → measurement and potential InventoryAdjustment with reason/approval; a survey is not an extra delivery. |
| Quality | Sample links to source zone, pile or batch; SampleResult 1:N per sample. SamplingRequirement references representative evidence or risk assessment. Approval records decisions; Attachment links supporting documents. |
| Limits | WasteLimit can cover multiple WasteCodes via WasteLimitCode, by facility and calendar year. Waste code and material type are separate concepts. |
| Needs and reuse | Need links to material and destination project; Reuse links to an outward StockMovement and applicable historical material price. |
| Administration | UserProfile will link to approved identity subject. FeatureSetting, MeasurementMethodSetting and WorkflowSetting govern configuration. AuditEntry is a separate immutable event. |

One zone can provisionally reference multiple identifiable piles. Confirm the real physical separation and how withdrawals from mixed piles are attributed before database implementation.

## Business rules to validate

- Waste transport documentation is required; ordinary purchased product stock movements may be simpler.
- Product status from received waste requires the authorised need-based or treatment workflow.
- Preserve individual load and batch lineage even when materials are combined.
- Attestation, representative sample/risk assessment and sampling classification must be defined with the client. A sampler registers data; approval rights are separate.
- Calculate inventory from movements, including verified adjustments. Unknown quantities remain unknown.
- Measurement methods are selectable and configurable. Mandatory measurement before completing delivery is a business configuration; validation is planned.
- Quantity uncertainty is a first-class value. Do not convert volume to mass without a traceable density assumption.
- Annual facility waste limits are independent from physical storage capacity; allow shared limits.
- Storage deadlines depend on purpose and applicable conditions. Confirm the current business rules before coding regulatory logic.
- Distinguish estimated inventory value from estimated realised reuse savings. Capture relevant historical unit price; handle non-mass units explicitly. Confirm cost baseline and treatment/transport costs before reporting net savings.
- PDF and on-screen report should use the same report data and access rules.

The first pure mathematical engine is implemented on the calculation feature branch; see CalculationEngine.md. No operational rule enforcement, persistence, approval or stock mutation is activated by these functions.
