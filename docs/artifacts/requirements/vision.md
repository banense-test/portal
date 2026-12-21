## Document Control
- Phase: Construction
- Status: Approved — Construction iteration 1
- Milestone Target: Initial Operational Capability (IOC)
## Problem Statement

Cuba Corp operates clocking, internal communication and the corporate phone list across three offices and 200 employees with no single system of record. Entry and exit times are written by hand into shared Excel sheets, news reaches staff by mass email, and the phone list is a dated PDF. None of the three is trustworthy at the moment someone needs it: an incomplete clocking row is invisible until HR rebuilds the month, an emailed announcement has no record of who published it, and a PDF cannot be searched or kept current.

| Problem | Who lives with it | Declared objective |
|---|---|---|
| Clocking spread over shared Excel sheets; incomplete days surface only at month end | STK-001 HR Director, STK-004 Employees | BG-002 — 100% of new clocking records captured in the portal instead of shared Excel sheets |
| HR time consumed rebuilding clocking records, re-sending news, maintaining the directory list | STK-001 HR Director | BG-001 — reduce HR management time by 50% |
| Employee data has no authoritative source the portal can read; a local copy would drift from Active Directory | STK-003 Infrastructure Team | CON-006 — Active Directory is the single home of the six non-category employee fields |
| A portal that asks employees to change habits with no help desk | STK-004 Employees | AC-001, AC-004 — employees clock with no help from HR or the team, and with no prior training |

## Product Position Statement

**For** Cuba Corp's 200 employees across three offices and the HR Director who governs clocking, news and directory data.
**Who** today record time on shared Excel sheets, read announcements in mass email and look up colleagues on a PDF phone list.
**The Portal** is an internal web application reachable only on the corporate network, signed in with existing corporate Active Directory credentials through the company's existing Keycloak.
**That** records clocking against a real identity, publishes HR news with an audited trail, and serves the directory directly from Active Directory.
**Unlike** the Excel sheets, the mass-email routine and the PDF list, it holds one record per day per employee, keeps every publish/edit/unpublish visible after the fact, and shows an employee's name, title, department, office, email, extension and worker category from a single search.
**It does not** replace the payroll system, manage absence, or write to Active Directory.

## Stakeholder Summary

| Stakeholder | Position | Needs the portal satisfies |
|---|---|---|
| STK-001 Laura Gómez — HR Director, project sponsor | High influence; owns news publishing, clocking oversight and worker categories; has pre-granted risk acceptance | One oversight surface for all employees' clockings (FR-010), the monthly CSV export (FR-009), correction and insertion authority held exclusively by HR (FR-011), publish/edit/unpublish/feature control of news (FR-003 to FR-006), and category assignment (FR-008) |
| STK-002 Miguel Torres — Software Engineer, technical adviser | High influence; clarifies engineering questions for technical roles; does not build the system | Every engineering question answered against the declared constraints (CON-006, CON-011 to CON-014, CON-017) with no open assumption carried into design |
| STK-003 Infrastructure Team — operates AD and Keycloak | High influence; low interest in portal features; will not modify AD | The portal as a .NET application on the existing internal Windows Server estate (CON-010, CON-013); AD untouched and read-only (CON-006); no work asked of them on Keycloak (CON-010, CON-014) |
| STK-004 Cuba Corp Employees — 200 people, 3 offices | Medium influence; end users | Clock in/out and own current-month history (FR-001), read news and filter by category (FR-002), find a colleague's phone and email in under 10 seconds (FR-007, AC-003), with no training required (AC-004) |

## Product Overview

**What the portal is.** One internal site with three surfaces behind a single corporate sign-in:

- **Clocking** — an employee sees the one button that matches their current status, presses it, and the time is recorded and confirmed (FR-001). A clocking made while the corporate network is down for up to 5 minutes is not lost (AC-005).
- **News** — HR publishes, edits, unpublishes and features items; employees read them newest first, filter by the four declared categories, and see the featured item as a banner (FR-002 to FR-006).
- **Directory** — employees search colleagues and filter by worker category; HR assigns or clears a category from the directory screen (FR-007, FR-008).
- **HR oversight** — HR views all clockings, corrects or inserts one, and exports the month as CSV (FR-009 to FR-011).

**System boundary.** A UML use-case diagram of the boundary — actors on the boundary line, the eleven use cases inside it — is the primary statement of what the portal does:

```plantuml
@startuml
title Portal — system boundary, actors and use cases

left to right direction
skinparam packageStyle rectangle

actor "Employee\nSTK-004" as EMP
actor "HR Administrator\nHR AD group, NFR-005" as HR
actor "Keycloak\nOIDC identity provider\ninternal, CON-014" as KC
actor "Active Directory\nLDAP directory and AD groups\nexternal, CON-006" as AD

rectangle "Portal — Cuba Corp Employee Portal" {
  usecase "UC-001 Clock In and Clock Out" as UC001
  usecase "UC-002 Read Internal News" as UC002
  usecase "UC-003 Publish News Item" as UC003
  usecase "UC-004 Edit Published News Item" as UC004
  usecase "UC-005 Unpublish News Item" as UC005
  usecase "UC-006 Feature News Item" as UC006
  usecase "UC-007 Search Employee Directory" as UC007
  usecase "UC-008 Assign Worker Category" as UC008
  usecase "UC-009 Export Monthly Clocking CSV" as UC009
  usecase "UC-010 View All Employees' Clockings" as UC010
  usecase "UC-011 Correct or Insert Clockings" as UC011
}

EMP --> UC001
EMP --> UC002
EMP --> UC007
HR --> UC003
HR --> UC004
HR --> UC005
HR --> UC006
HR --> UC008
HR --> UC009
HR --> UC010
HR --> UC011
KC --> UC001
AD --> UC007
AD --> UC008

note bottom of KC
  Every use case requires corporate SSO (NFR-004) and
  AD-group authorization (NFR-005). Both are cross-cutting
  mechanisms held in the Supplementary Specification,
  not use cases.
end note
note bottom of AD
  UC-007 and UC-008 read the six AD-owned fields over LDAP
  (CON-006); nothing is written back to AD.
end note
@enduml
```

**Not in scope** — excluded by the stakeholder; each line is a boundary the team polices, not a gap to close:

- Native mobile apps (responsive web only).
- Push notifications.
- Integration with the payroll system.
- Vacation and sick-leave management.
- Biometric clocking (AD username/password only).
- Any Keycloak work of any kind — no realm design, no client provisioning scripts, no Keycloak hosting, no Keycloak in the deployment diagram as something we install.
- Writing back to Active Directory or editing employee fields anywhere in the portal.
- Any local copy of the employee, sync job, reconciliation screen or conflict resolution.
- A news archive screen.
- Hard deletion of a news item (unpublish hides it, the record stays for the audit trail).
- Any offline mode beyond the clocking retry — no PWA, no service worker, no installable app, no client cache of the directory or the news.
- Any permission model beyond the two AD-group levels — no role matrix, no permission screen, no rule reading the worker category to decide access.
- Any rule that features a news item by itself (no most-recent, no most-read, no expiry — HR flags it and HR unflags it).

## Features

Every feature below delivers value to a named actor and traces to a declared requirement. Scope is a ceiling: a capability not listed here needs a Change Request.

**Clocking — employee**

| Feature | Value to the actor | Traces to |
|---|---|---|
| One-button clock in and clock out matching current status | The employee records entry or exit in one press and sees a confirmation with the exact time | FR-001, AC-001 |
| Own current-month clocking history | The employee checks their own month without asking HR | FR-001 |
| Clocking survives a network outage of up to 5 minutes | A press is held in the browser and retried; the recorded time is the time the button was pressed; a duplicate press is rejected by an idempotency key | AC-005 |

**Clocking — HR**

| Feature | Value to the actor | Traces to |
|---|---|---|
| All employees' clockings in one view | HR sees the month as it stands and spots the incomplete day | FR-010 |
| Correction and insertion of a clocking | The day an employee forgot to close becomes a complete, true record, with the original never overwritten and the change audited with who, when, previous value and reason | FR-011, CON-002, NFR-003 |
| Monthly CSV export | HR hands over the month in the declared column contract, Madrid local time, one row per employee per day with at least one clocking | FR-009, CON-009, CON-008 |

**Internal news**

| Feature | Value to the actor | Traces to |
|---|---|---|
| Read news newest first, filter by the four declared categories | Employees get one current feed instead of mass email | FR-002, CON-021 |
| Featured item banner | The one item HR chose appears above the feed | FR-002, FR-006, CON-003 |
| Publish, edit, unpublish | HR corrects a typo without republishing, hides an item without destroying the trail, and every action is audited | FR-003, FR-004, FR-005, CON-004, NFR-003 |
| Manual featuring | HR sets or clears the flag; at most one item is featured; un-featuring may leave none | FR-006, CON-003 |

**Corporate directory**

| Feature | Value to the actor | Traces to |
|---|---|---|
| Search colleagues by name, department or office | Phone and email found in under 10 seconds | FR-007, AC-003 |
| Worker category shown as a column and used as a filter | The directory answers "who is on the list" without a local copy of employee data | FR-007, CON-005 |
| Assign or clear worker category from the directory screen | HR maintains the one person field the portal owns, from a closed list of four values, every change audited | FR-008, CON-005, CON-007, NFR-003 |

**Cross-cutting**

| Feature | Value to the actor | Traces to |
|---|---|---|
| Corporate sign-in through the existing Keycloak federation to Active Directory | No second credential; the employee arrives already identified | NFR-004 |
| Two authorization levels from AD group membership — HR and everybody else | The right people publish and correct; everyone else reads | NFR-005 |
| Internal-network-only reachability, Chrome and Edge | The portal opens only where it should, on the browser staff already run | NFR-007, NFR-006 |

## Assumptions and Dependencies

- **Keycloak is internal and already operating.** The OIDC client is registered and its credentials are with the team (CON-010, CON-014); login is testable from day one.
- **Active Directory is the only home of the six non-category employee fields** and is never modified (CON-006). It is operated by STK-003, not by the team building the portal.
- **The team develops against stand-ins** — a test OIDC issuer and a test directory carrying the declared attributes, including entries with an empty job title or extension (CON-017). Validation against the real Keycloak and AD is done by Infrastructure with HR and reaches the team before Elaboration closes.
- **R001 — AD attribute gaps (P=3, I=3, exposure 9, Significant).** Job title and extension may not be filled consistently across the three offices; the directory will show gaps unless tested early. Mitigation is the stand-in directory carrying empty-attribute entries (CON-017) — it tests the behaviour, not the real data.
- **R002 — clocking adoption (P=3, I=2, exposure 6, Moderate).** Employees may keep using Excel out of habit; BG-003 and AC-004 measure adoption at 80% within 3 months, with no prior training.
- **Risks are accepted** under the sponsor's pre-granted risk acceptance policy; every team-identified risk is numbered from R003 onwards and must not cut or defer declared scope.
- **No data migration.** The portal starts empty; historical Excel sheets stay on the shared drive as a read-only archive (CON-018).
- **PostgreSQL backup is Infrastructure's existing practice**, confirmed in writing with a verified restore test (CON-020).
- **The UI visual layer is fixed** by `docs/inputs/employee-portal-design.html`, committed to the repository and mandatory (CON-019).

## Constraints

| Constraint | Effect on the solution |
|---|---|
| CON-001 | At most one clocking pair per employee per calendar day; a pair never crosses midnight; an open clocking at midnight is an incomplete day and every export row is keyed by that single date |
| CON-002 | Only HR corrects or inserts a clocking; the original is never overwritten in place or deleted; every correction is audited with who, when, previous value and a free-text reason; no self-service correction screen for employees |
| CON-003 | At most one featured news item at any moment, wherever the change comes from; featuring is a manual flag HR sets or clears; unpublishing the featured item un-features it and promotes nobody |
| CON-004 | Unpublishing hides and never deletes; no news archive screen; newest first plus the category filter is the whole browse surface |
| CON-005 | Worker category is a closed list of exactly four values — Full-time, Part-time, Contractor, Intern; at most one per worker, may be empty with no default invented; descriptive only, used in the directory column/filter and the CSV export |
| CON-006 | The six non-category employee fields live in Active Directory, read over LDAP, read-only in the portal; no edit form and no local copy |
| CON-007 | The portal's own person record is the two-column link AD user id → category; no synchronisation, no reconciliation, no conflict resolution |
| CON-008 | All three offices are Europe/Madrid; clockings are stored in UTC and displayed in Europe/Madrid; no multi-timezone case |
| CON-009 | CSV EmployeeId is the AD sAMAccountName, read from the authenticated session and written as-is; no mapping table |
| CON-010 | AD and Keycloak are external systems operated by Infrastructure, who will not modify AD; the portal is a .NET application on the existing internal Windows Server estate |
| CON-011 | Backend is .NET 10 with a REST API |
| CON-012 | Frontend is Razor Pages, no SPA — no client-side framework and no client-side router; a page-level script on an already-rendered page is permitted, and the clocking page needs one for the retry criterion |
| CON-013 | PostgreSQL 18, latest stable major at project start; patch level floats, major pinned; installed by Infrastructure on the same estate |
| CON-014 | Keycloak runs inside the corporate network; the OIDC redirect is an intra-network call; login keeps working with no internet link |
| CON-015 | Build and test run on the hosted CI of the configured SCM provider; CI holds no production data or credentials and never deploys |
| CON-016 | No budget or token cap; iteration spend is measured and forecast, never used to cut or defer declared scope |
| CON-017 | Development is against stand-ins with placeholder issuer, client id, client secret, LDAP host, bind account and base DN held in configuration, never in code; the real values go in at deployment |
| CON-018 | No data migration — the portal starts empty and records clockings from go-live; the historical Excel sheets stay on the shared drive as a read-only archive |
| CON-019 | `docs/inputs/employee-portal-design.html` is mandatory and authoritative for the UI visual layer |
| CON-020 | Backup and restore of the PostgreSQL instance are Infrastructure's existing practice; not part of this project |
| CON-021 | News category is a closed list of exactly four values — General, HR, IT, Events; not configurable; HR selects from it when publishing or editing, employees filter the news by it |

## Other Product Requirements
**Non-functional requirements** — outlined here, thresholds and their verification owned by the Supplementary Specification:

- **NFR-001** Performance: page load under 3 seconds on the corporate network, measured as the employee experiences it; clock in/out operation under 1 second.
- **NFR-002** Availability: extended working hours Monday–Friday 07:00–19:00 with fault tolerance inside the corporate network; no 24/7 operation.
- **NFR-003** Audit traceability: who and when for every publish, edit and unpublish, and for every worker-category change; who, when, previous value and free-text reason for every clocking HR corrected or inserted; written for compliance and read directly from the database — no in-portal audit view; no external compliance regime and no retention period mandated.
- **NFR-004** Corporate SSO through the existing Keycloak federating Active Directory.
- **NFR-005** Two authorization levels from AD group membership — HR and employee — and nothing more; the worker category never drives access control.
- **NFR-006** Current versions of Chrome and Edge.
- **NFR-007** Accessible only from the internal corporate network.
- **NFR-008** Accessibility baseline: at least AA contrast, visible focus, interaction targets of at least 40px, full keyboard-only operability.
- **NFR-009** UI language is English, with two actors addressed on screen: Employee and HR Administrator.

**Business goals the portal is measured against**

- **BG-001** Halve HR time spent managing clocking records, news publishing and directory data.
- **BG-002** 100% of new clocking records captured in the portal instead of shared Excel sheets.
- **BG-003** At least 80% of the 200 employees actively using the portal within 3 months of launch.

**Acceptance criteria** — the conditions a reviewer verifies:

- **AC-001** An employee clocks in and out without help from HR or the development team.
- **AC-002** An HR Administrator publishes a news item without technical assistance.
- **AC-003** Any employee finds a colleague's phone or email in under 10 seconds.
- **AC-004** 80% of employees complete at least one clocking with no prior training.
- **AC-005** A clocking made while the corporate network is down for up to 5 minutes is not lost: the press is held in the browser (localStorage), the POST is retried for up to 5 minutes, the server accepts the client timestamp and rejects duplicates by an idempotency key; the rule applies to clocking only — directory and news show a no-connection message and cache nothing; beyond 5 minutes the employee reports it to HR.

**Interface obligations stated as requirements**

```plantuml
@startuml
title Portal — interface obligations: the three external edges the Vision commits to

left to right direction
skinparam componentStyle rectangle

actor "Employee / HR Administrator" as USER
actor "Keycloak\ninternal OIDC provider — CON-014" as KC
actor "Active Directory\noperated by Infrastructure — CON-006" as AD
actor "CSV consumer\nHR downloads the file" as CSV

rectangle "Cuba Corp Employee Portal" as P {
  component "Authentication boundary\nOIDC client — NFR-004" as AUTH
  component "Directory read boundary\nLDAP — six AD-owned fields, read-only" as DIR
  component "Clocking report export\nCSV contract of FR-009" as EXP
}

USER --> AUTH : corporate AD credentials
AUTH --> KC : OIDC authorization code flow — intra-network
KC --> AUTH : session carrying the AD group claim —\nHR / employee level (NFR-005)
AUTH --> USER : authenticated session

DIR --> AD : LDAP read — name, job title, department,\noffice, email, extension (CON-006)
AD --> DIR : field values — job title or extension may be empty (R001)
note bottom of DIR
  READ-ONLY: the portal writes nothing to AD (CON-006).
  No LDAP group-membership read exists — the authorization
  level comes from the session's AD group claim (NFR-005)
end note

EXP --> CSV : EmployeeId, FullName, WorkerCategory, Date,\nClockIn, ClockOut, HoursWorked, Corrected (FR-009)
@enduml
```

- The CSV export contract of FR-009 — column order `EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected`, one calendar month in Europe/Madrid, ISO 8601 date, 24-hour HH:mm times without seconds, HoursWorked two-decimal hours computed from recorded times and empty when the clock-out is missing, Corrected Y or N, one row per employee per day with at least one clocking.
- LDAP read of the six AD-owned directory fields (CON-006); the HR/employee authorization level comes from the session's AD group claim (NFR-005) — the portal performs no LDAP group-membership read.
- OIDC authentication against the existing Keycloak (NFR-004, CON-014).
