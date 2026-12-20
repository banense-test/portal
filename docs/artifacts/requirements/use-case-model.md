## Document Control
- Phase: Elaboration
- Status: Draft — Elaboration iteration 1
- Milestone Target: Lifecycle Architecture (LCA)
## Use-Case Diagram

```plantuml
@startuml
title Portal — Use-Case Model (system boundary, actors, use cases)

left to right direction
skinparam packageStyle rectangle

actor "Employee\nSTK-004" as EMP
actor "HR Administrator\nHR AD group — NFR-005" as HR
actor "Keycloak\nOIDC identity provider\ninternal to the network — CON-014" as KC
actor "Active Directory\nLDAP directory and AD groups — CON-006" as AD

HR --|> EMP

rectangle "Cuba Corp Employee Portal" {

  package "Clocking" {
    usecase "UC-001 Clock In and Clock Out" as UC001
    usecase "UC-010 View All Employees' Clockings" as UC010
    usecase "UC-011 Correct or Insert Clockings" as UC011
    usecase "UC-009 Export Monthly Clocking CSV" as UC009
  }

  package "Internal news" {
    usecase "UC-002 Read Internal News" as UC002
    usecase "UC-003 Publish News Item" as UC003
    usecase "UC-004 Edit Published News Item" as UC004
    usecase "UC-005 Unpublish News Item" as UC005
    usecase "UC-006 Feature News Item" as UC006
  }

  package "Corporate directory" {
    usecase "UC-007 Search Employee Directory" as UC007
    usecase "UC-008 Assign Worker Category" as UC008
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
  Architecturally significant: client timestamp,
  idempotency key, 5-minute browser retry (AC-005)
end note
note top of UC007
  Architecturally significant: read-only LDAP over AD,
  no local copy of the employee (CON-006, CON-007)
end note
note bottom of UC009
  Architecturally significant: CSV contract stated once in
  the Supplementary Specification; EmployeeId from the session (CON-009)
end note
note bottom of KC
  NFR-004: every use case authenticates through Keycloak.
  Drawn once to keep the boundary readable — it is a
  cross-cutting mechanism, not a use case.
end note
@enduml
```

**Scope of the boundary.** Eleven use cases, grouped in the three declared capability areas: clocking, internal news, corporate directory. Cross-cutting mechanisms — corporate SSO (NFR-004), AD-group authorization (NFR-005), audit recording (NFR-003), the CSV format, the closed category lists (CON-005, CON-021) — are constraints in the Supplementary Specification, not use cases. Each use case that depends on them carries an `<<include>>` to the corresponding supplementary entry there.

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
### UC-001 Clock In and Clock Out

**Primary actor:** Employee. **Priority:** Must. **Volatility:** High.
**Trigger:** the employee opens the clocking page and presses the button for their current status.
**Precondition:** the employee is authenticated through Keycloak and identified by AD sAMAccountName.
**Postcondition:** one clocking is stored in UTC against the employee's calendar day in Europe/Madrid, and the employee has seen a confirmation with the recorded time. The employee can read their own current-month history.

**Main flow**

1. The portal shows the one button matching the employee's current clocking status for today (Clock In when no pair is open, Clock Out when one is open) — CON-001.
2. The employee presses it; the browser captures the time of the press as the clocking timestamp (AC-005).
3. The page script POSTs the clocking with that timestamp and an idempotency key.
4. The portal stores the clocking in UTC and shows the confirmation with the time displayed in Europe/Madrid.
5. The employee opens their current-month clocking history and sees the month's clockings.

**Alternatives**

- **A1 — the employee already has a complete pair today.** No second pair can exist (CON-001); the button reflects the completed day and a new press is refused.
- **A2 — the network is down at press time (AC-005).** The press is held in browser localStorage and the POST retried for up to 5 minutes; the server accepts the original client timestamp and rejects a duplicate by its idempotency key. Beyond 5 minutes the employee reports the clocking to HR.
- **A3 — the clock-out is never made.** The day stays open and incomplete; at midnight it is fixed as an incomplete day for that calendar date (no pair crosses midnight). The employee asks HR; the correction happens under UC-011 and the employee has no self-service correction screen (CON-002).

```plantuml
@startuml
title UC-001 Clock In and Clock Out — main flow, alternative A1 and the AC-005 network-outage path

|Employee|
start
:Open the clocking page (already signed in via Keycloak — NFR-004);

|Portal|
:Read the employee's clocking status for today\n(calendar day in Europe/Madrid — CON-001);

if (Has a complete pair for today?) then (yes — A1)
  |Portal|
  :Refuse a new press — the button shows the completed day\n(CON-001: at most one pair per employee per calendar day);
  |Employee|
  :Sees the completed day; no clocking is stored;
  stop
else (no)
  |Employee|
  :Shown the one button matching current status\n(Clock In when no open clocking, Clock Out when one is open);
endif

|Employee|
:Press the button, capturing the time of the press;
note right
  AC-005: the timestamp is the moment the
  employee pressed, not when the server
  receives it
end note

|Portal|
:POST the clocking with its client timestamp\nand an idempotency key;

if (Server reached?) then (yes)
  |Portal|
  :Reject a duplicate idempotency key as a no-op (AC-005);
  :Store the clocking in UTC (CON-008);
  |Employee|
  :Show the confirmation with the recorded time;
else (no — corporate network down)
  |Employee|
  :Hold the press in browser localStorage\nand retry the POST for up to 5 minutes;
  if (Network back within 5 minutes?) then (yes)
    |Portal|
    :Accept the retried clocking with the original timestamp;
    |Employee|
    :Show the confirmation;
  else (no)
    |Employee|
    :Report the clocking to HR —\nthe employee has no self-service correction (FR-001, CON-002);
  endif
endif

|Employee|
:View own clocking history for the current month\n(times displayed in Europe/Madrid — CON-008);
note right
  A3: a clock-out never made leaves the day open
  and incomplete at midnight (no pair crosses midnight,
  CON-001); the employee asks HR — the fix is UC-011,
  not this flow
end note
stop

legend right
  FR-001 clock in/out with own current-month history
  AC-005 one action, one queue, one entity
  CON-001 at most one pair per day; a pair never crosses midnight
  CON-002 only HR corrects or inserts
  NFR-001 clocking operation under 1 second
endlegend
@enduml
```

### UC-007 Search Employee Directory

**Primary actor:** Employee (the HR Administrator performs the same use case; the category write is UC-008).
**Priority:** Must. **Volatility:** High.
**Trigger:** the employee enters a name, department or office, optionally picks a worker category.
**Precondition:** the employee is authenticated; LDAP is reachable.
**Postcondition:** the employee sees the matching colleagues with name, job title, department, office, email, extension and worker category. Nothing is written and nothing is cached.

**Main flow**

1. The employee submits a search — name, department or office — optionally with a worker category filter.
2. The portal reads the six AD-owned fields over LDAP and matches the entries.
3. The portal joins each entry by AD user id to the portal's own worker-category link.
4. The portal shows the list, each entry with the six fields and its category; the category column filters the list.

**Alternatives**

- **A1 — an AD entry has an empty job title or extension (R001).** The field renders empty; no default is invented (CON-005 for the category applies the same way — an employee without a category still appears, with the field blank).
- **A2 — LDAP is unreachable.** The page shows the no-connection message; nothing is cached locally (AC-005).
- **A3 — no category filter, or an employee with no category.** A category filter matches only entries whose category is set; unfiltered, employees with no category appear with a blank column.

```plantuml
@startuml
title UC-007 Search Employee Directory — read-only LDAP lookup with the portal's category link

actor "Employee\nSTK-004" as EMP
boundary "Directory page\nRazor Pages — CON-012" as UI
control "Directory service" as SVC
entity "Active Directory\nLDAP, read-only — CON-006" as AD
entity "Worker category link\nAD user id -> category — CON-007" as DB

EMP -> UI : submit search (name | department | office)\nand optional category filter
activate UI
UI -> SVC : search(criteria, categoryFilter)
activate SVC

SVC -> AD : LDAP query — six AD-owned fields\n(name, job title, department, office, email, extension)
activate AD
AD --> SVC : matching entries
deactivate AD

SVC -> DB : read categories by AD user id
activate DB
DB --> SVC : AD user id -> category (may be absent)
deactivate DB

alt category filter applied
  SVC -> SVC : keep entries whose category matches;\nentries with no category never match a filter (CON-005)
end

alt AD entry has an empty job title or extension
  SVC -> SVC : render the field empty — no invented default (R001, CON-017)
end

alt LDAP unreachable
  SVC --> UI : error
  UI --> EMP : show the no-connection message — nothing is cached (AC-005)
else success
  SVC --> UI : entries with the six AD fields + category
  deactivate SVC
  UI --> EMP : list of colleagues, category column filterable
  deactivate UI
end

note right of DB
  The portal owns exactly one person field.
  No local copy of the six AD fields exists,
  so nothing here can drift (CON-006, CON-007).
end note
@enduml
```

### UC-009 Export Monthly Clocking CSV

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** High.
**Trigger:** HR asks for the export of one calendar month.
**Precondition:** the caller is a member of the HR AD group (NFR-005).
**Postcondition:** a CSV is produced with the declared contract; nothing in the database is modified.

**Main flow**

1. HR selects the calendar month to export.
2. The portal collects every clocking of that month, interpreted in Europe/Madrid from 00:00 on the first day to 23:59:59 on the last day.
3. The portal groups by employee and calendar date: one row per employee per day that has at least one clocking.
4. The portal writes the columns in order — `EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected` — with `EmployeeId` the AD sAMAccountName from the authenticated session of the employee concerned, `Date` ISO 8601, times 24-hour HH:mm without seconds, `HoursWorked` two-decimal hours computed from the recorded times, `Corrected` Y when HR corrected or inserted a clocking of that day.
5. HR downloads the file.

**Alternatives**

- **A1 — a day has a clock-in but no clock-out.** The row is still exported, with `ClockOut` and `HoursWorked` empty — a zero would assert the employee worked no hours (FR-009).
- **A2 — a day has no clocking at all.** No row is produced; the portal records clockings, not absences.
- **A3 — the employee has no worker category.** The `WorkerCategory` cell is empty (CON-005).
- **A4 — the day's clocking was corrected or inserted by HR.** `Corrected` is Y and the corrected times are the values exported; the audit record holds who, when, previous value and reason (CON-002, NFR-003).

### Use cases outlined for Elaboration

| UC | Actor goal, one line | Key declared rules it must honour |
|---|---|---|
| UC-002 Read Internal News | Employee reads news newest first, filters by General / HR / IT / Events, sees the featured item as a banner | FR-002, CON-021, CON-003, NFR-006; reading is one-way — no comments, no reactions; no archive screen (CON-004) |
| UC-003 Publish News Item | HR publishes an item with title, body, date and category so employees see it | FR-003, CON-021, NFR-003 — the publication is audited with who and when |
| UC-004 Edit Published News Item | HR corrects an already-published item so a typo needs no republish | FR-004, NFR-003 — the edit is audited exactly like the publication |
| UC-005 Unpublish News Item | HR hides an item without deleting it; if it was featured it is un-featured and no other item is promoted | FR-005, CON-004, CON-003, NFR-003 |
| UC-006 Feature News Item | HR sets or clears the featured flag, at publish or edit; featuring one un-features the previous; HR may leave none | FR-006, CON-003 |
| UC-008 Assign Worker Category | HR assigns or clears a worker's category from the directory screen — the only write the portal makes about a person | FR-008, CON-005, CON-007, NFR-003, CON-006 — never writes to AD |
| UC-010 View All Employees' Clockings | HR sees all employees' clockings for a month and spots the incomplete day; the view changes nothing | FR-010, NFR-001, NFR-002 — acting on what it shows is UC-011 |
| UC-011 Correct or Insert Clockings | HR corrects a clocking (typically the forgotten clock-out an employee reports) or inserts one never recorded | FR-011, CON-002, CON-001, NFR-003 — HR-only, original never overwritten or deleted, audited with who, when, previous value, reason |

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
