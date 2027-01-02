## Working with IARI

For how a change is requested, labelled and reviewed in this repository, this file holds over any other guide in it.

### Requesting a change

- Every change to scope, requirements, design, code, configuration or process after its baseline is requested as a Change Request through the Change Control Manager. Nothing enters the process without a Change Request approved by the Change Control Manager.
- A change request is an SCM issue carrying the label `change-request` plus its state, severity, priority, nature and impact labels from the table below. Live state is held by SCM issue labels; the Change Request artifact is the ledger republished by the Change Control Manager.
- Whoever submits a change request declares its severity (`severity:*`) by consequence. Only the Change Control Manager assigns its priority (`priority:*`) by urgency — never inferred from severity.
- An approved change request carries `cr:approved` and an `assigned:<role-kebab>` label naming the role that executes it. Only that role executes it.
- A change request with architectural impact (`impact:architectural`) is parked with `needs-architect-review` until the Software Architect decides on it with `architect:concurs` or `architect:rejects`.
- Defects found in review or test are raised as change requests with `nature:defect` and the appropriate `severity:*` label. Review findings on artifacts are recorded by the review lenses in the Review Record, not as ad-hoc code edits.

### Labels

| Label | Means | Raised by | Read by |
|---|---|---|---|
| `change-request` | The issue is a change request. Every change request carries it. | Change Control Manager, Tester | Capsule Designer, Database Designer, Designer, Implementer, Process Engineer, Reviewer, Test Manager, Tester, Change Control Manager, Software Architect |
| `cr:new` | State of a change request: new. | Change Control Manager | nobody |
| `cr:logged` | State of a change request: logged, waiting for triage and for the decision. | Change Control Manager, Tester | Change Control Manager |
| `cr:approved` | State of a change request: approved. The role its `assigned:` label names executes it. | Change Control Manager | Capsule Designer, Database Designer, Designer, Implementer, Process Engineer, Change Control Manager |
| `cr:assigned` | State of a change request: assigned. | Change Control Manager | nobody |
| `cr:complete` | State of a change request: complete. The correction is verified and the issue is closed. | Change Control Manager | nobody |
| `cr:rejected` | State of a change request: rejected. The issue is closed. | Change Control Manager | nobody |
| `cr:hold` | State of a change request: on hold. | Change Control Manager | nobody |
| `cr:deferred-next-iteration` | State of a change request: deferred to the next iteration. | Change Control Manager | nobody |
| `cr:deferred-next-release` | State of a change request: deferred to the next release. The issue is closed. | Change Control Manager | nobody |
| `assigned:<role-kebab>` | The role that executes an approved change request, its name in kebab-case. | Change Control Manager | Capsule Designer, Database Designer, Designer, Implementer, Process Engineer |
| `severity:blocker` | Fatal: the product, its build or its integration cannot be used. | Tester, Integrator, Change Control Manager | Configuration Manager, Integrator |
| `severity:major` | A major function is not performed. | Tester, Integrator, Change Control Manager | nobody |
| `severity:minor` | The function works; a minor annoyance. | Tester, Configuration Manager, Change Control Manager | nobody |
| `severity:trivial` | Cosmetic: no function is affected. | Tester, Change Control Manager | nobody |
| `priority:critical` | Urgent (resolve immediately). Holds the release. | Change Control Manager | Change Control Manager, Reviewer, Tester |
| `priority:high` | High. Holds the release. | Change Control Manager | Change Control Manager, Reviewer, Tester |
| `priority:medium` | Normal. Does not hold the release. | Change Control Manager | Change Control Manager |
| `priority:low` | Low. Does not hold the release. | Change Control Manager | Change Control Manager |
| `nature:defect` | Nature of the change: a defect. | Tester, Configuration Manager, Integrator, Change Control Manager | Reviewer, Test Manager, Tester, Implementer |
| `nature:enhancement` | Nature of the change: an enhancement. | Integrator, Change Control Manager | nobody |
| `nature:new-feature` | Nature of the change: a new feature. | Change Control Manager | nobody |
| `nature:refactoring` | Nature of the change: a refactoring. | Change Control Manager | nobody |
| `impact:architectural` | Impact of the change: architectural. The Software Architect decides on it before it is approved. | Change Control Manager | Change Control Manager |
| `impact:local` | Impact of the change: local. | Change Control Manager | nobody |
| `impact:cross-cutting` | Impact of the change: cross-cutting. | Change Control Manager | nobody |
| `needs-architect-review` | The change request is parked until the Software Architect decides on it. | Change Control Manager | Software Architect, Change Control Manager |
| `architect:concurs` | The Software Architect concurs with the change request parked for its decision. | Software Architect | Change Control Manager |
| `architect:rejects` | The Software Architect rejects the change request parked for its decision. | Software Architect | Change Control Manager |
| `ready-for-review` | On a branch: its work is handed off for code review. | Implementer | Code Reviewer, Integrator |
| `handoff:release-notes` | The issue is the release summary of an iteration, handed off for the Release Notes. | Integrator | Deployment Manager |
| `iteration-close` | The issue is the closing summary of an iteration. | Integrator | nobody |
| `naming-violation` | A branch name breaks the naming convention. | Configuration Manager | nobody |
| `integration-regression` | A merge left the integration line or the default branch red. | Integrator | nobody |
| `integration-blocked` | A pull request the Integrator could not merge. | Integrator | nobody |
| `missing-dependency` | An artifact the integration depends on is missing. | Integrator | nobody |
| `production-break` | A merged hotfix broke the default branch after the merge. | Integrator | nobody |

### Branching and deployment

- Branch naming, the branching model, integration line, release and hotfix branches, and baseline tagging rules are defined in `docs/BRANCHING_STRATEGY.md` (owner: Configuration Manager). Branch names that break that convention are labelled `naming-violation` by the Configuration Manager.
- Packaging, environment configuration handover, deployment topology and production handover to Infrastructure are defined in `docs/DEPLOYMENT_STRATEGY.md` (owner: Deployment Manager).
- Runtime hosting is internal Windows Server only, with no cloud hosting and no access from outside the corporate network (CON-007, CON-010).
- CI runs on the hosted SCM provider for build and automated tests only (CON-008). CI never holds production data or credentials and never deploys; Infrastructure deploys and operates the portal in production (CON-008, CON-016).
- Handoff of a branch for code review is signalled with the `ready-for-review` label by the Implementer.

### Code and test conventions

Established by stakeholder declarations and the Development Case (further C# style and analyzer rules arrive with the architecture in Elaboration via `.editorconfig`, owned by the Software Architect):

- **Backend:** .NET 10 with a REST API (CON-001). Target framework moniker `net10.0`.
- **Frontend:** Razor Pages (CON-002). No client-side framework, no SPA and no client-side router. Page-level JavaScript on an already-rendered page is allowed and is required on the clocking page for offline retry (CON-002, FR-013).
- **No offline app or local caching beyond clocking retry:** no PWA, no service worker, no installable app, and no client cache of the directory or the news (Scope Statement, FR-013). Directory and news show a "no connection" message when offline (FR-013, AC-005).
- **Database:** PostgreSQL 18 — major version pinned at 18, patch level floats (CON-003). The portal database stores clockings, news, audit records and only the mapping AD user id → worker category about a person (CON-012). Employee attributes are read directly from Active Directory over LDAP on demand and never copied into the portal database (CON-006, CON-012).
- **No AD writes and no Keycloak provisioning:** never write to Active Directory or edit employee fields in the portal (CON-013, Scope Statement). Never deploy, provision, configure realms for, or host Keycloak; the portal is only an OIDC client (CON-004). Keycloak runs inside the corporate network (CON-005).
- **Configuration and secrets:** OIDC settings (issuer, client id, client secret) and LDAP settings (host, bind account, base DN) are held in configuration with placeholder values and never hard-coded in source (CON-014).
- **Stand-ins for development and test:** build and test only against a test OIDC issuer stand-in and a test LDAP directory stand-in controlled by the team — never against real Keycloak or real AD (CON-014, CON-015). Stand-in directory data includes entries with empty job title and empty extension (R001) and HR-group vs. non-HR-group users (NFR-005).
- **Authorization:** two levels only, from AD group membership via claims — HR AD group members and everybody else (NFR-005). No role matrix, permission screen or worker-category-based permission rule.
- **Audit:** write audit records for news publish, edit, unpublish and worker-category change (author + timestamp), and for clocking correction/insertion (who, when, previous value, free-text reason) (FR-005, FR-012, NFR-004). Only clocking correction/insertion stores previous value and reason. Do not build an in-portal audit view screen (NFR-004).
- **News rules:** categories are General, HR, IT, Events (FR-006). At most one news item is featured at any moment; featuring one un-features the previous one, and none featured is valid (FR-010). Unpublish hides without deleting (FR-009). No automatic featuring and no banner expiry (Scope Statement).
- **CSV export:** one calendar month in Europe/Madrid; exact columns in order `EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected`; Date ISO 8601, ClockIn/ClockOut `HH:mm` 24-hour, HoursWorked decimal with two decimals computed from recorded times and empty when clock-out is missing, Corrected `Y`/`N`; one row per employee per day with at least one clocking (FR-004).
- **UI and language:** implement `docs/inputs/employee-portal-design.html` faithfully — layout, components, states, palette and design tokens (CON-019). All user-facing text in English (CON-020). Meet AA contrast, visible focus, interactive targets >= 40px and full keyboard-only operability (NFR-006). Compatible with current Chrome and Edge (CON-011).
- **Test code ownership and location:** source lives under `src/` and test code under `tests/`. Test code is written and pushed by the Implementer; test roles (Test Manager, Test Designer, Test Analyst, Tester) design, run and judge tests and push no code (IARI Development Process). Tests verify behavior against the stand-ins, including direct-SQL checks of audit rows in PostgreSQL (NFR-004) and offline clocking retry with client timestamp and idempotency key (FR-013).

### What a review checks

- **Scope and traceability:** every requirement, use case, component and code change traces to declared identifiers (`FR-`, `NFR-`, `CON-`, `AC-`, `BG-`, `STK-`, `R`) from the Work Order or an approved Change Request. No undeclared features, screens or integrations are introduced. Cross-cutting mechanisms (authentication, audit, authorization) are not modelled as standalone use cases.
- **Baseline compliance:** the Development Case is respected — Business Modeling inactive, no optional artifact produced unless its trigger is recorded as fired, CORE ownership unchanged, canonical intensity matrix unchanged.
- **Architecture and constraints:** .NET 10 + Razor Pages without SPA/service worker (CON-001, CON-002); PostgreSQL 18 (CON-003); Keycloak consumed only as an internal OIDC client with nothing about it deployed or provisioned (CON-004, CON-005); directory read live over LDAP with no local person copy and no AD writes (CON-006, CON-012, CON-013); secrets and endpoints only in configuration (CON-014).
- **UI conformance:** views match `docs/inputs/employee-portal-design.html` in layout, components, states, palette and tokens (CON-019); text is English (CON-020); AA contrast, visible focus, >= 40px targets and keyboard-only operation verified (NFR-006).
- **Business rules and audit:** CSV columns/formats/timezone/empty-clock-out rules exact (FR-004); single-featured invariant and unpublish-without-delete hold (FR-009, FR-010); audit rows written with exactly the fields NFR-004 requires and no audit screen added; offline retry preserves client press time, deduplicates by idempotency key, stops after 5 minutes, and caches nothing for directory or news (FR-013, AC-005).
- **Tests and CI:** automated tests pass on hosted CI (CON-008); new behavior is covered by tests against the stand-ins, including empty AD job title/extension (R001) and HR vs. non-HR authorization (NFR-005). Test code is pushed only by the Implementer.
- **Change control and labels:** changes to baselined work carry an approved Change Request with correct labels from the table above and are executed only by the role named in `assigned:<role-kebab>`.
