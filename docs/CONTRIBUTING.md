## Working with IARI

For how a change is requested, labelled and reviewed in this repository, this file holds over any other guide in it.

### 1. Requesting a change

A change enters this repository as an issue labelled `change-request`, raised by the Change Control Manager or by a Tester. The issue is the live state machine of the change: its `cr:` label is its state, its `assigned:<role-kebab>` label names the role that executes it once approved, and its severity and priority labels record the two independent axes — severity declared by whoever submits the change, priority assigned by the Change Control Manager alone. The Change Request artifact is the ledger that lists the open changes and their owner role.

The labels in use in this repository:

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
| `priority:medium` | Normal. Does not hold the release. | Change Control Manager | Change Control Manager, Reviewer, Tester |
| `priority:low` | Low. Does not hold the release. | Change Control Manager | Change Control Manager |
| `nature:defect` | Nature of the change: a defect. | Tester, Configuration Manager, Integrator, Change Control Manager, IARI | Reviewer, Test Manager, Tester, Implementer |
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
| `self-audit` | IARI's self-audit found that a role broke a process invariant. | IARI | IARI |
| `process-defect` | A defect of the process: a role broke one of its invariants. | IARI | nobody |

### 2. Branching and deployment

The branching rules are the Branching Strategy, `docs/BRANCHING_STRATEGY.md`, owned by the Configuration Manager. The deployment rules are the Deployment Strategy, `docs/DEPLOYMENT_STRATEGY.md`, owned by the Deployment Manager. This file states neither; read them there.

### 3. Code and test conventions

The conventions the architecture baseline fixes. Each names the section it comes from; the section is the authority and this list is not a restatement of its content.

- **Pinned stack** — `.NET 10` with a REST API (CON-011), Razor Pages (CON-012: no client-side framework, no client-side router; a page-level script on an already-rendered page is Razor Pages as normal), PostgreSQL 18 with the major pinned and the patch level floating (CON-013), current versions of Chrome and Edge (NFR-006). Source: Software Architecture Document, § Architectural Goals and Constraints — Technology baseline (pinned).
- **Libraries** — the three the declared mechanisms resolve to, inside the .NET 10 pin: `Microsoft.AspNetCore.Authentication.OpenIdConnect` 10.0.0 (OIDC client), `System.DirectoryServices.Protocols` 10.0.0 (LDAP read), Npgsql 10.0.0 with `Microsoft.Extensions.Configuration` (PostgreSQL access). Nothing else is added to the stack; a new dependency is a Change Request, not an implementation detail. Source: Software Architecture Document, § Architectural Goals and Constraints — Technology baseline (pinned).
- **Source layout** — `src/Portal.Web` (Razor Pages and the one page-level script `wwwroot/js/clocking-retry.js`), `src/Portal.Api` (.NET 10 REST API handlers), `src/Portal.Domain` (rules and the closed value lists), `src/Portal.Infrastructure` (LDAP adapter, OIDC authentication, Npgsql persistence, audit writer, host), `tests/` (unit, integration against the stand-ins, acceptance), and `deploy/sql/` (schema migrations — `0001_baseline.sql` today; it sits outside the `src/` + `tests/` build tree and is the only source artefact kept there). Source: Software Architecture Document, § Implementation View and § Implementation View — Source-tree conventions.
- **One application, one process** — the Razor Pages UI and the REST API are one ASP.NET Core application, one deployment unit, request-scoped. No scheduler, no background worker, no queue, no sync job. Source: Software Architecture Document, § Process View and ADR-001.
- **Dependencies only through interfaces** — a component calls another component through the interface the Logical view declares (INT-001..INT-011), never through its concrete types; a screen's boundary class calls a component interface and never reaches the Audit Trail, AD Directory Gateway or Portal Store directly; the AD Directory Gateway is the only code that speaks to Active Directory; the Portal Store is the only code that speaks SQL. Source: Software Architecture Document, § Logical View — Dependency rules; Design Model, § Boundary Classes and Navigation Map.
- **Class inventory and interfaces** — a design class is one of the sixteen of the Design Model inventory, CLS-012..CLS-027; each service class implements the one interface of its component (INT-001..INT-010), and INT-011 is the endpoint COMP-012 offers and the host implements, carrying no design class; a view calls an interface and never a service class; a class the inventory does not name is a design change. Source: Design Model, § Design Overview, § Design classes — inventory; § Interface Contracts.
- **Design guidelines** — the Implementer holds to the Software Architecture Document's design guidelines: identity and HR level resolved once by the Identity and Authorisation component and enforced server-side; no employee table, no cache of AD fields ever; invariants are store constraints, not a check in one handler; never update or delete a clocking row or an audit row; an audited change and its audit row share one transaction; a calendar date is resolved in Europe/Madrid at accept time and stored; closed lists are enums plus a store check constraint, not tables; an absent value is empty, never a zero and never a default; OIDC and LDAP settings are placeholders in configuration, never in code. Source: Software Architecture Document, § Logical View — Design guidelines.
- **The ordinary clocking press writes no audit row** — the stored row carries who and when; the Audit Trail is appended only by news publish, edit and unpublish, worker-category change, and HR clocking correction or insertion, always inside the transaction of the change. Source: Software Architecture Document, § Process View — The transaction boundary of each write path; Design Model, § Interface Contracts INT-008.
- **Audit rows carry their subject** — an audit row names the item or the person it is about (`subject_news_item_id`, `subject_ad_user_id`, `subject_calendar_date`), and `previous_value` and `reason` are populated for `ClockingCorrected` only, never for the other four events. Source: Design Model, § Design Packages and Classes — Physical schema, TBL-004 audit_record; § Interface Contracts INT-008.
- **Legal transitions** — the two state machines of the Design Model, the `NewsItem` lifecycle and the employee clocking day, are the reference for every state change: an unpublished item is terminal and has no delete, and a corrected day only ever gains a new row superseding the effective one. Source: Design Model, § Design Packages and Classes — State machines.
- **Persistence** — explicit SQL through Npgsql over one connection pool: no ORM change tracker across requests, no second-level cache, lazy loading nowhere. Four record families in four tables (`clocking_record`, `news_item`, `worker_category_link`, `audit_record`) and no employee table. Source: Design Model, § O/R mapping; Software Architecture Document, § Logical View — Design guidelines.
- **Store access** — every read and write of a record family goes through the repository interface of `IPortalStore` — `IClockingRepository`, `INewsRepository`, `ICategoryRepository`, `IAuditRepository` — and an audited write path opens its transaction with `INT-010 BeginTransactionAsync()` and passes it to `INT-008 AppendAsync(entry, tx)`. Source: Design Model, § Interface Contracts INT-008 and INT-010, § Design classes — Portal Data Store.
- **Column mapping** — a property maps to its snake_case column without a prefix; the closed lists are stored as text and mapped explicitly in code (no PostgreSQL enum type, no lookup table); `DateTimeOffset` is written in UTC and read at offset 0; `DateOnly` is not converted at the mapping layer. Source: Design Model, § O/R mapping.
- **Physical schema, migrations and privileges** — table, key, index, constraint and foreign-key names follow the convention of the physical schema (`<table>_pk`, `ux_<table>_<what>`, `ix_<table>_<what>`, `ck_<table>_<rule>`, `fk_<table>_<target>`), and the two triggers of that schema are `trg_<table>_<what>` (`trg_clocking_record_guard`, `trg_news_item_featured_clear`). An index exists for one named access path and nothing is indexed on speculation. The schema changes by a numbered forward migration `NNNN_<name>.sql` with its inverse `NNNN_<name>_down.sql`, applied once and recorded in `schema_migration`; `0001_baseline` is the only script before go-live (CON-018), and a later migration alters an existing table only additively. Privileges belong to the application role `portal_app`: `SELECT, INSERT` on `clocking_record` and on `audit_record`, no `DELETE` on `news_item`, and `DELETE` only on `worker_category_link` for a cleared category. Source: Design Model, § Design Packages and Classes — Physical schema, Index strategy, Baseline migration, Triggers and privileges.
- **Hosting** — the process listens on the one internal HTTPS endpoint of COMP-012 (`INT-011`), bound to the internal corporate network; no second listener and no external binding exists. Source: Software Architecture Document, § Logical View — COMP-012, § Deployment View; Design Model, § Interface Contracts INT-011.
- **UI** — `docs/inputs/employee-portal-design.html` is mandatory and authoritative for the visual layer (CON-019); English UI addressing two actors on screen, Employee and HR Administrator (NFR-009); at least AA contrast, visible focus, targets of at least 40px, full keyboard operability (NFR-008); the category vocabularies are the closed lists of CON-005 and CON-021, never abridged or extended; no screen exists for an excluded capability (archive, delete, audit view, permission screen, category administration, employee edit, self-service correction). Source: Design Model, § Boundary Classes and Navigation Map — UI Patterns.
- **Time** — timestamps stored in UTC and displayed in Europe/Madrid (CON-008); the calendar date is a stored column. Source: Software Architecture Document, § Architectural Goals and Constraints — SS-04.
- **Tests** — a test case traces to the use case it verifies and covers that use case's alternative flows; every adapter is exercised against the team's stand-ins (CON-017), never the real Keycloak or AD; the 5-minute clocking retry and duplicate rejection of AC-005 is covered by a test case; a test lives in one of the test areas the Implementation View names — unit over the domain rules, integration over the store on an ephemeral PostgreSQL 18, the CON-017 stand-ins, the page-script harness, acceptance over AC-001..AC-005. A threshold a human measures on the corporate network names that human round as its evidence source rather than claiming it from CI. Source: Development Case, § Artifacts and Templates; Software Architecture Document, § Implementation View.
- **Stand-ins are services the adapter binds to** — a stand-in is a service the real adapter binds to over its own protocol (a directory reachable over TCP, a test OIDC issuer, an ephemeral PostgreSQL 18), never an in-process object that replaces the adapter; the implementation the tests exercise is the one that ships. Source: Software Architecture Document, § Implementation View — Source-tree conventions; Development Case, § Guidelines and Procedures.
- **Configuration, never code** — the OIDC client and LDAP connection values (issuer, client id, client secret, LDAP host, bind account, base DN) are placeholders held in configuration (CON-017). No secret and no real corporate endpoint appears in source or in a CI log.

### 4. What a review checks

A review checks the change against the artifact it serves and against the conventions in §3. It checks that a change request carries its `change-request` label and its `cr:` state, that an `impact:architectural` change was decided by the Software Architect, and that a branch handed off for review carries `ready-for-review`. It checks traceability: every element the change introduces cites the upstream identifier it comes from, and a derived element is not presented as declared scope.

### 5. The process that governs this repository

The Development Case is the project's tailored process and holds over any general methodology description for this repository. Where a guide in this repository disagrees with `docs/CONTRIBUTING.md` on how a change is requested, labelled or reviewed, this file holds.
