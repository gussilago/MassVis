# Verification

The source is an initial implementation prepared in a workspace without the .NET SDK. Static checks can inspect the solution/project references, MVC route/view coverage and source structure; they cannot establish compilation or runtime behaviour. Run the following in a .NET 10 environment before treating the baseline as runnable.

- `dotnet build MassVis.sln`
- `dotnet run --project MassVis.Tests` (22 executable preview checks)
- `dotnet run --project MassVis.Web`
- Choose each role; inspect navigation and attempt a URL requiring another role.
- Disable and re-enable a non-core feature; verify its direct URL is blocked while disabled.
- Toggle a measurement method and check driver form options.
- Toggle mandatory measurement; check delivery screen indicator (no operative checkout yet).
- Add synthetic material type and verify audit entry with actor, changes and reference.
- View a page and refresh audit search; verify recorded access.
- Check responsive desktop/mobile layout. No production deployment or real data.
- Attempt running with Production environment and confirm refusal.

Outcome must be documented after actual execution.

## Initial static review

60 structural assertions passed: all project references resolve, the solution lists all projects, JSON parses, all nine F# calculation module boundaries and shared contracts are present, and the 19 feature-catalog entries match their navigation paths and server-side controller access checks. The expected preview views exist. Git staged whitespace validation passed.

The .NET build and 22 executable preview checks were not run because the .NET SDK was unavailable. No browser/runtime or security validation has been claimed.

## Calculation feature branch

Run `dotnet run --project MassVis.Tests` after building the solution. CalculationChecks adds formula, edge case, interval, validation and C#/F# integration checks. The authoring environment has no .NET runtime; compilation and execution remain pending. The calculator preview is non-persistent and uses illustrative inputs only.
