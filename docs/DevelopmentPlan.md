# Development sequence

Initial baseline is a broad, locally demonstrable structure, preceding the formal project iterations and approved scope.

1. Run and review the skeleton; prune or consolidate unnecessary classes.
2. Confirm target architecture, roles, identity, security and access to client environment.
3. Review driver and sampler workflows on site; confirm data sources and measurement options, QR/manual identification and connectivity.
4. Implement facility, source and zone registers, layout editor and database constraints.
5. Implement orders, trips, deliveries and transport documentation.
6. Implement measurement, verification and uncertainty calculations in F#.
7. Implement inventory movements, batch traceability and reconciliation.
8. Implement sampling, approvals, treatment, needs and reuse.
9. Implement capacity, limits, storage deadlines, valuation, statistics and PDF reports.
10. Implement municipal identity, record-level authorization, persistence-backed audit, backup and operational validation before production.

Use small feature branches, reviewable commits and real tests. Retain actual dates and feedback. Do not claim incomplete functionality as implemented.

Calculation branch: initial deterministic arithmetic and a non-persistent calculator preview can be built independently before the validated operational integration steps. No municipal parameters are assumed in this branch; see CalculationEngine.md.
