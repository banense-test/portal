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

Only what this project's declared inputs and constraints establish is stated here. The architecture carries the rest in Elaboration.

- **Backend** — .NET 10 with a REST API (CON-011).
- **Frontend** — Razor Pages (CON-012): no client-side framework and no client-side router. A page-level script on an already-rendered page is Razor Pages as normal, and the clocking page carries one for the retry requirement.
- **Database** — PostgreSQL 18, major pinned, patch level floats (CON-013).
- **Browsers** — current versions of Chrome and Edge (NFR-006).
- **UI language** — English, addressing two actors on screen: Employee and HR Administrator (NFR-009).
- **Accessibility** — at least AA contrast with visible focus, interaction targets of at least 40px, full keyboard-only operability (NFR-008).
- **Visual layer** — `docs/inputs/employee-portal-design.html` is mandatory and authoritative (CON-019); the UI implements it.
- **Configuration, never code** — the OIDC client and LDAP connection values (issuer, client id, client secret, LDAP host, bind account, base DN) are placeholders held in configuration (CON-017). No secret and no real corporate endpoint appears in source.
- **Employee data** — the six non-category directory fields come from Active Directory over LDAP and are read-only in the portal; the portal's own person record is the two-column link AD user id to category (CON-006, CON-007).
- **Time** — clockings are stored in UTC and displayed in Europe/Madrid (CON-008).
- **Tests** — a test case traces to the use case it verifies and covers that use case's alternative flows; the 5-minute clocking retry and duplicate rejection of AC-005 is covered by a test case.

### 4. What a review checks

A review checks the change against the artifact it serves and against the conventions in §3. It checks that a change request carries its `change-request` label and its `cr:` state, that an `impact:architectural` change was decided by the Software Architect, and that a branch handed off for review carries `ready-for-review`. It checks traceability: every element the change introduces cites the upstream identifier it comes from, and a derived element is not presented as declared scope.

### 5. The process that governs this repository

The Development Case is the project's tailored process and holds over any general methodology description for this repository. Where a guide in this repository disagrees with `docs/CONTRIBUTING.md` on how a change is requested, labelled or reviewed, this file holds.
