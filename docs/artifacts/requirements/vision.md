## Document Control

Phase: Inception
Status: Draft
Milestone Target: Lifecycle Objectives (LCO) — end-of-Inception milestone (not yet achieved)

## Problem Statement

Cuba Corp (200 employees across 3 offices) runs three everyday workplace processes on tools that do not scale to a single reliable record:

- **Clocking entry and exit times** are recorded in shared Excel sheets. HR consolidates and corrects them manually, employees cannot reliably self-record or check their own month, and forgotten clock-outs require manual follow-up. This blocks BG-001 (reduce HR management time by 50%) and BG-002 (eliminate 100% of Excel usage for new clockings).
- **HR news and announcements** are distributed by mass email. Employees have no single newest-first, category-filtered source, and HR has no controlled way to highlight one announcement or withdraw an outdated one without deleting its record.
- **Colleague contact lookup** relies on an outdated PDF of phone numbers. Employees cannot quickly find a colleague's current phone extension or email (AC-003 requires under 10 seconds), and AD attributes such as job title or extension may be incomplete across the 3 offices (R001).

Affected stakeholders: Cuba Corp Employees (STK-004) who clock in/out, read news and look up colleagues; HR Director (STK-001) and HR AD group members who administer clockings, news and worker categories; Infrastructure team (STK-003) which must operate the result on its existing Windows Server estate without modifying Active Directory or taking on a new platform kind.

Measurable success criteria: BG-001 (50% reduction in HR management time), BG-002 (100% elimination of Excel for new clockings; historical sheets remain a read-only archive per CON-017), BG-003 (80% employee adoption within 3 months), and acceptance criteria AC-001 through AC-005.

## Product Position Statement

Employee Portal is an internal web application for Cuba Corp employees and HR administrators that centralizes clocking entry and exit times, reading HR news, and looking up colleagues in one browser-accessible application on the corporate network.

Unlike shared Excel sheets, mass emails and a static PDF, it records clockings once with server-enforced rules and a bounded offline retry, publishes news with a single manually controlled featured banner and full audit trail, and projects colleague contact data live from Active Directory over LDAP without keeping a local copy of employee records (CON-006, CON-012).

It is deliberately not a payroll system, an HR leave system, an identity provider, or a mobile/PWA app. It consumes Keycloak strictly as an OIDC client for authentication (CON-004, CON-005) and Active Directory strictly as the read-only system of record for employee attributes and HR group membership (CON-006, CON-013, NFR-005).

## Stakeholder Summary

| ID | Stakeholder | Influence | Role and Needs | Key Concerns / Constraints on Solution |
|---|---|---|---|---|
| STK-001 | HR Director (Laura Gómez) — Project sponsor | High | Sponsor; HR capabilities (shared with HR AD group members per NFR-005): publish, edit and unpublish news, feature/unfeature news, view and export all clockings, correct or insert clockings, manage worker categories. | Reduce HR management time by 50% (BG-001); auditability of HR actions (NFR-004); unaided news publishing (AC-002); participates with Infrastructure in human validation against real Keycloak and AD before Elaboration closes (CON-014). Granted advance risk acceptance under declared conditions. |
| STK-002 | Software Engineer (Miguel Torres) | High | Clarifies engineering-related doubts for technical roles; will not create the system. | Technical decisions must respect declared stack and integration constraints (CON-001 to CON-008, CON-014). |
| STK-003 | Infrastructure team | High | Operates Active Directory and Keycloak; operates the portal in production on the internal Windows Server estate (deployment, monitoring, patching) after handover at end of Transition (CON-016). | No modification to AD schema or data and no AD writes from the portal (CON-013); no new platform kind — .NET 10 on Windows Server with PostgreSQL 18 on the same estate (CON-001, CON-003, CON-007); Keycloak already deployed, federated to AD and maintained by them — portal is only an OIDC client (CON-004, CON-005); OIDC client already registered and credentials with development team (STK-003); existing server-backup practice covers PostgreSQL with verified restore test (CON-018); performs real Keycloak/AD validation with HR (CON-014). |
| STK-004 | Cuba Corp Employees (200 people, 3 offices) | Medium | Clock in/out (including during corporate network outages up to 5 minutes), view own current-month clocking history, read and filter news, search colleagues by name, department, office and worker category. Non-HR employees have read access to directory and news plus their own clockings (NFR-005). | Self-service clocking without HR help (AC-001); 80% complete at least one clocking with no prior training (AC-004); find a colleague's phone/email in under 10 seconds (AC-003); offline clocking not lost within 5 minutes (AC-005); fast page load (NFR-001); accessible, English UI matching the mandatory design (NFR-006, CON-019, CON-020). Adoption habit risk R002. |

Access-constrained parties: non-HR employees are explicitly denied HR administration capabilities by the two-level authorization model (NFR-005); their worker category never grants permissions.

## Product Overview

Employee Portal is a server-rendered .NET 10 Razor Pages application (CON-001, CON-002) with page-level JavaScript only where required (offline clocking retry on the clocking page, FR-013), backed by PostgreSQL 18 (CON-003) and hosted on the internal Windows Server estate (CON-007). It is reachable only from inside the corporate network (CON-010) in current Chrome and Edge (CON-011).

The system boundary and candidate use cases below group the 13 declared functional requirements into 12 candidate system use cases. Cross-cutting technical mechanisms — OIDC login via Keycloak (CON-004), two-level AD-group authorization (NFR-005), audit writes (NFR-004) and offline retry/idempotency (FR-013) — are not standalone use cases; they are specified in the Supplementary Specification and realized as included mechanisms or flows of the use cases that depend on them.

```plantuml
@startuml
title Employee Portal - System Boundary and Candidate Use Cases (Inception)

left to right direction
skinparam packageStyle rectangle
skinparam usecase {
  BackgroundColor #FFFFFF
  BorderColor #145A82
  ArrowColor #1B2733
}
skinparam actor {
  BorderColor #0B3D5C
}

actor "Employee\n(STK-004)" as Employee
actor "HR Administrator\n(HR AD group, NFR-005;\nsponsor STK-001)" as HR
actor "Keycloak\n(external OIDC, CON-004)" as Keycloak
actor "Active Directory\n(external LDAP, CON-006)" as AD

Employee <|-- HR

rectangle "Employee Portal (System Boundary)" as Portal {
  package "Clocking" {
    usecase "UC-001 Clock In or Out\n(FR-001, FR-013)" as UC001
    usecase "UC-002 View Own\nClocking History\n(FR-002)" as UC002
    usecase "UC-003 View All Employee\nClockings (FR-003)" as UC003
    usecase "UC-004 Export Monthly\nClocking CSV (FR-004)" as UC004
    usecase "UC-005 Correct or Insert\nClocking (FR-005)" as UC005
  }
  package "News" {
    usecase "UC-006 Read and Filter\nNews (FR-006)" as UC006
    usecase "UC-007 Publish News\n(FR-007)" as UC007
    usecase "UC-008 Edit News\n(FR-008)" as UC008
    usecase "UC-009 Unpublish News\n(FR-009)" as UC009
    usecase "UC-010 Feature or\nUnfeature News (FR-010)" as UC010
  }
  package "Directory" {
    usecase "UC-011 Search Employee\nDirectory (FR-011)" as UC011
    usecase "UC-012 Assign Worker\nCategory (FR-012)" as UC012
  }
}

Employee --> UC001
Employee --> UC002
Employee --> UC006
Employee --> UC011

HR --> UC003
HR --> UC004
HR --> UC005
HR --> UC007
HR --> UC008
HR --> UC009
HR --> UC010
HR --> UC012

AD -- UC011 : LDAP read-only\n(CON-006, CON-012)
AD -- UC004 : FullName / identity\nat export (CON-006)
AD -- UC003 : Employee identity\nprojection (CON-012)

Keycloak -- UC001 : OIDC login (FR-001)

note right of Keycloak
  Cross-cutting mechanisms (NOT use cases):
  - OIDC authentication via Keycloak (CON-004, CON-005)
    and two-level AD-group authorization (NFR-005)
    apply to every UC; specified in Supplementary Spec.
  - Audit rules (NFR-004) apply to UC-005, UC-007,
    UC-008, UC-009, UC-010, UC-012.
  - Offline retry + idempotency (FR-013) is an
    alternative flow of UC-001 only.
end note

note bottom of Portal
  Outside boundary (consumed, never installed or modified by this project):
  Keycloak (already deployed inside corporate network, CON-005), Active Directory
  (operated by Infrastructure, CON-013), PostgreSQL 18 (CON-003), Windows Server (CON-007).
end note
@enduml
```

Boundary notes not expressible in the diagram:
- **HR Administrator** is an actor specialization of Employee defined by membership in the HR AD group (NFR-005), not a separate permission model. HR Administrator inherits employee capabilities (own clocking, news reading, directory search) and adds the HR-only use cases shown.
- **Keycloak** and **Active Directory** are external systems outside the project boundary but inside the corporate network (CON-005). Keycloak supplies OIDC authentication and group/role claims (CON-004, NFR-005); Active Directory supplies LDAP directory attributes on demand (CON-006) and is never written to (CON-013).
- **PostgreSQL 18** (CON-003) is infrastructure inside the deployment boundary operated by Infrastructure (CON-018); it stores clockings, news, audit records and only the mapping AD user id → worker category about a person (CON-012).
- **Time-based and device actors:** none. There is no scheduled sync job (CON-012), no automatic banner expiry or auto-featuring (Scope Statement), and no batch export — CSV export is initiated by HR (FR-004). Biometric or clocking hardware is excluded (Scope Statement).

### Not in scope

Declared verbatim in the Scope Statement:

- Native mobile app (responsive web only)
- Push notifications
- Integration with the payroll system
- Biometric clocking (AD username/password only)
- Offline mode beyond the clocking retry (no PWA, no service worker, no installable app, no client cache of the directory or the news)
- Vacation and sick-leave management (separate system)
- Keycloak work of any kind: no realm design, no client provisioning scripts, no Keycloak hosting, no Keycloak in the deployment diagram as something we install (it is already deployed, already federated to AD, and maintained by someone else — an external system we consume)
- Writing back to Active Directory or editing employee fields anywhere in the portal (a wrong job title is fixed in AD by Infrastructure, not here)
- Local copy of the employee, sync job, reconciliation screen, or conflict resolution (the portal stores AD user id → worker category and nothing else about a person)
- News archive screen (newest-first plus the category filter is the whole navigation)
- Hard delete of a news item (unpublish hides it; the record stays for the audit trail)
- Permission model beyond the two levels (no role matrix, no permission administration screen, no rule that reads the worker category to decide what somebody may do)
- Rule that features a news item by itself — no "most recent", no "most read", no expiry date on the banner (HR flags it and HR unflags it)

Also excluded by declared NFRs and constraints:
- In-portal audit view screen: audit is read ad hoc directly from the database by HR or Infrastructure (NFR-004).
- Data migration from historical Excel sheets: the portal starts empty and records clockings from go-live onwards; historical sheets stay on the shared drive as a read-only archive (CON-017).
- Backup design, backup tooling and restore procedure: covered by Infrastructure's existing server-backup practice with a verified restore test confirmed in writing (CON-018).
- Production operation by the development team after handover: Infrastructure operates deployment, monitoring and patching from the end of Transition (CON-016).

## Features

Features trace to declared business goals (BG-001 to BG-003), functional requirements (FR-001 to FR-013) and acceptance criteria (AC-001 to AC-005). No feature is introduced without a declared source.

```plantuml
@startuml
title Employee Portal - Business Goals to Feature Map

left to right direction
skinparam packageStyle rectangle

package "Business Goals (declared)" as Goals {
  usecase "BG-001\nReduce HR management\ntime by 50%" as BG1
  usecase "BG-002\nEliminate 100% of Excel\nfor new clockings" as BG2
  usecase "BG-003\n80% employee adoption\nwithin 3 months" as BG3
}

package "Product Features (inside boundary)" as Features {
  package "Clocking Capture and Self-Service" as F_Clock {
    usecase "Clock In or Out (FR-001)\nOwn History (FR-002)\nOffline Retry (FR-013)" as F1
  }
  package "HR Clocking Administration" as F_HR {
    usecase "All Clockings (FR-003)\nMonthly CSV (FR-004)\nCorrect / Insert (FR-005)" as F2
  }
  package "News and Announcements" as F_News {
    usecase "Read / Filter (FR-006)\nPublish / Edit (FR-007, FR-008)\nUnpublish / Feature (FR-009, FR-010)" as F3
  }
  package "Directory and Categories" as F_Dir {
    usecase "Search Directory (FR-011)\nAssign Worker Category (FR-012)" as F4
  }
}

package "Acceptance Criteria (declared)" as ACs {
  usecase "AC-001 Self-service clocking\nAC-004 80% untrained clocking" as AC_C
  usecase "AC-002 HR publishes unaided" as AC_N
  usecase "AC-003 Colleague contact < 10 s" as AC_D
  usecase "AC-005 Offline clocking kept\nup to 5 min" as AC_O
}

BG2 --> F1
BG3 --> F1
BG1 --> F2
BG3 --> F3
BG3 --> F4

F1 --> AC_C
F1 --> AC_O
F2 --> BG1
F3 --> AC_N
F4 --> AC_D
@enduml
```

| Feature | Declared Source | Business Goals | Acceptance Criteria | Measurable Success Criterion | MoSCoW | Volatility |
|---|---|---|---|---|---|---|
| Clock In or Out with current-status button and confirmation | FR-001 | BG-002, BG-003 | AC-001, AC-004 | Employee records clock-in/out unaided; operation responds in < 1 s (NFR-002); 100% of new clockings recorded in portal rather than Excel (BG-002). | Must | Low |
| Offline clocking retry with client press timestamp and idempotency | FR-013 | BG-002, BG-003 | AC-005 | Press kept in browser `localStorage` and retried up to 5 minutes; recorded with press time; duplicates rejected by idempotency key; beyond 5 minutes employee reports to HR; directory and news show "no connection" with nothing cached. | Must | Medium |
| View own current-month clocking history | FR-002 | BG-002, BG-003 | AC-001 | Employee sees own current-month clockings without HR assistance. | Must | Low |
| View all employee clockings (HR) | FR-003 | BG-001 | — | HR views all employees' clockings in portal instead of consolidating Excel sheets; contributes to 50% HR time reduction (BG-001). | Must | Low |
| Export monthly clocking CSV (HR) | FR-004 | BG-001 | — | Exact 8 columns in declared order, Europe/Madrid calendar month and local timestamps, `HH:mm` clock times, 2-decimal `HoursWorked` from recorded times (empty when clock-out missing), `Y`/`N` Corrected flag, one row per employee-day with at least one clocking. | Must | Medium |
| Correct or insert clocking with audit (HR) | FR-005 | BG-001 | — | Only HR corrects/inserts after asking employee outside portal; every correction/insertion audited with who, when, previous value and free-text reason (NFR-004). | Must | Medium |
| Read and filter news with manual featured banner | FR-006 | BG-003 | — | Newest-first listing, category filter (General, HR, IT, Events), banner shown only when one item is manually featured; read-only for employees; no archive screen. | Must | Low |
| Publish news (HR) | FR-007 | BG-003 | AC-002 | HR publishes title, body, date, category and optional featured flag without technical assistance (AC-002); author and timestamp audited (NFR-004). | Must | Low |
| Edit news (HR) | FR-008 | BG-003 | — | HR edits published item and sets/clears featured flag; edit audited with who and when (NFR-004). | Must | Low |
| Unpublish news without deletion (HR) | FR-009 | BG-003 | — | Unpublished item hidden from employees, record retained for audit trail, unpublish audited with author and timestamp (NFR-004). | Must | Low |
| Feature or unfeature news manually (HR) | FR-010 | BG-003 | — | At most one news item featured at any moment; featuring one un-features the previous; leaving none featured is valid; no automatic featuring or expiry. | Must | Low |
| Search employee directory from live AD data | FR-011 | BG-003 | AC-003 | Search by name, department or office and filter by worker category; seven fields shown (name, job title, department, office, email, extension, worker category); colleague phone/email found in < 10 s (AC-003); empty AD job title/extension handled without breaking display (R001). | Must | Medium |
| Assign or clear worker category from directory (HR) | FR-012 | BG-001 | — | HR assigns or clears one worker category from the directory screen; only write about a person in the portal; audited with author and timestamp (NFR-004); never affects permissions (NFR-005). | Must | Medium |

Volatility rationale for the Architect: Medium-volatility items concentrate where format, integration or operational rules are most likely to be tuned per environment or stakeholder feedback — CSV layout/timezone rules (FR-004), LDAP attribute mapping and empty-attribute presentation (FR-011, R001), worker-category value set (FR-012; the design reference lists Full-time, Part-time, Contractor, Intern as examples while FR-012 declares "one worker category" without fixing a closed list), and offline retry timing/storage behavior (FR-013). These must be encapsulated behind dedicated components rather than spread across UI and persistence code. Low-volatility items express stable workplace rules fixed by declaration.

## Assumptions and Dependencies

### External System Dependencies (consumed, not built or operated by this project)

| Dependency | Declared Basis | What the Portal Relies On | What the Portal Never Does |
|---|---|---|---|
| Keycloak (OIDC provider) | CON-004, CON-005, STK-003 | Already running inside the corporate network, federated to AD, OIDC client already registered with credentials held by development team; issues tokens carrying identity and AD group/role claims. | Deploy, host, provision clients, design realms, or place in a cloud node. |
| Active Directory (LDAP directory and groups) | CON-006, CON-012, CON-013, NFR-005 | System of record for name, job title, department, office, email, extension and HR AD group membership; read on demand over LDAP. | Write to AD, edit employee fields, copy employee records into portal DB, run sync jobs, or query Keycloak for directory data. |
| Windows Server estate and PostgreSQL 18 | CON-003, CON-007, CON-016, CON-018 | Internal hosting for the .NET 10 app and PostgreSQL 18 instance; Infrastructure's existing backup practice covers PostgreSQL in restorable form (verified restore test confirmed in writing). | Cloud hosting, external network exposure, custom backup tooling or restore procedures, production operation by the development team after handover. |
| Hosted SCM provider CI | CON-008 | Build and automated test execution on hosted CI. | Holding production data or credentials, or deploying to production. |

### Stand-in Integration and Human Validation (CON-014, CON-015)

- Development and automated tests run exclusively against a team-controlled test OIDC issuer stand-in and a test LDAP directory stand-in. All OIDC settings (issuer, client id, client secret) and LDAP settings (host, bind account, base DN) are held in configuration with placeholder values, never in code (CON-014).
- The test LDAP stand-in carries the declared directory attributes across 3 offices, including entries with empty job title and empty extension (R001), and users inside and outside the HR AD group (NFR-005).
- Validation against real Keycloak and real AD is human work performed by Infrastructure (STK-003) with HR (STK-001), outside team execution; its feedback reaches the team before Elaboration closes (CON-014). Availability, configuration and ownership of Keycloak and AD are Infrastructure's responsibility, not project risks (CON-015); the team's obligation is that every use case works correctly against the stand-ins.

### Assumptions

- Worker category value set: FR-012 requires assigning or clearing one worker category and FR-011 requires filtering by it, but neither fixes a closed enumeration. The mandatory design reference (`docs/inputs/employee-portal-design.html`, CON-019) shows Full-time, Part-time, Contractor and Intern in its filter dropdown. The Supplementary Specification records the category value set as a configuration/data concern to be confirmed with HR rather than hard-coded into authorization (NFR-005 forbids category-based permissions). This does not block scope: assignment, clearing, filtering and audit apply to whatever category value is assigned.
- AD attribute mapping names (LDAP attribute names for office, extension, job title, department, email, name) are configuration concerns verified during stand-in testing and human validation (CON-014, R001); no schema change to AD is requested (CON-013).

## Constraints

All 20 declared constraints apply. They are binding on architecture, design, implementation and test; none is relaxed by this Vision.

| ID | Category | Binding Constraint |
|---|---|---|
| CON-001 | Technical | Backend: .NET 10 (`net10.0`), REST API. |
| CON-002 | Technical | Frontend: Razor Pages, no SPA — no client-side framework and no client-side router. Page-level JavaScript on an already-rendered page is allowed and required on the clocking page for offline retry (FR-013). |
| CON-003 | Technical | Database: PostgreSQL 18 — major version pinned at 18, patch level floats. Installed by Infrastructure on the same internal Windows Server estate. |
| CON-004 | Technical | Keycloak is already running and maintained separately. Portal is strictly an OIDC client: redirect for login, validate token, read roles from claims. No deployment, provisioning, realm design or hosting work. |
| CON-005 | Architectural | Keycloak runs inside the corporate network. OIDC redirect is an intra-network call; login works with no internet link. Keycloak must never be placed in a cloud node in architecture or deployment views. |
| CON-006 | Technical | Employee directory read directly from Active Directory over LDAP on demand. Keycloak is authentication/authorization only, never a directory to query. AD is system of record for job title, department, office, email and extension. |
| CON-007 | Technical | Hosting: internal Windows Server only, no cloud. |
| CON-008 | Technical | CI runs on the hosted SCM provider for build and test only. CI never holds production data or credentials and never deploys; Infrastructure deploys. |
| CON-009 | Operational | No budget or cap on AI token spend; none is set by the team. Measured spend per iteration is recorded and used to forecast the next; declared scope is never cut or deferred to fit an estimate. |
| CON-010 | Technical | No access from outside the corporate network. |
| CON-011 | Technical | Compatible with current Chrome and Edge. |
| CON-012 | Architectural | Employee data read from AD on demand, never copied into portal database. No sync job, nothing to reconcile. Portal stores only AD user id → worker category about a person; everything else projected from AD at read time. |
| CON-013 | Technical | Active Directory operated by Infrastructure. Project neither administers AD nor writes to it. |
| CON-014 | Operational | Team works against stand-ins only, never real Keycloak or real AD. Placeholder OIDC and LDAP settings in configuration, never in code. Stand-in directory includes empty job title and extension entries. Human validation against real Keycloak/AD by Infrastructure with HR, feedback before Elaboration closes. |
| CON-015 | BusinessRule | Availability, configuration and ownership of Keycloak and AD belong to Infrastructure, not project risks. Team's job is that every use case works correctly against stand-ins. |
| CON-016 | Operational | Post-launch operations (deployment, monitoring, patching) belong to Infrastructure on their existing estate. Development team hands over at end of Transition and does not run production afterwards. |
| CON-017 | BusinessRule | No data migration. Portal starts empty and records clockings from go-live onwards. Historical Excel sheets stay on shared drive as read-only archive and are not imported. BG-002 applies to new clockings only. |
| CON-018 | Operational | Backups covered by Infrastructure's existing server-backup practice in restorable form, confirmed in writing with a verified restore test. No backup design, tooling or restore procedure in this project. |
| CON-019 | Technical | `docs/inputs/employee-portal-design.html` is mandatory and authoritative for the UI visual layer: layout, components, states, palette and design tokens. Committed in repository; not pending and needs no confirmation. |
| CON-020 | BusinessRule | UI language: English — all user-facing text of the portal is in English, per `docs/inputs/employee-portal-design.html`. |

## Other Product Requirements

Non-functional requirements NFR-001 to NFR-006 are outlined below and specified with FURPS+ categorization and cross-cutting mechanisms in the Supplementary Specification; Requirements Specifier quantifies detailed thresholds in Elaboration.

| ID | Requirement Summary | Key Threshold / Rule | Primary Beneficiaries |
|---|---|---|---|
| NFR-001 | Page Load Performance | Full page load as experienced by the employee — browser request to page displayed and usable, including clocking page script — under 3 seconds on the corporate network. Server response time is an engineering target, not a substitute. | STK-004, STK-001 |
| NFR-002 | Clock In/Out Response Time | Clock in/out operation responds in under 1 second. | STK-004 |
| NFR-003 | Availability and Fault Tolerance | Available Monday–Friday 7:00–19:00 (extended working hours), with fault tolerance within the corporate network. 24/7 availability not required. | STK-004, STK-003 |
| NFR-004 | Audit Traceability | Author + timestamp for news publish, edit, unpublish and worker-category change; who, when, previous value and free-text reason for clocking correction/insertion only. Read ad hoc directly from database; no in-portal audit screen; no external compliance regime or mandated retention period. | STK-001, STK-003 |
| NFR-005 | Authorization Model | Exactly two levels from AD group membership: HR AD group members get HR capabilities; everybody else is an employee with directory/news read and own clockings. No role matrix, permission screen or worker-category permission rule. | STK-001, STK-004, STK-003 |
| NFR-006 | UI Accessibility | AA contrast, visible focus, interactive targets >= 40px, full keyboard-only operability, per `docs/inputs/employee-portal-design.html`. | STK-004, STK-001 |

### Business Goals and Acceptance Traceability Summary

- **BG-001** (Reduce HR management time by 50%): served by HR clocking view/export/correction (FR-003, FR-004, FR-005) and worker-category assignment in the directory (FR-012), eliminating manual Excel consolidation for new clockings.
- **BG-002** (Eliminate 100% of Excel usage for new clockings): served by self-service clocking (FR-001), own history (FR-002) and offline retry (FR-013). Historical Excel sheets remain untouched as a read-only archive (CON-017).
- **BG-003** (Achieve 80% employee adoption within 3 months): served by low-friction clocking (AC-001, AC-004), fast colleague lookup (AC-003), relevant news (FR-006) and mandatory accessible UI (CON-019, NFR-006). Risk R002 (employees keeping Excel out of habit) is mitigated by self-service simplicity, untrained usability (AC-004) and HR communication outside the software scope.

### Declared Risks Weighed in Requirements

- **R001** (P=3, I=3, exposure 9 — AD attribute consistency across 3 offices): directory use case and specification must tolerate and clearly render empty job title or extension values (design reference shows `—` for empty values), stand-in LDAP fixtures must include such entries (CON-014), and human validation with Infrastructure and HR before Elaboration close provides early real-data feedback (CON-014). The portal never writes missing values back to AD (CON-013).
- **R002** (P=3, I=2, exposure 6 — digital clocking adoption): clocking flow must pass AC-001 (no help) and AC-004 (80% complete at least one clocking with no prior training), keep the primary Clock In/Clock Out action prominent per the design reference, and preserve offline presses within the 5-minute window (AC-005) so network interruptions do not push employees back to Excel.
