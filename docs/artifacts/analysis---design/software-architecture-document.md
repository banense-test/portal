## Document Control
- Phase: Construction
- Status: Draft — Construction iteration 2
- Milestone Target: Initial Operational Capability (IOC)
## Architectural Representation
| View | Primary diagram in this document | Depth at this baseline |
|---|---|---|
| Use-Case | Sequence diagrams for UC-001, UC-007, UC-009, UC-011 | Baselined — the three High-volatility use cases plus the HR correction path that carries the audit |
| Logical | Component diagram — twelve components, eleven interfaces | Baselined — boundaries, interfaces and dependency rules |
| Process | Process view — one request-scoped process; the transaction boundary of every write path | Baselined |
| Deployment | Deployment diagram — internal-network topology | Baselined |
| Implementation | Implementation view — static source organisation | Baselined |
| Data | Class diagram — the four record families and the clocking correction chain | Baselined |
| Physical / Performance | Size and Performance | Baselined |

Component ids `COMP-NNN` are assigned here and stay stable across phases. Use-case, requirement, constraint, acceptance-criterion and risk ids are cited as they stand in the Use-Case Model, Supplementary Specification, Risk List and Design Model. Design mechanisms are keyed by the Supplementary Specification mechanism id (SS-01 … SS-12) they resolve.

The authoritative design for the UI visual layer is `docs/inputs/employee-portal-design.html` (CON-019); the Design Model's boundary classes CLS-001..CLS-011 render inside COMP-001.
## Architectural Goals and Constraints
### Architectural goals

| Goal | Architectural response | Component |
|---|---|---|
| NFR-001 — page under 3 s, clocking under 1 s | Server-rendered Razor Pages with one page-level script; the clocking POST is one row insert, with no audit write on its path (SS-03); the directory search pushes the criteria into the LDAP filter and joins the category by AD user id rather than per row | COMP-001, COMP-002, COMP-006, COMP-011 |
| NFR-002 — extended-hours availability, Mon–Fri 07:00–19:00 | One application process on the existing internal estate, backed by the one PostgreSQL instance on the same estate; no cluster or cross-node coordination is designed because none is declared | COMP-011 |
| NFR-003 — mandatory audit traceability | Audit records are appended, in the same transaction as the audited change, for the events SS-03 names — news publish, edit and unpublish, worker-category change, and HR clocking correction or insertion; never written by an unpublish path that deletes; read directly from the database, no in-portal view | COMP-009 |
| NFR-004 — corporate SSO | The portal is an OIDC client of the existing Keycloak; the session carries the identity, no portal credential exists | COMP-008 |
| NFR-005 — two AD-group authorisation levels | Authorisation is resolved from AD group membership at the request boundary and enforced server-side on every request, not by hiding navigation | COMP-008 |
| NFR-006, CON-012 — Chrome and Edge, Razor Pages, no SPA | Server-rendered pages plus one page-level script on the clocking page; no client-side framework, no client-side router | COMP-001 |
| NFR-007 — internal network only | The one application process is published on the internal estate through a single publication boundary; its endpoint is bound to the internal network, no external endpoint is published and no internet node exists in the deployment topology | COMP-012 |
| CON-006, CON-007 — AD is the only home of the employee fields | Read-through LDAP adapter with no local store of the six fields; the portal's own person record is the two-column link AD user id → category | COMP-010, COMP-007 |
| AC-005 — a clocking press survives a 5-minute outage | The browser captures the press time, holds the press in localStorage and retries; the server accepts the client timestamp and rejects a duplicate by idempotency key | COMP-001, COMP-002, COMP-011 |
| BG-002 — 100 % of new clockings in the portal | Every clocking is written once against a real identity, at most one pair per employee per calendar day | COMP-002 |

### Constraints that fix the architecture

| Constraint | Effect on the structure |
|---|---|
| CON-011, CON-012 | One ASP.NET Core application on .NET 10 carrying both the Razor Pages UI and the REST API it calls |
| CON-013 | One PostgreSQL 18 store; the major is pinned, the patch level floats |
| CON-014 | Keycloak is an intra-network node that this project neither installs nor configures |
| CON-006, CON-007 | No employee table exists; the six AD fields are read over LDAP per request, and the only person record stored is the two-column category link |
| CON-010 | One `.NET` application on the existing internal Windows Server estate; no new platform kind for Infrastructure |
| CON-017 | OIDC and LDAP settings are placeholder values held in configuration; every adapter is exercised against team-controlled stand-ins |
| CON-015 | CI builds and tests only, holds no production credential and never deploys |
| CON-020 | Backup and restore are Infrastructure's existing practice; nothing in this architecture designs them |
| CON-021, CON-005 | Two closed value lists held as fixed data; no administration surface, no table that a user can extend |

### Technology baseline (pinned)

Versions are taken from the recorded enterprise version policy for this project and are not changed here; the policy was re-read at this baseline and is unchanged.

| Technology | Pin | Constraint | Where it sits |
|---|---|---|---|
| .NET | 10 | CON-011 | COMP-001, COMP-002 … COMP-010 |
| Razor Pages | part of .NET 10 | CON-012 | COMP-001 |
| REST API | part of .NET 10 | CON-011 | COMP-002 … COMP-007 |
| PostgreSQL | 18 — major pinned, patch floats | CON-013 | COMP-011 |
| Chrome, Edge | current versions | NFR-006 | Corporate workstation |
| Keycloak (existing) | operated by Infrastructure | NFR-004, CON-014 | Deployment node, not built or installed here |
| Active Directory (existing) | operated by Infrastructure | CON-006 | Deployment node, read over LDAP |

No technology outside this table is selected. Where a declared mechanism needs a library inside the declared stack, the choice is Elaboration's and stays inside this baseline.

**Libraries the mechanisms resolve to**, each resolved against the registry and held inside the .NET 10 pin — the policy pins neither of them, and the registry's latest stable sits in an 11.x line beyond the pinned major, so the 10.x line is the one that matches the declared stack:

| Library | Version | Mechanism | Component |
|---|---|---|---|
| `Microsoft.AspNetCore.Authentication.OpenIdConnect` | 10.0.0 | SS-01 corporate SSO — the OIDC client | COMP-008 |
| `System.DirectoryServices.Protocols` | 10.0.0 | SS-09 LDAP read of the six AD-owned fields, criteria in the filter | COMP-010 |
| Npgsql (with `Microsoft.Extensions.Configuration`) | 10.0.0 | persistence to PostgreSQL 18 for the four record families | COMP-011 |

Nothing else is added to the stack; the persistence access and the clocking page script use the .NET 10 framework and plain browser APIs respectively.

### Architectural mechanisms

Each analysis mechanism below is resolved to the concrete solution that provides it inside the pinned stack. The capability and the properties are what the mechanism must hold; the resolution is what the Implementer builds.

```plantuml
@startuml
title Design mechanisms — each Supplementary Specification mechanism resolved to a concrete solution, and the component that carries it

skinparam componentStyle rectangle

package "Design mechanisms — concrete solution inside the pinned .NET 10 / PostgreSQL 18 stack" {
  rectangle "SS-01 Corporate SSO\nOIDC authorization-code client\nOpenIdConnect 10.0.0 · cookie session\nclaims: sAMAccountName + AD group" as M01
  rectangle "SS-02 AD-group authorisation\nHrAdministrator policy evaluated\nserver-side on every HR endpoint" as M02
  rectangle "SS-03 Audit recording\nappend-only rows written in the same\nDbTransaction as the audited change;\neach row carries its subject (R013)" as M03
  rectangle "SS-04 Clocking day rule\nCalendarDate in Europe/Madrid stored\nas a date column; one pair per day\nfor every write path" as M04
  rectangle "SS-05 Closed value lists\ndomain constants + store check\nconstraint; no administration surface" as M05
  rectangle "SS-06 Featured-at-most-one\npartial unique index in the store;\nprevious item cleared in the same\ntransaction" as M06
  rectangle "SS-07 CSV export contract\nstreaming CSV writer, eight columns\nin fixed order, invariant-culture numbers,\nMadrid month window in the query" as M07
  rectangle "SS-08 Clocking retry\npage script: UUID v4 key at press time,\nlocalStorage queue, retry up to 5 min;\nserver unique index on the key" as M08
  rectangle "SS-09 No local copy\nLDAP read through DirectoryServices\n.Protocols 10.0.0, criteria in the filter;\ncategory joined by AD user id" as M09
  rectangle "SS-11 Internal-only access\none HTTPS endpoint on the internal\nestate; no other listener" as M10
  rectangle "SS-12 Clocking correction\ncorrection is a new row superseding the\neffective row of its kind; the original\nrow is never updated or deleted" as M11
}

package "Carrier components (Logical view)" {
  component "COMP-001 Portal Pages" as C01
  component "COMP-002 Clocking Service" as C02
  component "COMP-003 HR Clocking Operations" as C03
  component "COMP-004 Clocking Report Export" as C04
  component "COMP-005 News Service" as C05
  component "COMP-006 Directory Search" as C06
  component "COMP-007 Worker Category Registry" as C07
  component "COMP-008 Identity and Authorisation" as C08
  component "COMP-009 Audit Trail" as C09
  component "COMP-010 AD Directory Gateway" as C10
  component "COMP-011 Portal Data Store" as C11
  component "COMP-012 Portal Host and Publication Boundary" as C12
}

M01 --> C08
M02 --> C08
M03 --> C09
M04 --> C02
M04 --> C11
M05 --> C05
M05 --> C07
M06 --> C05
M06 --> C11
M07 --> C04
M08 --> C01
M08 --> C02
M09 --> C10
M10 --> C12
M11 --> C03
M11 --> C11

note bottom of M11
  SS-10 (no data migration, CON-018) is a project-level statement:
  the store starts empty and no component carries it as a mechanism.
end note
@enduml
```

| Mechanism | Capability it provides | Properties it must hold | Concrete resolution | Component |
|---|---|---|---|---|
| SS-01 Corporate SSO | Establish the caller's identity from the corporate directory through the existing identity provider | OIDC of the existing Keycloak; session-bearing; no portal credential; settings from configuration; intra-network | OIDC authorization-code client on `Microsoft.AspNetCore.Authentication.OpenIdConnect` 10.0.0; cookie session; the identity claim is the AD sAMAccountName, the group claim the HR AD group | COMP-008 |
| SS-02 AD-group authorisation | Decide whether the caller is HR or an employee | Two levels from AD group membership only; enforced server-side on every request; the worker category never participates | One `HrAdministrator` authorization policy on every HR endpoint; the level is read from the session's AD group claim; no role table | COMP-008 |
| SS-03 Audit recording | Keep a permanent record of who did what, to what, and when, for the events SS-03 names | Append-only; written in the same transaction as the audited change; every row names its subject — the news item id, the AD user id, or the AD user id and calendar date; only the clocking correction carries a previous value and a reason; read from the database | Append-only audit rows inserted through the same `DbTransaction` as the audited change, each carrying its subject; the store refuses a row without one; no update or delete path exists for the audit families; no read API | COMP-009 |
| SS-04 Clocking day rule | Key every clocking and every export row to one calendar date | One pair per employee per calendar day; no pair crosses midnight; evaluated in Europe/Madrid | `CalendarDate` resolved in Europe/Madrid when the clocking is accepted and **stored as a date column** — the day is a stored fact, not a query expression; at most one clock-in and one clock-out effective per employee per date | COMP-002, COMP-011 |
| SS-05 Closed value lists | Hold the two fixed enumerations | Four worker categories; four news categories; no administration surface; no default | Enum constants in the domain plus a store check constraint on both columns; the value select is rendered from the enum; no table, no administration endpoint | COMP-007, COMP-005, COMP-011 |
| SS-06 Featured-at-most-one invariant | Keep at most one featured news item at all times | Holds wherever the write comes from; unpublishing un-features and promotes nobody | Partial unique index on the featured flag in the store — the invariant holds for any write path — plus clearing the previously featured item inside the same transaction as the write | COMP-005, COMP-011 |
| SS-07 CSV export contract | Hand HR the monthly file in the declared contract | Column order fixed; Madrid month window; one row per employee per day with a clocking; empty rather than zero; hours from recorded times | One streaming CSV writer over a single month-window query; columns emitted in the declared order; numeric formatting with the invariant culture; empty cells written as empty, never as zero | COMP-004 |
| SS-08 Clocking retry and idempotency | Record the time the employee pressed the button, once | Client-supplied timestamp; duplicate rejected by idempotency key; retry up to 5 minutes; stored in UTC | Page-level script generates a UUID v4 key and the press time on the button press, keeps the press in localStorage, retries the POST with the same pair; the store holds a unique index on the key and the first stored row answers every repeat | COMP-001, COMP-002, COMP-011 |
| SS-09 No local copy of employee data | Serve the six AD-owned fields without a local copy | Read only; never writes AD; empty stays empty; no cache; placeholders in configuration; stand-in directory in test | LDAP read on `System.DirectoryServices.Protocols` 10.0.0 with the search criteria pushed into the LDAP filter; the category joined by AD user id in one query; bind host, account and base DN read from configuration | COMP-010, COMP-006 |
| SS-11 Internal-network-only access | Serve the portal to the corporate browser and to nobody else | One endpoint bound to the internal corporate network; no external endpoint; the OIDC redirect and the LDAP read are intra-network calls | The process listens on one internal HTTPS endpoint on the existing estate; no second listener, no external binding | COMP-012 |
| SS-12 Clocking correction | Correct or insert a clocking without destroying the original | HR only; original never overwritten in place or deleted; audited with previous value and reason; day exports Corrected = Y | A correction or insertion is a new clocking row carrying `IsCorrection` and, when it replaces an effective row, `SupersedesClockingId`; the effective row of a date and kind is the row no other row supersedes; the original row is never updated or deleted; the corrected day is derived from the presence of a correction row | COMP-003, COMP-011 |

**The clocking day is stored, not computed.** `CalendarDate` is resolved in Europe/Madrid at the moment the clocking is accepted and written as a column beside the UTC timestamp. The one-pair-per-day rule (CON-001), the export's month window and the correction's day key all read the same stored column, so the rule holds for every write path and the window never depends on how a query happens to format a timestamp.

**A correction supersedes; it never overwrites.** The effective row of an employee, calendar date and kind is the row no other row supersedes. A correction inserts one new row pointing at the effective row it replaces (`SupersedesClockingId`, unique so a row is superseded at most once); an insertion adds a row with no predecessor. The original stays exactly as written, so the audit trail's previous value is still a row anyone can read.

**An audit record names its subject.** NFR-003 requires the record of who published, edited or unpublished a news item, who changed a worker's category, and who corrected or inserted a clocking. Actor and timestamp alone do not say what was audited — the defect R013 records — so the subject is part of the audit row and of the append contract: the news item id, the AD user id, or the AD user id with the calendar date corrected. The store columns exist (TBL-004, `ck_audit_subject`), and CLS-025 AuditRecord, the AuditEntry command and INT-008 carry `SubjectNewsItemId`, `SubjectAdUserId` and `SubjectCalendarDate` — INT-008 requires the subject of the event, and `AuditTrailWriter.ValidateSubject` holds the same rule (Design Model, Design Packages and Classes).

### Architectural decisions

```plantuml
@startuml
title Portal — architectural decisions and the declared constraint that forces each

skinparam componentStyle rectangle

rectangle "Architectural decisions (ADRs)" as ADRS {
  rectangle "ADR-001\nOne ASP.NET Core application:\nRazor Pages + REST API" as D1
  rectangle "ADR-002\nDecomposition by area of change\n(12 components, interfaces only)" as D2
  rectangle "ADR-003\nEmployee data read through from AD;\ncategory as a two-column link" as D3
  rectangle "ADR-004\nOne PostgreSQL 18 store;\ninvariants enforced in the store" as D4
  rectangle "ADR-005\nClocking: client timestamp +\nidempotency key + browser retry" as D5
  rectangle "ADR-006\nOIDC to the existing Keycloak;\ntwo AD-group levels, server-side" as D6
  rectangle "ADR-007\nAppend-only audit of the events\nSS-03 names; read from the database" as D7
  rectangle "ADR-008\nCSV export isolated in its own\ncomponent, streamed" as D8
  rectangle "ADR-009\nReachability as a named element:\nCOMP-012 publication boundary" as D9
}

rectangle "Declared constraints" as CONS {
  rectangle "CON-011 .NET 10 + REST API\nCON-012 Razor Pages, no SPA" as C1
  rectangle "CON-005 CON-021 closed lists\nCON-019 mandatory design" as C2
  rectangle "CON-006 CON-007 AD is the only home\nof the employee fields" as C3
  rectangle "CON-013 PostgreSQL 18 major pinned" as C4
  rectangle "AC-005 5-minute retry,\nclient timestamp, idempotency key" as C5
  rectangle "NFR-004 CON-014 existing Keycloak\nNFR-005 two AD-group levels" as C6
  rectangle "NFR-003 SS-03 audited events,\nno in-portal view" as C7
  rectangle "FR-009 CSV contract" as C8
  rectangle "NFR-007 internal network only" as C9
}

C1 ..> D1 : forces
C2 ..> D2 : bounds
C3 ..> D3 : forces
C4 ..> D4 : forces
C5 ..> D5 : forces
C6 ..> D6 : forces
C7 ..> D7 : forces
C8 ..> D8 : forces
C9 ..> D9 : forces

note bottom of ADRS
  Every decision above is a consequence of a constraint the
  stakeholder declared. No technology is selected beyond the
  recorded version policy: .NET 10, Razor Pages, PostgreSQL 18,
  current Chrome and Edge.
end note
@enduml
```

**ADR-001 — One ASP.NET Core application serving both the Razor Pages UI and the REST API.**
Context: CON-011 fixes .NET 10 with a REST API, CON-012 fixes Razor Pages, and CON-010 limits the estate to the existing Windows Server estate. Decision: one deployable process per the Logical and Implementation views, exposing the application interfaces internally while presenting the REST API of CON-011. Alternatives considered: (a) a separate Node or SPA front-end — rejected, CON-012 forbids a client-side framework and router; (b) two separately deployed services, UI and API — rejected, it doubles the deployment surface on Infrastructure's estate for 200 employees and adds a network hop on the clocking path that NFR-001 measures under 1 s. Consequence: one build, one deployment unit, one connection pool; the pages and the API share the process but not the component boundary.
**ADR-002 — Decompose by area of change, not by feature layer.**
Context: the Use-Case Model flags three High-volatility areas (UC-001 clocking capture, UC-007 directory read, UC-009 CSV contract) and three Medium (UC-006 featured flag, UC-010 oversight view, UC-011 correction audit). Decision: components encapsulate the volatile decisions — clocking capture and de-duplication (COMP-002), the LDAP read shape (COMP-006), the CSV contract (COMP-004), the news lifecycle and featured invariant (COMP-005), the closed category list (COMP-007) — while the stable cross-cutting mechanisms are components of their own: COMP-008 (every feature resolves the caller's identity and level) and COMP-009 (the paths SS-03 names — UC-003, UC-004, UC-005, UC-008, UC-011 — append to it, and no other path does). Alternatives considered: (a) layer-only decomposition (pages / handlers / data access) — rejected, it spreads every rule change across all layers; (b) one component per use case — rejected, it would duplicate the featured invariant and the audit write. Consequence: twelve components (the eleven business and cross-cutting components plus COMP-012, the publication boundary), every boundary an interface, dependencies shown in the Logical view; the Implementer's project layout mirrors it.
**ADR-003 — Employee data is read through from AD; the portal stores only the category link.**
Context: CON-006 makes AD the only home of the six non-category fields and forbids a local copy; CON-007 fixes the portal's own person record to the two-column link AD user id → category. Decision: COMP-010 reads AD per request over LDAP behind an interface, and COMP-007 owns the link. Alternatives considered: (a) a cached projection of AD in the portal — rejected, it is the local copy CON-006 forbids and it would need the synchronisation CON-007 forbids; (b) a scheduled sync job — rejected, same; (c) writing the category back into an AD attribute — rejected, AD is never written and Infrastructure will not modify AD. Consequence: no employee table, no reconciliation, no conflict resolution; the directory read costs one LDAP query per request, which is accepted because R001 is scored and the LDAP read can be filtered server-side.
**ADR-004 — One PostgreSQL 18 store; the invariants are enforced in the store.**
Context: CON-013 pins the major; CON-003 requires featured-at-most-one "wherever the change comes from"; CON-001 requires at most one pair per employee per day; AC-005 requires a duplicate POST to be rejected. Decision: the four record families share one PostgreSQL 18 instance, and each invariant is a constraint of the store (unique idempotency key, partial unique index on the featured flag, the day key) rather than a check in one request handler. Alternatives considered: (a) enforcing the featured invariant only in COMP-005's code — rejected, CON-003 says it must hold wherever the change comes from; (b) an ORM-level rule — rejected for the same reason; (c) a document store — rejected, CON-013 pins the relation store and the data is relational. Consequence: a write path added later inherits the invariants; the cost is that a violation surfaces as a database constraint error, which the handler must translate.
**ADR-005 — Clocking capture: client timestamp, idempotency key, browser-held retry.**
Context: AC-005 requires that the recorded time is when the employee pressed the button and that a press survives a 5-minute outage; CON-012 permits one page-level script but no SPA; NFR-001 bounds the operation at 1 s. Decision: the clocking page's script captures the press time, holds the press in localStorage, and retries the POST with an idempotency key; the server accepts the client timestamp and de-duplicates on the key. Alternatives considered: (a) server receipt time — rejected, AC-005 declares it records something that did not happen; (b) a service worker or PWA queue — rejected, excluded by the declared scope; (c) server-side reconciliation of conflicting presses — rejected, there is one action, one queue, one entity, so there is nothing to reconcile. Consequence: the server trusts a client timestamp, so it must bound the acceptable skew; the retry window is a browser obligation and its exhaustion path (report to HR) is a declared process, not code.
**ADR-006 — OIDC against the existing Keycloak; two AD-group authorisation levels, enforced server-side.**
Context: NFR-004 makes the portal an OIDC client of the existing Keycloak; NFR-005 fixes exactly two levels from AD group membership; CON-014 puts Keycloak inside the corporate network; CON-010 excludes any Keycloak work. Decision: COMP-008 resolves the session identity and the HR/employee level at the request boundary and every HR operation checks it server-side. Alternatives considered: (a) a portal-managed role table — rejected, it is the permission model the scope excludes; (b) a per-category access rule — rejected, the worker category is descriptive only; (c) navigation hiding — rejected, SS-02 requires server-side enforcement. Consequence: authorisation is one component with one rule, and the worker category can never leak into access control.
**ADR-007 — Append-only audit written in the same transaction; read from the database.**
Context: NFR-003 and SS-03 mandate an audit for news publication, edit and unpublish, category changes, and HR clocking correction or insertion — the last with a previous value and a free-text reason — and state that the audit is read directly from the database with no in-portal view; the employee's own clocking press is not an audited event. Decision: COMP-009 appends an audit row inside the same transaction as the audited change; no delete path exists; the clocking correction audit family alone carries previous value and reason. Alternatives considered: (a) an out-of-band audit stream — rejected, it can diverge from the change and there is no broker in the declared stack; (b) an in-portal audit screen — rejected, out of scope; (c) soft-delete on unpublish — rejected, CON-004 keeps the record and the audit. Consequence: a failed audit insert fails the change — the intended behaviour for a compliance record — and the ordinary clocking press carries no audit write at all.
**ADR-008 — The CSV export contract is isolated in one component and streamed.**
Context: FR-009 fixes eight columns in order, a Madrid month window, and empty rather than zero for an incomplete day; the contract is an external interface likely to change with reporting needs. Decision: COMP-004 owns the whole contract and streams the file; it depends on the store, the category registry and the directory gateway. Alternatives considered: (a) export logic inside the HR view component — rejected, it would spread the contract across the oversight view and the CSV writer; (b) exporting from a database view — rejected, it would put the formatting contract in the schema and move it away from the one component that owns it. Consequence: a column change touches one component; no threshold is declared for the export and none is set.
**ADR-009 — Reachability is a named architectural element, not an absence.**
Context: NFR-007 requires the portal reachable only from the internal corporate network; the constraint is a property of how the one process is published rather than of any application component. Decision: COMP-012 owns the single publication boundary — the HTTPS endpoint bound to the internal network — and derives from NFR-007, so the requirement carries a trace edge and no later realization check reads it as silent. Alternatives considered: (a) leaving NFR-007 to the deployment topology alone — rejected, a topology is described in a view and not a labelled element, so the trace tree showed the requirement as NO TRACE; (b) deriving it from COMP-001 — rejected, the page layer does not decide where the process is reachable. Consequence: any second serving surface is a change to COMP-012, and the Deployment view shows every request entering through it.

### Top technical risks and the Elaboration validation plan

[OMITTED: Architectural Proof-of-Concept — the Development Case trigger has not fired (Elaboration phase + at least one technical risk requiring empirical validation, per Risk List): no risk in the register asks for a candidate competition, and no two mechanisms compete anywhere in this architecture.]

The retirement mode of each architectural risk is recorded per risk (`record_poc_decision`) so the Implementer builds against a recorded disposition and not against silence. Two modes are in use: `single-mechanism` — one mechanism is decided in this document and is proven by the real mechanism built in `src/` (evolutionary: the code becomes the Construction baseline); `analysis-only` — the risk is retired by reasoning against the declared constraints, with no code and no branch.

**What retires a `single-mechanism` risk is an observed result, not a file that names it.** A green build in which a constraint never fires, a gateway never binds and a script never runs retires nothing: the acceptance criterion of each of R001, R006, R008 and R014 names the observation that decides it.

```plantuml
@startuml
title Portal — how each architectural risk is retired at the Elaboration baseline

skinparam componentStyle rectangle

package "Architectural risks — Risk List" {
  rectangle "R001\nAD attributes may be empty\nacross the three offices" as R1
  rectangle "R003\nhuman validation of real\nKeycloak and AD arrives late" as R3
  rectangle "R006\nclocking script inside Razor Pages\ncannot hold NFR-001 thresholds" as R6
  rectangle "R008\na retried clocking POST is\naccepted twice" as R8
  rectangle "R009\nthe pinned major cannot be\nhonoured by CI or the estate" as R9
  rectangle "R013\nthe audit record cannot\nname its subject" as R13
  rectangle "R014\nthe three mechanism branches\nmerge into one line" as R14
}

package "Mode — single-mechanism\nreal mechanism built in src/ — no branch" {
  rectangle "LDAP adapter + directory search (COMP-010, COMP-006)\nbound to the CON-017 stand-in directory over TCP;\none empty-attribute entry returned over the wire" as M1
  rectangle "Clocking page script + clocking POST\n(COMP-001, COMP-002) executed by a harness and\nmeasured: page under 3 s, operation under 1 s" as M6
  rectangle "Duplicate POST with one idempotency key leaves\nexactly one clocking row (COMP-011):\nux_clocking_idempotency_key fires on PostgreSQL 18" as M8
  rectangle "One composition root: one module per component in\nsrc/Portal.Web/Composition/, Program.cs calling the\nmodule extensions only — the avoid stage Issue #15 names" as M14
}

package "Mode — analysis-only\nreasoned, no code and no branch" {
  rectangle "Sign-in and directory path proven against the\nteam's stand-ins; the real Keycloak and AD validation\nis Infrastructure's, recorded as queue time, not work" as A3
  rectangle "Version policy anchored and resolved against\nthe registry; the Integrator's Architecture Build\nconfirms CI image and estate on the pinned majors" as A9
  rectangle "Every audit row carries its subject — news item id,\nAD user id, or AD user id with calendar date —\nin the store schema, in the append contract and in\nCLS-025 / AuditEntry / INT-008 (COMP-009)" as A13
}

R1 --> M1
R6 --> M6
R8 --> M8
R14 --> M14
R3 --> A3
R9 --> A9
R13 --> A13

note bottom of M1
  A single-mechanism disposition is evolutionary: the mechanism built
  in src/ is the Construction baseline, never throwaway sample code.
  Retired only on observed evidence — the gateway binding over the wire,
  the index firing on a real store, the script executed by a harness.
  A text assertion on source or on a migration file retires nothing.
end note
note bottom of M14
  R014 is the merge risk: its avoid stage is the one the Risk List's
  R014 row names (Issue #15), and the mechanism that stage builds is
  the composition root of the Implementation View — one module per
  component, Program.cs calling the module extensions and nothing else.
end note
note bottom of A13
  The subject attributes are on CLS-025 AuditRecord, the AuditEntry
  command and INT-008, which requires them per event; AuditTrailWriter
  .ValidateSubject holds the same rule (Design Model).
end note
@enduml
```

| Rank | Risk | Exposure | Mode | What this architecture does about it | Acceptance criteria that retire it |
|---|---|---|---|---|---|
| 1 | R001 — AD attributes may be empty across the three offices | 9, Significant | `single-mechanism` | COMP-010 reads the six fields per request and renders an empty attribute empty; no default is invented; no local copy to drift (SS-09) | The LDAP adapter (COMP-010) and the directory search (COMP-006) built in `src/` are exercised against the CON-017 stand-in directory carrying entries whose job title and extension are empty: those entries return with the two fields empty, no default is invented and no error is raised; the category filter still applies and the empty-field path of UC-007 passes. Observed evidence required: a run in which CLS-026 LdapDirectoryGateway binds to the stand-in directory over TCP — the stand-in is a service the gateway connects to, never an in-process object implementing the gateway's own interface — and returns one populated entry and one empty-attribute entry over the wire (TC-014, TC-015, TC-019) |
| 2 | R003 — the human validation of real Keycloak and AD arrives late | 12, Significant | `analysis-only` | Every adapter takes placeholder values from configuration (CON-017), so no stage waits on Infrastructure (SS-01, SS-09) | Reasoned, no code and no branch: a human queue cannot be retired by a prototype. The whole sign-in and directory path is proven against the team's own stand-ins; validation against the real Keycloak and AD is Infrastructure's with HR and is recorded as queue time, not agent work |
| 3 | R006 — the clocking page script inside Razor Pages cannot hold NFR-001's thresholds | 8, Moderate | `single-mechanism` | One small page-level script on an already-rendered page; the clocking POST is one insert with no audit write and no external call (SS-03, SS-08) | The clocking page script (COMP-001) and the clocking POST (COMP-002) built in `src/` are measured: full page load from the browser's request to the page displayed and usable, including the script, under 3 s; the clocking operation under 1 s (NFR-001). Observed evidence required: the script is executed by a harness — a press held in localStorage, retried for up to 5 minutes carrying the same client timestamp and idempotency key, the notice to report the clocking to HR shown after 300 s (AC-005, TC-001, TC-003) — never a substring assertion on its source text |
| 4 | R008 — a retried clocking POST is accepted twice | 6, Moderate | `single-mechanism` | Unique idempotency key on the stored clocking; the stored time is the client timestamp (ADR-004, ADR-005, SS-08) | Two POSTs carrying the same idempotency key leave exactly one clocking row in the store; the repeated POST returns the stored row and writes nothing; the calendar day still carries at most one effective clock-in and one clock-out (AC-005, CON-001). Observed evidence required: `deploy/sql/0001_baseline.sql` applied to an ephemeral PostgreSQL 18 instance and the second insert raising 23505 on `ux_clocking_idempotency_key`, translated to the duplicate path — the index firing, never a repository stand-in that re-implements the rule in application code (TC-002, TC-005, TC-033) |
| 5 | R009 — the pinned major cannot be honoured by CI or the estate | 8, Moderate | `analysis-only` | The version policy is anchored in the Technology baseline above and was re-read at this baseline; nothing in the architecture requires a version beyond the pins; the three libraries the mechanisms need sit on the 10.x line of the pinned stack (SS-01, SS-09) | Reasoned, no code and no branch: .NET 10 and PostgreSQL 18 are available, no pin is violated. What remains is the Integrator's Architecture Build confirming the CI image and the estate carry the pinned majors; a mismatch is a Change Request, never a floated major |
| 6 | R013 — the audit record cannot name its subject | retired at the Elaboration E-2 close — exposure 3, Minor (Risk List, R013) | `analysis-only` | The subject is part of every audit row and of the append contract: the news item id, the AD user id, or the AD user id with the calendar date corrected (SS-03, Logical view AuditTrail, Process view write paths, Data View). The store columns exist (TBL-004, `ck_audit_subject`), and the design carries them: CLS-025 AuditRecord, the AuditEntry command and INT-008 hold `SubjectNewsItemId`, `SubjectAdUserId` and `SubjectCalendarDate`, INT-008 requires the subject of the event, and `AuditTrailWriter.ValidateSubject` holds the same rule (Design Model, Design Packages and Classes) | Reasoned, no code and no branch: the defect was a contract, not an unknown mechanism, and the cause is removed — the subject attributes are on the design class, the command and the interface per `ck_audit_subject`. Observed evidence: an audit row written through INT-008 carries its subject for each of the five SS-03 events, and a row with no subject is refused by `ck_audit_subject` (TC-040) |
| 7 | R014 — the three architectural mechanism branches merge into one line | 16, High | `single-mechanism` | One composition root: one module per component in `src/Portal.Web/Composition/`, each exposing `Add<Component>Module(IServiceCollection, IConfiguration)`, with `Program.cs` calling the module extensions and nothing else; configuration sections keyed per component and merged, never replaced. The three approved mechanism branches compose over that root at the avoid stage Issue #15 names instead of each rewriting `Program.cs`, `appsettings.json` and `Portal.Web.csproj` wholesale (ADR-002, Implementation View — Composition root) | One composition root built in `src/` and the three approved mechanism branches composed over that root and merged — the avoid stage the Risk List's R014 row names (Issue #15). Observed evidence required: a CI-successful run at the resulting head with `AddIdentityModule`, `AddDirectoryModule`, `AddClockingModule` and `AddExportModule` registered together and `appsettings.json` carrying the Identity, Ldap and Store sections together, and the Integrator's Architecture Build observed at the then-head of `main`. A branch that adds a component by rewriting `Program.cs`, `appsettings.json` or `Portal.Web.csproj` wholesale is the defect the mechanism removes |

The rank is the order in which the plan retires the risks: R014 is retired last because its mechanism composes the other three. R013 holds its rank as the record of where the audit-subject contract stood; its exposure and magnitude are the Risk List's own row for R013, not this document's.

No `candidates` disposition is recorded and no candidate feature branch is opened: no two mechanisms genuinely compete anywhere in this architecture — each volatile area has one decided mechanism. The four `single-mechanism` mechanisms are evolutionary and live in `src/` as the Construction baseline.

Risks of the register that no architectural mechanism owns and for which no retirement mode is recorded: R002 (adoption habits), R004 and R012 (human gates), R007 (measured spend), R010 (acceptance criteria on people), R011 (build state at the head of `main`, avoided by the Integrator's Architecture Build) — process risks owned by the Project Manager in the Risk List — and R005 (placeholder credential reaching the repository or a CI log), owned by the Integrator, answered by the configuration rule of CON-017 and the CI boundary of CON-015.

## Use-Case View
### Use cases prioritised by architectural significance

Priority for the Project Manager's iteration planning: risk carried, structural coverage, and declared criticality. All eleven are Must; the ranking is about architectural attention, not business priority.

| Rank | UC | Volatility | Why it is architecturally significant | Stresses |
|---|---|---|---|---|
| 1 | UC-001 Clock In and Clock Out | High | Only place where behaviour depends on a client-side script inside Razor Pages without an SPA; client timestamp, idempotency key and the 5-minute retry decide the component boundary between page and service | AC-005, CON-001, CON-012, NFR-001, R006, R008 |
| 2 | UC-007 Search Employee Directory | High | The one use case that reaches AD; decides the read-through shape, the empty-attribute behaviour and the absence of any local copy | CON-006, CON-007, R001, NFR-001 |
| 3 | UC-009 Export Monthly Clocking CSV | High | A fixed external contract (column set, month window, empty-vs-zero) that will change with reporting needs | FR-009, CON-008, CON-009 |
| 4 | UC-011 Correct or Insert Clockings | Medium | Writes the audit record with a previous value and a reason; the original is never overwritten | CON-002, NFR-003, R013 |
| 5 | UC-010 View All Employees' Clockings | Medium | The HR oversight surface over every employee's clockings; read-only, but wide | FR-010, NFR-001 |
| 6 | UC-006 Feature News Item | Medium | Carries the featured-at-most-one invariant that must hold wherever the write comes from | CON-003 |
| 7 | UC-003 Publish News Item, UC-004 Edit Published News Item, UC-005 Unpublish News Item | Low | One news record family and one audit family; unpublish hides and never deletes | CON-004, NFR-003, CON-021 |
| 8 | UC-008 Assign Worker Category | Low | The only write the portal makes about a person; two-column link only | CON-005, CON-007 |
| 9 | UC-002 Read Internal News | Low | Settled by the closed category list and newest-first ordering | CON-021, CON-003 |

### UC-001 Clock In and Clock Out — the clocking path exercised

```plantuml
@startuml
title UC-001 Clock In and Clock Out — architecture baseline exercised (Use-Case view)

actor "Employee\nSTK-004" as EMP
participant "COMP-001\nPortal Pages\n+ page script" as PAGES
participant "COMP-008\nIdentity and\nAuthorisation" as AUTH
participant "COMP-002\nClocking\nService" as CLK
database "COMP-011\nPortal Data Store" as DB

EMP -> PAGES : press the Clock In / Clock Out button
activate PAGES
PAGES -> PAGES : capture the time of the press;\ngenerate an idempotency key (AC-005)

alt network available
  PAGES -> AUTH : validate session + AD group\n(NFR-004, NFR-005)
  activate AUTH
  AUTH --> PAGES : authenticated employee\n(sAMAccountName — CON-009)
  deactivate AUTH
  PAGES -> CLK : POST clocking(clientTimestamp, idempotencyKey)
  activate CLK
  CLK -> DB : insert clocking if idempotency key is new,\nelse no-op (R008)
  activate DB
  DB --> CLK : stored / duplicate-ignored
  deactivate DB
  CLK --> PAGES : recorded time in UTC (CON-008)
  deactivate CLK
  PAGES --> EMP : confirmation, time in Europe/Madrid
else network down
  PAGES -> PAGES : hold the press in localStorage;\nretry the POST for up to 5 minutes
  note right
    One action, one queue, one entity.
    Beyond 5 minutes the employee reports
    the clocking to HR (CON-002).
  end note
end

deactivate PAGES

note over DB
  The stored timestamp is the client timestamp, not the receipt time (AC-005);
  the unique idempotency key is what makes a retried POST a no-op.
  At most one clocking pair per calendar day in Europe/Madrid (CON-001).
  CalendarDate is resolved in Europe/Madrid at accept time and stored.
end note
note over CLK
  No audit row is written on this path. SS-03 is the audited-event
  authority: news publish, edit and unpublish, worker-category change,
  and HR clocking correction or insertion — the employee's own press
  is not an audited event. The stored clocking row already carries who
  (sAMAccountName, CON-009) and when (the client timestamp, in UTC).
end note
@enduml
```

The clocking press is one insert into the clocking family and nothing else: the stored row carries the identity, the client timestamp and the calendar date, so no audit append rides the 1-second path (NFR-001, SS-03).

### UC-007 Search Employee Directory — the LDAP read path exercised

```plantuml
@startuml
title UC-007 Search Employee Directory — architecture baseline exercised (Use-Case view)

actor "Employee\nSTK-004" as EMP
participant "COMP-001\nPortal Pages" as PAGES
participant "COMP-006\nDirectory\nSearch" as DIR
participant "COMP-010\nAD Directory\nGateway" as GATE
participant "COMP-007\nWorker Category\nRegistry" as CAT
database "COMP-011\nPortal Data Store" as DB
participant "Active Directory\nLDAP — external (CON-006)" as AD

EMP -> PAGES : search (name | department | office)\n+ optional category filter
activate PAGES
PAGES -> DIR : search(criteria, categoryFilter)
activate DIR

DIR -> GATE : read the six AD-owned fields
activate GATE
GATE -> AD : LDAP query — placeholder host and base DN\n(CON-017)
activate AD
AD --> GATE : matching entries — job title or\nextension may be empty (R001)
deactivate AD
GATE --> DIR : entries keyed by AD user id
deactivate GATE

DIR -> CAT : read categories for the returned ids
activate CAT
CAT -> DB : select AD user id -> category
activate DB
DB --> CAT : link rows (may be absent — CON-005)
deactivate DB
CAT --> DIR : id -> category map
deactivate CAT

alt LDAP unreachable
  DIR --> PAGES : error
  PAGES --> EMP : no-connection message —\nnothing cached (AC-005)
else success
  DIR -> DIR : render empty attributes empty —\nno invented default (R001, CON-005); apply the filter
  DIR --> PAGES : entries with the six AD fields + category
  deactivate DIR
  PAGES --> EMP : colleague list, category column
  deactivate PAGES
end

note right of CAT
  CON-007: the portal's own person record is the
  two-column link AD user id -> category.
  No employee table exists; the read is a join by id.
end note
note over AD
  Read only, never written, never copied locally (CON-006).
  No sync job, no reconciliation, no conflict (CON-007).
end note
@enduml
```

### UC-009 Export Monthly Clocking CSV — the export contract exercised

```plantuml
@startuml
title UC-009 Export Monthly Clocking CSV — architecture baseline exercised (Use-Case view)

actor "HR Administrator\nHR AD group — NFR-005" as HR
participant "COMP-001\nPortal Pages" as PAGES
participant "COMP-008\nIdentity and\nAuthorisation" as AUTH
participant "COMP-004\nClocking Report\nExport" as EXP
participant "COMP-010\nAD Directory\nGateway" as GATE
database "COMP-011\nPortal Data Store" as DB
participant "Active Directory\nLDAP read only" as AD

HR -> PAGES : select a calendar month to export
activate PAGES
PAGES -> AUTH : is the caller in the HR AD group?
activate AUTH
AUTH --> PAGES : yes / no (NFR-005 — server-side)
deactivate AUTH

alt HR group member
  PAGES -> EXP : export(month)
  activate EXP
  EXP -> DB : read clockings of the month window\nin Europe/Madrid (CON-008)
  activate DB
  DB --> EXP : clockings — one per employee per date,\ncorrected flag, idempotency key
  deactivate DB

  EXP -> GATE : resolve full name for each AD user id
  activate GATE
  GATE -> AD : LDAP read — read only (CON-006)
  AD --> GATE : full name (may be partially populated)
  deactivate GATE
  GATE --> EXP : id -> full name
  deactivate GATE

  EXP -> EXP : one row per employee per date with a clocking;\nempty ClockOut and HoursWorked on an incomplete day;\nCorrected Y/N; column order fixed (FR-009)
  EXP --> PAGES : CSV stream
  deactivate EXP
  PAGES --> HR : the file
else not an HR group member
  PAGES --> HR : refused — no export (NFR-005)
end

deactivate PAGES

note right of EXP
  EmployeeId is the AD sAMAccountName from the authenticated
  session, written as-is — no mapping table (CON-009).
  A day with no clocking produces no row.
  HoursWorked is computed from recorded times, not from the
  minute-rounded display values (FR-009).
  Corrected = Y is derived from the presence of a correction row
  for that employee and calendar date.
end note
@enduml
```

### UC-011 Correct or Insert Clockings — the audited correction path exercised

```plantuml
@startuml
title UC-011 Correct or Insert Clockings — the correction recorded as a new fact, with its audit row in the same transaction

actor "HR Administrator\nHR AD group — NFR-005" as HR
participant "COMP-001\nPortal Pages" as PAGES
participant "COMP-008\nIdentity and\nAuthorisation" as AUTH
participant "COMP-003\nHR Clocking\nOperations" as HROP
participant "COMP-009\nAudit Trail" as AUDIT
database "COMP-011\nPortal Data Store" as DB

HR -> PAGES : pick the employee and the calendar date,\nenter the times and the free-text reason
activate PAGES
PAGES -> AUTH : validate session and HR AD group (NFR-005)
activate AUTH
AUTH --> PAGES : HR level, or refused
deactivate AUTH

alt not in the HR AD group
  PAGES --> HR : refused server-side — no self-service correction path (CON-002)
else HR level
  PAGES -> HROP : correctOrInsert(employee, date, times, reason)
  activate HROP
  HROP -> HROP : validate — one calendar day in Europe/Madrid (CON-001);\nreason present (CON-002)
  HROP -> DB : begin transaction
  activate DB
  DB -> DB : insert the correction as a NEW clocking row superseding the\neffective row of its kind — the original row is never updated\nand never deleted (CON-002)
  HROP -> AUDIT : append(subject = employee id + calendar date,\nwho, when, previous value, reason)
  activate AUDIT
  AUDIT -> DB : insert the audit row — same transaction (NFR-003)
  DB --> AUDIT : ok
  deactivate AUDIT
  DB --> HROP : commit
  deactivate DB
  HROP --> PAGES : correction stored, day marked corrected
  deactivate HROP
  PAGES --> HR : confirmation — the day now exports Corrected = Y (FR-009)
end

deactivate PAGES

note over DB
  A failed audit insert fails the whole correction: a correction
  without its audit record never commits.
end note
note over AUDIT
  The audit row names its subject — the employee and the calendar
  date corrected (R013), otherwise the row cannot say whose day it
  was. It is also the only audit family that carries a previous
  value and a free-text reason (SS-03).
end note
@enduml
```

The correction path is the only place where three components write together: COMP-003 writes the correcting row, COMP-009 the audit row, and both commit through COMP-011 in one transaction. The original clocking row is never updated and never deleted — the correction is a new row that supersedes the effective one, so the previous value in the audit record is still a readable row.

### Which component answers which use case

The Realizes edges from this document: COMP-001 to all eleven (it renders every screen); COMP-002 to UC-001; COMP-003 to UC-010 and UC-011; COMP-004 to UC-009; COMP-005 to UC-002, UC-003, UC-004, UC-005, UC-006; COMP-006 to UC-007; COMP-007 to UC-008. COMP-008, COMP-009, COMP-010, COMP-011 and COMP-012 are mechanism and boundary carriers: they derive from the requirements and constraints they answer and are depended on by the components above, rather than realizing a use case of their own.

## Logical View
### Component diagram — layers, components and interfaces

```plantuml
@startuml
title Portal — architecture baseline: components, layers and interfaces (Logical view)

skinparam componentStyle rectangle

package "Presentation — Razor Pages, no SPA (CON-012)" {
  component "COMP-001\nPortal Pages\n+ clocking page-level script (AC-005)" as COMP001
}

package "Application — .NET 10 REST API, one deployable (CON-011)" {
  component "COMP-002\nClocking Service" as COMP002
  component "COMP-003\nHR Clocking Operations" as COMP003
  component "COMP-004\nClocking Report Export" as COMP004
  component "COMP-005\nNews Service" as COMP005
  component "COMP-006\nDirectory Search" as COMP006
  component "COMP-007\nWorker Category Registry" as COMP007
}

package "Cross-cutting mechanisms" {
  component "COMP-008\nIdentity and Authorisation" as COMP008
  component "COMP-009\nAudit Trail" as COMP009
}

package "Integration" {
  component "COMP-010\nAD Directory Gateway\nLDAP read only" as COMP010
}

package "Persistence" {
  component "COMP-011\nPortal Data Store\nPostgreSQL 18" as COMP011
}

package "Hosting boundary — internal network only (NFR-007)" {
  component "COMP-012\nPortal Host and\nPublication Boundary" as COMP012
}

interface "Clocking" as ICLK
interface "HRClocking" as IHRC
interface "ClockingExport" as IEXP
interface "News" as INEWS
interface "DirectorySearch" as IDIR
interface "CategoryRegistry" as ICAT
interface "Authorisation" as IAUTH
interface "AuditTrail" as IAUD
interface "ADDirectoryRead" as IAD
interface "PortalStore" as ISTORE
interface "PortalEndpoint" as IEND

COMP002 -up- ICLK
COMP003 -up- IHRC
COMP004 -up- IEXP
COMP005 -up- INEWS
COMP006 -up- IDIR
COMP007 -up- ICAT
COMP008 -up- IAUTH
COMP009 -up- IAUD
COMP010 -up- IAD
COMP011 -up- ISTORE
COMP012 -up- IEND

COMP001 --> ICLK
COMP001 --> IHRC
COMP001 --> IEXP
COMP001 --> INEWS
COMP001 --> IDIR
COMP001 --> ICAT

COMP002 ..> IAUTH
COMP003 ..> IAUTH
COMP004 ..> IAUTH
COMP005 ..> IAUTH
COMP006 ..> IAUTH
COMP007 ..> IAUTH

COMP003 ..> IAUD
COMP005 ..> IAUD
COMP007 ..> IAUD

COMP002 ..> ISTORE
COMP003 ..> ISTORE
COMP004 ..> ISTORE
COMP005 ..> ISTORE
COMP006 ..> ISTORE
COMP007 ..> ISTORE

COMP006 ..> IAD
COMP006 ..> ICAT
COMP004 ..> IAD
COMP004 ..> ICAT

note bottom of COMP010
  CON-006, CON-017: the six AD-owned fields are read over LDAP
  against configuration placeholder values; the team tests against a
  stand-in directory carrying empty job title and extension (R001).
  Group membership is not an operation of this interface — the HR
  level comes from the AD group claim of the authenticated session
  (NFR-005, ADR-006).
end note
note bottom of COMP009
  NFR-003, SS-03: append-only; written in the same transaction as the
  audited change; read directly from the database. No in-portal view.
  Its consumers are COMP-003, COMP-005 and COMP-007 only — the
  employee's own clocking press (COMP-002) is not an audited event.
  Every row names its subject: the news item id, the AD user id, or the
  AD user id and calendar date (NFR-003, R013).
end note
note bottom of COMP005
  CON-003: at most one featured item — enforced in the data store so it
  holds wherever the change comes from, not only in one form.
end note
note bottom of COMP011
  Four record families only: clockings, news items, the worker-category
  link (CON-007), audit records. No employee table, no sync state.
end note
note bottom of COMP012
  NFR-007: the one ASP.NET Core process is published on the internal
  estate only — its HTTPS endpoint is bound to the internal network,
  no external endpoint and no cloud node exists. PortalEndpoint is
  consumed by the corporate browser (Deployment view); no internal
  component calls it.
end note
@enduml
```

### Components

| Component | Responsibility | The single decision it encapsulates |
|---|---|---|
| COMP-001 Portal Pages | Renders every screen in the authoritative design (CON-019) and carries the one page-level script the clocking page needs (CON-012) | How a clocking press is captured in the browser — press time, idempotency key, localStorage retry (AC-005) |
| COMP-002 Clocking Service | Records a clocking press and returns the employee's current-month history | How a clocking press is accepted and de-duplicated: client timestamp, unique idempotency key, one pair per calendar day (AC-005, CON-001) |
| COMP-003 HR Clocking Operations | Lists all employees' clockings for a month; corrects or inserts a clocking without overwriting the original | How a correction is recorded as a new fact with a previous value and a reason (CON-002) |
| COMP-004 Clocking Report Export | Produces the monthly CSV in the declared contract | The CSV contract itself — the one external interface whose column set will change with reporting needs (FR-009) |
| COMP-005 News Service | Publishes, edits, unpublishes, features and lists news items | The news lifecycle and the featured-at-most-one invariant (CON-003, CON-004) |
| COMP-006 Directory Search | Searches AD by name, department or office, joins the category by id, applies the category filter | The shape of the LDAP read and the behaviour on empty attributes (R001, CON-006) |
| COMP-007 Worker Category Registry | Reads, assigns and clears the two-column category link | The one person field the portal owns and its closed list (CON-005, CON-007) |
| COMP-008 Identity and Authorisation | Resolves session identity and the two AD-group authorisation levels; enforces them per request | The authorisation model — two AD-group levels and nothing more (NFR-005) |
| COMP-009 Audit Trail | Appends audit records for the events SS-03 names — news publish, edit, unpublish, worker-category change, HR clocking correction or insertion — each naming its subject | The audit record shape and its append-only, same-transaction property (NFR-003, R013) |
| COMP-010 AD Directory Gateway | Reads the six AD-owned fields over LDAP | The isolation of the AD integration: placeholders in configuration, stand-in in test, read-only always (CON-006, CON-017) |
| COMP-011 Portal Data Store | Persists the four record families and enforces their invariants | Persistence on PostgreSQL 18 with invariants held in the store, not in one code path (CON-013, CON-003, AC-005) |
| COMP-012 Portal Host and Publication Boundary | Publishes the one application process on the internal estate with no external endpoint | Where the portal is reachable from — the internal network only, with no other serving surface (NFR-007) |

### Interfaces

| Interface | Offered by | Contract |
|---|---|---|
| Clocking | COMP-002 | Record a press from a client timestamp plus idempotency key; return the stored clocking; read the caller's own current-month history |
| HRClocking | COMP-003 | List all employees' clockings for a month; correct or insert one with a previous value and a free-text reason |
| ClockingExport | COMP-004 | Produce the CSV for one calendar month per the declared contract |
| News | COMP-005 | List published items newest first, filter by category, return the featured item; publish, edit, unpublish, feature |
| DirectorySearch | COMP-006 | Search by name, department or office; optional category filter; return the six AD fields plus category |
| CategoryRegistry | COMP-007 | Read, assign or clear the category of an AD user id from the closed list |
| Authorisation | COMP-008 | Resolve the caller's identity and the HR/employee level; refuse a non-HR caller on HR operations |
| AuditTrail | COMP-009 | Append an audit record for an event SS-03 names, carrying the subject that event is about — the news item id, the AD user id, or the AD user id and calendar date — and the actor and the timestamp. A record without a subject is refused. No read path is offered in the portal |
| ADDirectoryRead | COMP-010 | Read the six AD-owned fields over LDAP; read only |
| PortalStore | COMP-011 | Persist and query the four record families |
| PortalEndpoint | COMP-012 | Serve the portal over HTTPS to the corporate browser, bound to the internal network only (NFR-007) |

### Dependency rules

- A component depends only on the interfaces of the components it uses; no component holds a reference to another component's concrete types (the diagram shows interface dependencies only).
- COMP-001 depends on the six application interfaces; it never reaches COMP-009, COMP-010 or COMP-011 directly.
- COMP-010 is the only component that speaks to AD, and COMP-008 is the only component that resolves the authorisation level. Group membership is not read through COMP-010: the HR level comes from the AD group claim of the authenticated session (NFR-005, ADR-006).
- COMP-006 and COMP-004 join the worker category through CategoryRegistry (COMP-007) by AD user id; neither reads the category link itself.
- COMP-011 is the only component that speaks SQL. The audit append of COMP-009 and the change it records — including the HR correction of COMP-003 — share one transaction through it; a clocking press through COMP-002 is one insert with no audit write on its path (SS-03).
- COMP-012 is the only publication boundary: every request enters through it and nothing outside the internal network can reach it (NFR-007).

### Design guidelines

Rules the Designer and the Implementer hold to when they refine this baseline. Each follows from a decision already stated above; none adds a mechanism.

| Guideline | Rule | From |
|---|---|---|
| Interface only across a boundary | A component calls another component through the interface of the Logical view, never through its concrete types. A class the Designer places inside a component is not referenced from outside it | ADR-002, Dependency rules |
| Identity and level resolved once | The caller's identity and HR/employee level are read from the session at the request boundary by COMP-008; no other component resolves identity, and no component reads the worker category to decide access | NFR-005, ADR-006 |
| Authorisation is server-side | Hiding a control is presentation only; the operation is refused by the server for a non-HR caller | SS-02 |
| No employee table, ever | Never add a local store, cache or projection of the six AD fields. A read of employee data goes to COMP-010 | CON-006, CON-007 |
| Employee fields are read-only | No write path to Active Directory exists; the worker category is written to the portal's own two-column link and nowhere else | CON-006, CON-005 |
| Invariants are store constraints | A rule that must hold for every write path is a constraint of the database, not a check in one handler: the featured flag, the idempotency key, the supersession, one effective clocking per kind per day | ADR-004, CON-001, CON-003 |
| Never update or delete a clocking row or an audit row | Both families are append-only; a correction is a new row superseding the effective one; unpublishing flips a flag | CON-002, CON-004 |
| An audited change and its audit row share one transaction | The three audited write paths — news, worker category, HR correction — call COMP-009 inside the same transaction that writes the change. The ordinary clocking press does not call COMP-009 at all | SS-03, ADR-007 |
| An audit record names its subject | Every audit append carries the subject the event is about — the news item id, the AD user id, or the AD user id and calendar date. Actor and time alone do not satisfy NFR-003 | NFR-003, R013 |
| The calendar date is resolved once, in Europe/Madrid | Resolve it at accept time and store it; never derive the day from a timestamp at query time. Timestamps are stored in UTC and displayed in Europe/Madrid | CON-008, SS-04 |
| Closed lists are enums, not tables | The worker categories and the news categories are constants in the domain plus a store check constraint. No administration surface, no lookup table a user could extend | CON-005, CON-021 |
| Empty is empty | An absent value — no category, empty extension, missing clock-out — is rendered or exported empty; never a zero, never a default, never an invented value | CON-005, R001, FR-009 |
| No client-side framework, no client-side router | Pages are server-rendered; the only client-side script is the clocking page's retry script, using plain browser APIs | CON-012, AC-005 |
| Configuration holds the placeholders | OIDC and LDAP settings come from configuration, never from code; the team's tests point them at the stand-ins | CON-017 |
| No scheduler, no background worker, no queue | Nothing runs between requests; the export is HR-initiated, the clocking retry lives in the browser | Process View |
| Do not add a technology | The stack is the Technology baseline above and the three libraries named there. A new dependency is a Change Request, not an implementation detail | Pinned baseline, R009 |

### Refusal types across a component boundary

An interface contract includes the refusals its operations raise. A consumer that must answer a refusal inline names the refusal type to catch it — that name is the contract, not a call into the component that declares it.

```plantuml
@startuml
title Portal — the refusal an interface declares is part of its contract and is answered inline by its consumer (Logical view)

skinparam componentStyle rectangle

component "COMP-001 Portal Pages\nCLS-004 DirectoryView · CLS-007 ClockingReportPage" as C001
component "COMP-006 Directory Search" as C006
component "COMP-004 Clocking Report Export" as C004
component "COMP-010 AD Directory Gateway\nwhere DirectoryReadUnavailableException is declared" as C010

interface "INT-005 DirectorySearch" as I005
interface "INT-003 ClockingExport" as I003
interface "INT-009 ADDirectoryRead" as I009

component "DirectoryReadUnavailableException\n«refusal»" as EXC

C001 --> I005 : SearchAsync — the interface
C001 --> I003 : ExportMonthAsync — the interface
C006 --> I009 : ReadEmployeesAsync — the interface
C004 --> I009 : ReadEmployeesAsync — the interface

I005 ..> EXC : declared refusal of the contract
I003 ..> EXC : declared refusal of the contract
I009 ..> EXC : declared refusal of the contract
C001 ..> EXC : caught — answered inline as the no-connection state

note bottom of EXC
  Catching the declared refusal is the contract's answer, not a call into
  COMP-010: no page invokes an operation of COMP-010 and no page holds an
  adapter, repository or store type (Logical view — Dependency rules).
  Relocating the declaration to the component that offers the interface is
  the Designer's next refinement of INT-005.
end note
@enduml
```

`DirectoryReadUnavailableException` is declared in the COMP-010 area (`src/Portal.Infrastructure/AdDirectory`) and caught by `CLS-004 DirectoryView` and `CLS-007 ClockingReportPage` to render the no-connection state (AC-005, UC-009 A7). The names a page imports are therefore `Portal.Api.*` for the interfaces, `Portal.Api.Identity` for `INT-007`'s refusals, and this one declaration of the integration area.

The boundary holds: no page calls an operation of COMP-010, and no page holds an adapter, repository or store type. What the Implementation View draws (COMP-001 → COMP-006, COMP-007, COMP-004, COMP-002, COMP-008 through their interfaces) is unchanged. The open item is the Design Model's: INT-005's contract row is silent on the refusal its consumer must catch, and moving the declaration to the component that offers the interface is the Designer's refinement.

## Process View
```plantuml
@startuml
title Portal — Process view: one deployable, request-scoped, no background work

skinparam componentStyle rectangle

node "Portal process — ASP.NET Core on .NET 10 (CON-011)" as PROC {
  component "Request pipeline\none request-scoped unit of work" as REQ
  component "Razor Pages rendering\n+ one page-level script on the clocking page" as RP
  component "REST API handlers\nCON-011" as API
  component "LDAP read — synchronous, per request" as LDAPCALL
}

database "PostgreSQL 18\nconnection pool" as PG

REQ --> RP
REQ --> API
API --> LDAPCALL
API --> PG : transaction per request —\nclocking press: one insert, no audit row;\nHR correction: new row + its audit row (SS-03)
LDAPCALL --> PG : category join by AD user id

note right of PROC
  No background service, no scheduler, no sync job,
  no queue consumer. Nothing runs when no request is
  in flight: the CSV export is HR-initiated (UC-009) and
  no automatic featuring rule exists (CON-003).
  AC-005's retry lives in the browser, not on the server.
end note
note bottom of PG
  Concurrency that matters: two retried POSTs of one clocking press
  can arrive together (AC-005). The unique idempotency key resolves
  them in the store — one insert wins, the other is a no-op (R008).
  The featured-at-most-one invariant (CON-003) is likewise enforced by
  the store, so it holds whichever code path writes it.
end note
@enduml
```

- **One deployable process.** The Razor Pages UI and the REST API share one ASP.NET Core application. Nothing is scheduled: the CSV export is HR-initiated, and no rule promotes a news item by itself (CON-003).
- **The only concurrency that matters is a retried clocking POST.** Two copies of one press can arrive together on the AC-005 path; the store's unique idempotency key makes one insert win and the other a no-op (R008).
- **Shared-state invariants are enforced in the store.** The featured-at-most-one rule (CON-003) and the one-pair-per-day rule (CON-001) are properties of the data, so they hold for every write path and not only for the form HR happens to use.
- **A clocking press is one insert with no audit write on its path.** SS-03 is the audited-event authority — news publish, edit and unpublish, worker-category change, and HR clocking correction or insertion. The ordinary press stores its own row, which already carries who (sAMAccountName) and when (the client timestamp in UTC); the append-only audit insert sits on the HR correction path (UC-011) and on the news and category paths.
- **No server-side cache of employee data.** A cache of the six AD fields would be the local copy CON-006 forbids; the directory read is per request.
- **Reachability is a process-level property too.** The process listens on the internal estate only, behind COMP-012's publication boundary; there is no other serving surface (NFR-007).

### The transaction boundary of each write path

```plantuml
@startuml
title Process view — the transaction boundary of each write path

|Request scope|
start
:the request enters the one ASP.NET Core process (ADR-001);

if (which write path is this?) then (clocking press — COMP-002)
  :one INSERT of the clocking row, carrying the client\ntimestamp and the idempotency key;
  :commit — a repeated key returns the stored row and writes nothing (AC-005);
  note right
    No audit row on this path (SS-03): the stored
    row already carries who and when.
  end note
elseif (news write — COMP-005) then (news)
  :BEGIN — the news row and its audit row share one transaction;
  :write the news item;
  if (the featured flag is being set on this item?) then (yes)
    :clear the featured flag of the currently featured item\nin the same transaction (CON-003);
  else (no)
  endif
  :append the audit row — subject = the news item id,\nauthor, timestamp (NFR-003, R013);
  :COMMIT — the store's partial unique index holds at most one featured;
elseif (worker category change — COMP-007) then (category)
  :BEGIN;
  :write the two-column link, or remove it on a clear (CON-007);
  :append the audit row — subject = the AD user id whose category\nchanged, author, timestamp (NFR-003, R013);
  :COMMIT;
else (HR correction or insertion — COMP-003)
  :BEGIN;
  :insert the correction as a new clocking row superseding the\neffective row of its kind — the original is kept (CON-002);
  :append the audit row — subject = the employee id and the calendar\ndate, who, when, previous value, reason (NFR-003, R013);
  :COMMIT;
endif

note right
  The audited change and its audit row commit or fail together;
  no audited path writes without its audit record.
  Every audit row names its subject — a row with actor and time
  alone cannot say what it audited (NFR-003, R013).
end note
stop
@enduml
```

- **The audited change and its audit row are one transaction.** COMP-003, COMP-005 and COMP-007 each commit their change and its audit append through COMP-011 together. A failed audit insert fails the change — the intended behaviour for a compliance record (ADR-007).
- **The ordinary clocking press is one insert and no audit append.** It commits alone; a repeated idempotency key returns the stored row and writes nothing (AC-005, R008).
- **The featured invariant is resolved inside the writing transaction.** The previous featured item is cleared and the new flag set in the same transaction, and the store's partial unique index is the backstop if two writes race.
- **A correction supersedes rather than updates.** No write path updates or deletes an existing clocking row or an audit row.
- **Every audit record names its subject.** Each of the three audited write paths appends a row carrying the news item id, the AD user id, or the employee id and calendar date it concerns — without it the row cannot be attributed to what it audited (NFR-003, R013).

## Deployment View
The Deployment Model optional artifact is not produced — its trigger has not fired; the deployment topology is this section.

```plantuml
@startuml
title Portal — deployment topology (Deployment view)

node "Corporate workstation\n«device» — 3 offices" as WS {
  artifact "Chrome or Edge\ncurrent versions (NFR-006)" as BROWSER
}

node "Internal corporate network — reachable only from inside (NFR-007)" as LAN {
  node "Windows Server estate\nexisting, operated by Infrastructure (CON-010)" as ESTATE {
    node "Portal application host" as APPHOST {
      artifact "COMP-012\nPortal Host and Publication Boundary\nHTTPS endpoint bound to the internal network\n(NFR-007)" as BOUNDARY {
        artifact "Portal\nASP.NET Core on .NET 10\nRazor Pages + REST API (CON-011, CON-012)" as PORTAL
      }
    }
    node "Database instance" as DBHOST {
      artifact "PostgreSQL 18\nmajor pinned, patch floats (CON-013)" as PG
    }
  }
  node "Keycloak\n«existing system» (CON-014)" as KC {
    artifact "OIDC provider\nnot installed, not configured by this project" as KCSVC
  }
  node "Active Directory domain controllers\n«existing system» — 3 offices (CON-006)" as AD
}

node "Hosted CI — SCM provider (CON-015)" as CI

BROWSER --> BOUNDARY : HTTPS, internal network only\n(NFR-007, NFR-001)
BOUNDARY --> PORTAL
PORTAL --> PG : SQL, same estate
PORTAL --> KCSVC : OIDC authorization-code redirect\nintra-network (CON-014)
PORTAL --> AD : LDAP read only (CON-006)
CI ..> PORTAL : builds and tests the artifact;\nno production data or credential;\nnever deploys (CON-015)

note bottom of LAN
  No internet node exists in this topology. The OIDC redirect and the
  LDAP read are both intra-network calls, so sign-in keeps working
  with no internet link (CON-014). No cloud node holds Keycloak.
end note
note right of BOUNDARY
  COMP-012 is the only publication surface of the portal (NFR-007):
  the one endpoint published on the internal estate, with no external
  endpoint and no second serving surface.
end note
note right of PG
  Backup and restore are Infrastructure's existing practice,
  confirmed with a verified restore test (CON-020).
end note
@enduml
```

| Node | What runs there | Owned by | Constraint |
|---|---|---|---|
| Corporate workstation | Current Chrome or Edge; the clocking page's script keeps a press in localStorage for up to 5 minutes | Cuba Corp employees (STK-004) | NFR-006, AC-005 |
| Portal application host | COMP-012 publishes the one ASP.NET Core application on .NET 10 over an HTTPS endpoint bound to the internal network | Infrastructure operates, the team deploys the artifact | CON-010, CON-011, CON-012, NFR-007 |
| Database instance | PostgreSQL 18, major pinned; backup and restore are Infrastructure's existing practice | Infrastructure | CON-013, CON-020 |
| Keycloak | The existing OIDC provider inside the corporate network | Infrastructure (STK-003) | CON-014 — no installation, provisioning or realm work by this project |
| Active Directory domain controllers | The six employee fields and AD group membership | Infrastructure (STK-003) | CON-006 — read only, never written |
| Hosted CI | Build and test of the artifact | Configured SCM provider | CON-015 — no production data or credential, never deploys |

NFR-007 is realized here at topology level and carried at component level by COMP-012: the portal has exactly one publication surface, bound to the internal corporate network, with no external endpoint and no internet node in the topology. No other node or path reaches the portal.

One deployment unit: the single ASP.NET Core application of ADR-001 is the only artifact deployed on the portal application host; there is no second service, no scheduled job and no queue consumer to place.
## Implementation View
```plantuml
@startuml
title Portal — Implementation view: static source organisation

skinparam componentStyle rectangle

package "src/" {
  package "Portal.Web\nRazor Pages — CON-012" {
    component "Pages/Clocking" as P_CLK
    component "Pages/News" as P_NEWS
    component "Pages/Directory" as P_DIR
    component "Pages/HrClocking" as P_HR
    component "wwwroot/js/clocking-retry.js\npage-level script (AC-005)" as P_JS
    component "Composition\ncomposition root: binds an interface\nof the Logical view to its implementation" as P_COMP
    component "Composition/IdentityModule\nOIDC client of SS-01 — OpenIdConnect 10.0.0" as P_OIDC
  }
  package "Portal.Api\n.NET 10 REST API — CON-011" {
    component "Clocking\nCOMP-002" as A_CLK
    component "News\nCOMP-005" as A_NEWS
    component "Directory\nCOMP-006" as A_DIR
    component "Category\nCOMP-007" as A_CAT
    component "HRClocking\nCOMP-003" as A_HR
    component "Export\nCOMP-004" as A_EXP
    component "Identity\nCOMP-008" as A_AUTH
  }
  package "Portal.Domain" {
    component "Clocking rules\nNews rules\nDirectory rules\nClosed value lists" as DOM
  }
  package "Portal.Infrastructure" {
    component "LdapDirectoryAdapter\nCOMP-010 — CON-006, CON-017" as INF_LDAP
    component "NpgsqlPersistence\nCOMP-011 — CON-013" as INF_DB
    component "AuditWriter\nCOMP-009 — NFR-003, SS-03" as INF_AUD
    component "PortalHost\nCOMP-012 — NFR-007" as INF_HOST
  }
}

package "deploy/sql" {
  component "0001_baseline.sql\nschema-migration convention:\none numbered file per migration,\napplied in order" as SQL_BASE
}

package "tests/" {
  component "Unit — domain rules" as T_UNIT
  component "Integration — persistence constraints on\nan ephemeral PostgreSQL 18 (CON-013, CON-015)" as T_INT
  component "Stand-ins — CON-017: a directory the gateway\nbinds to over TCP, a test OIDC issuer" as T_STAND
  component "Script harness — executes the page script\n(AC-005)" as T_JS
  component "Acceptance — AC-001..AC-005" as T_ACC
}

P_CLK --> A_CLK
P_CLK --> A_EXP
P_NEWS --> A_NEWS
P_DIR --> A_DIR
P_DIR --> A_CAT
P_HR --> A_HR
P_HR --> A_EXP
P_JS ..> P_CLK : embedded on the page
P_COMP ..> A_CLK : binds INT-001 to its implementation
P_COMP ..> INF_DB : binds the store record family
P_OIDC ..> A_AUTH : binds INT-007 and the SS-01 challenge scheme
A_CLK --> DOM
A_NEWS --> DOM
A_DIR --> DOM
A_CAT --> DOM
A_HR --> DOM
A_EXP --> DOM
A_CLK ..> INF_DB : IClockingRepository — the clocking record family of INT-010
INF_DB --> DOM : references the domain types only
A_CLK --> A_AUTH
A_NEWS --> A_AUTH
A_DIR --> A_AUTH
A_CAT --> A_AUTH
A_HR --> A_AUTH
A_EXP --> A_AUTH
A_DIR --> INF_LDAP
A_EXP --> INF_LDAP
A_NEWS --> INF_AUD
A_CAT --> INF_AUD
A_HR --> INF_AUD
INF_AUD --> INF_DB
INF_HOST ..> P_OIDC : hosts the one process
SQL_BASE ..> INF_DB : creates TBL-001..TBL-004, their constraints and GRANTs
T_INT ..> INF_DB
T_INT ..> SQL_BASE : applies the migration
T_INT ..> INF_LDAP
T_STAND ..> T_INT
T_JS ..> P_JS
T_ACC ..> P_CLK

note bottom of SQL_BASE
  Schema migrations live in deploy/sql/, outside the src/ + tests/ build
  tree — the only source artefacts there. Infrastructure applies them to
  the estate's PostgreSQL 18 at deployment; CI applies them to the
  ephemeral PostgreSQL 18 the constraint tests run on (CON-015).
end note
note bottom of INF_LDAP
  Configuration placeholders only — LDAP host, bind account and base DN
  (CON-017). Infrastructure writes the real values at deployment.
end note
note bottom of INF_AUD
  SS-03 is the audited-event authority: AuditWriter is called only by
  news publish/edit/unpublish, worker-category change and HR clocking
  correction or insertion. The ordinary clocking press — Pages/Clocking
  to Clocking, UC-001 — does not go through AuditWriter.
end note
note bottom of T_INT
  Every adapter is exercised against the team's stand-ins, never the
  real Keycloak or AD (CON-017). CI builds and tests only; it never
  deploys and holds no production credential (CON-015).
end note
note bottom of P_COMP
  The composition root is the only place where an interface of the
  Logical view is bound to its implementation. A page of COMP-001
  holds no concrete repository, adapter or authorizer type.
end note
note bottom of P_OIDC
  SS-01 is host middleware: the authentication and challenge schemes and
  the OIDC client are configured where the request pipeline is assembled
  — in the composition root, beside the binding of INT-007 to CLS-023.
  Issuer, client id and client secret are configuration placeholders
  (CON-017); Infrastructure writes the real ones at deployment.
end note
@enduml
```

The static organisation mirrors the Logical view: one web area, one API area, one domain area, one infrastructure area, a schema-migration area, and a test area that exercises every adapter against the CON-017 stand-ins. There is no sync area and no reconciliation module — nothing to synchronise, nothing to reconcile (CON-007). `AuditWriter` is an infrastructure dependency of the news, category and HR-clocking areas only (SS-03): the ordinary clocking press reaches persistence through the domain rules without passing through it. `Portal.Web/Composition` is the composition root — the one place an interface of the Logical view is bound to its implementation, and the one place the OIDC client of SS-01 is configured, because the authentication and challenge schemes belong to the request pipeline the host assembles and not to any adapter the domain calls; the project dependency direction follows it: `Portal.Domain` references no other project, `Portal.Infrastructure` references the domain, `Portal.Api` references both, and `Portal.Web` references them at the composition root. The Integrator's build environment owns the concrete project file layout; this is its baseline shape.

### Source-tree conventions

| Path | What lives there | Rule |
|---|---|---|
| `.github/workflows/` | The project's one build definition — `ci.yml` (CON-015) | One pipeline file and one path only. A second path carrying a workflow file is a second build definition and is removed from the tree, not emptied. CI builds and tests the artifact; it never deploys and holds no production credential (CON-015) |
| `src/Portal.Web/` | Razor Pages and `wwwroot/js/clocking-retry.js` | Server-rendered; the one page-level script is the only client-side code (CON-012) |
| `src/Portal.Web/Composition/` | One module per application component — `ClockingModule`, `IdentityModule`, `DirectoryModule`, `ExportModule` | The composition root. A module exposes `Add<Component>Module(IServiceCollection, IConfiguration)` and, where the component owns an HTTP route, `Map<Component>Endpoints(WebApplication)`. The route is mapped by the module of the component that owns it; its request parsing and status translation live in that component's own area, never in `Program.cs` and never in another component — `ClockingModule.MapClockingEndpoints` maps `POST /api/clocking/press` (API-001) and delegates the body parse and the 400/401/409/200 answers to `ClockingPressHandler.AnswerAsync` in the Clocking area. `Program.cs` holds the host pipeline and one call line per module call and reads no request. `IdentityModule` also configures the OIDC client and the cookie/OpenID Connect schemes of SS-01 |
| `src/Portal.Api/` | One area per application component present in the increment: `Clocking`, `Export`, `Directory`, `Category`, `Identity`; `HRClocking` and `News` are the C-2 and C-3 increments | An area exposes its component's interface and nothing else |
| `src/Portal.Domain/` | Domain rules and the closed value lists | No persistence, no HTTP, no LDAP type; references no other project |
| `src/Portal.Infrastructure/` | `AdDirectory` (`LdapDirectoryGateway`, COMP-010) and `Persistence` (`NpgsqlClockingRepository`, `NpgsqlCategoryRepository`, COMP-011) | The only area holding a technology dependency of the adapters; placeholders come from configuration, never from code (CON-017) |
| `deploy/sql/` | Schema migrations — `0001_baseline.sql` today | **A schema migration is placed in `deploy/sql/`**, one numbered file per migration, applied in order; this directory sits outside the `src/` + `tests/` build tree and is the only source artefact kept there. Infrastructure applies it to the estate's PostgreSQL 18 at deployment; the constraint tests apply it to an ephemeral PostgreSQL 18 on CI (CON-015) |
| `tests/` | Unit tests, integration tests against an ephemeral PostgreSQL 18, the CON-017 stand-ins (a directory the gateway binds to over TCP, a test OIDC issuer), the page-script harness, and the acceptance tests | A stand-in is a service the real adapter binds to, never an in-process object that replaces the adapter |

### Composition root

`Program.cs` is one file that every component has a claim on, so the build breaks whenever two branches write it independently. The rule that keeps it stable:

- One module per application component in `src/Portal.Web/Composition/`, named `<Component>Module.cs`, exposing `Add<Component>Module(IServiceCollection, IConfiguration)`.
- A component that owns an HTTP route also exposes its route-mapping extension on the same module — `Map<Component>Endpoints(WebApplication)` — so the route stays with the component that owns it, the module carrying the route and the HTTP answers only; the parse and the status translation belong to that component's own area. `ClockingModule.MapClockingEndpoints` maps `POST /api/clocking/press` (API-001) beside `AddClockingModule` and delegates parse and answer translation to `ClockingPressHandler.AnswerAsync` (Clocking area, COMP-002).
- `Program.cs` holds the host pipeline and the module calls, and nothing else: the middleware order (`UseStaticFiles`, `UseRouting`, `UseAuthentication`, `UseAuthorization`), `MapRazorPages()` behind `RequireAuthorization()`, one `Add<Component>Module(builder.Configuration)` call per module and one `Map<Component>Endpoints()` call per module that owns a route. It reads no request, maps no route of its own and imports no other area's namespace. A branch that adds a component adds its module file and one call line — it does not rewrite `Program.cs`, `appsettings.json` or `Portal.Web.csproj` wholesale. Configuration sections are keyed per component (`Portal:Identity`, `Portal:Ldap`, `Portal:Store`) and merged, never replaced.
- The module is the only place an interface of the Logical view is bound to an implementation: `INT-001` → CLS-012, the `INT-010` record family → its Npgsql repository, `INT-007` → CLS-023, and the authentication and challenge schemes of SS-01. A page of COMP-001 holds no concrete repository, adapter or authorizer type.
- Each registration is claimed once, through `TryAddSingleton`, by the module of the component that owns it: `ClockingModule` binds the clocking record family (`IClockingRepository`), `DirectoryModule` binds the LDAP gateway (`INT-009`), the category repository and `INT-006`, `ExportModule` binds only `INT-003`, and `IdentityModule` binds `INT-007` and the SS-01 schemes. A module that needs a registration another module owns relies on that module's `TryAdd` rather than re-binding it.
- No component in the C-1 increment owns an audited write path — COMP-003, COMP-005 and COMP-009 are the Construction C-2 and C-3 increment — so no module binds an audit writer yet. The rule stands unchanged for the modules that will: the module of the component whose write path is audited binds `INT-008` (SS-03).

## Data View
The Data Model optional artifact is not produced — its trigger has not fired; the record families are shown here and refined in the Design Model.

```plantuml
@startuml
title Portal — Data view: the record families the portal owns and the clocking correction chain

skinparam classAttributeIconSize 0

class "ClockingRecord" as CLK {
  + ADUserAccountName : string
  + CalendarDate : date
  + Kind : ClockIn | ClockOut
  + ClockedAtUtc : timestamptz
  + IdempotencyKey : uuid <<unique; null for a correction>>
  + IsCorrection : bool
  + SupersedesClockingId : bigint <<unique; null>>
}

class "ClockingCorrectionAudit" as CAUD {
  + SubjectAdUserId : string
  + SubjectCalendarDate : date
  + ChangedBy : string
  + ChangedAtUtc : timestamptz
  + PreviousValue : text
  + Reason : text
}

class "NewsItem" as NEWS {
  + Title : string
  + Body : text
  + NewsCategory : enum
  + PublishedAtUtc : timestamptz
  + IsFeatured : bool <<at most one>>
  + IsPublished : bool
}

class "NewsAudit" as NAUD {
  + SubjectNewsItemId : bigint
  + Action : Publish | Edit | Unpublish
  + Author : string
  + OccurredAtUtc : timestamptz
}

class "WorkerCategoryLink" as WCL {
  + ADUserId : string <<key>>
  + Category : enum | null
}

class "CategoryChangeAudit" as CCAUD {
  + SubjectAdUserId : string
  + ChangedBy : string
  + ChangedAtUtc : timestamptz
}

CLK "0..1" --> "0..1" CLK : supersedes
CLK "1" --> "0..*" CAUD : audited by
NEWS "1" --> "0..*" NAUD : audited by
WCL "1" --> "0..*" CCAUD : changes of

note right of CLK
  The effective row of an employee, calendar date and kind is the row no
  other row supersedes. A correction or insertion appends a NEW row; the
  original row is never updated and never deleted (CON-002).

  CON-001: at most one effective clock-in and clock-out per employee per
  CalendarDate; no pair crosses midnight.
  CON-008: ClockedAtUtc stored in UTC; CalendarDate resolved in Europe/Madrid
  at accept time and stored — the day is a stored fact.
  AC-005: unique index on IdempotencyKey — an ordinary press carries a key,
  a correction carries none.
  SS-12: unique index on SupersedesClockingId — a row is superseded at most once.
end note
note right of NEWS
  CON-004: unpublish sets IsPublished false; the row stays.
  CON-003: a partial unique index on the featured flag makes
  "at most one featured" hold for every write path.
  CON-021: NewsCategory from the closed list of four.
end note
note right of WCL
  CON-007: exactly two columns — AD user id and category.
  CON-005: category from the closed list of four or null.
  No employee row exists: the six AD fields are not stored here.
end note
note bottom of CAUD
  NFR-003: append only, read directly from the database; no in-portal view.
  This is the only audit family carrying a previous value and a reason (SS-03).
  SubjectCalendarDate is the day the correction applies to, in Europe/Madrid (CON-008).
end note
note bottom of NAUD
  Every audit record names its subject: R013 — a row carrying only actor
  and time cannot say which news item was published, edited or
  unpublished, whose category changed, or whose day was corrected, so
  NFR-003's attribution cannot be read from the row alone. All three
  families carry the subject id and the store refuses a row without one
  (ck_audit_subject).
end note
@enduml
```

| Record family | What it holds | Invariant held in the store |
|---|---|---|
| Clocking | An append-only chain of rows keyed by employee AD user id, calendar date and kind; the clocking press carries the client timestamp in UTC and its idempotency key, a correction carries `IsCorrection` and the `SupersedesClockingId` of the row it replaces | Unique idempotency key (AC-005, R008); unique supersession on `SupersedesClockingId` (SS-12); at most one effective row of each kind per employee per calendar date (CON-001) |
| News item | One row per news item with its category, featured flag and published flag; unpublish flips the flag and keeps the row | At most one row with the featured flag set (CON-003) |
| Worker-category link | Exactly two columns: AD user id and category | One category per AD user id, from the closed list of four or null (CON-005, CON-007) |
| Audit records | Append-only rows for publish, edit, unpublish, category change, and clocking correction or insertion; each row names its subject — the news item, the AD user id, or the AD user id and calendar date | Never deleted; every row carries a subject (NFR-003, R013); the clocking correction audit row alone carries a previous value and a reason (NFR-003, CON-002) |

| Derived value | How it is derived | Enforces |
|---|---|---|
| Effective clocking row | the row of a date and kind that no other row supersedes | CON-001, SS-12 |
| `Corrected` = Y for a day | the presence of an `IsCorrection` row for that employee and calendar date | FR-009, SS-07 |
| Hours worked | from the effective recorded times, not from the minute-rounded values shown | FR-009 |

There is no employee table. The six non-category fields live only in AD (CON-006) and are read through COMP-010 by AD user id.

### Audit record attribution

NFR-003 requires the audit to record who published, edited and unpublished each news item, who changed a worker's category, and who corrected or inserted a clocking. A row carrying only actor and timestamp cannot be read back to the thing it audited — the defect R013 records. The subject is therefore part of every audit row, in the store, in the append contract and in the design classes:

| Audit event | Subject carried by the row |
|---|---|
| News publish, edit, unpublish | the news item id |
| Worker-category change | the AD user id whose category changed |
| Clocking correction or insertion | the AD user id and the calendar date of the day corrected |

The store columns are TBL-004's three nullable subject columns under `ck_audit_subject` and `ck_audit_clocking_carries_value_and_reason`. The design carries them in matching form: CLS-025 AuditRecord and the `AuditEntry` command hold `SubjectNewsItemId`, `SubjectAdUserId` and `SubjectCalendarDate`; INT-008 `AppendAsync` requires the subject of the entry's event and refuses an entry whose subject does not match it; `AuditTrailWriter.ValidateSubject` holds the same rule (Design Model, Design Packages and Classes).

## Size and Performance
| Measure | Declared threshold | Load basis | Architectural response |
|---|---|---|---|
| Full page load | Under 3 s, measured from the browser's request to the page displayed and usable, including the clocking page script (NFR-001) | 200 employees, 3 offices | Server-rendered pages; one small page-level script; no client-side framework (CON-012) |
| Clock in/out operation | Under 1 s (NFR-001) | Up to 200 employees clocking near the same hour | One insert into the clocking family, with no audit write on this path (SS-03) and no external call — the stored row carries who and when |
| Directory search | Under 3 s page load; AC-003 requires a colleague found in under 10 s | 200 employees | Criteria pushed into the LDAP filter; category joined by AD user id in one query — no per-row lookup |
| Monthly CSV export | No threshold declared, and none is set | One calendar month, 200 employees | One month-window read of clockings, plus one name resolution per distinct AD user id; streamed to HR |

No throughput, concurrency or resource-usage threshold is invented. The one cache question is settled by constraint: a server-side cache of directory data would be the local copy CON-006 forbids, so the read is per request.
## Quality
| Quality attribute | Requirement | Architectural tactic |
|---|---|---|
| Performance | NFR-001 | Server rendering, one insert per clocking with no audit write on that path (SS-03), filtered LDAP read, batched name resolution in the export |
| Availability | NFR-002 — Mon–Fri 07:00–19:00, fault tolerance inside the corporate network | Single internal application host and single PostgreSQL instance on the estate Infrastructure already operates (COMP-011); no cluster requirement is invented |
| Auditability | NFR-003 | Append-only audit rows in the same transaction as the audited change, for the events SS-03 names — news publish, edit and unpublish, worker-category change, HR clocking correction or insertion — each carrying the subject it audited (R013); no delete path; no in-portal view |
| Security | NFR-004, NFR-005, NFR-007 | OIDC of the existing Keycloak; authorisation enforced server-side on every request; one publication boundary bound to the internal network (COMP-012); secrets in configuration and never in code (CON-017) |
| Reliability | AC-005, CON-001 | Client timestamp, localStorage retry, store-side idempotency; an incomplete day stays a visible row rather than a zero; a correction supersedes rather than overwrites |
| Usability | NFR-008, NFR-009, CON-019 | The authoritative design is implemented; one button matching the employee's status; English UI with the two actor labels |
| Browser compatibility | NFR-006, CON-012 — current Chrome and Edge | Server-rendered Razor Pages with no client-side framework and no client-side router; the only client-side code is one page-level script on the clocking page, plain browser APIs (localStorage, fetch) that both supported browsers provide (COMP-001) |
| Maintainability | CON-005, CON-021, CON-011 | Closed value lists as fixed data; components separated by area of change; interfaces between every pair of components |
| Evolvability | FR-009 (CSV contract) | The export contract is isolated in COMP-004, so a change to the column set reaches one component |
| Operability | CON-010, CON-020 | One .NET application and one PostgreSQL instance on the existing estate; no new platform kind for Infrastructure |

### Architecture Baseline Gate — verdict

| Iteration-close pull request | Verdict |
|---|---|
| `PR #16` — `iteration/E2` → `main` | accepted — architectural conformance |
| `PR #33` — `iteration/E3` → `main` | accepted — architectural conformance |
| `PR #39` — `iteration/C1` → `main` | changes requested — build structure |

The gate is applied to the iteration-close pull request against the Logical, Process, Deployment, Implementation and Data views of this document. For `PR #33` its head was commit `a67c82ca` on `iteration/E3` (CI run 50772864445); for `PR #39` its head is on `iteration/C1` (CI run 50815927695, success).

```plantuml
@startuml
title Portal — Architecture Baseline Gate: Construction iteration 1 close, PR #39 (iteration/C1 to main)

start

:enumerate the open pull requests
PR #39 is the iteration-close PR (iteration/C1 -> main);
note right
  Feature PRs #1, #2, #3, #10, #12, #13 target iteration/* branches —
  the Code Reviewer's, not gated here.
end note

:read the review state of PR #39 — NONE;

:read the Software Architecture Document
(Logical view; Implementation view — Composition root, Source-tree conventions);

:read the diff of PR #39 — 17 files, 881 added, 145 removed;

partition "architectural checklist" {
  :component boundaries — conformant:
    AnswerAsync and ClockingPressAnswer in COMP-002's area (src/Portal.Api/Clocking),
    ClockingModule maps API-001 and carries Results only,
    pages hold interfaces only;
  :design mechanisms — conformant:
    SS-01 refusal inline on CLS-002, CLS-004, CLS-007,
    SS-02 HR guard server-side on the export action,
    SS-04 / SS-07 month check in ClockingDay.IsCalendarMonth,
    SS-03 no audit write on the clocking press;
  :layer bypass — none;
  :deployment view — unchanged, no new node and no new package;
  :productive code — the C-1 slice (UC-001, UC-007, UC-009) with its tests;
  :build structure — NOT conformant:
    github/workflows/ci.yml duplicates the declared pipeline
    .github/workflows/ci.yml at a path GitHub Actions does not read,
    and has already diverged (cancel-in-progress);
}

:terminal decision — CHANGES REQUESTED on PR #39;
note right
  One remediation: delete github/workflows/ci.yml and the github/ directory.
  The declared build stays .github/workflows/ci.yml.
end note

stop
@enduml
```

**PR #39 — gate checks**

| Check | Result | Basis |
|---|---|---|
| SAD compliance — component boundaries | Conformant | `ClockingPressAnswer` and `ClockingPressHandler.AnswerAsync` sit in `src/Portal.Api/Clocking` (COMP-002's area) and translate the typed refusals of the press path — 400 malformed body, 401 SS-01 (`UnauthenticatedCallerException`), 409 CON-001 (`ClockingRuleViolationException`), 200 recorded. `ClockingModule.MapClockingEndpoints` maps `POST /api/clocking/press` (API-001) and carries the `Results` answers only, the composition-root rule intact. `Pages/Clocking` takes `IClocking`, `IClockingExport` and `IAuthorisation`; `Pages/Directory` takes `IDirectorySearch` and `IAuthorisation`; no page holds a repository, adapter or authorizer type |
| SAD compliance — build structure | Not conformant | the pull request adds `github/workflows/ci.yml` (no leading dot), a second copy of the declared `.github/workflows/ci.yml`, at a path GitHub Actions does not read, and already diverged from it (`cancel-in-progress: false` against `true`). The Implementation view defines one build — the declared CI pipeline |
| Design mechanisms correctly applied | Conformant | SS-01: the session-ended refusal is an inline state on `CLS-002`, `CLS-004` and `CLS-007` that reads nothing and writes nothing. SS-02: the HR guard is server-side on the export action (`RequireHrAsync`), the export control renders for the HR AD group only. SS-04, SS-07: month validity is checked in `ClockingDay.IsCalendarMonth` (`src/Portal.Domain/Clocking`). SS-03: no audit path on the clocking press. SS-08: `clocking-retry.js` untouched |
| Layer bypass or cross-cutting leakage | None | the composition modules remain the only binding place; no `Program.cs`, `appsettings.json` or `.csproj` change in the diff; the export action reaches COMP-004 through `IClockingExport` (INT-003) by constructor injection |
| Deployment view still holds | Yes | no new node, no new runtime dependency, no package change; the OIDC client and the identity module are untouched |
| Productive code integrated | Yes | the C-1 slice — clocking page with current-month history and the HR export control (UC-001, UC-009), the directory session-expired state (UC-007), the API-001 answer translation, the landing redirect — with its unit tests |

**Verdict on `PR #39`: changes requested — one remediation.** Delete `github/workflows/ci.yml` and the `github/` directory; the declared build stays `.github/workflows/ci.yml`. The gate re-runs on the pull request once that is done; no other file of the diff needs to change. No SAD view other than the Implementation view's build structure is touched.

Observations carried, not blocking:

- `API-001`'s contract row in the Design Model lists 200, 400 and 409; the press path now also answers 401 for the SS-01 refusal — the Designer's refinement.
- `tests/Portal.Web.Tests/ScaffoldTests.cs` keeps its file name while its class is now `LandingRouteTests`.

**PR #33 — gate checks.** The gate is applied to the iteration-close pull request `PR #33` against the Logical, Process, Deployment, Implementation and Data views of this document. Its head is commit `a67c82ca` on `iteration/E3` (CI run 50772864445).

| Check | Result | Basis |
|---|---|---|
| SAD compliance — component boundaries | Conformant | each component sits in the source area the Implementation View names and crosses its boundary through the Logical-view interface only: `src/Portal.Api/Directory` (CLS-019, INT-005), `src/Portal.Api/Category` (CLS-021, INT-006 read side), `src/Portal.Api/Export` (CLS-015, CLS-016, INT-003), `src/Portal.Api/Identity` (CLS-023, INT-007), `src/Portal.Api/Clocking` (INT-001 with the press handler of COMP-002), `src/Portal.Infrastructure/AdDirectory` (CLS-026, INT-009), `src/Portal.Infrastructure/Persistence` (ICategoryRepository, IClockingRepository over TBL-001/TBL-003). DirectorySearchService takes IADDirectoryRead and ICategoryRegistry; ClockingReportExporter takes IClockingRepository, ICategoryRegistry and IADDirectoryRead; the pages take IDirectorySearch, IClocking, IClockingExport and IAuthorisation only. No page holds a concrete repository, adapter or authorizer |
| SAD compliance — build structure | Conformant | the four `src/` projects of the Implementation View plus the two `tests/` projects; `src/Portal.Web/Composition/` holds one module per component (`ClockingModule`, `DirectoryModule`, `ExportModule`, `IdentityModule`) and `Program.cs` calls the module extensions and nothing else; `appsettings.json` merges the `Portal:Identity`, `Portal:Ldap` and `Portal:Store` sections; `deploy/sql/0001_baseline.sql` sits in the migration directory; `tests/` holds the unit, integration, schema, script-harness and stand-in areas the Implementation View names |
| Design mechanisms correctly applied | Conformant | SS-01: OIDC authorization-code client with PKCE on `Microsoft.AspNetCore.Authentication.OpenIdConnect` 10.0.0 — the baseline's library — cookie session, issuer/client id/secret from configuration placeholders (CON-017). SS-02: two levels from the AD group claim only, `RequireHrAsync` refusing a non-HR caller server-side, the worker category never consulted. SS-03: no audit write on the ordinary clocking press; no audit path constructed in this increment. SS-04, SS-12: `CalendarDate` resolved in Europe/Madrid and stored, supersession by `SupersedesClockingId`, the invariants held in the store (TBL-001). SS-07: the eight columns in the declared order, invariant culture, HH:mm without seconds, two decimals from the recorded times, empty rather than zero, Madrid month window from the stored date column, name read through INT-009, no file when the directory is unreachable. SS-08: the script generates the UUID v4 key and the press time at the press, holds the press in localStorage and retries for 5 minutes with the same pair; the store de-duplicates by key. SS-09: the LDAP criteria pushed into the RFC 4515 filter with assertion-value escaping, the category joined by AD user id, an absent attribute null, nothing cached, seven attributes requested and no group attribute |
| Layer bypass or cross-cutting leakage | None on the write paths | the composition modules are the only binding place, one binding per record family through `TryAddSingleton`; the clocking path reaches neither the audit writer nor the directory gateway; the pages reach COMP-006, COMP-007, COMP-004, COMP-002 and COMP-008 through their interfaces. The one boundary detail below is carried as an observation |
| Deployment view still holds | Yes | no new runtime dependency and no new node: the OpenIdConnect library is one of the three libraries of the Technology baseline inside the .NET 10 pin; the OIDC client points at the existing in-network Keycloak (CON-014); the Node runtime the script harness needs is the CI development toolchain (CON-015), not a node of the topology; nothing is installed on the estate |
| Productive code integrated | Yes | the composed architecture: the four composition modules, the LDAP gateway and directory search, the clocking page, script and press handler, the export and the HR report page, identity and authorisation, with their unit, integration, schema and script-harness tests |

**Verdict on `PR #33`: accepted — architectural conformance.** No SAD view is violated and no departure from the baseline is raised as a Change Request.

Observations carried, not blocking:

- The directory-unavailable condition crosses the COMP-006 boundary as `DirectoryReadUnavailableException`, a type declared in `Portal.Infrastructure.AdDirectory` (the COMP-010 area) and caught in `Pages/Directory` and `Pages/HrClocking/Report`. The page therefore names a class of the integration area, which the Implementation View does not draw as a page dependency, and INT-005's contract carries the exception in the code's doc comment where the Design Model's INT-005 row is silent. No runtime, deployment or mechanism consequence follows — the call path is the interface, the component boundary is unchanged. Recording the exception on INT-005 and moving its declaration to the component that offers the interface is the Designer's next refinement.
- COMP-003, COMP-005 and COMP-009 have no code in this increment: the UC-010, UC-011, UC-002..UC-006 and UC-008 screens and the audited append paths are the Construction increment; this verdict asserts nothing about them.

### Architecture standing — Construction iteration 1

The architecture baseline of the four views stands unchanged. The two refinements this iteration landed concern the contract of a refusal across a boundary and how the composition root is written in code; neither moves a component boundary, an interface operation set or a mechanism.

| View | Standing on the head of `main` | Basis |
|---|---|---|
| Logical | 12 components, 11 interfaces — as baselined. The one refinement: a refusal an interface declares is part of its contract, and its type name in a consumer is the contract rather than a call into the component that declares it | Logical view — Refusal types across a component boundary |
| Process | One request-scoped process, no background work, the transaction boundary of each write path — as baselined. No write path in the C-1 increment is an audited one (SS-03) | Process view; COMP-003, COMP-005, COMP-009 have no code yet |
| Deployment | Internal-network topology, one deployment unit — unchanged: no new node, no new runtime dependency, the OIDC client points at the existing in-network Keycloak (CON-014) | Deployment view |
| Implementation | `src/Portal.Web/Composition/` holds four modules and `Program.cs` holds the host pipeline plus one call line per module; `deploy/sql/0001_baseline.sql` holds the migration; `tests/` holds the unit, integration, schema, script-harness and stand-in areas | Implementation view — Composition root, Source-tree conventions |
| Data | Four record families, the clocking correction chain, the audit-subject attribution — as baselined (TBL-001..TBL-004) | Data view |

**What the head of `main` carries.** At commit `9dd742cb` (`.github/workflows/ci.yml` run 50782130326, success) the composed architecture is on the head: the four composition modules, the LDAP gateway and directory search (COMP-010, COMP-006), the clocking page, its page-level script and the clocking POST handler (COMP-001, COMP-002), the export and the HR report page (COMP-004), the identity module (COMP-008), the category registry's read side (COMP-007) and the store (COMP-011). COMP-003, COMP-005 and COMP-009 have no code in this increment: the HR oversight view, the correction path, the news family and the audited append paths are Construction C-3 and C-2.

**Open architecture items carried.**

- `INT-005`'s contract row in the Design Model is silent on `DirectoryReadUnavailableException`, the refusal `CLS-004` and `CLS-007` must catch; moving its declaration from the COMP-010 area to the component that offers the interface is the Designer's refinement.
- `API-001`'s contract row in the Design Model lists 200, 400 and 409; the press path also answers 401 for the SS-01 refusal — the Designer's refinement.
- COMP-003 (UC-010, UC-011), COMP-005 (UC-002..UC-006) and COMP-009 (the audited append paths) have no code in this increment; their boundaries, interfaces and mechanisms are baselined above.

**Deliberately not produced.** `[OMITTED: Architectural Proof-of-Concept — trigger not fired (Development Case §5.2; no risk in the Risk List requires empirical validation by means of a PoC competition)]`. `[OMITTED: Deployment Model — trigger not fired (single-node, single-environment topology on the existing internal estate; deployment is the SAD Deployment View section)]`.

### Construction governance record — iteration C-1

```plantuml
@startuml
title Portal — Construction iteration C-1: what the architecture governance produced and what it leaves open

skinparam componentStyle rectangle

package "C-1 governance outcome" as GOV {
  component "CR concurrence\n0 change requests parked\nneeds-architect-review" as CR
  component "Refinement — minor-local\n2 applied to the SAD" as MIN
  component "Refinement — major-flagged\nnone" as MAJ
}

package "The two minor-local refinements" as REF {
  component "The declared refusal is part of\nthe interface contract" as R1
  component "Composition root as the head\ncarries it: host pipeline plus one\ncall line per module" as R2
}

package "Open architectural items — next iteration" as OPEN {
  component "INT-005 refusal declaration\n— Designer" as O1
  component "API-001 contract row missing\nthe 401 SS-01 answer — Designer" as O2
  component "COMP-003 · COMP-005 · COMP-009\nno code yet — C-2, C-3" as O3
  component "PR #39 build structure:\ngithub/workflows/ci.yml duplicate\n— Integrator" as O4
}

CR --> GOV
MIN --> R1
MIN --> R2
MAJ --> GOV
O1 --> OPEN
O2 --> OPEN
O3 --> OPEN
O4 --> OPEN

note bottom of GOV
  The four views were compared against the Design Model and the source
  on the head of main. No bypassed interface, no cross-layer dependency,
  no added coupling between subsystems was found; no redesign is signalled.
end note
note bottom of O4
  The gate verdict on PR #39 is changes requested on build structure only:
  the declared build remains .github/workflows/ci.yml.
end note
@enduml
```

**Change-request concurrence.** No open change request carries `needs-architect-review` at this point: the open ledger is `cr:approved`, each with its owner assigned by the Change Control Manager. The architect emitted no concurrence and no rejection this iteration.

**Refinement findings, by class.**

| Class | Finding | Where it lands | Status |
|---|---|---|---|
| Minor-local | The refusal an interface declares is part of its contract. `DirectoryReadUnavailableException` is declared in the COMP-010 area and caught by `CLS-004` and `CLS-007`; no page calls an operation of COMP-010 and none holds an adapter, repository or store type | Logical view — Refusal types across a component boundary | Applied in the SAD this iteration |
| Minor-local | The composition root is the host pipeline plus one call line per module, with a component's route-mapping extension on its own module (`MapClockingEndpoints`) | Implementation view — Composition root | Applied in the SAD this iteration |
| Minor-local | The SS-01 refusal on the clocking press is translated inside `ClockingPressHandler.AnswerAsync`, so `ClockingModule.MapClockingEndpoints` carries the HTTP answers only | Logical view — Refusal types across a component boundary; Implementation view — Composition root | On `PR #39`, gated |
| Major-flagged | None — no subsystem boundary, mechanism or layering is violated, no new coupling between subsystems, and no Elaboration-baseline departure to raise | — | — |

**Open architectural items carried to the next iteration.** `INT-005`'s refusal contract and `API-001`'s 401 answer (Designer); the `github/workflows/ci.yml` duplicate on `PR #39` (Integrator — the gate verdict on that pull request is changes requested on build structure only); COMP-003, COMP-005 and COMP-009 unbuilt (Construction C-2 and C-3).

**Version policy.** Re-read: `.NET 10`, `PostgreSQL 18` major pinned — unchanged. The three libraries the mechanisms resolve to are unchanged: `Microsoft.AspNetCore.Authentication.OpenIdConnect` 10.0.0, `System.DirectoryServices.Protocols` 10.0.0, `Npgsql` 10.0.0, each resolved against the registry inside the .NET 10 pin, none governed by a policy pin, none moved.

### Construction governance record — C-2 architecture refinement

```plantuml
@startuml
title Portal — Construction iteration C-2: architecture governance record

skinparam componentStyle rectangle

package "Steward review registered" as SR {
  component "R014 -> COMP-001 (Derives)\nsteward review of the changed COMP-001 end" as EDGE
  component "COMP-001 as it now stands\npages + clocking page-level script\n(CON-012, AC-005) + HR report page\nexport control (UC-009)" as C001
}

package "Change-request concurrence" as CR {
  component "Open ledger: no change request carries\nneeds-architect-review" as NONE
}

package "Refinement findings by class" as RF {
  component "Minor-local: none new at the C-1 ref\nno bypassed interface, no cross-layer\ndependency, no added subsystem coupling" as MIN
  component "Major-flagged: none" as MAJ
}

package "Open architectural items carried" as OPEN {
  component "INT-005 refusal contract row\n— Designer" as O1
  component "API-001 contract row: the 401 answer\nfor the SS-01 refusal — Designer" as O2
  component "PR #39 build structure:\ngithub/workflows/ci.yml duplicate\n— Integrator" as O3
  component "COMP-003, COMP-005, COMP-009\nno code yet — Construction C-2, C-3" as O4
}

EDGE --> C001 : reviewed against the changed end
NONE --> CR
MIN --> RF
MAJ --> RF
O1 --> OPEN
O2 --> OPEN
O3 --> OPEN
O4 --> OPEN

note bottom of EDGE
  The derivation rests on COMP-001's composition root. The C-1 additions inside
  the component — the clocking page's page-level script and the HR report page's
  export control — enter through the application interfaces and bind no
  implementation, so the component the edge derives to is the component the
  baseline draws. Edge holds; the suspect marker is cleared.
end note
note bottom of O3
  The gate verdict on PR #39 stays changes requested on build structure — the
  duplicate github/workflows/ci.yml is present in the iteration/C1 tree. The gate
  re-runs on its removal; no SAD view other than the Implementation view's build
  structure is touched.
end note
@enduml
```

**Steward review — `R014 → COMP-001` (Derives).** The COMP-001 end changed after the edge was re-registered: the C-1 increment added the clocking page's page-level script (CON-012, AC-005) and the HR report page's export control (UC-009) to the component's responsibility. Reviewed against the code at `iteration/C1`:

| What the edge asserts | Read in the code | Holds |
|---|---|---|
| The three mechanism branches compose over one composition root | `src/Portal.Web/Program.cs` calls `AddIdentityModule`, `AddDirectoryModule`, `AddClockingModule`, `AddExportModule`, `MapClockingEndpoints` and the host pipeline, and reads no request | Yes |
| The composition root is the only binding place | Each module binds its own interface through `TryAddSingleton` (`ClockingModule` binds `IClockingRepository`, `IClocking`, `ClockingPressHandler`); the clocking route and its two `Results` answers sit on the module of the component that owns them | Yes |
| A page of COMP-001 holds no concrete repository, adapter or authorizer type | `Pages/HrClocking/Report.cshtml.cs` takes `IClockingExport` and `IAuthorisation` by constructor; `Pages/Clocking` and `Pages/Directory` likewise; the only concrete name a page imports is `DirectoryReadUnavailableException`, caught as the declared refusal of the contract (Logical view — Refusal types across a component boundary) | Yes |

Both additions stay inside COMP-001 and cross its boundary only through interfaces the Logical view already declares — Clocking (COMP-002), ClockingExport (COMP-004), DirectorySearch (COMP-006) and Authorisation (COMP-008) in the Logical view's interface table. No subsystem boundary, interface operation set or mechanism moves. The derivation holds and the suspect is cleared in the trace repository.

**Change-request concurrence.** No open change request carries `needs-architect-review` on the live ledger; the open set is `cr:approved` with an owner assigned by the Change Control Manager. No concurrence and no rejection emitted this iteration.

**Refinement findings, by class.**

| Class | Finding | Where it lands | Status |
|---|---|---|---|
| Minor-local | None new at the `iteration/C1` ref — no bypassed interface, no cross-layer dependency, no added coupling between subsystems | — | — |
| Major-flagged | None — no subsystem boundary, mechanism or layering is violated; no Elaboration-baseline departure to raise | — | — |

**Baseline gate.** The verdict on `PR #39` (`iteration/C1` → `main`) stands as recorded in the Quality section: changes requested on build structure, the duplicate `github/workflows/ci.yml` being present in the `iteration/C1` tree. The gate re-runs on its removal; the C-1 productive code conforms on every view.

**Open architectural items carried.** `INT-005`'s refusal contract row and `API-001`'s 401 answer (Designer); the `github/workflows/ci.yml` duplicate on `PR #39` (Integrator); COMP-003, COMP-005 and COMP-009 unbuilt (Construction C-2 and C-3).

**Version policy.** Re-read: `.NET 10` and the `PostgreSQL 18` major pinned — unchanged. The three mechanism libraries are unchanged: `Microsoft.AspNetCore.Authentication.OpenIdConnect` 10.0.0, `System.DirectoryServices.Protocols` 10.0.0, `Npgsql` 10.0.0, each resolved inside the .NET 10 pin, none governed by a policy pin, none moved.

## Traceability
| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| COMP-001 | UC-001, UC-002, UC-003, UC-004, UC-005, UC-006, UC-007, UC-008, UC-009, UC-010, UC-011 | Realizes | — |
| COMP-001 | NFR-001, NFR-006, NFR-008, NFR-009, CON-012, CON-019, R006, R014 | Derives | — |
| COMP-001 | — | DependsOn | COMP-008 |
| COMP-002 | UC-001 | Realizes | — |
| COMP-002 | NFR-001, AC-005, CON-001, R008 | Derives | — |
| COMP-003 | UC-010, UC-011 | Realizes | — |
| COMP-003 | CON-002, NFR-003, R013 | Derives | — |
| COMP-004 | UC-009 | Realizes | — |
| COMP-004 | FR-009, CON-008, CON-009 | Derives | — |
| COMP-004 | — | DependsOn | COMP-007, COMP-010 |
| COMP-005 | UC-002, UC-003, UC-004, UC-005, UC-006 | Realizes | — |
| COMP-005 | CON-003, CON-004, CON-021, R013 | Derives | — |
| COMP-006 | UC-007 | Realizes | — |
| COMP-006 | CON-006, R001 | Derives | — |
| COMP-006 | — | DependsOn | COMP-007, COMP-010 |
| COMP-007 | UC-008 | Realizes | — |
| COMP-007 | CON-005, CON-007, R013 | Derives | — |
| COMP-008 | NFR-004, NFR-005, CON-014 | Derives | — |
| COMP-009 | NFR-003, CON-002, R013 | Derives | — |
| COMP-010 | CON-006, CON-017 | Derives | — |
| COMP-011 | CON-013, CON-007, R009, NFR-002 | Derives | — |
| COMP-012 | NFR-007 | Derives | — |

R014 derives to COMP-001 because the composition root that retires it sits in `src/Portal.Web/Composition/` — the source area of COMP-001 (Implementation View, Composition root).
