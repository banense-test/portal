## Document Control

Phase: Inception
Status: Draft for LCO review
Milestone Target: Lifecycle Objectives (LCO) — end-of-Inception milestone (not yet achieved)

## Tailoring Overview

This Development Case is an override delta over the IARI DC baseline. It never redefines the 26-role roster, the 16 CORE artifacts, primary ownership, or the canonical intensity matrix. All tailoring on Portal is achieved through baseline activation switches and thin plug-ins (procedural guidance and templates); no structural plug-in is applied.

### Organization and Context Assessment (S1 Baseline)

| Dimension | Observed fact (source) | Process consequence |
|---|---|---|
| Product and scale | Internal employee portal for Cuba Corp: 200 employees across 3 offices (Vision, STK-004). | Lightweight ceremony; no enterprise governance bodies (no CCB board beyond the Change Control Manager workflow, no Architecture Review Board). |
| Declared functional scope | 13 functional requirements: clocking (FR-001, FR-002, FR-013), HR clocking administration and CSV export (FR-003, FR-004, FR-005), news (FR-006 to FR-010), directory and worker category (FR-011, FR-012). | Use-case driven delivery organized around these declared processes; cross-cutting concerns (OIDC login, audit, authorization) stay in Supplementary Specification and SAD, never as standalone UCs. |
| Business process character | Automates three existing administrative tasks currently done with Excel sheets, mass emails and a PDF (Vision). It does not re-engineer or orchestrate a cross-department business process with business workers and business entities. | `business-process-led = false` → Business Modeling discipline INACTIVE; Business Process Analyst does not work. |
| Real-time character | Web request/response portal with a 5-minute client retry window (FR-013) and soft response-time targets (NFR-001, NFR-002). No hard deadlines, no concurrent event-driven control loops, no signal/capsule architecture. | `real-time-system = false` → Capsule Designer stage is not engaged (per IARI Development Process rule). |
| Greenfield vs. existing system | New build on an empty database (CON-017: no data migration); not built on an existing software system. | Discovery discipline INACTIVE per baseline activation rule; Software Archaeologist does not work. |
| External dependencies | Keycloak (OIDC) and Active Directory (LDAP) are already operated by Infrastructure (STK-003, CON-004, CON-006, CON-013). Team works only against stand-ins (CON-014). | Stand-in integration thin plug-in; human validation against real Keycloak/AD is performed by Infrastructure with HR and feeds back before Elaboration closes (CON-014). |
| UI authority | Custom design `docs/inputs/employee-portal-design.html` is mandatory and authoritative (CON-019); UI language English (CON-020); accessibility AA (NFR-006). | UI conformance thin plug-in; User-Interface Prototype optional trigger NOT fired because the authoritative design already exists. |
| Platform and hosting | .NET 10 backend (CON-001), Razor Pages with page-level JavaScript and no SPA (CON-002), PostgreSQL 18 (CON-003), internal Windows Server (CON-007), hosted SCM CI for build/test only (CON-008). | Single-node internal deployment topology documented as a section in SAD; Deployment Model optional trigger NOT fired. |
| Stakeholder decision model | HR Director (STK-001) is sponsor with advance risk acceptance under declared conditions; Software Engineer (STK-002) clarifies engineering doubts; Infrastructure (STK-003) operates AD, Keycloak and production; milestone confirmation belongs to the Management Reviewer. | Human gates are bounded as risks in the Risk List (ceiling 14 days queue time, never forecast as work); no role other than Management Reviewer asks milestone confirmation. |
| Process maturity and measurement | AI agent roles execute disciplines; stakeholder declared no token budget or cap (CON-009). | Canonical intensity matrix confirmed unchanged; measurement policy tracks tokens and the two clocks (agent time vs. human queue time) without setting a token cap. |

### Process Configuration Architecture

```plantuml
@startuml
title Process Configuration Architecture - Portal (Inception, Iteration 1)

package "RUP Process Library" as RUP {
  [RUP Disciplines and Workflows] as RUP_WF
  [RUP Artifact Templates] as RUP_TPL
}

package "IARI DC Baseline (fixed, never redefined)" as BASE {
  [26 Active Roles\nPrimary Ownership Fixed] as BASE_ROLES
  [16 CORE Artifacts\nAlways Produced] as BASE_CORE
  [6 OPTIONAL Artifacts\nSection 5.2 Triggers] as BASE_OPT
  [Canonical Intensity Matrix\nPer Phase (LAW)] as BASE_INT
  [Discipline Activation Rules] as BASE_DISC
}

package "Project Tailoring (baseline switches + thin plug-ins only)" as PROJ {
  [Switch: business-process-led = false\nBusiness Modeling INACTIVE] as SW_BM
  [Fact: real-time-system = false\nCapsule Designer stage not engaged] as SW_RT
  [All 6 Optional Triggers\nNOT TRIGGERED] as SW_OPT
  [Thin Plug-in: Stand-in Integration\nand Human Validation (CON-014)] as TP_STANDIN
  [Thin Plug-in: Mandatory UI Design\nConformance (CON-019, NFR-006)] as TP_UI
  [Thin Plug-in: Direct-SQL Audit\nVerification (NFR-004)] as TP_AUDIT
  [Thin Plug-in: Offline Clocking\nRetry Verification (FR-013)] as TP_OFFLINE
  [Measurement Policy: no token cap\n(CON-009), two clocks kept apart] as TP_MEAS
}

package "Referenced Paths and Repository Documents (by path and owner)" as REFS {
  [.github/workflows/\nOwner: Integrator] as REF_CI
  [.editorconfig\nOwner: Software Architect] as REF_LINT
  [docs/BRANCHING_STRATEGY.md\nOwner: Configuration Manager] as REF_BR
  [docs/DEPLOYMENT_STRATEGY.md\nOwner: Deployment Manager] as REF_DEP
  [docs/CONTRIBUTING.md\nOwner: Process Engineer] as REF_CONTRIB
  [docs/inputs/employee-portal-design.html\nDeclared input (CON-019)] as REF_UI
}

RUP_WF --> BASE_DISC
RUP_TPL --> BASE_CORE
BASE_DISC --> SW_BM
BASE_DISC --> SW_RT
BASE_OPT --> SW_OPT
BASE_INT --> TP_MEAS : confirmed unchanged
BASE_ROLES --> SW_BM
BASE_ROLES --> SW_RT
BASE_CORE --> SW_OPT

TP_STANDIN --> REF_CI : build and test only (CON-008)
TP_STANDIN --> REF_BR
TP_STANDIN --> REF_DEP
TP_UI --> REF_UI
TP_UI --> REF_LINT
TP_MEAS --> REF_CONTRIB
TP_AUDIT --> REF_CONTRIB
TP_OFFLINE --> REF_CONTRIB

note bottom of PROJ
  No structural plug-in alters the 26-role roster,
  the 16 CORE artifacts, primary ownership, or the
  canonical intensity matrix. All tailoring is by
  baseline activation switches and thin plug-ins.
end note
@enduml
```

## Disciplines and Intensity

Discipline intensity per phase is **per canonical matrix** of the IARI DC baseline (Business Modeling High/High/Low/Minimal; Requirements Critical/High/Medium/Low; Analysis & Design Medium/Critical/High/Low; Implementation Medium/Medium/Critical/Medium; Test Low/Medium/Critical/High; Deployment Low/Low/Medium/Critical; Configuration & Change Management Medium/Medium/High/Medium; Project Management High/Medium/High/Medium; Environment High/Medium/Low/Low). No intensity deviation is requested or self-granted.

| Discipline | Activation delta | Reason |
|---|---|---|
| Business Modeling | **INACTIVE** in all phases (`business-process-led = false`). | Portal automates three internal administrative tasks (clocking, news, directory lookup) for 200 employees without re-engineering a cross-functional business process or defining business-worker workflows. Business context is already fully declared in Vision, FR-001 to FR-013 and NFR-001 to NFR-006. Business Process Analyst does not take a turn. |
| Discovery | **INACTIVE** (baseline activation rule, restated for clarity only — not a project override). | Greenfield system, not built on an existing software system; Software Archaeologist does not work. |
| Requirements, Analysis & Design, Implementation, Test, Deployment, Configuration & Change Management, Project Management, Environment | ACTIVE per baseline (always active). | No change. |

```plantuml
@startuml
title Tailoring Departures - Disciplines, Optional Triggers, and Tool References

package "Discipline Activation Deltas" as DISC_PKG {
  class "Business Modeling" as BM {
    activation = INACTIVE
    reason = "business-process-led = false"
  }
  class "Discovery" as DISC {
    activation = INACTIVE (baseline rule)
    reason = "greenfield build, not built on an existing system"
  }
}

package "Roles Affected by Activation Switches (roster of 26 unchanged)" as ROLE_PKG {
  class "BusinessProcessAnalyst" as BPA {
    in 26-role roster
    does not work when business-process-led = false
  }
  class "CapsuleDesigner" as CD {
    in 26-role roster
    stage not engaged when real-time-system = false
  }
  class "SoftwareArchaeologist" as SA {
    in 26-role roster
    does not work when Discovery is inactive
  }
}

package "Optional Artifact Triggers (all 6 NOT TRIGGERED)" as OPT_PKG {
  class "Glossary" as OPT_G {
    fired = false
  }
  class "Architectural Proof-of-Concept" as OPT_POC {
    fired = false
  }
  class "Data Model" as OPT_DM {
    fired = false
  }
  class "Deployment Model" as OPT_DEP {
    fired = false
  }
  class "User-Interface Prototype" as OPT_UIP {
    fired = false
  }
  class "Test Plan" as OPT_TP {
    fired = false
  }
}

package "Tool and Guideline References (path + owner, never state)" as REF_PKG {
  class "ToolReference" as TCR {
    path : string
    ownerRole : string
  }
  class ".github/workflows/" as T_CI
  class ".editorconfig" as T_LINT
  class "docs/BRANCHING_STRATEGY.md" as T_BR
  class "docs/DEPLOYMENT_STRATEGY.md" as T_DEP
  class "docs/CONTRIBUTING.md" as T_CONTRIB
  class "docs/inputs/employee-portal-design.html" as T_UI
}

BM --> BPA : deactivates work of
DISC --> SA : deactivates work of
CD ..> BM : independent switch\n(real-time-system = false)

TCR <|-- T_CI
TCR <|-- T_LINT
TCR <|-- T_BR
TCR <|-- T_DEP
TCR <|-- T_CONTRIB
TCR <|-- T_UI

note right of OPT_G
  Plain intranet vocabulary; categories fixed
  by FR-006 (General, HR, IT, Events).
end note
note right of OPT_POC
  No empirical PoC risk declared; R001 is retired
  by stand-in tests + human validation (CON-014).
end note
note right of OPT_DM
  Few entities (clockings, news, audit, category
  map); no migration (CON-017); inline in Design Model.
end note
note right of OPT_DEP
  Single internal Windows Server site + single
  PostgreSQL instance (CON-003, CON-007); SAD section.
end note
note right of OPT_UIP
  Authoritative UI fixed by CON-019
  (docs/inputs/employee-portal-design.html).
end note
note right of OPT_TP
  Internal 200-user portal, no regulatory audit or
  contractual test reporting (NFR-004); Iteration Plan.
end note
@enduml
```

## Artifacts and Templates

All 16 CORE artifacts are produced per the IARI baseline with their fixed primary owners and canonical templates. No CORE artifact is omitted, merged or reassigned. Project-specific content rules below are thin plug-ins on top of the canonical templates:

| CORE Artifact | Project-specific content rule (thin plug-in) | Source |
|---|---|---|
| Vision | Cite declared identifiers (`STK-`, `BG-`, `FR-`, `CON-`, `R`); never quote the stakeholder verbatim. | DC §8.0 |
| Use-Case Model | UCs trace 1:1 to declared processes (FR-001 to FR-013). Multi-actor on the same process = ONE UC with multiple scenarios. OIDC login, audit, authorization and offline retry are never standalone UCs: they appear in Supplementary Specification and via `<<include>>` where applicable. | Scope Guard Rules 6–7; DC baseline |
| Supplementary Specification | Holds NFR-001 to NFR-006 thresholds, CON-001 to CON-020 constraints, and the cross-cutting mechanisms: OIDC authentication via Keycloak (CON-004, CON-005), AD group authorization (NFR-005), audit rules (NFR-004), offline retry and idempotency (FR-013), stand-in configuration contract (CON-014). | Scope Guard Rule 7 |
| Software Architecture Document | Includes deployment topology as a section (single internal Windows Server site + PostgreSQL 18 on the internal estate, Keycloak inside the corporate network as an external consumed system per CON-005, AD over LDAP per CON-006). Never places Keycloak in a cloud node or as something this project installs. | CON-004, CON-005, CON-007 |
| Design Model | Holds data structures inline (clockings, news, audit records, AD user id → worker category map) because Data Model trigger is NOT fired. References `docs/inputs/employee-portal-design.html` for boundary classes and UI states. | CON-012, CON-019 |
| Implementation Model | Lives in SCM (`src/`, `tests/`). Razor Pages + page-level JavaScript only (no SPA framework, no client router, no service worker, no PWA manifest, no client cache of directory or news). | CON-002, Scope exclusions |
| Test Case | Includes explicit cases for: CSV exact columns/formats/timezone/empty clock-out (FR-004); single-featured invariant and unpublish-without-delete (FR-009, FR-010); offline retry up to 5 min with client timestamp and idempotency key plus "no connection" for directory/news (FR-013, AC-005); empty AD job title/extension (R001); keyboard-only and AA contrast (NFR-006); direct-SQL audit checks (NFR-004). | FR-004, FR-009, FR-010, FR-013, NFR-004, NFR-006, R001 |
| Test Evaluation Summary | Written only once there is something to record, per IARI Development Process. | IARI Development Process |
| User Documentation | English user-facing instructions (CON-020) for employees and HR; states that beyond 5 minutes offline the employee reports the clocking to HR (FR-013, AC-005) and that wrong AD attributes are fixed by Infrastructure in AD (Scope exclusions). | CON-020, FR-013 |
| Release Notes | Lists known issues and handover notes for Infrastructure (CON-016). | CON-016 |
| Iteration Plan | Built on the IARI Development Process for the current phase; names only stages and artifacts that phase runs. No token budget box (CON-009); no person-weeks or story points. | CON-009; DC §8.1 |
| Iteration Assessment | Records measured tokens and elapsed time split into agent time and human queue time (never summed), plus process problems and improvements for the next iteration. | CON-009; DC §8.1 |
| Risk List | Scores risks on the canonical P (1–5) and I (1–5) scales with magnitude bands. Bounds human gates (Infrastructure/HR validation feedback under CON-014, milestone confirmation) with a 14-day queue ceiling and estimate NONE. R001 and R002 are curated here. | DC Risk magnitude; CON-014 |
| Review Record | Concrete findings recorded via `record_artifact_finding` before upsert; not a methodology essay. | Baseline |
| Development Case | This delta document; re-evaluated every iteration. | Baseline |
| Change Request | Ledger maintained by Change Control Manager once a change request exists; SCM issues carry live labels. | Baseline |

### Repository Documents (not project artifacts — referenced, never upserted)

| Path | Owning role | Purpose in this process |
|---|---|---|
| `docs/CONTRIBUTING.md` | Process Engineer | Contribution contract: "Working with IARI" section, label table, pointers to branching/deployment strategies, conventions and review checks. |
| `docs/BRANCHING_STRATEGY.md` | Configuration Manager | Branch naming, branching model, baseline and release tagging rules. |
| `docs/DEPLOYMENT_STRATEGY.md` | Deployment Manager | Deployment and handover strategy to Infrastructure on the internal Windows Server estate (CON-007, CON-016). |
| `docs/inputs/employee-portal-design.html` | Declared project input (CON-019) | Authoritative UI visual reference (layout, components, states, palette, design tokens). |

## Optional Artifact Triggers

Every OPTIONAL artifact of the §5.2 universe is evaluated below. **None fires in Inception Iteration 1.** Triggers are re-evaluated every iteration and may fire later only if a Change Request or new project fact satisfies the §5.2 condition.

| Optional Artifact | Trigger decision | Fact of the project the §5.2 condition is judged on |
|---|---|---|
| Glossary | **NOT TRIGGERED** | Domain vocabulary is plain workplace language (clock in/out, news category, worker category, extension). News categories are a closed four-value list fixed by FR-006 (General, HR, IT, Events); CSV columns are fixed verbatim by FR-004. No specialist legal, medical, financial or regulatory jargon requires stakeholder-validated definitions (NFR-004 explicitly states no external compliance regime applies). |
| Architectural Proof-of-Concept | **NOT TRIGGERED** | Condition requires Elaboration phase AND at least one technical risk requiring empirical validation per Risk List. We are in Inception, and neither declared risk requires a PoC: R001 (inconsistent AD attributes across 3 offices) is retired by stand-in LDAP tests with empty job title/extension plus Infrastructure/HR validation against real AD (CON-014), and R002 (Excel habit adoption) is an organizational adoption risk addressed by usability and communication, not code. Keycloak OIDC and LDAP integration patterns on .NET 10 are standard and use already-registered clients (STK-003, CON-004). |
| Data Model | **NOT TRIGGERED** | System is not data-centric in the analytical/warehouse sense; persistent entities are few (clocking records, news items, audit entries, and the AD user id → worker category mapping — well under 10 entities). Employee data is never copied into the portal database (CON-012), and data migration is explicitly excluded (CON-017). Data structures live inline in the Design Model. |
| Deployment Model | **NOT TRIGGERED** | Condition requires Elaboration phase AND distributed/multi-node topology or non-trivial multi-environment. Portal deploys as one .NET application on the internal Windows Server estate (CON-007) backed by one PostgreSQL 18 instance on the same estate (CON-003). Keycloak and AD are pre-existing external systems consumed over the internal network (CON-004, CON-005, CON-006), not nodes this project deploys. Deployment topology is a section in the Software Architecture Document. |
| User-Interface Prototype | **NOT TRIGGERED** | Although the UI matters to adoption (AC-003, AC-004, R002), UX and visual design are already fixed authoritatively by `docs/inputs/employee-portal-design.html` (CON-019: layout, components, states, palette and design tokens are mandatory, not pending and needing no confirmation). Building a separate prototype to validate UX would duplicate an already-approved design. UI conformance is verified directly against the HTML reference in Design Model and Test Case. |
| Test Plan | **NOT TRIGGERED** | Condition requires formal delivery, regulatory audit or contractual test reporting. This is an internal 200-employee intranet tool with no external compliance regime (NFR-004) and no contractual test-reporting obligation declared. Per-iteration testing scope is defined in the Iteration Plan. |

## Roles and Ownership

- **Active role roster:** the 26 roles of the IARI DC baseline are unchanged. No role is removed from the roster, merged with another, or renamed.
- **Roles that do not take a turn under baseline activation rules:**
  - `BusinessProcessAnalyst` — does not work because `business-process-led = false` (Business Modeling INACTIVE).
  - `SoftwareArchaeologist` — does not work because Discovery is INACTIVE (greenfield project).
  - `CapsuleDesigner` — does not work because `real-time-system = false` (per IARI Development Process rule). Its absence removes capsule/protocol/signal work only; Designer and Software Architect cover all class and component design.
- **Primary ownership:** fixed by the service-side allowlist and the IARI DC baseline. This project reassigns no primary ownership of any CORE or OPTIONAL artifact.
- **Contributors and collaborators on Portal (primary owner unchanged):**
  - `Software Architect` and `Designer` contribute technical constraints and design conventions to `docs/CONTRIBUTING.md` once the candidate architecture exists (Elaboration S3 integration).
  - `User Interface Designer` contributes UI conformance rules derived from `docs/inputs/employee-portal-design.html` (CON-019) and NFR-006.
  - `Test Manager` / `Test Designer` contribute test conventions (stand-in OIDC/LDAP fixtures, direct-SQL audit verification, CSV golden-file checks) once test design begins.
  - `Configuration Manager` and `Deployment Manager` own `docs/BRANCHING_STRATEGY.md` and `docs/DEPLOYMENT_STRATEGY.md` respectively; `docs/CONTRIBUTING.md` points to them rather than duplicating them.
- **External human participants (not agent roles):**
  - Infrastructure team (STK-003): operates AD and Keycloak, supplies real configuration values at deployment (CON-014), performs real Keycloak/AD validation with HR (CON-014), and operates production after handover (CON-016). Never asked to modify AD schema or write back to AD (CON-013).
  - HR Director (STK-001): sponsor; participates in real-environment validation with Infrastructure (CON-014) and milestone confirmation when asked by Management Reviewer.
  - Software Engineer (STK-002): clarifies engineering doubts for technical roles; does not build the system.

## Guidelines and Procedures

### Tool and Configuration References (by path and owning role — never state)

The Development Case references tool configurations by path and owner only. It never records whether they exist, their current state, or how a run went.

| Configuration / file path | Owning role | What the project relies on it for |
|---|---|---|
| `.github/workflows/` | Integrator | Hosted SCM CI build and automated test execution on push/PR (CON-008). CI never holds production data or credentials and never deploys. |
| `.editorconfig` (and any lint/analyzer configuration referenced from the project file by Software Architect) | Software Architect | C# / Razor formatting and static-analysis conventions for .NET 10 (CON-001). |
| `docs/BRANCHING_STRATEGY.md` | Configuration Manager | Branch naming, integration line, release/hotfix branches and baseline tags. |
| `docs/DEPLOYMENT_STRATEGY.md` | Deployment Manager | Packaging, configuration handover to Infrastructure, and deployment approach on internal Windows Server (CON-007, CON-014, CON-016). |
| `docs/CONTRIBUTING.md` | Process Engineer | Repository contribution contract, label table, review expectations and pointers to the strategies above. |
| `docs/inputs/employee-portal-design.html` | Declared input (CON-019) | Authoritative UI visual layer reference. |

### Thin Plug-in 1 — Stand-in Identity and Directory Integration (CON-004, CON-006, CON-014, CON-015, R001)

Applies to System Analyst, Requirements Specifier, Software Architect, Designer, Implementer, Integrator, Tester and Test Analyst.

- All OIDC settings (issuer, client id, client secret, redirect URI) and LDAP settings (host, port, bind account, bind password, base DN) live in configuration with placeholder values, never hard-coded in source (CON-014).
- The team never connects automated builds or tests to real Keycloak or real AD (CON-014, CON-015). Tests run against a test OIDC issuer stand-in and a test LDAP directory stand-in controlled by the team.
- The test LDAP stand-in must carry the seven directory fields of FR-011 (name, job title, department, office, email, extension phone number, worker category source mapping) across 3 offices, including entries with empty job title and empty extension (R001), plus members and non-members of the HR AD group (NFR-005).
- Keycloak is treated strictly as an OIDC provider (redirect, token validation, role/group claims). No realm design, client provisioning script, Keycloak hosting or Keycloak deployment work is planned or implemented (CON-004). Directory data is read directly from LDAP, never from Keycloak (CON-006).
- Validation against real Keycloak and real AD is human work by Infrastructure with HR (CON-014). Its feedback must reach the team before Elaboration closes; any resulting change enters through the Change Control Manager as a Change Request.

```plantuml
@startuml
title Departure Workflow 1 - Stand-in Identity and Directory Integration (CON-004, CON-006, CON-014, CON-015, R001)

|System Analyst / Requirements Specifier|
start
:Specify OIDC claims and LDAP attribute contract
in Supplementary Specification (FR-001, FR-011, NFR-005);
:Include empty job title and empty extension cases (R001)
and HR AD group membership (NFR-005);

|Software Architect / Designer|
:Design OIDC client against placeholder issuer/client id
and LDAP client against placeholder host/base DN (CON-014);
:Keep all endpoints and secrets in configuration, never in code;
:Do NOT design Keycloak realm, hosting or provisioning (CON-004);

|Implementer|
:Build portal against test OIDC issuer stand-in
and test LDAP directory stand-in (CON-014);
:Seed stand-in with 3-office entries including
empty job title and empty extension (R001);
:Externalize placeholder settings in configuration;

|Integrator|
:Run build and automated tests on hosted SCM CI (CON-008);
:CI holds no production credentials and never deploys (CON-008);

|Tester / Test Analyst|
:Verify login, HR-group authorization, directory search
and worker-category filter against stand-ins;
:Verify directory and news show "no connection" offline (FR-013);

|Infrastructure (STK-003) with HR (STK-001)|
:Validate against real Keycloak and real AD
outside team execution (CON-014, CON-015);

|System Analyst / Software Architect|
:Receive human validation feedback
before Elaboration closes (CON-014);
if (Feedback requires change?) then (yes)
  :Route through Change Request to Change Control Manager;
else (no)
  :Record validation outcome in Iteration Assessment;
endif
stop
@enduml
```

### Thin Plug-in 2 — Mandatory UI Conformance and Accessibility (CON-002, CON-019, CON-020, NFR-006)

Applies to User Interface Designer, Designer, Implementer, Tester and Test Analyst.

- `docs/inputs/employee-portal-design.html` is the single source of truth for layout, components, states, palette and design tokens (CON-019). Design Model boundary classes and Razor Pages views must trace to its components and states rather than inventing a parallel visual style.
- Implementation uses Razor Pages with page-level JavaScript only (CON-002): no SPA framework, no client-side router, no service worker, no PWA manifest, and no client-side caching of directory or news (Scope exclusions, FR-013).
- All user-facing text is in English (CON-020).
- Every UI review and test pass checks NFR-006 explicitly: AA contrast, visible focus, interactive targets >= 40px, and full keyboard-only operability.

### Thin Plug-in 3 — Offline Clocking Retry and Direct-SQL Audit Verification (FR-013, NFR-004, AC-005)

Applies to Designer, Implementer, Test Designer, Tester and Test Analyst.

- Offline retry is verified as one queue, one entity, one action (FR-013): the browser stores the press in `localStorage` with the client press timestamp and an idempotency key, retries POST for up to 5 minutes, and the server records the client press time and rejects duplicate idempotency keys. Tests cover retry within 5 minutes (AC-005), duplicate submission, and expiry beyond 5 minutes (report to HR). Directory and news offline behavior is verified to show a "no connection" message with nothing cached locally.
- Audit verification is performed by querying PostgreSQL directly (SQL queries executed by Tester/Test Analyst against the test database), because NFR-004 specifies there is no in-portal audit view screen and readers read ad hoc from the database.
  - News publish, edit, unpublish and worker-category change: audit row carries author and timestamp (NFR-004). Unpublish never deletes the news row (FR-009).
  - Clocking correction or insertion: audit row carries who, when, previous value and free-text reason (FR-005, NFR-004).
  - Worker-category assignment from the directory screen is audited (FR-012); no other employee field is written or audited (CON-012, NFR-004).

```plantuml
@startuml
title Departure Workflow 2 - Mandatory UI Conformance and Direct-SQL Audit Verification (CON-019, CON-020, NFR-004, NFR-006)

|User Interface Designer / Designer|
start
:Read docs/inputs/employee-portal-design.html (CON-019)
as authoritative visual source;
:Map layout, components, states, palette and design tokens
to Razor Pages views (CON-002) without SPA framework;
:Specify English-only user-facing text (CON-020)
and AA contrast, visible focus, >=40px targets,
keyboard-only operation (NFR-006);

|Implementer|
:Implement Razor Pages markup and page-level script
matching design tokens and components (CON-002, CON-019);
:Implement localStorage clocking retry queue (max 5 min)
and idempotency key POST (FR-013);
:Implement audit writes on publish, edit, unpublish,
category change, and clocking correction/insertion (NFR-004);
:Do NOT build an in-portal audit screen (NFR-004);

|Tester / Test Analyst|
:Verify visual conformance against
docs/inputs/employee-portal-design.html;
:Verify keyboard-only flow, focus visibility, contrast,
target size and English text (NFR-006, CON-020);
:Verify offline clocking retry within 5 min and
"no connection" for directory/news (FR-013, AC-005);
:Verify audit rows directly in PostgreSQL
(author, timestamp, previous value and reason only
for clocking correction/insertion) (NFR-004);
:Verify at most one featured news item (FR-010)
and unpublish hides without deleting (FR-009);

if (All checks pass?) then (yes)
  :Record results in Test Case and Test Evaluation Summary;
else (no)
  :Raise defect via Change Request with severity label;
endif
stop
@enduml
```

### Measurement Policy (CON-009; IARI DC §8.1)

IARI measures tokens consumed and elapsed time split into agent time and human queue time. On Portal this project applies those measurements as follows:

| Quantity tracked | Decision it enables | Who reads it |
|---|---|---|
| Measured tokens per iteration and per phase (no cap, no budget box — CON-009) | Forecast the token spend of the next iteration/phase from measured actuals before the milestone; detect rising spend without milestone passage (process slip signal). Declared scope is never cut or deferred to fit an estimate (CON-009). | Project Manager (Iteration Plan, Iteration Assessment), Process Engineer (process tailoring), Management Reviewer (milestone review). |
| Agent elapsed time (active work clock) | Identify which discipline stages consume the most active execution time and whether parallelizing or simplifying a thin plug-in shortens delivery. Never added to human queue time. | Project Manager, Process Engineer. |
| Human queue time (waiting on stakeholder, Infrastructure/HR validation, or milestone confirmation) | Detect human-gate bottlenecks early; bound each human gate as a risk in the Risk List with a 14-day ceiling (after which the process suspends rather than auto-filling). Estimate for a human gate is NONE. | Project Manager (Risk List), Process Engineer, Management Reviewer. |

No other metrics (person-weeks, story points, function points, velocity in points, lines of code targets) are used. Any quantitative claim not sourced from measured actuals, SCM or stakeholder carries `[ASSUMPTION — requires validation]`.

### Process Support and Iteration Checkpoints

- **Iteration preparation checkpoint:** at the start of every iteration, Process Engineer confirms the Development Case is current (optional triggers re-evaluated, `record_dc_classification`, `record_optional_artifact_triggers` and `record_version_policy` re-recorded) before downstream disciplines rely on it.
- **Continuous support:** process questions or template ambiguities raised during an iteration are answered within one iteration cycle by updating this Development Case (thin plug-in clarification) or `docs/CONTRIBUTING.md`. Blocking process issues are escalated immediately to the Project Manager and, where scope or stakeholder authority is involved, to the stakeholder via `ask_stakeholder`.
- **Assessment-driven change:** changes to this Development Case after Inception must cite a concrete problem observed in the prior iteration's Iteration Assessment, Review Record findings or Change Requests — never speculative ceremony additions.
