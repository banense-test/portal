# CONTRIBUTING — Cuba Corp Employee Portal

## Working with IARI

For how a change is requested, labelled and reviewed in this repository, this file holds over any other guide in it.

### Requesting a change

A change is requested as an issue. Every change request carries the label `change-request`; the Change Control Manager classifies it with nature, severity, impact and assigned priority, and decides its disposition (approved, rejected, hold, deferred). An approved request names its executor with the label `assigned:<role-kebab>`. Only the Change Control Manager assigns priority; whoever submits the request declares its severity.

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
| `severity:blocker` | Fatal: the product, its build or its integration cannot be used. | Tester, Configuration Manager, Integrator, Change Control Manager | Configuration Manager, Integrator |
| `severity:major` | A major function is not performed. | Tester, Change Control Manager | nobody |
| `severity:minor` | The function works; a minor annoyance. | Tester, Configuration Manager, Change Control Manager | nobody |
| `severity:trivial` | Cosmetic: no function is affected. | Tester, Change Control Manager | nobody |
| `priority:critical` | Urgent (resolve immediately). Holds the release. | Change Control Manager | Change Control Manager, Reviewer, Tester |
| `priority:high` | High. Holds the release. | Change Control Manager | Change Control Manager, Reviewer, Tester |
| `priority:medium` | Normal. Does not hold the release. | Change Control Manager | Change Control Manager |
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
| `ready-for-review` | On a branch: its work is handed off for code review. | Implementer | Code Reviewer, Integrator, Reviewer |
| `handoff:release-notes` | The issue is the release summary of an iteration, handed off for the Release Notes and the release tag. | Integrator | Configuration Manager |
| `iteration-close` | The issue is the closing summary of an iteration. | Integrator | nobody |
| `missing-approval` | Gate failure: the review has not approved. | Configuration Manager | nobody |
| `ci-broken-on-main` | Gate failure: the pipeline is red on the default branch. | Configuration Manager | nobody |
| `release-blocker` | The gate failure blocks the release baseline. | Configuration Manager | nobody |
| `naming-violation` | A branch name breaks the naming convention. | Configuration Manager | nobody |
| `integration-regression` | A merge left the integration line or the default branch red. | Integrator | nobody |
| `integration-blocked` | A pull request the Integrator could not merge. | Integrator | nobody |
| `missing-dependency` | An artifact the integration depends on is missing. | Integrator | nobody |
| `production-break` | A merged hotfix broke the default branch after the merge. | Integrator | nobody |
| `self-audit` | IARI's self-audit found that a role broke a process invariant. | IARI | IARI |
| `process-defect` | A defect of the process: a role broke one of its invariants. | IARI | nobody |

### Branching and deployment

The branching contract is `docs/BRANCHING_STRATEGY.md`; the deployment contract is `docs/DEPLOYMENT_STRATEGY.md`. Both documents are produced by their owning roles (Configuration Manager and Deployment Manager) and are the authority on how branches are named and how the portal reaches its hosts — nothing here duplicates them.

### Code and test conventions

Only what a declared source establishes:

- Language of project artifacts: Spanish prose; identifiers and technically declared values are NOT translated — CSV export columns (EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected), sAMAccountName, localStorage, product names (.NET 10, Keycloak, PostgreSQL) and the four worker category values (Full-time, Part-time, Contractor, Intern) [CON-033].
- Version floors: backend .NET 10 [CON-016]; PostgreSQL 18 — the latest stable major at project start: the major is fixed, the patch floats [CON-019]. Browsers: current Chrome and Edge [CON-025]. The rest comes with the architecture in Elaboration — a convention enters here only with its declared source.
- Implementation layout: one deployable host `src/Portal` (Razor Pages pages plus the clock page script) and one library per subsystem — Portal.Jornada (COMP-002), Portal.Noticias (COMP-003), Portal.Directorio (COMP-004, read-only), Portal.Categorias (COMP-007), Portal.Identidad (COMP-005), Portal.Auditoria (COMP-006) — plus `tests/Portal.Tests` holding the OIDC and LDAP substitutes [Implementation View of the Software Architecture Document].
- Interface-only coupling: no class-to-class reference crosses subsystem library boundaries; dependencies cross only by interface (portal REST, authenticated identity context, audit trail entry, directory LDAP read) — interfaces numbered INT-001..INT-007 by the Designer [Logical View of the Software Architecture Document].
- Time handling: Europe/Madrid → UTC conversion happens at the REST boundary of each subsystem library; neither the presentation layer nor the database converts [ADR-008 of the Software Architecture Document, applying CON-015].
- Audit trail: the audit entry is written inside the same transaction as the business operation, never after it [ADR-003 of the Software Architecture Document, applying NFR-003].

### What a review checks

A review verifies the change against its declared trace: the requirement, use case or constraint it implements (nothing outside declared scope), the conventions this file names, the branching and naming contract, and the passing build and tests in the hosted CI of the SCM provider (CI never deploys and never holds production data or credentials; only Infrastructure deploys). Architectural impact is decided by the Software Architect before approval.
