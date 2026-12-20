## Document Control
- Phase: Elaboration
- Status: Draft — Elaboration iteration 1
- Milestone Target: Lifecycle Architecture (LCA)

## Boundary Classes and Navigation Map

### Boundary classes per screen

Eleven boundary classes, one per screen or client-side control, all inside COMP-001 Portal Pages. The screen-to-use-case mapping and the navigation model live in the Use-Case Model, Interaction storyboards — the state machine there is the navigation map; this section names the class that renders each state. The UI Designer opened the Design Class numbering with CLS-001..CLS-011; the Designer continues from CLS-012.

```plantuml
@startuml
title Portal — boundary classes per screen and the application interface each one calls

skinparam classAttributeIconSize 0

package "Presentation — COMP-001 Portal Pages, Razor Pages, no SPA (CON-012)" {
  class "CLS-001 SignInPage" as SignIn <<view>>
  class "CLS-002 ClockingView" as CLK <<view>>
  class "CLS-003 NewsView" as NEWS <<view>>
  class "CLS-004 DirectoryView" as DIR <<view>>
  class "CLS-005 NewsAdminView" as NADM <<view>>
  class "CLS-006 NewsFormPage" as NFORM <<view>>
  class "CLS-007 ClockingReportPage" as REP <<view>>
  class "CLS-008 CorrectionFormPage" as CORR <<view>>
  class "CLS-009 NoConnectionView" as OFF <<view>>
  class "CLS-010 SessionExpiredPage" as EXP <<view>>
  class "CLS-011 ClockingPressScript" as SCRIPT <<control>>
}

interface "Clocking\nCOMP-002" as ICLK
interface "HRClocking\nCOMP-003" as IHRC
interface "ClockingExport\nCOMP-004" as IEXP
interface "News\nCOMP-005" as INEWS
interface "DirectorySearch\nCOMP-006" as IDIR
interface "CategoryRegistry\nCOMP-007" as ICAT

CLK --> ICLK : press; own current-month history
CLK --> IEXP : Export CSV — HR AD group only
CLK --> INEWS : featured banner on the landing view
CLK ..> SCRIPT : the one page-level script (CON-012)
SCRIPT --> ICLK : POST press + client timestamp + idempotency key

NEWS --> INEWS : list; category filter
DIR --> IDIR : search by name, department or office
DIR --> ICAT : assign or clear — HR AD group only
NADM --> INEWS : list all items; unpublish; feature
NFORM --> INEWS : publish; edit
REP --> IHRC : list a month; correction entry
REP --> IEXP : the CSV download
CORR --> IHRC : correct or insert with reason
OFF ..> OFF : no call — nothing is cached (AC-005)
EXP ..> SignIn : re-authenticate (SS-01)

note right of SCRIPT
  The only client-side state in the portal. It holds a press in
  localStorage and retries for up to 5 minutes, sending the same
  client timestamp and idempotency key (AC-005, SS-08).
end note
note bottom of DIR
  One view for both roles. The category control renders only for
  the HR AD group (NFR-005, UC-008).
end note
note bottom of ICLK
  No boundary class reaches COMP-009 Audit Trail, COMP-010 AD
  Directory Gateway or COMP-011 Portal Data Store directly — the
  dependency rule of the SAD Logical View holds at the UI boundary.
end note
@enduml
```

| Class | Screen | Serves | Calls |
|---|---|---|---|
| CLS-001 SignInPage | Sign-in | every use case (SS-01) | Keycloak OIDC redirect |
| CLS-002 ClockingView | Clocking view (Home) | UC-001; the featured banner of UC-002; the HR export entry of UC-009 | Clocking, News, ClockingExport |
| CLS-003 NewsView | News view | UC-002 | News |
| CLS-004 DirectoryView | Directory view | UC-007; the category control of UC-008 | DirectorySearch, CategoryRegistry |
| CLS-005 NewsAdminView | News view — HR | UC-004, UC-005, UC-006 | News |
| CLS-006 NewsFormPage | News form — HR | UC-003, UC-004, UC-006 | News |
| CLS-007 ClockingReportPage | Clocking report — HR | UC-010, UC-009 | HRClocking, ClockingExport |
| CLS-008 CorrectionFormPage | Correction form — HR | UC-011 | HRClocking |
| CLS-009 NoConnectionView | No connection — News and Directory | UC-002 A3, UC-007 A2 | none — nothing is cached (AC-005) |
| CLS-010 SessionExpiredPage | Session expired | every use case (SS-01) | re-authenticate |
| CLS-011 ClockingPressScript | the clocking page's page-level script | UC-001 A2, UC-001 A4 | Clocking — POST press, client timestamp, idempotency key |

### UI Patterns

The conventions every screen follows. The visual layer is fixed by `docs/inputs/employee-portal-design.html` (CON-019) — these patterns name what the Implementer, the Designer and the Technical Writer must keep consistent, not a second visual language alongside that file.

| Pattern | Rule | Source |
|---|---|---|
| Shell | Topbar (brand, user chip, Sign out) and a sidebar of four employee entries; the HR Administrator entries appear below a role separator and only for the HR AD group | CON-019, NFR-005 |
| Role visibility | An HR-only control (Export CSV, category control, the HR sidebar entries) renders only for the HR AD group, and the operation is refused server-side as well — hiding a control is never the authorization | NFR-005, SS-02 |
| Action naming | Clock In / Clock Out for the clocking button; Publish / Edit / Unpublish / Feature for news; Export CSV for the report; Save correction for a correction. One verb per action, same word on the button and in any message | CON-019 |
| Primary action placement | One primary action per screen, in the card header or the form footer; Cancel always to its left | CON-019 |
| Confirmation | The clocking confirmation states the recorded time in Europe/Madrid; a news action confirms the audit-bearing outcome (published, hidden, featured) | NFR-001, CON-008, SS-03 |
| Empty and blank values | An absent value renders as the em dash (—), never as a zero, a dash-string or an invented default — an employee with no category, an empty extension, a missing clock-out | CON-005, R001, SS-07 |
| Category vocabulary | Worker category: Full-time, Part-time, Contractor, Intern; news category: General, HR, IT, Events. Never abridged, never reordered, never extended | CON-005, CON-021 |
| Closed lists on screen | Categories appear as a select or filter chips over the four declared values; no screen adds, renames or deletes a value | CON-005, CON-021 |
| Date and time on screen | Times 24-hour HH:mm, dates written out in English (Mon Jun 22); the CSV export keeps the ISO 8601 contract — screen format never leaks into the file | FR-009, CON-008, NFR-009 |
| Failure states | Two distinct treatments: the clocking page keeps the press and retries (a held state), the news and directory pages show no-connection and cache nothing. No failure state offers an offline read | AC-005, SS-11 |
| Accessibility | AA contrast, a visible focus indicator, targets of at least 40px, full keyboard operability including the confirmation and the no-connection message | NFR-008 |
| Language and actor names | English only; the two actors are addressed on screen as Employee and HR Administrator | NFR-009 |
| Absence of screens | No archive, no delete, no audit view, no permission screen, no category administration, no employee edit form, no self-service clocking correction. These screens do not exist; none is stubbed | CON-004, CON-005, CON-006, CON-002, NFR-003, CON-021 |

## Traceability

| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| CLS-001 | UC-001, UC-002, UC-003, UC-004, UC-005, UC-006, UC-007, UC-008, UC-009, UC-010, UC-011 | Realizes | — |
| CLS-002 | UC-001, UC-002, UC-009 | Realizes | — |
| CLS-003 | UC-002 | Realizes | — |
| CLS-004 | UC-007, UC-008 | Realizes | — |
| CLS-005 | UC-004, UC-005, UC-006 | Realizes | — |
| CLS-006 | UC-003, UC-004, UC-006 | Realizes | — |
| CLS-007 | UC-009, UC-010 | Realizes | — |
| CLS-008 | UC-011 | Realizes | — |
| CLS-009 | UC-002, UC-007 | Realizes | — |
| CLS-010 | UC-001, UC-002, UC-003, UC-004, UC-005, UC-006, UC-007, UC-008, UC-009, UC-010, UC-011 | Realizes | — |
| CLS-011 | UC-001 | Realizes | — |