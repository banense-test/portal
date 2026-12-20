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

Alternative A1 (a complete pair already exists today) is the first `alt` arm's precondition: `todayStatus` returns Complete and the view renders the completed day rather than a button — no message of SEQ-001 stores a second pair.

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

    CORR -> AUDIT : append(ClockingCorrected, actor, occurredAt,\npreviousValue = effective.time, reason)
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
    ITEM --> NEWS : the published item
    deactivate ITEM

    NEWS -> AUDIT : append(NewsPublished, actor, occurredAt)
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
    FORM --> HR : confirmation — published, and audited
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
NEWS -> AUDIT : append(NewsUnpublished, actor, occurredAt)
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
@enduml
```

UC-004 Edit Published News Item is the same collaboration with a different operation: `CLS-006` calls `ACL-011.edit(itemId, title, body, date, category, featureFlag)`; `edit()` validates the category against CON-021, refuses when the item is not published (CON-004), clears the previously featured item when the flag is newly set, updates `ACL-012` and appends `NewsEdited` through `ACL-013` in the same transaction. The audited content is author and timestamp, as for publication (NFR-003).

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
    CAT -> AUDIT : append(CategoryChanged, actor, occurredAt)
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
    VIEW --> HR : confirmation — the author and the timestamp are recorded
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
