# Access and audit

## Preliminary capability matrix

| Role | Access |
| --- | --- |
| Driver | Own transport workspace: pickup, delivery, measurement, QR/manual code and deviations. |
| Sampler | Sampling workspace and result registration. |
| FacilityManager | Operational management, sampling, approvals, waste limits, prices, statistics and reports. |
| ReportViewer | Statistics and reports. |
| Administrator | All active workspaces; feature settings, users and activity log. |

The five roles are provisional. Do not infer access based on a numerical clearance alone. Use explicit capabilities and object-level scope (own orders, assigned facilities, authorised records). The latter must be implemented when operational data exists.

## Implemented preview

The local development cookie contains a synthetic identity and role. A server-side feature filter checks role + activation; direct URL access is checked as well as navigation. The preview is local and is not production authentication.

Successful authenticated MVC page views, settings changes (including old/new values), preview role switches and denied feature access are recorded. Activity search filters by actor, target/type/ID, action and UTC time. Target search includes non-sensitive preview change values. Audit has no edit/delete route. The event stores a unique ID, UTC timestamp, stable preview actor ID, actor role, action, target, outcome and request correlation ID.

The preview memory repository is not durable, tamper-resistant or independently verified. It is not suitable for real audit data.

## Production design obligations

- Resolve actor from the approved authenticated identity, never from a submitted user ID.
- Log every in-scope successful access to an operational record, including report/export access, selected failed access attempts, edits, decisions, configurations and corrections.
- Use stable record IDs and explicit event type, actor, scope, timestamp, outcome and correlation. Avoid raw credentials, secrets and sensitive payloads in the audit.
- Couple business mutations and audit persistence atomically (for example one verified database transaction); decide failure handling and availability requirements.
- Restrict audit read privileges separately from operational access. Audit access itself must be auditable.
- Append-only write path, integrity controls, limited write identities, retention and archiving approved by information security and records management. Protect history from ordinary application admins.
- Define what constitutes a record view with the municipality, and test coverage; static assets and ordinary UI mechanics need not create record-level events.
- Apply object-level authorization on every read and write, not only top-level navigation.
- Establish monitoring, pagination, indexing, export controls and review workflow.
