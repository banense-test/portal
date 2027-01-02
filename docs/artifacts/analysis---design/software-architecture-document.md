## Document Control

Phase: Inception
Status: Draft — Candidate Architecture
Milestone Target: Lifecycle Objectives (LCO) — end-of-Inception milestone (not yet achieved)

## Architectural Representation

This SAD holds the candidate architecture for Portal (Employee Portal, Cuba Corp) at Inception Iteration 1 depth: a sketch that fixes system structure, component boundaries, analysis mechanisms, deployment topology and key trade-offs so Elaboration can baseline it through executable architecture. It is not a detailed class or physical schema design: `CLS-NNN`, `INT-NNN`, `SEQ-NNN` and `API-NNN` belong to Designer in the Design Model, and `TBL-NNN` physical definitions belong to Database Designer inline in the Design Model (Data Model optional trigger not fired per Development Case).

Views follow the 4+1 model at Inception proportionality (Development Case: 200 employees, 3 offices, single internal Windows Server site, `real-time-system = false`, all 6 optional artifacts not triggered). Logical, Process, Deployment, Implementation and Data views are each validated by Use-Case view scenarios. Upstream sources: Vision, Use-Case Model (`UC-001` to `UC-012`), Supplementary Specification (`NFR-001` to `NFR-006`, `CON-001` to `CON-020`, `MECH-01` to `MECH-04`), Risk List (`R001`, `R002`), Iteration Plan (6-iteration roadmap `[1,2,2,1]`) and `docs/inputs/employee-portal-design.html` (`CON-019`).

### View Map

| 4+1 View | SAD Section | Primary Diagrams | What It Fixes at Inception |
|---|---|---|---|
| Use-Case (validating view) | Use-Case View | UC-to-component realization map; sequence diagrams for UC-001, UC-011/UC-012, UC-004/UC-005 | How components collaborate to realize all 12 UCs and `MECH-01`–`MECH-04` |
| Logical | Logical View | Component diagram (`COMP-001`–`COMP-010` + interfaces); candidate abstractions class diagram | Subsystem boundaries by volatility/mechanism, provided/required interfaces, acyclic dependencies |
| Process | Process View | Concurrency sequence diagram; fault-containment activity diagram | Request-thread model, absence of background jobs, DB locking/uniqueness, fault degradation |
| Deployment | Deployment View | Deployment topology diagram; stand-in/configuration boundary diagram | Intra-network placement on Windows Server + PostgreSQL 18, Keycloak/AD as pre-existing internal externals, CI isolation |
| Implementation | Implementation View | Solution/package diagram (`src/`, `tests/`) | Module layout, dependency inversion, build/CI contract, UI token and script boundaries |
| Data (supporting) | Data View | Logical entity-relationship diagram | Four persistent entity groups, `CON-012` person-data minimization, audit linkage for `Corrected` |

### Use-Case Prioritization for Iteration Planning

Prioritization weighs architectural risk, cross-cutting coverage and business criticality, and aligns with the Iteration Plan roadmap (Elaboration I1–I2, Construction I1–I2). It does not change declared scope or the PM's iteration allocation.

| Priority | Use Cases / Mechanisms | Architectural Significance (Risk, Coverage, Criticality) | Planned Executable Focus (per Iteration Plan) |
|---|---|---|---|
| P1 — Highest | UC-001 (incl. FR-013 flow A2, `MECH-04`), UC-011 (R001), `MECH-01`/`MECH-02` (`COMP-008`) | Highest technical uncertainty and cross-cutting reach: offline retry window from `t_press`, idempotency under concurrent POSTs, LDAP attribute mapping and empty job title/extension (`R001`), OIDC group-claim authorization (`NFR-005`). Exercises browser JS, REST, LDAP, OIDC and PostgreSQL together. | Elaboration I1 executable architecture slice (UC-001, UC-011, `MECH-01`/`MECH-02`); Construction I1 full delivery |
| P2 — High | UC-004 (FR-004 CSV), UC-005 (FR-005 correction + audit), `MECH-03` (`COMP-009`) | Exact 8-column/timezone/DST/`HoursWorked`/`Corrected` contract; atomic business + audit commit (`NFR-004-R9`); `Corrected` derivation from audit rows. High HR value (`BG-001`). | Elaboration I2 architecture baseline completion; Construction I2 full delivery |
| P3 — Medium | UC-007, UC-008, UC-009, UC-010 (news write side, FR-010 single-featured invariant), UC-012 (FR-012 category write) | Concurrency invariant (at most one featured item under concurrent HR requests), unpublish-without-delete, category option configurability and non-authorization (`NFR-005-R4`). | Elaboration I2 architecture baseline completion; UC-012 in Construction I1, news writes in Construction I2 |
| P4 — Standard | UC-002 (own history), UC-003 (all clockings), UC-006 (read/filter news) | Read-side projections over established components; validate `NFR-001` page-load budget, `CON-012` live identity projection and `FR-013-R5` "no connection" behavior. | UC-002/UC-006 detail in Elaboration I1, full delivery in Construction I1; UC-003 in Construction I2 |

### Analysis Mechanisms

Analysis mechanisms describe required capabilities and properties before design mechanisms are fixed in Elaboration. Product names appear only where declared by the stakeholder (`CON-001`–`CON-007`) or selected and version-verified within the declared stack (see Technology Stack).

| Mechanism | Capability Provided | Required Properties | Realized By | Upstream Mechanism / Source |
|---|---|---|---|---|
| OIDC client authentication | Redirect to corporate IdP, validate tokens, establish portal session | Authorization-code flow; issuer/audience/signature validation; intra-network only; no Keycloak provisioning; all endpoints/secrets from configuration | `COMP-008` | `MECH-01`, `CON-004`, `CON-005`, `CON-014`, `FR-001` |
| Two-level authorization | Decide employee vs. HR capability on every request | Derived solely from AD group claim; HR group identifier from configuration; server-side enforcement independent of UI; worker category never consulted | `COMP-008` (with `COMP-001` UI filtering) | `MECH-02`, `NFR-005` |
| Audit trail | Record HR actions durably and queryably | Same ACID transaction as business write; author + timestamp for news/category; who/when/previous value/reason for clocking correction/insertion only; direct-SQL read; no purge job; no UI screen | `COMP-009` (with `COMP-010`) | `MECH-03`, `NFR-004`, `FR-005` |
| Offline clocking retry and idempotency | Preserve a clocking press across up to 5 minutes of network loss and record it once | Browser `localStorage` queue on clocking page only; `t_press` captured at press; retry window `< t_press + 5 min`; expiry never auto-POSTs (survives reload); DB unique constraint on idempotency key; server stores `t_press` | `COMP-003` (browser + API contract) with `COMP-002` | `MECH-04`, `FR-013`, `AC-005` |
| Persistence and transaction management | Store portal-owned state and coordinate atomic commits | PostgreSQL 18; ACID transactions scoped to async request flow; connection pooling; unique and partial unique indexes; zero employee attribute columns | `COMP-010` | `CON-003`, `CON-012`, `NFR-004` |
| LDAP directory access | Read employee attributes and identities from AD on demand | Read-only bind/search; configurable host, base DN, bind credentials and attribute names; batch identity lookup (no N+1 queries); no local employee cache/table; tolerant of empty values | `COMP-006` | `CON-006`, `CON-012`, `CON-013`, `CON-014`, `R001` |
| CSV report rendering | Produce exact monthly clocking CSV | Fixed 8 columns/order; `Europe/Madrid` month bounds and local times; `HH:mm`; `HoursWorked` from exact instants to 2 decimals; empty clock-out fields; `Y`/`N` `Corrected`; RFC 4180 escaping | `COMP-004` | `FR-004`, `BG-001` |
| Server-rendered UI and design tokens | Render pages matching mandatory visual reference | Razor Pages; CSS custom properties from `docs/inputs/employee-portal-design.html`; English strings; AA contrast, visible focus, `>= 40px` targets, keyboard-only; no SPA/router/service worker | `COMP-001` | `CON-002`, `CON-019`, `CON-020`, `NFR-006` |
| Stand-in test harness | Execute all automated tests without real Keycloak or AD | Test OIDC issuer emitting configurable group claims; test LDAP directory with 3 offices, empty job title/extension and HR/non-HR users; placeholder configuration only | `tests/` harness (Implementation View) | `CON-008`, `CON-014`, `CON-015`, `R001` |

### Technology Stack

The stakeholder declared the platform stack (`CON-001`–`CON-007`): .NET 10 (`net10.0`), Razor Pages with page-level JavaScript, REST API, PostgreSQL 18 (major pinned, patch floats), Keycloak OIDC (pre-existing), Active Directory LDAP (pre-existing), internal Windows Server. Because the stack is declared, no stack-selection question is left open. Library versions below were resolved against NuGet for `net10.0` via `check_package_version` and obey the enterprise version policy (`net10.0`, PostgreSQL `18`).

| Layer / Purpose | Technology / Package | Version | Basis / Verification |
|---|---|---|---|
| Target framework | .NET (`net10.0` TFM) | `net10.0` | Declared `CON-001`; version policy pin `net10.0` |
| Web UI and REST | ASP.NET Core Razor Pages + minimal/controller REST endpoints (shared framework `Microsoft.AspNetCore.App`) | `10.0.x` (in `net10.0` SDK) | Declared `CON-001`, `CON-002`; no SPA framework, no client router |
| OIDC client | `Microsoft.AspNetCore.Authentication.OpenIdConnect` | `10.0.16` | `check_package_version`: newest stable supporting `net10.0` (`11.0.1` requires .NET 11). Cookie authentication is in shared framework |
| Database engine | PostgreSQL | `18` (major pinned, patch floats) | Declared `CON-003`; version policy pin `18`; installed by Infrastructure |
| Data access | `Npgsql.EntityFrameworkCore.PostgreSQL` (brings `Npgsql` `>= 10.0.4` and EF Core `10.0.x`) | `10.0.4` | `check_package_version`: `10.0.4` supports `net10.0` (`11.0.0` does not). `Npgsql` `10.0.4` also verified directly |
| LDAP client | `System.DirectoryServices.Protocols` | `11.0.1` | `check_package_version`: `11.0.1` supports `net10.0`. Microsoft first-party, native on Windows Server (`CON-007`) |
| Integration test host | `Microsoft.AspNetCore.Mvc.Testing` | `10.0.16` | `check_package_version`: matches `net10.0` (`11.0.1` unsupported) |
| Test runner / SDK | `xunit.v3` + `Microsoft.NET.Test.Sdk` | `4.0.4` / `18.13.0` | `check_package_version`: both support `net10.0` and are not deprecated (`xunit` `2.9.3` is deprecated and rejected) |
| Browser script | Vanilla JavaScript (ES2020+) on clocking page only | None (browser-native) | `CON-002`, `CON-011`, `FR-013`; zero npm dependencies |

## Architectural Goals and Constraints

Architectural goals derive from declared business goals, NFRs, acceptance criteria and risks. Every tactic below is structural; none adds undeclared features.

| Goal / Driver | Source | Architectural Tactic | Components |
|---|---|---|---|
| Self-service clocking without HR help; eliminate Excel for new clockings | `BG-002`, `AC-001`, `AC-004`, `R002` | Single prominent toggle button per `CON-019`; one POST round trip; local session-cookie validation (no IdP round trip per press); offline press preserved up to 5 min | `COMP-001`, `COMP-002`, `COMP-003`, `COMP-008` |
| Reduce HR management time by 50% | `BG-001` | In-portal HR clocking view, exact one-click monthly CSV, atomic correction with mandatory reason, category assignment directly on directory cards | `COMP-002`, `COMP-004`, `COMP-007` |
| 80% adoption within 3 months; find colleague contact in < 10 s | `BG-003`, `AC-003`, `AC-004`, `R002` | Live LDAP search with server-side filters and in-memory category join; clean `—` rendering of empty AD values; mandatory accessible UI in English | `COMP-001`, `COMP-006`, `COMP-007` |
| Full page load < 3 s; clock operation < 1 s | `NFR-001`, `NFR-002` | Server-rendered HTML, local CSS/JS assets only (no CDN/internet dependency), vanilla JS only on clocking page, local cookie auth, indexed DB writes, batched LDAP reads | `COMP-001`, `COMP-002`, `COMP-006`, `COMP-008` |
| Availability Mon–Fri 7:00–19:00 and fault tolerance inside corporate network | `NFR-003` | Single-node Windows Server hosting with process auto-restart (IIS / Windows Service); ACID transactions; DB uniqueness constraints; bounded client retry; graceful degradation without stale caches | `COMP-002`, `COMP-003`, `COMP-009`, `COMP-010` |
| Auditability read directly from DB | `NFR-004` | Single `AuditRecord` table with explicit action types and nullable previous-value/reason columns constrained by action type; written in caller's transaction; no audit UI route | `COMP-009`, `COMP-010` |
| Exactly two authorization levels | `NFR-005` | Policy-based authorization on HR group claim at endpoint/page-handler boundary; own-clockings queries scoped by authenticated `ad_user_id`; category never read by authz | `COMP-008`, `COMP-001` |
| Accessibility AA and mandatory visual design | `NFR-006`, `CON-019`, `CON-020` | Shared Razor layout and CSS custom properties from design reference; token-level AA overrides where mockup pairings/sizes fall short; semantic HTML controls (`<button>`, `<a>`, `<input>`, `<select>`) instead of clickable `<span>` chips | `COMP-001` |
| Stand-in-only team integration; human real-system validation | `CON-014`, `CON-015` | All OIDC/LDAP/DB/group settings via `IConfiguration`; in-process test OIDC issuer and seeded test LDAP stand-in; zero real endpoints in code or CI | `COMP-008`, `COMP-006`, `COMP-010` |

### Binding Scope Exclusions on Architecture

The architecture contains no component, node, table, job or endpoint for any excluded capability:
- No Keycloak deployment, hosting, realm design or client provisioning scripts; Keycloak is never placed in a cloud node (`CON-004`, `CON-005`, Scope Statement).
- No AD write-back, employee field editing, local employee table, sync job, reconciliation screen or conflict resolution (`CON-006`, `CON-012`, `CON-013`).
- No PWA manifest, service worker, installable app, push notifications, or client cache of directory/news (`Scope Statement`, `FR-013`).
- No native mobile app, payroll integration, biometric clocking, or vacation/sick-leave management (`Scope Statement`).
- No news archive screen, hard delete of news, automatic featuring ("most recent", "most read") or banner expiry (`Scope Statement`, `FR-006`, `FR-009`, `FR-010`).
- No role matrix, permission administration screen, third role tier, or worker-category permission rule (`NFR-005`).
- No in-portal audit view screen (`NFR-004`), no Excel data migration (`CON-017`), no project-owned backup tooling or restore procedures (`CON-018`), and no production deployment step in CI (`CON-008`).

### Stand-in and Configuration Boundary

All environment-specific values enter through `IConfiguration` (`appsettings.json` placeholders overridden by environment variables or Infrastructure's deployment configuration). Committed configuration carries placeholder strings only (`CON-014`).

```plantuml
@startuml
title Stand-in Integration and Configuration Boundary (CON-008, CON-014, CON-015, R001, NFR-005)

skinparam packageStyle rectangle

package "Source Code (src/ - environment-agnostic)" as Code {
  component "COMP-008 OIDC Client\nreads IConfiguration section Authentication:Oidc" as S_Oidc
  component "COMP-006 LDAP Adapter\nreads IConfiguration section Directory:Ldap" as S_Ldap
  component "COMP-010 Persistence\nreads ConnectionStrings:PortalDb" as S_Db
  component "COMP-008 HR Policy\nreads Authorization:HrGroupId" as S_Hr
}

package "Configuration Providers (outside code, CON-014)" as Cfg {
  artifact "appsettings.json (committed)\nPLACEHOLDER values only:\nissuer, clientId, ldapHost, baseDn, hrGroupId\nNO real secrets (CON-014)" as AppSettings
  artifact "Environment-specific overrides\n(env vars / deployment config)\nReal values inserted ONLY by Infrastructure\nat deployment (CON-014, CON-016)" as EnvCfg
}

package "Team Execution Boundary (dev machines + hosted CI, CON-008, CON-014)" as TeamEnv {
  component "Test OIDC Issuer Stand-in (team-controlled)\nSigned test tokens with sub / AD user id claim,\nHR group claim matching test HrGroupId,\nand non-HR tokens without that group claim" as T_Oidc
  component "Test LDAP Directory Stand-in (team-controlled)\nSeeded across 3 offices: 7 directory attributes (FR-011),\nEMPTY job title entries (R001), EMPTY extension entries (R001),\nHR-group and non-HR-group users, unset category cases" as T_Ldap
  database "PostgreSQL 18 test instance\nEphemeral CI service / local test DB\nMigrated empty schema, NO production data (CON-008, CON-017)" as T_Db
}

package "Human Validation Boundary (outside team execution, CON-014)" as HumanEnv {
  component "Real Keycloak + Real AD\nOperated by Infrastructure (CON-015)" as RealExt
}
actor "Infrastructure (STK-003) with HR (STK-001)" as Humans

AppSettings --> S_Oidc
AppSettings --> S_Ldap
AppSettings --> S_Db
AppSettings --> S_Hr
EnvCfg --> AppSettings : overrides placeholders by key

S_Oidc ..> T_Oidc : team tests ONLY (never real Keycloak)
S_Ldap ..> T_Ldap : team tests ONLY (never real AD)
S_Db ..> T_Db : integration tests + direct-SQL audit checks

Humans --> RealExt : validate login, HR group, directory attributes\nbefore Elaboration closes (CON-014)
Humans ..> EnvCfg : Infrastructure supplies real config values at deployment

note bottom of TeamEnv
  Hosted CI (.github/workflows/) runs on hosted SCM provider (CON-008):
  - restores, builds net10.0, runs unit + integration tests against stand-ins above
  - holds NO production credentials, NO production data, NO deploy step
  - never connects to RealExt (CON-014, CON-015)
end note
@enduml
```

Configuration keys fixed by this architecture (values supplied per environment):
- `Authentication:Oidc`: `Issuer`, `ClientId`, `ClientSecret`, `RedirectUri`, `GroupClaimType` (claim carrying AD group membership, e.g. `groups`).
- `Authorization`: `HrGroupId` (exact group identifier/name matched in `GroupClaimType`; `NFR-005-R1`).
- `Directory:Ldap`: `Host`, `Port`, `UseSsl` (LDAPS preferred where Infrastructure enables it), `BindDn`, `BindPassword`, `BaseDn`, `AttributeMap` (`name`, `jobTitle`, `department`, `office`, `email`, `extension`, `adUserId` — e.g. `displayName`, `title`, `department`, `physicalDeliveryOfficeName`/`l`, `mail`, `telephoneNumber`, `objectGUID` — exact names confirmed via `CON-014` validation, never hard-coded in queries).
- `ConnectionStrings:PortalDb`: PostgreSQL 18 connection string (pooled).
- `WorkerCategories:Options`: initial `["Full-time", "Part-time", "Contractor", "Intern"]` from `CON-019` (Supplementary Specification Worker Category Value Set).

## Use-Case View

All 12 use cases and all four cross-cutting mechanisms from the Use-Case Model and Supplementary Specification map onto `COMP-001`–`COMP-010`. No use case requires a component outside this set.

```plantuml
@startuml
title Use-Case View - Realization Coverage of All 12 Use Cases and MECH-01..MECH-04 by Candidate Components

left to right direction
skinparam packageStyle rectangle

package "Use Cases (Use-Case Model)" as UCs {
  package "Clocking" {
    usecase "UC-001 Clock In or Out\n(FR-001, FR-013)" as UC01
    usecase "UC-002 Own History\n(FR-002)" as UC02
    usecase "UC-003 All Clockings\n(FR-003)" as UC03
    usecase "UC-004 Export CSV\n(FR-004)" as UC04
    usecase "UC-005 Correct/Insert\n(FR-005)" as UC05
  }
  package "News" {
    usecase "UC-006 Read/Filter\n(FR-006)" as UC06
    usecase "UC-007 Publish\n(FR-007)" as UC07
    usecase "UC-008 Edit\n(FR-008)" as UC08
    usecase "UC-009 Unpublish\n(FR-009)" as UC09
    usecase "UC-010 Feature\n(FR-010)" as UC10
  }
  package "Directory" {
    usecase "UC-011 Search Dir\n(FR-011)" as UC11
    usecase "UC-012 Category\n(FR-012)" as UC12
  }
}

package "Candidate Components (SAD)" as Comps {
  component "COMP-001\nWeb Presentation" as C01
  component "COMP-002\nClocking Recording\nand History" as C02
  component "COMP-003\nOffline Retry &\nIdempotency" as C03
  component "COMP-004\nClocking CSV Export" as C04
  component "COMP-005\nNews Publication\nand Featuring" as C05
  component "COMP-006\nDirectory LDAP\nProjection" as C06
  component "COMP-007\nWorker Category\nManagement" as C07
  component "COMP-008\nIdentity & Access\n(MECH-01, MECH-02)" as C08
  component "COMP-009\nAudit Trail\n(MECH-03)" as C09
  component "COMP-010\nPersistence & Tx" as C10
}

C01 ..> UC01
C01 ..> UC06
C01 ..> UC11
note right of C01
  COMP-001 is the Razor Pages + REST boundary
  for ALL 12 UCs (UC-001..UC-012).
end note

UC01 --> C02
UC01 --> C03 : A2 offline flow\n(MECH-04)
UC02 --> C02
UC03 --> C02
UC03 --> C06 : identity projection
UC04 --> C04
UC05 --> C02
UC05 --> C09 : correction audit

UC06 --> C05
UC07 --> C05
UC08 --> C05
UC09 --> C05
UC10 --> C05

UC11 --> C06
UC11 --> C07 : category filter\n& 7th field
UC12 --> C07

C02 --> C10
C05 --> C10
C07 --> C10
C09 --> C10
C05 --> C09
C07 --> C09

note bottom of Comps
  Cross-cutting <<include>> coverage (Supplementary Specification):
  - MECH-01 OIDC Authentication & MECH-02 Two-Level Authorization
    are realized by COMP-008 and included by ALL 12 UCs (UC-001..UC-012).
  - MECH-03 Audit Trail is realized by COMP-009, included by
    UC-005, UC-007, UC-008, UC-009, UC-010, UC-012, and READ (not written)
    by UC-004 via COMP-004 for the Corrected Y/N column.
  - MECH-04 Offline Retry & Idempotency is realized by COMP-003
    (browser queue + server idempotency guard) and included ONLY by UC-001.
end note
@enduml
```

### Use-Case to Component Realization Matrix

| Use Case | Boundary | Primary Domain / Mechanism Components | Supporting Components | Key Invariants Exercised |
|---|---|---|---|---|
| UC-001 Clock In or Out | `COMP-001` | `COMP-002`, `COMP-003` | `COMP-008`, `COMP-010` | `t_press` stored (not receipt time); unique `K`; 5-min client window from `t_press`; `< 1 s` online (`NFR-002`) |
| UC-002 View Own Clocking History | `COMP-001` | `COMP-002` | `COMP-008`, `COMP-010` | Query scoped to authenticated `ad_user_id`; current month `Europe/Madrid`; missing clock-out shown open |
| UC-003 View All Employee Clockings | `COMP-001` | `COMP-002` | `COMP-006`, `COMP-008`, `COMP-010` | HR-only (`NFR-005`); live AD identity projection (`CON-012`); AD down → unavailable message, no stale names |
| UC-004 Export Monthly Clocking CSV | `COMP-001` | `COMP-004` | `COMP-002`, `COMP-006`, `COMP-007`, `COMP-009` | Exact 8 columns/order; `Europe/Madrid` bounds; `HoursWorked` from exact instants; empty clock-out fields; `Corrected` from audit; no audit write |
| UC-005 Correct or Insert Clocking | `COMP-001` | `COMP-002`, `COMP-009` | `COMP-006`, `COMP-008`, `COMP-010` | HR-only; non-blank reason; valid time order; business + audit atomic commit; `previous_value` null only on pure insert |
| UC-006 Read and Filter News | `COMP-001` | `COMP-005` | `COMP-006`, `COMP-008`, `COMP-010` | Published only, newest first; category filter; banner iff one published featured item; offline → "no connection", zero cache |
| UC-007 Publish News | `COMP-001` | `COMP-005`, `COMP-009` | `COMP-008`, `COMP-010` | Category in `General, HR, IT, Events`; optional featured flag swaps atomically; audit author + timestamp |
| UC-008 Edit News | `COMP-001` | `COMP-005`, `COMP-009` | `COMP-008`, `COMP-010` | Edit without republish; featured set/clear preserves single-featured invariant; audit who + when |
| UC-009 Unpublish News | `COMP-001` | `COMP-005`, `COMP-009` | `COMP-008`, `COMP-010` | `is_published = false`, row never deleted; featured unpublished item leaves banner empty (no auto-feature); audit |
| UC-010 Feature or Unfeature News | `COMP-001` | `COMP-005`, `COMP-009` | `COMP-008`, `COMP-010` | At most one featured under concurrency; zero featured valid; manual only; audit author + timestamp |
| UC-011 Search Employee Directory | `COMP-001` | `COMP-006` | `COMP-007`, `COMP-008` | Live LDAP read; 7 fields; empty job title/extension → `—` (`R001`); category filter; offline → "no connection", zero cache |
| UC-012 Assign Worker Category | `COMP-001` | `COMP-007`, `COMP-009` | `COMP-008`, `COMP-010` | HR-only from directory screen; only person write; upsert/clear + audit atomic; AD untouched; permissions unchanged |

### Scenario Validation 1 — UC-001 Offline Retry and Idempotency

Validates `COMP-001`, `COMP-003`, `COMP-008`, `COMP-002`, `COMP-010` and PostgreSQL against `FR-001`, `FR-013`, `NFR-002`, `AC-005` and `MECH-04`.

```plantuml
@startuml
title Use-Case View Validation 1 - UC-001 Clocking with Offline Retry and Idempotency (FR-001, FR-013, NFR-002, AC-005)

actor "Employee" as Emp
participant "COMP-001\nClocking Razor Page\n+ page JS" as Page
participant "COMP-003\nOffline Retry &\nIdempotency" as Retry
participant "COMP-008\nIdentity & Access\n(MECH-01/02)" as Auth
participant "COMP-002\nClocking Recording" as Clk
participant "COMP-010\nPersistence & Tx" as Pers
database "PostgreSQL 18" as DB

Emp -> Page : Press Clock In / Clock Out at t_press
Page -> Retry : enqueue {K, type, t_press, expiresAt = t_press + 5 min}
Retry -> Retry : persist in localStorage (clocking only)
Retry -> Auth : POST /api/clockings {type, t_press, K} (session cookie)
Auth -> Auth : validate OIDC session; resolve AD user id from claims

alt Online path (normal corporate network)
  Auth -> Clk : RecordPress(adUserId, type, t_press, K)
  Clk -> Pers : begin transaction
  Pers -> DB : INSERT clocking (ad_user_id, type, t_press, idempotency_key K)\nON CONFLICT (idempotency_key) DO NOTHING
  alt First delivery of K
    DB --> Pers : 1 row inserted
    Pers -> DB : COMMIT
    Clk --> Retry : 200 OK {recordedAt: t_press, status}
  else Duplicate K (double click / lost response / concurrent retry)
    DB --> Pers : 0 rows inserted
    Pers -> DB : SELECT existing row WHERE idempotency_key = K
    Pers -> DB : COMMIT (no second row)
    Clk --> Retry : 200 OK {existing recordedAt: t_press, status}
  end
  Retry -> Retry : remove K from localStorage
  Retry --> Page : confirmation + updated Clock In/Clock Out state
  Page --> Emp : show confirmation (< 1 s round trip, NFR-002)

else Corporate network down at press (A2, FR-013)
  Retry --> Page : network error -> keep K in localStorage, show pending state
  loop While now < t_press + 5 min (across page reloads)
    Retry -> Auth : retry POST with SAME t_press and SAME K
    alt Still offline
      Auth --> Retry : (unreachable)
    else Network restored before expiresAt
      Auth -> Clk : RecordPress(adUserId, type, t_press, K)
      Clk -> Pers : INSERT ... ON CONFLICT (idempotency_key) DO NOTHING + COMMIT
      Clk --> Retry : 200 OK (recorded with original t_press, NOT receipt time)
      Retry -> Retry : remove K from localStorage
      Retry --> Page : confirmation with press time t_press
      Page --> Emp : show confirmation (AC-005)
    end
  end
  opt now >= t_press + 5 min without success (FR-013-R4)
    Retry -> Retry : mark K expired in localStorage; NEVER auto-POST again\n(even after reload)
    Retry --> Page : stop retrying
    Page --> Emp : instruct: report clocking to HR (HR inserts via UC-005)
  end
end

note over Retry, DB
  Server never rejects t_press for being > 5 min old (in-flight request at expiry
  still records idempotently). Browser enforces the 5-minute retry window.
  One action, one queue, one entity - no reconciliation (FR-013).
end note
@enduml
```

Non-diagram contract points:
- `t_press` is serialized as an ISO 8601 UTC instant (`DateTimeOffset` round-trip, e.g. `2026-06-22T06:03:00.000Z` from browser `new Date().toISOString()`), avoiding client timezone-offset ambiguity while preserving the exact press instant. Server converts to `Europe/Madrid` only for display, history grouping and CSV.
- Browser clock skew: `expiresAt` is computed from the browser's own clock (`t_press + 5 min` compared against browser `Date.now()`), so the 5-minute window is self-consistent on the client. Server never rejects based on `t_press` age (Supplementary Specification `MECH-04`).
- Session expiry while offline: if retry receives `401`/`302` to login after network returns, the script keeps `K` until `expiresAt` and prompts re-authentication without dropping the queued press before expiry.

### Scenario Validation 2 — UC-011 Directory Search and UC-012 Category Assignment

Validates `COMP-006` LDAP projection, `R001` empty-attribute tolerance, `CON-012` data minimization and `COMP-007`/`COMP-009` atomic category write.

```plantuml
@startuml
title Use-Case View Validation 2 - UC-011 Directory Search and UC-012 Category Assignment (FR-011, FR-012, R001, CON-012)

actor "Employee or HR" as Actor
participant "COMP-001\nDirectory Razor Page" as Page
participant "COMP-008\nIdentity & Access\n(MECH-01/02)" as Auth
participant "COMP-006\nDirectory LDAP\nProjection" as Dir
participant "COMP-007\nWorker Category\nManagement" as Cat
participant "COMP-009\nAudit Trail\n(MECH-03)" as Aud
participant "COMP-010\nPersistence & Tx" as Pers
database "PostgreSQL 18" as DB
participant "Active Directory\n(LDAP, external)" as AD

Actor -> Page : Open Directory / submit search (name, dept, office, category)
Page -> Auth : request with OIDC session
Auth -> Auth : validate session (MECH-01); read HR-group claim (MECH-02)

alt Network or AD unreachable (A3, FR-013, AC-005)
  Page -> Dir : Search(criteria)
  Dir -> AD : LDAP search (config host, base DN, attr map)
  AD --> Dir : connection failure / timeout
  Dir --> Page : DirectoryUnavailable result (no cached fallback)
  Page --> Actor : render "no connection" message (English, CON-020)\nzero localStorage / Cache Storage / IndexedDB copies

else AD reachable
  Page -> Dir : Search(criteria)
  Dir -> AD : LDAP read-only search filter on mapped attributes\n(name, department, office; CON-006, CON-013)
  AD --> Dir : entries (adUserId, name, jobTitle, dept, office, email, extension)\nincluding entries with EMPTY jobTitle or extension (R001)
  Dir -> Cat : GetCategoryMap(adUserIds)
  Cat -> Pers : SELECT ad_user_id, category FROM worker_categories
  Pers -> DB : query mapping table (only person data in DB, CON-012)
  DB --> Cat : mappings
  Cat --> Dir : adUserId -> category map
  Dir -> Dir : join in memory; apply worker-category filter;\nmap empty AD jobTitle/extension to display placeholder "—" (R001)\nnever drop entry, never write to AD
  Dir --> Page : 7-field entries (name, job title, dept, office, email, extension, category)
  Page -> Page : render person cards per CON-019;\nshow category edit control ONLY if HR-group claim (NFR-005-R5)
  Page --> Actor : directory view (lookup target < 10 s, AC-003)

  opt HR assigns or clears worker category (UC-012, FR-012)
    Actor -> Page : select/clear category on person card
    Page -> Auth : POST category change (server-side HR check)
    alt Non-HR principal (direct POST)
      Auth --> Page : 403 Forbidden (NFR-005-R2/R3)
      Page --> Actor : access denied (no write, no audit row)
    else HR AD group member
      Auth -> Cat : AssignOrClearCategory(targetAdUserId, categoryOrNull, hrUserId)
      Cat -> Pers : BeginTransaction()
      Pers -> DB : UPSERT or DELETE worker_categories row for targetAdUserId
      Cat -> Aud : WriteAudit(category_change, author=hrUserId, timestamp=now)\n(no previous value, no reason - NFR-004-R6)
      Aud -> Pers : INSERT audit_records (same ambient transaction)
      Pers -> DB : COMMIT (both or neither - NFR-004-R9)
      Cat --> Page : updated category (or null -> "—")
      Page --> Actor : refreshed card; AD untouched; permissions unchanged
    end
  end
end

note over Dir, AD
  Configurable LDAP attribute-name mappings (CON-014) isolate R001:
  if real AD uses different attribute names, change configuration via CR,
  never code schema changes and never write back to AD (CON-013).
end note
@enduml
```

### Scenario Validation 3 — UC-005 Atomic Correction and UC-004 CSV Export

Validates `COMP-002`/`COMP-009` transactional audit and `COMP-004` exact CSV derivation, including `Corrected` linkage and AD unavailability.

```plantuml
@startuml
title Use-Case View Validation 3 - UC-004 CSV Export and UC-005 Atomic Correction Audit (FR-004, FR-005, NFR-004)

actor "HR Administrator" as HR
participant "COMP-001\nHR Clocking Pages" as Page
participant "COMP-008\nIdentity & Access\n(MECH-02)" as Auth
participant "COMP-002\nClocking Recording" as Clk
participant "COMP-004\nClocking CSV Export" as Csv
participant "COMP-006\nDirectory LDAP\nProjection" as Dir
participant "COMP-007\nWorker Category\nManagement" as Cat
participant "COMP-009\nAudit Trail\n(MECH-03)" as Aud
participant "COMP-010\nPersistence & Tx" as Pers
database "PostgreSQL 18" as DB
participant "Active Directory\n(LDAP)" as AD

== UC-005 Correct or Insert Clocking (HR only, FR-005, NFR-004) ==
HR -> Page : submit correction/insertion (employee, date, times, reason)
Page -> Auth : POST correction (server-side HR-group check)
alt Non-HR or blank reason or invalid time order
  Auth --> Page : 403 (non-HR) or validation error (blank reason / clockOut < clockIn)
  Page --> HR : denial / field error; NOTHING persisted (NFR-004-R5)
else Valid HR request
  Auth -> Clk : CorrectOrInsert(targetAdUserId, date, times, reason, hrUserId)
  Clk -> Pers : BeginTransaction()
  Clk -> Pers : read current clocking value(s) for employee-day (FOR UPDATE)
  Pers -> DB : SELECT ... FOR UPDATE
  DB --> Clk : previous value (null if pure insertion)
  Clk -> Pers : UPDATE or INSERT clocking row(s)
  Clk -> Aud : WriteClockingAudit(who=hrUserId, when=now, previousValue, reason)
  Aud -> Pers : INSERT audit_records (same ambient transaction)
  Pers -> DB : COMMIT (business change + audit row atomic, NFR-004-R9)
  Clk --> Page : saved values confirmation
  Page --> HR : confirmation
end

== UC-004 Export Monthly Clocking CSV (HR only, FR-004) ==
HR -> Page : request CSV for calendar month M
Page -> Auth : GET CSV (server-side HR-group check)
Auth -> Csv : ExportMonth(M)
Csv -> Csv : compute [start, end) in Europe/Madrid:\nM-01 00:00:00 local to next-month-01 00:00:00 local\n(handles DST offset change via TimeZoneInfo, not fixed +01/+02)
Csv -> Clk : GetClockingsInWindow(startUtc, endUtc)
Clk -> Pers : query clockings in UTC instant range
Pers -> DB : SELECT clockings
DB --> Clk : rows with exact recorded timestamps + idempotency keys
Clk --> Csv : clockings
Csv -> Dir : GetIdentities(distinct adUserIds)
Dir -> AD : LDAP read on demand for EmployeeId / FullName (CON-006, CON-012)
alt AD unreachable (A4)
  AD --> Dir : failure
  Dir --> Csv : unavailable
  Csv --> Page : export failure / "no connection" (never stale cached names)
  Page --> HR : error message; no CSV emitted
else AD reachable
  AD --> Dir : adUserId -> EmployeeId, FullName
  Dir --> Csv : identities
  Csv -> Cat : GetCategoryMap(adUserIds)
  Cat --> Csv : WorkerCategory (empty if unset)
  Csv -> Aud : GetCorrectedEmployeeDays(M) (read-only query on audit_records)
  Aud -> Pers : SELECT DISTINCT target employee + local day\nFROM clocking correction/insertion audit rows
  Pers -> DB : query audit_records
  DB --> Aud : corrected employee-days
  Aud --> Csv : set of (adUserId, localDate) with Corrected = Y
  Csv -> Csv : group by (adUserId, Europe/Madrid local date);\nformat exact 8 columns in order; HH:mm display;\nHoursWorked from exact recorded instants (2 decimals, invariant culture),\nempty ClockOut & HoursWorked if missing clock-out;\nCSV-escape fields (commas/quotes in FullName); UTF-8 encoding
  Csv --> Page : text/csv stream (header + one row per employee-day with >=1 clocking)
  Page --> HR : CSV download (no audit row written by export)
end

note over Csv, DB
  Corrected = Y iff an HR correction/insertion audit row exists for that
  employee and Europe/Madrid local calendar day (NFR-004-R9, FR-004).
  Export writes NO audit row (NFR-004).
end note
@enduml
```

### Remaining Use-Case Validation Notes

- **News UCs (`UC-006`–`UC-010`):** state and transition rules are fixed by the Use-Case Model news state machine and `FR-010` transaction in Process View. `COMP-005` queries `WHERE is_published = true ORDER BY news_date DESC, created_at DESC` (with optional `category = @category`) and separately fetches the single `WHERE is_published = true AND is_featured = true` row for the banner. Unpublishing a featured item sets `is_published = false` (and clears `is_featured` in the same transaction so no hidden row holds the featured slot); it never sets another item's flag. Author display names in news metadata (`by ...` in `CON-019`) are projected from AD via `COMP-006` `IEmployeeIdentityReader` from stored `author_ad_user_id`, with AD user id fallback if a former author's AD entry is no longer returned.
- **Own/all clocking reads (`UC-002`, `UC-003`):** `COMP-002` queries clockings by `ad_user_id` (`UC-002`) or period (`UC-003`) and converts instants to `Europe/Madrid` local dates. `UC-003` resolves names through `COMP-006` in one batched LDAP call; an `ad_user_id` absent from LDAP renders with its id and an unavailable-name indicator (Use-Case Model `UC-003` A3) rather than dropping clocking rows.

## Logical View

The Logical view decomposes the system into ten components grouped in four layers. Decomposition follows **areas of change and architectural mechanisms**, not feature CRUD screens and not layers alone: each Medium-volatility locus identified in Vision and the Use-Case Model is encapsulated in exactly one component behind an interface.

```plantuml
@startuml
title Candidate Logical View - Layers, Components (COMP-001..COMP-010) and Interface Boundaries

left to right direction
skinparam packageStyle rectangle
skinparam componentStyle rectangle

package "Presentation Layer" as L_Pres {
  component "COMP-001\nWeb Presentation\n(Razor Pages, CON-019 tokens,\nEnglish strings, a11y markup)" as C01
}

package "Domain and Application Components" as L_Dom {
  component "COMP-002\nClocking Recording\nand History" as C02
  component "COMP-003\nOffline Retry and\nIdempotency (MECH-04)\nbrowser queue + server guard" as C03
  component "COMP-004\nClocking CSV Export\n(FR-004 contract)" as C04
  component "COMP-005\nNews Publication\nand Featuring" as C05
  component "COMP-006\nDirectory LDAP\nProjection (R001)" as C06
  component "COMP-007\nWorker Category\nManagement" as C07
}

package "Cross-Cutting Mechanisms" as L_Cross {
  component "COMP-008\nIdentity and Access Control\n(MECH-01 OIDC, MECH-02 AuthZ)" as C08
  component "COMP-009\nAudit Trail Writer/Reader\n(MECH-03, NFR-004)" as C09
}

package "Persistence Layer" as L_Pers {
  component "COMP-010\nPersistence and\nTransaction Management\n(Npgsql, ambient tx)" as C10
}

interface "IClockingService" as IClk
interface "ICsvExporter" as ICsv
interface "INewsService" as INews
interface "IDirectorySearch" as IDirS
interface "IEmployeeIdentityReader" as IIdR
interface "IWorkerCategoryService" as ICat
interface "IAuditWriter" as IAudW
interface "ICorrectionAuditQuery" as IAudQ
interface "ITransactionScopeFactory" as ITx

C02 ..|> IClk
C04 ..|> ICsv
C05 ..|> INews
C06 ..|> IDirS
C06 ..|> IIdR
C07 ..|> ICat
C09 ..|> IAudW
C09 ..|> IAudQ
C10 ..|> ITx

C01 ..> IClk
C01 ..> ICsv
C01 ..> INews
C01 ..> IDirS
C01 ..> ICat
C01 ..> C03 : hosts clocking\nretry script (FR-013)
C01 ..> C08 : OIDC pipeline +\nHR policy checks

C03 ..> IClk : idempotent press\n(t_press, K)
C02 ..> IIdR : UC-003 identity\nprojection
C02 ..> IAudW : UC-005 correction\naudit in same tx
C02 ..> ITx
C04 ..> IClk : month clockings
C04 ..> IIdR : EmployeeId / FullName
C04 ..> ICat : WorkerCategory
C04 ..> IAudQ : Corrected Y/N\n(read-only)
C05 ..> IIdR : author display\nname projection
C05 ..> IAudW : publish/edit/unpublish/\nfeature audit
C05 ..> ITx
C06 ..> ICat : 7th field + category\nfilter join in memory
C07 ..> IAudW : category change\naudit
C07 ..> ITx
C09 ..> ITx : shares caller's\nambient transaction

node "Keycloak (pre-existing, internal)\nOIDC provider - CON-004, CON-005" as ExtKC <<external>>
node "Active Directory (pre-existing)\nLDAP read-only - CON-006, CON-013" as ExtAD <<external>>
database "PostgreSQL 18 (CON-003)\nno employee attribute columns" as ExtDB

C08 ..> ExtKC : OIDC redirect, token\nvalidation, group claims
C06 ..> ExtAD : LDAP/LDAPS read on\ndemand (config attr map)
C10 ..> ExtDB : SQL via Npgsql

note bottom of C03
  Browser half: localStorage queue on clocking UI only,
  t_press + K, retry < 5 min from t_press, then stop and
  instruct report to HR. Never caches directory or news.
end note

note bottom of C08
  Two levels only: HR AD group claim (id from config)
  vs. employee. Worker category NEVER authorizes.
  Server-side checks on every endpoint (NFR-005).
end note
@enduml
```

### Component Catalog

Interface names below are candidate logical contracts; Designer assigns `INT-NNN` and `CLS-NNN` identifiers and exact signatures in the Design Model. Cross-component calls go **only** through the provided interfaces shown — never concrete classes.

| Component | Single Purpose / Encapsulated Change Area | Provided Interface(s) | Required Interfaces (Owner) | Volatility / Mechanism Encapsulated |
|---|---|---|---|---|
| `COMP-001` Web Presentation | Render Razor Pages and expose REST endpoints per `CON-019`; enforce English text and accessible markup; map HTTP to application calls | HTTP/Razor views and REST routes (Designer assigns `API-NNN`) | `IClockingService` (`COMP-002`), `ICsvExporter` (`COMP-004`), `INewsService` (`COMP-005`), `IDirectorySearch` (`COMP-006`), `IWorkerCategoryService` (`COMP-007`), auth policies (`COMP-008`); serves `COMP-003` script | UI layout/navigation composition; `CON-019`/`NFR-006` visual and accessibility conformance in one place |
| `COMP-002` Clocking Recording and History | Record clock presses at `t_press`, compute current status, own/all history, HR correction/insertion validation and persistence | `IClockingService` | `IEmployeeIdentityReader` (`COMP-006`), `IAuditWriter` (`COMP-009`), `ITransactionScopeFactory` (`COMP-010`) | Clocking state rules, multi-press day handling, correction validation (`UC-005` Medium volatility) |
| `COMP-003` Offline Retry and Idempotency | Browser `localStorage` retry queue and 5-minute expiry from `t_press`; server idempotency-key contract on clocking POST | Clocking retry JS module + clocking POST idempotency contract (via `IClockingService.RecordPress`) | `IClockingService` (`COMP-002`) | `FR-013` retry timing, storage keys, backoff and expiry UX (`MECH-04`, Medium volatility) |
| `COMP-004` Clocking CSV Export | Produce exact monthly CSV from clockings, AD identities, categories and correction audit | `ICsvExporter` | `IClockingService` (`COMP-002`), `IEmployeeIdentityReader` (`COMP-006`), `IWorkerCategoryService` (`COMP-007`), `ICorrectionAuditQuery` (`COMP-009`) | `FR-004` column/format/timezone/rounding/escaping rules (Medium volatility) |
| `COMP-005` News Publication and Featuring | News CRUD-without-delete, feed/banner queries, single-featured swap, publication state rules | `INewsService` | `IEmployeeIdentityReader` (`COMP-006`), `IAuditWriter` (`COMP-009`), `ITransactionScopeFactory` (`COMP-010`) | News visibility/featured invariants (`FR-006`–`FR-010`); category list fixed by `FR-006` |
| `COMP-006` Directory LDAP Projection | Read-only LDAP search and batch identity lookup; map configurable AD attributes; join worker categories in memory; tolerate empty values | `IDirectorySearch`, `IEmployeeIdentityReader` | `IWorkerCategoryService` (`COMP-007`) | LDAP attribute-name mapping, AD schema variations and empty-attribute presentation (`R001`, Medium volatility) |
| `COMP-007` Worker Category Management | Store/clear `ad_user_id → worker_category` mapping and supply category option set and map queries | `IWorkerCategoryService` | `IAuditWriter` (`COMP-009`), `ITransactionScopeFactory` (`COMP-010`) | Worker category option set and assignment rules (`FR-012`, Medium volatility); never authorization |
| `COMP-008` Identity and Access Control | OIDC client flow, token validation, session cookie issuance, HR-group policy and own-data scoping | ASP.NET Core authentication/authorization policies (`HrOnly`, `EmployeeOrHr`) | None (consumes external Keycloak OIDC) | `MECH-01`/`MECH-02`; claim type and HR group identifier configuration (`NFR-005`) |
| `COMP-009` Audit Trail | Write audit rows inside caller's transaction; query corrected employee-days for CSV | `IAuditWriter`, `ICorrectionAuditQuery` | `ITransactionScopeFactory` (`COMP-010`) | `MECH-03`/`NFR-004` audit field rules and action taxonomy; direct-SQL readability |
| `COMP-010` Persistence and Transaction Management | EF Core `DbContext` / Npgsql connection management, ambient transaction scope, migrations, repository queries and DB constraints | `ITransactionScopeFactory` + internal repositories (consumed inside owning components) | None (consumes PostgreSQL 18) | `CON-003`/`CON-012` schema persistence, indexing, concurrency and transaction plumbing |

### Key Abstractions (Candidate Sketch)

These abstractions fix the vocabulary between components. They are not final design classes; Designer refines them into `CLS-NNN` with full attributes, methods and multiplicities.

```plantuml
@startuml
title Key Architectural Abstractions and Subsystem Ports (Candidate Sketch - Designer assigns CLS-NNN / INT-NNN in Design Model)

skinparam packageStyle rectangle
skinparam classAttributeIconSize 0

package "COMP-002 / COMP-003 Clocking Abstractions" as P_Clk {
  class "ClockingPress" as A_Press {
    + adUserId : string
    + clockType : ClockType (In | Out)
    + clientPressTimestamp : DateTimeOffset (t_press)
    + idempotencyKey : string (K)
    + isHrInserted : bool
  }
  class "DailyClockingSummary" as A_Day {
    + adUserId : string
    + localDate : DateOnly (Europe/Madrid)
    + clockIn : DateTimeOffset?
    + clockOut : DateTimeOffset?
    + hoursWorked : decimal? (from exact instants)
  }
  interface "IClockingService" as I_Clk {
    + GetCurrentStatus(adUserId) : ClockStatus
    + RecordPress(cmd : RecordPressCommand) : ClockingResult
    + GetOwnMonth(adUserId, month) : DailyClockingSummary[]
    + GetAllForPeriod(period) : DailyClockingSummary[]
    + CorrectOrInsert(cmd : CorrectClockingCommand) : void
  }
  interface "IOfflineRetryQueue (browser JS contract)" as I_Retry {
    + enqueue(press : {K, type, t_press})
    + retryUntil(expiresAt = t_press + 5 min)
    + markExpiredAndStop(K)
  }
  I_Clk ..> A_Press
  I_Clk ..> A_Day
}

package "COMP-004 Export Abstraction" as P_Csv {
  interface "ICsvExporter" as I_Csv {
    + ExportMonth(month : YearMonth) : CsvDocument
  }
  class "CsvExportRow (8 columns, fixed order)" as A_CsvRow {
    + EmployeeId : string
    + FullName : string
    + WorkerCategory : string
    + Date : string (yyyy-MM-dd)
    + ClockIn : string (HH:mm)
    + ClockOut : string (HH:mm, empty if missing)
    + HoursWorked : string (0.00, empty if missing)
    + Corrected : char (Y | N)
  }
  I_Csv ..> A_CsvRow
}

package "COMP-005 News Abstraction" as P_News {
  class "NewsItem" as A_News {
    + id : Guid
    + title : string
    + body : string
    + newsDate : DateOnly
    + category : NewsCategory (General|HR|IT|Events)
    + isPublished : bool
    + isFeatured : bool
    + authorAdUserId : string
  }
  interface "INewsService" as I_News {
    + GetPublishedFeed(category?) : NewsFeed (banner? + newest-first items)
    + Publish(cmd, authorId) : Guid
    + Edit(cmd, authorId) : void
    + Unpublish(id, authorId) : void
    + SetFeatured(id?, authorId) : void
  }
  I_News ..> A_News
}

package "COMP-006 / COMP-007 Directory Abstractions" as P_Dir {
  class "DirectoryEntry (7 fields)" as A_Entry {
    + adUserId : string
    + name : string
    + jobTitle : string (empty -> "—")
    + department : string
    + office : string
    + email : string
    + extension : string (empty -> "—")
    + workerCategory : string? (null -> "—")
  }
  interface "IDirectorySearch" as I_DirS {
    + Search(criteria : DirectoryCriteria) : DirectoryEntry[]
  }
  interface "IEmployeeIdentityReader" as I_IdR {
    + GetIdentities(adUserIds) : Map<adUserId, EmployeeIdentity>
  }
  interface "IWorkerCategoryService" as I_Cat {
    + GetCategoryMap(adUserIds) : Map<adUserId, string>
    + AssignOrClear(targetAdUserId, category?, hrUserId) : void
  }
  I_DirS ..> A_Entry
  I_DirS ..> I_Cat : joins category in memory
}

package "COMP-009 / COMP-010 Cross-Cutting Ports" as P_Cross {
  interface "IAuditWriter" as I_AudW {
    + WriteAuthorTimestamp(action, authorId, target) : void
    + WriteClockingAudit(authorId, previousValue?, reason, targetDay) : void
  }
  interface "ICorrectionAuditQuery" as I_AudQ {
    + GetCorrectedDays(month) : Set<(adUserId, localDate)>
  }
  interface "ITransactionScopeFactory" as I_Tx {
    + Begin() : TransactionScope (ambient, async-safe)
  }
}

note bottom of P_Cross
  All ports are implemented inside their owning COMP-NNN and consumed
  by interface only (Dependency Inversion). No cross-component call
  touches a concrete class. Designer refines signatures and assigns
  CLS-NNN / INT-NNN in Elaboration Design Model.
end note
@enduml
```

### Coupling and Cohesion Rules

1. **Acyclic component graph:** `COMP-008` and `COMP-010` depend on no other `COMP`; `COMP-009` → `COMP-010`; `COMP-007` → `COMP-009`, `COMP-010`; `COMP-006` → `COMP-007`; `COMP-002` → `COMP-006`, `COMP-009`, `COMP-010`; `COMP-003` → `COMP-002`; `COMP-005` → `COMP-006`, `COMP-009`, `COMP-010`; `COMP-004` → `COMP-002`, `COMP-006`, `COMP-007`, `COMP-009`; `COMP-001` → domain components and `COMP-008`. No cycles are permitted in Design Model or code.
2. **Interface-only cross-component calls:** a component's public surface is its provided interface(s); implementation classes are `internal` to their assembly/namespace and wired via DI in the composition root (`Program.cs`).
3. **No shared domain god-model across boundaries:** components exchange immutable DTOs/records (`ClockingPress`, `DailyClockingSummary`, `DirectoryEntry`, `EmployeeIdentity`), not EF Core entity instances. `COMP-010` persistence entities stay inside persistence boundaries of their owning component.
4. **Proportionality:** ten components in one deployable process — no microservices, no message broker, no workflow/rule engine, no distributed cache, no service mesh. Splitting into separate processes would add network failure modes without serving any declared requirement.

## Process View

Portal is a single-process, request/response web application (`real-time-system = false` per Development Case). Concurrency is handled by ASP.NET Core's asynchronous request thread pool and PostgreSQL transactions/locks. There are **no background worker services, no scheduled jobs, no sync daemons and no message queues** (`CON-012`, Scope Statement).

```plantuml
@startuml
title Process View - Concurrency, Threading and Transaction Boundaries (NFR-002, NFR-003, NFR-004, FR-010, FR-013)

skinparam packageStyle rectangle

actor "Employee A\nBrowser Tab 1" as EmpA
actor "HR User 1" as HR1
actor "HR User 2" as HR2

box "Browser Process (per workstation)" #F4F7FA
  participant "Clocking Page JS\nTimer / fetch loop\n(no service worker)" as JS
end box

box "Portal Process (.NET 10 on Windows Server)\nASP.NET Core thread-pool request threads\nNO hosted background services, NO sync jobs" as AppProc #E3F0F8
  participant "Request Thread T1\nPOST /api/clockings" as T1
  participant "Request Thread T2\nPOST /api/clockings (dup K)" as T2
  participant "Request Thread T3\nFeature news B" as T3
  participant "Request Thread T4\nFeature news C" as T4
end box

database "PostgreSQL 18 (single instance)\nRow locks, unique indexes,\nACID transactions" as DB

== Concurrency case 1: duplicate clocking POSTs with same idempotency key K (FR-013-R3) ==
par Simultaneous delivery (double click / retry overlap)
  EmpA -> JS : press at t_press (K)
  JS -> T1 : POST {t_press, K}
  T1 -> DB : BEGIN; INSERT clocking (K unique)\nON CONFLICT DO NOTHING
  JS -> T2 : retry POST {same t_press, same K}
  T2 -> DB : BEGIN; INSERT clocking (K unique)\nON CONFLICT DO NOTHING (waits on T1's\nuncommitted unique index entry)
  DB --> T1 : inserted (1 row)
  T1 -> DB : COMMIT
  DB --> T2 : 0 rows inserted (conflict skipped after T1 commit)
  T2 -> DB : SELECT existing row by K; COMMIT
  T1 --> JS : 200 OK (recordedAt = t_press)
  T2 --> JS : 200 OK (same recordedAt = t_press)
end
JS -> JS : remove K from localStorage once (idempotent)\nexactly 1 clocking row exists in DB

== Concurrency case 2: two HR users feature different news items simultaneously (UC-010 A2) ==
par Concurrent feature requests
  HR1 -> T3 : set featured on B
  T3 -> DB : BEGIN; UPDATE news_items\nSET is_featured = false WHERE is_featured = true\n(row lock serializes concurrent swaps)
  HR2 -> T4 : set featured on C
  T4 -> DB : BEGIN; UPDATE news_items\nSET is_featured = false WHERE is_featured = true\n(blocks until T3 commits)
  T3 -> DB : UPDATE B SET is_featured = true;\nINSERT audit row; COMMIT
  DB --> T4 : lock released (B now un-featured by T4's UPDATE)
  T4 -> DB : UPDATE C SET is_featured = true;\nINSERT audit row; COMMIT
  T3 --> HR1 : 200 OK (B was featured at T3 commit)
  T4 --> HR2 : 200 OK (C is now the single featured item)
end
note over DB
  Backstop: partial unique index on news_items(is_featured)
  WHERE is_featured = true makes >1 featured row impossible
  even if application logic regresses. Last committed swap wins;
  zero featured remains valid when HR clears flag.
end note

note over T1, T4
  Request-scoped lifetime only: each request opens pooled Npgsql connections
  and disposes them at request end. Ambient transaction is bound to the async
  request context (AsyncLocal / explicit pass) and never shared across threads.
  Browser retry timers run only while a clocking page is open (plus reload resume
  from localStorage while now < expiresAt, FR-013-R4 / MECH-04).
end note
@enduml
```

### Threading, Lifetime and Transaction Rules

- **Request-scoped execution:** all server work runs on the request's async flow (`async`/`await` end-to-end; no `.Result`/`.Wait()` blocking, which would starve the thread pool and threaten `NFR-001`/`NFR-002`). Scoped services (`DbContext`, transaction scope) are disposed at request end.
- **Ambient transaction propagation:** `ITransactionScopeFactory.Begin()` creates an async-safe transaction scope (explicit `IDbContextTransaction` passed through the call chain or `TransactionScope` with `TransactionScopeAsyncFlowOption.Enabled`). `COMP-009` `IAuditWriter` enlists in the caller's existing transaction and never opens/commits its own transaction — this is what guarantees `NFR-004-R9` atomicity.
- **Isolation and locking:**
  - Default PostgreSQL `READ COMMITTED` suffices for reads and idempotent inserts (unique index on `idempotency_key` arbitrates races atomically).
  - `UC-005` correction locks the target employee-day rows (`SELECT ... FOR UPDATE`) before computing `previous_value` so two concurrent HR corrections serialize and each audit row records the true preceding value.
  - `UC-010`/`UC-007`/`UC-008` featured swaps run in one transaction that clears `is_featured` on currently featured rows before setting the target row, backed by the partial unique index `WHERE is_featured = true`. If a concurrent swap causes a transient serialization/unique violation, the request retries once or returns a conflict message asking HR to retry — never leaving two featured rows.
- **Browser timer lifecycle:** retry timers exist only in the clocking page's JS context. On page load/reload, the script reads `localStorage`, resumes retrying only entries with `now < expiresAt`, and immediately marks `now >= expiresAt` entries expired without sending a POST (`FR-013-R4`). No `setInterval` runs on directory or news pages.

### Fault Containment and Degradation

Fault tolerance for `NFR-003` is achieved by containment and honest degradation, not by clustering hardware (`NFR-003-R2`).

```plantuml
@startuml
title Quality Tactics - Fault Containment and Graceful Degradation (NFR-003, FR-013, CON-012, CON-015)

start
:Runtime fault or degradation event occurs
inside corporate network;

if (Fault locus?) then (Browser-to-portal network loss)
  if (Page is clocking page?) then (yes)
    :COMP-003 browser queue retains {K, type, t_press}
    in localStorage and retries POST while now < t_press + 5 min;
    if (Restored before 5 min?) then (yes)
      :Server records original t_press idempotently (AC-005);
    else (no)
      :Stop auto-retry permanently for K; instruct report to HR;
    endif
  else (Directory or News page)
    :Render "no connection" message (FR-013-R5);
    :Write NOTHING to localStorage, Cache Storage or IndexedDB;
  endif
elseif (Active Directory / LDAP unreachable) then
  :COMP-006 returns DirectoryUnavailable (no cached employee copy, CON-012);
  if (Use case?) then (UC-011 directory)
    :Show "no connection" message (AC-005);
  elseif (UC-003 / UC-004 clocking views or CSV) then
    :Show directory-unavailable / export failure message;
    note right: Never export stale or fabricated FullName;\nclocking rows in DB remain intact.
  else (UC-001 own clock press)
    :Clock press does NOT depend on LDAP read -> still succeeds\nusing AD user id from validated OIDC claims (NFR-002);
  endif
elseif (Keycloak unreachable) then
  :Existing valid OIDC session cookie continues to work\nuntil expiry (stateless token validation, COMP-008);
  :New login redirect cannot complete -> show sign-in unavailable message;
  note right: Keycloak availability is Infrastructure's domain (CON-015);\nKeycloak is inside corporate network (CON-005).
elseif (PostgreSQL unavailable or transaction abort) then
  :COMP-010 rolls back ambient transaction;
  :Business write AND audit row both roll back (NFR-004-R9);
  :Clocking POST returns non-2xx -> browser keeps K in localStorage\nand retries within 5-minute window (FR-013);
else (Concurrent HR feature / duplicate POST race)
  :Database unique constraints + row locks serialize writers;
  :At most 1 clocking per K (FR-013-R3) and at most 1 featured news (FR-010);
endif

:Log diagnostic event server-side (no PII beyond AD user id,\nno employee attribute cache written);
stop
@enduml
```

Important distinction on clocking vs. LDAP: `UC-001` clock press uses the employee's AD user id from the validated OIDC session claims and writes only to PostgreSQL — it does **not** perform an LDAP lookup on the clock-press path. Therefore an LDAP outage never blocks clocking (`NFR-002`, `AC-001`), while directory-dependent views degrade cleanly per `CON-012`.

## Deployment View
Deployment is a single internal site on Infrastructure's existing Windows Server estate (`CON-007`, `CON-016`). Keycloak and Active Directory are pre-existing nodes inside the corporate network (`CON-005`, `CON-006`), shown strictly as external consumed systems — never as something this project installs. Deployment Model optional artifact is not triggered (Development Case); this section is the deployment topology of record, aligned with `docs/DEPLOYMENT_STRATEGY.md` (owner: Deployment Manager).

```plantuml
@startuml
title Deployment View - Corporate Network Topology and External Toolchain (CON-003..CON-016)

skinparam packageStyle rectangle
skinparam nodeStyle rectangle

package "Corporate Network (intra-network only, CON-005, CON-010)" as CorpNet {

  node "Employee / HR Workstations\n(current Chrome or Edge, CON-011)" as WS {
    artifact "Browser Runtime\nRazor HTML + CSS tokens (CON-019)\nClocking page JS only (FR-013)\nlocalStorage: clocking queue only" as BrowserArt
  }

  node "Internal Windows Server Estate\n(operated by Infrastructure, CON-007, CON-016)" as WinSrv {
    node "IIS Site + ASP.NET Core Module (in-process)\n.NET 10 Hosting Bundle (net10.0, CON-001)\nApp pool AlwaysRunning, idle timeout 0\n(NFR-003, NFR-001)" as AppHost {
      artifact "Portal.Web Publish Package\nFramework-dependent dotnet publish\nRazor Pages + REST API\nCOMP-001..COMP-010 in one process" as AppArt
      artifact "Data Protection Key Ring\nLocal ACL-protected folder outside\npublish dir (ADR-003)" as KeysArt
    }
    database "PostgreSQL 18 (major pinned, CON-003)\nInstalled & backed up by Infrastructure\n(CON-018 verified restore test)" as PG {
      artifact "Tables: clockings, news_items,\naudit_records, worker_categories\nNO employee attribute columns (CON-012)" as DbSchema
    }
  }

  node "Keycloak Server (PRE-EXISTING)\nOperated by Infrastructure (CON-004, CON-015)\nNOT installed, provisioned or hosted by project" as KCNode {
    artifact "OIDC Provider\nFederated to AD; client already registered\n(STK-003, CON-004)" as KCProv
  }

  node "Active Directory Domain Controllers (PRE-EXISTING)\nOperated by Infrastructure (CON-013, CON-015)" as ADNode {
    artifact "LDAP / LDAPS Directory\nEmployee attributes + HR AD group\nRead-only for portal (CON-006, CON-013)" as ADDir
  }
}

package "Outside Corporate Network - Development Toolchain Only" as DevNet {
  node "Hosted SCM Provider CI (ubuntu-latest)\n(CON-008)" as CINode {
    artifact "CI Pipeline (.github/workflows/ci.yml)\ndotnet restore / build / test\n(planned: publish package on tags)\nNO prod secrets, NO prod data,\nNO deploy step (CON-008)" as CIPipe
  }
  node "Team-Controlled Stand-ins (CON-014)\nDev/test environments only" as StandinNode {
    artifact "Test OIDC Issuer Stand-in\nTest LDAP Directory Stand-in\n(3 offices, empty job title/extension R001,\nHR & non-HR group members)\nEphemeral PostgreSQL 18 test DB" as Standins
  }
}

BrowserArt --> AppArt : HTTPS 443 (intra-network)\nRazor pages + clocking POST\n(CON-010, NFR-001, NFR-002)
BrowserArt --> KCProv : OIDC authorization redirect\n(intra-network, works with no internet link, CON-005)
AppArt --> KCProv : OIDC back-channel / token validation\n(issuer, client id, secret from config, CON-014)
AppArt --> ADDir : LDAP/LDAPS read-only queries\non demand (CON-006, CON-013)
AppArt --> PG : SQL over TCP 5432 (Npgsql)\nACID transactions (NFR-004, FR-010)\nport reachable from Portal host only
AppArt --> KeysArt : persist/read key ring\nacross app pool restarts

CIPipe ..> Standins : automated tests ONLY\n(CON-014, CON-015)
CIPipe ..> AppArt : versioned publish package +\nSQL migration script via SCM release tag\nhandover to Infrastructure\n(CI never deploys, CON-008, CON-016)

note bottom of CorpNet
  No internet link required for login or portal operation (CON-005, CON-010).
  No cloud node hosts Keycloak, AD, portal or PostgreSQL (CON-005, CON-007).
  No PWA, service worker, or client cache of directory or news (Scope Statement, FR-013).
  Schema applied by Infrastructure from idempotent SQL migration script before app start.
  Backups: Infrastructure's existing server-backup practice (CON-018) - no project backup node/tooling.
end note
@enduml
```

### Nodes, Protocols and Ownership

| Node | Network Zone | Software / Artifact | Inbound / Outbound Protocols and Ports | Owner and Project Responsibility |
|---|---|---|---|---|
| Employee / HR workstation | Corporate network | Current Chrome or Edge (`CON-011`); browser runtime only | Outbound HTTPS `443` to Portal and Keycloak | Employee (`STK-004`); project supplies web app only — no install, no PWA |
| Portal application host (Windows Server) | Corporate network | IIS site + ASP.NET Core Module (ANCM) in-process, .NET 10 Hosting Bundle (`net10.0`), framework-dependent `Portal.Web` publish output | Inbound HTTPS `443` from corporate workstations only; outbound HTTPS `443` to Keycloak; outbound LDAP `389` / LDAPS `636` to AD; outbound TCP `5432` to PostgreSQL | Operated by Infrastructure (`CON-016`). Project delivers publish package, idempotent SQL migration script and config template; Infrastructure deploys |
| PostgreSQL 18 instance | Corporate network (same Windows Server estate per `CON-003`) | PostgreSQL `18` (major pinned, patch floats) | Inbound TCP `5432` from Portal host only (not exposed to workstations or external network) | Installed, backed up (`CON-018`) and operated by Infrastructure (`STK-003`). Project supplies schema migrations only |
| Keycloak server (pre-existing) | Corporate network (`CON-005`) | Existing Keycloak, federated to AD; OIDC client already registered (`STK-003`) | HTTPS `443` (browser redirect + portal back-channel discovery/token/JWKS) | Infrastructure (`CON-004`, `CON-015`). Project is OIDC client only — zero install/provisioning |
| Active Directory DCs (pre-existing) | Corporate network | Existing AD LDAP/LDAPS and AD groups | LDAP `389` / LDAPS `636` read-only bind and search from Portal host | Infrastructure (`CON-013`, `CON-015`). Project never writes or administers AD |
| Hosted SCM CI runner | Outside corporate network (development toolchain only, `CON-008`) | Hosted CI agent (`ubuntu-latest`) with .NET 10 SDK; ephemeral PostgreSQL 18 service/container and stand-ins for test job (Elaboration I1) | Outbound to NuGet and SCM only; **no network path to production, real Keycloak or real AD** | Integrator owns `.github/workflows/`; build + test (plus publish packaging on tags once added), no secrets, no deploy (`CON-008`) |

### Hosting, Availability and Handover Decisions

- **Process hosting (fixed in `docs/DEPLOYMENT_STRATEGY.md` §4):** IIS site with ASP.NET Core Module (ANCM) **in-process** on Windows Server, using the .NET 10 Hosting Bundle installed and patched by Infrastructure. IIS/ANCM provides automatic process restart on crash and application-pool recycling (`NFR-003` fault containment without clustering) and terminates TLS on the corporate intranet (`CON-010`). Kestrel as a standalone Windows Service is not selected (adds a second service lifecycle with no declared benefit at 200 users); `Program.cs` remains hosting-agnostic.
- **Publish mode:** framework-dependent deployment (`dotnet publish src/Portal.Web -c Release`, `net10.0`) so Infrastructure applies .NET 10 patch updates centrally via the Hosting Bundle without redeploying the app (`CON-016`). Self-contained single-file publish is not used. CI packaging (`dotnet publish` + SQL migration script upload on tagged baselines, after green build/test) is added by Integrator in Elaboration/Construction; current `.github/workflows/ci.yml` runs restore/build/test only.
- **Application pool settings (`NFR-003`, `NFR-001`):** `.NET CLR version = No Managed Code`, `startMode = AlwaysRunning`, idle timeout `0` (or scheduled recycle outside 07:00–19:00) configured by Infrastructure so the first employee at 07:00 does not pay cold-start JIT cost. No custom warmup service or hosted background job is introduced.
- **Data Protection key persistence (`ADR-003`):** ASP.NET Core Data Protection keys persist to a dedicated local folder on the Windows Server host **outside the publish directory**, ACL-restricted to the IIS application pool identity, so session cookies survive app pool restarts, package swaps and rollbacks.
- **Single-node proportionality:** one Portal application instance and one PostgreSQL 18 instance serve 200 employees. `NFR-003` requires availability Mon–Fri 7:00–19:00 and fault tolerance within the corporate network, explicitly not 24/7 and not multi-server clustering (`NFR-003-R2`). No load balancer, web farm, database replica or failover cluster is introduced.
- **TLS and cookies:** HTTPS is used for browser-to-portal and browser-to-Keycloak traffic so session cookies (`Secure`, `HttpOnly`, `SameSite=Lax`) and OIDC redirects are protected on the corporate LAN. Certificate provisioning on the internal Windows Server is Infrastructure's operational task (`CON-016`).
- **Schema deployment:** database schema changes ship as versioned EF Core migrations (`COMP-010`, `ADR-008`) from which an **idempotent SQL migration script** is generated and shipped with each release package. Infrastructure applies that script with standard PostgreSQL tooling **before starting the new application version** — no .NET SDK or EF CLI on the production server and **no application-startup migration**. Migrations within a release are additive/backward-compatible with the previous application version so package rollback never requires destructive database rollback. The application starts against an empty database (`CON-017` — zero seed clockings, zero Excel import).
- **Environments and acceptance gates (`docs/DEPLOYMENT_STRATEGY.md` §2, §7):** team development/automated test (hosted CI + dev machines, stand-ins only), pre-production/development acceptance site (Gate 1 on internal Windows Server estate), and production install site (Gate 2 on internal Windows Server estate). Human real-Keycloak/real-AD validation by Infrastructure with HR (`CON-014`) precedes Elaboration close for architecture and Gate 2 for release.
- **Backups and monitoring:** covered by Infrastructure's existing server-backup practice with verified restore test (`CON-018`) and Infrastructure's monitoring/patching after handover (`CON-016`). Application emits standard .NET structured logs (`ILogger`) to Windows Event Log / local log files for Infrastructure diagnostics; no external APM or cloud logging service is introduced.

## Implementation View
Source lives under `src/` and test code under `tests/` (`docs/CONTRIBUTING.md`). Three production projects keep domain/application rules independent of web and infrastructure adapters while remaining one deployable unit.

```plantuml
@startuml
title Implementation View - Solution and Package Structure (src/ and tests/, CON-001, CON-002, CON-008)

skinparam packageStyle rectangle

package "Portal.sln (repository root)" {
  package "src/" as Src {
    package "Portal.Web (ASP.NET Core Razor Pages + REST API, net10.0)" as PWeb {
      package "Pages/ (Razor Pages, CON-019 markup & tokens)" as PPages {
        [Home / Clocking Pages\nCOMP-001] as M_PagesClk
        [News Pages\nCOMP-001] as M_PagesNews
        [Directory Pages\nCOMP-001] as M_PagesDir
        [HR Admin Pages\nCOMP-001] as M_PagesHr
      }
      package "wwwroot/" as PStatic {
        [css/portal-tokens.css\nCON-019 tokens, NFR-006 AA overrides] as M_Css
        [js/clocking-retry.js\nCOMP-003 browser half ONLY\nloaded on clocking pages only] as M_Js
      }
      package "Api/ (REST endpoints, CON-001)" as PApi {
        [ClockingEndpoints\nCOMP-001 -> COMP-002/003] as M_ApiClk
        [NewsEndpoints\nCOMP-001 -> COMP-005] as M_ApiNews
        [DirectoryEndpoints\nCOMP-001 -> COMP-006/007] as M_ApiDir
        [ExportEndpoints\nCOMP-001 -> COMP-004] as M_ApiCsv
      }
      package "Security/ (COMP-008)" as PSec {
        [OIDC configuration, claims mapping,\nHR-group authorization policy] as M_Sec
      }
      package "CompositionRoot (Program.cs)" as PRoot {
        [DI registration of interfaces ->\ncomponent implementations] as M_DI
      }
    }

    package "Portal.Application (use-case services & ports)" as PApp {
      [Clocking services\nCOMP-002, COMP-003 server half] as M_AppClk
      [CSV export service\nCOMP-004] as M_AppCsv
      [News services\nCOMP-005] as M_AppNews
      [Directory & category services\nCOMP-006, COMP-007] as M_AppDir
      [Ports (interfaces) & DTOs\nimplemented by Infrastructure] as M_Ports
    }

    package "Portal.Infrastructure (adapters & persistence)" as PInfra {
      [Persistence (Npgsql / EF Core)\nCOMP-010 + repositories] as M_InfPers
      [LDAP adapter (read-only)\nCOMP-006 LDAP client] as M_InfLdap
      [Audit writer/queries\nCOMP-009] as M_InfAud
    }
  }

  package "tests/" as Tests {
    package "Portal.UnitTests" as TUnit {
      [CSV rules, retry window logic,\nnews invariants, authz rules\n(no network, no DB)] as T_U
    }
    package "Portal.IntegrationTests" as TInt {
      [WebApplicationFactory (Mvc.Testing 10.0.16)\n+ test OIDC issuer stand-in\n+ test LDAP stand-in (R001 fixtures)\n+ PostgreSQL 18 test instance\n(CON-014, CON-015)] as T_I
    }
  }
}

PWeb --> PApp : calls application services\nvia ports
PWeb --> PInfra : CompositionRoot wires\nimplementations only
PInfra --> PApp : implements ports\n(dependency inversion)
PApp ..> M_Ports

M_Js ..> M_ApiClk : fetch POST JSON\n{t_press, K, type}
M_PagesClk ..> M_Js : script tag on clocking\nviews only (FR-013-R6)
M_Css ..> M_PagesClk : shared layout

TUnit --> PApp : unit tests domain rules
TInt --> PWeb : HTTP integration tests
TInt --> PInfra : direct-SQL audit checks\n(NFR-004) & DB constraints

note bottom of PStatic
  NO SPA framework, NO client router, NO service worker,
  NO manifest.json, NO client cache of directory or news
  (CON-002, Scope Statement, FR-013-R5).
end note

note bottom of PInfra
  LDAP attribute names, OIDC issuer/client/secret, HR group id
  and connection strings come ONLY from IConfiguration
  (placeholder values in appsettings; real values by Infrastructure
  at deployment, CON-014). Zero secrets in source.
end note
@enduml
```

### Project and Component Placement

| Project (`src/` / `tests/`) | Target Framework | Contains Components | Allowed Project References | Key Package References |
|---|---|---|---|---|
| `src/Portal.Application` | `net10.0` | `COMP-002`, `COMP-003` (server contract/logic), `COMP-004`, `COMP-005`, `COMP-007` application services; ports (`IClockingService`, `ICsvExporter`, `INewsService`, `IDirectorySearch`, `IEmployeeIdentityReader`, `IWorkerCategoryService`, `IAuditWriter`, `ICorrectionAuditQuery`, `ITransactionScopeFactory`) and DTOs | None (pure C# class library; no ASP.NET Core or Npgsql dependency) | None beyond BCL (`System.*`) |
| `src/Portal.Infrastructure` | `net10.0` | `COMP-010` persistence/`DbContext`/migrations/repositories, `COMP-009` audit writer/queries, `COMP-006` LDAP adapter (`System.DirectoryServices.Protocols`) and LDAP gateway | `Portal.Application` | `Npgsql.EntityFrameworkCore.PostgreSQL` `10.0.4`, `System.DirectoryServices.Protocols` `11.0.1` |
| `src/Portal.Web` | `net10.0` | `COMP-001` Razor Pages + REST endpoints, `COMP-008` OIDC/cookie auth and policies, `COMP-003` browser script asset (`wwwroot/js/clocking-retry.js`), composition root | `Portal.Application`, `Portal.Infrastructure` (composition root only) | `Microsoft.AspNetCore.Authentication.OpenIdConnect` `10.0.16` (framework reference `Microsoft.AspNetCore.App`) |
| `tests/Portal.UnitTests` | `net10.0` | Unit tests for `COMP-002`–`COMP-007` rules, CSV golden cases, retry-window state machine, authz policy logic | `Portal.Application` (and `Portal.Infrastructure` for pure mapping tests if needed) | `xunit.v3` `4.0.4`, `Microsoft.NET.Test.Sdk` `18.13.0` |
| `tests/Portal.IntegrationTests` | `net10.0` | End-to-end HTTP tests via `WebApplicationFactory`, test OIDC issuer stand-in, LDAP stand-in fixtures, PostgreSQL 18 test DB, direct-SQL audit assertions | `Portal.Web`, `Portal.Infrastructure` | `Microsoft.AspNetCore.Mvc.Testing` `10.0.16`, `xunit.v3` `4.0.4`, `Microsoft.NET.Test.Sdk` `18.13.0` |

Note on `COMP-006` placement: its application-facing orchestration (joining category map, applying category filter, mapping empty values to `—`) lives in `Portal.Application` behind `IDirectorySearch`/`IEmployeeIdentityReader`, while the raw LDAP protocol client implementing an `ILdapGateway` port lives in `Portal.Infrastructure`. This keeps LDAP wire details out of application rules and lets unit tests run without a network socket.

### Stand-in Implementations for Build and Test

- **Test OIDC issuer stand-in:** an in-process ASP.NET Core test server (hosted inside `Portal.IntegrationTests` or a shared test fixture) exposing `/.well-known/openid-configuration`, JWKS and token endpoints, signing JWTs with an ephemeral test RSA key. It issues tokens with configurable `sub`/AD user id and `groups` claims (HR group vs. non-HR). `Portal.Web` in the `Testing` environment points `Authentication:Oidc:Issuer` at this in-process issuer. Zero external processes, runs identically on Windows dev machines and Linux hosted CI.
- **Test LDAP directory stand-in:** two complementary layers behind `ILdapGateway`:
  1. An in-memory LDAP gateway fake seeded from declarative fixtures (3 offices, 7 attributes, empty `jobTitle`, empty `extension`, HR and non-HR users) for fast unit and web integration tests.
  2. A real LDAP protocol stand-in (OpenLDAP container/service on CI, or local test container on dev machines) seeded with the same LDIF fixtures for wire-level verification of `System.DirectoryServices.Protocols` bind/search/filter behavior. Neither ever connects to real AD (`CON-014`, `CON-015`).
- **PostgreSQL 18 test database:** ephemeral PostgreSQL `18` service container on hosted CI (and local test instance for developers), created empty and migrated by `COMP-010` migrations before each test run (`CON-017`).

### Build, CI and Coding Conventions

- **CI pipeline contract (`CON-008`, owner Integrator for `.github/workflows/`):** on push/PR, hosted CI runs `dotnet restore`, `dotnet build --configuration Release`, and `dotnet test --configuration Release` against the stand-ins and ephemeral PostgreSQL 18 above. Observed Inception baseline `.github/workflows/ci.yml` (`ubuntu-latest`, run `53299233344` on `main` commit `4d55ec9ce12a05330267abd84687e53db02958c1`, status `success`) already syncs `Portal.sln` from every `*.csproj` under `src/` and `tests/` and runs restore/build/test with no secrets and no deploy step; it does not yet declare PostgreSQL 18 / OpenLDAP service containers or a `dotnet publish` packaging step. Those additions land in Elaboration I1 (test services) and Elaboration/Construction (publish packaging on tags, per `docs/DEPLOYMENT_STRATEGY.md` §4). The workflow never contains production secrets, production connection strings, real Keycloak/AD endpoints or a deployment step. Infrastructure deploys (`CON-008`, `CON-016`).
- **`.editorconfig` and `Directory.Build.props` (`.editorconfig` owner: Software Architect per Development Case):** neither file exists on `main` at Inception I1 close; `docs/CONTRIBUTING.md` schedules `.editorconfig` arrival with the architecture in **Elaboration**. Software Architect supplies the `.editorconfig` baseline below in Elaboration I1 (committed to the repository via the normal PR path by Integrator/Implementer, since Software Architect writes no repository files directly), together with `Directory.Build.props`:
  - `root = true`; `[*.cs]` `indent_size = 4`, `end_of_line = crlf` (Windows Server estate, with `charset = utf-8`), `insert_final_newline = true`, `trim_trailing_whitespace = true`.
  - C# style: `csharp_style_namespace_declarations = file_scoped:warning`, `csharp_style_var_for_built_in_types = false:suggestion`, `csharp_style_var_when_type_is_apparent = true:suggestion`, `csharp_prefer_braces = true:warning`, `csharp_style_null_propagation = true:warning`.
  - Project defaults in `Directory.Build.props`: `<TargetFramework>net10.0</TargetFramework>`, `<Nullable>enable</Nullable>`, `<ImplicitUsings>enable</ImplicitUsings>`, `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` (with documented analyzer suppressions only via PR review). Current `src/Portal.Web/Portal.Web.csproj` already sets `net10.0`, `Nullable=enable` and `ImplicitUsings=enable`.
  - `[*.js]` `indent_size = 2`; `[*.razor,*.cshtml]` `indent_size = 2`.
- **UI conformance rules (`CON-019`, `CON-020`, `NFR-006`):**
  - One shared `_Layout.cshtml` implementing the `56px` topbar, `220px` sidebar shell, `1120px` max container, `24px` gutter and `@media(max-width:900px)` collapse from `docs/inputs/employee-portal-design.html`. CSS custom properties (`--brand-900`, `--brand-700`, `--brand-500`, `--brand-100`, `--accent`, `--danger`, `--warn`, neutrals, shadows, radii) are copied verbatim into `wwwroot/css/portal-tokens.css`. (Inception scaffold `Pages/Index.cshtml` is a bare heading page without `_Layout.cshtml` or `wwwroot/` assets; UI conformance applies from Elaboration I1 storyboards/views onward.)
  - `NFR-006` overrides sub-AA mockup details within the declared palette (per Supplementary Specification `CON-019` and project decision): interactive chips are rendered as `<button type="button">` or `<a>` with `min-height: 40px` (mockup `.chip` is `30px`); `.btn-in` text/background pairing uses a darker teal from the palette (e.g. `#0E6B60` background with white text, `> 6:1` contrast) while `--accent` remains for non-text dots/borders; `.btn-primary` uses `--brand-700` (`#145A82`) background with white text to exceed `4.5:1`. User Interface Designer owns detailed token mapping in Elaboration; every interactive element has a visible `:focus-visible` outline and full keyboard operability.
  - HR-only sidebar items (`Publish news`, `Clocking report`, `Worker categories`) and `Export CSV (HR)` button render only when `User.IsInRole`/HR policy succeeds (`NFR-005-R5`), and every corresponding page handler/endpoint carries `[Authorize(Policy = "HrOnly")]` (or endpoint `.RequireAuthorization("HrOnly")`).
  - All user-facing strings are English (`<html lang="en">`, `CON-020` — already true of scaffold `Index.cshtml`), including validation messages, "no connection" text and offline expiry instructions. CSV headers are the exact English identifiers of `FR-004`.
  - No `<script>` tags for frameworks, no `manifest.json`, no `serviceWorker.register`, no `caches` API usage anywhere. `clocking-retry.js` is included only on views rendering the clocking widget/page (`FR-013-R6`).

## Data View

Data Model optional artifact is not triggered (Development Case: four persistent entity groups, no migration). Logical data structures below are fixed architecturally for `CON-012` compliance and `NFR-004` auditability; physical table/column definitions (`TBL-NNN`) and EF Core mappings are detailed inline in the Design Model by Database Designer and Designer.

```plantuml
@startuml
title Data View - Logical Persistent Entities and External AD Projection (CON-003, CON-012, NFR-004, FR-004)

skinparam packageStyle rectangle

package "PostgreSQL 18 Database (owned by COMP-010; physical TBL-NNN assigned by Database Designer)" as DB {

  entity "Clocking" as E_Clk {
    * id : uuid (PK)
    --
    * ad_user_id : text  (AD objectGUID / immutable id; NOT a name)
    * clock_type : enum (ClockIn | ClockOut)
    * client_press_timestamp : timestamptz  (exact t_press sent by client, FR-013-R2)
    * recorded_at_utc : timestamptz  (server receipt instant, diagnostic only)
    * idempotency_key : text  (UNIQUE constraint, FR-013-R3)
    * is_hr_inserted : boolean  (true when created via UC-005)
  }

  entity "NewsItem" as E_News {
    * id : uuid (PK)
    --
    * title : text
    * body : text
    * news_date : date  (publication date, FR-007)
    * category : enum (General | HR | IT | Events, FR-006)
    * is_published : boolean  (false = unpublished, NEVER deleted, FR-009)
    * is_featured : boolean  (partial unique index WHERE true -> at most 1, FR-010)
    * author_ad_user_id : text  (HR author id; display name projected from AD)
    * created_at : timestamptz
    * updated_at : timestamptz
  }

  entity "AuditRecord" as E_Aud {
    * id : uuid (PK)
    --
    * action_type : enum (NewsPublish | NewsEdit | NewsUnpublish |\n  WorkerCategoryChange | ClockingCorrection | ClockingInsertion)
    * author_ad_user_id : text  (who, NFR-004)
    * occurred_at : timestamptz  (when, NFR-004)
    * target_news_id : uuid (FK -> NewsItem, NULL for non-news)
    * target_ad_user_id : text (NULL for news events; subject employee for category/clocking)
    * target_local_date : date (NULL except clocking correction/insertion -> Corrected Y/N lookup)
    * previous_value : text (NULL except clocking correction/insertion; NULL on pure insert, NFR-004-R5/R6)
    * reason : text (NULL except clocking correction/insertion; non-blank required there)
  }

  entity "WorkerCategoryMap" as E_Cat {
    * ad_user_id : text (PK)  (AD user id -> worker category ONLY, CON-012)
    --
    * worker_category : text (NULL / row absent when cleared; configurable option set)
    * updated_at : timestamptz
  }

  E_News "0..*" -- "0..*" E_Aud : target_news_id\n(news audit events)
  E_Cat "1" -- "0..*" E_Aud : target_ad_user_id\n(category change audit)
  E_Clk "0..*" -- "0..*" E_Aud : (target_ad_user_id, target_local_date)\n(clocking correction/insertion audit -> Corrected Y/N)
}

package "Active Directory (EXTERNAL system of record - NEVER copied into DB, CON-006, CON-012)" as ADExt {
  entity "AD Person (read on demand via LDAP)" as E_AD {
    ad_user_id (join key to portal rows)
    name / FullName
    job title (may be empty -> "—", R001)
    department
    office
    email
    extension phone (may be empty -> "—", R001)
    HR AD group membership (via OIDC group claim, NFR-005)
  }
}

E_AD ..> E_Clk : ad_user_id join at read/export time\n(in memory, never persisted as name)
E_AD ..> E_Cat : ad_user_id 1:0..1\n(only person write in portal, FR-012)
E_AD ..> E_News : author_ad_user_id -> display name\nat read time (no name column stored)

note bottom of DB
  Explicitly ABSENT from PostgreSQL (CON-012, CON-012-R1):
  employee name, job title, department, office, email, extension columns;
  sync state tables; reconciliation tables; Excel migration staging tables (CON-017).
  No automated purge job on AuditRecord (NFR-004-R8).
  Physical schema, column types and TBL-NNN identifiers belong to Database Designer
  in Design Model (Data Model optional artifact NOT TRIGGERED per DC).
end note
@enduml
```

### Data Rules and Integrity Constraints

- **Person data minimization (`CON-012`, `CON-012-R1`):** `ad_user_id` (immutable AD identifier, e.g. `objectGUID` string or `objectSid` — exact choice fixed in `Directory:Ldap:AttributeMap` and consistent with OIDC `sub`/claim mapping verified in `CON-014` validation) is the only person identifier stored in `Clocking`, `WorkerCategoryMap` and `AuditRecord`. Names, job titles, departments, offices, emails and extensions never appear as columns in any portal table. `NewsItem` stores `author_ad_user_id` (an HR user's id) and projects display name from AD at read time.
- **Clocking timestamps:** `client_press_timestamp` (`timestamptz`) holds the exact recorded instant — equal to client `t_press` for employee presses (`FR-013-R2`) and to the HR-specified local time converted to UTC for HR insertions/corrections (`UC-005`). `recorded_at_utc` (server receipt time) is diagnostic only and never used for status, history, `HoursWorked` or CSV. PostgreSQL `timestamptz` stores microsecond precision, preserving browser millisecond `t_press` exactly.
- **Idempotency:** unique constraint on `Clocking.idempotency_key` (non-null for all rows; HR corrections/insertions generate a server-side GUID key so all rows share one invariant). Duplicate POST returns the existing row's recorded timestamp and current status with HTTP `200 OK`.
- **Audit field discipline (`NFR-004-R5`/`R6`):** `previous_value` and `reason` are populated **only** for `ClockingCorrection` and `ClockingInsertion` (`reason` non-blank enforced by CHECK constraint; `previous_value` null only for pure insertion). `NewsPublish`, `NewsEdit`, `NewsUnpublish` and `WorkerCategoryChange` carry `author_ad_user_id` + `occurred_at` (and target reference) with `previous_value` and `reason` NULL. `target_local_date` on clocking audit rows is the `Europe/Madrid` calendar date of the corrected/inserted clocking day, enabling an indexed lookup for `Corrected = Y`.
- **`Corrected` single source of truth:** `COMP-004` computes `Corrected` exclusively from existence of a `ClockingCorrection` or `ClockingInsertion` audit row for `(target_ad_user_id, target_local_date)` — never from a mutable flag on `Clocking` (the `is_hr_inserted` column is informational only and never overrides audit history). If HR corrects a clocking and later corrects it again, `Corrected` stays `Y`.
- **News constraints:** `category` restricted to `General`, `HR`, `IT`, `Events` (`FR-006`); partial unique index on `(is_featured) WHERE is_featured = true` guarantees at most one featured row (`FR-010`); no `DELETE` statement is issued against `NewsItem` anywhere in the codebase (`FR-009`).
- **Worker category storage:** clearing a category deletes the `WorkerCategoryMap` row (or sets `worker_category` NULL — candidate decision: delete row so absence uniformly means unset, displayed `—` and exported as empty `WorkerCategory`). Assigned values are validated against configured `WorkerCategories:Options` (`Full-time`, `Part-time`, `Contractor`, `Intern` initially per `CON-019`).
- **Timezone handling:** `Europe/Madrid` conversions use `TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid")` (.NET 10 on Windows Server with ICU supports IANA IDs; Designer verifies on target host and falls back to `"Romance Standard Time"` only if the host lacks IANA data). Month bounds are computed as local `[first day 00:00:00, next month first day 00:00:00)` and converted to UTC instants for the SQL range query — never hard-coded `+01:00`/`+02:00` offsets, so DST transitions are exact. Note `FR-004` states `23:59:59` end-of-day inclusively; using half-open `[start, nextMonthStart)` includes the entire last second (including fractional seconds) without dropping `23:59:59.xxx` clockings.
- **Multi-press days (Elaboration refinement for Requirements Specifier / Designer):** `Clocking` stores individual press events, so multiple in/out pairs on one day are representable. Candidate daily projection for `UC-002`/`UC-004` pairs presses chronologically (first `ClockIn` opens a work interval, next `ClockOut` closes it; `ClockIn` column shows first clock-in, `ClockOut` shows last clock-out when closed, `HoursWorked` sums completed intervals from exact instants). Requirements Specifier confirms multi-press pairing edge cases in Elaboration under `UC-005`/`FR-004` without changing the 8-column CSV contract.

## Size and Performance
Scale basis is declared: 200 employees across 3 offices (`STK-004`), current Chrome and Edge on the corporate network (`CON-011`), single internal Windows Server site (`CON-007`). No horizontal scaling or high-throughput target is declared (`SCALE-01`).

### Data Volume (Derived Sizing Estimate from `STK-004`)

| Data Group | Sizing Basis | Estimated Volume (Year 1) | Storage / Index Implication |
|---|---|---|---|
| Clocking rows | 200 employees × ~22 workdays/month × 12 months × ~2 presses/day (derived estimate, not measured) | ~105,000 rows/year (~5 MB–15 MB with indexes) | Trivial for PostgreSQL 18. B-tree indexes on `(ad_user_id, client_press_timestamp)` and unique `idempotency_key`; month queries touch a few thousand rows at most |
| NewsItem rows | HR announcements for 200-person company (estimated tens to low hundreds/year) | < 1,000 rows/year | Index on `(is_published, news_date DESC)` and partial unique index on `is_featured`; no archive screen needed (`FR-006`) |
| AuditRecord rows | HR corrections, news actions, category changes (estimated hundreds to a few thousand/year) | < 10,000 rows/year | Index on `(action_type, target_ad_user_id, target_local_date)` for `Corrected` lookup and ad hoc SQL reads; no partitioning or purge job |
| WorkerCategoryMap rows | At most one row per employee (`CON-012`) | ≤ 200 rows | Primary key lookup on `ad_user_id`; entire map fits in memory (< 20 KB) for in-memory join |

### Performance Budgets (Engineering Sub-Targets)

`NFR-001` (< 3 s full page load as experienced by the employee, including clocking script) and `NFR-002` (< 1 s clock in/out operation) are the binding thresholds. The sub-targets below are engineering means to achieve them, not substitutes for the declared acceptance measurements (`NFR-001-R1`, `NFR-002-R1`).

| Operation / Path | Declared Threshold | Candidate Engineering Sub-Targets | Architectural Means |
|---|---|---|---|
| Full page load (Home, Clocking, News, Directory) | `< 3 s` from browser request to displayed and usable page (`NFR-001`) | Server HTML response `< 300 ms` p95 (Directory page `< 800 ms` p95 including LDAP); HTML `< 60 KB` compressed; CSS `< 20 KB`; JS `< 10 KB` uncompressed on clocking page and `0 KB` custom JS on other pages; browser render + script init `< 300 ms` | Server-rendered Razor Pages; local static assets with cache headers for CSS (never for directory/news HTML data); no SPA bundle, no external CDN/fonts; async DB/LDAP calls; batched LDAP queries |
| Online clock in/out POST round trip | `< 1 s` (`NFR-002`) | Server processing `< 100 ms` p95 (cookie auth `< 2 ms`, single indexed `INSERT ... ON CONFLICT` `< 20 ms`, commit `< 20 ms`); network + JSON + DOM update `< 200 ms` on corporate LAN | Local encrypted session cookie (no Keycloak back-channel call per request); no LDAP call on clock-press path; single-row transaction; connection pooling |
| Directory search (`UC-011`) | Supports `< 10 s` human lookup (`AC-003`) and `< 3 s` page load (`NFR-001`) | LDAP search `< 500 ms` p95; category map query `< 10 ms`; in-memory join/filter `< 5 ms` | Server-side LDAP filter on mapped name/department/office attributes (escaped per RFC 4515 to prevent LDAP injection); single LDAP query per search + one DB query for categories; no N+1 LDAP calls |
| HR all-clockings / CSV identity projection (`UC-003`, `UC-004`) | Page `< 3 s` (`NFR-001`); CSV export responsive for 1 month | One batched LDAP query for distinct `ad_user_id`s (or paged LDAP search of users mapped in memory) `< 1 s`; CSV generation `< 500 ms` for ~4,400 monthly employee-day rows | Batch `IEmployeeIdentityReader.GetIdentities(ids)` — never one LDAP bind/search per row; stream CSV with `Utf8` encoding and invariant culture formatting |
| LDAP timeout bound | Must not hang page beyond `NFR-001` budget | LDAP connect/read timeout `2 s` (configurable `Directory:Ldap:TimeoutSeconds`, default `2`) | Bounded timeout triggers `DirectoryUnavailable` → "no connection" / unavailable message rather than hanging request thread |

### Performance Risks and Mitigations

- **LDAP latency variability across 3 offices:** mitigated by server-side LDAP filters, attribute projection limited to the 7 needed attributes + `ad_user_id` (never fetching all AD attributes), connection reuse where safe, and the `2 s` timeout bound. No local employee cache is introduced because `CON-012` forbids it.
- **First-request JIT / cold start after idle:** IIS application pool `startMode = AlwaysRunning` and idle timeout `0` (with recycling scheduled outside Mon–Fri 07:00–19:00) are configured by Infrastructure per `docs/DEPLOYMENT_STRATEGY.md` §4 (`NFR-003`, `CON-016`); no custom warmup service or hosted background job is introduced.
- **Verification in Elaboration:** `NFR-001` measured with browser navigation timing (`navigationStart` to interactive clocking button) on current Chrome and Edge over the corporate network; `NFR-002` measured from fetch dispatch to confirmation rendered. Server timings alone never close `NFR-001` (`NFR-001-R1`).

## Quality
### Quality Attribute Tactics and Verification

| Quality Attribute | Source | Architectural Tactics | Verification Approach (Phase) |
|---|---|---|---|
| Performance | `NFR-001`, `NFR-002`, `AC-003` | No SPA framework; local assets; local cookie auth; no LDAP on clock press; batched LDAP identity reads; bounded LDAP timeouts; indexed queries | Browser timing tests on Chrome/Edge + server integration timings (Elaboration I1, Construction I1, Transition I1) |
| Availability / fault tolerance | `NFR-003`, `FR-013`, `AC-005` | Single-node IIS/Windows Service auto-restart; ACID transactions; DB unique/partial-unique constraints; 5-min client retry from `t_press`; graceful degradation without stale caches | Fault-injection tests: network drop at 4m59s vs. ≥5m, concurrent duplicate POSTs, DB abort, LDAP down, concurrent feature swaps (Elaboration I1–I2) |
| Auditability | `NFR-004`, `FR-005` | Same-transaction audit writes via ambient scope; CHECK constraints on reason/previous-value rules; no audit UI route; no purge job | Direct-SQL queries against PostgreSQL after each HR action and after forced rollback (`NFR-004-R9`) (Elaboration I2, Construction I2) |
| Security / authorization | `NFR-005`, `CON-004`, `CON-010`, `CON-013` | OIDC code flow + PKCE; `HttpOnly`/`Secure`/`SameSite=Lax` cookies; antiforgery tokens on POSTs; server-side `HrOnly` policy on every HR endpoint; own-clockings filter by claim `ad_user_id`; parameterized SQL (EF Core / Npgsql parameters); RFC 4515 LDAP filter escaping; read-only LDAP bind; intranet-only binding | Integration tests asserting `403` for non-HR direct URL/POST calls on all HR endpoints, own-clockings isolation, CSRF rejection, LDAP injection strings, and zero AD write operations (Elaboration I1, Construction) |
| Usability / accessibility | `NFR-006`, `CON-019`, `CON-020`, `CON-011`, `AC-001`–`AC-004`, `R002` | Mandatory design tokens/layout; semantic HTML controls; AA palette overrides; `>= 40px` targets; visible `:focus-visible`; keyboard-only flows; English strings | Automated contrast/target checks + keyboard-only walkthroughs + unassisted clocking/publishing and timed lookup tests (Construction, Transition) |
| Maintainability / change isolation | `VOL-01`, `CON-012`, `CON-019` | Four Medium-volatility loci isolated in `COMP-003`, `COMP-004`, `COMP-006`, `COMP-007`; interface-only coupling; acyclic graph; configurable LDAP mappings and category options | Architecture/code review checking namespace dependencies and interface boundaries (all phases) |
| Testability / supportability | `CON-008`, `CON-014`, `CON-015`, `CON-016` | Externalized `IConfiguration`; in-process OIDC stand-in; LDAP stand-in with `R001` fixtures; ephemeral PostgreSQL 18; CI build/test only; handover docs to Infrastructure | Green hosted CI runs with zero real Keycloak/AD calls; human validation feedback intake before Elaboration close (`CON-014`) |

### Architecture Decision Records

#### ADR-001 — Modular Monolith with Volatility-Based Components and Interface-Only Coupling

- **Context:** Portal serves 200 employees on one internal Windows Server site with 12 use cases across clocking, news and directory. Medium-volatility areas (`FR-004` CSV, `FR-011` LDAP mapping/`R001`, `FR-012` category set, `FR-013` retry) must not ripple across the codebase. Scope Guard proportionality forbids enterprise platform machinery.
- **Decision:** Build one deployable ASP.NET Core process containing ten logical components (`COMP-001`–`COMP-010`) organized in four layers. Domain/application components encapsulate single change areas or cross-cutting mechanisms and communicate only through provided interfaces with an acyclic dependency graph.
- **Alternatives considered:** (a) Microservices per feature (clocking service, news service, directory service) — rejected: network distribution, distributed transactions for audit and operational burden for 200 users with zero scaling need; (b) Feature-folder CRUD without component boundaries — rejected: CSV, LDAP mapping and retry rules would leak into pages and persistence; (c) Layer-only decomposition (Presentation/Application/Infrastructure packages with no domain component boundaries) — rejected: layers alone do not encapsulate volatility loci.
- **Trade-offs:** Single process means a fatal process crash affects all features simultaneously (mitigated by IIS/ANCM in-process auto-restart and `NFR-003` not requiring 24/7 or clustering). Interface discipline requires DI wiring and DTO mapping overhead, which is small at this scale.
- **Consequences:** Designer refines `COMP-NNN` into `CLS-NNN`/`INT-NNN` inside the three `src/` projects; Implementer wires implementations only in `Program.cs`; any new cross-component dependency must preserve acyclicity.

#### ADR-002 — Server-Rendered Razor Pages with Page-Level Vanilla JS Only on Clocking

- **Context:** `CON-002` mandates Razor Pages with no SPA framework and no client router, while `FR-013` requires browser `localStorage` retry on the clocking page. `CON-019` fixes visual design and `NFR-006` mandates AA accessibility.
- **Decision:** Render all views with Razor Pages using a shared layout and CSS custom properties from `docs/inputs/employee-portal-design.html`. Expose REST endpoints (`CON-001`) for clocking POST and HR actions consumed by page-level vanilla JS where needed. Ship `clocking-retry.js` only on views with the clocking widget. Use semantic HTML controls and palette-internal AA overrides for `NFR-006`.
- **Alternatives considered:** (a) SPA (React/Angular/Blazor WASM) — rejected: violates `CON-002` and adds bundle weight against `NFR-001`; (b) Pure server postbacks with no JS — rejected: cannot capture `t_press` reliably at button press or run a 5-minute `localStorage` retry loop during network loss (`FR-013`); (c) Service worker / PWA offline queue — rejected: explicitly excluded by Scope Statement and `FR-013-R5`.
- **Trade-offs:** Full-page navigation for non-JS flows is slightly less fluid than SPA transitions, which is acceptable for an intranet tool and keeps page load well under 3 s. Offline retry only runs while a clocking page is open (or on reload of one) — inherent to the no-service-worker constraint and consistent with `FR-013`/`MECH-04`.
- **Consequences:** No `package.json`/npm build step is required for production assets; `wwwroot` holds static CSS and one small JS file; UI reviews check `CON-019` tokens and `NFR-006` overrides directly.

#### ADR-003 — OIDC Authorization Code Flow with Local Session Cookie and Claim-Based HR Policy

- **Context:** Keycloak is already running inside the corporate network, federated to AD, with the OIDC client already registered (`CON-004`, `CON-005`, `STK-003`). Authorization has exactly two levels from AD group membership (`NFR-005`), and clocking must respond in `< 1 s` (`NFR-002`).
- **Decision:** Use `Microsoft.AspNetCore.Authentication.OpenIdConnect` `10.0.16` for OIDC authorization-code flow (with PKCE and client secret from configuration) at login, then issue an encrypted ASP.NET Core session cookie (`HttpOnly`, `Secure`, `SameSite=Lax`). Validate the cookie locally on subsequent requests. Map HR authorization to a policy checking membership of configured `Authorization:HrGroupId` in configured `GroupClaimType` claims. Enforce policies server-side on every endpoint and scope own-clockings queries by authenticated AD user id.
- **Alternatives considered:** (a) Validate bearer JWT on every request / call Keycloak userinfo per request — rejected: adds intra-network round trip and Keycloak dependency to every clock press, threatening `NFR-002` and offline-tolerance of existing sessions; (b) Query AD LDAP for group membership on each request — rejected: unnecessary LDAP load and latency when group claims are already in the token (`CON-004`); (c) Role matrix / database permissions table — rejected: violates `NFR-005` and Scope Statement.
- **Trade-offs:** Group membership changes in AD take effect on next login/token refresh rather than instantly mid-session (acceptable for a two-level intranet model; cookie lifetime is bounded and configurable, candidate 10 hours sliding to cover the 7:00–19:00 working window). Cookie encryption keys must persist across app restarts on the single server (ASP.NET Core Data Protection persisted to a local ACL-protected folder outside the publish directory on the Windows Server host, per `docs/DEPLOYMENT_STRATEGY.md` §4).
- **Consequences:** `COMP-008` owns all auth configuration; `HrGroupId` and `GroupClaimType` are verified during `CON-014` human validation; worker category is never referenced in any authorization handler.

#### ADR-004 — Live Read-Only LDAP Projection with Configurable Attribute Map and No Employee Cache

- **Context:** AD is the system of record for employee attributes (`CON-006`); employee data must never be copied into the portal DB (`CON-012`) and AD must never be written (`CON-013`). `R001` (exposure 9, Significant) warns that job title and extension may be empty or inconsistently populated across 3 offices, and LDAP attribute names may differ from assumptions.
- **Decision:** Use `System.DirectoryServices.Protocols` `11.0.1` for read-only LDAP/LDAPS searches on demand. Isolate all LDAP wire access behind `ILdapGateway` and all attribute names behind `Directory:Ldap:AttributeMap` configuration. Project the seven `FR-011` fields in memory, joining `WorkerCategoryMap` from PostgreSQL. Render empty `jobTitle`/`extension` (and unset category) as `—` per `CON-019` without dropping entries. Provide batch `GetIdentities(adUserIds)` for clocking/CSV/news projections. Never cache employee records in DB, `localStorage` or server memory across requests.
- **Alternatives considered:** (a) Nightly/on-demand AD sync into a local `Employees` table — rejected: directly violates `CON-012` and Scope Statement; (b) Query Keycloak for user profile attributes — rejected: violates `CON-006` (Keycloak is auth only); (c) `Novell.Directory.Ldap.NETStandard` `4.1.0` — viable alternative (also verified for `net10.0`), not chosen because `System.DirectoryServices.Protocols` is Microsoft first-party and native on the target Windows Server estate; (d) Hard-coded AD attribute names (`title`, `telephoneNumber`) — rejected: turns `R001` attribute-name mismatches into code changes instead of configuration changes.
- **Trade-offs:** Every directory view and CSV export depends on live AD reachability — accepted and explicitly specified by `UC-003` A2, `UC-004` A4 and `UC-011` A3 ("no connection" / unavailable message, never stale cached names). LDAP filter construction must escape user input (RFC 4515).
- **Consequences:** `R001` avoidance combines configurable mappings, `—` empty-value rendering, stand-in fixtures containing empty job title/extension across 3 offices, and human validation by Infrastructure with HR before Elaboration closes (`CON-014`). Missing AD values themselves are fixed in AD by Infrastructure, never by the portal.

#### ADR-005 — Client Press Timestamp with Database-Enforced Idempotency and Browser-Bounded Retry

- **Context:** `FR-013` and `AC-005` require clocking presses made during a network outage of up to 5 minutes to be recorded with the time the employee pressed the button, duplicates rejected by idempotency key, and retries stopped beyond 5 minutes. Supplementary Specification `MECH-04` clarifies that the 5-minute limit is the client retry window from `t_press`, not a server rejection rule.
- **Decision:** Browser script captures `t_press` (`new Date().toISOString()`) and generates a UUID idempotency key `K` at press time, storing `{K, type, t_press, expiresAt}` in `localStorage` under a single clocking-queue key. It POSTs `{type, t_press, idempotencyKey: K}` immediately and retries with backoff (candidate: every 5 s, then 15 s — fixed in Design Model) while `now < expiresAt`. At `now >= expiresAt` it marks `K` expired in `localStorage`, never auto-POSTs it again (including after reload), and shows the report-to-HR instruction. Server stores `t_press` as the clocking timestamp and enforces a unique constraint on `idempotency_key` using `INSERT ... ON CONFLICT DO NOTHING` followed by reading the existing row on conflict.
- **Alternatives considered:** (a) Server receipt timestamp (`DateTimeOffset.UtcNow` on server) — rejected: violates `FR-013` and `AC-005`; (b) Server rejects `t_press` older than 5 minutes — rejected: would lose an in-flight request that left the browser before expiry and arrived after (`MECH-04`); (c) Application-level "check then insert" without DB unique constraint — rejected: race condition under concurrent retries (`FR-013-R3`); (d) Conflict resolution / reconciliation table — rejected: `FR-013` declares one action, one queue, one entity with nothing to reconcile.
- **Trade-offs:** Client clock skew relative to server is accepted because `FR-013` explicitly prioritizes the employee's press time; `t_press` is stored as an exact UTC instant so skew does not corrupt duration math within a device. Expired entries remain marked in `localStorage` (small, bounded — candidate: prune expired entries older than 24 h on next clocking page load so storage stays tiny without ever auto-POSTing them).
- **Consequences:** `COMP-003` owns the JS state machine and idempotency contract; `COMP-002`/`COMP-010` enforce uniqueness atomically; tests must cover 4m59s success, ≥5m expiry without auto-POST after reload, and concurrent duplicate POSTs yielding exactly one row.

#### ADR-006 — Same-Transaction Audit Persistence Read Directly via SQL

- **Context:** `NFR-004` mandates audit for news publish/edit/unpublish/feature, worker-category change, and clocking correction/insertion (with previous value and reason only for the latter). Audit is read ad hoc directly from PostgreSQL by HR or Infrastructure; there is no in-portal audit screen, no external compliance regime and no mandated retention period.
- **Decision:** Persist audit rows in a single `AuditRecord` table via `COMP-009` inside the caller's ambient database transaction (`COMP-010`), committing or rolling back atomically with the business change. Expose `ICorrectionAuditQuery` so `COMP-004` derives `Corrected` from committed audit rows. Provide clear table/column names and document example read-only SQL queries for HR/Infrastructure in handover documentation (without building any UI screen or SQL reporting tool).
- **Alternatives considered:** (a) Separate audit microservice or message queue / outbox relay — rejected: introduces eventual consistency and orphan-audit risk for zero scale benefit, and complicates `Corrected` read-your-writes; (b) EF Core change-tracker interceptor auto-auditing all entity changes — rejected: would capture fields NFR-004 does not require (or miss free-text reason and previous-value semantics) and risks auditing ordinary clock presses; explicit domain-level audit calls are precise; (c) In-portal audit log viewer — rejected: explicitly excluded by `NFR-004`.
- **Trade-offs:** Audit write latency is on the request path (one indexed `INSERT` — negligible, `< 5 ms`). HR/Infrastructure read audit with SQL client tools rather than a portal screen — explicitly what `NFR-004` specifies.
- **Consequences:** `IAuditWriter` never starts or commits its own transaction; fault-injection tests verify zero orphan audit rows on business-write failure and `Corrected = Y` alignment.

#### ADR-007 — Single-Featured Invariant via Transactional Swap Plus Partial Unique Index

- **Context:** `FR-010` requires at most one featured news item at any moment, featuring one un-features the previous, and leaving none featured is valid. `FR-009` forbids hard delete, and Scope Statement forbids automatic featuring or banner expiry. Two HR users could feature different items concurrently (`UC-010` A2).
- **Decision:** Enforce the invariant in two layers inside `COMP-005`: (1) a single transaction that clears `is_featured` on currently featured rows and sets/clears it on the target row together with its `COMP-009` audit row; (2) a PostgreSQL partial unique index on `is_featured WHERE is_featured = true` as a database backstop. Unpublish sets `is_published = false` and clears `is_featured` in the same transaction (so an unpublished item never occupies the featured slot), retaining the row forever. Employee banner query filters `is_published = true AND is_featured = true`.
- **Alternatives considered:** (a) Application check-then-update without unique index — rejected: race condition allows two featured rows under concurrency; (b) `SERIALIZABLE` isolation for all news transactions — rejected: unnecessary overhead and retry complexity when row-locking `UPDATE ... WHERE is_featured = true` plus partial unique index suffices; (c) Scheduled job to expire featured banner — rejected: Scope Statement forbids banner expiry.
- **Trade-offs:** Concurrent feature requests serialize on row locks; the second commit wins and both HR actions are audited in commit order. Clearing `is_featured` on unpublish means re-publishing an item does not restore its former featured flag (consistent with `FR-006` banner rule and no-auto-featuring rule; HR can feature it again manually).
- **Consequences:** Database migration includes the partial unique index; tests include parallel feature requests from two HR sessions asserting `COUNT(*) WHERE is_featured = true <= 1` after commit.

#### ADR-008 — EF Core on Npgsql for Persistence with Explicit SQL for Conflict and Lock Paths

- **Context:** PostgreSQL 18 is pinned by `CON-003` on Windows Server (`CON-007`). Schema is small (four entity groups), audit must be directly SQL-readable (`NFR-004`), idempotency needs atomic `ON CONFLICT` (`FR-013`), and Infrastructure operates deployments (`CON-016`).
- **Decision:** Use `Npgsql.EntityFrameworkCore.PostgreSQL` `10.0.4` (EF Core `10.0.x` on Npgsql `10.0.x`) for `DbContext` mapping, LINQ queries, connection pooling and versioned migrations. Use parameterized raw SQL (`ExecuteSql` / `SqlQuery`) where PostgreSQL-specific semantics are clearer and safer: `INSERT ... ON CONFLICT (idempotency_key) DO NOTHING` and `SELECT ... FOR UPDATE` row locking. Schema changes are applied by Infrastructure at deployment from an **idempotent SQL migration script generated from the EF Core migrations** and shipped in the release package, executed **before starting the new application version** (`docs/DEPLOYMENT_STRATEGY.md` §6). The application never runs migrations on startup, and migrations within a release are additive/backward-compatible so package rollback needs no destructive database rollback.
- **Alternatives considered:** (a) Dapper `2.1.100` + Npgsql `10.0.4` with hand-written SQL everywhere — viable and lightweight (both verified for `net10.0`), but shifts all CRUD SQL and schema migration authoring to hand-maintained scripts for little gain at four tables; (b) ADO.NET `NpgsqlConnection` raw only — rejected: more boilerplate without benefit; (c) In-memory or file storage — rejected: violates `CON-003`; (d) `Database.Migrate()` on application startup — rejected: requires EF/runtime migration privileges on the running app pool identity, races with IIS app-pool start and complicates rollback, whereas Infrastructure already applies versioned SQL with its standard PostgreSQL tooling.
- **Trade-offs:** EF Core change tracking must be used deliberately (`AsNoTracking()` for read projections such as CSV/history) to keep queries lean. Raw SQL fragments must remain parameterized and covered by integration tests against real PostgreSQL 18 (never tested only against an in-memory provider, which would not enforce PostgreSQL constraints). Release packaging must generate and verify the idempotent SQL script alongside the publish archive.
- **Consequences:** All integration tests run against real PostgreSQL 18 (`CON-003` major version) so unique indexes, partial indexes, `ON CONFLICT` and `FOR UPDATE` behavior are genuinely verified. Integrator's release packaging step produces the SQL migration script artifact for Infrastructure handover.

#### ADR-009 — Stand-In-Only Verification with In-Process OIDC Issuer and Layered LDAP Stand-In

- **Context:** `CON-014` and `CON-015` forbid team builds/tests against real Keycloak or real AD and require placeholder configuration plus human validation by Infrastructure with HR before Elaboration closes. `CON-008` requires hosted CI to build and test without production secrets or deployment. `xunit` `2.9.3` is deprecated on NuGet.
- **Decision:** Use `xunit.v3` `4.0.4`, `Microsoft.NET.Test.Sdk` `18.13.0` and `Microsoft.AspNetCore.Mvc.Testing` `10.0.16` for automated tests. Run an in-process test OIDC issuer (test RSA key, discovery + JWKS endpoints) for real OIDC redirect/token-validation testing against `Portal.Web`. Test LDAP through an in-memory `ILdapGateway` fake for fast tests plus an OpenLDAP container stand-in on CI for wire-level LDAP tests, both seeded with 3-office fixtures including empty job title/extension (`R001`) and HR/non-HR users. Use ephemeral PostgreSQL 18 for integration and direct-SQL audit tests.
- **Alternatives considered:** (a) Mocking `HttpMessageHandler` only for OIDC — rejected: skips real OIDC discovery, signature and claim validation middleware; (b) Connecting to real Keycloak/AD from CI "just for read tests" — rejected: violates `CON-014` and `CON-015`; (c) `xunit` `2.9.3` — rejected: deprecated by authors per `check_package_version` (still referenced by the Inception scaffold `tests/Portal.Web.Tests/Portal.Web.Tests.csproj`; migration to `xunit.v3` is an open architecture issue below).
- **Trade-offs:** OpenLDAP container on CI behaves like LDAP but is not AD — schema-specific AD behaviors (e.g., `objectGUID` byte-array formatting, AD-specific attribute syntax) are isolated in `COMP-006` mapping and explicitly covered by the `CON-014` human validation gate before Elaboration closes. In-memory `ILdapGateway` fake must not be the only LDAP test layer, hence the OpenLDAP wire-level suite.
- **Consequences:** CI workflow needs Docker/service-container support for PostgreSQL 18 and OpenLDAP (standard on hosted Linux runners); all connection details for tests are supplied via test configuration, never committed secrets.

### Technical Risks and PoC Plan

Declared risks `R001` and `R002` are curated in the Risk List. Below are the top technical risk areas weighed by architectural significance, their candidate mitigations, and whether each requires an empirical PoC in Elaboration.

**Development Case disposition on PoC artifact:** `Architectural Proof-of-Concept` optional trigger is **not fired** (`get_optional_artifact_triggers`: `fired: false`; Development Case §Optional Artifact Triggers: requires Elaboration phase AND a technical risk requiring empirical validation; `R001` is retired by stand-in tests + configuration + human validation, and `R002` is organizational adoption). Accordingly, **no standalone Architectural Proof-of-Concept artifact and no separate PoC prototype branch are produced in Inception**. Technical validation is executed through the **Elaboration executable architecture slices** already scheduled in Iteration Plan (Elaboration I1 and I2), which serve as the architectural prototype required by RUP to baseline the architecture at LCA.

| Risk Area (Linked IDs) | Severity / Exposure | Candidate Mitigation in Architecture | Needs Standalone PoC? | Elaboration Executable Validation Scope and Measurable Success Criteria |
|---|---|---|---|---|
| `R001` — AD LDAP attribute inconsistency / mapping mismatch across 3 offices (`FR-011`, `CON-006`, `CON-012`, `CON-014`) | Significant (P=3, I=3, exposure 9) — Avoid | `COMP-006` configurable `AttributeMap`, read-only LDAP, `—` empty-value rendering without dropping entries, batch identity lookup, zero local employee copy | **No standalone PoC** (per DC). Retired via stand-in tests + `CON-014` human validation | Elaboration I1 LDAP slice against stand-in seeded with empty `jobTitle`, empty `extension`, 3 offices and varied attribute names: 100% of entries render all 7 fields without error, empty values show `—`, search/filter returns correct subsets, zero employee attribute columns in DB. Human validation feedback from Infrastructure + HR received before Elaboration close; mapping deltas applied via config/CR |
| Offline clocking retry and idempotency failure (`FR-013`, `AC-005`, `NFR-002`, `NFR-003`) | High technical impact on `BG-002`/`AC-005` if press lost or duplicated (architecture risk area, not a new `RNNN`) | `COMP-003` `localStorage` queue with `expiresAt = t_press + 5 min`, reload-safe expiry, `COMP-002`/`COMP-010` unique `idempotency_key` + `ON CONFLICT` | **No standalone PoC** — validated in Elaboration I1 executable architecture slice | Browser + API fault-injection tests: (1) outage restored at 4m59s → recorded with exact `t_press`, `localStorage` cleared; (2) outage ≥5m → zero auto-POSTs after expiry including after page reload, HR instruction shown; (3) 10 concurrent POSTs with same `K` → exactly 1 DB row, all responses `200` with same timestamp; (4) online round trip `< 1 s` (`NFR-002`); (5) directory/news offline show "no connection" with zero `localStorage`/Cache Storage/service worker artifacts |
| CSV exactness, timezone/DST and `Corrected` derivation (`FR-004`, `NFR-004`) | High impact on HR report correctness and `BG-001` | `COMP-004` isolated formatter, `TimeZoneInfo` `Europe/Madrid` half-open month bounds, exact-instant duration math, `Corrected` from `COMP-009` audit query | **No standalone PoC** — validated in Elaboration I2 slice | Golden-file CSV tests: exact header `EmployeeId,FullName,WorkerCategory,Date,ClockIn,ClockOut,HoursWorked,Corrected`; `08:02:50`–`17:03:10` case yields `9.01` (not `9.02`); missing clock-out yields empty `ClockOut` and `HoursWorked` (not `0.00`); clocking-free day emits no row; June 30 `23:59:59` included and July 1 `00:15` excluded; DST transition dates in March/October correct; corrected day `Y`, uncorrected `N`; non-HR denied |
| Audit atomicity and field discipline (`NFR-004`, `FR-005`, `FR-012`) | High compliance/traceability impact (`NFR-004`) | `COMP-009` ambient transaction enlistment, CHECK constraints on `reason`/`previous_value`, no audit UI route | **No standalone PoC** — validated in Elaboration I2 slice | Direct-SQL verification after each of `UC-005`, `UC-007`, `UC-008`, `UC-009`, `UC-010`, `UC-012`: 100% have matching audit row with author + timestamp; clocking correction/insertion has non-blank reason and correct `previous_value` (null on pure insert); non-clocking rows have NULL `previous_value`/`reason`; forced business-write failure leaves 0 committed business rows and 0 audit rows; unpublish leaves news row count unchanged |
| Two-level authorization bypass or claim-mapping error (`NFR-005`, `CON-004`, `CON-014`) | High security impact if HR endpoints exposed | `COMP-008` server-side `HrOnly` policy from configured group claim, own-clockings scoping, antiforgery on POSTs | **No standalone PoC** — validated in Elaboration I1 slice | Integration tests with test OIDC issuer tokens: non-HR token receives `403` on 100% of HR endpoints (direct GET/POST, not just hidden nav); employee A cannot read employee B's clockings; changing worker category never changes authorization outcome; HR token succeeds on all HR actions; human validation with real Keycloak confirms group claim type/value mapping before Elaboration close |
| Single-featured news race (`FR-010`, `FR-009`, `FR-006`) | Medium — data invariant visible on main page | `COMP-005` transactional swap + partial unique index `WHERE is_featured = true` | **No standalone PoC** — validated in Elaboration I2 slice | Concurrency test with ≥2 parallel HR feature requests repeated 50 times: after every commit `COUNT(is_featured = true) <= 1`; clearing featured yields `0` and omits banner; unpublishing featured item hides it and leaves `0` featured (no auto-feature); every change has an audit row |

**Human validation gate dependency (`CON-014`):** real Keycloak and real AD validation is performed by Infrastructure (`STK-003`) with HR (`STK-001`), outside team execution. Per Risk List and Iteration Plan, this human gate carries estimate **NONE** and a **14-day queue-time ceiling** (at ceiling the process suspends and PM escalates via `ask_stakeholder`); queue days are tracked separately from agent time. Feedback requiring changes enters via Change Request to the Change Control Manager.

### State of the Architecture

State as left by Inception Iteration 1 close (compared against Design Model availability and `main` in SCM; no open pull requests). This block records architecture state only — it does **not** declare LCO or Inception complete; the LCO milestone review decides that.

#### Boundaries, Mechanisms and Dependencies Compared

- **Design Model comparison (S2):** no Design Model exists in the project artifact registry at Inception Iteration 1 close (Designer does not run in Inception per Development Case / Iteration Plan). Data View, Logical View, interface contracts and Use-Case realizations therefore had no design-model counterpart to depart from the SAD; nothing differed.
- **Code comparison (S3, branch `main`):** the repository holds only the Integrator's build-environment skeleton: `Portal.sln` (`src/Portal.Web`, `tests/Portal.Web.Tests`), `src/Portal.Web/Program.cs` (`AddRazorPages`, `UseStaticFiles`, `UseRouting`, `MapRazorPages`), `Pages/Index.cshtml` (`<html lang="en">`, `Employee Portal` heading), `appsettings.json` (placeholder `Oidc` and `Ldap` values only), `tests/Portal.Web.Tests/SmokeTests.cs` (`WebApplicationFactory<Program>` GET `/` → `200 OK` + `"Employee Portal"`), and `.github/workflows/ci.yml` (restore/build/test on `ubuntu-latest`, no secrets, no deploy step).
- **What holds:** no code bypasses a component interface, crosses a layer or adds coupling between `COMP-001`–`COMP-010`, because no component implementation exists yet. The ten-component / four-layer decomposition, interface-only coupling, acyclic dependency rules, four-entity-group data model with zero employee attribute columns (`CON-012`), Keycloak placement inside the corporate network as a pre-existing external OIDC provider (`CON-005`), read-only on-demand LDAP projection (`CON-006`), stand-in-only team integration (`CON-014`) and CI build/test-only boundary (`CON-008`) all stand unchanged as candidate architecture decisions. Placeholder-only configuration (`CON-014`) and English UI language (`CON-020`) already hold in the scaffold files.
- **What this SAD corrected to match decisions settled by other roles:**
  - Deployment View, Size and Performance and `ADR-008` now state the hosting and schema-deployment decisions fixed in `docs/DEPLOYMENT_STRATEGY.md` (Deployment Manager): IIS + ANCM in-process, framework-dependent `dotnet publish`, app pool `AlwaysRunning` / idle timeout `0`, Data Protection key ring in an ACL-protected folder outside the publish directory, and idempotent SQL migration scripts applied by Infrastructure before application start (no startup migration).
  - Implementation View now states `.editorconfig` / `Directory.Build.props` arrival in Elaboration per `docs/CONTRIBUTING.md` (not Inception order 5) and records the observed CI baseline accurately.
- **Scaffold differences that are NOT departures:** single-project `Portal.Web`, top-level `Oidc`/`Ldap` keys in `appsettings.json`, bare `Index.cshtml` without `_Layout.cshtml`/`wwwroot`, and `tests/Portal.Web.Tests` with `xunit` `2.9.3` are the Inception build-environment scaffold, not implemented architecture. SAD target structure, configuration contract and `xunit.v3` pin remain as written; convergence is tracked as open architecture issues below.

#### Technical Risk State (Retired vs. Alive)

| Risk / Technical Risk Area | State at Inception I1 Close | Evidence (Observed File / Run) or What Is Missing |
|---|---|---|
| CI build/test baseline on `net10.0` (`CON-001`, `CON-008`) | **Retired for the skeleton scope only** (proves toolchain and hosted CI smoke path, not product behavior) | `scm_get_build_status`: pipeline `.github/workflows/ci.yml`, run `53299233344`, branch `main`, commit `4d55ec9ce12a05330267abd84687e53db02958c1`, status `success` (`2027-01-02 12:45:19Z`–`12:46:09Z`); `tests/Portal.Web.Tests/SmokeTests.cs` exercises `WebApplicationFactory<Program>` only. Tool returned no per-test count breakdown, so none is claimed |
| `R001` — AD LDAP attribute inconsistency / mapping mismatch (Significant, exposure 9) | **Alive** (Avoid strategy planned, not yet executed) | SAD `COMP-006` `AttributeMap` + `—` rendering contract and placeholder `Ldap` section in `src/Portal.Web/appsettings.json` exist on paper/config only. Missing: LDAP adapter, LDAP stand-in with 3-office empty `jobTitle`/`extension` fixtures, passing stand-in tests, and `CON-014` human validation feedback before Elaboration close |
| `R002` — Excel habit adoption (Moderate, exposure 6, PM-accepted) | **Alive** (accepted with mitigation, unverified) | Only skeleton heading page exists. Missing: `CON-019` clocking UI with single prominent toggle, `UC-001` implementation, `AC-001`/`AC-004` usability evidence, offline retry resilience (`AC-005`), and HR go-live communication by `STK-001` |
| Offline clocking retry and idempotency (`FR-013`, `AC-005`, `MECH-04`) | **Alive — unproven** | No `clocking-retry.js`, no clocking endpoint, no PostgreSQL schema or unique `idempotency_key` constraint in repo. Awaits Elaboration I1 executable architecture slice |
| Two-level authorization and OIDC claim mapping (`NFR-005`, `MECH-01`/`MECH-02`) | **Alive — unproven** | `Program.cs` has no authentication/authorization middleware; `appsettings.json` has placeholder issuer/client only. Awaits Elaboration I1 OIDC stand-in + `HrOnly` policy tests and `CON-014` group-claim confirmation |
| CSV exactness, `Europe/Madrid` DST bounds and `Corrected` derivation (`FR-004`) | **Alive — unproven** | No CSV exporter, clocking tables or audit tables exist. Awaits Elaboration I2 golden-file and PostgreSQL 18 integration tests |
| Audit atomicity and field discipline (`NFR-004`, `MECH-03`) | **Alive — unproven** | No `AuditRecord` persistence or `IAuditWriter` exists. Awaits Elaboration I2 direct-SQL and rollback tests |
| Single-featured news race (`FR-010`) | **Alive — unproven** | No news table or partial unique index exists. Awaits Elaboration I2 concurrency tests on PostgreSQL 18 |
| `CON-014` human real-Keycloak / real-AD validation gate | **Alive — not yet opened** (scheduled in Elaboration; estimate NONE, 14-day queue ceiling) | Human work by Infrastructure (`STK-003`) with HR (`STK-001`); feedback must reach the team before Elaboration closes |

#### Open Architecture Issues (for Project Manager Scheduling)

| # | Open Issue (What Waits or Differs from Target) | Owner(s) | Needed By |
|---|---|---|---|
| OA-1 | **Test project layout and xUnit package drift:** `tests/Portal.Web.Tests/Portal.Web.Tests.csproj` references deprecated `xunit` `2.9.3` (+ `xunit.runner.visualstudio` `3.1.5`) instead of SAD `xunit.v3` `4.0.4`, and lives in `Portal.Web.Tests` rather than SAD `Portal.UnitTests` + `Portal.IntegrationTests`. Migrate packages/layout (or record an approved CR if `Portal.Web.Tests` is kept as the web integration test project name) without breaking `ci.yml` solution sync. | Implementer (test `.csproj` and test code under `tests/`), Integrator (CI green verification) | Elaboration I1 build/test setup, before L2 integration tests |
| OA-2 | **CI test services and publish packaging absent:** `.github/workflows/ci.yml` declares no PostgreSQL 18 or OpenLDAP service containers and no `dotnet publish` + SQL migration script packaging step. Add test services before L2/L3 tests run; add publish/SQL packaging on tagged baselines after green build/test (never a deploy step, `CON-008`). | Integrator (`.github/workflows/`), Implementer (test harness consuming services) | Test services: Elaboration I1 entry; publish packaging: Elaboration/Construction per `docs/DEPLOYMENT_STRATEGY.md` §4 |
| OA-3 | **Configuration key contract alignment:** scaffold `appsettings.json` uses top-level `Oidc` and `Ldap` (`BindAccount`) keys; SAD fixes `Authentication:Oidc` (`Issuer`, `ClientId`, `ClientSecret`, `RedirectUri`, `GroupClaimType`), `Authorization:HrGroupId`, `Directory:Ldap` (`Host`, `Port`, `UseSsl`, `BindDn`, `BindPassword`, `BaseDn`, `AttributeMap`, `TimeoutSeconds`), `ConnectionStrings:PortalDb` and `WorkerCategories:Options`. Bind options classes to SAD keys and update placeholder `appsettings.json` (placeholders only, `CON-014`). | Implementer (options binding and `appsettings.json`), Software Architect (contract authority) | Elaboration I1 when `COMP-008`/`COMP-006`/`COMP-010` are implemented |
| OA-4 | **Solution split and composition root not yet built:** `src/` contains only `Portal.Web`; SAD target adds `src/Portal.Application` (ports/services, zero ASP.NET/Npgsql dependency) and `src/Portal.Infrastructure` (EF Core/Npgsql, LDAP adapter, audit) with references `Web → Application`, `Infrastructure → Application`, `Web → Infrastructure` (composition root only). `Program.cs` still lacks OIDC/cookie auth, `HrOnly` policy, Data Protection key persistence, antiforgery and DI registrations. CI auto-syncs `Portal.sln` from `*.csproj`, so new projects are picked up automatically. | Implementer (projects, references, `Program.cs` wiring), Designer (`CLS-NNN`/`INT-NNN` placement in Design Model) | Elaboration I1 executable architecture slice |
| OA-5 | **`.editorconfig` and `Directory.Build.props` not yet in repository:** absent on `main`. Software Architect supplies the baseline content specified in Implementation View; Integrator/Implementer commits via PR and verifies `TreatWarningsAsErrors` builds clean across all projects. | Software Architect (content), Integrator / Implementer (repository commit via PR) | Elaboration I1 (per `docs/CONTRIBUTING.md`) |
| OA-6 | **`CON-014` human validation feedback intake:** real Keycloak group claim type/value (`GroupClaimType`, `HrGroupId`) and real AD `AttributeMap` / `objectGUID` formatting are unconfirmed by humans. Open gate early in Elaboration; route any mapping delta through CCM as a CR (config mapping first, never AD writes). | Infrastructure (`STK-003`) with HR (`STK-001`) execute; Project Manager tracks queue (14-day ceiling); System Analyst / Software Architect consume feedback | Feedback received before Elaboration closes |
| OA-7 | **Corporate-network browser and human usability verification path:** `NFR-001` (`< 3 s` on corporate network in current Chrome and Edge, `CON-011`) and `AC-001`–`AC-004` cannot be evidenced on hosted `ubuntu-latest` CI or by agent self-checks. Schedule corporate workstation browser path and human participants with `STK-003`/`STK-001`. | Test Manager (scheduling and mission tracking), `STK-003` / `STK-001` (environment and participants) | Path available by Construction I1 (acceptance evidence in Transition I1) |

## Traceability

| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| COMP-001 | UC-001, UC-002, UC-003, UC-004, UC-005, UC-006, UC-007, UC-008, UC-009, UC-010, UC-011, UC-012 | Realizes | — |
| COMP-001 | NFR-001, NFR-005, NFR-006 | Derives | — |
| COMP-001 | — | DependsOn | COMP-002, COMP-003, COMP-004, COMP-005, COMP-006, COMP-007, COMP-008 |
| COMP-002 | UC-001, UC-002, UC-003, UC-005 | Realizes | — |
| COMP-002 | NFR-002, NFR-003, NFR-004 | Derives | — |
| COMP-002 | — | DependsOn | COMP-006, COMP-009, COMP-010 |
| COMP-003 | UC-001 | Realizes | — |
| COMP-003 | NFR-003 | Derives | — |
| COMP-003 | — | DependsOn | COMP-002 |
| COMP-004 | UC-004 | Realizes | — |
| COMP-004 | — | DependsOn | COMP-002, COMP-006, COMP-007, COMP-009 |
| COMP-005 | UC-006, UC-007, UC-008, UC-009, UC-010 | Realizes | — |
| COMP-005 | NFR-003, NFR-004 | Derives | — |
| COMP-005 | — | DependsOn | COMP-006, COMP-009, COMP-010 |
| COMP-006 | UC-003, UC-004, UC-011 | Realizes | — |
| COMP-006 | NFR-001, NFR-003 | Derives | — |
| COMP-006 | — | DependsOn | COMP-007 |
| COMP-007 | UC-011, UC-012 | Realizes | — |
| COMP-007 | NFR-004 | Derives | — |
| COMP-007 | — | DependsOn | COMP-009, COMP-010 |
| COMP-008 | UC-001, UC-002, UC-003, UC-004, UC-005, UC-006, UC-007, UC-008, UC-009, UC-010, UC-011, UC-012 | Realizes | — |
| COMP-008 | NFR-002, NFR-005 | Derives | — |
| COMP-009 | UC-005, UC-007, UC-008, UC-009, UC-010, UC-012 | Realizes | — |
| COMP-009 | NFR-004 | Derives | — |
| COMP-009 | — | DependsOn | COMP-010 |
| COMP-010 | NFR-003, NFR-004 | Derives | — |
