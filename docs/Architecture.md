# Architecture

## Design

One modular MVC application, one repository, role-based workspaces. C# follows the three-layer Full Stack course structure. F# provides a separate library for calculation-intensive functions. Do not introduce microservices, event buses, or database-specific dependencies without a concrete reason.

```text
MassVis.Web ──> MassVis.Business ──> MassVis.Data
     │                  │
     │                  └──────────> MassVis.Calculations (F#)
     └──> MassVis.Data (composition and contracts)
```

The Web layer maps HTTP and UI operations. Business manages workflow and authorization decisions. Data contains POCO entities, access contracts and development repositories. Calculations accept explicit inputs and return deterministic values; no authentication, database or HTTP dependencies.

The initial contracts are intentionally wider than the first implementation and may be removed or consolidated after requirements validation. There are no production data mappings or database constraints yet.

## Configuration

Administrators enable only prepared features and measurement methods, not arbitrary executable code. Feature activation and role authorization are independent; disabling a feature removes navigation and blocks its route. Audit, configuration and permissions remain available to administrators. Actual changes use POST with antiforgery protection. New material types are reference data, not code. Custom measurement descriptions can accompany the Other method; a later extensible method registry can add definitions and validation rules without altering transport design.

## Decisions awaiting municipal IT

Approved .NET version, source control and build environment, relational database, authentication and groups, file/PDF storage, external transporter accounts, permission scope per facility/order, telemetry, audit retention and integration standards.

The preview targets .NET 10 provisionally to match existing study practice. It does not import personnel, production data, real location records, pilot secrets or external integrations.
