# Portal build pipeline

CI runs at `.github/workflows/ci.yml` (owner: Integrator, Development Case tool references).

- Triggers: push and pull_request on `main`, `iteration/**`, `feature/**`, `chore/**`, `hotfix/**`.
- Jobs: `build` (restore + build the whole solution) and `test` (every `tests/**/*.csproj`).
- The workflow syncs `Portal.sln` from the `src/` and `tests/` tree before building, so a merged
  subsystem project is never disconnected from CI.
- No database service is started at Inception; the PostgreSQL 18 stand-in is added when the first
  data-backed subsystem lands.
- Stack: .NET 10 (CON-011), Razor Pages frontend (CON-012), PostgreSQL 18 (CON-013).
- CI holds no production data or credentials and never deploys (CON-015).
