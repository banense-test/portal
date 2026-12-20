## Document Control
- Phase: Elaboration
- Status: Draft — Elaboration iteration 1
- Milestone Target: Lifecycle Architecture (LCA)
## Use-Case Diagram
```plantuml
@startuml
title Portal — Use-Case Model: system boundary, actors, use cases and their volatility

left to right direction
skinparam packageStyle rectangle

actor "Employee\nSTK-004" as EMP
actor "HR Administrator\nHR AD group — NFR-005" as HR
actor "Keycloak\nOIDC identity provider\ninternal to the network — CON-014" as KC
actor "Active Directory\nLDAP directory and AD groups — CON-006" as AD

HR --|> EMP

rectangle "Cuba Corp Employee Portal" {

  package "Clocking" {
    usecase "UC-001 Clock In and Clock Out\nVolatility: High" as UC001
    usecase "UC-010 View All Employees' Clockings\nVolatility: Medium" as UC010
    usecase "UC-011 Correct or Insert Clockings\nVolatility: Medium" as UC011
    usecase "UC-009 Export Monthly Clocking CSV\nVolatility: High" as UC009
  }

  package "Internal news" {
    usecase "UC-002 Read Internal News\nVolatility: Low" as UC002
    usecase "UC-003 Publish News Item\nVolatility: Low" as UC003
    usecase "UC-004 Edit Published News Item\nVolatility: Low" as UC004
    usecase "UC-005 Unpublish News Item\nVolatility: Low" as UC005
    usecase "UC-006 Feature News Item\nVolatility: Medium" as UC006
  }

  package "Corporate directory" {
    usecase "UC-007 Search Employee Directory\nVolatility: High" as UC007
    usecase "UC-008 Assign Worker Category\nVolatility: Low" as UC008
  }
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

note top of UC001
  High volatility: client timestamp, idempotency key,
  5-minute browser retry (AC-005) — the one page-level
  script inside Razor Pages (CON-012)
end note
note top of UC007
  High volatility: read-only LDAP over AD, empty job title
  or extension (R001), no local copy (CON-006, CON-007)
end note
note bottom of UC009
  High volatility: the CSV contract of SS-07 is a fixed
  external interface; EmployeeId from the session (CON-009)
end note
note bottom of KC
  NFR-004: every use case authenticates through Keycloak — a
  cross-cutting mechanism (SS-01), not a use case. Drawn once
  to keep the boundary readable.
end note
note bottom of UC006
  Medium volatility: the at-most-one-featured invariant (CON-003)
  and the audit fields of the corrections (CON-002) are the
  business rules most likely to be tightened
end note
@enduml
```

**Scope of the boundary.** Eleven use cases, grouped in the three declared capability areas: clocking, internal news, corporate directory. Cross-cutting mechanisms — corporate SSO (NFR-004), AD-group authorization (NFR-005), audit recording (NFR-003), the CSV format, the closed category lists (CON-005, CON-021) — are constraints in the Supplementary Specification, not use cases. Each use case that depends on them carries an `<<include>>` to the corresponding supplementary entry there; the include table is in Use-Case Specifications.
## Actors

| Actor | Type | Who it is | Why it is on the boundary |
|---|---|---|---|
| **Employee** — STK-004 | Primary, human | One of Cuba Corp's 200 employees across 3 offices; authenticated via Keycloak with corporate AD credentials | Initiates UC-001, UC-002, UC-007; is the default authorization level of NFR-005 |
| **HR Administrator** — a member of the HR AD group | Primary, human | HR staff whose AD group membership grants the second authorization level (NFR-005); STK-001 is its owner | Generalizes Employee — performs every employee use case plus UC-003, UC-004, UC-005, UC-006, UC-008, UC-009, UC-010, UC-011 |
| **Keycloak** | Supporting, external system | The company's internal OIDC identity provider, federating Active Directory (NFR-004, CON-014); operated by STK-003 | Participates in every use case through the authentication step; internal to the corporate network, not installed by this project |
| **Active Directory** | Supporting, external system | Holds the six non-category employee fields and the AD group membership (CON-006); operated by STK-003; never modified by the portal | Read over LDAP by UC-007 and UC-008; source of the HR/employee authorization level |

No time-triggered actor exists: nothing in the declared scope runs on a schedule — the CSV export is HR-initiated (UC-009) and no automatic featuring rule exists (CON-003). No device actor exists: clocking is an on-screen button press, biometric clocking is excluded. No separate administrative actor exists: the two AD-group levels of NFR-005 are the whole permission model.

## Use-Case Survey
Eleven use cases refine FR-001..FR-011; all eleven are specified in the next section.

| UC | Name | Primary actor | Priority | Volatility | Traces to | Specification |
|---|---|---|---|---|---|---|
| UC-001 | Clock In and Clock Out | Employee | Must | High | FR-001 | Specified — client timestamp, idempotency key, 5-minute browser retry (AC-005) |
| UC-002 | Read Internal News | Employee | Must | Low | FR-002 | Specified — newest first, category filter, featured banner, no-connection path |
| UC-003 | Publish News Item | HR Administrator | Must | Low | FR-003 | Specified — closed category list, audit record, featured invariant |
| UC-004 | Edit Published News Item | HR Administrator | Must | Low | FR-004 | Specified — in-place correction, audited like the publication |
| UC-005 | Unpublish News Item | HR Administrator | Must | Low | FR-005 | Specified — hides, never deletes; un-features, promotes nothing |
| UC-006 | Feature News Item | HR Administrator | Must | Medium | FR-006 | Specified — manual flag, at-most-one invariant, empty banner permitted |
| UC-007 | Search Employee Directory | Employee | Must | High | FR-007 | Specified — read-only LDAP, category link, empty attributes, no-connection path |
| UC-008 | Assign Worker Category | HR Administrator | Must | Low | FR-008 | Specified — the portal's only write about a person, audited, closed list |
| UC-009 | Export Monthly Clocking CSV | HR Administrator | Must | High | FR-009 | Specified — column contract, Madrid month window, empty rather than zero |
| UC-010 | View All Employees' Clockings | HR Administrator | Must | Medium | FR-010 | Specified — the oversight view; changes nothing |
| UC-011 | Correct or Insert Clockings | HR Administrator | Must | Medium | FR-011 | Specified — HR-only, original never overwritten, audited with previous value and reason |

Volatility notes, for the architect's decomposition: **UC-001 is High** — the retry queue, client-supplied timestamp and idempotency key are the one place where behaviour depends on a client-side script inside Razor Pages (CON-012) and on a constraint (AC-005) likely to be revisited. **UC-007 is High** — it depends on AD attribute quality (R001) and on the shape of the LDAP read (CON-006, CON-007). **UC-009 is High** — the CSV contract is a fixed external interface whose column set will change with organisational reporting needs. **UC-006 and UC-010, UC-011 are Medium** — the featuring invariant (CON-003) and the correction audit fields (CON-002) carry business rules that may be tightened, though the goals are stable. The news browse surface (UC-002) and category assignment (UC-008) are Low — both are settled by the closed lists of CON-005 and CON-021; UC-003, UC-004 and UC-005 inherit UC-002's Low rating because the news rules they carry are fixed by CON-003, CON-004 and CON-021.

Priority is MoSCoW. Every use case is **Must**: the declared scope contains no lower priority, and declared scope is never cut or deferred (CON-016).
## Use-Case Specifications
#### UC-009 Export Monthly Clocking CSV

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** High.
**Trigger:** HR asks for the export of one calendar month.
**Precondition:** the caller is a member of the HR AD group (SS-02); the month is identified.
**Postcondition:** a CSV is produced with the declared contract of SS-07; nothing in the store is modified — the export reads.

**Main flow**

1. HR selects the calendar month to export.
2. The portal evaluates the window in Europe/Madrid — 00:00 on the first day to 23:59:59 on the last day — and reads every clocking inside it (SS-07, CON-008).
3. The portal resolves each employee's `FullName` from Active Directory over LDAP (CON-006) and the `WorkerCategory` from its own two-column link (CON-007); `EmployeeId` is the AD sAMAccountName already recorded on the clocking, which the portal read from that employee's authenticated session at press time and writes as-is (CON-009).
4. The portal groups by employee and calendar date — one row per employee per day that has at least one clocking (FR-009).
5. The portal writes the eight columns in the declared order — `EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected` — with `Date` ISO 8601, times 24-hour `HH:mm` without seconds, `HoursWorked` two-decimal hours computed from the recorded times rather than from the minute-rounded values shown, and `Corrected` = `Y` when HR corrected or inserted any clocking of that day.
6. HR downloads the file.

**Alternatives**

- **A1 — a day has a clock-in but no clock-out.** The row is still exported with `ClockOut` and `HoursWorked` empty — a zero would assert the employee worked no hours; the row stays so the incident stays visible to whoever fixes it (SS-07).
- **A2 — a day has no clocking at all.** No row is produced; the portal records clockings, not absences (FR-009).
- **A3 — the employee has no worker category.** The `WorkerCategory` cell is empty — no default value is invented (CON-005).
- **A4 — the day's clocking was corrected or inserted by HR.** `Corrected` is `Y` and the corrected times are what the row carries; the audit record holds who, when, previous value and reason (CON-002, SS-03).
- **A5 — the selected month holds no clocking.** The file is a header row and no data rows.
- **A6 — an employee has only an inserted clocking and no recorded pair.** The day has a clocking, so it produces its row, with `Corrected` = `Y`.
- **A7 — Active Directory is unreachable at export time.** The portal reports the no-connection state and produces no file — `FullName` cannot be resolved and the portal keeps no local copy of it (CON-006, AC-005).

**Exception paths**

| Path | Portal response | Nothing left behind |
|---|---|---|
| The caller is not in the HR AD group (SS-02) | refused server-side; nothing is read and nothing is exported | no file, no partial download |
| LDAP fails mid-export | the no-connection state; no partial file is produced | no half-written file |
| The month window is entirely in the future or the past with no data | the header-row-only file (A5) | nothing modified |
| A clocking of the window was corrected more than once | `Corrected` = `Y`; the row carries the current corrected times | the audit trail keeps every correction (SS-03) |

**Scenario walk — concrete cases**

| # | Month | Situation | Expected row |
|---|---|---|---|
| 1 | June 2026 | Ana, Full-time, clocks 08:02 in and 17:03 out on 22 June | `a.gomez, Ana Gómez, Full-time, 2026-06-22, 08:02, 17:03, 8.25, N` |
| 2 | June 2026 | Ana clocks in 08:02 on 23 June and never clocks out | `..., 23 June, 08:02, , , N` — `ClockOut` and `HoursWorked` empty, row still present |
| 3 | June 2026 | Luis has no category, clocks 08:10–16:40 on 24 June | `..., Luis Ruiz, , 2026-06-24, 08:10, 16:40, 8.50, N` — `WorkerCategory` empty |
| 4 | June 2026 | HR corrected Ana's 23 June clock-out to 17:03 | `..., 23 June, 08:02, 17:03, 8.25, Y` |
| 5 | June 2026 | Ana was on leave 25–26 June, no clockings | no rows for those dates — the portal records clockings, not absences |
| 6 | June 2026 | A clocking recorded 23:59:30 on 30 June Madrid time | inside the window (23:59:59 on the last day) — one row dated 2026-06-30 |

**Quantified acceptance points**

| Point | Threshold | Source |
|---|---|---|
| Columns and their order | exactly `EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected` | FR-009, SS-07 |
| Month window | 00:00 on the first day to 23:59:59 on the last, Europe/Madrid | SS-07, CON-008 |
| `Date` format | ISO 8601, e.g. `2026-06-22` | SS-07 |
| `ClockIn`, `ClockOut` format | 24-hour `HH:mm` without seconds, e.g. `08:02` | SS-07 |
| `HoursWorked` format | two decimals, e.g. `8.25`, computed from the recorded times | SS-07 |
| `Corrected` values | `Y` or `N` only, per employee-day | SS-07 |
| Rows per employee-day | exactly 1 when the day has at least one clocking; 0 when it has none | FR-009 |
| Missing clock-out | `ClockOut` and `HoursWorked` empty — never a zero | SS-07 |
| `EmployeeId` | the AD sAMAccountName, no mapping table | CON-009 |
| Store writes | none — the export is a read | FR-010 (the view changes nothing) |

```plantuml
@startuml
title UC-009 Export Monthly Clocking CSV — month window, column contract and the empty-value rules

|HR Administrator|
start
:Pick the calendar month to export\n(HR AD group — SS-02);

|Portal|
if (Caller in the HR AD group?) then (no)
  :Refuse server-side — nothing is read, nothing is exported (SS-02);
  stop
else (yes)
endif

:Evaluate the month in Europe/Madrid —\n00:00 on the first day to 23:59:59 on the last day (SS-07);
:Read every clocking of the window —\neach carries the employee's own sAMAccountName,\nrecorded from that employee's session at press time (CON-009);

if (Active Directory reachable for FullName?) then (no)
  :Show the no-connection state —\nthe portal keeps no local copy of FullName (CON-006),
so no partial file is produced;
  stop
else (yes)
endif

:Read FullName over LDAP (CON-006)\nand the worker category from the portal's own link (CON-007);
:Group by employee and calendar date —\none row per employee per day with at least one clocking (FR-009);

if (Does the month hold at least one clocking?) then (no)
  :Produce the file with the eight-column header row\nand no data row;
  |HR Administrator|
  :Downloads an empty month — the file still states its columns;
  stop
else (yes)
endif

|Portal|
:Write the eight columns in the declared order —\nEmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected;
note right
  Date ISO 8601. ClockIn and ClockOut 24-hour HH:mm without seconds.
  HoursWorked two decimals, computed from the recorded times,
  not from the minute-rounded values shown.
  Corrected = Y when HR corrected or inserted a clocking of that day.
end note

if (A day has a clock-in but no clock-out?) then (yes)
  :Export ClockOut and HoursWorked EMPTY —\na zero would assert the employee worked no hours.\nThe row is still exported so the incident stays visible;
else (no)
  :Export the recorded ClockOut and the computed HoursWorked;
endif

if (The employee has no worker category?) then (yes)
  :Export WorkerCategory empty — no default invented (CON-005);
else (no)
  :Export WorkerCategory as the link holds it;
endif

|HR Administrator|
:Download the file — nothing in the store was modified;
stop

legend right
  FR-009 the CSV contract
  SS-07 column order, formats, Madrid month window
  CON-009 EmployeeId is the sAMAccountName, no mapping table
  CON-005 worker category may be empty
  CON-006 FullName lives in AD — no local copy
endlegend
@enduml
```

```plantuml
@startuml
title UC-009 — the export read path and its one external dependency

actor "HR Administrator" as HR
boundary "Clocking overview page\nRazor Pages (CON-012)" as PAGE
control "Export endpoint\nREST API (CON-011)" as API
database "PostgreSQL 18\nclockings, category link (CON-013)" as DB
participant "Active Directory\nLDAP, read-only (CON-006)" as AD

HR -> PAGE : choose the calendar month, ask for the export
PAGE -> API : GET monthly export (month)
API -> API : check the HR AD group claim of the session (SS-02)

alt not an HR AD group member
  API --> PAGE : refused — nothing read, nothing exported
  PAGE --> HR : refused
else HR AD group member
  API -> DB : read the clockings whose Madrid calendar date lies in the month window (SS-07)
  DB --> API : clockings, each carrying the sAMAccountName recorded on it (CON-009)
  API -> DB : read the worker-category link by AD user id (CON-007)
  DB --> API : AD user id to category, absent for some
  API -> AD : resolve FullName for the distinct sAMAccountNames (CON-006)

  alt the directory is unreachable
    API --> PAGE : no-connection state — no partial file is produced
    PAGE --> HR : the no-connection message
  else the directory answers
    AD --> API : FullName per account
    API -> API : group by employee and calendar date —\none row per employee per day with at least one clocking
    API -> API : write the eight columns in the declared order (SS-07);
    API -> API : ClockOut and HoursWorked empty where no clock-out exists
    API --> PAGE : the CSV
    PAGE --> HR : the file — nothing in the store was modified
  end
end
@enduml
```
## Traceability

| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| UC-001 | FR-001 | Refines | — |
| UC-002 | FR-002 | Refines | — |
| UC-003 | FR-003 | Refines | — |
| UC-004 | FR-004 | Refines | — |
| UC-005 | FR-005 | Refines | — |
| UC-006 | FR-006 | Refines | — |
| UC-007 | FR-007 | Refines | — |
| UC-008 | FR-008 | Refines | — |
| UC-009 | FR-009 | Refines | — |
| UC-010 | FR-010 | Refines | — |
| UC-011 | FR-011 | Refines | — |
