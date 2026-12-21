## Document Control
- Phase: Construction
- Status: Approved — Construction iteration 1
- Milestone Target: Initial Operational Capability (IOC)
## Functionality
**SS-01 Corporate SSO authentication — NFR-004, CON-010, CON-014, CON-017.** The portal is an OIDC client of the existing Keycloak, which federates Active Directory. Every use case requires an authenticated session; the employee signs in with corporate AD credentials and no separate portal credential exists. Keycloak runs inside the corporate network, so the OIDC redirect is an intra-network call and login keeps working with no internet link. The client is already registered and its credentials are with the team. No Keycloak work of any kind is in scope — no realm design, no client provisioning, no hosting. Development uses placeholder issuer, client id and client secret held in configuration, never in code.

**SS-02 AD-group authorization — NFR-005.** Two authorization levels, both from Active Directory group membership: members of the HR AD group may publish, edit, unpublish and feature news, manage worker categories, view all clockings, correct or insert clockings, and export the CSV; everybody else is an employee with read access to news and the directory plus their own clockings. That is the whole model: no role matrix, no permission screen, no per-category rule, and the worker category never drives access control. Authorization is enforced server-side on every request, not by hiding navigation.

**SS-03 Mandatory audit traceability — NFR-003.** Written for compliance and read directly from the database by whoever needs it; there is no in-portal audit view and building one is out of scope. No external compliance regime applies and no retention period is mandated. Audited events, the content each record carries, and the subject it must name:

| Audited event | Recorded content | Subject the record must name |
|---|---|---|
| Publish a news item (UC-003) | author, timestamp | the news item |
| Edit a published news item (UC-004) | author, timestamp | the news item |
| Unpublish a news item (UC-005) | author, timestamp | the news item |
| Change a worker category (UC-008) | author, timestamp | the worker |
| Correct or insert a clocking (UC-011) | who, when, previous value, free-text reason — the only case that also carries a previous value and a reason | the worker and the calendar date |

The subject column is what makes each row attributable to the thing it attests: NFR-003 requires that a reader of the database can tell which news item was published, edited or unpublished, whose worker category changed, and whose day was corrected — an audit row that names only who and when cannot answer that, and the event plus the actor do not identify the item, the worker or the day. The subject is part of the record, not a join the reader performs.

Those four news and category events and the HR correction or insertion are the only audited events. The employee's own clock-in or clock-out press is not one: the stored clocking row already carries who (the AD sAMAccountName from the authenticated session) and when (the client timestamp, stored in UTC) — no audit record is written on that path. Employee fields are read-only from AD, so there is nothing to audit there. The audit record is append-only and is never removed by an unpublish: unpublishing hides, it never deletes (CON-004).

**SS-04 Clocking day rule — CON-001.** At most one clocking pair per employee per calendar day; a pair never crosses midnight because Cuba Corp runs no shift spanning a date boundary. A clocking still open at midnight is an incomplete day. Every export row is keyed by that single calendar date, evaluated in Europe/Madrid.

**SS-05 Closed value lists — CON-005, CON-021.** Two closed lists, both fixed for this project, neither configurable, no screen to create or rename a value, no additional value without a Change Request:

- **Worker category** — Full-time, Part-time, Contractor, Intern. A worker has at most one category and it may be empty; employees without a category still appear in the directory and the export with the field blank, and no default value may be invented. Descriptive only: used in the directory column that also filters it and in the CSV export column.
- **News category** — General, HR, IT, Events. HR selects the value when publishing or editing an item; employees filter the news by it.

**SS-06 Featured-at-most-one invariant — CON-003.** At most one news item is featured at any moment. The invariant must hold wherever the change comes from, not only in the form HR happens to use. Featuring is a manual flag HR sets when publishing or editing — never automatic, no criteria, dates or rules that promote an item. Featuring one un-features the previous; HR may un-feature and leave none, in which case the banner does not appear; unpublishing the featured item un-features it and never promotes another.

**SS-07 CSV export contract — FR-009, CON-009, CON-008.**

- Columns, in this order, exactly: `EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected`
- `EmployeeId` is the AD sAMAccountName, read from the authenticated session and written as-is; no mapping table.
- Scope: one calendar month in Europe/Madrid, 00:00 on the first day to 23:59:59 on the last day, timestamps written in Madrid local time.
- `Date` ISO 8601 (`2026-06-22`); `ClockIn` and `ClockOut` 24-hour `HH:mm` without seconds (`08:02`, `17:03`); `HoursWorked` decimal hours with two decimals (`8.25`) computed from the recorded clocking times — not from the minute-rounded values shown; `Corrected` is `Y` when HR corrected or inserted any clocking of that day, `N` otherwise.
- A day with a clock-out missing exports with `ClockOut` and `HoursWorked` empty — a zero would assert the employee worked no hours; the row is still exported so the incident stays visible to whoever fixes it.
- One row per employee per day that has at least one clocking; a day with no clocking produces no row.

**SS-08 Clocking retry and idempotency — AC-005.** Where a clocking press is held, declared: the clocking page keeps the press in browser localStorage and retries the POST for up to 5 minutes. The server accepts the timestamp the client sends — the time the employee pressed, not the time the server received it — and rejects duplicates by an idempotency key. One action, one queue, one entity: two presses by the same employee cannot conflict, so there is nothing to reconcile. Applies to clocking only; the directory and the news need the network and show a no-connection message, caching nothing. Beyond 5 minutes the employee reports the clocking to HR.

**SS-09 No local copy of employee data — CON-006, CON-007.** The six non-category fields (name, job title, department, office, email, extension) live in Active Directory, are read over LDAP and are read-only in the portal: no edit form, no local copy, no synchronisation, no reconciliation screen, no conflict resolution. The portal's own person record is the two-column link AD user id → category and nothing else; the portal goes to AD by id and reads the rest.

**SS-10 No data migration — CON-018.** The portal starts empty and records clockings from go-live onwards. The historical Excel sheets stay on the shared drive as a read-only archive and are not imported.

**SS-11 Internal-network-only reachability — NFR-007.** The portal is reachable only from the internal corporate network. It is not published outside it and no hosted or cloud endpoint serves it. This is the runtime reachability of the portal only: the build and test toolchain runs on the hosted CI of the configured SCM provider and never deploys (CON-015). No offline mode exists beyond SS-08 — no PWA, no service worker, no installable app, and no client cache of the directory or the news.

**SS-12 Clocking correction rule — CON-002.** Only HR corrects or inserts a clocking; the employee who forgot to clock out asks HR. A correction is recorded as a new fact carrying who, when, the previous value and a free-text reason; the original record is never overwritten in place and never deleted, and the audit trail keeps it. The export states the corrected times with `Corrected` = Y (SS-07). There is no self-service correction screen for employees: the employee's own path ends at SS-08's five-minute window, beyond which the clocking is reported to HR. The rule governs clockings; an edit to an already-published news item is a separate goal (UC-004), not a correction of this kind.

```plantuml
@startuml
title Portal — how use cases depend on the Supplementary Specification mechanisms

left to right direction
skinparam packageStyle rectangle

package "Use cases (Use-Case Model)" as UCS {
  usecase "UC-001 Clock In / Clock Out" as UC001
  usecase "UC-002 Read Internal News" as UC002
  usecase "UC-003 Publish News Item" as UC003
  usecase "UC-004 Edit Published News Item" as UC004
  usecase "UC-005 Unpublish News Item" as UC005
  usecase "UC-006 Feature News Item" as UC006
  usecase "UC-007 Search Directory" as UC007
  usecase "UC-008 Assign Worker Category" as UC008
  usecase "UC-009 Export Monthly CSV" as UC009
  usecase "UC-010 View All Clockings" as UC010
  usecase "UC-011 Correct / Insert Clocking" as UC011
}

package "Supplementary Specification — cross-cutting mechanisms, NOT use cases" as SS {
  rectangle "SS-01 Corporate SSO\nNFR-004 - OIDC via Keycloak\nfederating AD" as SS01
  rectangle "SS-02 AD-group authorization\nNFR-005 - HR / employee only" as SS02
  rectangle "SS-03 Audit recording\nNFR-003 - who, when, subject\nplus previous value, reason" as SS03
  rectangle "SS-04 Clocking day rule\nCON-001 - one pair per day" as SS04
  rectangle "SS-05 Closed value lists\nCON-005 worker - CON-021 news" as SS05
  rectangle "SS-06 Featured-at-most-one\nCON-003" as SS06
  rectangle "SS-07 CSV contract\nFR-009 - CON-009" as SS07
  rectangle "SS-08 Clocking retry and idempotency\nAC-005 - localStorage, client\ntimestamp, idempotency key" as SS08
  rectangle "SS-09 No local copy of employee data\nCON-006 - CON-007 - LDAP read\nonly, two-column category link" as SS09
  rectangle "SS-11 Internal-network-only access\nNFR-007 - no offline mode\nbeyond SS-08" as SS11
  rectangle "SS-12 Clocking correction rule\nCON-002 - HR only, original\nnever overwritten or deleted" as SS12
}

UC001 ..> SS01 : <<include>>
UC002 ..> SS01 : <<include>>
UC003 ..> SS01 : <<include>>
UC004 ..> SS01 : <<include>>
UC005 ..> SS01 : <<include>>
UC006 ..> SS01 : <<include>>
UC007 ..> SS01 : <<include>>
UC008 ..> SS01 : <<include>>
UC009 ..> SS01 : <<include>>
UC010 ..> SS01 : <<include>>
UC011 ..> SS01 : <<include>>

UC003 ..> SS02 : <<include>>
UC004 ..> SS02 : <<include>>
UC005 ..> SS02 : <<include>>
UC006 ..> SS02 : <<include>>
UC008 ..> SS02 : <<include>>
UC009 ..> SS02 : <<include>>
UC010 ..> SS02 : <<include>>
UC011 ..> SS02 : <<include>>

UC003 ..> SS03 : <<include>>
UC004 ..> SS03 : <<include>>
UC005 ..> SS03 : <<include>>
UC008 ..> SS03 : <<include>>
UC011 ..> SS03 : <<include>>

UC001 ..> SS04 : <<include>>
UC009 ..> SS04 : <<include>>
UC010 ..> SS04 : <<include>>
UC011 ..> SS04 : <<include>>

UC002 ..> SS05 : <<include>>
UC003 ..> SS05 : <<include>>
UC004 ..> SS05 : <<include>>
UC007 ..> SS05 : <<include>>
UC008 ..> SS05 : <<include>>
UC009 ..> SS05 : <<include>>

UC002 ..> SS06 : <<include>>
UC003 ..> SS06 : <<include>>
UC005 ..> SS06 : <<include>>
UC006 ..> SS06 : <<include>>

UC009 ..> SS07 : <<include>>

UC001 ..> SS08 : <<include>>
UC007 ..> SS09 : <<include>>
UC008 ..> SS09 : <<include>>
UC009 ..> SS09 : <<include>>

UC002 ..> SS11 : <<include>>
UC007 ..> SS11 : <<include>>

UC011 ..> SS12 : <<include>>

note bottom of SS11
  SS-11 holds for every use case: the portal is reachable only
  from the internal corporate network (NFR-007). Drawn once for
  the two use cases whose failure path names the no-connection
  message, to keep the diagram readable.
end note
note bottom of SS09
  SS-10 No data migration (CON-018) is a project-level constraint:
  the portal starts empty, so no use case includes it.
end note
note bottom of SS12
  UC-011 is the only use case that corrects or inserts a clocking.
  The employee's own press (UC-001) never corrects anything, and
  no self-service correction screen exists.
end note
@enduml
```
## Usability
Each declared usability requirement with its quantified threshold and how it is checked.

| Declared source | Threshold | Verification |
|---|---|---|
| **NFR-009** — UI language | English throughout; the two actors are addressed on screen as Employee and HR Administrator | every screen label read against the two addresses NFR-009 names |
| **NFR-008** — contrast | at least AA contrast | contrast ratio measured on every foreground/background pair in the implemented UI |
| **NFR-008** — visible focus | a visible focus indicator on every focusable element | keyboard traversal of every screen; the focused element is always visible |
| **NFR-008** — target size | interaction targets of at least 40px | every clickable control measured in the rendered UI |
| **NFR-008** — keyboard operability | every user-facing flow completable by keyboard alone, including the clocking confirmation and the no-connection message | a keyboard-only pass of every flow |
| **AC-003** — directory lookup | a colleague's phone or email found in under 10 seconds | timed from the directory page to the colleague's entry on screen; the search surface of the design reference — one name search input with department, office and worker-category selects (CON-019) — and results showing the six AD fields plus the category |
| **AC-004** — clocking with no training | 80% of the 200 employees complete at least one clocking with no prior training | measured on the live portal with the declared population — not on CI evidence (R010) |

**The visual layer is fixed, not a matter of taste.** CON-019 makes `docs/inputs/employee-portal-design.html` mandatory and authoritative for the UI visual layer, not only for its structure; the portal implements it, and the NFR-008 thresholds are checked against the design-system header it declares. A deviation from that reference is a defect against CON-019, not a design choice.

**One page-level script, on one page (CON-012).** The clocking page carries the page-level script for the retry criterion (SS-08); every other page is Razor Pages with no client-side framework and no client-side router.

**What is not declared.** No screen-reader conformance level beyond NFR-008's four stated points is declared, and none is added here. No task-completion-time threshold exists for any flow other than AC-003's 10 seconds; none is set here.

**The one button matching the employee's status.** AC-004's mechanism is the clocking page presenting the single button that matches the employee's current status (UC-001 main flow step 1) — no instruction, no training, no help page.

**Where each threshold is observed.** The screen inventory, the navigation topology and the wireframes these checks are run against are the interaction storyboards in the Use-Case Model.

```plantuml
@startuml
title Portal — usability thresholds and how each one is measured

rectangle "AC-003" as AC3 {
  rectangle "Find a colleague's phone or email" as A1
  rectangle "under 10 seconds" as A2
}
rectangle "AC-004" as AC4 {
  rectangle "80% of 200 employees complete\nat least one clocking" as B1
  rectangle "with no prior training" as B2
}
rectangle "NFR-008 accessibility" as ACC {
  rectangle "at least AA contrast" as C1
  rectangle "visible focus" as C2
  rectangle "interaction targets at least 40px" as C3
  rectangle "full keyboard-only operability" as C4
}
rectangle "NFR-009 language" as LANG {
  rectangle "UI language: English" as L1
  rectangle "actors addressed: Employee,\nHR Administrator" as L2
}
rectangle "Measure" as M {
  rectangle "AC-003: timed from the directory\npage to the colleague's entry on screen" as M1
  rectangle "AC-004: measured on the live portal\nwith the 200 employees, not on CI evidence" as M2
  rectangle "NFR-008: contrast ratio, focus indicator,\ntarget size, keyboard-only pass" as M3
  rectangle "NFR-009: every screen label" as M4
}

A1 --> A2
B1 --> B2
AC3 ..> M1
AC4 ..> M2
ACC ..> M3
LANG ..> M4

note bottom of M
  CON-019: docs/inputs/employee-portal-design.html is authoritative for the
  UI visual layer and is the reference the NFR-008 thresholds are checked against.
  CON-012: one page-level script on the clocking page — no client-side framework,
  no client-side router anywhere.
end note
@enduml
```
## Reliability
Each declared reliability threshold, with the failure event it bounds and the evidence that verifies it.

| Declared source | Threshold | Failing event it bounds | Verification |
|---|---|---|---|
| **NFR-002** — availability during extended working hours | Monday–Friday, 07:00–19:00 Europe/Madrid, with fault tolerance inside the corporate network | unavailability inside that window | the portal answers requests throughout the window on the corporate network |
| **AC-005 / SS-08** — a clocking press survives a network outage | up to 5 minutes; the recorded time is the moment of the press, never the moment the server received it | a clocking lost, or recorded at a time the employee did not press | the retry path exercised end to end: network dropped at press, POST retried, the stored timestamp equal to the press time |
| **AC-005 / SS-08** — a duplicate press stores no second clocking | one clocking row per idempotency key | two clockings from one press | the same idempotency key submitted twice returns the first recorded time and stores nothing further |
| **CON-001** — a clocking still open at midnight | fixed as an incomplete day for that calendar date only; never carried to the next day | a pair spanning a date boundary | a clock-in with no clock-out on day N appears as incomplete on N, absent on N+1 |
| **CON-004** — unpublishing | hides the item; the record is never deleted | loss of the audit trail through a user action | no delete path exists; an unpublish leaves the item and its audit record in place |
| **CON-020** — the PostgreSQL instance | Infrastructure's existing backup and restore practice, confirmed in writing with a verified restore test | loss of the store | outside this project — no backup design, tooling or restore procedure is built here |

**Outside the declared availability window.** 24/7 operation is not required, and no availability percentage is declared for any period. No recovery-time objective and no recovery-point objective is declared; the CON-020 row states the declared position — the restore practice is Infrastructure's, verified by them, not designed here.

**The 5-minute boundary is where the portal's responsibility ends.** Beyond 5 minutes the browser stops retrying and the employee reports the clocking to HR (SS-12); the day is corrected under UC-011 with who, when, previous value and reason. No longer queue, no offline submission, and no client cache of anything else exists (SS-11).

**Failure behaviour of the other surfaces.** The directory and the news require the network and show the no-connection message; nothing is copied locally, so there is nothing to cache or synchronise (AC-005).

```plantuml
@startuml
title Portal — NFR-002 availability window and the reliability thresholds that bind each failure path

rectangle "NFR-002 declared window" as WIN {
  rectangle "Monday to Friday" as D
  rectangle "07:00 to 19:00 Europe/Madrid" as H
  rectangle "Fault tolerance within the\ncorporate network" as FT
}
rectangle "Outside the window" as OUT {
  rectangle "24/7 operation is NOT required" as N247
}
rectangle "Declared reliability thresholds" as TH {
  rectangle "AC-005 / SS-08: a clocking press survives\na network outage of up to 5 minutes" as R1
  rectangle "AC-005 / SS-08: a duplicate press stores\nno second clocking — idempotency key" as R2
  rectangle "CON-001: a clocking open at midnight is\nan incomplete day for that date only" as R3
  rectangle "CON-004: unpublish hides, never deletes —\nno user action destroys the audit trail" as R4
  rectangle "CON-020: backup and restore is\nInfrastructure's existing practice" as R5
}
rectangle "Not declared" as ND {
  rectangle "No availability percentage" as N1
  rectangle "No recovery-time or\nrecovery-point objective" as N2
}

WIN --> TH : thresholds apply here
OUT --> ND : no threshold binds

note bottom of TH
  Each threshold is stated with the event that fails it: a clocking lost
  inside the 5-minute window, a duplicate clocking stored, a pair carried
  across midnight, or a deleted news item.
end note
@enduml
```
## Performance
Two performance thresholds are declared, and both are quantified. No other performance threshold is declared and none is set here.

| Declared source | Threshold | Measured span | Verification |
|---|---|---|---|
| **NFR-001** — page load on the corporate network | under 3 seconds | from the browser's request to the page displayed and usable, including the clocking page's page-level script | timed at the browser on the corporate network; the employee-experienced span is the measure |
| **NFR-001** — the clock in / clock out operation | under 1 second | from the press of the Clock In / Clock Out button to the confirmation shown | timed at the browser on the corporate network |

**The page-load measure is the whole page load, not the server's share of it.** Server response time is the engineering target that makes the 3-second span achievable; it is not a substitute for the measure. A server that answers in 200 ms while the page takes 4 seconds to become usable fails NFR-001.

**Load basis.** The declared population: 200 employees across 3 offices (STK-004). No concurrent-user profile, no throughput figure, no percentile, and no resource-usage ceiling is declared — and none is to be set here. Any such figure entering later enters as `[RECOMMENDATION — requires CR]`.

**The monthly CSV export carries no threshold of its own.** No export duration or file-size threshold is declared (UC-009); nothing is set here.

**What the clocking threshold does not cover.** The retry path of AC-005 (SS-08) does not carry it: in that path the network is down and the confirmation is not shown until the network returns. The under-1-second threshold governs the press while the corporate network answers; the operation runs against one page-level script on an already-rendered Razor Pages page (CON-012).

```plantuml
@startuml
title Portal — performance thresholds, the measure each names and the verification each requires

rectangle "NFR-001 — page load" as PT01 {
  rectangle "Start: the browser's request" as S1
  rectangle "End: page displayed and usable,\nincluding the clocking page's script" as E1
  rectangle "Threshold: under 3 seconds" as T1
}
rectangle "NFR-001 — clocking operation" as PT02 {
  rectangle "Start: the press of the\nClock In / Clock Out button" as S2
  rectangle "End: the confirmation shown" as E2
  rectangle "Threshold: under 1 second" as T3
}
rectangle "Verification" as V {
  rectangle "Measured at the browser on the\ncorporate network — the employee's measure" as V1
  rectangle "Server response time: an engineering\ntarget, NOT the measure" as V2
  rectangle "Load basis: 200 employees, 3 offices\n(the declared population)" as V3
}

S1 --> E1 : whole span measured
E1 ..> T1 : bounded by
S2 --> E2 : whole span measured
E2 ..> T3 : bounded by
T1 ..> V1 : verified by
T3 ..> V1 : verified by
V2 ..> V1 : serves, does not replace

note bottom of V
  No throughput, concurrency or resource-usage threshold is declared,
  and none is set here. A percentile or a concurrent-user profile is
  not a declared value — it would enter only as a Recommendation.
  The monthly CSV export (UC-009) is likewise given no threshold of its own.
end note
@enduml
```
## Supportability
Each declared supportability constraint with the check that proves it holds.

| Declared source | What it fixes | Verification |
|---|---|---|
| **CON-011** | backend is .NET 10 with a REST API | the built service targets .NET 10 and exposes the portal's REST API |
| **CON-012** | frontend is Razor Pages, no client-side framework, no client-side router; one page-level script on the clocking page (SS-08) | no client-side framework or router in the delivered pages; the clocking page's script is the only page-level script |
| **CON-013** | PostgreSQL 18 — major pinned, patch level floats | the instance the portal connects to reports major version 18 |
| **CON-017** | OIDC and LDAP values are placeholder configuration (issuer, client id, client secret, LDAP host, bind account, base DN), never in code | a search of the source tree finds no real credential; the settings are read from configuration |
| **CON-017, R001** | development and test run against stand-ins the team controls: a test OIDC issuer and a test directory carrying the declared attributes, including entries whose job title or extension is empty | the test directory holds such entries and the directory page renders the empty fields without a default |
| **SS-03** | the audit is read directly from the database; no in-portal audit view is built | no audit screen exists in the delivered UI |
| **CON-005, CON-021** | the two closed value lists are fixed data with no administration screen; a change needs a Change Request | no screen creates, renames or deletes a category value |
| **CON-010** | the portal is a .NET application on the existing internal Windows Server estate; no new platform kind is introduced for Infrastructure | deployment is Infrastructure's, on the estate they already operate |

**Validation against the real Keycloak and AD is not team work to plan.** Infrastructure, with HR, validates against the real systems and the result reaches the team before Elaboration closes (CON-017). The team's obligation is that every use case works correctly against the stand-ins; the availability, configuration and ownership of Keycloak and AD are Infrastructure's, not risks of this project.

```plantuml
@startuml
title Portal — what is configuration and what is fixed data

package "Configuration — placeholder values, never in code (CON-017)" as CFG {
  rectangle "OIDC: issuer, client id,\nclient secret" as OIDC
  rectangle "LDAP: host, bind account,\nbase DN" as LDAP
}
note bottom of CFG
  Infrastructure writes the real values at deployment.
  Development and test point the same settings at
  stand-ins the team controls — a test OIDC issuer
  and a test directory carrying empty job title and
  extension entries (CON-017, R001).
end note

package "Fixed data — no administration screen (CON-005, CON-021)" as FIX {
  rectangle "Worker category\nFull-time | Part-time |\nContractor | Intern" as WC
  rectangle "News category\nGeneral | HR | IT | Events" as NC
}
note bottom of FIX
  A fifth value or a rename needs a Change Request.
  No screen creates, renames or deletes a value.
end note

package "Technology baseline — pinned (CON-011, CON-012, CON-013, NFR-006)" as TECH {
  rectangle ".NET 10\nREST API" as NET
  rectangle "Razor Pages\nno client-side framework,\nno client-side router" as RP
  rectangle "PostgreSQL 18\nmajor pinned, patch floats" as PG
  rectangle "Current Chrome and Edge" as BR
}

CFG ..> TECH : consumed by
FIX ..> TECH : data in the portal store
@enduml
```
## Design Constraints
| Constraint | Constraint on the design |
|---|---|
| CON-006 | The six non-category employee fields are read from Active Directory over LDAP and are read-only in the portal; no edit form, no local copy |
| CON-007 | The portal's only person record is the two-column link AD user id → category; no synchronisation, no reconciliation, no conflict resolution |
| CON-008 | All three offices are in Europe/Madrid; clockings are stored in UTC and displayed in Europe/Madrid; no multi-timezone case, no normalisation to design |
| CON-009 | CSV EmployeeId is the AD sAMAccountName, taken from the authenticated session, written as-is; no mapping table |
| CON-010 | AD and Keycloak are operated by Infrastructure, who will not modify AD; the portal is a .NET application on the existing internal Windows Server estate — no new platform kind for them |
| CON-014 | Keycloak runs inside the corporate network; the OIDC redirect is an intra-network call; no cloud node for Keycloak in any deployment view |
| CON-015 | Build and test run on the hosted CI of the configured SCM provider; CI holds no production data or credentials and never deploys — deployment is done by Infrastructure |
| CON-016 | No token budget or cap exists and none is to be set; declared scope is never cut or deferred to fit an estimate |
| CON-018 | No data migration — the portal starts empty and records clockings from go-live; the historical Excel sheets stay on the shared drive as a read-only archive |
| CON-019 | The UI visual layer is fixed by `docs/inputs/employee-portal-design.html` and is mandatory |
| CON-012 | No SPA: no client-side framework and no client-side router; page-level script permitted and required on the clocking page |
| CON-013 | PostgreSQL 18 major pinned; installed by Infrastructure on the existing estate |
| CON-011 | .NET 10 backend exposing a REST API |

```plantuml
@startuml
title Portal — design constraints and the boundary they draw

rectangle "Portal (inside the boundary)" as IN {
  rectangle "Razor Pages UI\nCON-012 - no SPA" as UI
  rectangle ".NET 10 REST API\nCON-011" as API
  rectangle "PostgreSQL 18\nCON-013" as DB
  rectangle "Clockings\nnews items\ncategory link\nCON-007 - two columns only" as DATA
}

rectangle "Outside the boundary — never written, never copied" as OUT {
  rectangle "Active Directory\nCON-006 - LDAP read only,\noperated by Infrastructure" as AD
  rectangle "Keycloak\nCON-014 - internal, existing,\nnot deployed by this project" as KC
  rectangle "Historical Excel sheets\nCON-018 - read-only archive,\nnot imported" as XL
  rectangle "Payroll system\nout of scope" as PAY
}

UI ..> API : CON-011
API ..> DB : CON-013
DB ..> DATA
API ..> AD : LDAP read\nno write, no local copy
UI ..> KC : OIDC redirect\nintra-network call

note right of AD
  CON-006 - the six non-category fields live only in AD.
  CON-007 - the portal's own person record is the
  two-column link AD user id to category, and nothing else.
end note
note bottom of OUT
  CON-015: the hosted CI builds and tests, holds no production
  data or credentials and never deploys. Deployment is Infrastructure's.
  CON-016: no token cap exists and none is to be set.
  CON-019: the UI visual layer is fixed by
  docs/inputs/employee-portal-design.html.
end note
@enduml
```
## Interfaces
| Interface | Direction | Contract |
|---|---|---|
| Keycloak — OIDC | Portal → Keycloak (inside the corporate network) | OIDC authorization-code sign-in federating AD; the client is already registered and its credentials are held in configuration (NFR-004, CON-010, CON-014, CON-017). No Keycloak deployment, provisioning or realm design belongs to this project. The AD group claim carried in the resulting session is the only source of the HR/employee authorization level (NFR-005) |
| Active Directory — LDAP | Portal → AD (read only) | Reads the six employee fields only: name, job title, department, office, email, extension (CON-006). The portal performs no LDAP group-membership read — the authorization level comes from the session's AD group claim, not from a directory query (NFR-005, NFR-004). No write to AD anywhere. Development against a stand-in directory carrying empty job title and extension entries (CON-017, R001) |
| CSV export file | Portal → HR (download) | The contract of SS-07: eight columns in the declared order, one calendar month in Europe/Madrid, ISO 8601 date, 24-hour HH:mm without seconds, two-decimal hours, `Corrected` Y/N, one row per employee per day with at least one clocking (FR-009, CON-009) |
| REST API | Razor Pages client → backend | The portal's own API between its pages and its backend (CON-011); the clocking POST carries the client timestamp and the idempotency key (AC-005, SS-08) |
| PostgreSQL | Backend → database | The portal's own store: clockings, news items, the worker-category link, audit records (CON-013). Its backup and restore are Infrastructure's existing practice (CON-020) |
| Browser → portal | Employee / HR → portal | Internal corporate network only (NFR-007, SS-11); current Chrome and Edge (NFR-006); no offline mode beyond the clocking retry (AC-005, SS-08) |

```plantuml
@startuml
title Portal — runtime interface interactions (Supplementary Specification, Interfaces)

actor "Employee / HR Administrator\ncurrent Chrome or Edge — NFR-006" as USER
boundary "Razor Pages UI\ninternal network only — NFR-007" as UI
control "REST API\n.NET 10 — CON-011" as API
database "PostgreSQL 18\nclockings, news items, category link, audit" as DB
participant "Keycloak\nOIDC, inside the corporate network — CON-014" as KC
participant "Active Directory\nLDAP read-only — CON-006" as AD

USER -> UI : open the portal
activate UI
UI -> KC : OIDC authorization-code request
KC --> UI : authenticated session and AD group membership\n(HR or employee — NFR-005)
note right of KC
  Internal to the network: the redirect is an
  intra-network call and login needs no internet link.
  Not deployed, provisioned or designed by this project
  (CON-010, CON-014).
  The AD group claim in this session is the only
  source of the HR/employee level — the portal
  performs no LDAP group-membership read.
end note

UI -> API : request carrying the authenticated session
activate API

alt clocking (UC-001)
  API -> DB : store the clocking with the client timestamp,\nrejecting a duplicate idempotency key (AC-005)
  DB --> API : stored in UTC (CON-008)
else directory search (UC-007)
  API -> AD : LDAP read of the six AD-owned fields
  AD --> API : entries — job title or extension may be empty (R001)
  API -> DB : read the worker-category link by AD user id
  DB --> API : AD user id to category (may be absent — CON-005)
else news, category assignment, HR oversight, CSV export
  API -> DB : read or write the portal's own store
  DB --> API : result
end

alt the network or AD is unreachable
  API --> UI : error
  UI --> USER : the no-connection message — nothing is cached (AC-005)
else success
  API --> UI : response
  UI --> USER : page displayed and usable (NFR-001)
end

deactivate API
deactivate UI

note over DB
  The audit record of NFR-003 is written to this store and read
  directly from the database; no in-portal audit view exists.
end note
@enduml
```
## Applicable Standards
- **Closed value lists** — worker category: Full-time, Part-time, Contractor, Intern (CON-005); news category: General, HR, IT, Events (CON-021).
- **Date and time representation** — dates ISO 8601 (`2026-06-22`) in the CSV export; times 24-hour `HH:mm` without seconds; hours as a two-decimal decimal number; storage in UTC, display and export in Europe/Madrid (FR-009, CON-008).
- **UI accessibility** — at least AA contrast, visible focus, interaction targets of at least 40px, full keyboard-only operability (NFR-008).
- **UI language** — English; actor labels on screen are Employee and HR Administrator (NFR-009).
- **Browser support** — current versions of Chrome and Edge (NFR-006).
- **Technology baseline** — .NET 10, Razor Pages, REST API, PostgreSQL 18 (CON-011, CON-012, CON-013).
- No external regulatory or compliance standard is declared as applying; NFR-003 states that no external compliance regime applies and no retention period is mandated.

```plantuml
@startuml
title Portal — applicable standards and where each one binds

rectangle "Declared standards — no external compliance regime applies (NFR-003)" as STD {
  rectangle "Closed value lists\nCON-005 - CON-021" as S1
  rectangle "Date and time format\nFR-009 - CON-008" as S2
  rectangle "UI accessibility\nNFR-008" as S3
  rectangle "UI language\nNFR-009" as S4
  rectangle "Browser support\nNFR-006" as S5
  rectangle "Technology baseline\nCON-011 - CON-012 - CON-013" as S6
}

rectangle "Where each one binds" as WHERE {
  rectangle "Directory filter, CSV column,\nnews filter" as W1
  rectangle "CSV export file,\nstorage in UTC, display Madrid" as W2
  rectangle "Every screen" as W3
  rectangle "Every screen label" as W4
  rectangle "Every page load" as W5
  rectangle "Every build" as W6
}

S1 ..> W1
S2 ..> W2
S3 ..> W3
S4 ..> W4
S5 ..> W5
S6 ..> W6

note bottom of STD
  The four news categories and four worker categories are the
  only enumerated standards fixed for this project; a fifth value
  needs a Change Request.
end note
@enduml
```
