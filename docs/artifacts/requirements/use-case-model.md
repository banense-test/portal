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

### UC-002 Read Internal News

**Primary actor:** Employee (the HR Administrator performs the same use case). **Priority:** Must. **Volatility:** Low.
**Trigger:** the employee opens the news list on the main page.
**Precondition:** the employee is authenticated through Keycloak (SS-01); the corporate network is reachable.
**Postcondition:** the employee has seen the published items newest first with the featured item as a banner; nothing is written and nothing is cached.

**Main flow**

1. The portal reads the published items — an unpublished item never appears (CON-004).
2. The portal shows the featured item as a banner at the top when one is flagged (FR-002); when none is flagged no banner is shown (CON-003).
3. The portal lists the items newest first, each with title, body, date and category.
4. The employee optionally filters by one news category — General, HR, IT, Events (CON-021).
5. The employee reads an item; reading is one-way — no comment and no reaction (FR-002).

**Alternatives**

- **A1 — no item matches the category filter.** The portal shows the empty list; the four category values remain the only filter values.
- **A2 — no item is featured.** No banner appears — HR may un-feature and leave none (CON-003); no item is promoted automatically.
- **A3 — the corporate network is unreachable.** The portal shows the no-connection message; nothing is cached locally (AC-005). The news requires the network.
- **A4 — an item was unpublished.** It is absent from the list; there is no archive screen and no second place a reader could find it (CON-004).

```plantuml
@startuml
title UC-002 Read Internal News — the news list, the featured banner and the category filter

|Employee|
start
:Open the news list from the main page\n(already signed in via Keycloak — SS-01);

if (Corporate network reachable?) then (no — AC-005)
  |Portal|
  :Show the no-connection message —\nnothing is cached locally (AC-005);
  |Employee|
  :News unavailable until the network returns;
  stop
else (yes)
  |Portal|
  :Read the published news items;
endif

if (Is an item featured?) then (yes)
  |Portal|
  :Show the featured item as a banner at the top (FR-002);
else (no)
  |Portal|
  :Show no banner — HR may leave none featured (CON-003);
endif

|Portal|
:List the published items newest first,\neach with title, body, date and category;
note right
  CON-004: an unpublished item never appears.
  There is no archive screen — the list newest
  first plus the category filter is enough
end note

|Employee|
:Optionally filter by one news category\n(General, HR, IT, Events — CON-021);

|Portal|
if (Does any item match the filter?) then (yes)
  :Show the matching items;
  |Employee|
  :Read an item — no comment and no reaction (FR-002);
else (no)
  |Portal|
  :Show the empty list;
endif

|Employee|
:Leave the page — nothing was written;
stop

legend right
  FR-002 read internal news, sorted by date, category filter, featured banner
  CON-003 at most one item featured; featuring is manual only
  CON-004 unpublishing hides, never deletes
  CON-021 news category is a closed list of four values
endlegend
@enduml
```

### UC-003 Publish News Item

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** Low.
**Trigger:** HR opens the publish form and submits a new item.
**Precondition:** the caller is a member of the HR AD group (NFR-005, SS-02).
**Postcondition:** the item is stored as published, the audit record carries author and timestamp, and employees see it in UC-002.

**Main flow**

1. HR enters the title, body and date and picks the category from the closed list General, HR, IT, Events (CON-021).
2. HR optionally sets the featured flag on the same form (UC-006).
3. The portal validates the required fields and that the category is one of the four declared values.
4. The portal stores the item as published.
5. The portal writes the audit record — author, timestamp (NFR-003, SS-03).

**Alternatives**

- **A1 — the featured flag is set and another item is currently featured.** The previous item is un-featured in the same action, so at most one item is featured at any moment (CON-003).
- **A2 — the caller is not in the HR AD group.** The portal refuses server-side; nothing is stored and nothing is audited (SS-02).
- **A3 — a required field is missing, or the category is not one of the four declared values.** The portal refuses; nothing is stored and nothing is audited — no fifth category value is possible without a Change Request (CON-021).
- **A4 — the featured flag is left unset.** The item publishes without a banner; no criterion promotes it later (CON-003).

```plantuml
@startuml
title UC-003 Publish News Item — publish, audit and the featured invariant

|HR Administrator|
start
:Open the publish form (already signed in — SS-01);

if (Is the caller in the HR AD group?) then (no)
  |Portal|
  :Refuse server-side — only HR publishes (SS-02);
  stop
else (yes)
endif

|HR Administrator|
:Enter title, body and date;
:Pick the category from the closed list\n(General, HR, IT, Events — CON-021);
:Optionally set the featured flag (UC-006);

|Portal|
if (Title, body and category present,\nand the category is one of the four?) then (no)
  |Portal|
  :Refuse — nothing stored, nothing audited;
  stop
else (yes)
endif

if (Featured flag set?) then (yes)
  |Portal|
  :Un-feature the previously featured item\nin the same action (CON-003);
else (no)
endif

:Store the item as published;
:Write the audit record — author, timestamp (SS-03);

|Employee|
:See the item on the main page (UC-002);
stop

legend right
  FR-003 publish a news item; publication is audited (who, when)
  CON-003 at most one item featured; featuring is manual only
  CON-021 news category closed list of four values
  SS-03 audit record, read from the database — no in-portal audit view
endlegend
@enduml
```

### UC-004 Edit Published News Item

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** Low.
**Trigger:** HR opens a published item for editing and saves a correction.
**Precondition:** the caller is a member of the HR AD group (SS-02); the item is published.
**Postcondition:** the corrected content is stored and visible to employees, and the edit is audited with author and timestamp exactly like the publication.

**Main flow**

1. HR opens a published item and changes title, body, date, category or the featured flag (UC-006).
2. The portal validates the edited values, including the category against the closed list (CON-021).
3. The portal stores the corrected item.
4. The portal writes the audit record — author, timestamp (NFR-003, SS-03).
5. Employees see the corrected content in UC-002 — a typo never forces a republish (FR-004).

**Alternatives**

- **A1 — the featured flag is newly set on this edit.** The previously featured item is un-featured in the same action (CON-003).
- **A2 — the caller is not in the HR AD group.** The portal refuses server-side; nothing is stored and nothing is audited (SS-02).
- **A3 — the edited category is not one of the four declared values, or a required field would become empty.** The portal refuses; the item keeps its previous content.
- **A4 — the item is not published.** There is nothing to edit: an unpublished item is hidden, never deleted, and is not republished by an edit (CON-004).

```plantuml
@startuml
title UC-004 Edit Published News Item — a correction that keeps the audit trail whole

|HR Administrator|
start
:Open a published news item for editing (HR AD group — SS-02);

|Portal|
if (Caller in the HR AD group?) then (no)
  :Refuse server-side (SS-02);
  stop
else (yes)
endif

if (Is the item published?) then (no)
  |Portal|
  :Not editable as published —\nan unpublished item is hidden, not deleted (CON-004);
  stop
else (yes)
endif

|HR Administrator|
:Change title, body, date, category\nor the featured flag (UC-006);
note right
  FR-004: a typo never forces a republish
end note

|Portal|
if (Edited value valid — category in the closed list?) then (no)
  :Refuse — nothing stored, nothing audited (CON-021);
  stop
else (yes)
endif

if (Featured flag newly set?) then (yes)
  :Un-feature the previously featured item\nin the same action (CON-003);
else (no)
endif

:Store the corrected item;
:Write the audit record — author, timestamp (SS-03);
note right
  NFR-003: the edit is audited exactly like the
  publication, so the trail records what
  employees actually read
end note

|Employee|
:See the corrected item (UC-002);
stop

legend right
  FR-004 edit a published item; the edit is audited like the publication
  CON-003 at most one featured item; manual only
  CON-004 unpublish hides, never deletes
  NFR-003 audit content: author and timestamp
endlegend
@enduml
```

### UC-005 Unpublish News Item

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** Low.
**Trigger:** HR unpublishes a published news item.
**Precondition:** the caller is a member of the HR AD group (SS-02); the item is published.
**Postcondition:** the item is hidden from employees and still exists — the record is never deleted; if it was featured it is un-featured and no other item is promoted; the unpublish is audited with author and timestamp.

**Main flow**

1. HR chooses a published item and unpublishes it.
2. The portal marks the item unpublished — it is hidden from the news list.
3. The portal writes the audit record — author, timestamp (NFR-003, SS-03).
4. Employees no longer see the item in UC-002.

**Alternatives**

- **A1 — the item was the featured one.** The portal clears the featured flag in the same action and promotes no other item (CON-003); the banner simply does not appear.
- **A2 — the caller is not in the HR AD group.** The portal refuses server-side (SS-02).
- **A3 — the item is already unpublished.** Nothing changes and no second audit record is written.

**Rules this use case must not break**

- The record is never deleted — deletion would destroy the audit trail (CON-004). There is no hard delete and no archive screen.
- At most one item is featured wherever the change comes from, not only in the form HR happens to use (CON-003).

```plantuml
@startuml
title UC-005 Unpublish News Item — hide, never delete; the featured invariant holds

|HR Administrator|
start
:Choose a published news item and unpublish it\n(HR AD group — SS-02);

|Portal|
if (Caller in the HR AD group?) then (no)
  :Refuse server-side (SS-02);
  stop
else (yes)
endif

if (Was the item the featured one?) then (yes)
  :Clear the featured flag —\nno other item is promoted (CON-003, FR-005);
else (no)
endif

:Mark the item unpublished — it is hidden from the news list;
note right
  CON-004: the record is never deleted.
  Deletion would destroy the audit trail.
  There is no archive screen and no hard delete
end note

:Write the audit record — author, timestamp (SS-03);

|Employee|
:No longer sees the item in UC-002;
note right
  If the item was featured the banner
  simply does not appear — HR may leave none (CON-003)
end note
stop

legend right
  FR-005 unpublish hides the item, never deletes it
  CON-003 unpublishing the featured item un-features it, promotes nothing
  CON-004 no archive, no deletion
  NFR-003 who unpublished, when
endlegend
@enduml
```

### UC-006 Feature News Item

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** Medium.
**Trigger:** HR sets or clears the featured flag, when publishing (UC-003) or when editing (UC-004).
**Precondition:** the caller is a member of the HR AD group (SS-02); the item is being published or edited.
**Postcondition:** the flag has the value HR chose, at most one item is featured, and no item was promoted by any rule of the portal's own.

**Main flow**

1. HR sets or clears the featured flag on the item's form.
2. The portal reads the currently featured item.
3. When the flag is set and another item is featured, the portal un-features that item in the same action so the at-most-one invariant holds (CON-003).
4. The portal stores the flag on the item.
5. Employees see the item as the banner at the top of the news list (UC-002, FR-002).

**Alternatives**

- **A1 — HR clears the flag.** No replacement is chosen; the banner does not appear (CON-003).
- **A2 — no item is featured at all.** A valid state: the news list renders without a banner.
- **A3 — the caller is not in the HR AD group.** The portal refuses server-side (SS-02).
- **A4 — the item is unpublished while featured.** Unpublishing un-features it and promotes nothing (UC-005, CON-003).

**Rules this use case must not break**

Featuring is a manual flag only — no criterion, date or rule promotes an item by itself (CON-003). The invariant is enforced where the change is made, not only in the form HR happens to use, so two concurrent featuring actions cannot leave two items featured.

```plantuml
@startuml
title UC-006 Feature News Item — the manual flag, the at-most-one invariant and the empty banner

|HR Administrator|
start
:Set or clear the featured flag —\nwhen publishing (UC-003) or editing (UC-004)\n(HR AD group — SS-02);

|Portal|
:Read the current featured item;
note right
  CON-003: featuring is manual only.
  No criterion, date or rule promotes an item by itself
end note

if (Is the flag being set or cleared?) then (set)
  if (Another item is currently featured?) then (yes)
    :Un-feature that item in the same action\n(CON-003 — at most one featured at any moment);
  else (no)
  endif
  :Set the flag on this item, in the same transaction\nas the un-feature — the invariant holds\nwherever the change comes from;
  |Employee|
  :Sees this item as the banner at the top of the\nnews list (UC-002, FR-002);
else (clear)
  |Portal|
  :Clear the flag — no replacement is chosen (CON-003);
  |Employee|
  :Sees no banner — HR may leave none featured;
endif

stop

legend right
  FR-006 HR sets or clears the featured flag manually
  CON-003 at most one featured item at any moment;
          featuring one un-features the previous;
          unpublishing the featured item un-features it
  FR-002 the featured item appears with a banner at the top
endlegend
@enduml
```

### UC-008 Assign Worker Category

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** Low.
**Trigger:** HR assigns or clears a worker's category from the entry on the directory screen.
**Precondition:** the caller is a member of the HR AD group (SS-02); the worker exists in Active Directory and was found through UC-007.
**Postcondition:** the two-column link AD user id → category holds the chosen value or no link at all, the change is audited with author and timestamp, and nothing was written to Active Directory.

**Main flow**

1. HR finds the worker on the directory screen (UC-007 — HR uses the same search).
2. HR chooses a category from the closed list or clears the current one.
3. The portal validates the value against the four declared categories — Full-time, Part-time, Contractor, Intern (CON-005).
4. The portal writes the two-column link AD user id → category, or removes the link on a clear (CON-007).
5. The portal writes the audit record — author, timestamp (NFR-003, SS-03).

**Alternatives**

- **A1 — HR clears the category.** The link is removed; the employee still appears in the directory and in the export with the field blank — no default value is invented (CON-005).
- **A2 — the caller is not in the HR AD group.** The portal refuses server-side (SS-02).
- **A3 — a value outside the four declared categories is submitted.** The portal refuses: there is no fifth value without a Change Request and no screen creates or renames one (CON-005).
- **A4 — the worker has no category yet.** The link is created on the first assignment; at most one category exists per worker.

**Rules this use case must not break**

This is the only write the portal makes about a person, and it writes only to the portal's own link — nothing is written to Active Directory (CON-006). The category is descriptive only: it never drives access control (CON-005, NFR-005); it is used in the directory column that filters it and in the CSV export column, and nowhere else.

```plantuml
@startuml
title UC-008 Assign Worker Category — the one write the portal makes about a person

|HR Administrator|
start
:Find the worker on the directory screen\n(UC-007 — HR uses the same search);
:Choose a category from the closed list or clear it;

|Portal|
if (Caller in the HR AD group?) then (no)
  :Refuse server-side — only HR manages categories (SS-02, SS-03);
  stop
else (yes)
endif

if (Chosen value in {Full-time, Part-time, Contractor, Intern}\nor a clear?) then (no)
  :Refuse — no fifth value, no invented default (CON-005);
  stop
else (yes)
endif

:Write the two-column link — AD user id to category —\nor remove the link on a clear (CON-007);
note right
  The portal owns exactly one person field.
  Nothing is written to Active Directory (CON-006)
end note

:Write the audit record — author, timestamp (SS-03);

|Employee|
:Sees the category in the directory entry (UC-007)\nand as the WorkerCategory column of the export (UC-009);
note right
  Descriptive only — the category never drives
  access control (CON-005, NFR-005)
end note
stop

legend right
  FR-008 HR assigns or clears a worker's category from the directory screen
  CON-005 closed list of four; at most one category; may be empty; no default
  CON-007 stored as a two-column link AD user id to category
  NFR-003 who changed a worker's category, when
endlegend
@enduml
```

### UC-010 View All Employees' Clockings

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** Medium.
**Trigger:** HR opens the clocking overview and chooses a calendar month.
**Precondition:** the caller is a member of the HR AD group (SS-02).
**Postcondition:** HR has seen every employee's clockings for the chosen month, one row per employee per day that has at least one clocking; nothing in the database has been modified.

**Main flow**

1. HR chooses the calendar month to view.
2. The portal reads every employee's clockings for that month, calendar days evaluated in Europe/Madrid and times displayed in Europe/Madrid (CON-008).
3. The portal groups by employee and calendar date — at most one clocking pair per employee per calendar day (CON-001).
4. The portal shows, per employee per day, the clock-in and clock-out times and whether the day is complete.
5. HR spots the incomplete day — the outcome of this view (FR-010).

**Alternatives**

- **A1 — a day has no clock-out.** It shows as incomplete for that calendar date; a clocking still open at midnight never carries into the next day (CON-001). Acting on it is UC-011; the view itself changes nothing.
- **A2 — a day has no clocking at all.** No row appears for either the employee or the day — the portal records clockings, not absences (FR-009).
- **A3 — the caller is not in the HR AD group.** The portal refuses server-side (SS-02).
- **A4 — the month is empty.** HR sees an empty overview; the CSV export of that month produces a header row and no data rows.

**Rules this use case must not break**

The view changes nothing: it is the surface from which HR runs the export (UC-009) and the correction (UC-011), each of which is its own use case. No correction is reachable from this screen without UC-011's audited path (CON-002).

```plantuml
@startuml
title UC-010 View All Employees' Clockings — the oversight surface that changes nothing

|HR Administrator|
start
:Open the clocking overview and choose the month\n(HR AD group — SS-02);

|Portal|
if (Caller in the HR AD group?) then (no)
  :Refuse server-side (SS-02);
  stop
else (yes)
endif

:Read every employee's clockings for the chosen month,\ncalendar days evaluated in Europe/Madrid (CON-008);
:Group by employee and calendar date —\none pair per employee per day (CON-001);

|HR Administrator|
:See, per employee per day, the clock-in and clock-out\ntimes and whether the day is complete;
note right
  A day with no clocking shows no row —
  the portal records clockings, not absences (FR-009)
end note

if (Does any day lack a clock-out?) then (yes)
  |HR Administrator|
  :Spot the incomplete day — the outcome of this view;
  note right
    CON-001: a clocking still open at midnight is an
    incomplete day for that date; it never carries
    into the next day
  end note
  :Act on it under UC-011 — this view changes nothing;
else (no)
  |HR Administrator|
  :All days complete;
endif

|HR Administrator|
:Optionally export the month under UC-009;
stop

legend right
  FR-010 HR views all employees' clockings; the view changes nothing
  CON-001 at most one clocking pair per employee per calendar day
  CON-008 clockings stored in UTC, displayed in Europe/Madrid
  NFR-002 viewed during extended working hours, Mon-Fri 07:00-19:00
endlegend
@enduml
```

### UC-011 Correct or Insert Clockings

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** Medium.
**Trigger:** HR corrects a clocking — typically the clock-out an employee forgot and reported — or inserts a clocking that was never recorded.
**Precondition:** the caller is a member of the HR AD group (SS-02, SS-12); the employee and the calendar date are identified.
**Postcondition:** the incomplete day is a complete, true record for the monthly export; the original record is still present and never overwritten in place; the audit record holds who, when, the previous value and the free-text reason; the day exports with `Corrected` = Y.

**Main flow**

1. HR picks the employee and the calendar date — the incomplete day seen in UC-010, or the one an employee reported to HR (FR-001, CON-002).
2. HR chooses correct or insert and enters the times.
3. The portal validates that the times belong to that single calendar day in Europe/Madrid and that the day would not hold a second pair (CON-001).
4. HR enters the free-text reason that the audit record must carry (CON-002).
5. The portal records the correction as a new fact — the original record is never overwritten in place and never deleted.
6. The portal writes the audit record — who, when, previous value, free-text reason (NFR-003, SS-03).
7. The portal marks the day as corrected so the export states `Corrected` = Y (SS-07).

**Alternatives**

- **A1 — the employee has no self-service path.** The employee who forgot to clock out asks HR; there is no self-service correction screen (CON-002, SS-12). The request reaches HR outside the portal and HR performs the correction here.
- **A2 — the caller is not in the HR AD group.** The portal refuses server-side (SS-02, SS-12).
- **A3 — a day already has a complete pair.** The portal refuses a second pair (CON-001); a needed change to the existing pair is made as a correction that keeps the original.
- **A4 — the requested time would cross midnight.** The portal refuses: Cuba Corp runs no shift spanning a date boundary (CON-001).
- **A5 — the reason is empty.** The portal refuses — the free-text reason is part of the audit record (CON-002, NFR-003).
- **A6 — an insertion for a day that had no clocking at all.** Allowed, and the day then has a row in the export; a day with no clocking at all still produces no row (SS-07).

```plantuml
@startuml
title UC-011 Correct or Insert Clockings — HR-only, original never overwritten, audited with previous value and reason

|HR Administrator|
start
:Pick an employee and a calendar date\n(the incomplete day seen in UC-010, or the one an\nemployee reported — FR-001, CON-002);

|Portal|
if (Caller in the HR AD group?) then (no)
  :Refuse server-side — there is no self-service\ncorrection screen for employees (SS-02, SS-12);
  stop
else (yes)
endif

if (Is the date a single calendar day in Europe/Madrid?) then (no)
  :Refuse — no pair crosses midnight (CON-001);
  stop
else (yes)
endif

|HR Administrator|
:Choose correct or insert, and enter the times;

|Portal|
if (Times valid for that date,\nand the day would not hold a second pair?) then (no)
  :Refuse — one pair per employee per day (CON-001);
  stop
else (yes)
endif

|HR Administrator|
:Enter the free-text reason;
note right
  CON-002: the reason is mandatory —
  it is part of the audit record
end note

|Portal|
:Record the correction as a NEW fact —\nthe original record is never overwritten in place\nand never deleted (CON-002);
:Write the audit record — who, when,\nprevious value, free-text reason (SS-03);
note right
  NFR-003: the only audited event that also
  carries a previous value and a reason
end note
:Mark the day as corrected for the export (SS-07);

|Employee|
:Sees the corrected day in own current-month history (UC-001);
|HR Administrator|
:Sees the corrected day in UC-010 and exports it with\nCorrected = Y under UC-009;
stop

legend right
  FR-011 HR corrects or inserts a clocking
  CON-002 HR only; original never overwritten or deleted; audited with reason
  CON-001 one pair per employee per calendar day; no pair crosses midnight
  SS-07 Corrected = Y when HR corrected or inserted any clocking of that day
endlegend
@enduml
```

### Use cases and the mechanisms they include

Every use case includes SS-01 corporate SSO (NFR-004); the mechanism dependencies of the whole model are drawn in the Supplementary Specification, where the `<<include>>` edges are declared.

| UC | Mechanisms it includes |
|---|---|
| UC-001 | SS-01, SS-04, SS-08 |
| UC-002 | SS-01, SS-05, SS-06, SS-11 |
| UC-003 | SS-01, SS-02, SS-03, SS-05, SS-06 |
| UC-004 | SS-01, SS-02, SS-03, SS-05, SS-06 |
| UC-005 | SS-01, SS-02, SS-03, SS-06 |
| UC-006 | SS-01, SS-02, SS-06 |
| UC-007 | SS-01, SS-05, SS-09, SS-11 |
| UC-008 | SS-01, SS-02, SS-03, SS-05, SS-09 |
| UC-009 | SS-01, SS-02, SS-04, SS-05, SS-07, SS-09 |
| UC-010 | SS-01, SS-02, SS-04 |
| UC-011 | SS-01, SS-02, SS-03, SS-04, SS-12 |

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
