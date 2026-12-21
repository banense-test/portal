## Document Control
- Phase: Construction
- Status: Draft — Construction iteration 2
- Milestone Target: Initial Operational Capability (IOC)
## Design Overview
The design resolves the sixteen analysis classes ACL-001..ACL-016 into sixteen design classes CLS-012..CLS-027 carried by the ten components COMP-002..COMP-011 of the Software Architecture Document, behind eleven interfaces INT-001..INT-011. Fifteen design classes carry an analysis class — fourteen resolving one-to-one, and ACL-007 and ACL-008 carried together by CLS-014 HrClockingService; CLS-027 PortalStore is the persistence class with no analysis-class counterpart. COMP-012 Portal Host and Publication Boundary offers INT-011 and carries no design class. The eleven boundary classes CLS-001..CLS-011 the UI Designer authored stay unchanged; every one of them reaches the application layer through an interface and none of them reaches COMP-009, COMP-010 or COMP-011 directly.

One contract sits beside INT-001..INT-011: **API-001 `POST /api/clocking/press`**, the HTTP entry of COMP-002. The clocking press is the one write a browser makes itself, so its page-level script CLS-011 (CON-012) cannot call an interface in process — the press travels API-001, is handled by `ClockingPressHandler`, and only then reaches INT-001 `RecordPressAsync`. `ClockingDay` and `ClockingPressHandler` are the two supporting classes the C-1 slice added; each is part of the contract of the class that declares it and carries no CLS label.

| Section | What it fixes |
|---|---|
| Domain Model | The analysis classes ACL-001..ACL-016 and the component each resolves into |
| Use-Case Realizations | SEQ-001..SEQ-008 — for each collaboration the analysis-level sequence diagram, the resolution of every lifeline to its design class and interface operation, and a design-level sequence diagram in design classes, INT-NNN operations and CLS-027 repository calls covering all eleven use cases; SEQ-001 resolved over API-001 and the UC-009 month-refusal amendment |
| Design Packages and Classes | The design classes per package with full signatures, the package organisation, the two state machines, the persisted entity classes with the record family each one holds, API-001 and the two supporting classes, and the composition root with the testability seams |
| Interface Contracts | INT-001..INT-011 and API-001 — operation signatures with preconditions and postconditions; the refusal contract — the typed refusal each operation raises and the inline state that answers it; the INT-005 refusal table; the INT-009 query contract — AdSearchQuery's criteria and the AD attribute mapping rule; and API-001's answer handling — the pending-press state machine of CLS-011 and the 401 SS-01 translation |
| Persistent Data Classes | The four persisted design entity classes, their record family and the store invariant each one depends on — stated under Design Packages and Classes; the column-level physical design belongs to the Database Designer |
| Boundary Classes and Navigation Map | The boundary classes CLS-001..CLS-011 and the UI patterns (UI Designer's section) |
| Capsules, Protocols and Signals | Not applicable — no capsule design exists; the Development Case records `real-time-system = false` |
## Domain Model
The analysis model resolves the eleven use cases of the Use-Case Model into sixteen analysis classes — boundary participants already realized as CLS-001..CLS-011, nine control classes, six entity classes and one boundary participant on the external-system edge. Every analysis class is carried by a component of the Software Architecture Document; no analysis class sits outside the component baseline. Analysis class ids run ACL-001..ACL-016.

ACL-016 AdDirectoryGateway is a boundary participant on the external-system edge: it is the one analysis class that reaches Active Directory (CON-006), and it is shared by UC-007 and UC-009 — read only, never written. It carries one responsibility only, the six AD-owned employee fields; the HR level is resolved from the AD group claim of the authenticated session by ACL-015 SessionAuthorizer (NFR-005, SS-02).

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
    append(event, actor, occurredAt)
    appendSubjectOfEvent()
  }
  class "ACL-014 AuditRecord" as ACL014 <<entity>> {
    event
    actor
    occurredAt
    previousValue
    reason
    subjectNewsItemId
    subjectAdUserId
    subjectCalendarDate
  }
}

package "COMP-010 AD Directory Gateway" as ADGATE {
  class "ACL-016 AdDirectoryGateway" as ACL016 <<boundary>> {
    readEmployeeFields()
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
ACL011 --> ACL013 : append audit with the news item as subject
ACL006 --> ACL013 : append audit with the worker as subject
ACL008 --> ACL013 : append audit with the worker and the day as subject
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
  controls that read or change state. The HR level comes from the AD
  group claim of the authenticated session (NFR-005, SS-02).
end note
note bottom of ACL004
  Read-through: the six AD-owned fields are never stored (CON-006, CON-007).
end note
note bottom of ACL016
  The only analysis class that reaches Active Directory; read only,
  placeholders in configuration (CON-006, CON-017).
  One responsibility only: the six AD-owned employee fields. Group
  membership is not read here — the HR level is resolved from the AD
  group claim of the authenticated session by ACL-015 (NFR-005, SS-02).
end note
note bottom of ACL014
  NFR-003: the row names its subject. Exactly the subject attributes of
  its event are present — the news item for the three news events, the
  worker for CategoryChanged, the worker and the calendar date for
  ClockingCorrected. previousValue and reason are carried for
  ClockingCorrected only.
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
| ACL-006 WorkerCategoryCoordinator | control | Assign or clear a worker's category from the closed list and record the change against that worker | `assign()`, `clear()` | COMP-007 |
| ACL-007 ClockingOverviewCoordinator | control | Read every employee's clockings for one calendar month, grouped by employee and date; changes nothing | `monthOverview()` | COMP-003 |
| ACL-008 ClockingCorrectionCoordinator | control | Correct or insert a clocking as a new row superseding the effective one, with the mandatory reason, in the same transaction as its audit row, which names the worker and the day | `correct()`, `insert()`, `validateDay()` | COMP-003 |
| ACL-009 ClockingReportExporter | control | Produce the CSV of one calendar month: one row per employee per day with a clocking, eight columns in the declared order, empty for a missing clock-out | `exportMonth()`, `resolveNames()`, `groupByEmployeeDay()` | COMP-004 |
| ACL-010 ExportRow | entity | The CSV row contract itself — the eight declared columns in order | `employeeId`, `fullName`, `workerCategory`, `date`, `clockIn`, `clockOut`, `hoursWorked`, `corrected` | COMP-004 |
| ACL-011 NewsCoordinator | control | List published items newest first, return the featured item, publish, edit, unpublish, set the featured flag under the at-most-one invariant, recording each of the three recorded events against the item it happened to | `listPublished()`, `featured()`, `publish()`, `edit()`, `unpublish()`, `setFeatured()` | COMP-005 |
| ACL-012 NewsItem | entity | One news item with its category from the closed list, its published flag and its featured flag | `title`, `body`, `newsCategory`, `publishedAt`, `isPublished`, `isFeatured` | COMP-005 |
| ACL-013 AuditRecorder | control | Append an audit record for the events SS-03 names, in the transaction of the change it records, carrying the subject the event names | `append()`, `appendSubjectOfEvent()` | COMP-009 |
| ACL-014 AuditRecord | entity | One append-only audit row: the event, who, when, the subject the event happened to, and — for a clocking correction only — the previous value and the reason | `event`, `actor`, `occurredAt`, `previousValue`, `reason`, `subjectNewsItemId`, `subjectAdUserId`, `subjectCalendarDate` | COMP-009 |
| ACL-015 SessionAuthorizer | control | Resolve the caller's identity and AD-group level from the authenticated session and refuse a non-HR caller on an HR operation | `resolveCaller()`, `isHrAdministrator()`, `requireHr()` | COMP-008 |
| ACL-016 AdDirectoryGateway | boundary | Read the six AD-owned employee fields over LDAP; read only; placeholders from configuration. Group membership is not its responsibility — the HR level comes from the AD group claim of the session (ACL-015) | `readEmployeeFields()` | COMP-010 |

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
note bottom of A14
  NFR-003: the subject attributes are the audit row's attribution —
  subjectNewsItemId for the three news events, subjectAdUserId for
  CategoryChanged and ClockingCorrected, subjectCalendarDate for
  ClockingCorrected only. The subject columns of TBL-004 are the
  store-side carrying of exactly these attributes.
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
| CON-002, NFR-003 — correction, attribution and audit | ACL-008, ACL-013, ACL-014 | The correction is a new row superseding the effective one; the audit row commits in the same transaction and names its subject — the news item for the three news events, the worker for `CategoryChanged`, the worker and the calendar date for `ClockingCorrected`; only the clocking audit carries `previousValue` and `reason` |
| NFR-005 — two AD-group levels | ACL-015 | Two levels only, resolved from the session; the worker category never participates; ACL-016 reads no group membership |
| NFR-002, NFR-007 | ACL-001 … ACL-016 | No scheduler, no background worker, no client cache: every class is request-scoped and serves one request only |

## Use-Case Realizations
Eight realizations, SEQ-001..SEQ-008, covering all eleven use cases. Each is a collaboration of the boundary classes CLS-001..CLS-011 and the analysis classes ACL-001..ACL-016. A participant's message signature fixes the operation the class diagram declares.

| SEQ | UC | Scope of the realization |
|---|---|---|
| SEQ-001 | UC-001 Clock In and Clock Out | Main flow, alternative A4 (double submit), the AC-005 network outage path, own current-month history |
| SEQ-002 | UC-007 Search Employee Directory | Main flow, empty AD attribute (R001), the category filter, the LDAP-unreachable path |
| SEQ-003 | UC-009 Export Monthly Clocking CSV | The Madrid month window, the eight-column contract, the empty-vs-zero rule, the directory-unreachable path |
| SEQ-004 | UC-011 Correct or Insert Clockings | The superseding row, the same-transaction audit row, the validation refusals and the rollback |
| SEQ-005 | UC-003, UC-004, UC-005, UC-006 | The four news write paths and the featured-at-most-one invariant |
| SEQ-006 | UC-002 Read Internal News | The published list, the featured banner or none, the category filter, the no-connection path |
| SEQ-007 | UC-008 Assign Worker Category | The closed list validation, the two-column link write, the same-transaction audit row |
| SEQ-008 | UC-010 View All Employees' Clockings | The read-only oversight surface; no write path starts here |

### SEQ-001 — UC-001 Clock In and Clock Out

```plantuml
@startuml
title SEQ-001 UC-001 Clock In and Clock Out — realization: the press, the idempotency key and the AC-005 retry

actor "Employee\nSTK-004" as EMP
boundary "CLS-002\nClockingView" as VIEW
boundary "CLS-011\nClockingPressScript" as SCRIPT
control "ACL-015\nSessionAuthorizer" as AUTH
control "ACL-001\nClockingCoordinator" as COORD
entity "ACL-002\nClockingRecord" as REC

EMP -> VIEW : open the clocking page
activate VIEW
VIEW -> AUTH : resolveCaller()
activate AUTH
AUTH --> VIEW : Caller(account, level)
deactivate AUTH
VIEW -> COORD : todayStatus(caller.account)
activate COORD
COORD -> REC : findEffective(account, calendarDate = Madrid today)
activate REC
REC --> COORD : effective clock-in and clock-out, or none
deactivate REC
COORD --> VIEW : ClockingStatus (Open | Complete)
deactivate COORD
VIEW --> EMP : the one button matching the status (CON-001)
deactivate VIEW

EMP -> SCRIPT : press the button
activate SCRIPT
SCRIPT -> SCRIPT : stamp = now()\nkey = uuid()
note right of SCRIPT
  AC-005: the press time is the moment of the press,
  never the moment the server receives it.
end note
SCRIPT -> AUTH : resolveCaller()
AUTH --> SCRIPT : Caller(account, level)
SCRIPT -> COORD : recordPress(account, kind, pressedAtUtc, idempotencyKey)
activate COORD

alt server reachable — key not seen before
  COORD -> COORD : calendarDate = Madrid date of pressedAtUtc
  COORD -> REC : insert(account, calendarDate, kind, pressedAtUtc, idempotencyKey)
  activate REC
  REC --> COORD : stored row
  deactivate REC
  COORD --> SCRIPT : RecordedTime(pressedAtUtc)
  SCRIPT --> EMP : confirmation, time in Europe/Madrid (under 1 s — NFR-001)
else key already seen — a retry or a double submit
  COORD -> REC : findByKey(idempotencyKey)
  activate REC
  REC --> COORD : the row that key produced
  deactivate REC
  COORD --> SCRIPT : RecordedTime — the same time as the first answer
  note right of COORD
    AC-005: one action, one queue, one entity.
    A duplicate press is a no-op and writes nothing.
  end note
  SCRIPT --> EMP : confirmation — the same time
else server unreachable — corporate network down
  SCRIPT -> SCRIPT : hold the press in localStorage;\nretry the POST for up to 5 minutes\nwith the same stamp and key
  note right of SCRIPT
    Beyond 5 minutes the browser stops retrying and
    the employee reports the clocking to HR (SS-12).
    No audit row is written on this path (SS-03).
  end note
end
deactivate COORD
deactivate SCRIPT

EMP -> VIEW : open own current-month history
activate VIEW
VIEW -> COORD : currentMonthHistory(account, month)
activate COORD
COORD -> REC : findByAccountAndMonth(account, month)
activate REC
REC --> COORD : clocking rows, stored in UTC
deactivate REC
COORD --> VIEW : the month's clockings, times in Europe/Madrid (CON-008)
deactivate COORD
VIEW --> EMP : the month's history, including any HR correction
deactivate VIEW
@enduml
```

Alternative A1 (a complete pair already exists today) is carried by `todayStatus`: it returns Complete and the view renders the completed day rather than a button — no message of SEQ-001 stores a second pair.

### SEQ-002 — UC-007 Search Employee Directory

```plantuml
@startuml
title SEQ-002 UC-007 Search Employee Directory — realization: the read-through LDAP read and the category join

actor "Employee\nSTK-004" as EMP
boundary "CLS-004\nDirectoryView" as VIEW
control "ACL-015\nSessionAuthorizer" as AUTH
control "ACL-003\nDirectorySearchCoordinator" as COORD
entity "ACL-004\nDirectoryEntry" as ENTRY
entity "ACL-005\nWorkerCategoryLink" as LINK
boundary "ACL-016\nAdDirectoryGateway" as GATE

EMP -> VIEW : submit search (name | department | office)\n+ optional worker-category filter
activate VIEW
VIEW -> AUTH : resolveCaller()
activate AUTH
AUTH --> VIEW : Caller(account, level)
deactivate AUTH
VIEW -> COORD : search(criteria, categoryFilter)
activate COORD

COORD -> GATE : readEmployeeFields(criteria)
activate GATE
note right of GATE
  The criteria are pushed into the LDAP filter; the six
  AD-owned fields are read per request. No local copy exists
  (CON-006, CON-007).
end note
GATE --> COORD : AdUserRecord[] — jobTitle or extension may be empty (R001)
deactivate GATE

COORD -> ENTRY : project each AdUserRecord
COORD -> LINK : findByAdUserIds(ids)
activate LINK
LINK --> COORD : AD user id to category, absent for some (CON-005)
deactivate LINK

alt LDAP unreachable or fails
  COORD --> VIEW : DirectoryReadUnavailable
  VIEW --> EMP : the no-connection message — nothing is cached (AC-005)
else the read answered
  opt categoryFilter given
    COORD -> COORD : keep entries whose category matches;\nan entry with no category never matches (CON-005)
  end
  opt a criterion or a filter matches no entry
    COORD -> COORD : empty result list
  end
  COORD --> VIEW : DirectoryEntry[] (six AD fields + category)
  deactivate COORD
  VIEW --> EMP : colleague list — an empty attribute renders empty,\nno default invented (R001)
  deactivate VIEW
end
@enduml
```

### SEQ-003 — UC-009 Export Monthly Clocking CSV

```plantuml
@startuml
title SEQ-003 UC-009 Export Monthly Clocking CSV — realization: the month window and the eight-column contract

actor "HR Administrator\nHR AD group — NFR-005" as HR
boundary "CLS-007\nClockingReportPage" as PAGE
control "ACL-015\nSessionAuthorizer" as AUTH
control "ACL-009\nClockingReportExporter" as EXP
entity "ACL-002\nClockingRecord" as REC
entity "ACL-005\nWorkerCategoryLink" as LINK
entity "ACL-010\nExportRow" as ROW
boundary "ACL-016\nAdDirectoryGateway" as GATE

HR -> PAGE : choose the calendar month, ask for the export
activate PAGE
PAGE -> AUTH : requireHr()
activate AUTH
AUTH --> PAGE : HrAdministrator, or refused
deactivate AUTH

alt caller is not in the HR AD group
  PAGE --> HR : refused server-side — nothing read, nothing exported
else HR level
  PAGE -> EXP : exportMonth(month)
  activate EXP

  EXP -> REC : findByMadridMonth(month)
  activate REC
  note right of REC
    Window: 00:00 on the first day to 23:59:59 on the last day,
    Europe/Madrid (SS-07, CON-008). Each row carries the
    employee account recorded from their own session (CON-009).
  end note
  REC --> EXP : clockings with calendarDate, kind, pressedAtUtc,\nidempotencyKey, isCorrection, supersedes
  deactivate REC

  EXP -> LINK : findByAdUserIds(accounts)
  LINK --> EXP : AD user id to category or absent
  EXP -> GATE : readEmployeeFields(accounts)
  activate GATE
  GATE --> EXP : FullName per account — or a read failure
  deactivate GATE

  alt Active Directory unreachable
    EXP --> PAGE : DirectoryReadUnavailable
    PAGE --> HR : the no-connection state — no partial file is produced
    note right of EXP
      FullName cannot be resolved and no local copy
      exists (CON-006, AC-005).
    end note
  else the directory answered
    EXP -> EXP : groupByEmployeeDay(clockings) —\none row per employee per calendar date with at least one clocking
    EXP -> ROW : build one ExportRow per employee-day
    activate ROW
    ROW --> EXP : ExportRow(employeeId, fullName, workerCategory,\ndate, clockIn, clockOut, hoursWorked, corrected)
    note right of ROW
      FR-009, SS-07: Date ISO 8601; ClockIn and ClockOut 24-hour
      HH:mm without seconds, Madrid local; HoursWorked two decimals
      from the recorded times; Corrected Y when a correction row
      exists for that employee and date; ClockOut and HoursWorked
      EMPTY where no clock-out exists — never a zero; WorkerCategory
      empty where no link exists.
    end note
    deactivate ROW
    EXP -> EXP : write the eight columns in the declared order
    EXP --> PAGE : the CSV stream
    deactivate EXP
    PAGE --> HR : the file — nothing in the store was modified
  end
end
deactivate PAGE
@enduml
```

### SEQ-004 — UC-011 Correct or Insert Clockings

```plantuml
@startuml
title SEQ-004 UC-011 Correct or Insert Clockings — realization: the superseding row and its audit row in one transaction

actor "HR Administrator\nHR AD group — NFR-005" as HR
boundary "CLS-008\nCorrectionFormPage" as FORM
control "ACL-015\nSessionAuthorizer" as AUTH
control "ACL-008\nClockingCorrectionCoordinator" as CORR
control "ACL-013\nAuditRecorder" as AUDIT
entity "ACL-002\nClockingRecord" as REC
entity "ACL-014\nAuditRecord" as AUD

HR -> FORM : pick employee and calendar date, choose\ncorrect or insert, enter the times and the reason
activate FORM
FORM -> AUTH : requireHr()
activate AUTH
AUTH --> FORM : HrAdministrator, or refused
deactivate AUTH

alt caller is not in the HR AD group
  FORM --> HR : refused server-side — no self-service path exists (CON-002)
else HR level
  FORM -> CORR : correct(account, calendarDate, kind, time, reason)\n| insert(account, calendarDate, kind, time, reason)
  activate CORR

  CORR -> CORR : validateDay(calendarDate, times, kind)
  note right of CORR
    CON-001: the times belong to that single calendar day in
    Europe/Madrid; no pair crosses midnight; the day would not
    hold a second effective pair. CON-002: the reason is present.
  end note

  alt validation fails — a second pair, a time across midnight, or an empty reason
    CORR --> FORM : Refused(reasonCode)
    FORM --> HR : the refusal — nothing stored, nothing audited
  else validation holds
    CORR -> REC : findEffective(account, calendarDate, kind)
    REC --> CORR : the effective row (may be absent on an insertion)

    CORR -> REC : begin transaction
    CORR -> REC : insert(account, calendarDate, kind, time,\nisCorrection = true, supersedes = effective.id)
    activate REC
    REC --> CORR : the new row — the original row is never updated\nand never deleted (CON-002, SS-12)
    deactivate REC

    CORR -> AUDIT : append(ClockingCorrected, actor, occurredAt,\npreviousValue = effective.time, reason,\nsubjectAdUserId = account, subjectCalendarDate = calendarDate)
    note right of AUDIT
      NFR-003: the row names the day it corrects — the worker and the
      calendar date — and with them the previous value and the reason.
    end note
    activate AUDIT
    AUDIT -> AUD : insert the audit row in the same transaction
    activate AUD
    AUD --> AUDIT : appended
    deactivate AUD
    AUDIT --> CORR : appended
    deactivate AUDIT

    alt the audit insert fails
      CORR -> REC : rollback
      CORR --> FORM : Failed — a correction without its audit record never commits
      FORM --> HR : the failure — nothing stored
    else the transaction commits
      CORR --> FORM : Corrected(calendarDate) — the day now exports Corrected = Y
      FORM --> HR : confirmation
    end
  end
  deactivate CORR
end
deactivate FORM
@enduml
```

### SEQ-005 — the news write paths: UC-003, UC-004, UC-005, UC-006

```plantuml
@startuml
title SEQ-005 UC-003, UC-004, UC-005, UC-006 — realization: the news write path and the featured-at-most-one invariant

actor "HR Administrator\nHR AD group — NFR-005" as HR
boundary "CLS-006\nNewsFormPage" as FORM
boundary "CLS-005\nNewsAdminView" as ADMIN
control "ACL-015\nSessionAuthorizer" as AUTH
control "ACL-011\nNewsCoordinator" as NEWS
entity "ACL-012\nNewsItem" as ITEM
control "ACL-013\nAuditRecorder" as AUDIT
entity "ACL-014\nAuditRecord" as AUD

HR -> FORM : enter title, body, date, category from the closed list,\nand optionally the featured flag (UC-003 publish)
activate FORM
FORM -> AUTH : requireHr()
activate AUTH
AUTH --> FORM : HrAdministrator, or refused
deactivate AUTH

alt caller is not in the HR AD group
  FORM --> HR : refused server-side — nothing stored, nothing audited
else HR level
  FORM -> NEWS : publish(title, body, date, category, featureFlag)
  activate NEWS
  NEWS -> NEWS : validate — the category is one of General, HR, IT, Events (CON-021)

  alt a required field is missing or the category is outside the closed list
    NEWS --> FORM : Refused(validation)
    FORM --> HR : the refusal — nothing stored, nothing audited
  else valid
    NEWS -> ITEM : begin transaction
    opt featureFlag is set
      NEWS -> ITEM : clearFeatured() — the item featured now is un-featured\nin the same transaction (CON-003, SS-06)
      note right of ITEM
        The at-most-one invariant is a store constraint, so it holds
        wherever the write comes from, not only in this form.
      end note
    end
    NEWS -> ITEM : insert(title, body, newsCategory, publishedAt,\nisPublished = true, isFeatured = featureFlag)
    activate ITEM
    ITEM --> NEWS : the published item, with its id
    deactivate ITEM

    NEWS -> AUDIT : append(NewsPublished, actor, occurredAt,\nsubjectNewsItemId = item.id)
    activate AUDIT
    AUDIT -> AUD : insert in the same transaction (NFR-003)
    activate AUD
    AUD --> AUDIT : appended
    deactivate AUD
    AUDIT --> NEWS : appended
    deactivate AUDIT

    ITEM --> NEWS : commit
    NEWS --> FORM : Published(item)
    deactivate NEWS
    FORM --> HR : confirmation — published, and audited against the item
  end
end
deactivate FORM

HR -> ADMIN : unpublish a published item (UC-005)
activate ADMIN
ADMIN -> NEWS : unpublish(itemId)
activate NEWS
NEWS -> ITEM : set isPublished = false and, when it was featured,\nisFeatured = false — no other item is promoted (CON-003)
note right of ITEM
  CON-004: the row stays. There is no delete operation
  and no archive screen.
end note
NEWS -> ITEM : update
ITEM --> NEWS : updated
NEWS -> AUDIT : append(NewsUnpublished, actor, occurredAt,\nsubjectNewsItemId = itemId)
activate AUDIT
AUDIT -> AUD : insert in the same transaction
AUD --> AUDIT : appended
deactivate AUD
AUDIT --> NEWS : appended
deactivate AUDIT
NEWS --> ADMIN : Unpublished(item)
deactivate NEWS
ADMIN --> HR : confirmation — hidden from employees, the record kept
deactivate ADMIN

HR -> ADMIN : feature or unfeature an item (UC-006)
activate ADMIN
ADMIN -> NEWS : setFeatured(itemId, flag)
activate NEWS
alt flag is set
  NEWS -> ITEM : clearFeatured() on any currently featured item,\nthen set the flag on this one — one transaction (CON-003)
else flag is cleared
  NEWS -> ITEM : clear the flag — no replacement chosen; the banner does not appear
end
ITEM --> NEWS : updated
NEWS --> ADMIN : Featured(item)
deactivate NEWS
ADMIN --> HR : confirmation — at most one item is featured
deactivate ADMIN

note over AUDIT
  NFR-003: every row names the news item it records — subjectNewsItemId
  is the item published, edited or unpublished. Featuring is not an audited
  event (SS-03).
end note
@enduml
```

UC-004 Edit Published News Item is the same collaboration with a different operation: CLS-006 calls `INews.EditAsync(id, NewsDraft)`; `NewsService` validates the category against CON-021, refuses when the item is not published (CON-004), clears the previously featured item when the flag is newly set, updates `NewsItem` and appends `NewsEdited` through `IAuditTrail` with `subjectNewsItemId = id` in the same transaction. The audited content is author and timestamp, as for publication (NFR-003).

### SEQ-006 — UC-002 Read Internal News

```plantuml
@startuml
title SEQ-006 UC-002 Read Internal News — realization: the published list, the featured banner and the category filter

actor "Employee\nSTK-004" as EMP
boundary "CLS-003 NewsView\n+ CLS-002 featured banner" as VIEW
control "ACL-015\nSessionAuthorizer" as AUTH
control "ACL-011\nNewsCoordinator" as NEWS
entity "ACL-012\nNewsItem" as ITEM

EMP -> VIEW : open the news list
activate VIEW
VIEW -> AUTH : resolveCaller()
AUTH --> VIEW : Caller(account, level)
VIEW -> NEWS : listPublished(categoryFilter)
activate NEWS

alt the corporate network is unreachable
  NEWS --> VIEW : NewsUnavailable
  VIEW --> EMP : the no-connection message — nothing is cached (AC-005)
else the list answered
  NEWS -> ITEM : findPublished(filter) — newest first
  activate ITEM
  ITEM --> NEWS : published items; an unpublished item is never returned (CON-004)
  deactivate ITEM
  NEWS -> ITEM : findFeatured()
  activate ITEM
  ITEM --> NEWS : the featured item, or none
  deactivate ITEM
  NEWS --> VIEW : NewsList(items) + Featured(item or none)
  deactivate NEWS
  VIEW --> EMP : the featured item as a banner at the top, or no banner\nwhen none is flagged (CON-003, FR-002)
  deactivate VIEW
end

opt a category filter is applied (General, HR, IT, Events — CON-021)
  EMP -> VIEW : choose one of the four categories
  VIEW -> NEWS : listPublished(categoryFilter)
  NEWS --> VIEW : matching items, or the empty list
  VIEW --> EMP : the filtered list — reading stays one-way, no comment, no reaction
end
@enduml
```

### SEQ-007 — UC-008 Assign Worker Category

```plantuml
@startuml
title SEQ-007 UC-008 Assign Worker Category — realization: the one write the portal makes about a person

actor "HR Administrator\nHR AD group — NFR-005" as HR
boundary "CLS-004\nDirectoryView — category control" as VIEW
control "ACL-015\nSessionAuthorizer" as AUTH
control "ACL-006\nWorkerCategoryCoordinator" as CAT
entity "ACL-005\nWorkerCategoryLink" as LINK
control "ACL-013\nAuditRecorder" as AUDIT
entity "ACL-014\nAuditRecord" as AUD

HR -> VIEW : choose a category for the worker on the directory entry,\nor clear the current one
activate VIEW
VIEW -> AUTH : requireHr()
activate AUTH
AUTH --> VIEW : HrAdministrator, or refused
deactivate AUTH

alt caller is not in the HR AD group
  VIEW --> HR : refused server-side — the control is hidden AND the call refused (SS-02)
else HR level
  VIEW -> CAT : assign(adUserId, category) | clear(adUserId)
  activate CAT
  CAT -> CAT : validate — the value is one of Full-time, Part-time,\nContractor, Intern, or the operation is a clear (CON-005)

  alt the value is outside the four declared categories
    CAT --> VIEW : Refused(validation)
    VIEW --> HR : the refusal — no fifth value exists (CON-005)
  else valid
    alt assign
      CAT -> LINK : upsert(adUserId, category) — the two-column link (CON-007)
    else clear
      CAT -> LINK : remove(adUserId) — the employee still appears, category blank
    end
    activate LINK
    LINK --> CAT : written
    deactivate LINK
    CAT -> AUDIT : append(CategoryChanged, actor, occurredAt,\nsubjectAdUserId = adUserId)
    note right of AUDIT
      NFR-003: the row names the worker whose category changed.
      On a clear the subject is the same AD user id — the link row
      is gone, the audit row keeps who it was about.
    end note
    activate AUDIT
    AUDIT -> AUD : insert in the same transaction (NFR-003)
    activate AUD
    AUD --> AUDIT : appended
    deactivate AUD
    AUDIT --> CAT : appended
    deactivate AUDIT
    CAT --> VIEW : CategoryAssigned(adUserId, category or none)
    note right of LINK
      Nothing is written to Active Directory (CON-006), and the
      category never drives access control (NFR-005).
    end note
    deactivate CAT
    VIEW --> HR : confirmation — the author, the timestamp and the worker are recorded
  end
end
deactivate VIEW
@enduml
```

### SEQ-008 — UC-010 View All Employees' Clockings

```plantuml
@startuml
title SEQ-008 UC-010 View All Employees' Clockings — realization: the read-only oversight surface

actor "HR Administrator\nHR AD group — NFR-005" as HR
boundary "CLS-007\nClockingReportPage" as PAGE
control "ACL-015\nSessionAuthorizer" as AUTH
control "ACL-007\nClockingOverviewCoordinator" as OVER
entity "ACL-002\nClockingRecord" as REC

HR -> PAGE : choose the calendar month to view
activate PAGE
PAGE -> AUTH : requireHr()
activate AUTH
AUTH --> PAGE : HrAdministrator, or refused
deactivate AUTH

alt caller is not in the HR AD group
  PAGE --> HR : refused server-side (SS-02)
else HR level
  PAGE -> OVER : monthOverview(month)
  activate OVER
  OVER -> REC : findByMadridMonth(month)
  activate REC
  REC --> OVER : every employee's clockings inside the month window
  deactivate REC
  OVER -> OVER : group by employee and calendar date —\none effective clock-in and clock-out per day (CON-001)
  OVER -> OVER : mark a day incomplete where the clock-out is absent
  note right of OVER
    A day with no clocking produces no row: the portal records
    clockings, not absences. A clocking still open at midnight is
    an incomplete day for that date only. This view changes nothing.
  end note
  OVER --> PAGE : OverviewRow[] (employee, date, clockIn, clockOut, complete, corrected)
  deactivate OVER
  PAGE --> HR : the month's overview — HR spots the incomplete day
  note right of PAGE
    Acting on the incomplete day is UC-011 (SEQ-004); exporting
    the month is UC-009 (SEQ-003). No write path starts here.
  end note
end
deactivate PAGE
@enduml
```

### Resolution of the realizations to design-class operations

SEQ-001..SEQ-008 above are analysis-level collaborations: they fix the order of responsibilities, the alternative paths and the invariants each path must hold. This table resolves every participant and every message of those diagrams to the design class that carries it and the interface operation the Implementer codes against — the signatures are those of the class diagrams below and of the Interface Contracts section. No message in a realization reaches a class other than the ones named here.

| SEQ | Boundary lifeline | Control lifeline → design class and interface operation | Entity lifeline → design class and repository call |
|---|---|---|---|
| SEQ-001 UC-001 | CLS-002 ClockingView; CLS-011 ClockingPressScript → API-001 `POST /api/clocking/press`, handled by ClockingPressHandler | ACL-001 → CLS-012 ClockingService · INT-001 `TodayStatusAsync`, `RecordPressAsync`, `CurrentMonthHistoryAsync`; ACL-015 → CLS-023 PortalAuthorizer · INT-007 `ResolveCallerAsync` | ACL-002 → CLS-013 ClockingRecord · `IClockingRepository.FindEffectiveAsync`, `FindByIdempotencyKeyAsync`, `InsertAsync`, `FindByAccountMonthAsync` |
| SEQ-002 UC-007 | CLS-004 DirectoryView | ACL-003 → CLS-019 DirectorySearchService · INT-005 `SearchAsync(DirectoryCriteria)`; ACL-015 → CLS-023 · INT-007 `ResolveCallerAsync` | ACL-004 → CLS-020 DirectoryEntry (value, never stored); ACL-005 → CLS-021 WorkerCategoryService · INT-006 `ReadAsync`; ACL-016 → CLS-026 LdapDirectoryGateway · INT-009 `ReadEmployeesAsync` |
| SEQ-003 UC-009 | CLS-007 ClockingReportPage | ACL-009 → CLS-015 ClockingReportExporter · INT-003 `ExportMonthAsync(year, month)`; ACL-015 → CLS-023 · INT-007 `RequireHrAsync` | ACL-002 → CLS-013 · `IClockingRepository.FindByMadridMonthAsync`; ACL-005 → INT-006 `ReadAsync`; ACL-010 → CLS-016 ExportRow · `ToCsvLine()`; ACL-016 → CLS-026 · INT-009 `ReadEmployeesAsync` |
| SEQ-004 UC-011 | CLS-008 CorrectionFormPage | ACL-008 → CLS-014 HrClockingService · INT-002 `CorrectAsync(ClockingCorrection)` / `InsertAsync(ClockingCorrection)`; ACL-015 → CLS-023 · INT-007 `RequireHrAsync`; ACL-013 → CLS-024 AuditTrailWriter · INT-008 `AppendAsync(AuditEntry, tx)` | ACL-002 → CLS-013 · `IClockingRepository.FindEffectiveAsync`, `InsertAsync`; ACL-014 → CLS-025 AuditRecord · `IAuditRepository.InsertAsync` |
| SEQ-005 UC-003..UC-006 | CLS-006 NewsFormPage, CLS-005 NewsAdminView | ACL-011 → CLS-017 NewsService · INT-004 `PublishAsync`, `EditAsync`, `UnpublishAsync`, `SetFeaturedAsync`; ACL-015 → CLS-023 · INT-007 `RequireHrAsync`; ACL-013 → CLS-024 · INT-008 `AppendAsync` | ACL-012 → CLS-018 NewsItem · `INewsRepository.UpsertAsync`, `FindByIdAsync`, `ClearFeaturedExceptAsync`; ACL-014 → CLS-025 · `IAuditRepository.InsertAsync` |
| SEQ-006 UC-002 | CLS-003 NewsView, CLS-002 (featured banner) | ACL-011 → CLS-017 NewsService · INT-004 `ListPublishedAsync(category)`; ACL-015 → CLS-023 · INT-007 `ResolveCallerAsync` | ACL-012 → CLS-018 NewsItem · `INewsRepository.ListPublishedAsync`, `FindFeaturedAsync` |
| SEQ-007 UC-008 | CLS-004 DirectoryView | ACL-006 → CLS-021 WorkerCategoryService · INT-006 `AssignAsync`, `ClearAsync`; ACL-015 → CLS-023 · INT-007 `RequireHrAsync`; ACL-013 → CLS-024 · INT-008 `AppendAsync` | ACL-005 → CLS-022 WorkerCategoryLink · `ICategoryRepository.UpsertAsync`, `RemoveAsync`; ACL-014 → CLS-025 · `IAuditRepository.InsertAsync` |
| SEQ-008 UC-010 | CLS-007 ClockingReportPage | ACL-007 → CLS-014 HrClockingService · INT-002 `MonthOverviewAsync(year, month)`; ACL-015 → CLS-023 · INT-007 `RequireHrAsync` | ACL-002 → CLS-013 ClockingRecord · `IClockingRepository.FindByMadridMonthAsync` |

Every write path that appends an audit record passes the open transaction from `CLS-027 PortalStore.BeginTransactionAsync()` into `INT-008 AppendAsync(entry, tx)` — the audited change and its audit row commit or roll back together (NFR-003, SS-03). `INT-001 RecordPressAsync` is the one control operation that never calls `INT-008`.

SEQ-001 is the one realization whose boundary lifeline does not reach the application layer in process: CLS-011 is a page-level script (CON-012), so the press travels `API-001` — the HTTP entry of COMP-002, handled by `ClockingPressHandler` — before INT-001. The other seven realizations reach their interface operation from a Razor Page handler on the server, and their boundary classes call the interface directly.

```plantuml
@startuml
title Design-level realization SEQ-001 — UC-001 Clock In and Clock Out: the press over API-001 and the endpoint contract

actor "Employee\nSTK-004" as EMP
boundary "CLS-002 ClockingView\nCOMP-001" as VIEW
boundary "CLS-011 ClockingPressScript\nCOMP-001" as SCRIPT
control "API-001 ClockingPressHandler\nCOMP-002" as HANDLER
control "CLS-012 ClockingService\nCOMP-002" as SVC
control "CLS-023 PortalAuthorizer\nCOMP-008" as AUTH
database "CLS-027 PortalStore\nCOMP-011" as STORE

EMP -> VIEW : GET the Clocking page — Razor Page handler (CON-012)
VIEW -> AUTH : INT-007 ResolveCallerAsync(User)
AUTH --> VIEW : Caller(SamAccountName, IsHrAdministrator)
VIEW -> SVC : INT-001 TodayStatusAsync(account)
SVC -> STORE : IClockingRepository.FindEffectiveAsync(account, MadridToday, ClockIn | ClockOut)
STORE --> SVC : effective rows
SVC --> VIEW : ClockingStatus(CalendarDate, ClockInAtUtc?, ClockOutAtUtc?, IsComplete)
VIEW --> EMP : the one button matching the status — no button when the day is complete

EMP -> SCRIPT : press the button
SCRIPT -> SCRIPT : pressedAtUtc = now(); idempotencyKey = uuid();\nwritePending(localStorage) — AC-005
SCRIPT -> HANDLER : API-001 POST /api/clocking/press { kind, pressedAtUtc, idempotencyKey }
activate HANDLER
HANDLER -> HANDLER : TryParseRequest(json) — the three fields only

alt the body is malformed — unknown kind, unparseable instant, empty key
  HANDLER --> SCRIPT : 400 { error }
  SCRIPT -> SCRIPT : clearPending(); show the answer — no retry
else the body parsed
  HANDLER -> AUTH : INT-007 ResolveCallerAsync(principal)
  AUTH --> HANDLER : Caller(SamAccountName) — the account is never read from the body (CON-009)
  HANDLER -> SVC : INT-001 RecordPressAsync(account, kind, pressedAtUtc, idempotencyKey)

  alt the key is not seen before and the day rule holds
    SVC -> STORE : FindByIdempotencyKeyAsync(key) — none
    SVC -> SVC : ResolveCalendarDate(pressedAtUtc) — the Europe/Madrid date (SS-04)
    SVC -> STORE : FindEffectiveAsync(account, calendarDate, ClockIn) — the CON-001 guard
    SVC -> STORE : InsertAsync(ClockingRecord: IdempotencyKey = key, IsCorrection = false)
    STORE --> SVC : clocking_id
    SVC --> HANDLER : RecordedClocking(Id, PressedAtUtc, CalendarDate, WasDuplicate = false)
    HANDLER --> SCRIPT : 200 { recordedAtUtc, calendarDate, wasDuplicate }
    SCRIPT -> SCRIPT : clearPending(); show the recorded time in Europe/Madrid
  else the key was already seen — a retry or a double submit
    SVC -> STORE : FindByIdempotencyKeyAsync(key)
    STORE --> SVC : the row that key produced
    SVC --> HANDLER : RecordedClocking(…, WasDuplicate = true) — nothing written
    HANDLER --> SCRIPT : 200 { recordedAtUtc, calendarDate, wasDuplicate: true }
  else the day rule fails — a second ClockIn, or a ClockOut with no ClockIn (CON-001)
    SVC --> HANDLER : ClockingRuleViolationException
    HANDLER --> SCRIPT : 409 { error }
    SCRIPT -> SCRIPT : clearPending(); show the answer — no retry
  end
end
deactivate HANDLER

EMP -> VIEW : open own current-month history
VIEW -> SVC : INT-001 CurrentMonthHistoryAsync(account, year, month)
SVC -> STORE : IClockingRepository.FindByAccountMonthAsync(account, year, month)
STORE --> SVC : the caller's own rows of that month
SVC --> VIEW : clocking rows, stored in UTC
VIEW --> EMP : the month's history, times in Europe/Madrid (CON-008)

note right of SCRIPT
  AC-005: a network failure or a 5xx answer enters the five-minute retry window
  with the same pressedAtUtc and the same idempotencyKey; at 300 s the script
  stops and shows the notice to report the clocking to HR (SS-12). A retry that
  reaches the server with the same key answers 200 and writes nothing.
end note
note right of STORE
  ux_clocking_idempotency_key: two concurrent copies of one press — one insert
  wins, the loser is answered from the row that key produced (R008).
  ux_clocking_root: at most one effective row per employee, date and kind (CON-001).
end note
@enduml
```

### Design-level realizations — design classes, interface operations and store calls per use-case realization

SEQ-001's design-level realization is the diagram that closes the resolution block above. The seven diagrams below give the same resolution for SEQ-002..SEQ-008 (UC-002, UC-003, UC-004, UC-005, UC-006, UC-007, UC-008, UC-009, UC-010, UC-011): the design class behind each analysis lifeline, the INT-NNN operation each message is coded as, the repository call on CLS-027 and the store invariant or constraint that holds the outcome.

#### Design-level realization — SEQ-005, UC-003 / UC-004 / UC-005 / UC-006

```plantuml
@startuml
title Design-level realization SEQ-005 — UC-003, UC-004, UC-005, UC-006: the news write path, the featured-at-most-one invariant and the audit row

actor "HR Administrator\nHR AD group — NFR-005" as HR
boundary "CLS-006 NewsFormPage\nCOMP-001" as FORM
boundary "CLS-005 NewsAdminView\nCOMP-001" as ADMIN
control "CLS-023 PortalAuthorizer\nCOMP-008" as AUTH
control "CLS-017 NewsService\nCOMP-005" as NEWS
control "CLS-024 AuditTrailWriter\nCOMP-009" as AUDIT
entity "CLS-018 NewsItem\nTBL-002" as ITEM
entity "CLS-025 AuditRecord\nTBL-004" as AUD
database "CLS-027 PortalStore\nCOMP-011" as STORE

== UC-003 Publish News Item ==
HR -> FORM : title, body, date, category and the featured flag
activate FORM
FORM -> AUTH : INT-007 RequireHrAsync(principal)
AUTH --> FORM : Caller(SamAccountName, IsHrAdministrator = true)
FORM -> NEWS : INT-004 PublishAsync(NewsDraft)
activate NEWS
NEWS -> NEWS : validate title and body non-empty; Category one of the four declared values (CON-021)
alt a required field is empty or the category is outside the closed list
  NEWS --> FORM : refused — nothing stored, nothing audited
else valid
  NEWS -> STORE : INT-010 BeginTransactionAsync()
  STORE --> NEWS : tx
  opt item.Feature is set
    NEWS -> STORE : INewsRepository.ClearFeaturedExceptAsync(null) — the item featured now is cleared (CON-003)
    STORE --> NEWS : cleared
  end
  NEWS -> STORE : INewsRepository.UpsertAsync(NewsItem: IsPublished = true, IsFeatured = item.Feature)
  STORE --> NEWS : Id
  NEWS -> AUDIT : INT-008 AppendAsync(AuditEntry: NewsPublished, ActorAccount, OccurredAtUtc, SubjectNewsItemId = Id, tx)
  activate AUDIT
  AUDIT -> AUDIT : ValidateSubject(entry) — exactly the subject of its event
  AUDIT -> STORE : IAuditRepository.InsertAsync(AuditRecord)
  STORE --> AUDIT : AuditRecord inserted in tx
  AUDIT --> NEWS : appended
  deactivate AUDIT
  NEWS -> STORE : tx.Commit()
  NEWS --> FORM : NewsItem(Id)
  deactivate NEWS
  FORM --> HR : confirmation — published and audited against the item
end
deactivate FORM

== UC-004 Edit Published News Item ==
HR -> FORM : corrected title, body, date, category or featured flag
FORM -> NEWS : INT-004 EditAsync(id, NewsDraft)
activate NEWS
NEWS -> STORE : INT-010 BeginTransactionAsync()
NEWS -> STORE : INewsRepository.FindByIdAsync(id)
alt the item is missing or IsPublished = false
  STORE --> NEWS : the missing or unpublished row
  NEWS --> FORM : refused — an unpublished item is never edited (CON-004)
else the item is published
  opt item.Feature is newly set
    NEWS -> STORE : INewsRepository.ClearFeaturedExceptAsync(id)
  end
  NEWS -> STORE : INewsRepository.UpsertAsync(NewsItem with the edited values)
  NEWS -> AUDIT : INT-008 AppendAsync(AuditEntry: NewsEdited, SubjectNewsItemId = id, tx)
  AUDIT -> STORE : IAuditRepository.InsertAsync(AuditRecord)
  NEWS -> STORE : tx.Commit()
  NEWS --> FORM : NewsItem(id)
end
deactivate NEWS

== UC-005 Unpublish News Item ==
HR -> ADMIN : unpublish a published item
activate ADMIN
ADMIN -> NEWS : INT-004 UnpublishAsync(id)
activate NEWS
NEWS -> STORE : INT-010 BeginTransactionAsync()
NEWS -> STORE : INewsRepository.UpsertAsync(NewsItem: IsPublished = false, IsFeatured = false)
note right of STORE
  CON-004: the row stays — no delete operation exists.
  CON-003: when it was featured, IsFeatured is cleared and no
  other item is promoted.
end note
NEWS -> AUDIT : INT-008 AppendAsync(AuditEntry: NewsUnpublished, SubjectNewsItemId = id, tx)
AUDIT -> STORE : IAuditRepository.InsertAsync(AuditRecord)
NEWS -> STORE : tx.Commit()
NEWS --> ADMIN : NewsItem(id)
deactivate NEWS
ADMIN --> HR : confirmation — hidden from employees, the record kept
deactivate ADMIN

== UC-006 Feature News Item ==
HR -> ADMIN : set or clear the featured flag
ADMIN -> NEWS : INT-004 SetFeaturedAsync(id, featured)
activate NEWS
NEWS -> STORE : INT-010 BeginTransactionAsync()
alt featured = true
  NEWS -> STORE : INewsRepository.ClearFeaturedExceptAsync(id) — at most one featured (CON-003)
  NEWS -> STORE : INewsRepository.UpsertAsync(NewsItem: IsFeatured = true)
else featured = false
  NEWS -> STORE : INewsRepository.UpsertAsync(NewsItem: IsFeatured = false) — no replacement chosen
end
NEWS -> STORE : tx.Commit()
NEWS --> ADMIN : NewsItem(id)
deactivate NEWS
ADMIN --> HR : confirmation — the banner appears or none appears
deactivate ADMIN

note over AUDIT
  NFR-003: NewsPublished, NewsEdited and NewsUnpublished each append one audit row
  naming the item (SubjectNewsItemId) with ActorAccount and OccurredAtUtc, inside the
  same transaction as the change. Featuring is not an audited event (SS-03).
end note
@enduml
```

#### Design-level realization — SEQ-007, UC-008

```plantuml
@startuml
title Design-level realization SEQ-007 — UC-008 Assign Worker Category: the closed list, the two-column link write and its audit row in one transaction

actor "HR Administrator\nHR AD group — NFR-005" as HR
boundary "CLS-004 DirectoryView\ncategory control — COMP-001" as VIEW
control "CLS-023 PortalAuthorizer\nCOMP-008" as AUTH
control "CLS-021 WorkerCategoryService\nCOMP-007" as CAT
control "CLS-024 AuditTrailWriter\nCOMP-009" as AUDIT
entity "CLS-022 WorkerCategoryLink\nTBL-003" as LINK
entity "CLS-025 AuditRecord\nTBL-004" as AUD
database "CLS-027 PortalStore\nCOMP-011" as STORE

HR -> VIEW : choose a category for the worker, or clear the current one
activate VIEW
VIEW -> AUTH : INT-007 RequireHrAsync(principal)
AUTH --> VIEW : Caller(SamAccountName, IsHrAdministrator)
alt the caller is not in the HR AD group
  VIEW --> HR : refused server-side — the control is hidden and the call refused (SS-02)
else HR level
  VIEW -> CAT : INT-006 AssignAsync(adUserId, category) | ClearAsync(adUserId)
  activate CAT

  alt AssignAsync with a value outside the four declared categories
    CAT --> VIEW : refused — no fifth value exists (CON-005)
  else the value is one of Full-time, Part-time, Contractor, Intern, or the call is ClearAsync
    CAT -> STORE : INT-010 BeginTransactionAsync()
    STORE --> CAT : tx
    alt AssignAsync
      CAT -> STORE : ICategoryRepository.UpsertAsync(adUserId, category)
      note right of STORE
        INSERT ... ON CONFLICT (ad_user_id) DO UPDATE SET category = EXCLUDED.category —
        the two-column link, ad_user_id the primary key (CON-007).
      end note
    else ClearAsync
      CAT -> STORE : ICategoryRepository.RemoveAsync(adUserId)
      note right of STORE
        The link row is deleted; the employee still appears in the directory
        and in the export with a blank category (CON-005).
      end note
    end
    STORE --> CAT : written

    CAT -> AUDIT : INT-008 AppendAsync(AuditEntry: CategoryChanged,\nActorAccount, OccurredAtUtc, SubjectAdUserId = adUserId, tx)
    activate AUDIT
    AUDIT -> AUDIT : ValidateSubject(entry) — SubjectAdUserId set, the other subject attributes null
    AUDIT -> STORE : IAuditRepository.InsertAsync(AuditRecord)
    STORE --> AUDIT : AuditRecord inserted in tx
    alt the audit insert fails
      AUDIT --> CAT : the insert failed
      CAT -> STORE : tx.Rollback()
      CAT --> VIEW : CategoryResult(Succeeded = false) — a change without its audit row never commits
    else the audit row is appended
      AUDIT --> CAT : appended
      deactivate AUDIT
      CAT -> STORE : tx.Commit()
      CAT --> VIEW : CategoryResult(Succeeded = true)
      note right of CAT
        Nothing is written to Active Directory (CON-006).
        The worker category never drives access control (NFR-005).
        On a clear the subject is the same AD user id: the link row is
        gone, the audit row keeps who it was about (NFR-003).
      end note
    end
    deactivate CAT
    VIEW --> HR : confirmation — the author, the timestamp and the worker are recorded
  end
end
deactivate VIEW
@enduml
```

#### Design-level realization — SEQ-004, UC-011

```plantuml
@startuml
title Design-level realization SEQ-004 — UC-011 Correct or Insert Clockings: the superseding row and its audit row in one transaction

actor "HR Administrator\nHR AD group — NFR-005" as HR
boundary "CLS-008 CorrectionFormPage\nCOMP-001" as FORM
control "CLS-023 PortalAuthorizer\nCOMP-008" as AUTH
control "CLS-014 HrClockingService\nCOMP-003" as CORR
control "CLS-024 AuditTrailWriter\nCOMP-009" as AUDIT
entity "CLS-013 ClockingRecord\nTBL-001" as REC
entity "CLS-025 AuditRecord\nTBL-004" as AUD
database "CLS-027 PortalStore\nCOMP-011" as STORE

HR -> FORM : employee, calendar date, correct or insert, the times and the reason
activate FORM
FORM -> AUTH : INT-007 RequireHrAsync(principal)
AUTH --> FORM : Caller(SamAccountName, IsHrAdministrator)
alt the caller is not in the HR AD group
  FORM --> HR : refused server-side — there is no self-service path (CON-002)
else HR level
  FORM -> CORR : INT-002 CorrectAsync(ClockingCorrection) | InsertAsync(ClockingCorrection)
  activate CORR

  CORR -> CORR : ValidateDay(command, effective) — Reason non-empty; the times fall on command.CalendarDate in Europe/Madrid; no second effective pair that day (CON-001, CON-002)
  alt validation fails — empty reason, a time across midnight, a second pair
    CORR --> FORM : CorrectionResult(Succeeded = false, Refusal) — nothing stored, nothing audited
  else validation holds
    CORR -> STORE : INT-010 BeginTransactionAsync()
    STORE --> CORR : tx
    CORR -> STORE : IClockingRepository.FindEffectiveAsync(command.EmployeeAccount, command.CalendarDate, command.Kind)
    STORE --> CORR : the effective row — absent on an insertion

    CORR -> STORE : IClockingRepository.InsertAsync(ClockingRecord: IsCorrection = true, PressedAtUtc = Madrid time on CalendarDate, SupersedesClockingId = effective.Id)
    note right of STORE
      CON-002, SS-12: the original row is never updated and never deleted —
      the correction appends a row and the effective row is the one no other
      row supersedes. ux_clocking_supersedes makes a row superseded at most once.
      CorrectAsync supersedes the effective row; InsertAsync supersedes nothing
      (SupersedesClockingId = null) and appends the missing row.
    end note
    STORE --> CORR : ClockingId
    note right of REC
      trg_clocking_record_guard: calendar_date is the Europe/Madrid date of
      pressed_at_utc; a superseding row keeps the employee, date and kind of
      the row it supersedes.
    end note

    CORR -> AUDIT : INT-008 AppendAsync(AuditEntry: ClockingCorrected,\nActorAccount, OccurredAtUtc, SubjectAdUserId = command.EmployeeAccount,\nSubjectCalendarDate = command.CalendarDate,\nPreviousValue = the effective time, Reason = command.Reason, tx)
    activate AUDIT
    AUDIT -> AUDIT : ValidateSubject(entry) — worker and day set; previous value and reason present (NFR-003)
    AUDIT -> STORE : IAuditRepository.InsertAsync(AuditRecord)
    STORE --> AUDIT : AuditRecord inserted in tx
    alt the audit insert fails
      AUDIT --> CORR : the insert failed
      CORR -> STORE : tx.Rollback()
      CORR --> FORM : CorrectionResult(Succeeded = false) — a correction without its audit record never commits
    else the audit row is appended
      AUDIT --> CORR : appended
      deactivate AUDIT
      CORR -> STORE : tx.Commit()
      CORR --> FORM : CorrectionResult(Succeeded = true, ClockingId) — the day then exports Corrected = Y (FR-009)
    end
    deactivate CORR
    FORM --> HR : the confirmation, or the failure — nothing stored on a failure
  end
end
deactivate FORM
@enduml
```

#### Design-level realization — SEQ-003, UC-009

```plantuml
@startuml
title Design-level realization SEQ-003 — UC-009 Export Monthly Clocking CSV: the Madrid month window and the eight-column contract

actor "HR Administrator\nHR AD group — NFR-005" as HR
boundary "CLS-007 ClockingReportPage\nCOMP-001" as PAGE
control "CLS-023 PortalAuthorizer\nCOMP-008" as AUTH
control "CLS-015 ClockingReportExporter\nCOMP-004" as EXP
control "CLS-021 WorkerCategoryService\nCOMP-007" as CAT
control "CLS-026 LdapDirectoryGateway\nCOMP-010" as GATE
entity "CLS-016 ExportRow\nnot persisted" as ROW
database "CLS-027 PortalStore\nCOMP-011" as STORE

HR -> PAGE : choose the calendar month, ask for the export
activate PAGE
PAGE -> AUTH : INT-007 RequireHrAsync(principal)
AUTH --> PAGE : Caller(SamAccountName, IsHrAdministrator)
alt the caller is not in the HR AD group
  PAGE --> HR : refused server-side — nothing read, nothing exported
else HR level
  PAGE -> EXP : INT-003 ExportMonthAsync(year, month)
  activate EXP

  EXP -> STORE : IClockingRepository.FindByMadridMonthAsync(year, month)
  note right of STORE
    Window: 00:00 on the first day to 23:59:59 on the last day, Europe/Madrid
    (SS-07, CON-008). A plain range on the stored calendar_date column —
    ix_clocking_calendar_date.
  end note
  STORE --> EXP : clocking rows — EmployeeAccount, CalendarDate, Kind,\nPressedAtUtc, IsCorrection, SupersedesClockingId

  EXP -> EXP : GroupByEmployeeDay(rows) — one entry per employee per calendar date\nwith at least one clocking; a day with no clocking produces no row (FR-009)
  EXP -> CAT : INT-006 ReadAsync(accounts)
  CAT --> EXP : AD user id to category — an absent map entry is a blank category (CON-005)
  EXP -> GATE : INT-009 ReadEmployeesAsync(query for the accounts)
  activate GATE
  GATE --> EXP : AdUserRecord per account (FullName) — or a read failure
  deactivate GATE

  alt Active Directory unreachable
    EXP --> PAGE : ExportResult refusal — no partial file is produced
    note right of EXP
      FullName cannot be resolved and no local copy exists (CON-006, AC-005).
    end note
  else the directory answered
    EXP -> ROW : ExportRow per employee-day
    activate ROW
    ROW -> ROW : ToCsvLine() — EmployeeId, FullName, WorkerCategory, Date,\nClockIn, ClockOut, HoursWorked, Corrected, in this order
    note right of ROW
      FR-009, SS-07: Date ISO 8601; ClockIn and ClockOut 24-hour HH:mm without
      seconds, Madrid local; HoursWorked two decimals from the recorded times —
      not from the minute-rounded display; Corrected = Y when an IsCorrection row
      exists for that employee and date; ClockOut and HoursWorked EMPTY where no
      clock-out exists — never a zero; WorkerCategory empty where no link exists.
      ToCsvLine formats with InvariantCulture.
    end note
    ROW --> EXP : the CSV line
    deactivate ROW
    EXP --> PAGE : ExportResult(FileName, RowCount, Csv) — nothing in the store was modified
    deactivate EXP
    PAGE --> HR : the file
  end
end
deactivate PAGE
@enduml
```

#### Design-level realization — SEQ-006, UC-002

```plantuml
@startuml
title Design-level realization SEQ-006 — UC-002 Read Internal News: the published list, the featured banner and the category filter

actor "Employee\nSTK-004" as EMP
boundary "CLS-003 NewsView\nCOMP-001" as VIEW
control "CLS-023 PortalAuthorizer\nCOMP-008" as AUTH
control "CLS-017 NewsService\nCOMP-005" as NEWS
entity "CLS-018 NewsItem\nTBL-002" as ITEM
database "CLS-027 PortalStore\nCOMP-011" as STORE

EMP -> VIEW : open the news list
activate VIEW
VIEW -> AUTH : INT-007 ResolveCallerAsync(principal)
AUTH --> VIEW : Caller(SamAccountName, IsHrAdministrator)
VIEW -> NEWS : INT-004 ListPublishedAsync(category = null)
activate NEWS
alt the corporate network or the store is unreachable
  NEWS --> VIEW : the call fails
  VIEW --> EMP : the no-connection message — nothing is cached (AC-005)
else the list answered
  NEWS -> STORE : INewsRepository.ListPublishedAsync(null)
  STORE --> NEWS : published items, newest first — an unpublished row is never returned (CON-004),\nix_news_item_published already in output order
  NEWS -> STORE : INewsRepository.FindFeaturedAsync()
  STORE --> NEWS : the featured item, or none — ux_news_item_featured
  NEWS --> VIEW : NewsList(Items, Featured)
  deactivate NEWS
  VIEW --> EMP : the featured item as a banner at the top, or no banner when none is flagged (CON-003, FR-002)
  deactivate VIEW
end

opt a category filter is applied (General, HR, IT, Events — CON-021)
  EMP -> VIEW : choose one of the four categories
  VIEW -> NEWS : INT-004 ListPublishedAsync(category)
  activate NEWS
  NEWS -> STORE : INewsRepository.ListPublishedAsync(category)
  STORE --> NEWS : matching published items — ix_news_item_published_category
  NEWS --> VIEW : NewsList(Items, Featured)
  deactivate NEWS
  VIEW --> EMP : the filtered list — reading stays one-way: no comment, no reaction (FR-002)
end

note over EMP, STORE
  NFR-005: the employee level is read access only; no write operation of INT-004 is reachable
  from this view. Nothing about the news is cached on the client: every open is a read (AC-005).
end note
@enduml
```

#### Design-level realization — SEQ-002, UC-007

```plantuml
@startuml
title Design-level realization SEQ-002 — UC-007 Search Employee Directory: the read-through LDAP read and the category join

actor "Employee\nSTK-004" as EMP
boundary "CLS-004 DirectoryView\nCOMP-001" as VIEW
control "CLS-023 PortalAuthorizer\nCOMP-008" as AUTH
control "CLS-019 DirectorySearchService\nCOMP-006" as DIR
control "CLS-026 LdapDirectoryGateway\nCOMP-010" as GATE
control "CLS-021 WorkerCategoryService\nCOMP-007" as CAT
entity "CLS-020 DirectoryEntry\nnot persisted" as ENTRY

EMP -> VIEW : search by name, department or office\nwith an optional worker-category filter
activate VIEW
VIEW -> AUTH : INT-007 ResolveCallerAsync(principal)
AUTH --> VIEW : Caller(SamAccountName, IsHrAdministrator)
VIEW -> DIR : INT-005 SearchAsync(DirectoryCriteria)
activate DIR

DIR -> GATE : INT-009 ReadEmployeesAsync(AdSearchQuery)
activate GATE
GATE -> GATE : BuildFilter(query) — the criteria are pushed into the LDAP filter
note right of GATE
  CON-006: the six AD-owned fields are read per request over LDAP.
  No local copy exists and nothing is cached.
  R001: an absent attribute is null — no default invented.
end note
GATE --> DIR : AdUserRecord[] — JobTitle or Extension may be null
deactivate GATE

alt LDAP unreachable or the bind fails
  DIR --> VIEW : the call fails
  VIEW --> EMP : the no-connection message — nothing is cached (AC-005)
else the directory answered
  DIR -> CAT : INT-006 ReadAsync(adUserIds of the records)
  activate CAT
  CAT --> DIR : AD user id to category — an id with no link is absent from the map (CON-005)
  deactivate CAT
  DIR -> ENTRY : project each AdUserRecord plus its category
  ENTRY --> DIR : DirectoryEntry(Name, JobTitle, Department, Office, Email, Extension, Category)
  opt a category filter is given
    DIR -> DIR : keep entries whose Category matches — an entry with no category never matches (CON-005)
  end
  opt no entry matches
    DIR -> DIR : empty result list
  end
  DIR --> VIEW : DirectoryEntry[]
  deactivate DIR
  VIEW --> EMP : colleague list — an empty attribute renders empty, no default (R001)
  deactivate VIEW
end

note over VIEW, DIR
  CON-006: the six AD fields are read-only in the portal — no edit form exists.
  CON-005: the category is descriptive only and never drives access control (NFR-005).
end note
@enduml
```

#### Design-level realization — SEQ-008, UC-010

```plantuml
@startuml
title Design-level realization SEQ-008 — UC-010 View All Employees' Clockings: the read-only oversight surface

actor "HR Administrator\nHR AD group — NFR-005" as HR
boundary "CLS-007 ClockingReportPage\nCOMP-001" as PAGE
control "CLS-023 PortalAuthorizer\nCOMP-008" as AUTH
control "CLS-014 HrClockingService\nCOMP-003" as OVER
database "CLS-027 PortalStore\nCOMP-011" as STORE

HR -> PAGE : choose the calendar month to view
activate PAGE
PAGE -> AUTH : INT-007 RequireHrAsync(principal)
AUTH --> PAGE : Caller(SamAccountName, IsHrAdministrator)
alt the caller is not in the HR AD group
  PAGE --> HR : refused server-side (SS-02)
else HR level
  PAGE -> OVER : INT-002 MonthOverviewAsync(year, month)
  activate OVER
  OVER -> STORE : IClockingRepository.FindByMadridMonthAsync(year, month)
  note right of STORE
    Window: the Madrid calendar month (SS-07, CON-008); ix_clocking_calendar_date.
    Every employee's clockings — no account filter: this is the oversight read (FR-010).
  end note
  STORE --> OVER : clocking rows of the month
  OVER -> OVER : group by EmployeeAccount and CalendarDate — the effective row of each kind (CON-001)
  OVER -> OVER : mark IsComplete false where no clock-out exists; IsCorrected from IsCorrection
  OVER --> PAGE : ClockingOverviewRow[]
  deactivate OVER
  PAGE --> HR : the month's overview — HR spots the incomplete day (FR-010)
  note right of PAGE
    FR-010: this view changes nothing. Acting on the incomplete day is UC-011
    (SEQ-004); exporting the month is UC-009 (SEQ-003). No write path starts here
    and no store operation other than the read is called.
  end note
end
deactivate PAGE

note over PAGE, STORE
  FR-009: a day with no clocking produces no row — the portal records clockings, not absences.
  CON-001: a clocking still open at midnight is an incomplete day for that date only.
end note
@enduml
```

### Construction amendment — SEQ-003, the month reference the page refuses inline (UC-009 A8)

CLS-007 takes its month reference from the request, so the page — not the exporter — owns the refusal of a month that is not a calendar month. `IsMonthInRange()` is that guard: year 1..9999 and month 1..12. When it fails, INT-003 is never called, nothing is read and no file is produced; the page renders its inline refusal. No default month is resolved from the UTC date, from the Europe/Madrid date, or from any other instant — a default month would invent a month nobody asked for and hand HR a file for it.

```plantuml
@startuml
title Construction amendment to SEQ-003 — UC-009 A8: the malformed month reference refused inline, before any read (CLS-007, INT-003)

actor "HR Administrator\nHR AD group — NFR-005" as HR
boundary "CLS-007 ClockingReportPage\nCOMP-001" as PAGE
control "CLS-023 PortalAuthorizer\nCOMP-008" as AUTH
control "CLS-015 ClockingReportExporter\nCOMP-004" as EXP

HR -> PAGE : GET the report page or the export control\nwith year and month on the request
activate PAGE
PAGE -> AUTH : INT-007 RequireHrAsync(principal)
AUTH --> PAGE : Caller(SamAccountName, IsHrAdministrator)

alt the caller is not in the HR AD group
  PAGE --> HR : refused server-side — nothing read, nothing exported
else HR level
  alt year is absent or outside 1..9999, or month is outside 1..12
    PAGE -> PAGE : IsMonthInRange() — false
    PAGE --> HR : refused inline — INT-003 is not called,\nnothing is read and no file is produced (UC-009 A8, UC-010 A6)
    note right of PAGE
      No default month exists on this page: not the UTC calendar month,
      not the Europe/Madrid one. A month nobody asked for is never exported.
    end note
  else the month is a calendar month
    PAGE -> EXP : INT-003 ExportMonthAsync(year, month)
    EXP --> PAGE : ExportResult(FileName, RowCount, Csv)
    PAGE --> HR : the file — the SEQ-003 realization above
  end
end
deactivate PAGE
@enduml
```

The same guard is what the report page applies before the UC-010 overview read: a malformed month reference refuses inline there too, and INT-002 `MonthOverviewAsync` is not called.

## Design Packages and Classes
### Package organisation and dependency direction

```plantuml
@startuml
title Design Model organisation — packages, components and the dependency direction between them

skinparam componentStyle rectangle

package "Presentation — COMP-001 Portal Pages (Razor Pages, CON-012)" {
  class "CLS-001..CLS-010\nviews — one per screen" as VIEWS <<view>>
  class "CLS-011 ClockingPressScript" as SCRIPT <<control>>
}

package "Application — .NET 10 REST API (CON-011)" {
  package "Clocking" {
    class "CLS-012 ClockingService\nCOMP-002" as S_CLK
    class "CLS-014 HrClockingService\nCOMP-003" as S_HROPS
    class "CLS-015 ClockingReportExporter\nCOMP-004" as S_EXP
  }
  package "News" {
    class "CLS-017 NewsService\nCOMP-005" as S_NEWS
  }
  package "Directory" {
    class "CLS-019 DirectorySearchService\nCOMP-006" as S_DIR
    class "CLS-021 WorkerCategoryService\nCOMP-007" as S_CAT
  }
}

package "Cross-cutting mechanisms" {
  class "CLS-023 PortalAuthorizer\nCOMP-008" as S_AUTH
  class "CLS-024 AuditTrailWriter\nCOMP-009" as S_AUD
}

package "Integration" {
  class "CLS-026 LdapDirectoryGateway\nCOMP-010" as S_AD
}

package "Persistence" {
  class "CLS-027 PortalStore\nCOMP-011" as S_STORE
}

VIEWS --> S_CLK
VIEWS --> S_HROPS
VIEWS --> S_EXP
VIEWS --> S_NEWS
VIEWS --> S_DIR
VIEWS --> S_CAT
SCRIPT --> S_CLK

S_CLK ..> S_STORE
S_HROPS ..> S_STORE
S_HROPS ..> S_AUD
S_EXP ..> S_STORE
S_EXP ..> S_AD
S_EXP ..> S_CAT
S_NEWS ..> S_STORE
S_NEWS ..> S_AUD
S_DIR ..> S_AD
S_DIR ..> S_CAT
S_CAT ..> S_STORE
S_CAT ..> S_AUD

S_CLK ..> S_AUTH
S_HROPS ..> S_AUTH
S_EXP ..> S_AUTH
S_NEWS ..> S_AUTH
S_DIR ..> S_AUTH
S_CAT ..> S_AUTH

S_AUD ..> S_STORE

note bottom of VIEWS
  Every view reaches the application layer through an interface
  (INT-001..INT-010); no view references a service class and no view
  reaches COMP-009, COMP-010 or COMP-011 directly.
end note
note bottom of S_CLK
  The one service that never calls COMP-009: the ordinary clocking
  press is not an audited event (SS-03).
end note
note bottom of S_STORE
  The only package that speaks SQL. Four record families, no
  employee table (CON-006, CON-013).
end note
@enduml
```

### Design classes — inventory

Sixteen design classes CLS-012..CLS-027, one per analysis class ACL-001..ACL-016. Supporting value objects, enums, configuration classes and repository interfaces carry no CLS label: they are part of the contract of the class that declares them and are not independent trace endpoints.

| Design class | Analysis class | Component | Kind |
|---|---|---|---|
| CLS-012 ClockingService | ACL-001 | COMP-002 | service — implements INT-001 |
| CLS-013 ClockingRecord | ACL-002 | COMP-002 | entity |
| CLS-014 HrClockingService | ACL-007, ACL-008 | COMP-003 | service — implements INT-002 |
| CLS-015 ClockingReportExporter | ACL-009 | COMP-004 | service — implements INT-003 |
| CLS-016 ExportRow | ACL-010 | COMP-004 | value object |
| CLS-017 NewsService | ACL-011 | COMP-005 | service — implements INT-004 |
| CLS-018 NewsItem | ACL-012 | COMP-005 | entity |
| CLS-019 DirectorySearchService | ACL-003 | COMP-006 | service — implements INT-005 |
| CLS-020 DirectoryEntry | ACL-004 | COMP-006 | value object — never persisted |
| CLS-021 WorkerCategoryService | ACL-006 | COMP-007 | service — implements INT-006 |
| CLS-022 WorkerCategoryLink | ACL-005 | COMP-007 | entity — the two-column link |
| CLS-023 PortalAuthorizer | ACL-015 | COMP-008 | service — implements INT-007 |
| CLS-024 AuditTrailWriter | ACL-013 | COMP-009 | service — implements INT-008 |
| CLS-025 AuditRecord | ACL-014 | COMP-009 | entity — append only |
| CLS-026 LdapDirectoryGateway | ACL-016 | COMP-010 | adapter — implements INT-009 |
| CLS-027 PortalStore | — | COMP-011 | repository — implements INT-010 |

### Design classes — Clocking Service, HR Clocking Operations, Clocking Report Export

```plantuml
@startuml
title Design classes — COMP-002 Clocking Service, COMP-003 HR Clocking Operations, COMP-004 Clocking Report Export

skinparam classAttributeIconSize 0

package "COMP-002 Clocking Service" {
  interface "IClocking\nINT-001" as ICLK {
    + TodayStatusAsync(account : string) : Task<ClockingStatus>
    + RecordPressAsync(account : string, kind : ClockingKind, pressedAtUtc : DateTimeOffset, idempotencyKey : Guid) : Task<RecordedClocking>
    + CurrentMonthHistoryAsync(account : string, year : int, month : int) : Task<IReadOnlyList<ClockingRecord>>
  }

  class "CLS-012 ClockingService" as ClockingService <<service>> {
    - _store : IPortalStore
    - _time : TimeProvider
    + TodayStatusAsync(account : string) : Task<ClockingStatus>
    + RecordPressAsync(account : string, kind : ClockingKind, pressedAtUtc : DateTimeOffset, idempotencyKey : Guid) : Task<RecordedClocking>
    + CurrentMonthHistoryAsync(account : string, year : int, month : int) : Task<IReadOnlyList<ClockingRecord>>
    - ResolveCalendarDate(pressedAtUtc : DateTimeOffset) : DateOnly
  }

  class "CLS-013 ClockingRecord" as ClockingRecord <<entity>> {
    + Id : long
    + EmployeeAccount : string
    + CalendarDate : DateOnly
    + Kind : ClockingKind
    + PressedAtUtc : DateTimeOffset
    + IdempotencyKey : Guid?
    + IsCorrection : bool
    + SupersedesClockingId : long?
    + IsEffective() : bool
  }

  enum "ClockingKind" as CK {
    ClockIn
    ClockOut
  }

  class "ClockingStatus" as ClockingStatus <<value>> {
    + ClockInAtUtc : DateTimeOffset?
    + ClockOutAtUtc : DateTimeOffset?
    + IsComplete : bool
  }

  class "RecordedClocking" as RecordedClocking <<value>> {
    + Id : long
    + PressedAtUtc : DateTimeOffset
    + CalendarDate : DateOnly
    + WasDuplicate : bool
  }
}

package "COMP-003 HR Clocking Operations" {
  interface "IHRClocking\nINT-002" as IHR {
    + MonthOverviewAsync(year : int, month : int) : Task<IReadOnlyList<ClockingOverviewRow>>
    + CorrectAsync(command : ClockingCorrection) : Task<CorrectionResult>
    + InsertAsync(command : ClockingCorrection) : Task<CorrectionResult>
  }

  class "CLS-014 HrClockingService" as HrClockingService <<service>> {
    - _store : IPortalStore
    - _audit : IAuditTrail
    + MonthOverviewAsync(year : int, month : int) : Task<IReadOnlyList<ClockingOverviewRow>>
    + CorrectAsync(command : ClockingCorrection) : Task<CorrectionResult>
    + InsertAsync(command : ClockingCorrection) : Task<CorrectionResult>
    - ValidateDay(command : ClockingCorrection, effective : ClockingRecord?) : ValidationResult
  }

  class "ClockingCorrection" as ClockingCorrection <<command>> {
    + EmployeeAccount : string
    + CalendarDate : DateOnly
    + Kind : ClockingKind
    + TimeLocal : TimeOnly
    + Reason : string
  }

  class "ClockingOverviewRow" as ClockingOverviewRow <<value>> {
    + EmployeeAccount : string
    + CalendarDate : DateOnly
    + ClockInLocal : TimeOnly?
    + ClockOutLocal : TimeOnly?
    + IsComplete : bool
    + IsCorrected : bool
  }

  class "CorrectionResult" as CorrectionResult <<value>> {
    + Succeeded : bool
    + Refusal : string?
    + ClockingId : long?
  }
}

package "COMP-004 Clocking Report Export" {
  interface "IClockingExport\nINT-003" as IEXP {
    + ExportMonthAsync(year : int, month : int) : Task<ExportResult>
  }

  class "CLS-015 ClockingReportExporter" as ClockingReportExporter <<service>> {
    - _store : IPortalStore
    - _categories : ICategoryRegistry
    - _directory : IADDirectoryRead
    + ExportMonthAsync(year : int, month : int) : Task<ExportResult>
    - GroupByEmployeeDay(clockings : IReadOnlyList<ClockingRecord>) : IReadOnlyList<EmployeeDay>
    - ResolveNames(accounts : IReadOnlySet<string>) : Task<IReadOnlyDictionary<string, AdUserRecord>>
  }

  class "CLS-016 ExportRow" as ExportRow <<value>> {
    + EmployeeId : string
    + FullName : string
    + WorkerCategory : string?
    + Date : DateOnly
    + ClockIn : TimeOnly?
    + ClockOut : TimeOnly?
    + HoursWorked : decimal?
    + Corrected : bool
    + ToCsvLine() : string
  }

  class "ExportResult" as ExportResult <<value>> {
    + FileName : string
    + RowCount : int
    + Csv : Stream
  }
}

ICLK <|.. ClockingService
ClockingService --> ClockingRecord : reads, appends
ClockingService ..> ClockingStatus : returns
ClockingService ..> RecordedClocking : returns
ClockingService ..> CK

IHR <|.. HrClockingService
HrClockingService --> ClockingRecord : appends a superseding row
HrClockingService --> IAuditTrail : append in the same transaction
HrClockingService ..> ClockingCorrection : takes
HrClockingService ..> ClockingOverviewRow : returns
HrClockingService ..> CorrectionResult : returns

IEXP <|.. ClockingReportExporter
ClockingReportExporter ..> ExportRow : builds
ClockingReportExporter ..> ExportResult : returns
ClockingReportExporter --> ICategoryRegistry : reads category by AD user id
ClockingReportExporter --> IADDirectoryRead : reads FullName

note bottom of ClockingService
  NFR-001: RecordPressAsync is one insert and no external call.
  SS-03: it never calls IAuditTrail — the stored row already carries
  who (EmployeeAccount) and when (PressedAtUtc).
  AC-005: a repeated IdempotencyKey returns the stored row with
  WasDuplicate = true and writes nothing.
end note
note bottom of HrClockingService
  SS-12: a correction appends a new row with IsCorrection = true and
  SupersedesClockingId = the effective row; the original row is never
  updated and never deleted. The correction and its audit row share
  one transaction through IPortalStore.
end note
note bottom of ExportRow
  FR-009 / SS-07: the eight columns in the declared order. ClockOut and
  HoursWorked stay null (empty in the CSV) where no clock-out exists.
  ToCsvLine formats with InvariantCulture.
end note
@enduml
```

### Design classes — News Service, Directory Search, Worker Category Registry

```plantuml
@startuml
title Design classes — COMP-005 News Service, COMP-006 Directory Search, COMP-007 Worker Category Registry

skinparam classAttributeIconSize 0

package "COMP-005 News Service" {
  interface "INews\nINT-004" as INEWS {
    + ListPublishedAsync(category : NewsCategory?) : Task<NewsList>
    + PublishAsync(item : NewsDraft) : Task<NewsItem>
    + EditAsync(id : long, item : NewsDraft) : Task<NewsItem>
    + UnpublishAsync(id : long) : Task<NewsItem>
    + SetFeaturedAsync(id : long, featured : bool) : Task<NewsItem>
  }

  class "CLS-017 NewsService" as NewsService <<service>> {
    - _store : IPortalStore
    - _audit : IAuditTrail
    + ListPublishedAsync(category : NewsCategory?) : Task<NewsList>
    + PublishAsync(item : NewsDraft) : Task<NewsItem>
    + EditAsync(id : long, item : NewsDraft) : Task<NewsItem>
    + UnpublishAsync(id : long) : Task<NewsItem>
    + SetFeaturedAsync(id : long, featured : bool) : Task<NewsItem>
    - ClearFeaturedExcept(id : long?) : Task
  }

  class "CLS-018 NewsItem" as NewsItem <<entity>> {
    + Id : long
    + Title : string
    + Body : string
    + Category : NewsCategory
    + PublishedAtUtc : DateTimeOffset
    + IsPublished : bool
    + IsFeatured : bool
  }

  class "NewsDraft" as NewsDraft <<command>> {
    + Title : string
    + Body : string
    + Date : DateOnly
    + Category : NewsCategory
    + Feature : bool
  }

  class "NewsList" as NewsList <<value>> {
    + Items : IReadOnlyList<NewsItem>
    + Featured : NewsItem?
  }

  enum "NewsCategory" as NC {
    General
    HR
    IT
    Events
  }
}

package "COMP-006 Directory Search" {
  interface "IDirectorySearch\nINT-005" as IDIR {
    + SearchAsync(criteria : DirectoryCriteria) : Task<IReadOnlyList<DirectoryEntry>>
  }

  class "CLS-019 DirectorySearchService" as DirectorySearchService <<service>> {
    - _directory : IADDirectoryRead
    - _categories : ICategoryRegistry
    + SearchAsync(criteria : DirectoryCriteria) : Task<IReadOnlyList<DirectoryEntry>>
  }

  class "DirectoryCriteria" as DirectoryCriteria <<value>> {
    + Name : string?
    + Department : string?
    + Office : string?
    + Category : WorkerCategory?
  }

  class "CLS-020 DirectoryEntry" as DirectoryEntry <<value>> {
    + AdUserId : string
    + Name : string
    + JobTitle : string?
    + Department : string?
    + Office : string?
    + Email : string?
    + Extension : string?
    + Category : WorkerCategory?
  }
}

package "COMP-007 Worker Category Registry" {
  interface "ICategoryRegistry\nINT-006" as ICAT {
    + ReadAsync(adUserIds : IReadOnlySet<string>) : Task<IReadOnlyDictionary<string, WorkerCategory>>
    + AssignAsync(adUserId : string, category : WorkerCategory) : Task<CategoryResult>
    + ClearAsync(adUserId : string) : Task<CategoryResult>
  }

  class "CLS-021 WorkerCategoryService" as WorkerCategoryService <<service>> {
    - _store : IPortalStore
    - _audit : IAuditTrail
    + ReadAsync(adUserIds : IReadOnlySet<string>) : Task<IReadOnlyDictionary<string, WorkerCategory>>
    + AssignAsync(adUserId : string, category : WorkerCategory) : Task<CategoryResult>
    + ClearAsync(adUserId : string) : Task<CategoryResult>
  }

  class "CLS-022 WorkerCategoryLink" as WorkerCategoryLink <<entity>> {
    + AdUserId : string
    + Category : WorkerCategory
  }

  enum "WorkerCategory" as WC {
    FullTime
    PartTime
    Contractor
    Intern
  }
}

INEWS <|.. NewsService
NewsService --> NewsItem : reads, writes
NewsService --> IAuditTrail : append in the same transaction
NewsService ..> NewsDraft : takes
NewsService ..> NewsList : returns
NewsItem ..> NC

IDIR <|.. DirectorySearchService
DirectorySearchService --> IADDirectoryRead : reads the six AD fields
DirectorySearchService --> ICategoryRegistry : joins by AD user id
DirectorySearchService ..> DirectoryCriteria : takes
DirectorySearchService ..> DirectoryEntry : returns

ICAT <|.. WorkerCategoryService
WorkerCategoryService --> WorkerCategoryLink : writes
WorkerCategoryService --> IAuditTrail : append in the same transaction
WorkerCategoryLink ..> WC

note bottom of NewsService
  CON-003: SetFeaturedAsync and the Feature flag of Publish/Edit clear the
  currently featured item inside the same transaction; the store holds a
  partial unique index as the backstop for any write path.
  CON-004: UnpublishAsync sets IsPublished = false and, when it was featured,
  IsFeatured = false. No delete operation exists.
  CON-021: Category validated against the four enum values.
end note
note top of DirectoryEntry
  CON-006: a value object, never a persisted row.
  An absent attribute stays null — no default (R001, CON-005).
  AdUserId is the join key the category is read by and the key UC-008's
  category control is addressed to (CON-007) — not a displayed field.
end note
note bottom of WorkerCategoryLink
  CON-007: exactly two columns. CON-005: may be absent; ClearAsync removes
  the link and the employee still appears in the directory and the export.
end note
@enduml
```

### Design classes — Identity, Audit Trail, AD Directory Gateway, Portal Data Store

```plantuml
@startuml
title Design classes — COMP-008 Identity and Authorisation, COMP-009 Audit Trail, COMP-010 AD Directory Gateway, COMP-011 Portal Data Store

skinparam classAttributeIconSize 0

package "COMP-008 Identity and Authorisation" {
  interface "IAuthorisation\nINT-007" as IAUTH {
    + ResolveCallerAsync(principal : ClaimsPrincipal) : Task<Caller>
    + RequireHrAsync(principal : ClaimsPrincipal) : Task<Caller>
  }

  class "CLS-023 PortalAuthorizer" as PortalAuthorizer <<service>> {
    - _options : IOptions<PortalIdentityOptions>
    + ResolveCallerAsync(principal : ClaimsPrincipal) : Task<Caller>
    + RequireHrAsync(principal : ClaimsPrincipal) : Task<Caller>
    - IsHrAdministrator(principal : ClaimsPrincipal) : bool
  }

  class "Caller" as Caller <<value>> {
    + SamAccountName : string
    + DisplayName : string
    + IsHrAdministrator : bool
  }

  class "PortalIdentityOptions" as PortalIdentityOptions <<configuration>> {
    + Issuer : string
    + ClientId : string
    + ClientSecret : string
    + HrGroupClaimValue : string
  }
}

package "COMP-009 Audit Trail" {
  interface "IAuditTrail\nINT-008" as IAUD {
    + AppendAsync(entry : AuditEntry, tx : IDbTransaction) : Task
  }

  class "CLS-024 AuditTrailWriter" as AuditTrailWriter <<service>> {
    - _store : IPortalStore
    + AppendAsync(entry : AuditEntry, tx : IDbTransaction) : Task
    - ValidateSubject(entry : AuditEntry) : void
  }

  class "AuditEntry" as AuditEntry <<command>> {
    + Event : AuditedEvent
    + ActorAccount : string
    + OccurredAtUtc : DateTimeOffset
    + PreviousValue : string?
    + Reason : string?
    + SubjectNewsItemId : long?
    + SubjectAdUserId : string?
    + SubjectCalendarDate : DateOnly?
  }

  class "CLS-025 AuditRecord" as AuditRecord <<entity>> {
    + Id : long
    + Event : AuditedEvent
    + ActorAccount : string
    + OccurredAtUtc : DateTimeOffset
    + PreviousValue : string?
    + Reason : string?
    + SubjectNewsItemId : long?
    + SubjectAdUserId : string?
    + SubjectCalendarDate : DateOnly?
  }

  enum "AuditedEvent" as AE {
    NewsPublished
    NewsEdited
    NewsUnpublished
    CategoryChanged
    ClockingCorrected
  }
}

package "COMP-010 AD Directory Gateway" {
  interface "IADDirectoryRead\nINT-009" as IAD {
    + ReadEmployeesAsync(query : AdSearchQuery) : Task<IReadOnlyList<AdUserRecord>>
  }

  class "CLS-026 LdapDirectoryGateway" as LdapDirectoryGateway <<adapter>> {
    - _options : IOptions<LdapDirectoryOptions>
    + ReadEmployeesAsync(query : AdSearchQuery) : Task<IReadOnlyList<AdUserRecord>>
    - BuildFilter(query : AdSearchQuery) : string
  }

  class "AdUserRecord" as AdUserRecord <<value>> {
    + AdUserId : string
    + SamAccountName : string
    + DisplayName : string
    + JobTitle : string?
    + Department : string?
    + Office : string?
    + Email : string?
    + Extension : string?
  }

  class "LdapDirectoryOptions" as LdapDirectoryOptions <<configuration>> {
    + Host : string
    + BindAccount : string
    + BindPassword : string
    + BaseDn : string
  }
}

package "COMP-011 Portal Data Store" {
  interface "IPortalStore\nINT-010" as ISTORE {
    + BeginTransactionAsync() : Task<IDbTransaction>
  }

  class "CLS-027 PortalStore" as PortalStore <<repository>> {
    + Clockings : IClockingRepository
    + News : INewsRepository
    + Categories : ICategoryRepository
    + Audits : IAuditRepository
    + BeginTransactionAsync() : Task<IDbTransaction>
  }

  interface "IClockingRepository" as ICR {
    + FindEffectiveAsync(account : string, date : DateOnly, kind : ClockingKind) : Task<ClockingRecord?>
    + FindByIdempotencyKeyAsync(key : Guid) : Task<ClockingRecord?>
    + FindByAccountMonthAsync(account : string, year : int, month : int) : Task<IReadOnlyList<ClockingRecord>>
    + FindByMadridMonthAsync(year : int, month : int) : Task<IReadOnlyList<ClockingRecord>>
    + InsertAsync(record : ClockingRecord) : Task<long>
  }

  interface "INewsRepository" as INR {
    + ListPublishedAsync(category : NewsCategory?) : Task<IReadOnlyList<NewsItem>>
    + FindFeaturedAsync() : Task<NewsItem?>
    + FindByIdAsync(id : long) : Task<NewsItem?>
    + ClearFeaturedExceptAsync(id : long?) : Task
    + UpsertAsync(item : NewsItem) : Task<long>
  }

  interface "ICategoryRepository" as IKR {
    + ReadAsync(adUserIds : IReadOnlySet<string>) : Task<IReadOnlyDictionary<string, WorkerCategory>>
    + UpsertAsync(adUserId : string, category : WorkerCategory) : Task
    + RemoveAsync(adUserId : string) : Task
  }

  interface "IAuditRepository" as IAR {
    + InsertAsync(record : AuditRecord) : Task
  }
}

IAUTH <|.. PortalAuthorizer
PortalAuthorizer ..> PortalIdentityOptions : reads from configuration
PortalAuthorizer ..> Caller : returns

IAUD <|.. AuditTrailWriter
AuditTrailWriter ..> AuditEntry : takes
AuditTrailWriter --> AuditRecord : appends
AuditEntry ..> AE
AuditRecord ..> AE

IAD <|.. LdapDirectoryGateway
LdapDirectoryGateway ..> LdapDirectoryOptions : reads from configuration
LdapDirectoryGateway ..> AdUserRecord : returns

ISTORE <|.. PortalStore
PortalStore --> ICR
PortalStore --> INR
PortalStore --> IKR
PortalStore --> IAR

note bottom of PortalAuthorizer
  NFR-005: two levels only, from the AD group claim of the session.
  The HR level is resolved from the session claim alone — no LDAP group
  read exists, here or in COMP-010.
  The worker category never participates in this decision.
  CON-017: identity settings are placeholders read from configuration.
end note
note bottom of AuditTrailWriter
  NFR-003 / SS-03: append only; no update, no delete, no read API.
  Written inside the caller's transaction — a failed audit insert
  fails the change it records.
  ValidateSubject: exactly the subject attribute of the entry's event is
  set and the others are null, PreviousValue and Reason are set for
  ClockingCorrected only — the same rule the store's ck_audit_subject
  and ck_audit_clocking_carries_value_and_reason hold (TBL-004).
end note
note bottom of AuditEntry
  NFR-003: a row that cannot name its subject is not a trace. The subject
  is the news item for NewsPublished, NewsEdited and NewsUnpublished, the
  AD user id of the worker for CategoryChanged, and the AD user id plus the
  calendar date for ClockingCorrected.
end note
note bottom of LdapDirectoryGateway
  CON-006, CON-017: read only, never writes to Active Directory;
  bind host, account and base DN come from configuration.
  R001: an absent attribute returns null and is stored nowhere.
  One operation only: the six AD-owned employee fields. Group membership
  is not read here — the HR level comes from the AD group claim of the
  authenticated session (NFR-005, SS-02).
end note
note bottom of PortalStore
  CON-013: PostgreSQL 18, Npgsql 10.0.0. Four record families only —
  clockings, news items, the category link, audit records.
  No employee table exists (CON-006).
end note
@enduml
```

### State machines

```plantuml
@startuml
title State machines — NewsItem (CON-003, CON-004) and the employee clocking day (CON-001, CON-002, SS-12)

state "NewsItem — lifecycle of a news item (CLS-018)" as NEWS {
  state "Published, not featured" as PublishedNotFeatured
  state "Published, featured" as PublishedFeatured
  state "Unpublished — hidden, kept" as Unpublished

  [*] --> PublishedNotFeatured : PublishAsync(item, Feature = false) — audit NewsPublished
  [*] --> PublishedFeatured : PublishAsync(item, Feature = true) — audit NewsPublished

  PublishedNotFeatured --> PublishedFeatured : SetFeaturedAsync(id, true) or EditAsync(Feature = true) — previously featured item cleared in the same transaction
  PublishedFeatured --> PublishedNotFeatured : SetFeaturedAsync(id, false) or EditAsync(Feature = false) — no replacement chosen

  PublishedNotFeatured --> PublishedNotFeatured : EditAsync(title, body, date, category) — audit NewsEdited
  PublishedFeatured --> PublishedFeatured : EditAsync(title, body, date, category) — audit NewsEdited

  PublishedNotFeatured --> Unpublished : UnpublishAsync(id) — audit NewsUnpublished
  PublishedFeatured --> Unpublished : UnpublishAsync(id) — isFeatured cleared, no other item promoted — audit NewsUnpublished

  Unpublished --> Unpublished : nothing — no edit, no republish, no delete

  note bottom of PublishedFeatured
    CON-003, SS-06: entering this state clears the previously featured item
    inside the same transaction; the store's partial unique index makes the
    invariant hold for every write path.
  end note
  note bottom of Unpublished
    CON-004: the row stays. There is no delete state, no delete operation
    and no archive screen. The audit records are kept.
  end note
}

state "Clocking day — effective rows of one employee on one CalendarDate (CLS-013)" as DAY {
  state "Open — clock-in recorded, no clock-out" as Open
  state "Complete — clock-in and clock-out" as Complete
  state "Incomplete at midnight" as Incomplete
  state "Corrected — a superseding row exists" as Corrected

  [*] --> Open : RecordPressAsync(kind = ClockIn) — one effective clock-in (CON-001)
  Open --> Complete : RecordPressAsync(kind = ClockOut) — same CalendarDate only
  Open --> Incomplete : the calendar date ends with no clock-out
  Complete --> Complete : a read (CurrentMonthHistory, MonthOverview) changes nothing
  Incomplete --> Corrected : CorrectAsync — new row supersedes the effective row, audit ClockingCorrected
  Complete --> Corrected : CorrectAsync — new row supersedes the effective row, audit ClockingCorrected
  Open --> Corrected : InsertAsync(kind = ClockOut) — new row with SupersedesClockingId = null, audit ClockingCorrected
  Corrected --> Corrected : a further CorrectAsync — another row superseding the last effective row

  note right of Incomplete
    CON-001: a clocking still open at midnight is an incomplete day
    for that date. It never carries into the next day.
  end note
  note bottom of Corrected
    SS-12, CON-002: the original row is never updated and never deleted —
    each change appends a row and the effective row is the one no other row
    supersedes. The day then exports Corrected = Y (FR-009).
    CorrectAsync supersedes the effective row; InsertAsync supersedes nothing
    (SupersedesClockingId = null) because the effective row of that kind is
    absent — INT-002's postcondition.
  end note
}
@enduml
```

### Design entity classes and the record family each persists in

Four of the sixteen design classes are persisted entities, each in one record family of COMP-011 Portal Data Store (PostgreSQL 18, CON-013). Two further classes look like entities and are not: CLS-020 DirectoryEntry is a read-through projection of Active Directory and is never stored (CON-006), and CLS-016 ExportRow is built per export row and discarded. No employee table exists anywhere in the store.

| Design class | Record family | Key and invariants held in the store | Owner of the write |
|---|---|---|---|
| CLS-013 ClockingRecord | Clocking — an append-only chain | `Id` key; unique `IdempotencyKey` (null on a correction, AC-005); unique `SupersedesClockingId` (SS-12); one effective row per `EmployeeAccount`, `CalendarDate`, `Kind` (CON-001); no update, no delete (CON-002) | CLS-012, CLS-014 |
| CLS-018 NewsItem | News item | `Id` key; partial unique index on `IsFeatured` — at most one featured row for every write path (CON-003); `IsPublished` false hides, the row stays (CON-004) | CLS-017 |
| CLS-022 WorkerCategoryLink | Worker-category link — two columns | `AdUserId` key; `Category` from the four declared values or null (CON-005, CON-007) | CLS-021 |
| CLS-025 AuditRecord | Audit records — append only | `Id` key; no update, no delete; exactly the subject attributes of its event are set — `SubjectNewsItemId` for the three news events, `SubjectAdUserId` for `CategoryChanged`, `SubjectAdUserId` and `SubjectCalendarDate` for `ClockingCorrected` (NFR-003); `PreviousValue` and `Reason` populated for `ClockingCorrected` only (NFR-003, SS-03) | CLS-024 |

```plantuml
@startuml
title Design entity classes and the record families they persist in — COMP-011 Portal Data Store

skinparam classAttributeIconSize 0

package "COMP-011 Portal Data Store — PostgreSQL 18 (CON-013)" {
  class "CLS-013 ClockingRecord" as CLK <<entity>> {
    + Id : long
    + EmployeeAccount : string
    + CalendarDate : DateOnly
    + Kind : ClockingKind
    + PressedAtUtc : DateTimeOffset
    + IdempotencyKey : Guid?
    + IsCorrection : bool
    + SupersedesClockingId : long?
  }

  class "CLS-018 NewsItem" as NEWS <<entity>> {
    + Id : long
    + Title : string
    + Body : string
    + Category : NewsCategory
    + PublishedAtUtc : DateTimeOffset
    + IsPublished : bool
    + IsFeatured : bool
  }

  class "CLS-022 WorkerCategoryLink" as WCL <<entity>> {
    + AdUserId : string
    + Category : WorkerCategory
  }

  class "CLS-025 AuditRecord" as AUD <<entity>> {
    + Id : long
    + Event : AuditedEvent
    + ActorAccount : string
    + OccurredAtUtc : DateTimeOffset
    + PreviousValue : string?
    + Reason : string?
    + SubjectNewsItemId : long?
    + SubjectAdUserId : string?
    + SubjectCalendarDate : DateOnly?
  }
}

class "CLS-016 ExportRow" as ROW <<value>> {
  + EmployeeId : string
  + FullName : string
  + WorkerCategory : string?
  + Date : DateOnly
  + ClockIn : TimeOnly?
  + ClockOut : TimeOnly?
  + HoursWorked : decimal?
  + Corrected : bool
}

class "CLS-020 DirectoryEntry" as ENTRY <<value>> {
  + Name : string
  + JobTitle : string?
  + Department : string?
  + Office : string?
  + Email : string?
  + Extension : string?
  + Category : WorkerCategory?
}

CLK "0..1" --> "0..1" CLK : SupersedesClockingId
NEWS "0..1" --> "0..*" AUD : subject of NewsPublished, NewsEdited, NewsUnpublished
WCL "0..1" --> "0..*" AUD : subject of CategoryChanged
CLK "0..*" --> "0..*" AUD : subject of ClockingCorrected — employee account + calendar date

note bottom of ROW
  Not persisted: built per export row from CLS-013, CLS-022 and the AD read.
end note
note bottom of ENTRY
  Not persisted: read through from Active Directory (CON-006).
  No employee table exists.
end note
note right of CLK
  Unique IdempotencyKey (null on a correction): a repeated press writes nothing (AC-005).
  Unique SupersedesClockingId: a row is superseded at most once (SS-12).
  One effective row per EmployeeAccount, CalendarDate and Kind (CON-001).
  The original row is never updated and never deleted (CON-002).
end note
note right of NEWS
  Partial unique index on IsFeatured: at most one featured row, for every write path (CON-003).
  IsPublished false hides the item; the row stays (CON-004).
end note
note right of WCL
  Two columns only, AdUserId the key; Category null when absent (CON-005, CON-007).
end note
note bottom of AUD
  Append only: no update, no delete. PreviousValue and Reason are populated
  for ClockingCorrected only (NFR-003, SS-03).
  NFR-003 attribution: the row names its subject — SubjectNewsItemId for the
  three news events, SubjectAdUserId for CategoryChanged, SubjectAdUserId and
  SubjectCalendarDate for ClockingCorrected. Exactly the subject attributes of
  its event are set (ck_audit_subject, TBL-004).
end note
@enduml
```

Derived values are not stored columns: the effective clocking row is the row no other row supersedes; `Corrected` = `Y` is the presence of an `IsCorrection` row for that employee and calendar date; `HoursWorked` is computed from the effective recorded times, never the minute-rounded display values (FR-009).

`CalendarDate` is a stored column, not a query expression: resolved in Europe/Madrid at accept time (SS-04). `PressedAtUtc` is stored in UTC and rendered in Europe/Madrid (CON-008). The column-level physical design — table names, column types, index definitions, the ORM mapping — belongs to the Database Designer; this block fixes which design class owns which record family and the invariant the store holds for it.

### Physical schema — the four tables of COMP-011 Portal Data Store

Column-level physical design of the four record families on PostgreSQL 18 (CON-013). Table ids TBL-001..TBL-004 are stable. Naming convention: singular snake_case table names; `<table>_pk` for primary key constraints; `ux_<table>_<what>` for unique indexes, `ix_<table>_<what>` for plain indexes, `ck_<table>_<rule>` for check constraints, `fk_<table>_<target>` for foreign keys. No employee table exists (CON-006).

```plantuml
@startuml
title Portal — physical schema: the four tables of COMP-011 Portal Data Store (PostgreSQL 18, CON-013)

skinparam classAttributeIconSize 0

package "COMP-011 Portal Data Store — four tables, no employee table (CON-006)" {

  class "clocking_record\nTBL-001" as T_CLK <<table>> {
    clocking_id : bigint <<PK>> <<identity>>
    --
    employee_account : text <<NOT NULL>>
    calendar_date : date <<NOT NULL>>
    kind : text <<NOT NULL>>
    pressed_at_utc : timestamptz <<NOT NULL>>
    idempotency_key : uuid <<NULL>>
    is_correction : boolean <<NOT NULL>>
    supersedes_clocking_id : bigint <<NULL>> <<FK>>
  }

  class "news_item\nTBL-002" as T_NEWS <<table>> {
    news_item_id : bigint <<PK>> <<identity>>
    --
    title : text <<NOT NULL>>
    body : text <<NOT NULL>>
    news_category : text <<NOT NULL>>
    published_at_utc : timestamptz <<NOT NULL>>
    is_published : boolean <<NOT NULL>>
    is_featured : boolean <<NOT NULL>>
  }

  class "worker_category_link\nTBL-003" as T_CAT <<table>> {
    ad_user_id : text <<PK>>
    --
    category : text <<NOT NULL>>
  }

  class "audit_record\nTBL-004" as T_AUD <<table>> {
    audit_record_id : bigint <<PK>> <<identity>>
    --
    event : text <<NOT NULL>>
    actor_account : text <<NOT NULL>>
    occurred_at_utc : timestamptz <<NOT NULL>>
    previous_value : text <<NULL>>
    reason : text <<NULL>>
    subject_news_item_id : bigint <<NULL>> <<FK>>
    subject_ad_user_id : text <<NULL>>
    subject_calendar_date : date <<NULL>>
  }
}

T_CLK "0..1" --> "0..1" T_CLK : supersedes_clocking_id
T_AUD "0..*" --> "0..1" T_NEWS : subject_news_item_id
T_AUD ..> T_CAT : subject_ad_user_id — AD user id, not a foreign key
T_AUD ..> T_CLK : subject_ad_user_id + subject_calendar_date — day key, not a foreign key

note right of T_CLK
  PK clocking_record_pk (clocking_id)
  FK fk_clocking_supersedes -> clocking_record(clocking_id)
     ON DELETE RESTRICT ON UPDATE RESTRICT
  ck_clocking_kind: kind IN ('ClockIn','ClockOut')
  ck_clocking_key_matches_origin:
    (is_correction AND idempotency_key IS NULL)
    OR (NOT is_correction AND idempotency_key IS NOT NULL)
  ck_clocking_no_self_supersede
  ux_clocking_idempotency_key UNIQUE (idempotency_key) WHERE NOT NULL — AC-005
  ux_clocking_supersedes      UNIQUE (supersedes_clocking_id) WHERE NOT NULL — SS-12
  ux_clocking_root            UNIQUE (employee_account, calendar_date, kind)
                              WHERE supersedes_clocking_id IS NULL — CON-001
  trg_clocking_record_guard BEFORE INSERT: calendar_date is the Europe/Madrid
  date of pressed_at_utc; a correction keeps employee, date and kind of the row it
  supersedes; an ordinary ClockOut needs a ClockIn on the same calendar date.
  No UPDATE, no DELETE: the application role holds SELECT, INSERT only (CON-002).
end note

note right of T_NEWS
  PK news_item_pk (news_item_id)
  ck_news_item_title_not_blank, ck_news_item_body_not_blank
  ck_news_item_category: news_category IN ('General','HR','IT','Events') — CON-021
  ck_news_item_unpublished_not_featured: is_published OR NOT is_featured — CON-003
  ux_news_item_featured UNIQUE (is_featured) WHERE is_featured — CON-003, SS-06
  ix_news_item_published (published_at_utc DESC, news_item_id DESC) WHERE is_published
  ix_news_item_published_category (news_category, published_at_utc DESC, news_item_id DESC)
     WHERE is_published
  No DELETE privilege: unpublish flips is_published and the row stays (CON-004).
end note

note bottom of T_CAT
  CON-007: exactly two columns — ad_user_id is the primary key and there is no
  surrogate id. ClearAsync removes the row; a worker with no category has no row.
  ck_worker_category_link_category: category IN
  ('Full-time','Part-time','Contractor','Intern') — CON-005.
  No index beyond the primary key: every read is a PK lookup over = ANY($1).
end note

note right of T_AUD
  PK audit_record_pk (audit_record_id)
  FK fk_audit_news_item -> news_item(news_item_id)
     ON DELETE RESTRICT ON UPDATE RESTRICT
  ck_audit_event: event IN ('NewsPublished','NewsEdited','NewsUnpublished',
                            'CategoryChanged','ClockingCorrected') — SS-03
  ck_audit_subject: exactly the subject columns of its event are NOT NULL
  ck_audit_clocking_carries_value_and_reason: previous_value and reason are
  NOT NULL for ClockingCorrected and NULL for the other four events — NFR-003
  Append only: the application role holds SELECT, INSERT only (NFR-003, SS-03).
  The three subject columns carry the attribution NFR-003 requires and match
  CLS-025 AuditRecord / AuditEntry attribute for attribute; INT-008 AppendAsync
  requires them per event.
end note
@enduml
```

| Design Model type | Column type | Rule |
|---|---|---|
| `string` | `text` | no varchar length cap; length is a domain rule |
| `DateOnly` | `date` | `calendar_date` is the stored Europe/Madrid day (SS-04) — never a query expression |
| `DateTimeOffset` | `timestamptz` | written in UTC, read back as UTC (CON-008) |
| `enum` (ClockingKind, NewsCategory, WorkerCategory, AuditedEvent) | `text` + CHECK | no PostgreSQL enum type and no lookup table — the CHECK is the closed list (CON-005, CON-021) |
| `bool` | `boolean NOT NULL` | never nullable; absence of a category is a missing link row, not a null flag |
| surrogate identity | `bigint GENERATED ALWAYS AS IDENTITY` | TBL-001, TBL-002, TBL-004 |
| natural key | `text` | TBL-003 `ad_user_id` — the AD user id is the key (CON-007) |

### Index strategy

Every index exists for one named access path; nothing is indexed on speculation. The probe each call makes is read from the store access path as implemented (`NpgsqlClockingRepository` on the integration line), so the index named for each call is the one the plan uses — no index was added or dropped for this.

```plantuml
@startuml
title Portal — index strategy: every index and the store access path it serves

skinparam classAttributeIconSize 0

package "TBL-001 clocking_record" as P1 {
  class "clocking_record_pk\nPRIMARY KEY (clocking_id)" as K1 <<index>>
  class "ux_clocking_idempotency_key\nUNIQUE (idempotency_key)\nWHERE idempotency_key IS NOT NULL" as K2 <<index>>
  class "ux_clocking_supersedes\nUNIQUE (supersedes_clocking_id)\nWHERE supersedes_clocking_id IS NOT NULL" as K3 <<index>>
  class "ux_clocking_root\nUNIQUE (employee_account, calendar_date, kind)\nWHERE supersedes_clocking_id IS NULL" as K4 <<index>>
  class "ix_clocking_employee_date\n(employee_account, calendar_date)\nINCLUDE (kind, pressed_at_utc, is_correction, supersedes_clocking_id)" as K5 <<index>>
  class "ix_clocking_calendar_date\n(calendar_date)\nINCLUDE (employee_account, kind, pressed_at_utc, is_correction, supersedes_clocking_id)" as K6 <<index>>
}

package "TBL-002 news_item" as P2 {
  class "news_item_pk\nPRIMARY KEY (news_item_id)" as N1 <<index>>
  class "ux_news_item_featured\nUNIQUE (is_featured)\nWHERE is_featured" as N2 <<index>>
  class "ix_news_item_published\n(published_at_utc DESC, news_item_id DESC)\nWHERE is_published" as N3 <<index>>
  class "ix_news_item_published_category\n(news_category, published_at_utc DESC, news_item_id DESC)\nWHERE is_published" as N4 <<index>>
}

package "TBL-003 worker_category_link" as P3 {
  class "worker_category_link_pk\nPRIMARY KEY (ad_user_id)" as W1 <<index>>
}

package "TBL-004 audit_record" as P4 {
  class "audit_record_pk\nPRIMARY KEY (audit_record_id)" as A1 <<index>>
}

package "Repository operations — CLS-027 PortalStore" as OPS {
  interface "FindByIdempotencyKeyAsync" as O1
  interface "FindEffectiveAsync / InsertAsync" as O2
  interface "FindByAccountMonthAsync" as O3
  interface "FindByMadridMonthAsync" as O4
  interface "ListPublishedAsync / FindFeaturedAsync" as O5
  interface "ICategoryRepository.ReadAsync / UpsertAsync" as O6
  interface "INewsRepository.FindByIdAsync / UpsertAsync" as O7
}

O1 --> K2 : AC-005 unique key — one row per press
O2 --> K5 : the effective-row probe — account + date prefix
O2 --> K3 : the NOT EXISTS anti-join on the superseding row
O2 --> K4 : CON-001 integrity backstop on insert
O3 --> K5 : UC-001 own current-month history
O4 --> K6 : UC-009 export, UC-010 month overview
O5 --> N3 : UC-002 newest-first list
O5 --> N4 : UC-002 category filter
O5 --> N2 : CON-003 the featured item
O6 --> W1 : UC-007 join, UC-008 assign or clear
O7 --> N1 : UC-004, UC-005, UC-006 by item id

note right of K2
  Written on every ordinary press. The store answers a
  repeated key with the row it produced — AC-005, R008.
end note
note right of K5
  Covering: the history read and TodayStatus need no
  second lookup into the table. FindEffectiveAsync reads the
  account + date prefix here; ux_clocking_root is not probeable
  by that query — it enforces CON-001 on insert.
end note
note right of K6
  calendar_date is the stored Europe/Madrid date, so the
  month window is a plain range on a date column — no
  function on a timestamp, no expression index (SS-04).
end note
note bottom of A1
  No secondary index on audit_record: no query on it is declared
  (NFR-003 — compliance reads it directly from the database, no
  in-portal screen). The FK column subject_news_item_id needs no
  index either: DELETE on news_item is not a privilege the
  application holds (CON-004).
end note
note bottom of W1
  No index beyond the primary key: at most 200 rows are read by
  ad_user_id = ANY($1) and written by ON CONFLICT (ad_user_id).
end note
@enduml
```

| Repository call (CLS-027) | Index used | Requirement served |
|---|---|---|
| `FindByIdempotencyKeyAsync` — press de-duplication | `ux_clocking_idempotency_key` | AC-005, R008 |
| `FindEffectiveAsync(account, date, kind)` — outer probe | `ix_clocking_employee_date`, account + date prefix | CON-001, NFR-001 |
| `FindEffectiveAsync` — the `NOT EXISTS` anti-join on the superseding row | `ux_clocking_supersedes` | SS-12 |
| `InsertAsync` — one effective row per employee, date and kind | `ux_clocking_root` — unique backstop at insert, not a probe of the read query | CON-001 |
| `InsertAsync` of a correction (supersession) | `ux_clocking_supersedes` — unique backstop | SS-12 |
| `FindByAccountMonthAsync` | `ix_clocking_employee_date` (covering) | UC-001 history, NFR-001 |
| `FindByMadridMonthAsync` | `ix_clocking_calendar_date` (covering) | UC-009, UC-010 |
| `ListPublishedAsync()` | `ix_news_item_published` | UC-002, NFR-001 |
| `ListPublishedAsync(category)` | `ix_news_item_published_category` | UC-002 filter |
| `FindFeaturedAsync()` | `ux_news_item_featured` | CON-003 |
| `FindByIdAsync`, `UpsertAsync` | `news_item_pk` | UC-004, UC-005, UC-006 |
| `ICategoryRepository.ReadAsync`, `UpsertAsync` | `worker_category_link_pk` | UC-007 join, UC-008, UC-009 |
| `IAuditRepository.InsertAsync` | none — append only, no read query is declared | NFR-003 |

### Triggers and privileges

Two triggers hold invariants the application code alone cannot be trusted for: they fire on every write path, not only on the one the Designer's service happens to use.

| Trigger | On | What it enforces | Source |
|---|---|---|---|
| `trg_clocking_record_guard` | BEFORE INSERT on `clocking_record` | `calendar_date` equals the Europe/Madrid date of `pressed_at_utc`; a superseding row keeps the employee, date and kind of the row it supersedes; an ordinary ClockOut requires a ClockIn on the same calendar date | CON-001, SS-04, SS-12 |
| `trg_news_item_featured_clear` | BEFORE INSERT OR UPDATE on `news_item` | an unpublished item cannot be featured; on an item becoming featured, any other featured row is cleared in the same transaction | CON-003, SS-06 |

| Role | Privilege | Why |
|---|---|---|
| `portal_app` on `clocking_record` | SELECT, INSERT only | CON-002 — the original row is never updated and never deleted |
| `portal_app` on `audit_record` | SELECT, INSERT only | NFR-003, SS-03 — append only; no update, no delete |
| `portal_app` on `news_item` | SELECT, INSERT, UPDATE; no DELETE | CON-004 — unpublish flips `is_published`; deletion is not a privilege the portal has |
| `portal_app` on `worker_category_link` | SELECT, INSERT, UPDATE, DELETE | CON-005 — `ClearAsync` removes the link; the worker still appears, category blank |

`ux_news_item_featured` is the last-line constraint behind `trg_news_item_featured_clear`: two concurrent writes that both set the flag resolve to one featured row, and the loser fails with a constraint error the handler translates into a transaction retry.

### O/R mapping — identity strategy, column mapping and loading policy

```plantuml
@startuml
title Portal — O/R mapping: each persisted design class to its table, identity strategy and loading policy

skinparam classAttributeIconSize 0

package "Design Model — persisted design classes (COMP-011)" as DM {
  class "CLS-013 ClockingRecord" as C13 <<entity>>
  class "CLS-018 NewsItem" as C18 <<entity>>
  class "CLS-022 WorkerCategoryLink" as C22 <<entity>>
  class "CLS-025 AuditRecord" as C25 <<entity>>
  class "CLS-027 PortalStore" as C27 <<repository>>
  class "CLS-016 ExportRow" as C16 <<value>>
  class "CLS-020 DirectoryEntry" as C20 <<value>>
}

package "PostgreSQL 18 — physical tables (CON-013)" as PG {
  class "TBL-001 clocking_record" as T1 <<table>> {
    clocking_id : bigint identity <<PK>>
  }
  class "TBL-002 news_item" as T2 <<table>> {
    news_item_id : bigint identity <<PK>>
  }
  class "TBL-003 worker_category_link" as T3 <<table>> {
    ad_user_id : text <<PK — natural key>>
  }
  class "TBL-004 audit_record" as T4 <<table>> {
    audit_record_id : bigint identity <<PK>>
  }
}

C13 --> T1 : 1:1 · identity: clocking_id\nGENERATED ALWAYS AS IDENTITY
C18 --> T2 : 1:1 · identity: news_item_id\nGENERATED ALWAYS AS IDENTITY
C22 --> T3 : 1:1 · identity: ad_user_id\nnatural key, no surrogate — CON-007
C25 --> T4 : 1:1 · identity: audit_record_id\nGENERATED ALWAYS AS IDENTITY

C27 --> T1 : IClockingRepository
C27 --> T2 : INewsRepository
C27 --> T3 : ICategoryRepository
C27 --> T4 : IAuditRepository

C16 ..> C13 : DERIVED, never stored
C16 ..> C22 : DERIVED, never stored
C20 ..> T3 : AD fields read through —\nonly category joined by id

note right of T1
  Property to column (snake_case, no prefix):
    Id -> clocking_id · EmployeeAccount -> employee_account
    CalendarDate -> calendar_date · Kind -> kind (text)
    PressedAtUtc -> pressed_at_utc (timestamptz, UTC)
    IdempotencyKey -> idempotency_key (uuid, null on a correction)
    IsCorrection -> is_correction · SupersedesClockingId -> supersedes_clocking_id
  Enums stored as text, mapped explicitly in code (no Npgsql enum type):
    ClockingKind.ClockIn/'ClockIn' · ClockingKind.ClockOut/'ClockOut'
  Timestamps: DateTimeOffset converted to UTC on write, offset 0 on read.
  CalendarDate: DateOnly, no time-zone conversion at the mapping layer.
end note

note right of T2
  Id -> news_item_id · Title -> title · Body -> body
  Category -> news_category (NewsCategory.* as text)
  PublishedAtUtc -> published_at_utc (timestamptz, UTC)
  IsPublished -> is_published · IsFeatured -> is_featured
end note

note bottom of T3
  AdUserId is the key — there is no id column (CON-007: exactly two columns).
  AssignAsync is INSERT ... ON CONFLICT (ad_user_id) DO UPDATE SET category = ...;
  ClearAsync is a DELETE of the row.
end note

note bottom of T4
  Id -> audit_record_id · Event -> event (AuditedEvent.* as text)
  ActorAccount -> actor_account · OccurredAtUtc -> occurred_at_utc
  PreviousValue -> previous_value · Reason -> reason
  SubjectNewsItemId -> subject_news_item_id (three news events only)
  SubjectAdUserId -> subject_ad_user_id (CategoryChanged, ClockingCorrected)
  SubjectCalendarDate -> subject_calendar_date (ClockingCorrected only)
end note

note bottom of C27
  Loading policy for all four families: explicit SQL through Npgsql
  (no EF Core change tracker, no lazy proxies, no second-level cache).
  Every read is per request and returns the rows it needs — no
  collection is lazily loaded later. This keeps CON-006 airtight
  (nothing about an employee is held between requests) and keeps
  the clocking press to one round trip (NFR-001).
end note

note bottom of C16
  Value objects are not mapped: CLS-016 is built per export row from
  TBL-001 and TBL-003 plus the LDAP read; CLS-020 is read through
  from Active Directory. No table backs either one.
end note
@enduml
```

| Design class | Table | Identity | Loading policy | Concurrency token |
|---|---|---|---|---|
| CLS-013 ClockingRecord | TBL-001 | `GENERATED ALWAYS AS IDENTITY`, returned on insert; `IdempotencyKey` is the caller-supplied alternate identity | append only: read by id, by key, by account-month, by calendar-date range — never lazily loaded | none — append-only rows are never updated, so lost updates cannot occur |
| CLS-018 NewsItem | TBL-002 | `GENERATED ALWAYS AS IDENTITY` | read by id, published list, featured; whole row per item; no child collection | none — the at-most-one-featured rule is a store invariant, not an optimistic lock |
| CLS-022 WorkerCategoryLink | TBL-003 | natural key `ad_user_id` | read as a dictionary over a set of ids; whole row | none — `ON CONFLICT (ad_user_id) DO UPDATE` is the assignment |
| CLS-025 AuditRecord | TBL-004 | `GENERATED ALWAYS AS IDENTITY` | append only; no read path exists in the portal (NFR-003) | none — append only |
| CLS-016 ExportRow | — | not mapped | built per export row, discarded | — |
| CLS-020 DirectoryEntry | — | not mapped | read-through value from AD joined with TBL-003 | — |

All four families are accessed through plain Npgsql 10.0.0 statements over one connection pool per process (the ADR-001 single ASP.NET Core application). There is no ORM change tracker across requests and no second-level cache: a cache of employee or directory data would be the local copy CON-006 forbids.

### Baseline migration

```plantuml
@startuml
title Portal — baseline migration: one forward script, four tables, least-privilege role (CON-013, CON-018)

skinparam componentStyle rectangle

package "Baseline migration — 0001_baseline" as MIG {
  rectangle "0001_baseline.sql\nBEGIN; ... COMMIT;" as S1
  rectangle "0001_baseline_down.sql\nDROP TABLE in reverse FK order" as S2
}

package "What it creates" as OBJ {
  rectangle "role portal_app — created idempotently by a DO block\nBEFORE the GRANTs; login credential from configuration (CON-017)" as R1
  rectangle "tables — TBL-001 clocking_record\nTBL-002 news_item\nTBL-003 worker_category_link\nTBL-004 audit_record" as R2
  rectangle "constraints — PKs, FKs, CHECKs,\nthree unique indexes, two query indexes" as R3
  rectangle "functions and triggers\ntrg_clocking_record_guard\ntrg_news_item_featured_clear" as R4
  rectangle "schema_migration\n(version text PK, applied_at_utc)" as R5
}

S1 --> R1
S1 --> R2
S1 --> R3
S1 --> R4
S1 --> R5
S2 ..> S1 : inverse, same table list reversed

note bottom of MIG
  CON-018: there is no prior data and nothing to import —
  the baseline is the FIRST and only migration before go-live.
  Every later schema change is a numbered forward script
  (0002_…, 0003_…) plus its inverse; schema_migration holds the
  applied version so a re-run is a no-op.
end note
note bottom of R1
  The role exists before the GRANTs name it, in the same script and
  the same transaction: a GRANT to a role that was never created
  cannot execute. The DO block creates the role only when it is
  absent, so a re-run is a no-op.
  Privileges are the design, not an afterthought: CON-002 forbids
  overwriting or deleting a clocking row and NFR-003 forbids editing
  an audit row — so the application role simply does not hold
  UPDATE or DELETE on those two tables.
end note
@enduml
```

Version sequence: `0001_baseline` is the only migration before go-live — CON-018 records that there is no data migration and the store starts empty. Every later change is a numbered forward script plus its inverse (`0002_<name>.sql` / `0002_<name>_down.sql`); an existing table is altered only by adding a nullable column or a column with a default, never by rewriting a record family in place.

Idempotency: the migration runner opens the transaction, checks `schema_migration` for the version, applies the script and inserts the version row — all in one transaction. Re-applying an applied version is a no-op. Inside the script the role creation is guarded by existence (`pg_roles`), so the privilege grant does not depend on a role an operator created out of band.

This design is implemented by `deploy/sql/0001_baseline.sql` (TBL-001..TBL-004 → that file). The script must execute unchanged on a fresh PostgreSQL 18; a migration that names a role it never creates does not.

```sql
-- 0001_baseline.sql — Portal baseline schema. PostgreSQL 18 (CON-013). Run once, inside one transaction.
BEGIN;

CREATE TABLE worker_category_link (
    ad_user_id  text NOT NULL,
    category    text NOT NULL,
    CONSTRAINT worker_category_link_pk PRIMARY KEY (ad_user_id),
    CONSTRAINT ck_worker_category_link_category
        CHECK (category IN ('Full-time', 'Part-time', 'Contractor', 'Intern'))
);

CREATE TABLE news_item (
    news_item_id     bigint      GENERATED ALWAYS AS IDENTITY,
    title            text        NOT NULL,
    body             text        NOT NULL,
    news_category    text        NOT NULL,
    published_at_utc timestamptz NOT NULL,
    is_published     boolean     NOT NULL DEFAULT false,
    is_featured      boolean     NOT NULL DEFAULT false,
    CONSTRAINT news_item_pk PRIMARY KEY (news_item_id),
    CONSTRAINT ck_news_item_title_not_blank CHECK (btrim(title) <> ''),
    CONSTRAINT ck_news_item_body_not_blank  CHECK (btrim(body) <> ''),
    CONSTRAINT ck_news_item_category
        CHECK (news_category IN ('General', 'HR', 'IT', 'Events')),
    CONSTRAINT ck_news_item_unpublished_not_featured
        CHECK (is_published OR NOT is_featured)
);

CREATE UNIQUE INDEX ux_news_item_featured
    ON news_item (is_featured) WHERE is_featured;
CREATE INDEX ix_news_item_published
    ON news_item (published_at_utc DESC, news_item_id DESC) WHERE is_published;
CREATE INDEX ix_news_item_published_category
    ON news_item (news_category, published_at_utc DESC, news_item_id DESC) WHERE is_published;

CREATE TABLE clocking_record (
    clocking_id            bigint      GENERATED ALWAYS AS IDENTITY,
    employee_account       text        NOT NULL,
    calendar_date          date        NOT NULL,
    kind                   text        NOT NULL,
    pressed_at_utc         timestamptz NOT NULL,
    idempotency_key        uuid        NULL,
    is_correction          boolean     NOT NULL DEFAULT false,
    supersedes_clocking_id bigint      NULL,
    CONSTRAINT clocking_record_pk PRIMARY KEY (clocking_id),
    CONSTRAINT fk_clocking_supersedes FOREIGN KEY (supersedes_clocking_id)
        REFERENCES clocking_record (clocking_id) ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT ck_clocking_kind CHECK (kind IN ('ClockIn', 'ClockOut')),
    CONSTRAINT ck_clocking_key_matches_origin
        CHECK ((is_correction AND idempotency_key IS NULL)
            OR (NOT is_correction AND idempotency_key IS NOT NULL)),
    CONSTRAINT ck_clocking_no_self_supersede
        CHECK (supersedes_clocking_id IS DISTINCT FROM clocking_id)
);

CREATE UNIQUE INDEX ux_clocking_idempotency_key
    ON clocking_record (idempotency_key) WHERE idempotency_key IS NOT NULL;
CREATE UNIQUE INDEX ux_clocking_supersedes
    ON clocking_record (supersedes_clocking_id) WHERE supersedes_clocking_id IS NOT NULL;
CREATE UNIQUE INDEX ux_clocking_root
    ON clocking_record (employee_account, calendar_date, kind)
    WHERE supersedes_clocking_id IS NULL;
CREATE INDEX ix_clocking_employee_date
    ON clocking_record (employee_account, calendar_date)
    INCLUDE (kind, pressed_at_utc, is_correction, supersedes_clocking_id);
CREATE INDEX ix_clocking_calendar_date
    ON clocking_record (calendar_date)
    INCLUDE (employee_account, kind, pressed_at_utc, is_correction, supersedes_clocking_id);

CREATE TABLE audit_record (
    audit_record_id       bigint      GENERATED ALWAYS AS IDENTITY,
    event                 text        NOT NULL,
    actor_account         text        NOT NULL,
    occurred_at_utc       timestamptz NOT NULL,
    previous_value        text        NULL,
    reason                text        NULL,
    subject_news_item_id  bigint      NULL,
    subject_ad_user_id    text        NULL,
    subject_calendar_date date        NULL,
    CONSTRAINT audit_record_pk PRIMARY KEY (audit_record_id),
    CONSTRAINT fk_audit_news_item FOREIGN KEY (subject_news_item_id)
        REFERENCES news_item (news_item_id) ON DELETE RESTRICT ON UPDATE RESTRICT,
    CONSTRAINT ck_audit_event CHECK (event IN
        ('NewsPublished', 'NewsEdited', 'NewsUnpublished', 'CategoryChanged', 'ClockingCorrected')),
    CONSTRAINT ck_audit_subject CHECK (
           (event IN ('NewsPublished', 'NewsEdited', 'NewsUnpublished')
              AND subject_news_item_id IS NOT NULL
              AND subject_ad_user_id IS NULL AND subject_calendar_date IS NULL)
        OR (event = 'CategoryChanged'
              AND subject_ad_user_id IS NOT NULL
              AND subject_news_item_id IS NULL AND subject_calendar_date IS NULL)
        OR (event = 'ClockingCorrected'
              AND subject_ad_user_id IS NOT NULL AND subject_calendar_date IS NOT NULL
              AND subject_news_item_id IS NULL)),
    CONSTRAINT ck_audit_clocking_carries_value_and_reason CHECK (
        (event = 'ClockingCorrected' AND previous_value IS NOT NULL AND reason IS NOT NULL)
     OR (event <> 'ClockingCorrected' AND previous_value IS NULL AND reason IS NULL))
);

CREATE TABLE schema_migration (
    version        text PRIMARY KEY,
    applied_at_utc timestamptz NOT NULL DEFAULT now()
);

-- The day rule and the supersession rule hold for every write path (CON-001, SS-04, SS-12).
CREATE FUNCTION clocking_record_guard() RETURNS trigger LANGUAGE plpgsql AS $$
DECLARE
    target clocking_record;
BEGIN
    IF NEW.calendar_date <> (NEW.pressed_at_utc AT TIME ZONE 'Europe/Madrid')::date THEN
        RAISE EXCEPTION 'calendar_date % is not the Europe/Madrid date of %',
            NEW.calendar_date, NEW.pressed_at_utc USING ERRCODE = '23514';
    END IF;

    IF NEW.supersedes_clocking_id IS NOT NULL THEN
        SELECT * INTO target FROM clocking_record WHERE clocking_id = NEW.supersedes_clocking_id;
        IF target.clocking_id IS NULL THEN
            RAISE EXCEPTION 'superseded clocking % does not exist', NEW.supersedes_clocking_id
                USING ERRCODE = '23503';
        END IF;
        IF target.employee_account <> NEW.employee_account
           OR target.calendar_date <> NEW.calendar_date
           OR target.kind <> NEW.kind THEN
            RAISE EXCEPTION 'a correction must supersede a row of the same employee, date and kind'
                USING ERRCODE = '23514';
        END IF;
    END IF;

    IF NOT NEW.is_correction AND NEW.kind = 'ClockOut' THEN
        IF NOT EXISTS (SELECT 1 FROM clocking_record c
                        WHERE c.employee_account = NEW.employee_account
                          AND c.calendar_date    = NEW.calendar_date
                          AND c.kind             = 'ClockIn') THEN
            RAISE EXCEPTION 'a ClockOut requires a ClockIn on the same calendar date (CON-001)'
                USING ERRCODE = '23514';
        END IF;
    END IF;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_clocking_record_guard
    BEFORE INSERT ON clocking_record
    FOR EACH ROW EXECUTE FUNCTION clocking_record_guard();

-- The at-most-one-featured rule holds for every write path (CON-003, SS-06).
CREATE FUNCTION news_item_featured_clear() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF NEW.is_featured AND NOT NEW.is_published THEN
        RAISE EXCEPTION 'an unpublished news item cannot be featured (CON-003)' USING ERRCODE = '23514';
    END IF;

    IF NEW.is_featured AND (TG_OP = 'INSERT' OR NOT OLD.is_featured) THEN
        UPDATE news_item SET is_featured = false
         WHERE is_featured AND news_item_id <> NEW.news_item_id;
    END IF;

    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_news_item_featured_clear
    BEFORE INSERT OR UPDATE ON news_item
    FOR EACH ROW EXECUTE FUNCTION news_item_featured_clear();

INSERT INTO schema_migration (version) VALUES ('0001_baseline');

-- Least privilege: the application role cannot do what the constraints forbid (CON-002, CON-004, NFR-003).
-- CON-017: the role exists before the GRANTs. Its login credential comes from configuration —
-- Infrastructure at deployment, the CI runner on the ephemeral PostgreSQL 18 (Issue #8, CON-015) —
-- and is never written in this file. Creating the role is idempotent so a re-run is a no-op.
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'portal_app') THEN
        CREATE ROLE portal_app LOGIN;
    END IF;
END
$$;
GRANT SELECT, INSERT                 ON clocking_record       TO portal_app;
GRANT SELECT, INSERT, UPDATE         ON news_item            TO portal_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON worker_category_link TO portal_app;
GRANT SELECT, INSERT                 ON audit_record         TO portal_app;

COMMIT;
```

```sql
-- 0001_baseline_down.sql — rollback of the baseline. Drops in reverse dependency order.
BEGIN;
DROP TRIGGER IF EXISTS trg_news_item_featured_clear ON news_item;
DROP FUNCTION IF EXISTS news_item_featured_clear();
DROP TRIGGER IF EXISTS trg_clocking_record_guard ON clocking_record;
DROP FUNCTION IF EXISTS clocking_record_guard();
DROP TABLE IF EXISTS audit_record;
DROP TABLE IF EXISTS clocking_record;
DROP TABLE IF EXISTS news_item;
DROP TABLE IF EXISTS worker_category_link;
DROP TABLE IF EXISTS schema_migration;
COMMIT;
```

The rollback is a whole-store teardown only: it is the inverse of a baseline applied to an empty store before go-live (CON-018). Once clockings exist, a schema change is a new numbered forward migration — data is never dropped to undo a design mistake.

### Performance baseline — the store access paths

Row-count basis: 200 employees (STK-004) × 2 clockings × ~250 working days ≈ 100,000 `clocking_record` rows per year; `news_item` in the tens per year; `worker_category_link` at most 200 rows; `audit_record` a few tens per year.

| Access path | Rows the plan touches | Expected plan | Requirement |
|---|---|---|---|
| Clocking press — `FindByIdempotencyKeyAsync` then `InsertAsync` | 1 | index probe on `ux_clocking_idempotency_key`, then one INSERT | NFR-001 clocking under 1 s — one probe and one insert in the store |
| `TodayStatusAsync` — `FindEffectiveAsync` per kind | ≤ 2 | two probes on `ix_clocking_employee_date` for the account + date prefix, each with a `NOT EXISTS` anti-join served by `ux_clocking_supersedes`; covering, so no heap fetch | NFR-001 page load under 3 s |
| `CurrentMonthHistoryAsync` | ~40 rows | Index Scan on `ix_clocking_employee_date` over the account, `calendar_date` range, no heap fetch — the INCLUDE columns cover the projection | NFR-001 |
| `MonthOverviewAsync` / `FindByMadridMonthAsync` | ~8,800 rows a month (200 × 22 × 2) | Index Scan on `ix_clocking_calendar_date` over the month's `calendar_date` range | UC-010, UC-009 |
| `ListPublishedAsync()` | tens of rows | Index Scan on `ix_news_item_published`, already in output order — no sort node | NFR-001 |
| `ListPublishedAsync(category)` | tens of rows | Index Scan on `ix_news_item_published_category` | UC-002 filter |
| `FindFeaturedAsync()` | 0..1 | unique index probe on `ux_news_item_featured` | CON-003 |
| `ICategoryRepository.ReadAsync` | ≤ 200 | index scan on `worker_category_link_pk` with `= ANY($1)` | NFR-001, AC-003 |

The integrity backstops fire on write, not on read: `ux_clocking_root` (CON-001) and `ux_clocking_supersedes` (SS-12) are probed by the INSERT itself, and a violation is translated to the domain answer the caller sees. No read path depends on either as its driving index.

No partitioning, no non-default table space and no storage-parameter tuning is designed: at ~100,000 rows a year the largest family stays one table well inside one index level, and CON-002 forbids the DELETE that partitioning would be sized for. Default `fillfactor` and default autovacuum stand.

### Data model traceability — TBL-NNN

| Table | Persists | Link type |
|---|---|---|
| TBL-001 clocking_record | CLS-013 ClockingRecord | Specifies |
| TBL-002 news_item | CLS-018 NewsItem | Specifies |
| TBL-003 worker_category_link | CLS-022 WorkerCategoryLink | Specifies |
| TBL-004 audit_record | CLS-025 AuditRecord | Specifies |

### Feed-back to the Designer — AuditRecord attribution columns

NFR-003 requires traceability of who published, edited and unpublished each news item and who changed a worker's category — the audit row must name its subject.

TBL-004 carries three nullable subject columns constrained by `ck_audit_subject`: `subject_news_item_id` (the three news events), `subject_ad_user_id` (CategoryChanged, ClockingCorrected), `subject_calendar_date` (ClockingCorrected only). `CLS-025 AuditRecord` and the `AuditEntry` command carry the matching attributes — `SubjectNewsItemId : long?`, `SubjectAdUserId : string?`, `SubjectCalendarDate : DateOnly?` — and `INT-008 AppendAsync` requires them per event, refusing an entry whose subject does not match its event.

The persistence content (persisted-classes inventory, record-family table, physical schema, index strategy, O/R mapping, migration and TBL traceability) lives in this section, under Design Packages and Classes, as the Design Overview section map states.

### Construction design classes — API-001 the clocking press endpoint

The clocking press is the one write the browser itself makes, so it does not travel from CLS-011 directly to INT-001: a page-level script cannot call an interface. The path is CLS-011 → `POST /api/clocking/press` (API-001) → `ClockingPressHandler` → INT-001 `RecordPressAsync` → CLS-013. API-001 and the handler are the design of that path; the handler and `ClockingDay` carry no CLS label, as the model's value objects and helpers do not — they are part of the contract of the class that declares them.

```plantuml
@startuml
title Design classes — COMP-002 Clocking Service, COMP-003 HR Clocking Operations, COMP-004 Clocking Report Export

skinparam classAttributeIconSize 0

package "COMP-002 Clocking Service" {
  interface "IClocking\nINT-001" as ICLK {
    + TodayStatusAsync(account : string) : Task<ClockingStatus>
    + RecordPressAsync(account : string, kind : ClockingKind, pressedAtUtc : DateTimeOffset, idempotencyKey : Guid) : Task<RecordedClocking>
    + CurrentMonthHistoryAsync(account : string, year : int, month : int) : Task<IReadOnlyList<ClockingRecord>>
  }

  interface "API-001 POST /api/clocking/press\nCOMP-002" as API1 {
    + request body: kind, pressedAtUtc, idempotencyKey
    + 200: recordedAtUtc, calendarDate, wasDuplicate
    + 400: error — body malformed
    + 409: error — CON-001 day rule violated
  }

  class "ClockingPressHandler\nsupporting class — no CLS label" as HANDLER <<control>> {
    - _clocking : IClocking
    - _authorisation : IAuthorisation
    + HandleAsync(principal : ClaimsPrincipal, request : ClockingPressRequest) : Task<ClockingPressOutcome>
    + TryParseRequest(json : string, out request, out error) : bool
  }

  class "CLS-012 ClockingService" as ClockingService <<service>> {
    - _store : IClockingRepository
    - _time : TimeProvider
    + TodayStatusAsync(account : string) : Task<ClockingStatus>
    + RecordPressAsync(account : string, kind : ClockingKind, pressedAtUtc : DateTimeOffset, idempotencyKey : Guid) : Task<RecordedClocking>
    + CurrentMonthHistoryAsync(account : string, year : int, month : int) : Task<IReadOnlyList<ClockingRecord>>
  }

  class "CLS-013 ClockingRecord" as ClockingRecord <<entity>> {
    + Id : long
    + EmployeeAccount : string
    + CalendarDate : DateOnly
    + Kind : ClockingKind
    + PressedAtUtc : DateTimeOffset
    + IdempotencyKey : Guid?
    + IsCorrection : bool
    + SupersedesClockingId : long?
    + IsEffective() : bool
  }

  enum "ClockingKind" as CK {
    ClockIn
    ClockOut
  }

  class "ClockingStatus" as ClockingStatus <<value>> {
    + CalendarDate : DateOnly
    + ClockInAtUtc : DateTimeOffset?
    + ClockOutAtUtc : DateTimeOffset?
    + IsComplete : bool
  }

  class "RecordedClocking" as RecordedClocking <<value>> {
    + Id : long
    + PressedAtUtc : DateTimeOffset
    + CalendarDate : DateOnly
    + WasDuplicate : bool
  }
}

package "COMP-003 HR Clocking Operations" {
  interface "IHRClocking\nINT-002" as IHR {
    + MonthOverviewAsync(year : int, month : int) : Task<IReadOnlyList<ClockingOverviewRow>>
    + CorrectAsync(command : ClockingCorrection) : Task<CorrectionResult>
    + InsertAsync(command : ClockingCorrection) : Task<CorrectionResult>
  }

  class "CLS-014 HrClockingService" as HrClockingService <<service>> {
    - _store : IPortalStore
    - _audit : IAuditTrail
    + MonthOverviewAsync(year : int, month : int) : Task<IReadOnlyList<ClockingOverviewRow>>
    + CorrectAsync(command : ClockingCorrection) : Task<CorrectionResult>
    + InsertAsync(command : ClockingCorrection) : Task<CorrectionResult>
    - ValidateDay(command : ClockingCorrection, effective : ClockingRecord?) : ValidationResult
  }

  class "ClockingCorrection" as ClockingCorrection <<command>> {
    + EmployeeAccount : string
    + CalendarDate : DateOnly
    + Kind : ClockingKind
    + TimeLocal : TimeOnly
    + Reason : string
  }

  class "ClockingOverviewRow" as ClockingOverviewRow <<value>> {
    + EmployeeAccount : string
    + CalendarDate : DateOnly
    + ClockInLocal : TimeOnly?
    + ClockOutLocal : TimeOnly?
    + IsComplete : bool
    + IsCorrected : bool
  }

  class "CorrectionResult" as CorrectionResult <<value>> {
    + Succeeded : bool
    + Refusal : string?
    + ClockingId : long?
  }
}

package "COMP-004 Clocking Report Export" {
  interface "IClockingExport\nINT-003" as IEXP {
    + ExportMonthAsync(year : int, month : int) : Task<ExportResult>
  }

  class "CLS-015 ClockingReportExporter" as ClockingReportExporter <<service>> {
    - _store : IPortalStore
    - _categories : ICategoryRegistry
    - _directory : IADDirectoryRead
    + ExportMonthAsync(year : int, month : int) : Task<ExportResult>
    - GroupByEmployeeDay(clockings : IReadOnlyList<ClockingRecord>) : IReadOnlyList<EmployeeDay>
    - ResolveNames(accounts : IReadOnlySet<string>) : Task<IReadOnlyDictionary<string, AdUserRecord>>
  }

  class "CLS-016 ExportRow" as ExportRow <<value>> {
    + EmployeeId : string
    + FullName : string
    + WorkerCategory : string?
    + Date : DateOnly
    + ClockIn : TimeOnly?
    + ClockOut : TimeOnly?
    + HoursWorked : decimal?
    + Corrected : bool
    + ToCsvLine() : string
  }

  class "ExportResult" as ExportResult <<value>> {
    + FileName : string
    + RowCount : int
    + Csv : Stream
  }
}

API1 --> HANDLER : the mapped request
HANDLER --> ICLK : INT-001 RecordPressAsync
ICLK <|.. ClockingService
ClockingService --> ClockingRecord : reads, appends
ClockingService ..> ClockingStatus : returns
ClockingService ..> RecordedClocking : returns
ClockingService ..> CK

IHR <|.. HrClockingService
HrClockingService --> ClockingRecord : appends a superseding row
HrClockingService --> IAuditTrail : append in the same transaction
HrClockingService ..> ClockingCorrection : takes
HrClockingService ..> ClockingOverviewRow : returns
HrClockingService ..> CorrectionResult : returns

IEXP <|.. ClockingReportExporter
ClockingReportExporter ..> ExportRow : builds
ClockingReportExporter ..> ExportResult : returns
ClockingReportExporter --> ICategoryRegistry : reads category by AD user id
ClockingReportExporter --> IADDirectoryRead : reads FullName

note bottom of ClockingService
  NFR-001: RecordPressAsync is one insert and no external call.
  SS-03: it never calls IAuditTrail — the stored row already carries
  who (EmployeeAccount) and when (PressedAtUtc).
  AC-005: a repeated IdempotencyKey returns the stored row with
  WasDuplicate = true and writes nothing.
end note
note bottom of HANDLER
  The one HTTP entry the portal takes a browser write on (CON-012).
  The account comes from the session through INT-007 — never from the
  request body (CON-009). The module file of COMP-002 maps API-001 and
  the host file adds one call line (SAD — Composition root).
end note
note bottom of HrClockingService
  SS-12: a correction appends a new row with IsCorrection = true and
  SupersedesClockingId = the effective row; the original row is never
  updated and never deleted. The correction and its audit row share
  one transaction through IPortalStore.
end note
note bottom of ExportRow
  FR-009 / SS-07: the eight columns in the declared order. ClockOut and
  HoursWorked stay null (empty in the CSV) where no clock-out exists.
  ToCsvLine formats with InvariantCulture.
end note
@enduml
```

### Construction design classes — ClockingDay, the one home of the Europe/Madrid day rule

A stored `CalendarDate` is resolved once, at accept time, in Europe/Madrid (SS-04). Four classes need the same resolution; a single helper holds it so no class re-implements the time-zone rule and no two of them can disagree.

```plantuml
@startuml
title Design classes — ClockingDay: the one home of the Europe/Madrid day rule and the month window (CON-001, CON-008, SS-04)

skinparam classAttributeIconSize 0

class "ClockingDay\nsupporting class — no CLS label" as DAY <<static helper>> {
  + ResolveCalendarDate(pressedAtUtc : DateTimeOffset) : DateOnly
  + ResolveMadrid(instant : DateTimeOffset) : DateTimeOffset
  + ToMadrid(pressedAtUtc : DateTimeOffset) : TimeOnly
  + MonthWindow(year : int, month : int) : (From : DateOnly, To : DateOnly)
}

class "CLS-012 ClockingService" as SVC
class "CLS-014 HrClockingService" as HROPS
class "CLS-015 ClockingReportExporter" as EXP
class "CLS-002 ClockingView" as VIEW
class "CLS-007 ClockingReportPage" as PAGE

SVC ..> DAY : ResolveCalendarDate — the CalendarDate it stores
VIEW ..> DAY : ResolveCalendarDate — today for the button and the history
HROPS ..> DAY : MonthWindow — the month the overview reads
EXP ..> DAY : ToMadrid — the HH:mm the CSV writes
PAGE ..> DAY : ResolveCalendarDate — the month the page opens on

note right of DAY
  CON-008: every instant is stored in UTC and resolved to a day in
  Europe/Madrid. MonthWindow is the Madrid month: 00:00 on the first
  day to 23:59:59 on the last (SS-07).
  CON-001: a calendar date is never a query expression — it is resolved
  here once at accept time and stored (SS-04).
  One home for the rule: no class re-implements it.
end note
@enduml
```

### Construction design classes — composition root and testability seams

Each component registers itself and maps its own routes through one module file under `src/Portal.Web/Composition/`; the host file adds one call line per module and reads no request (Software Architecture Document — Implementation View, Composition root). Every seam a test substitutes is an interface the component already exposes — no seam crosses a subsystem boundary.

```plantuml
@startuml
title Portal — composition root and testability seams: the modules of the C-1 slice and the interface each seam substitutes

skinparam componentStyle rectangle

package "src/Portal.Web/Composition — one module file per component" {
  class "ClockingModule.cs\nAddClockingModule · MapClockingEndpoints" as M_CLK <<module>>
  class "DirectoryModule.cs\nAddDirectoryModule" as M_DIR <<module>>
  class "ExportModule.cs\nAddExportModule" as M_EXP <<module>>
  class "IdentityModule.cs\nAddIdentityModule" as M_IDN <<module>>
}

class "src/Portal.Web/Program.cs\none call line per module — no route, no request body" as PROG <<host>>

PROG --> M_IDN : AddIdentityModule
PROG --> M_CLK : AddClockingModule
PROG --> M_CLK : MapClockingEndpoints
PROG --> M_DIR : AddDirectoryModule
PROG --> M_EXP : AddExportModule

note right of PROG
  TryAddSingleton makes the store options and the clocking repository one
  instance across the modules that need them, so no module rewrites
  another module's registration.
end note
note bottom of M_CLK
  API-001 POST /api/clocking/press is mapped here, in the module of the
  component that owns it — the host file maps no route and imports no
  area's namespace.
end note

package "Testability entry points — the interface each seam substitutes" {
  interface "IClocking — INT-001" as T1
  interface "IAuthorisation — INT-007" as T2
  interface "IClockingRepository" as T3
  interface "IADDirectoryRead — INT-009" as T4
  interface "ICategoryRegistry — INT-006" as T5
  interface "IClockingExport — INT-003" as T6
  interface "TimeProvider — the clock seam of INT-001 and the clocking page" as T7
}

M_CLK --> T1 : CLS-012 ClockingService
M_CLK --> T3 : NpgsqlClockingRepository
M_CLK --> T7 : TimeProvider.System
M_IDN --> T2 : CLS-023 PortalAuthorizer
M_DIR --> T4 : CLS-026 LdapDirectoryGateway
M_DIR --> T5 : CLS-021 WorkerCategoryService
M_EXP --> T6 : CLS-015 ClockingReportExporter

note bottom of T7
  Observable state a test reads without a private accessor:
  ClockingStatus.CalendarDate and IsComplete (INT-001 TodayStatusAsync);
  RecordedClocking.WasDuplicate (the AC-005 duplicate answer);
  ClockingPressOutcome.Accepted and Refusal (the 400 and 409 answers);
  ExportResult.RowCount and Csv (the eight-column contract);
  DirectoryEntry fields left null where AD returned nothing (R001).
  The clock seam makes the Madrid-midnight boundary a driven case, not a
  wait: the same instant on two sides of midnight resolves two dates.
end note
@enduml
```

## Interface Contracts
Eleven interfaces, one per component boundary the Software Architecture Document defines. INT-001..INT-010 are the class-diagram interfaces above; INT-011 is the publication boundary of COMP-012.

| Interface | Offered by | Design class implementing it |
|---|---|---|
| INT-001 IClocking | COMP-002 | CLS-012 ClockingService |
| INT-002 IHRClocking | COMP-003 | CLS-014 HrClockingService |
| INT-003 IClockingExport | COMP-004 | CLS-015 ClockingReportExporter |
| INT-004 INews | COMP-005 | CLS-017 NewsService |
| INT-005 IDirectorySearch | COMP-006 | CLS-019 DirectorySearchService |
| INT-006 ICategoryRegistry | COMP-007 | CLS-021 WorkerCategoryService |
| INT-007 IAuthorisation | COMP-008 | CLS-023 PortalAuthorizer |
| INT-008 IAuditTrail | COMP-009 | CLS-024 AuditTrailWriter |
| INT-009 IADDirectoryRead | COMP-010 | CLS-026 LdapDirectoryGateway |
| INT-010 IPortalStore | COMP-011 | CLS-027 PortalStore |
| INT-011 PortalEndpoint | COMP-012 | the ASP.NET Core host and its one internal HTTPS endpoint |

### INT-001 IClocking — COMP-002

| Operation | Precondition | Postcondition |
|---|---|---|
| `TodayStatusAsync(account : string) : Task<ClockingStatus>` | the caller is authenticated (SS-01); `account` is the sAMAccountName from the session | returns the effective clock-in and clock-out of the Madrid calendar date of now for that account; `IsComplete` is true only when both exist |
| `RecordPressAsync(account : string, kind : ClockingKind, pressedAtUtc : DateTimeOffset, idempotencyKey : Guid) : Task<RecordedClocking>` | `idempotencyKey` is a non-empty GUID generated at the press; `pressedAtUtc` is the client timestamp; the caller is authenticated | exactly one clocking row exists for that key; a repeated key returns the row it produced with `WasDuplicate = true` and writes nothing (AC-005); `CalendarDate` is the Madrid date of `pressedAtUtc`; no audit row is written (SS-03); a Clock Out with no effective clock-in on that date is refused (CON-001) |
| `CurrentMonthHistoryAsync(account : string, year : int, month : int) : Task<IReadOnlyList<ClockingRecord>>` | the caller is authenticated; `account` is the caller's own account | returns only the caller's own clockings of the month, effective rows and corrections; no other employee's row is reachable through this operation |

### INT-002 IHRClocking — COMP-003

| Operation | Precondition | Postcondition |
|---|---|---|
| `MonthOverviewAsync(year : int, month : int) : Task<IReadOnlyList<ClockingOverviewRow>>` | `RequireHrAsync` succeeded (INT-007) | one row per employee per Madrid calendar date with at least one clocking inside the month; a day with no clocking produces no row; nothing in the store is written |
| `CorrectAsync(command : ClockingCorrection) : Task<CorrectionResult>` | HR level; `command.Reason` is non-empty; the times belong to `command.CalendarDate` in Europe/Madrid | a new clocking row is appended with `IsCorrection = true` and `SupersedesClockingId` = the effective row; the original row is unchanged; exactly one `ClockingCorrected` audit row is appended in the same transaction; the day then exports `Corrected = Y`; a refusal returns `Succeeded = false` and writes nothing |
| `InsertAsync(command : ClockingCorrection) : Task<CorrectionResult>` | HR level; `command.Reason` is non-empty; the date holds no effective row of that kind | as `CorrectAsync` with `SupersedesClockingId = null`; a day that had no clocking at all now has a row in the export |

### INT-003 IClockingExport — COMP-004

| Operation | Precondition | Postcondition |
|---|---|---|
| `ExportMonthAsync(year : int, month : int) : Task<ExportResult>` | HR level (INT-007); the month is identified | returns a CSV whose header is exactly `EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected`; one row per employee per Madrid calendar date with at least one clocking in the month window; `ClockOut` and `HoursWorked` empty where no clock-out exists; `WorkerCategory` empty where no link exists; `Corrected = Y` where a correction row exists for that employee and date; no store write; when AD is unreachable the call fails and no partial file is produced |

### INT-004 INews — COMP-005

| Operation | Precondition | Postcondition |
|---|---|---|
| `ListPublishedAsync(category : NewsCategory?) : Task<NewsList>` | the caller is authenticated | returns published items newest first, filtered by the category when given; `Featured` is the one featured item or null; an unpublished item is never returned (CON-004) |
| `PublishAsync(item : NewsDraft) : Task<NewsItem>` | HR level; `item.Category` is one of the four declared values; title and body are non-empty | the item is stored with `IsPublished = true`; when `item.Feature` is set, any previously featured item is cleared in the same transaction (CON-003); one `NewsPublished` audit row is appended in the same transaction (NFR-003) |
| `EditAsync(id : long, item : NewsDraft) : Task<NewsItem>` | HR level; the item exists and is published; `item.Category` is one of the four declared values | the item carries the edited values; the featured flag is applied under the same at-most-one rule; one `NewsEdited` audit row is appended in the same transaction; an unpublished item is refused (CON-004) |
| `UnpublishAsync(id : long) : Task<NewsItem>` | HR level; the item exists and is published | `IsPublished = false`; when it was featured, `IsFeatured = false` and no other item is promoted; the row and its audit records remain; one `NewsUnpublished` audit row is appended in the same transaction |
| `SetFeaturedAsync(id : long, featured : bool) : Task<NewsItem>` | HR level; the item exists and is published | `IsFeatured` equals `featured`; when set, any other featured item is cleared in the same transaction; when cleared, no replacement is chosen; at most one item is featured afterwards (CON-003) |

### INT-005 IDirectorySearch — COMP-006

| Operation | Precondition | Postcondition |
|---|---|---|
| `SearchAsync(criteria : DirectoryCriteria) : Task<IReadOnlyList<DirectoryEntry>>` | the caller is authenticated (SS-01); AD is reachable over LDAP | returns the matching entries with the six AD-owned fields plus the category; an absent attribute is null — no default (R001); when a category filter is given, entries with no category are excluded (CON-005); nothing is written and nothing is cached (CON-006, AC-005) |

| Refusal this operation raises | When | Answered inline by |
|---|---|---|
| `DirectoryReadUnavailableException` | the LDAP bind or read fails, or the directory is unreachable (raised through INT-009 `ReadEmployeesAsync`) | CLS-004 DirectoryView renders the no-connection state — nothing cached, no partial entry list, no retry loop (AC-005) |
| `UnauthenticatedCallerException` (SS-01) | raised by INT-007 before this operation is called — the session carries no AD account claim | CLS-004 renders the session-expired state; `SearchAsync` is never reached |

`SearchAsync` writes nothing, so neither refusal leaves a partial result behind. A refusal is not a cacheable answer: the next search re-reads the directory.

### INT-006 ICategoryRegistry — COMP-007

| Operation | Precondition | Postcondition |
|---|---|---|
| `ReadAsync(adUserIds : IReadOnlySet<string>) : Task<IReadOnlyDictionary<string, WorkerCategory>>` | the caller is authenticated | returns the category link per AD user id; an id with no link is absent from the map, never defaulted |
| `AssignAsync(adUserId : string, category : WorkerCategory) : Task<CategoryResult>` | HR level; `category` is one of the four declared values | the two-column link holds that category; one `CategoryChanged` audit row is appended in the same transaction; nothing is written to AD (CON-006) |
| `ClearAsync(adUserId : string) : Task<CategoryResult>` | HR level; a link may exist | the link is removed; the employee still appears in the directory and the export with a blank category; one `CategoryChanged` audit row is appended in the same transaction |

### INT-007 IAuthorisation — COMP-008

| Operation | Precondition | Postcondition |
|---|---|---|
| `ResolveCallerAsync(principal : ClaimsPrincipal) : Task<Caller>` | the request carries an authenticated OIDC session established against the existing Keycloak (NFR-004) | returns the caller's sAMAccountName and AD-group level; the worker category is never read (NFR-005) |
| `RequireHrAsync(principal : ClaimsPrincipal) : Task<Caller>` | as above | returns the caller when the session's AD group claim grants the HR level; otherwise the call fails and the operation behind it does not run (SS-02) |

### INT-008 IAuditTrail — COMP-009

| Operation | Precondition | Postcondition |
|---|---|---|
| `AppendAsync(entry : AuditEntry, tx : IDbTransaction) : Task` | `tx` is the open transaction of the audited change; `entry.ActorAccount` is the caller's sAMAccountName; `entry` carries the subject attributes of its event and no others — `SubjectNewsItemId` for `NewsPublished`, `NewsEdited` and `NewsUnpublished`; `SubjectAdUserId` for `CategoryChanged`; `SubjectAdUserId` and `SubjectCalendarDate` for `ClockingCorrected`; `PreviousValue` and `Reason` are populated for `ClockingCorrected` and null for the four other events | one append-only audit row is inserted inside `tx`, naming its subject — the news item, the worker, or the worker and the calendar date the event happened to (NFR-003); a call whose subject attributes do not match its event is refused and writes nothing; no update or delete operation exists; the call fails when the insert fails — the audited change does not commit |

The subject rule above is the same rule TBL-004 holds in the store as `ck_audit_subject` and `ck_audit_clocking_carries_value_and_reason`; `CLS-024 AuditTrailWriter.ValidateSubject` checks it before the insert so a mis-built entry is refused at the boundary rather than at the constraint.

### INT-009 IADDirectoryRead — COMP-010

| Operation | Precondition | Postcondition |
|---|---|---|
| `ReadEmployeesAsync(query : AdSearchQuery) : Task<IReadOnlyList<AdUserRecord>>` | LDAP settings are bound from configuration (CON-017) | returns the six AD-owned fields per matching entry; an absent attribute is null; the portal writes nothing to AD (CON-006) |

The gateway reads the six AD-owned employee fields and nothing else. Group membership is not an operation of this interface: the HR level is resolved from the AD group claim of the authenticated session by `INT-007 ResolveCallerAsync` / `RequireHrAsync` (NFR-005, SS-02, CLS-023), so no LDAP group read exists and no realization calls one (SEQ-002, SEQ-003).

**Conflict recorded — the Software Architecture Document, the Software Architect's to resolve.** The SAD Logical View's Components table (COMP-010 row) and Interfaces table (ADDirectoryRead row) describe the gateway as reading "the six AD-owned fields and group membership over LDAP". NFR-005, the SAD's own SS-01/SS-02 resolution and ADR-006 put the HR level on the session's AD group claim, and this interface carries no group-membership operation. The two SAD rows are corrected in the SAD; the contract above stands.

### INT-010 IPortalStore — COMP-011

| Operation | Precondition | Postcondition |
|---|---|---|
| `BeginTransactionAsync() : Task<IDbTransaction>` | a connection to the PostgreSQL 18 instance is available (CON-013) | an open transaction that the caller commits or rolls back; the clocking correction and its audit row, the news write and its audit row, and the category change and its audit row each run inside one such transaction |
| `Clockings` / `News` / `Categories` / `Audits` repositories | — | the four record families and nothing else: no employee table exists (CON-006); the store enforces the unique idempotency key, the unique supersession and the partial unique index on the featured flag (ADR-004) |

### INT-011 PortalEndpoint — COMP-012

| Contract | Precondition | Postcondition |
|---|---|---|
| HTTPS to the corporate browser, bound to the internal corporate network | the request originates inside the corporate network (NFR-007) | every request enters the one ASP.NET Core process through this endpoint; no second listener and no external binding exists; the OIDC redirect to the internal Keycloak and the LDAP read are intra-network calls (CON-014) |

### API-001 POST /api/clocking/press — COMP-002

The one HTTP endpoint the portal takes a browser write on: the clocking press of CLS-011 cannot call INT-001 in process (CON-012 — a page-level script, no SPA). It is not a component boundary — it is the HTTP entry of COMP-002, mapped by the component's own module file under `src/Portal.Web/Composition/` and handled by `ClockingPressHandler` before INT-001.

| Field | Rule |
|---|---|
| Request body | exactly `{ kind : "ClockIn" \| "ClockOut", pressedAtUtc : ISO 8601 instant, idempotencyKey : uuid }` — the three fields are read and no others; the employee account is never a field (CON-009) |
| `pressedAtUtc` | the instant the employee pressed the button, as the browser stamped it — the server accepts it and never substitutes its receipt time (AC-005) |
| `idempotencyKey` | a non-empty GUID generated at the press; the same key on a retry answers with the row the first press produced |
| 200 | `{ recordedAtUtc, calendarDate, wasDuplicate }` — the recorded time in UTC, the Madrid calendar date it belongs to, and whether this answer is a duplicate |
| 400 | `{ error }` — the body is malformed: an unknown kind, an unparseable instant, a missing or empty key, invalid JSON. Terminal: the script clears the pending press and retries nothing |
| 409 | `{ error }` — the day rule of CON-001 refuses the press: a second effective Clock In on that date, or a Clock Out with no effective Clock In. Terminal: the script clears the pending press and retries nothing |
| 401 | `{ error }` — the session carries no AD account claim, or it expired inside the 5-minute hold: INT-007 `ResolveCallerAsync` raises `UnauthenticatedCallerException` and `ClockingPressHandler.AnswerAsync` translates it into this answer with the session-ended reason. No row is written. Terminal: the script clears the pending press, stops every timer and shows the session-ended notice once |
| 403 | `{ error }` — HR-only control reached without the HR level. Terminal, as 401 |
| 5xx, or the network is unavailable | the answer class the script retries for up to five minutes with the same `pressedAtUtc` and the same `idempotencyKey` (AC-005, SS-12). A 401 is never one of them |
| authentication | the session established against the existing Keycloak (NFR-004); the caller is resolved by INT-007 `ResolveCallerAsync`, and the account written is that caller's sAMAccountName |
| audit | no audit row is written on this path (SS-03) — the stored row carries who and when |
| latency | under 1 second: one key lookup and one insert, no external call (NFR-001) |

`ClockingPressHandler.TryParseRequest` validates the body before any application call, so a malformed request never reaches INT-001. `ClockingPressHandler.HandleAsync` resolves the caller through INT-007 and calls INT-001 `RecordPressAsync`. The three refusals are translated in the handler's own `AnswerAsync`, each to the answer above: `ClockingRuleViolationException` from INT-001 → 409, `UnauthenticatedCallerException` from INT-007 → 401, `HrAuthorisationException` from INT-007 → 403. An untranslated refusal that reaches the transport as 5xx is a defect on the path that added it — the script reads 5xx as transient and would retry it for five minutes.

### Refusal contract — the typed refusals each operation raises and the inline state that answers them

An interface contract that states a refusal in prose alone leaves the Implementer to invent the type, and an exception left untranslated becomes an unhandled error at the screen. Five refusal types cross the component boundaries of the C-1 slice; each is raised by a named operation and answered inline by the entry that can reach it.

| Refusal | Raised by | Answered inline by | The state rendered |
|---|---|---|---|
| `UnauthenticatedCallerException` (SS-01) | INT-007 `ResolveCallerAsync`, `RequireHrAsync` | every page handler and API-001 | the session-expired state — re-authenticate, no data rendered, nothing written |
| `HrAuthorisationException` (SS-02) | INT-007 `RequireHrAsync` | CLS-003, CLS-004, CLS-005, CLS-006, CLS-007, CLS-008, and the HR-only controls of CLS-002 | refused server-side — nothing read, nothing stored, nothing audited |
| `ClockingRuleViolationException` (CON-001, CON-002) | INT-001 `RecordPressAsync`, INT-002 `CorrectAsync` / `InsertAsync` | API-001 (409) and CLS-008 | the clocking refusal on the clocking card — the pending press cleared, no retry; the correction form refusal — nothing stored |
| `DirectoryReadUnavailableException` (CON-006, AC-005) | INT-005 `SearchAsync`, INT-009 `ReadEmployeesAsync`, INT-003 `ExportMonthAsync` | CLS-004, CLS-007 | the no-connection state — nothing cached, no partial file |
| `DuplicateIdempotencyKeyException` (AC-005, R008) | INT-010 `InsertAsync` | caught inside CLS-012 — not surfaced to an entry | none: answered 200 with `WasDuplicate = true` from the stored row |

`DuplicateIdempotencyKeyException` is the one that is not a refusal — it is the store's last-line guard for two concurrent copies of one press, resolved to the stored row (AC-005: one action, one queue, one entity). Every other type is an answer the employee or HR sees, and each maps to exactly one inline state of the screen that raised the request.

```plantuml
@startuml
title Portal — the refusal contract: every typed refusal, the operation that raises it and the entry that answers it inline

skinparam classAttributeIconSize 0

package "Typed refusals — the four the C-1 slice declares" as REF {
  class "UnauthenticatedCallerException\n(SS-01)" as UNAUTH <<exception>> {
    + the request carries no authenticated session,\nor no AD account claim
  }
  class "HrAuthorisationException\n(SS-02)" as HRAUTH <<exception>> {
    + the authenticated caller is not in the HR AD group
  }
  class "ClockingRuleViolationException\n(CON-001, CON-002)" as RULE <<exception>> {
    + a clocking write refused by a declared rule —\na second pair that day, a pair across midnight,\nan HR-only correction without a reason
  }
  class "DirectoryReadUnavailableException\n(CON-006, AC-005)" as DIRDOWN <<exception>> {
    + the directory could not be read;\nnothing is cached, no partial file exists
  }
  class "DuplicateIdempotencyKeyException\n(AC-005, R008)" as DUPKEY <<exception>> {
    + the store refused a second row for a key it\nalready holds — the caller answers from the\nstored row, never a refusal to the employee
  }
}

package "The operation that raises it" as OPS {
  interface "INT-007 IAuthorisation\nResolveCallerAsync · RequireHrAsync" as I7
  interface "INT-001 IClocking\nRecordPressAsync" as I1
  interface "INT-002 IHRClocking\nCorrectAsync · InsertAsync" as I2
  interface "INT-005 IDirectorySearch\nSearchAsync" as I5
  interface "INT-009 IADDirectoryRead\nReadEmployeesAsync" as I9
  interface "INT-003 IClockingExport\nExportMonthAsync" as I3
}

package "The entry that answers it inline — the page handler or the endpoint branch" as ENTRY {
  class "CLS-002 ClockingView\n+ API-001 endpoint" as E2
  class "CLS-004 DirectoryView" as E4
  class "CLS-007 ClockingReportPage\n+ the export control of CLS-002" as E7
  class "CLS-008 CorrectionFormPage" as E8
  class "CLS-003 · CLS-005 · CLS-006\nnews views and form" as E3
}

I7 --> UNAUTH : raises
I7 --> HRAUTH : raises
I1 --> RULE : raises
I1 --> DUPKEY : store races two copies of\none press — resolved to the\nstored row, not a refusal
I2 --> RULE : raises
I2 --> HRAUTH : through INT-007
I5 --> DIRDOWN : raises, from INT-009
I9 --> DIRDOWN : raises
I3 --> DIRDOWN : raises, from INT-009

E2 --> UNAUTH : refused inline — the press is answered 401 and\nnot retried; no row written
E2 --> RULE : API-001 409 — the pending press is cleared,\nno retry, notice shown once
E2 --> HRAUTH : HR-only action on the clocking view\nrefused server-side
E4 --> DIRDOWN : the no-connection state —\nnothing cached (AC-005)
E7 --> DIRDOWN : the no-connection state —\nno partial file produced (UC-009 A7)
E7 --> HRAUTH : refused server-side —\nnothing read, nothing exported
E8 --> RULE : the refusal — nothing stored,\nnothing audited
E8 --> HRAUTH : refused server-side —\nno self-service path (CON-002)
E3 --> HRAUTH : refused server-side —\nnothing stored, nothing audited
E3 --> UNAUTH : session lost — re-authenticate (SS-01)

note bottom of DUPKEY
  The one exception that is NOT a refusal: it is caught inside
  CLS-012 and answered 200 with WasDuplicate = true — one action,
  one queue, one entity, nothing to reconcile (AC-005).
end note
note bottom of E7
  Every entry that can reach a refusal answers it inline:
  a page handler's branch and the POST endpoint's branch are
  one obligation, and an exception left untranslated is a
  finding on the pull request that adds it (Development Case —
  Construction process obligations).
end note
@enduml
```

### INT-009 query contract — AdSearchQuery and the attribute mapping rule

`ReadEmployeesAsync(query)` carries the whole criteria of one LDAP read. Each criterion is pushed into the LDAP filter so the directory — not the portal — does the matching (SS-09, NFR-001): the read never enumerates the directory and filters in memory.

| Criterion | Matches | Used by |
|---|---|---|
| `Name` | `displayName`, `cn` or `sAMAccountName`, substring | UC-007 search |
| `Department` | `department`, exact | UC-007 search |
| `Office` | `physicalDeliveryOfficeName`, exact | UC-007 search |
| `Accounts` | the `sAMAccountName` set given, as one OR of equality clauses | UC-009 FullName resolution |

An absent criterion contributes no clause; the filter always requires `objectCategory=person` and `objectClass=user`. Every assertion value is escaped per RFC 4515 before it enters the filter (`\`, `*`, `(`, `)`, NUL) — an LDAP filter is never assembled from raw input.

The attribute mapping rule (R001): an absent or blank `JobTitle`, `Department`, `Office`, `Email` or `Extension` maps to null and is never defaulted. `DisplayName` falls back to the `sAMAccountName` — the account is the identifier the row is already keyed by, not an invented value — so the CSV `FullName` column always states something the record can name. `AdUserId` is the `sAMAccountName` (CON-009). A directory failure raises `DirectoryReadUnavailableException`; nothing is cached (CON-006, AC-005).

```plantuml
@startuml
title INT-009 IADDirectoryRead — the query contract and the attribute mapping rule (CON-006, R001, SS-09)

skinparam classAttributeIconSize 0

package "The query — AdSearchQuery, the one parameter of ReadEmployeesAsync" as Q {
  class "AdSearchQuery" as QUERY <<value>> {
    + Name : string?
    + Department : string?
    + Office : string?
    + Accounts : IReadOnlyCollection<string>?
  }
}

class "CLS-026 LdapDirectoryGateway" as GATE <<adapter>> {
  + ReadEmployeesAsync(query : AdSearchQuery) : Task<IReadOnlyList<AdUserRecord>>
  + BuildFilter(query : AdSearchQuery) : string
  + EscapeAssertionValue(value : string) : string
  + MapUser(account, displayName, jobTitle, department, office, email, extension) : AdUserRecord
}

class "AdUserRecord" as REC <<value>> {
  + AdUserId : string
  + SamAccountName : string
  + DisplayName : string
  + JobTitle : string?
  + Department : string?
  + Office : string?
  + Email : string?
  + Extension : string?
}

QUERY --> GATE : the criteria of one read
GATE --> REC : one per directory entry
GATE ..> QUERY : BuildFilter pushes every criterion\ninto the LDAP filter — the directory\nmatches, never the portal (SS-09)

note right of QUERY
  Name — matches displayName, cn or sAMAccountName.
  Department — exact match.
  Office — exact match.
  Accounts — resolve a known set of accounts by sAMAccountName;
  used by the CSV export (UC-009) to resolve FullName for the
  employees of the month. Each criterion is optional; an empty
  query is a filter over every person entry.
end note

note right of GATE
  RFC 4515 assertion-value escaping: an LDAP filter is never assembled
  from raw input — backslash, asterisk, parenthesis, NUL are escaped (TC-051).
  Every attribute is requested read-only; nothing is written to AD (CON-006).
  A directory failure raises DirectoryReadUnavailableException.
end note

note bottom of REC
  R001 — the mapping rule, and its one deliberate fallback:
  an absent or blank jobTitle, department, office, email or extension
  stays null and is never defaulted.
  DisplayName falls back to the sAMAccountName — the account is the
  identifier the row is already keyed by, not an invented value — so the
  CSV FullName column always states something the record can name.
  AdUserId is the sAMAccountName (CON-009).
end note
@enduml
```

### API-001 answer handling — the pending press of CLS-011 ClockingPressScript

CLS-011 keeps exactly one pending press in `localStorage` and classifies every answer into one of two classes: terminal (clear the press, retry nothing) or transient (retry the same `pressedAtUtc` and the same `idempotencyKey`, up to 300 s).

```plantuml
@startuml
title API-001 — the clocking press script's answer handling: one pending press, one terminal answer (CLS-011, AC-005, SS-01, SS-12)

state "No pending press" as Idle
state "Pending press — held in localStorage\n(pressedAtUtc, idempotencyKey)" as Pending
state "Awaiting the API-001 answer" as Awaiting
state "Confirmed — recorded time shown in Europe/Madrid" as Confirmed
state "Refused — terminal" as Refused
state "Abandoned at 300 s" as Abandoned

[*] --> Idle
Idle --> Pending : press the button — pressedAtUtc = now(), idempotencyKey = uuid()
Pending --> Awaiting : POST /api/clocking/press { kind, pressedAtUtc, idempotencyKey }
Awaiting --> Confirmed : 200 — recordedAtUtc shown as Europe/Madrid time, clearPending()\n(wasDuplicate = true answers from the row the first press produced)
Awaiting --> Refused : 400 malformed · 409 CON-001 day rule · 401 SS-01 session ended · 403\n— clearPending(), retry nothing
Awaiting --> Awaiting : 5xx or the network unavailable — retry with the same\npressedAtUtc and the same idempotencyKey, up to 300 s
Awaiting --> Abandoned : 300 s elapsed — clearPending(),\nthe notice to report the clocking to HR
Confirmed --> Idle
Refused --> Idle : the session-ended notice — sign in again,\nthe clocking was not recorded
Abandoned --> Idle

note right of Refused
  Every 4xx answer is terminal: one message per answer, the pending press
  cleared, no timer left running. 401 is raised by INT-007 ResolveCallerAsync
  and translated at ClockingPressHandler.AnswerAsync (SS-01); a 5xx is never
  the answer to an unauthenticated session — that was the defect the
  translation removes.
end note
note bottom of Abandoned
  AC-005: the retry window is five minutes from the press. Beyond it the
  browser stops retrying and the employee reports the clocking to HR (SS-12).
  No audit row is written on this path (SS-03).
end note
@enduml
```

A held press belongs to the session that made it: the pending press is keyed by the employee account, and a different account signing in on the same browser inside the window neither sends it nor inherits it (TC-067). A client timestamp away from the server's clock is sent as stamped: the row's `pressed_at_utc` equals the sent instant and `calendar_date` is its Europe/Madrid date (TC-068, SS-04).

## Boundary Classes and Navigation Map
Eleven boundary classes CLS-001..CLS-011, one per screen or client-side control, all inside COMP-001 Portal Pages. The section carries five blocks: the boundary classes per screen with the interfaces each one may call; the navigation map — boundary classes as states, the interface operation on each transition, the guard that admits it; the state-to-boundary-class verification, with the sidebar entry-to-state resolution and the transitions the Elaboration E-2 design-level realizations fix; the reachability and guard rules the map depends on; and the UI Patterns every screen follows. The screen-level topology and the Salt wireframes are the Interaction storyboards block of the Use-Case Model's Use-Case Specifications section; the navigation map here binds every state of that topology to its boundary class and every transition to the operation behind it. The UI Designer opened the Design Class numbering with CLS-001..CLS-011; the Designer continues from CLS-012.

### Boundary classes per screen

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

interface "INT-001 IClocking\nCOMP-002" as ICLK
interface "INT-002 IHRClocking\nCOMP-003" as IHRC
interface "INT-003 IClockingExport\nCOMP-004" as IEXP
interface "INT-004 INews\nCOMP-005" as INEWS
interface "INT-005 IDirectorySearch\nCOMP-006" as IDIR
interface "INT-006 ICategoryRegistry\nCOMP-007" as ICAT

CLK --> ICLK : TodayStatusAsync; RecordPressAsync; CurrentMonthHistoryAsync
CLK --> IEXP : ExportMonthAsync — HR AD group only
CLK --> INEWS : ListPublishedAsync — featured banner on the landing view
CLK ..> SCRIPT : the one page-level script (CON-012)
SCRIPT --> ICLK : RecordPressAsync with the press time and the idempotency key

NEWS --> INEWS : ListPublishedAsync — list; category filter
DIR --> IDIR : SearchAsync — name, department or office
DIR --> ICAT : AssignAsync / ClearAsync — HR AD group only
NADM --> INEWS : ListPublishedAsync; UnpublishAsync; SetFeaturedAsync
NFORM --> INEWS : PublishAsync; EditAsync
REP --> IHRC : MonthOverviewAsync — one month, every employee
REP --> IEXP : ExportMonthAsync — the CSV download
REP ..> CORR : navigates to the correction form (no call on this screen)
CORR --> IHRC : CorrectAsync / InsertAsync with the reason
OFF ..> OFF : no call — nothing is cached (AC-005)
EXP ..> SignIn : re-authenticate (SS-01)

note right of SCRIPT
  The only client-side state in the portal. It holds a press in
  localStorage and retries for up to 5 minutes, sending the same
  client timestamp and idempotency key (AC-005, SS-08). It branches
  the answer by class: a 4xx answer — a rule refusal or an ended
  session — is permanent and clears the held press; only a failed
  fetch and a 5xx answer stay in the retry window. The held press
  belongs to the session that made it and is discarded at sign-in.
end note
note bottom of DIR
  One view for both roles. The category control renders only for
  the HR AD group (NFR-005, UC-008).
end note
note bottom of REP
  The ExportMonthAsync control is rendered on this page and on
  CLS-002's history card; both call INT-003 and enter no screen.
  The refusals are inline states of this page: the directory
  unreachable (UC-009 A7), and a month reference that is absent or
  is not a calendar month — month outside 1..12, or year not a
  four-digit year (UC-009 A8, UC-010 A6). No month is preselected
  and none is resolved from the UTC date, the Europe/Madrid date or
  any other instant: an absent month is refused, never defaulted,
  and INT-003 is not called (TC-057).
end note
note bottom of ICLK
  No boundary class reaches COMP-009 Audit Trail, COMP-010 AD
  Directory Gateway or COMP-011 Portal Data Store directly — the
  dependency rule of the SAD Logical View holds at the UI boundary.
  Every screen that writes goes through INT-004, INT-002 or INT-006,
  which append the audit row in the same transaction (NFR-003).
end note
@enduml
```

| Class | Screen | Serves | Calls |
|---|---|---|---|
| CLS-001 SignInPage | Sign-in | every use case (SS-01) | Keycloak OIDC redirect |
| CLS-002 ClockingView | Clocking view (Home) | UC-001; the featured banner of UC-002; the HR export entry of UC-009 and its inline refusal of an absent or malformed month (UC-009 A8) | INT-001 Clocking, INT-004 News, INT-003 ClockingExport |
| CLS-003 NewsView | News view | UC-002 | INT-004 News |
| CLS-004 DirectoryView | Directory view | UC-007; the category control of UC-008 | INT-005 DirectorySearch, INT-006 CategoryRegistry |
| CLS-005 NewsAdminView | News view — HR | UC-004, UC-005, UC-006 | INT-004 News |
| CLS-006 NewsFormPage | News form — HR | UC-003, UC-004, UC-006 | INT-004 News |
| CLS-007 ClockingReportPage | Clocking report — HR | UC-010, UC-009, and the inline refusals of UC-009 A7 / A8 and UC-010 A6 — the month reference is refused when it is absent from the request or is not a calendar month | INT-002 HRClocking, INT-003 ClockingExport |
| CLS-008 CorrectionFormPage | Correction form — HR | UC-011 | INT-002 HRClocking |
| CLS-009 NoConnectionView | No connection — News and Directory | UC-002 A3, UC-007 A2 | none — nothing is cached (AC-005) |
| CLS-010 SessionExpiredPage | Session expired | every use case (SS-01) | re-authenticate |
| CLS-011 ClockingPressScript | the clocking page's page-level script | UC-001 A2, UC-001 A4, UC-001 A5 | INT-001 Clocking — POST press, client timestamp, idempotency key |

Every screen that writes calls a control interface, never the store — `INT-004` for the news writes, `INT-006` for the category write, `INT-002` for the correction and insertion; each of them appends its audit row through `INT-008` in the same transaction (NFR-003). No boundary class reaches COMP-009, COMP-010 or COMP-011 directly.

### Navigation map

The navigation map of the Portal at design level: every state is a boundary class of COMP-001 Portal Pages, every transition names the interface operation the screen calls and the guard that admits it. The screen-level topology is in the Use-Case Model, Interaction storyboards; this map binds each state of that topology to its boundary class and each transition to the operation behind it. The held press has three exits that are not a retry: the expired window (ToHR), a rule refusal (Refused) and a session that ends with the hold open (Refused, SS-01) — the last two are the boundaries the CCB decision on Issue #35 puts under execution (TC-047, TC-067).

```plantuml
@startuml
title Portal — navigation map: boundary classes as states, the interface operation called on each transition, and the guards

[*] --> SignIn : request without an authenticated session (SS-01)

state "CLS-001 SignInPage\nKeycloak OIDC redirect — SS-01" as SignIn
state "CLS-002 ClockingView — Home\ntoday's clocking · featured banner · own history" as Home
state "CLS-002 ClockingView + CLS-011 ClockingPressScript\npress held in localStorage — retry up to 5 min" as Held
state "CLS-002 ClockingView\npress not recorded — report it to HR" as ToHR
state "CLS-002 ClockingView\npress refused — inline notice, no retry" as Refused
state "CLS-003 NewsView" as News
state "CLS-004 DirectoryView" as Dir
state "CLS-005 NewsAdminView" as NewsAdmin
state "CLS-006 NewsFormPage" as NewsForm
state "CLS-007 ClockingReportPage" as Report
state "CLS-008 CorrectionFormPage" as Corr
state "CLS-009 NoConnectionView\nentered from NewsView" as OffNews
state "CLS-009 NoConnectionView\nentered from DirectoryView" as OffDir
state "CLS-010 SessionExpiredPage" as Expired
state "Signed out — terminal" as Out

SignIn --> Home : session established — INT-007 ResolveCallerAsync\nEmployee level (NFR-005); a pending press left on this\nbrowser by a previous session is discarded, never delivered
SignIn --> SignIn : authentication refused (SS-01)

Home --> News : sidebar News — INT-004 ListPublishedAsync
Home --> Dir : sidebar Directory — INT-005 SearchAsync
Home --> NewsAdmin : sidebar Publish news — guard: HR AD group, INT-007 RequireHrAsync
Home --> Report : sidebar Clocking report — guard: HR AD group, INT-007 RequireHrAsync
Home --> Home : press the one button matching the status — INT-001 RecordPressAsync returns the time (NFR-001 under 1 s)
Home --> Refused : press answered 4xx — a rule refusal (CON-001: complete pair already exists, or no open pair) or the session's answer (SS-01)
Home --> Held : INT-001 RecordPressAsync not answered — network down or 5xx (AC-005)
Home --> Home : Export CSV — guard: HR AD group, INT-003 ExportMonthAsync returns the CSV
Home --> Home : Export CSV refused — directory unreachable, no file produced (UC-009 A7)
Home --> Home : Export CSV refused — month absent or not a calendar month, refused inline, no month preselected, nothing read (UC-009 A8)

Held --> Home : INT-001 RecordPressAsync answered within 5 min (WasDuplicate true or false — SS-08)
Held --> Held : retry — same client timestamp, same idempotency key (SS-08)
Held --> ToHR : 5 minutes elapsed with no answer (AC-005)
Held --> Refused : INT-001 RecordPressAsync answered 4xx — a rule refusal (CON-001) or the session's answer (SS-01); pending press cleared, no retry
ToHR --> Home : notice dismissed
ToHR --> Out : the employee reports the clocking to HR (SS-12)
Refused --> Home : rule refusal — notice dismissed; the view shows the status and its one button
Refused --> Expired : session answer — Sign in again (SS-01); the pending press was already cleared

News --> Home : sidebar Home
News --> Dir : sidebar Directory
News --> NewsAdmin : sidebar Publish news — guard: HR AD group
News --> Report : sidebar Clocking report — guard: HR AD group
News --> News : category filter applied or cleared — INT-004 ListPublishedAsync(category) (CON-021)
News --> OffNews : INT-004 fails — corporate network down (AC-005)
OffNews --> News : Try again — network returns
OffNews --> Expired : session lost (SS-01)

Dir --> Home : sidebar Home
Dir --> News : sidebar News
Dir --> NewsAdmin : sidebar Publish news — guard: HR AD group
Dir --> Report : sidebar Clocking report — guard: HR AD group
Dir --> Dir : search or category filter — INT-005 SearchAsync
Dir --> Dir : assign or clear a category — INT-006 AssignAsync / ClearAsync, guard: HR AD group
Dir --> OffDir : INT-005 fails, or the LDAP read fails (AC-005)
OffDir --> Dir : Try again — network returns
OffDir --> Expired : session lost (SS-01)

NewsAdmin --> Home : sidebar Home
NewsAdmin --> News : sidebar News
NewsAdmin --> Dir : sidebar Directory
NewsAdmin --> Report : sidebar Clocking report — guard: HR AD group
NewsAdmin --> NewsForm : Publish new item — guard: HR AD group
NewsAdmin --> NewsForm : Edit — guard: HR AD group; the item is published (CON-004)
NewsAdmin --> NewsAdmin : Unpublish — INT-004 UnpublishAsync, hidden and never deleted; audit row appended (CON-004, SS-03)
NewsAdmin --> NewsAdmin : Feature or Unfeature — INT-004 SetFeaturedAsync (CON-003); no audit row of its own (SS-03)

NewsForm --> NewsAdmin : saved — INT-004 PublishAsync / EditAsync answered, audit row appended (SS-03)
NewsForm --> NewsAdmin : Cancel — nothing written
NewsForm --> NewsForm : refused — required field missing or category outside the four values (CON-021)

Report --> Home : sidebar Home
Report --> News : sidebar News
Report --> Dir : sidebar Directory
Report --> NewsAdmin : sidebar Publish news — guard: HR AD group
Report --> Report : change the calendar month — INT-002 MonthOverviewAsync
Report --> Report : Export CSV — guard: HR AD group, INT-003 ExportMonthAsync returns the CSV
Report --> Report : Export CSV refused — directory unreachable, no file produced (UC-009 A7)
Report --> Report : month absent or not a calendar month — refused inline, no month preselected, nothing read, no file (UC-009 A8, UC-010 A6)
Report --> Corr : Correct or insert clocking — guard: HR AD group

Corr --> Report : saved — INT-002 CorrectAsync / InsertAsync answered; audit row appended with previous value and reason (SS-03); the day exports Corrected = Y (SS-07)
Corr --> Report : Cancel — nothing written
Corr --> Corr : refused — second pair that day, a time across midnight, an empty reason, or a correction with no original to supersede (CON-001, CON-002)

Home --> Expired : session lost (SS-01)
News --> Expired : session lost (SS-01)
Dir --> Expired : session lost (SS-01)
NewsAdmin --> Expired : session lost (SS-01)
NewsForm --> Expired : session lost (SS-01)
Report --> Expired : session lost (SS-01)
Corr --> Expired : session lost (SS-01)
Expired --> SignIn : re-authenticate (SS-01)
Expired --> Out : abandon
Home --> Out : Sign out in the topbar
Out --> [*]

note right of Held
  The only client-side state of the portal (CON-012).
  The recorded time is the press time, never the retry
  time (AC-005), and its calendar date is that press
  time's Europe/Madrid date (CON-008).
  No sidebar navigation while held. A 4xx answer —
  a rule refusal or the session's answer — leaves this
  state for Refused and the pending press is cleared.
  The pending press belongs to the session that made
  it: a press left on this browser is discarded at the
  next sign-in, never delivered under another
  employee's session (SS-01, Issue #35 — TC-047,
  TC-067, TC-068).
end note
note right of Refused
  An inline state of CLS-002, not a screen: the view stays
  rendered, the notice states the server's reason once, and the
  pending press is cleared. No retry, and never the "report it to
  HR" notice — that belongs to ToHR and the expired window.
  Two answers land here and the notice names which one it is: a
  rule refusal (CON-001) with the exit back to Home, and a session
  that has ended (SS-01) with the exit to Sign in again — an
  employee whose session ended cannot act on this page. The press
  was never recorded either way.
end note
note bottom of News
  The seven sidebar entries of the CON-019 shell resolve to five
  destination states: Home and Clock In/Out open the clocking view;
  News opens this view; Directory and Worker categories open the
  directory view; Publish news and Clocking report are the HR
  Administrator entries. One sidebar transition per destination
  state is drawn — the entry-to-state table below carries the rest.
end note
note bottom of Report
  Both export refusals are inline states: the page stays rendered
  and shows the refusal in place — the directory unreachable
  (UC-009 A7) and the month not a calendar month (UC-009 A8,
  UC-010 A6). An absent month reference is refused the same way:
  this page preselects no month, and no month is resolved from
  the UTC date or the Europe/Madrid date, so the export of a month
  nobody asked for is never produced (TC-057). No separate screen
  is entered, nothing is read, no partial file is produced, never
  an unhandled error. The Export CSV control is reachable from two
  screens — this page and the clocking view's history card — both
  call INT-003 ExportMonthAsync (CLS-002, CLS-007); SEQ-003 draws
  the CLS-007 lifeline and the CLS-002 entry is the same
  collaboration.
end note
note bottom of SignIn
  The clocking view is the first screen after sign-in —
  AC-004: one button, no training. A pending press left on
  this browser by a previous session is discarded here and
  never delivered under the new employee's session.
end note
note bottom of OffDir
  CLS-009 renders two states, one per screen that raised
  it: each returns to that screen and nothing is cached
  (AC-005).
end note
@enduml
```

### State-to-boundary-class verification

Every state of the map is reached, exits, and names its boundary class and the interfaces it may call. CLS-009 carries two states because it returns to the screen that raised it; CLS-002 carries four (Home, Held, ToHR, Refused) — three of them inline states of the same landing view, not screens of their own. Every other boundary class carries one.

| State | Boundary class | Reached from | Exits to | Interfaces it may call |
|---|---|---|---|---|
| SignIn | CLS-001 SignInPage | entry point; Expired; Refused on a session answer | Home; itself on a refused authentication | Keycloak OIDC redirect — no Portal interface |
| Home | CLS-002 ClockingView | SignIn; Held; ToHR; Refused; every screen's sidebar | News, Dir, NewsAdmin, Report, Held, Refused, Expired, Out; itself on a press, on Export CSV and on its two inline export refusals | INT-001, INT-004 (featured banner), INT-003 (Export CSV, HR only), INT-007 |
| Held | CLS-002 + CLS-011 ClockingPressScript | Home — a press the network could not carry; itself on a reload with a pending press inside the window | Home; itself on a retry; ToHR; Refused | INT-001 only |
| ToHR | CLS-002 ClockingView — expired-retry notice | Held — 5 minutes elapsed | Home; Out | none |
| Refused | CLS-002 ClockingView — refused-press notice | Home on a press answered 4xx; Held on a retry answered 4xx | Home on a rule refusal; Expired on a session answer | none — no retry and no second call: the pending press is cleared and the view shows the status it now has |
| News | CLS-003 NewsView | Home, Dir, NewsAdmin, Report, OffNews | Home, Dir, NewsAdmin, Report, OffNews, Expired; itself on the category filter | INT-004, INT-007 |
| Dir | CLS-004 DirectoryView | Home, News, NewsAdmin, Report, OffDir | Home, News, NewsAdmin, Report, OffDir, Expired; itself on a search, a filter or a category write | INT-005, INT-006 (HR only), INT-007 |
| NewsAdmin | CLS-005 NewsAdminView | Home, News, Dir, Report, NewsForm | Home, News, Dir, Report, NewsForm, Expired; itself on unpublish and feature | INT-004, INT-007 |
| NewsForm | CLS-006 NewsFormPage | NewsAdmin — publish or edit | NewsAdmin; itself on a refusal | INT-004, INT-007 |
| Report | CLS-007 ClockingReportPage | Home, News, Dir, NewsAdmin, Corr | Home, News, Dir, NewsAdmin, Corr, Expired; itself on a month change, on Export CSV and on both inline refusals — directory unreachable, and the month reference absent or not a calendar month | INT-002, INT-003, INT-007 |
| Corr | CLS-008 CorrectionFormPage | Report | Report; itself on a refusal | INT-002, INT-007 |
| OffNews | CLS-009 NoConnectionView | News | News; Expired | none — no call is made |
| OffDir | CLS-009 NoConnectionView | Dir | Dir; Expired | none — no call is made |
| Expired | CLS-010 SessionExpiredPage | every authenticated screen; Refused on a session answer | SignIn; Out | none — re-authentication goes to Keycloak (SS-01) |
| Out | no boundary class — terminal | Home (Sign out), ToHR, Expired | — | none |

**Which answer the clocking card shows.** CLS-002's Refused state carries two answers that look alike and are not: the portal refused the press on a rule (CON-001 — a complete pair already exists, or a Clock Out with no open pair), and the session ended so the server refused the call (SS-01). Both clear the pending press and neither retries. The notice names the answer, and the exit follows it: the rule refusal dismisses back to Home, which shows the status the page now has; the session answer leaves for Sign in again, because an employee whose session ended cannot act on the page. The expired retry window stays in ToHR, the only state that tells the employee to report the clocking to HR (AC-005) — a refused press is never reported to HR, because the portal answered it.

**Sidebar entry to destination state.** The CON-019 shell carries seven sidebar entries over five destination states; the map draws one transition per destination state, not one per entry.

| Sidebar entry | Destination state | Rendered for | Note |
|---|---|---|---|
| Home | Home — CLS-002 | Employee, HR Administrator | the landing view |
| Clock In/Out | Home — CLS-002 | Employee, HR Administrator | the same view — the clocking card is drawn once on the landing screen |
| News | News — CLS-003 | Employee, HR Administrator | the published list |
| Directory | Dir — CLS-004 | Employee, HR Administrator | the search and result cards |
| Worker categories | Dir — CLS-004 | HR AD group only | the directory view opened with the category control live (UC-008) |
| Publish news | NewsAdmin — CLS-005 | HR AD group only | below the role separator |
| Clocking report | Report — CLS-007 | HR AD group only | below the role separator |

**Transitions the Elaboration E-2 design-level realizations fix.** Each was verified against the realization that implements it.

| Transition | Design-level realization | What the map must carry |
|---|---|---|
| NewsAdmin → NewsForm on an edit, and NewsForm → NewsAdmin on a save | SEQ-005 design-level (UC-004) | the save calls INT-004 `EditAsync(id, NewsDraft)`; the item keeps its identity and one `NewsEdited` audit row is appended in the same transaction; the edit guard is the item being published — an unpublished item is never edited (CON-004) |
| NewsAdmin → NewsAdmin on feature or unfeature | SEQ-005 design-level (UC-006) | INT-004 `SetFeaturedAsync(id, featured)`; the map carries no audit append on this self-transition — featuring is not one of the five audited events of SS-03 |
| Dir → Dir on a category write | SEQ-007 design-level (UC-008) | INT-006 `AssignAsync` / `ClearAsync`; a refusal outside the four declared values returns to the same state with the entry unchanged (CON-005) |
| Report → Corr → Report | SEQ-004 design-level (UC-011) | INT-002 `CorrectAsync` / `InsertAsync`; one `ClockingCorrected` audit row with the worker and the calendar date as its subject, in the same transaction; the original row is never updated or deleted — the correction appends a superseding row (CON-002) |
| Report → Report on a month change | SEQ-008 design-level (UC-010) | INT-002 `MonthOverviewAsync`; the view changes nothing — no write operation is reachable from this state (FR-010) |
| Report → Report and Home → Home on Export CSV | SEQ-003 design-level (UC-009) | INT-003 `ExportMonthAsync`; a directory that cannot resolve `FullName` refuses inline with no partial file, on either screen |
| Report → Report and Home → Home on an absent or malformed month reference | the parameter check of CLS-007 ClockingReportPage and CLS-002 ClockingView before any call (UC-010 A6, UC-009 A8, TC-057) | the month reference is read from the request and checked before INT-002 or INT-003 is called: a month within 1–12 and a four-digit year, and the pair present at all. An absent pair preselects nothing — no month is resolved from the UTC date, the Europe/Madrid date or any other instant — and a pair outside those ranges is refused the same way: the page stays rendered, no interface operation is called, nothing is read, no file is produced, and the refusal never surfaces as an unhandled error. Neither INT-002 `MonthOverviewAsync` nor INT-003 `ExportMonthAsync` carries this precondition in the Interface Contracts, so the guard is the page's and the page states the refusal itself |
| News → OffNews, Dir → OffDir | SEQ-006 and SEQ-002 design-level | the no-connection state caches nothing and returns only to the screen that raised it (AC-005) |
| Home → Home on a press; Home → Held | SEQ-001 design-level (UC-001) | INT-001 `RecordPressAsync(account, kind, pressedAtUtc, idempotencyKey)`; a repeated key returns `WasDuplicate = true` and writes nothing — one arrival at Home either way, so the map draws no second return path |
| Home → Refused, and Held → Refused on a 4xx answer | INT-001 `RecordPressAsync` precondition and postcondition (CON-001); SS-01; `src/Portal.Web/wwwroot/js/clocking-retry.js` | the operation's answers, branched by class: a 4xx answer is the server's decision on this press and is permanent. It carries both a rule refusal (CON-001 — a complete pair already exists, or a Clock Out with no open pair) and the session's answer (SS-01 — no authenticated caller). Either way the pending press in CLS-011 is cleared, the notice states the server's reason once, and nothing is retried; the state is inline on CLS-002 and never the ToHR notice, which belongs to the expired retry window (AC-005). A 5xx answer and a failed fetch are the transient class and stay in Held |
| Held → ToHR, and Held → Held on a retry | `src/Portal.Web/wwwroot/js/clocking-retry.js`; AC-005 | the retry resends the same `pressedAtUtc` and the same idempotency key; the window runs from the first attempt and its expiry clears the pending press and states the report-to-HR notice. The recorded instant is the press instant even when it sits well away from the server's clock, and its calendar date is that instant's Europe/Madrid date (CON-008) — the server accepts the client timestamp and rejects duplicates by key (AC-005) |
| SignIn → Home, and Held with a pending press left by an earlier session | `src/Portal.Web/wwwroot/js/clocking-retry.js` (the pending-read at page start); SS-01 | the pending press is held in localStorage under one key and belongs to the session that made it. A press left behind is never delivered under a later employee's session on the same browser: the pending press is discarded and no clocking row is written for either employee. One action, one queue, one entity — two employees' presses cannot conflict because a press never crosses a session (AC-005) |

**What the map establishes.** Every state is reachable from the entry point; the only terminal state is Out; no state lacks an exit; every refusal and every failure path returns to the state that raised it, or to Sign in again when the session itself is what ended. The clocking press has three outcomes and the map separates them: recorded (Home → Home), unanswered on a network that is down or a 5xx (Home → Held, retried for five minutes), and answered 4xx (Refused, inline, no retry — reached from Home directly and from Held when a retry is answered). A session that ends mid-hold is not a fourth outcome that retries: it is a 4xx answer and it lands on Refused with the pending press cleared, so no press is ever replayed under another employee's session. Every HR-only transition is guarded twice — the control is not rendered for an Employee, and INT-007 `RequireHrAsync` refuses the call server-side (SS-02, NFR-005); no transition is guarded by the worker category. The screens the declared exclusions forbid — archive, delete, audit view, permission screen, category administration, employee edit, self-service correction — have no state in this map, and the UI Patterns block names them as absent.

### Reachability and guard rules the diagram depends on

| Rule | Where it is held | Why the map depends on it |
|---|---|---|
| A screen is entered only through an authenticated session | INT-007 `ResolveCallerAsync` on every request (SS-01) | SignIn is the only entry point; Expired is reached from every state and returns only to SignIn |
| HR-only controls render only for the HR AD group and their call is refused server-side | INT-007 `RequireHrAsync` (SS-02, NFR-005) | the HR-guarded transitions — Publish news, Clocking report, category write, unpublish, feature, publish/edit, export, correction — hold for the Employee actor |
| An edit is offered only for a published item | INT-004 `EditAsync` preconditions (CON-004) | the `NewsAdmin → NewsForm` edit guard; an unpublished item keeps its row with no edit control, and no edit republishes it |
| The clocking screen holds one client-side state only | CLS-011 ClockingPressScript, localStorage, 5-minute retry (AC-005, CON-012) | Held keeps the press and offers no navigation; a duplicate key is a no-op (`WasDuplicate = true`), so Held → Home is one arrival either way |
| A 4xx answer is permanent — a rule refusal and an ended session alike | `src/Portal.Web/wwwroot/js/clocking-retry.js` (the 4xx branch); INT-001 `RecordPressAsync` postcondition (CON-001); SS-01; API-001's 400 / 409 / 401 / 403 rows | the `Home → Refused` and `Held → Refused` transitions; Refused is inline on CLS-002, the pending press is cleared, nothing retries, and the ToHR notice belongs to the expired retry window only (AC-005). A 5xx answer and a failed fetch stay transient in Held |
| An employee whose session ended cannot act on the page | SS-01; the refusal contract's `UnauthenticatedCallerException` row — answered inline by every page handler and API-001, rendering the session-expired treatment | the `Refused → Expired` transition: a rule refusal dismisses back to Home, a session answer leaves for Sign in again. The clocking card renders that session-expired treatment in place, as an inline notice, because the press is a POST the script makes — its exit is the Expired state |
| A pending press belongs to the session that made it | CLS-011 single localStorage key, read at page start (SS-01, AC-005) | the `SignIn → Home` transition: a press left by a previous session is discarded at sign-in and never delivered under the new employee's session — no clocking row for either employee |
| The recorded instant is the press instant, dated in Europe/Madrid | INT-001 `RecordPressAsync` accepts the client `pressedAtUtc`; API-001's `pressedAtUtc` rule; the calendar date derives from it (CON-008, AC-005) | the `Held → Home` and `Held → Held` transitions: a press timestamped away from the server's clock is recorded as sent, and a press at 23:58 stays on its own calendar date (CON-001) |
| The export entry appears on two screens, and so do its refusals | CLS-002 history card and CLS-007 report page, both calling INT-003 | two self-transitions — Home → Home and Report → Report — on the same interface operation and on both of its inline refusals |
| A month reference that is absent, or is not a calendar month, is refused inline before any read | the parameter check of CLS-007 ClockingReportPage and CLS-002 ClockingView before the call (UC-010 A6, UC-009 A8, TC-057) | the two self-transitions `Home → Home` and `Report → Report` on the refusal; month within 1–12, year a four-digit year, and the pair present at all. An absent pair preselects no month — none is resolved from the UTC date, the Europe/Madrid date or any other instant — checked before INT-002 or INT-003 is called; the page stays rendered, nothing is read, no file is produced, never an unhandled error |
| A correction appends a superseding row and never edits the original | INT-002 `CorrectAsync` / `InsertAsync` (CON-002) | `Corr → Corr` on a refusal covers a correction with no original to supersede, a second pair that day, a time across midnight and an empty reason; none of them leaves the form |
| The oversight view opens no write path | INT-002 `MonthOverviewAsync` is a read (FR-010) | every exit of Report that writes goes through Corr; the only other self-transition on Report is the export, which reads |
| A category write is refused outside the four declared values | INT-006 `AssignAsync` precondition (CON-005) | `Dir → Dir` returns to the same state with the entry unchanged; no screen adds, renames or deletes a value |
| The sidebar carries seven entries over five destination states | CON-019 shell; the entry-to-state table above | the map draws one transition per destination state; no state is reached by an entry the map omits |
| No screen exists for an excluded capability | UI Patterns, "Absence of screens" | the map has no state for an archive, an audit view, a permission screen, a category administration, an employee edit or a self-service correction |

### UI Patterns

The conventions every screen follows. The visual layer is fixed by `docs/inputs/employee-portal-design.html` (CON-019) — these patterns name what the Implementer, the Designer and the Technical Writer must keep consistent, not a second visual language alongside that file.

| Pattern | Rule | Source |
|---|---|---|
| Shell | Topbar (brand, user chip, Sign out) and a sidebar of four employee entries; the HR Administrator entries appear below a role separator and only for the HR AD group | CON-019, NFR-005 |
| Role visibility | An HR-only control (Export CSV, category control, the HR sidebar entries) renders only for the HR AD group, and the operation is refused server-side as well — hiding a control is never the authorization | NFR-005, SS-02 |
| Action naming | Clock In / Clock Out for the clocking button; Publish / Edit / Unpublish / Feature for news; Export CSV for the report; Save correction for a correction. One verb per action, same word on the button and in any message | CON-019 |
| Primary action placement | One primary action per screen, in the card header or the form footer; Cancel always to its left | CON-019 |
| Confirmation | The clocking confirmation states the recorded time in Europe/Madrid; a news, category or correction confirmation states the audit-bearing outcome (published, hidden, featured, corrected, category saved) | NFR-001, CON-008, SS-03 |
| Refusal stays inline | A refused submit never navigates: the form stays rendered with the entered values and the reason, and nothing is written or audited. The same holds for the refused clocking press on the clocking card, and for the two export refusals on both screens that offer the export — the directory unreachable, no file produced (UC-009 A7), and a month reference that is absent or is not a calendar month: the page preselects no month, resolves none from the UTC date or the Europe/Madrid date, reads nothing and produces no file (UC-009 A8, UC-010 A6). None surfaces as an unhandled error | CON-001, CON-005, CON-021, UC-009 A7, UC-009 A8, UC-010 A6 |
| Empty and blank values | An absent value renders as the em dash (—), never as a zero, a dash-string or an invented default — an employee with no category, an empty extension, a missing clock-out | CON-005, R001, SS-07 |
| Category vocabulary | Worker category: Full-time, Part-time, Contractor, Intern; news category: General, HR, IT, Events. Never abridged, never reordered, never extended | CON-005, CON-021 |
| Closed lists on screen | Categories appear as a select or filter chips over the four declared values; no screen adds, renames or deletes a value | CON-005, CON-021 |
| Date and time on screen | Times 24-hour HH:mm, dates written out in English (Mon Jun 22); the CSV export keeps the ISO 8601 contract — screen format never leaks into the file | FR-009, CON-008, NFR-009 |
| Failure states | Four distinct treatments, never merged. The clocking page keeps the press and retries for up to five minutes (a held state) when the network does not answer or the server answers 5xx. A press the server answers 4xx is an inline notice on that same card — the pending press is cleared, nothing is retried, and it is never reported to HR. A session that ends with the hold open takes that same inline treatment and its notice says so: sign in again, the press was not recorded. The news and directory pages show no-connection and cache nothing. No failure state offers an offline read | AC-005, CON-001, SS-01, Issue #35 — TC-047, TC-067 |
| Failure notice names its cause | The clocking card's inline notice states the reason the server gave — a rule refusal (a complete pair already exists today; no open pair to close) or an ended session (sign in again) — so the employee knows whether to act on the time or to re-authenticate. One message per answer, stated once | CON-001, SS-01 |
| The pending press belongs to one session | A press held in the browser is discarded at the next sign-in and is never delivered under another employee's session; the portal records no clocking for either employee, and the employee sees no confirmation | AC-005, SS-01, Issue #35 — TC-067 |
| The recorded time is the press time | The confirmation and the clocking row carry the moment the employee pressed the button, never the moment the retry reached the server; the calendar date the day belongs to is that press instant's Europe/Madrid date | AC-005, CON-008, Issue #35 — TC-068 |
| Original kept, correction appended | The correction form states that the original record is kept — never overwritten, never deleted; the reason field is marked required and the form refuses an empty one | CON-002, NFR-003 |
| Featuring is a manual flag, not an audited event | The featured control appears on the publish and edit form and as [Feature] / [Unfeature] on the news list; both set the same flag through INT-004 `SetFeaturedAsync`. The screen states that featuring an item un-features the one featured now, and that no item is promoted automatically. Neither control writes an audit row of its own — featuring is not one of the five audited events of SS-03 | CON-003, SS-03, SEQ-005 |
| Accessibility | AA contrast, a visible focus indicator, targets of at least 40px, full keyboard operability including the confirmation and the no-connection message | NFR-008 |
| Language and actor names | English only; the two actors are addressed on screen as Employee and HR Administrator | NFR-009 |
| Absence of screens | No archive, no delete, no audit view, no permission screen, no category administration, no employee edit form, no self-service clocking correction. These screens do not exist; none is stubbed | CON-004, CON-005, CON-006, CON-002, NFR-003, CON-021 |

## Capsules, Protocols and Signals

Not applicable. The Development Case records `real-time-system = false`, so the Capsule Designer takes no turn and no capsule, protocol or signal is designed for the Portal. Nothing in the design is concurrent or time-triggered: the clocking retry of AC-005 lives in the browser (SS-08, CLS-011) and nothing runs on the server between requests (SAD Process View).

The one message boundary that behaves like a protocol is the clocking press of SEQ-001: `POST /api/clocking/press` (API-001) from the page-level script CLS-011, carrying `{ kind, pressedAtUtc, idempotencyKey }` and answered 200 / 400 / 409, which lands on `RecordPressAsync(account : string, kind : ClockingKind, pressedAtUtc : DateTimeOffset, idempotencyKey : Guid)` on INT-001. The client supplies both the event time and the de-duplication key and the server accepts the first key it sees. Both are declared as ordinary synchronous request and operation contracts on a design interface, not as signals.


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
| CLS-012 | UC-001 | Realizes | — |
| CLS-012 | AC-005, NFR-001 | Derives | — |
| CLS-012 | — | DependsOn | CLS-027, CLS-023 |
| CLS-013 | UC-001, UC-011 | Realizes | — |
| CLS-013 | CON-001, CON-008 | Derives | — |
| CLS-014 | UC-010, UC-011 | Realizes | — |
| CLS-014 | CON-002, NFR-003 | Derives | — |
| CLS-014 | — | DependsOn | CLS-027, CLS-024, CLS-023 |
| CLS-015 | UC-009 | Realizes | — |
| CLS-015 | FR-009 | Derives | — |
| CLS-015 | — | DependsOn | CLS-027, CLS-026, CLS-021 |
| CLS-016 | UC-009 | Realizes | — |
| CLS-016 | FR-009 | Derives | — |
| CLS-017 | UC-002, UC-003, UC-004, UC-005, UC-006 | Realizes | — |
| CLS-017 | CON-003, CON-021, CON-004 | Derives | — |
| CLS-017 | — | DependsOn | CLS-027, CLS-024, CLS-023 |
| CLS-018 | UC-002, UC-003, UC-004, UC-005, UC-006 | Realizes | — |
| CLS-018 | CON-004, CON-021 | Derives | — |
| CLS-019 | UC-007 | Realizes | — |
| CLS-019 | CON-006, R001 | Derives | — |
| CLS-019 | — | DependsOn | CLS-026, CLS-021 |
| CLS-020 | UC-007 | Realizes | — |
| CLS-020 | CON-006 | Derives | — |
| CLS-021 | UC-008 | Realizes | — |
| CLS-021 | CON-005, CON-007, NFR-003 | Derives | — |
| CLS-021 | — | DependsOn | CLS-027, CLS-024 |
| CLS-022 | UC-007, UC-008 | Realizes | — |
| CLS-022 | CON-005, CON-007 | Derives | — |
| CLS-023 | UC-001, UC-002, UC-003, UC-004, UC-005, UC-006, UC-007, UC-008, UC-009, UC-010, UC-011 | Realizes | — |
| CLS-023 | NFR-004, NFR-005, CON-017 | Derives | — |
| CLS-024 | UC-003, UC-004, UC-005, UC-008, UC-011 | Realizes | — |
| CLS-024 | NFR-003 | Derives | — |
| CLS-024 | — | DependsOn | CLS-027 |
| CLS-025 | UC-003, UC-004, UC-005, UC-008, UC-011 | Realizes | — |
| CLS-025 | NFR-003, CON-002 | Derives | — |
| CLS-026 | UC-007, UC-009 | Realizes | — |
| CLS-026 | CON-006, CON-017, R001 | Derives | — |
| CLS-027 | CON-013 | Derives | — |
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
| ACL-011 | CON-003, CON-021, CON-004 | Derives | — |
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
| SEQ-001 | UC-001 | Realizes | — |
| SEQ-002 | UC-007 | Realizes | — |
| SEQ-003 | UC-009 | Realizes | — |
| SEQ-004 | UC-011 | Realizes | — |
| SEQ-005 | UC-003, UC-004, UC-005, UC-006 | Realizes | — |
| SEQ-006 | UC-002 | Realizes | — |
| SEQ-007 | UC-008 | Realizes | — |
| SEQ-008 | UC-010 | Realizes | — |
| INT-001 | UC-001 | Realizes | — |
| INT-001 | AC-005, NFR-001 | Derives | — |
| INT-002 | UC-010, UC-011 | Realizes | — |
| INT-002 | CON-001, CON-002 | Derives | — |
| INT-003 | UC-009 | Realizes | — |
| INT-003 | FR-009 | Derives | — |
| INT-004 | UC-002, UC-003, UC-004, UC-005, UC-006 | Realizes | — |
| INT-004 | CON-003, CON-004, CON-021 | Derives | — |
| INT-005 | UC-007 | Realizes | — |
| INT-005 | CON-006, R001 | Derives | — |
| INT-006 | UC-008 | Realizes | — |
| INT-006 | CON-005, CON-007 | Derives | — |
| INT-007 | UC-001, UC-002, UC-003, UC-004, UC-005, UC-006, UC-007, UC-008, UC-009, UC-010, UC-011 | Realizes | — |
| INT-007 | NFR-004, NFR-005 | Derives | — |
| INT-008 | UC-003, UC-004, UC-005, UC-008, UC-011 | Realizes | — |
| INT-008 | NFR-003 | Derives | — |
| INT-009 | UC-007, UC-009 | Realizes | — |
| INT-009 | CON-006, CON-017 | Derives | — |
| INT-010 | UC-001, UC-003, UC-004, UC-005, UC-008, UC-009, UC-010, UC-011 | Realizes | — |
| INT-010 | CON-013 | Derives | — |
| INT-011 | NFR-007 | Derives | — |
| API-001 | UC-001 | Realizes | — |
| API-001 | AC-005, NFR-001, CON-012 | Derives | — |
| API-001 | — | DependsOn | CLS-012 |
