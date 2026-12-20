## Document Control
- Phase: Elaboration
- Status: Draft — Elaboration iteration 1
- Milestone Target: Lifecycle Architecture (LCA)

## Domain Model

The analysis model resolves the eleven use cases of the Use-Case Model into sixteen analysis classes — boundary participants already realized as CLS-001..CLS-011, eight control classes and six entity classes. Every analysis class is carried by a component of the Software Architecture Document; no analysis class sits outside the component baseline. Analysis class ids run ACL-001..ACL-016.

### Analysis classes per use case

| Use case | Boundary participant | Control | Entity |
|---|---|---|---|
| UC-001 Clock In and Clock Out | CLS-002 ClockingView, CLS-011 ClockingPressScript | ACL-001 ClockingCoordinator | ACL-002 ClockingRecord |
| UC-002 Read Internal News | CLS-003 NewsView, CLS-002 (featured banner) | ACL-011 NewsCoordinator | ACL-012 NewsItem |
| UC-003 Publish News Item | CLS-006 NewsFormPage | ACL-011 NewsCoordinator | ACL-012 NewsItem, ACL-014 AuditRecord |
| UC-004 Edit Published News Item | CLS-006 NewsFormPage | ACL-011 NewsCoordinator | ACL-012 NewsItem, ACL-014 AuditRecord |
| UC-005 Unpublish News Item | CLS-005 NewsAdminView | ACL-011 NewsCoordinator | ACL-012 NewsItem, ACL-014 AuditRecord |
| UC-006 Feature News Item | CLS-006 NewsFormPage, CLS-005 NewsAdminView | ACL-011 NewsCoordinator | ACL-012 NewsItem |
| UC-007 Search Employee Directory | CLS-004 DirectoryView | ACL-003 DirectorySearchCoordinator | ACL-004 DirectoryEntry, ACL-005 WorkerCategoryLink |
| UC-008 Assign Worker Category | CLS-004 DirectoryView | ACL-006 WorkerCategoryCoordinator | ACL-005 WorkerCategoryLink, ACL-014 AuditRecord |
| UC-009 Export Monthly Clocking CSV | CLS-007 ClockingReportPage | ACL-009 ClockingReportExporter | ACL-002 ClockingRecord, ACL-010 ExportRow |
| UC-010 View All Employees' Clockings | CLS-007 ClockingReportPage | ACL-007 ClockingOverviewCoordinator | ACL-002 ClockingRecord |
| UC-011 Correct or Insert Clockings | CLS-008 CorrectionFormPage | ACL-008 ClockingCorrectionCoordinator | ACL-002 ClockingRecord, ACL-014 AuditRecord |
| every use case (SS-01, SS-02) | CLS-001 SignInPage, CLS-010 SessionExpiredPage | ACL-015 SessionAuthorizer | — |

ACL-016 AdDirectoryGateway is a boundary participant on the external-system edge: it is the one analysis class that reaches Active Directory (CON-006) and is shared by UC-007, UC-008 and UC-009 — read only, never written.

### Analysis class model

```plantuml
@startuml
title Portal — Analysis classes: boundary, control and entity participants and the design component each resolves into

skinparam classAttributeIconSize 0

package "COMP-001 Portal Pages — boundary participants (CLS-001..CLS-011)" as PAGES {
  class "CLS-002 ClockingView" as B_CLK <<boundary>>
  class "CLS-011 ClockingPressScript" as B_SCR <<boundary>>
  class "CLS-003 NewsView" as B_NEWS <<boundary>>
  class "CLS-005 NewsAdminView" as B_NADM <<boundary>>
  class "CLS-006 NewsFormPage" as B_NFORM <<boundary>>
  class "CLS-004 DirectoryView" as B_DIR <<boundary>>
  class "CLS-007 ClockingReportPage" as B_REP <<boundary>>
  class "CLS-008 CorrectionFormPage" as B_CORR <<boundary>>
}

package "COMP-002 Clocking Service" as CLK {
  class "ACL-001 ClockingCoordinator" as ACL001 <<control>> {
    todayStatus()
    recordPress()
    currentMonthHistory()
  }
  class "ACL-002 ClockingRecord" as ACL002 <<entity>> {
    employeeAccount
    calendarDate
    kind
    pressedAtUtc
    idempotencyKey
    isCorrection
    supersedes
  }
}

package "COMP-003 HR Clocking Operations" as HROPS {
  class "ACL-007 ClockingOverviewCoordinator" as ACL007 <<control>> {
    monthOverview()
  }
  class "ACL-008 ClockingCorrectionCoordinator" as ACL008 <<control>> {
    correct()
    insert()
    validateDay()
  }
}

package "COMP-004 Clocking Report Export" as EXPORT {
  class "ACL-009 ClockingReportExporter" as ACL009 <<control>> {
    exportMonth()
    resolveNames()
    groupByEmployeeDay()
  }
  class "ACL-010 ExportRow" as ACL010 <<entity>> {
    employeeId
    fullName
    workerCategory
    date
    clockIn
    clockOut
    hoursWorked
    corrected
  }
}

package "COMP-005 News Service" as NEWS {
  class "ACL-011 NewsCoordinator" as ACL011 <<control>> {
    listPublished()
    featured()
    publish()
    edit()
    unpublish()
    setFeatured()
  }
  class "ACL-012 NewsItem" as ACL012 <<entity>> {
    title
    body
    newsCategory
    publishedAt
    isPublished
    isFeatured
  }
}

package "COMP-006 Directory Search" as DIRSEARCH {
  class "ACL-003 DirectorySearchCoordinator" as ACL003 <<control>> {
    search()
    joinCategoryByAdUserId()
  }
  class "ACL-004 DirectoryEntry" as ACL004 <<entity>> {
    name
    jobTitle
    department
    office
    email
    extension
    category
  }
}

package "COMP-007 Worker Category Registry" as CATREG {
  class "ACL-006 WorkerCategoryCoordinator" as ACL006 <<control>> {
    assign()
    clear()
  }
  class "ACL-005 WorkerCategoryLink" as ACL005 <<entity>> {
    adUserId
    category
  }
}

package "COMP-008 Identity and Authorisation" as AUTH {
  class "ACL-015 SessionAuthorizer" as ACL015 <<control>> {
    resolveCaller()
    isHrAdministrator()
    requireHr()
  }
}

package "COMP-009 Audit Trail" as AUDIT {
  class "ACL-013 AuditRecorder" as ACL013 <<control>> {
    append()
  }
  class "ACL-014 AuditRecord" as ACL014 <<entity>> {
    event
    actor
    occurredAt
    previousValue
    reason
  }
}

package "COMP-010 AD Directory Gateway" as ADGATE {
  class "ACL-016 AdDirectoryGateway" as ACL016 <<boundary>> {
    readEmployeeFields()
    readGroupMembership()
  }
}

B_SCR --> ACL001 : press with client timestamp and key
B_CLK --> ACL001 : today status; own current-month history
ACL001 --> ACL002 : records, reads

B_DIR --> ACL003 : search
ACL003 --> ACL004 : produces read-through entries
ACL003 --> ACL005 : joins by AD user id
ACL003 --> ACL016 : LDAP read
B_DIR --> ACL006 : assign or clear category
ACL006 --> ACL005 : writes
B_REP --> ACL007 : month overview
ACL007 --> ACL002 : reads
B_REP --> ACL009 : export month
ACL009 --> ACL002 : reads
ACL009 --> ACL005 : reads category
ACL009 --> ACL016 : resolves full name
ACL009 --> ACL010 : produces
B_CORR --> ACL008 : times and reason
ACL008 --> ACL002 : supersedes the effective row
B_NEWS --> ACL011 : list published
B_NADM --> ACL011 : unpublish; feature
B_NFORM --> ACL011 : publish; edit
ACL011 --> ACL012 : reads, writes
ACL011 --> ACL013 : append audit
ACL006 --> ACL013 : append audit
ACL008 --> ACL013 : append audit
ACL013 --> ACL014 : appends

ACL001 ..> ACL015 : caller identity
ACL008 ..> ACL015 : HR level
ACL011 ..> ACL015 : HR level
ACL003 ..> ACL015 : caller identity

note bottom of ACL002
  The ordinary press is NOT an audited event (SS-03): the stored row
  itself carries who (employeeAccount) and when (pressedAtUtc).
end note
note bottom of ACL015
  Every control resolves the caller through ACL-015; drawn only on the
  controls that read or change state.
end note
note bottom of ACL004
  Read-through: the six AD-owned fields are never stored (CON-006, CON-007).
end note
note bottom of ACL016
  The only analysis class that reaches Active Directory; read only,
  placeholders in configuration (CON-006, CON-017).
end note
@enduml
```

### Analysis classes: responsibilities and attributes

| Analysis class | Stereotype | Responsibility | Attributes (entity) / operations (control) | Component |
|---|---|---|---|---|
| ACL-001 ClockingCoordinator | control | Answer today's clocking status, accept a press de-duplicated by idempotency key, return the caller's own current-month history | `todayStatus()`, `recordPress()`, `currentMonthHistory()` | COMP-002 |
| ACL-002 ClockingRecord | entity | One clocking row of the append-only chain: the employee, the calendar date in Europe/Madrid, the kind, the UTC press time, the idempotency key, the correction flag and the superseded row | `employeeAccount`, `calendarDate`, `kind`, `pressedAtUtc`, `idempotencyKey`, `isCorrection`, `supersedes` | COMP-002 |
| ACL-003 DirectorySearchCoordinator | control | Match AD entries on the submitted criteria, join the category link by AD user id, apply the category filter | `search()`, `joinCategoryByAdUserId()` | COMP-006 |
| ACL-004 DirectoryEntry | entity | The read-through projection of one colleague: six AD-owned fields plus the category; never stored | `name`, `jobTitle`, `department`, `office`, `email`, `extension`, `category` | COMP-006 |
| ACL-005 WorkerCategoryLink | entity | The portal's only person record — the two-column link AD user id to category | `adUserId`, `category` | COMP-007 |
| ACL-006 WorkerCategoryCoordinator | control | Assign or clear a worker's category from the closed list and record the change | `assign()`, `clear()` | COMP-007 |
| ACL-007 ClockingOverviewCoordinator | control | Read every employee's clockings for one calendar month, grouped by employee and date; changes nothing | `monthOverview()` | COMP-003 |
| ACL-008 ClockingCorrectionCoordinator | control | Correct or insert a clocking as a new row superseding the effective one, with the mandatory reason, in the same transaction as its audit row | `correct()`, `insert()`, `validateDay()` | COMP-003 |
| ACL-009 ClockingReportExporter | control | Produce the CSV of one calendar month: one row per employee per day with a clocking, eight columns in the declared order, empty for a missing clock-out | `exportMonth()`, `resolveNames()`, `groupByEmployeeDay()` | COMP-004 |
| ACL-010 ExportRow | entity | The CSV row contract itself — the eight declared columns in order | `employeeId`, `fullName`, `workerCategory`, `date`, `clockIn`, `clockOut`, `hoursWorked`, `corrected` | COMP-004 |
| ACL-011 NewsCoordinator | control | List published items newest first, return the featured item, publish, edit, unpublish, set the featured flag under the at-most-one invariant | `listPublished()`, `featured()`, `publish()`, `edit()`, `unpublish()`, `setFeatured()` | COMP-005 |
| ACL-012 NewsItem | entity | One news item with its category from the closed list, its published flag and its featured flag | `title`, `body`, `newsCategory`, `publishedAt`, `isPublished`, `isFeatured` | COMP-005 |
| ACL-013 AuditRecorder | control | Append an audit record for the events SS-03 names, in the transaction of the change it records | `append()` | COMP-009 |
| ACL-014 AuditRecord | entity | One append-only audit row: the event, who, when, and — for a clocking correction only — the previous value and the reason | `event`, `actor`, `occurredAt`, `previousValue`, `reason` | COMP-009 |
| ACL-015 SessionAuthorizer | control | Resolve the caller's identity and AD-group level from the authenticated session and refuse a non-HR caller on an HR operation | `resolveCaller()`, `isHrAdministrator()`, `requireHr()` | COMP-008 |
| ACL-016 AdDirectoryGateway | boundary | Read the six AD-owned fields and AD group membership over LDAP; read only; placeholders from configuration | `readEmployeeFields()`, `readGroupMembership()` | COMP-010 |

### Analysis to design: the component that carries each analysis class

```plantuml
@startuml
title Portal — analysis class to design class: where each analysis participant lands in the SAD component baseline

skinparam classAttributeIconSize 0

package "Analysis model — ACL-NNN" as AN {
  class "ACL-001\nClockingCoordinator" as A1 <<control>>
  class "ACL-002\nClockingRecord" as A2 <<entity>>
  class "ACL-003\nDirectorySearchCoordinator" as A3 <<control>>
  class "ACL-004\nDirectoryEntry" as A4 <<entity>>
  class "ACL-005\nWorkerCategoryLink" as A5 <<entity>>
  class "ACL-006\nWorkerCategoryCoordinator" as A6 <<control>>
  class "ACL-007\nClockingOverviewCoordinator" as A7 <<control>>
  class "ACL-008\nClockingCorrectionCoordinator" as A8 <<control>>
  class "ACL-009\nClockingReportExporter" as A9 <<control>>
  class "ACL-010\nExportRow" as A10 <<entity>>
  class "ACL-011\nNewsCoordinator" as A11 <<control>>
  class "ACL-012\nNewsItem" as A12 <<entity>>
  class "ACL-013\nAuditRecorder" as A13 <<control>>
  class "ACL-014\nAuditRecord" as A14 <<entity>>
  class "ACL-015\nSessionAuthorizer" as A15 <<control>>
  class "ACL-016\nAdDirectoryGateway" as A16 <<boundary>>
}

package "Architecture baseline — component and interface the analysis class is carried by" as ARCH {
  interface "Clocking — COMP-002" as IC
  interface "HRClocking — COMP-003" as IHR
  interface "ClockingExport — COMP-004" as IEX
  interface "News — COMP-005" as IN
  interface "DirectorySearch — COMP-006" as ID
  interface "CategoryRegistry — COMP-007" as IKA
  interface "Authorisation — COMP-008" as IA
  interface "AuditTrail — COMP-009" as IAU
  interface "ADDirectoryRead — COMP-010" as IAD
  interface "PortalStore — COMP-011" as IST
}

A1 --> IC
A2 --> IST : record family: clocking
A3 --> ID
A4 --> IAD : read-through, never stored
A5 --> IKA
A5 --> IST : record family: category link
A6 --> IKA
A7 --> IHR
A8 --> IHR
A9 --> IEX
A10 --> IEX : the CSV row contract
A11 --> IN
A12 --> IST : record family: news item
A13 --> IAU
A14 --> IST : record family: audit
A15 --> IA
A16 --> IAD

note bottom of A4
  CON-006, CON-007: no design class persists the six AD fields.
  ACL-004 is a transient read-through value, not a record family.
end note
note bottom of A10
  FR-009 / SS-07: the eight columns of the CSV contract are
  ACL-010's attributes and nothing else.
end note
@enduml
```

### Nonfunctional constraints resolved at analysis-class level

| Constraint | Class it binds | What the class must hold |
|---|---|---|
| NFR-001 — clocking under 1 s | ACL-001, ACL-002 | The press is one row write and no external call; ACL-001 calls no audit recorder — the stored row carries who and when (SS-03) |
| AC-005 / SS-08 — retry and idempotency | ACL-001, ACL-002 | Accept the client timestamp as `pressedAtUtc`; de-duplicate on `idempotencyKey`; a repeated key returns the stored row and writes nothing |
| CON-001 — one pair per day, never across midnight | ACL-002, ACL-008 | `calendarDate` is resolved in Europe/Madrid at accept time and stored; at most one effective row of each kind per employee per date |
| CON-008 — stored UTC, shown Madrid | ACL-002, ACL-010 | `pressedAtUtc` in UTC; the day is a stored date; the export writes Madrid local `HH:mm` |
| CON-003 — at most one featured | ACL-011, ACL-012 | `setFeatured()` clears the previous featured item in the same transaction; the invariant is a store constraint, not a form check |
| CON-004 — unpublish hides, never deletes | ACL-011, ACL-012 | `unpublish()` sets `isPublished` false; no delete operation exists |
| CON-005, CON-021 — closed value lists | ACL-005, ACL-006, ACL-011, ACL-012 | `category` and `newsCategory` take only the four declared values; `clear()` removes the link; no default is invented |
| CON-006, CON-007 — AD is the only home | ACL-004, ACL-005, ACL-016 | ACL-004 is never persisted; ACL-005 has exactly two attributes; ACL-016 never writes |
| R001 — empty AD attributes | ACL-003, ACL-004, ACL-009 | An absent attribute stays absent — never a zero, never a default |
| CON-002, NFR-003 — correction and audit | ACL-008, ACL-013, ACL-014 | The correction is a new row superseding the effective one; the audit row commits in the same transaction; only the clocking audit carries `previousValue` and `reason` |
| NFR-005 — two AD-group levels | ACL-015 | Two levels only, resolved from the session; the worker category never participates |
| NFR-002, NFR-007 | ACL-001 … ACL-016 | No scheduler, no background worker, no client cache: every class is request-scoped and serves one request only |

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
| ACL-001 | UC-001 | Realizes | — |
| ACL-001 | AC-005, CON-001 | Derives | — |
| ACL-002 | UC-001, UC-011 | Realizes | — |
| ACL-002 | CON-001, CON-008 | Derives | — |
| ACL-003 | UC-007 | Realizes | — |
| ACL-003 | CON-006, R001 | Derives | — |
| ACL-004 | UC-007 | Realizes | — |
| ACL-004 | CON-006 | Derives | — |
| ACL-005 | UC-007, UC-008 | Realizes | — |
| ACL-005 | CON-005, CON-007 | Derives | — |
| ACL-006 | UC-008 | Realizes | — |
| ACL-006 | CON-005, NFR-003 | Derives | — |
| ACL-007 | UC-010 | Realizes | — |
| ACL-007 | FR-010 | Derives | — |
| ACL-008 | UC-011 | Realizes | — |
| ACL-008 | CON-002 | Derives | — |
| ACL-009 | UC-009 | Realizes | — |
| ACL-009 | FR-009 | Derives | — |
| ACL-010 | UC-009 | Realizes | — |
| ACL-010 | FR-009 | Derives | — |
| ACL-011 | UC-002, UC-003, UC-004, UC-005, UC-006 | Realizes | — |
| ACL-011 | CON-003, CON-021 | Derives | — |
| ACL-012 | UC-002, UC-003, UC-004, UC-005, UC-006 | Realizes | — |
| ACL-012 | CON-004, CON-021 | Derives | — |
| ACL-013 | UC-003, UC-004, UC-005, UC-008, UC-011 | Realizes | — |
| ACL-013 | NFR-003 | Derives | — |
| ACL-014 | UC-003, UC-004, UC-005, UC-008, UC-011 | Realizes | — |
| ACL-014 | NFR-003 | Derives | — |
| ACL-015 | UC-001, UC-002, UC-003, UC-004, UC-005, UC-006, UC-007, UC-008, UC-009, UC-010, UC-011 | Realizes | — |
| ACL-015 | NFR-004, NFR-005 | Derives | — |
| ACL-016 | UC-007, UC-009 | Realizes | — |
| ACL-016 | CON-006, CON-017 | Derives | — |
