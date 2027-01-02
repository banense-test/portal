# Deployment Strategy — Employee Portal (Cuba Corp)

Phase: Inception | Iteration: 1 | Owner: Deployment Manager | Status: Baseline for LCO review (milestone not yet achieved)

Upstream references: Vision, Use-Case Model (`UC-001`–`UC-012`), Supplementary Specification (`NFR-001`–`NFR-006`, `CON-001`–`CON-020`, `MECH-01`–`MECH-04`), Risk List (`R001`, `R002`), Software Architecture Document (Deployment View, ADR-001–ADR-009, `COMP-001`–`COMP-010`), Development Case, `docs/CONTRIBUTING.md`.

## 1. Deployment Mode and Deployment Unit

- **Deployment mode: Custom-built.** Employee Portal is a bespoke internal web application built for Cuba Corp and installed by Infrastructure (`STK-003`) on its existing internal Windows Server estate (`CON-007`). It is not shrink-wrapped and not downloadable: there is no installer wizard for end users, no public download channel, and no external access (`CON-010`).
- **Deployment unit: the SCM release on the release baseline.** The ConfigurationManager creates the SCM release (version tag + release record) from the baseline the Integrator tagged; its notes are the Release Notes (drafted and finalized in Transition per Development Case §5.1). The deployable binary payload attached to that release is the versioned `dotnet publish` output of `src/Portal.Web` (`net10.0`, Release configuration) plus the database migration script and configuration template.
- **Who deploys and operates:** Infrastructure deploys and operates the portal in every environment on the Windows Server estate, and exclusively owns production deployment, monitoring and patching after handover at the end of Transition (`CON-016`). Hosted SCM CI builds and tests only: it never holds production data or credentials and never deploys (`CON-008`).
- **What is never deployed by this project:** Keycloak (already running inside the corporate network, federated to AD, OIDC client already registered — `CON-004`, `CON-005`, `STK-003`), Active Directory (`CON-013`), PostgreSQL 18 engine installation (`CON-003` — Infrastructure installs it), backup tooling (`CON-018`), and any cloud resource (`CON-007`, `CON-010`).

## 2. Target User Community and Environments

### User Community

| Community | Declared Source | Access and Client Boundary |
|---|---|---|
| Cuba Corp Employees (200 people across 3 offices) | `STK-004` | Current Chrome or Edge (`CON-011`) on corporate workstations inside the corporate network (`CON-010`). Clock in/out (`UC-001`, `UC-002`), read/filter news (`UC-006`), search directory (`UC-011`). English UI (`CON-020`), AA accessibility (`NFR-006`), mandatory design reference (`CON-019`). |
| HR Administrator (HR AD group members; sponsor Laura Gómez) | `STK-001`, `NFR-005` | Same browser/client boundary. Adds HR capabilities via AD group claim only: view all clockings (`UC-003`), export CSV (`UC-004`), correct/insert clockings (`UC-005`), publish/edit/unpublish/feature news (`UC-007`–`UC-010`), assign/clear worker category (`UC-012`). Worker category never grants permissions (`NFR-005`). |
| Infrastructure team (operators) | `STK-003`, `CON-016`, `CON-018` | Operates Windows Server, IIS, PostgreSQL 18, backups, monitoring and patching; supplies real OIDC/LDAP configuration values at deployment (`CON-014`); reads audit ad hoc via direct SQL (`NFR-004`); performs real Keycloak/AD validation with HR (`CON-014`). |

### Environments

| Environment | Location / Network Zone | Identity and Directory Backend | Data | Purpose and Gate |
|---|---|---|---|---|
| Team development and automated test | Developer machines and hosted SCM CI runners (`ubuntu-latest` in `.github/workflows/ci.yml`), outside corporate runtime boundary (`CON-008`) | Team-controlled stand-ins only: in-process test OIDC issuer + test LDAP stand-in (in-memory `ILdapGateway` fake and OpenLDAP wire-level container per SAD ADR-009) (`CON-014`, `CON-015`) | Ephemeral PostgreSQL 18 test databases, created empty and migrated per run; zero production data (`CON-008`, `CON-017`) | Build, unit/integration tests, direct-SQL audit checks, offline retry fault injection. Never connects to real Keycloak or real AD (`CON-014`). |
| Pre-production / development acceptance site (Gate 1) | Internal Windows Server estate (or Infrastructure-designated pre-production IIS site on that estate), corporate network only (`CON-007`, `CON-010`) | Stand-in OIDC/LDAP configuration for team-verifiable checks; real Keycloak/AD endpoints only when configured and exercised by Infrastructure with HR (`CON-014`) | Empty or synthetic test database; no migrated Excel data (`CON-017`) | Gate 1 acceptance of the tagged release package before production installation; host for the HR-led pilot/beta feedback pass. |
| Production install site (Gate 2) | Internal Windows Server estate operated by Infrastructure (`CON-007`, `CON-016`); single IIS site + single PostgreSQL 18 instance on the same estate (`CON-003`) | Real pre-existing Keycloak (inside corporate network, `CON-005`) and real AD over LDAP/LDAPS (`CON-006`), configured by Infrastructure (`CON-014`) | Production PostgreSQL 18 database, starts empty at go-live (`CON-017`); covered by Infrastructure's verified backup practice (`CON-018`) | Live service for `STK-004` and `STK-001` during Mon–Fri 07:00–19:00 (`NFR-003`). Gate 2 install-site acceptance, then handover at end of Transition (`CON-016`). |

Deployment Model optional artifact is **not triggered** (Development Case §Optional Artifact Triggers; `get_optional_artifact_triggers` reports `fired: false`): topology is one .NET application process and one PostgreSQL 18 instance on one internal Windows Server site. The Software Architecture Document Deployment View is the topology of record; this document operationalizes packaging, configuration handover, acceptance gates and transition to Infrastructure.

## 3. Initial Deployment Topology Sketch

```plantuml
@startuml
title Initial Deployment Topology Sketch - Portal on Internal Windows Server Estate (Inception)

skinparam packageStyle rectangle
skinparam nodeStyle rectangle
skinparam componentStyle rectangle

package "Corporate Network - Intranet Only (CON-005, CON-010)" as CorpNet {

  node "Employee / HR Workstations\n200 employees, 3 offices (STK-004, STK-001)\nCurrent Chrome or Edge (CON-011)" as WS {
    artifact "Browser Runtime\nServer-rendered Razor HTML + CSS tokens (CON-019)\nclocking-retry.js on clocking page only (FR-013)\nlocalStorage: unconfirmed clocking queue only" as BrowserArt
  }

  node "Internal Windows Server Host\nOperated by Infrastructure (CON-007, CON-016)" as WinSrv {
    node "IIS Site + ASP.NET Core Module (in-process)\n.NET 10 Hosting Bundle (net10.0, CON-001)\nApp pool warm Mon-Fri 07:00-19:00 (NFR-003)" as IIS {
      artifact "Portal.Web Publish Package\nRazor Pages + REST API\nCOMP-001..COMP-010 in one process" as AppArt
      artifact "Data Protection Key Ring\nLocal ACL-protected folder\n(session cookie encryption, ADR-003)" as KeysArt
    }
    database "PostgreSQL 18 (major pinned, CON-003)\nInstalled & backed up by Infrastructure\n(CON-018 verified restore test)" as PG {
      artifact "clockings, news_items,\naudit_records, worker_categories\nNO employee attribute columns (CON-012)" as DbArt
    }
  }

  node "Keycloak Server - PRE-EXISTING EXTERNAL\nInside corporate network (CON-005)\nOperated by Infrastructure (CON-004, CON-015)\nNEVER installed or provisioned by project" as KCNode {
    artifact "OIDC Provider (federated to AD)\nClient already registered (STK-003)" as KCProv
  }

  node "Active Directory DCs - PRE-EXISTING EXTERNAL\nOperated by Infrastructure (CON-013, CON-015)\nNEVER written or administered by project" as ADNode {
    artifact "LDAP / LDAPS Directory + AD Groups\nSystem of record for employee attributes\nand HR AD group (CON-006, NFR-005)" as ADDir
  }
}

package "Outside Corporate Network - Development Toolchain Only" as DevNet {
  node "Hosted SCM Provider CI (CON-008)\nubuntu-latest runner (.github/workflows/ci.yml)" as CINode {
    artifact "CI Build + Test Jobs\ndotnet restore / build / test / publish\nNO prod secrets, NO prod data,\nNO deploy step (CON-008)" as CIPipe
  }
  node "Team-Controlled Stand-ins (CON-014, CON-015)\nDev machines and CI test jobs only" as StandinNode {
    artifact "Test OIDC Issuer Stand-in\nTest LDAP Stand-in (3 offices, empty job\ntitle/extension R001, HR/non-HR users)\nEphemeral PostgreSQL 18 test DB" as Standins
  }
}

BrowserArt --> AppArt : HTTPS 443 (intra-network only)\nRazor pages + clocking POST (NFR-001, NFR-002)
BrowserArt --> KCProv : HTTPS 443 OIDC redirect\n(intra-network, no internet link needed, CON-005)
AppArt --> KCProv : HTTPS 443 OIDC back-channel\ndiscovery / token / JWKS (CON-004)
AppArt --> ADDir : LDAP 389 / LDAPS 636\nread-only bind & search on demand\n(CON-006, CON-012, CON-013)
AppArt --> PG : TCP 5432 SQL (Npgsql)\nACID business + audit commit (NFR-004)\nport reachable from Portal host only
AppArt --> KeysArt : persist/read key ring\nacross app pool restarts

CIPipe ..> Standins : automated tests ONLY\nnever real Keycloak or real AD (CON-014)
CIPipe ..> AppArt : versioned publish package via\nSCM release tag handover to Infrastructure\n(CI never deploys, CON-008, CON-016)

note bottom of CorpNet
  No access from outside corporate network (CON-010).
  No cloud node hosts Portal, PostgreSQL, Keycloak or AD (CON-005, CON-007).
  No PWA, service worker, push notifications or client cache of directory/news (Scope Statement).
  No data migration: DB starts empty at go-live; historical Excel stays read-only archive (CON-017).
  Backups: Infrastructure existing server-backup practice only (CON-018).
end note
@enduml
```

### Nodes, Protocols and Ownership (aligned with SAD Deployment View)

| Node | Software / Artifact | Communication Paths | Owner |
|---|---|---|---|
| Employee / HR workstation | Current Chrome or Edge (`CON-011`); no install, no PWA, no service worker | Outbound HTTPS `443` to Portal IIS site and to Keycloak (OIDC redirect) | `STK-004` / `STK-001` (users); project supplies web app only |
| Portal application host (internal Windows Server) | IIS + ASP.NET Core Module (in-process), .NET 10 Hosting Bundle (`net10.0`), `Portal.Web` publish output (`COMP-001`–`COMP-010` in one process) | Inbound HTTPS `443` from corporate workstations only; outbound HTTPS `443` to Keycloak; outbound LDAP `389` / LDAPS `636` to AD; outbound TCP `5432` to PostgreSQL | Infrastructure (`STK-003`, `CON-016`) |
| PostgreSQL 18 instance (same Windows Server estate per `CON-003`) | PostgreSQL `18` (major pinned, patch floats); four entity groups only (`clockings`, `news_items`, `audit_records`, `worker_categories`) | Inbound TCP `5432` from Portal host only — not exposed to workstations or outside corporate network | Infrastructure (`CON-003`, `CON-018`) |
| Keycloak server (pre-existing, inside corporate network) | Existing Keycloak federated to AD; OIDC client already registered (`STK-003`) | HTTPS `443` browser redirect + portal back-channel discovery/token/JWKS | Infrastructure (`CON-004`, `CON-005`, `CON-015`) — never installed, provisioned or hosted by project |
| Active Directory DCs (pre-existing) | Existing AD LDAP/LDAPS and HR AD group | LDAP `389` / LDAPS `636` read-only bind and search from Portal host | Infrastructure (`CON-006`, `CON-013`, `CON-015`) — never written or administered by project |
| Hosted SCM CI runner | `.github/workflows/ci.yml` on `ubuntu-latest` with .NET 10 SDK | Outbound to SCM and NuGet only; no network path to production, real Keycloak or real AD | Integrator owns workflow (`CON-008`) |

## 4. Packaging and Hosting Decisions

These decisions resolve the hosting options left open in the SAD Deployment View ("IIS site (in-process/ANCM) or Windows Service behind IIS") and the cold-start note in SAD Size and Performance.

1. **Hosting model: IIS site with ASP.NET Core Module (ANCM) in-process on Windows Server.**
   - Rationale: runs `net10.0` natively on Infrastructure's existing Windows Server estate (`CON-001`, `CON-007`, `STK-003`); IIS/ANCM provides automatic process restart on crash and application-pool recycling (`NFR-003` fault containment without clustering); IIS terminates TLS on the corporate intranet (`CON-010`); no extra Windows Service wrapper or reverse-proxy configuration is needed.
   - Alternative not selected: Kestrel as a standalone Windows Service behind IIS reverse proxy — adds a second service lifecycle for Infrastructure to monitor with no declared benefit at 200 users. If Infrastructure standardizes on that pattern on its estate, the same framework-dependent publish folder runs under it unchanged (`Program.cs` remains hosting-agnostic).
2. **Publish mode: framework-dependent deployment (`dotnet publish src/Portal.Web -c Release`)** targeting `net10.0`.
   - Prerequisite on server: .NET 10 Hosting Bundle (runtime + ANCM) installed and patched by Infrastructure. Framework-dependent publish keeps the package small and lets Infrastructure apply .NET 10 patch updates centrally without redeploying the app (`CON-016`).
   - Self-contained single-file publish is not used: it duplicates the runtime per release and complicates Infrastructure's central patching model.
3. **Application pool settings for `NFR-003` and `NFR-001` (configured by Infrastructure, documented in handover):**
   - .NET CLR version: `No Managed Code` (standard for ASP.NET Core on IIS).
   - `startMode = AlwaysRunning` and idle timeout `0` (or scheduled recycle outside 07:00–19:00) so the first employee at 07:00 does not pay cold-start JIT cost against the `< 3 s` full page load budget (`NFR-001`). No custom warmup service or background job is introduced (SAD Process View forbids hosted background services).
   - Recycling scheduled outside Mon–Fri 07:00–19:00 where possible (`NFR-003`).
4. **Data Protection key persistence (SAD ADR-003):** ASP.NET Core Data Protection keys are persisted to a dedicated local folder on the Windows Server host (outside the publish directory so deployments never wipe it), ACL-restricted to the IIS application pool identity. This keeps session cookies valid across app pool restarts and package swaps on the single server.
5. **Static assets and browser boundary:** all CSS and the single clocking-page script (`wwwroot/js/clocking-retry.js`, `COMP-003`) are served locally from the Portal site — no CDN, no external font host, no npm runtime dependency (SAD ADR-002, `NFR-001`). Static CSS/JS may carry browser cache headers; directory and news HTML responses are never cached client-side (`CON-012`, `FR-013-R5`). No `manifest.json`, no service worker, no `Cache` API usage (Scope Statement, `FR-013-R5`).
6. **CI packaging evolution (owner: Integrator for `.github/workflows/`):** the current `.github/workflows/ci.yml` runs `dotnet restore`, `dotnet build` and `dotnet test` on `ubuntu-latest` and has no publish-artifact step yet. In Elaboration/Construction the Integrator adds a `dotnet publish src/Portal.Web -c Release` packaging step (and upload of the publish archive + generated SQL migration script as a workflow/release artifact on tagged baselines) **after** green build and test. This adds packaging only: CI still holds no production secrets or data and never deploys (`CON-008`).

## 5. Configuration and Secrets Handover (`CON-014`)

Committed `appsettings.json` carries **placeholder values only** (`CON-014`). Real values are inserted by Infrastructure at deployment through environment-specific configuration outside source control (IIS environment variables on the site/app pool, or an `appsettings.Production.json` file placed on the server by Infrastructure and excluded from the publish overwrite). Configuration keys follow the SAD Stand-in and Configuration Boundary:

| Configuration Key | Purpose | Supplied By | Constraint |
|---|---|---|---|
| `Authentication:Oidc:Issuer` | Keycloak realm issuer URL inside corporate network | Infrastructure (`CON-014`) | Intra-network URL only (`CON-005`); never a cloud/public issuer |
| `Authentication:Oidc:ClientId` | OIDC client identifier (client already registered per `STK-003`) | Infrastructure (`CON-014`) | Placeholder in repo |
| `Authentication:Oidc:ClientSecret` | OIDC client secret | Infrastructure (`CON-014`) | Never committed, never in CI (`CON-008`, `CON-014`) |
| `Authentication:Oidc:RedirectUri` | Portal callback URL on the internal HTTPS site | Infrastructure (`CON-014`) | Must match the redirect URI on the already-registered Keycloak client; if the production URL differs from the registered one, Infrastructure adjusts the existing client registration — project ships zero Keycloak provisioning scripts (`CON-004`) |
| `Authentication:Oidc:GroupClaimType` | Claim carrying AD group membership (e.g. `groups`) | Infrastructure, verified in `CON-014` human validation | Confirmed against real Keycloak token claims by Infrastructure + HR (`NFR-005-R1`) |
| `Authorization:HrGroupId` | Exact HR AD group identifier/name matched in group claims | Infrastructure with HR (`NFR-005`) | Only input to two-level authorization; worker category never used (`NFR-005-R4`) |
| `Directory:Ldap:Host`, `Port`, `UseSsl` | AD domain controller LDAP/LDAPS endpoint | Infrastructure (`CON-014`) | LDAPS (`636`) preferred where Infrastructure enables it; LDAP `389` only inside corporate network |
| `Directory:Ldap:BindDn`, `BindPassword` | Read-only LDAP bind account | Infrastructure (`CON-014`) | Read-only account; portal never writes to AD (`CON-013`) |
| `Directory:Ldap:BaseDn` | Search base DN covering the 3 offices | Infrastructure (`CON-014`) | Placeholder in repo |
| `Directory:Ldap:AttributeMap` | LDAP attribute names for `name`, `jobTitle`, `department`, `office`, `email`, `extension`, `adUserId` | Infrastructure with HR, verified in `CON-014` validation | Isolates `R001` attribute-name differences to configuration, never code changes or AD schema changes (`CON-013`) |
| `Directory:Ldap:TimeoutSeconds` | LDAP connect/read timeout bound (default `2` per SAD) | Infrastructure (default from package) | Keeps directory failures inside `NFR-001` budget with "no connection" message |
| `ConnectionStrings:PortalDb` | Npgsql connection string to PostgreSQL 18 | Infrastructure (`CON-003`, `CON-014`) | Pooled; least-privilege portal DB account; TCP `5432` reachable from Portal host only |
| `WorkerCategories:Options` | Worker category option list (initial `Full-time`, `Part-time`, `Contractor`, `Intern` from `CON-019`) | Package default; changes via CR | Reference data only; never authorization (`NFR-005`) |

Cookie and HTTPS baseline (SAD Quality / ADR-003): HTTPS only on the Portal site binding (TLS certificate provisioned by Infrastructure on the internal Windows Server, `CON-016`); session cookie `Secure`, `HttpOnly`, `SameSite=Lax`; antiforgery tokens on POSTs; OIDC authorization-code flow with PKCE. No inbound firewall rule exposes the site outside the corporate network (`CON-010`).

## 6. Database Schema, Migration and Backup Boundaries

- **Engine:** PostgreSQL `18` (major pinned, patch level floats) installed and operated by Infrastructure on the same internal Windows Server estate (`CON-003`).
- **Schema deployment:** schema changes ship as versioned EF Core migrations (`COMP-010`, SAD ADR-008). Each release package includes an **idempotent SQL migration script generated from those migrations** so Infrastructure applies schema changes with its standard PostgreSQL tooling before starting the new application version — no .NET SDK or EF CLI required on the production server. Migrations within a release are additive/backward-compatible with the previous application version so application-package rollback does not require destructive database rollback.
- **No data migration (`CON-017`):** the production database starts empty at go-live and records clockings from go-live onwards. Zero historical Excel rows are imported; historical Excel sheets remain on the shared drive as a read-only archive. No seed clockings, no employee table, no sync job (`CON-012`, `CON-017`).
- **Audit readability (`NFR-004`):** audit rows live in `audit_records` with clear action type, author, timestamp, and (clocking correction/insertion only) previous value and reason columns. There is no in-portal audit screen and no automated purge job. Handover material (User Documentation by TechnicalWriter, referenced in Release Notes) includes example read-only SQL queries for HR and Infrastructure.
- **Backups (`CON-018`):** covered entirely by Infrastructure's existing server-backup practice in restorable form, confirmed in writing with a verified restore test before go-live. This project delivers **no** backup design, backup scripts, backup schedule or restore procedure.

## 7. Two-Gate Acceptance and Human Validation

Final site tests must be formalities: behavior is proven first by automated stand-in tests on hosted CI and then at Gate 1 before the production install site is touched. Two distinct acceptance gates apply.

```plantuml
@startuml
title Deployment, Two-Gate Acceptance and Handover Flow (CON-008, CON-014, CON-016, CON-017, CON-018)

|Hosted SCM CI (Integrator owns workflow)|
start
:Build and test Release configuration on hosted CI\nagainst stand-ins and ephemeral PostgreSQL 18 (CON-008, CON-014);
if (All automated tests green?) then (no)
  :Block release; fix via Change Request;
  stop
else (yes)
endif
:Produce versioned Portal.Web publish package\n(dotnet publish -c Release, net10.0) and attach to\nSCM release tag created by ConfigurationManager\nfrom Integrator-tagged release baseline;
note right
  CI never holds production secrets or data
  and never deploys (CON-008).
  Release Notes (Transition) accompany the tag.
end note

|Infrastructure (STK-003)|
:Receive SCM release tag, publish package,\nconfig template and Release Notes;
:Confirm prerequisites on internal Windows Server estate:\n.NET 10 Hosting Bundle, PostgreSQL 18 (CON-003),\nIIS site + HTTPS certificate, ACL-protected Data Protection folder,\nexisting backup coverage with verified restore test (CON-018);
:Insert real configuration values from secure store\n(OIDC issuer/client/secret/redirect, HrGroupId, LDAP host/bind/baseDn/\nAttributeMap, PortalDb connection string, WorkerCategories:Options)\noverriding committed placeholders (CON-014);
:Apply versioned EF Core migrations to empty PostgreSQL 18 DB\n(NO Excel import, NO seed clockings - CON-017);
:Deploy publish package to IIS site and start application pool\n(warm during Mon-Fri 07:00-19:00, NFR-003);

|Gate 1 - Development / Pre-Production Site Acceptance|
:Run smoke and use-case checks on pre-production site\nwith stand-in or Infrastructure-approved test configuration\n(never team access to real AD writes - CON-013, CON-014);
:Verify UC-001..UC-012 against stand-ins, NFR-001 < 3 s page load,\nNFR-002 < 1 s clocking, FR-013 5-min retry and idempotency,\nNFR-004 direct-SQL audit rows, NFR-005 two-level authz,\nNFR-006 AA accessibility and CON-019/CON-020 UI;
if (Gate 1 passed?) then (no)
  :Rollback to previous package / fix via CR and redeploy;
  stop
else (yes)
endif

|Human Validation - Infrastructure (STK-003) with HR (STK-001)|
:Validate against REAL Keycloak and REAL AD\n(CON-014 human validation; feedback before Elaboration close\nfor architecture, and repeated on release candidate before go-live);
:Confirm OIDC login redirect, HR AD group claim mapping (NFR-005),\nLDAP attribute names and 3-office values incl. empty job title/extension (R001);
if (Real-system validation passed?) then (no)
  :Adjust configuration mapping via Change Request\n(never write to AD, CON-013) and re-validate;
  stop
else (yes)
endif

|Gate 2 - Production Install-Site Acceptance|
:Deploy tagged release package to production IIS site\non internal Windows Server estate (CON-007);
:Verify production smoke checks during Mon-Fri 07:00-19:00 window:\nemployee clock in/out (AC-001), HR publish news (AC-002),\ndirectory lookup < 10 s (AC-003), CSV export format (FR-004),\nno external network reachability (CON-010);
if (Gate 2 passed?) then (no)
  :Restore previous application package (DB schema backward-compatible);\nescalate to Change Control Manager;
  stop
else (yes)
endif

|Transition Handover (end of Transition, CON-016)|
:Hand over to Infrastructure: deployment package, configuration keys,\nRelease Notes, User Documentation (TechnicalWriter), direct-SQL audit\nread queries (NFR-004), monitoring/log locations and patching ownership;
:HR Director (STK-001) communicates go-live and Excel retirement\nfor new clockings (R002 mitigation, BG-002, CON-017);
:Development team exits production operation permanently (CON-016);
stop
@enduml
```

### Gate Criteria

| Gate | Where and Who | Entry Criteria | Acceptance Checks (Pass Criteria) | On Failure |
|---|---|---|---|---|
| **Gate 1 — Development / Pre-Production Site Acceptance** | Pre-production IIS site on internal Windows Server estate. Executed by Infrastructure (`STK-003`) with Test/Deployment verification evidence from the team (team verifies against stand-ins only, `CON-014`). | Green hosted CI build + test on the release baseline (`CON-008`); SCM release tag and publish package produced; PostgreSQL 18 test/pre-prod DB migrated empty (`CON-017`); placeholder or stand-in config in place. | 1. All `UC-001`–`UC-012` scenarios pass against stand-in OIDC/LDAP and PostgreSQL 18.<br>2. `NFR-001` full page load `< 3 s` measured in current Chrome and Edge (`navigationStart` to usable page incl. clocking script), `NFR-002` online clock POST `< 1 s`.<br>3. `FR-013`/`AC-005`: retry succeeds at 4m59s with original `t_press`; stops permanently at `>= 5 min` even after reload; duplicate `K` yields 1 row; directory/news offline show "no connection" with zero local cache.<br>4. `NFR-004`: direct-SQL audit checks pass (author+timestamp on news/category; who/when/previous value/reason on clocking correction/insertion only; atomic rollback leaves 0 orphan rows).<br>5. `NFR-005`: non-HR gets `403` on all HR endpoints; category change never alters permissions.<br>6. `FR-004` CSV golden checks (8 columns/order, `Europe/Madrid`, `HH:mm`, 2-decimal `HoursWorked` from exact instants, empty clock-out fields, `Y`/`N` `Corrected`).<br>7. `FR-009`/`FR-010`: unpublish retains row; at most one featured item under concurrency.<br>8. `NFR-006`/`CON-019`/`CON-020`: AA contrast, visible focus, `>= 40px` targets, keyboard-only pass, design tokens match, English text. | Do not proceed to production. Fix via Change Request (`docs/CONTRIBUTING.md`), rebuild and re-run Gate 1 on the new tag. |
| **Human Real-System Validation (`CON-014`)** | Real Keycloak and real AD, inside corporate network. Performed **only by people**: Infrastructure (`STK-003`) with HR (`STK-001`), outside team execution. | Stand-in suite green; configuration checklist (Section 5) and test script handed to Infrastructure/HR. First pass feedback due **before Elaboration closes**; release-candidate pass before Gate 2. | Real OIDC login redirect and token validation succeed with no internet link (`CON-005`); HR AD group claim maps to `HrGroupId` (`NFR-005`); LDAP `AttributeMap` returns the 7 `FR-011` fields across all 3 offices; entries with empty job title/extension render `—` without errors (`R001`); zero AD writes observed (`CON-013`). | Configuration mapping deltas applied via Change Request (never code hard-coding, never AD writes). Human gate carries estimate **NONE** and **14-day queue-time ceiling** (Risk List): at ceiling the process suspends and PM escalates via `ask_stakeholder`. Keycloak/AD availability itself is Infrastructure's domain, not a project risk (`CON-015`). |
| **Gate 2 — Production Install-Site Acceptance** | Production IIS site + production PostgreSQL 18 on internal Windows Server estate. Executed by Infrastructure (`STK-003`) with HR (`STK-001`) sign-off; Development Manager records verdict in Release Notes. | Gate 1 passed on the same tagged package; human real-system validation passed on release candidate; Infrastructure written backup confirmation + verified restore test (`CON-018`); real config values inserted by Infrastructure (`CON-014`); TLS binding active; app pool warm settings applied. | Formal smoke verification during Mon–Fri 07:00–19:00 (`NFR-003`):<br>1. Employee clocks in/out unaided (`AC-001`) and sees confirmation `< 1 s` (`NFR-002`).<br>2. HR publishes a news item unaided (`AC-002`) and audit row is visible via direct SQL (`NFR-004`).<br>3. Employee finds a colleague's phone/email `< 10 s` (`AC-003`).<br>4. HR exports current-month CSV matching `FR-004` exactly.<br>5. Page loads `< 3 s` on corporate network (`NFR-001`).<br>6. Site unreachable from outside corporate network (`CON-010`); login works with internet link disconnected (`CON-005`).<br>7. Database contains zero migrated Excel rows (`CON-017`). | Roll back IIS site to previous release package folder (schema is backward-compatible); restore service within the working window; raise defect CR with `severity:*` via Change Control Manager. |

## 8. Beta / Pilot Feedback Program (Transition)

Beta testing is a structured deployment feedback mechanism, not a substitute for QA and not a source of undeclared scope. It runs in Transition after Gate 1 and human real-system validation, before or alongside initial production rollout, on Infrastructure-operated infrastructure (team never connects to real Keycloak/AD, `CON-014`).

- **Participants:** selected by HR Director (`STK-001`): HR AD group members (to exercise `UC-003`–`UC-005`, `UC-007`–`UC-010`, `UC-012`) plus employee representatives from each of the 3 offices (`STK-004`, non-HR employees included) to exercise `UC-001`, `UC-002`, `UC-006`, `UC-011` and offline retry `FR-013`. Group size per office is set by `STK-001` within the 200-employee community.
- **Feedback mechanism and pipeline:**
  1. HR Director (`STK-001`) collects pilot observations through a single structured channel (short form or direct report to PM/HR sponsor covering task attempted, expected vs. observed result, browser Chrome/Edge, office, and timestamp).
  2. Project Manager / Deployment Manager triages each item against declared scope:
     - Defect in declared behavior → SCM issue with `change-request` + `nature:defect` + `severity:*` labels per `docs/CONTRIBUTING.md`, routed to Change Control Manager.
     - Request for new functionality or changed business rule → Change Request to Change Control Manager; never absorbed silently into the release.
     - AD data gaps (missing job title/extension in real AD, `R001`) → reported to Infrastructure to fix **in AD** (`CON-013`); portal never writes them back.
  3. Only CRs approved by the Change Control Manager (`cr:approved` + `assigned:<role>`) are implemented; fixes go through CI, Gate 1 re-verification and then Gate 2.
- **Success criteria to exit pilot / proceed to full go-live:**
  - `AC-001`: pilot employees clock in/out without HR or developer help.
  - `AC-002`: HR pilot users publish news without technical assistance.
  - `AC-003`: colleague phone/email found in `< 10 s`.
  - `AC-004`: `>= 80%` of pilot employees complete at least one clocking with no prior training (leading indicator for `BG-003`).
  - `AC-005`: simulated/observed network interruption up to 5 minutes loses zero clocking presses; beyond 5 minutes employee correctly reports to HR.
  - Zero open `severity:blocker` or `severity:critical` defects; `NFR-001` and `NFR-002` thresholds met on the corporate network.

## 9. Cutover, Rollback, Migration and Post-Launch Handover

- **Cutover (`CON-017`, `R002`, `BG-002`):** scheduled by Infrastructure (`STK-003`) with HR Director (`STK-001`) inside the Mon–Fri 07:00–19:00 availability window (`NFR-003`), avoiding shift-change clocking peaks. At go-live, HR Director communicates that new clockings are recorded only in Employee Portal (`BG-002`) while historical Excel sheets stay on the shared drive as a read-only archive (`CON-017`). No parallel Excel entry period is mandated by the software; adoption communication is HR's action (`R002` mitigation in Risk List).
- **Rollback strategy:**
  - Application: Infrastructure keeps the previous tagged publish folder on the Windows Server host and repoints the IIS site (or swaps deployment directory) to the previous version, then recycles the app pool. Data Protection key ring persists outside the publish folder so existing session cookies survive rollback.
  - Database: because release migrations are additive/backward-compatible, application rollback does not drop or rewrite clocking, news or audit data. Destructive down-migrations are never run as a rollback step.
  - Data restore (only for infrastructure-level disaster): executed solely by Infrastructure under its existing backup practice (`CON-018`), never by the development team.
- **Monitoring, logging and patching after handover (`CON-016`):**
  - Application emits standard .NET structured logs (`ILogger`) to Windows Event Log and/or local log files on the Windows Server host (SAD Deployment View); no external APM, cloud logging or telemetry endpoint is introduced (`CON-007`, `CON-010`).
  - Infrastructure monitors IIS site/app pool health, PostgreSQL 18 service health, disk space and Windows Event Log errors during Mon–Fri 07:00–19:00 (`NFR-003`).
  - Infrastructure applies Windows/IIS patches, .NET 10 Hosting Bundle patches, and PostgreSQL 18 patch updates (major stays `18`, `CON-003`) under its normal change schedule, preferably outside 07:00–19:00.
  - **Handover boundary:** development team hands over at the **end of Transition** and does not run, monitor, patch or deploy production afterwards (`CON-016`). Handover package to Infrastructure comprises: SCM release tag + publish archive, SQL migration script, configuration key checklist (Section 5), Release Notes (with known issues, BOM summary and acceptance verdicts), User Documentation (TechnicalWriter — employee/HR instructions plus direct-SQL audit read examples and "report to HR beyond 5 minutes" guidance per `FR-013`/`AC-005`), and this strategy.

## 10. Deployment Constraints and Risks

| ID / Source | Constraint or Risk | Impact on Deployment | Mitigation / Boundary |
|---|---|---|---|
| `CON-001`, `CON-002`, `CON-007` | .NET 10 (`net10.0`), Razor Pages + REST, internal Windows Server only | Runtime and hosting fixed; no Linux container or cloud deployment of the portal | Framework-dependent `net10.0` publish on IIS with .NET 10 Hosting Bundle on internal Windows Server |
| `CON-003` | PostgreSQL 18 major pinned, patch floats, on same Windows Server estate | DB engine installed and patched by Infrastructure, not by app installer | Ship SQL migration script only; verify integration tests against PostgreSQL 18 |
| `CON-004`, `CON-005`, `CON-015` | Keycloak pre-existing inside corporate network; never deployed/provisioned by project; availability owned by Infrastructure | Keycloak appears in topology strictly as external consumed node inside corporate network; login must work with no internet link | OIDC client config only; zero Keycloak scripts/realm work; never place Keycloak in a cloud node |
| `CON-006`, `CON-012`, `CON-013` | Directory read live from AD over LDAP; no local employee copy or sync; never write to AD | Portal DB holds only `ad_user_id → worker_category` about a person; directory/CSV depend on live LDAP | Read-only bind account; `AttributeMap` in config; "no connection" on LDAP failure with no stale cache; clock press path uses OIDC claims and does not call LDAP (SAD Fault Containment) |
| `CON-008` | Hosted SCM CI builds/tests only; no prod secrets/data; never deploys | Release package reaches Infrastructure via SCM release artifact/tag handover, not CI push to server | CI workflow has no deploy step and no production credentials; Infrastructure deploys |
| `CON-010`, `CON-011` | No access outside corporate network; current Chrome and Edge | IIS binding/firewall restricted to intranet; UI verified on Chrome and Edge | Gate 1 and Gate 2 verify intranet-only reachability and Chrome/Edge behavior |
| `CON-014` | Stand-in-only team integration; placeholder config; human real Keycloak/AD validation by Infrastructure + HR | Team cannot self-certify real AD/Keycloak behavior; real config inserted only by Infrastructure | Placeholder `appsettings.json`; config checklist; human validation gate before Elaboration close and before Gate 2; 14-day queue ceiling (estimate NONE) |
| `CON-016` | Infrastructure operates production after handover at end of Transition | Packaging, config and docs must let Infrastructure deploy and run without developers | IIS in-process hosting, externalized config, Event Log/`ILogger` diagnostics, complete handover BOM |
| `CON-017` | No data migration; portal starts empty; historical Excel read-only archive | No ETL/import tooling built or run at cutover | Empty DB migration only; HR communication retires Excel for new clockings (`BG-002`) |
| `CON-018` | Backups via Infrastructure's existing practice with written confirmation and verified restore test | Project ships zero backup/restore tooling | Written confirmation + verified restore test required before Gate 2 |
| `CON-019`, `CON-020`, `NFR-006` | Mandatory design reference, English UI, AA accessibility | Visual/accessibility regressions block acceptance even if backend works | Gate 1 checks tokens, AA contrast, focus, `>= 40px` targets, keyboard-only and English strings |
| `NFR-001`, `NFR-002`, `NFR-003` | `< 3 s` full page load, `< 1 s` clock operation, Mon–Fri 07:00–19:00 availability with intra-network fault tolerance | Cold start, external CDN calls or per-request IdP/LDAP calls would break targets | App pool `AlwaysRunning` / idle timeout `0`; local static assets; local cookie auth; no LDAP on clock press; single-node auto-restart (no clustering) |
| `R001` (Significant, exposure 9) | AD job title/extension inconsistently filled across 3 offices | Directory shows gaps or wrong attribute mapping in production | Stand-in fixtures with empty job title/extension; `—` rendering without dropping entries; configurable `AttributeMap`; human validation with Infrastructure + HR; missing AD values fixed in AD by Infrastructure (`CON-013`) |
| `R002` (Moderate, exposure 6) | Employees keep using Excel out of habit | Threatens `BG-002` (100% Excel elimination for new clockings) and `BG-003` (80% adoption in 3 months) | Prominent clock button per `CON-019`, `AC-001`/`AC-004` verification, offline retry `AC-005`, pilot feedback pass, HR Director go-live communication (`STK-001`) |

## 11. Bill of Materials (BOM) Summary

Lock files and `.csproj` version pins in the repository are the authoritative package BOM. This table summarizes the deliverables that make up a release and the Infrastructure-supplied prerequisites; Release Notes in Transition carry the release-specific BOM inline.

### Project-Supplied Release Deliverables

| Deliverable | Form / Source | Produced By | Phase Available |
|---|---|---|---|
| SCM release (tag + release record) | Tagged release baseline on SCM; notes are Release Notes | ConfigurationManager (from Integrator-tagged baseline) | Transition (release baseline tags per branching strategy) |
| Portal application publish package | `dotnet publish src/Portal.Web -c Release` framework-dependent archive (`net10.0`): Razor Pages, REST API, `wwwroot` CSS + `clocking-retry.js`, `COMP-001`–`COMP-010` | CI packaging step (Integrator workflow) attached to SCM release | Elaboration/Construction packaging; release-tagged in Transition |
| Database migration script | Idempotent SQL generated from EF Core migrations (`COMP-010`) | Build/release packaging | With each release candidate |
| Configuration template and key checklist | Placeholder `appsettings.json` (in publish package) + Section 5 table | Deployment Manager (strategy) / Implementer (template) | Inception baseline; evolved per release |
| Release Notes | Canonical artifact `Release Notes` (features by UC, known issues, upgrade/migration notes, BOM inline, acceptance verdicts, lessons learned) | Deployment Manager | Transition only (DC §5.1) |
| User Documentation | Canonical artifact `User Documentation` (English employee/HR guide, `FR-013` >5 min rule, AD attribute fix path via Infrastructure, direct-SQL audit read examples) | TechnicalWriter (read by Deployment Manager before production deployment) | Per DC phase schedule, finalized by Transition |
| Deployment strategy | `docs/DEPLOYMENT_STRATEGY.md` (this document) | Deployment Manager | Inception baseline, evolved in Elaboration/Transition |

### Runtime Package Pins (from SAD Technology Stack — `net10.0` compatible)

| Package | Pinned Version | Shipped in Production Publish? |
|---|---|---|
| `Microsoft.AspNetCore.Authentication.OpenIdConnect` | `10.0.16` | Yes (`COMP-008`) |
| `Npgsql.EntityFrameworkCore.PostgreSQL` (brings `Npgsql` `>= 10.0.4`, EF Core `10.0.x`) | `10.0.4` | Yes (`COMP-010`) |
| `System.DirectoryServices.Protocols` | `11.0.1` | Yes (`COMP-006` LDAP adapter) |
| ASP.NET Core shared framework (`Microsoft.AspNetCore.App`) | `10.0.x` via .NET 10 Hosting Bundle | Provided by server Hosting Bundle (Infrastructure) |
| `Microsoft.AspNetCore.Mvc.Testing` (`10.0.16`), `xunit.v3` (`4.0.4`), `Microsoft.NET.Test.Sdk` (`18.13.0`) | As pinned in SAD | No — test projects only, never deployed |

### Infrastructure-Supplied Prerequisites (Not Shipped by Project)

- Internal Windows Server host with IIS and **.NET 10 Hosting Bundle** (`net10.0` runtime + ANCM), patched by Infrastructure (`CON-001`, `CON-007`, `CON-016`).
- **PostgreSQL 18** instance on the same Windows Server estate, with TCP `5432` reachable from Portal host only (`CON-003`).
- Internal **TLS certificate** and HTTPS `443` binding for the Portal site (`CON-010`, SAD Deployment View).
- Pre-existing **Keycloak** inside corporate network with registered OIDC client (`CON-004`, `CON-005`, `STK-003`) and pre-existing **Active Directory** with read-only LDAP bind account and HR AD group (`CON-006`, `CON-013`, `NFR-005`).
- Existing **server-backup coverage** confirmed in writing with verified restore test (`CON-018`).
