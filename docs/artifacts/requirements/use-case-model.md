## Document Control
- Phase: Construction
- Status: Draft — Construction iteration 2
- Milestone Target: Initial Operational Capability (IOC)
## Use-Case Diagram
```plantuml
@startuml
title Portal — Use-Case Model: system boundary, actors, use cases and their volatility

left to right direction
skinparam packageStyle rectangle

actor "Employee\nSTK-004" as EMP
actor "HR Administrator\nHR AD group — NFR-005" as HR
actor "Keycloak\nOIDC identity provider\nissues the session claim — CON-014" as KC
actor "Active Directory\nLDAP read of the six fields — CON-006" as AD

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
  NFR-005: the AD group claim carried by this session is the
  only source of the HR/employee level — the portal performs
  no LDAP group-membership read (SS-02).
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
| **Keycloak** | Supporting, external system | The company's internal OIDC identity provider, federating Active Directory (NFR-004, CON-014); operated by STK-003 | Participates in every use case through the authentication step; internal to the corporate network, not installed by this project. Carries the AD group claim that states the caller's level (HR or employee) |
| **Active Directory** | Supporting, external system | Holds the six non-category employee fields (CON-006); operated by STK-003; never modified by the portal | Read over LDAP by UC-007 and UC-008 for the six fields only. Its group membership reaches the portal through Keycloak's session claim, not through an LDAP read by the portal (NFR-005) |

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
Eleven use cases, one block each, all eleven specified to Elaboration detail — trigger, precondition and postcondition, main flow, alternatives, exception paths, a concrete scenario walk, quantified acceptance points and the activity diagrams that carry the flow. Volatility is marked per use case, for the architect's decomposition: High on UC-001, UC-007 and UC-009; Medium on UC-006, UC-010 and UC-011; Low on the rest.

### UC-001 Clock In and Clock Out

**Primary actor:** Employee. **Priority:** Must. **Volatility:** High.
**Trigger:** the employee opens the clocking page and presses the button for their current status.
**Precondition:** the employee is authenticated through Keycloak (SS-01) and identified by AD sAMAccountName in the session.
**Postcondition:** exactly one clocking for the press exists for the employee's calendar day in Europe/Madrid; the employee has seen a confirmation carrying the recorded time; a duplicate of the same press produced no second clocking.

**Main flow**

1. The portal reads the employee's clocking status for today — calendar day in Europe/Madrid (SS-04, CON-008) — and shows the one button matching it: Clock In when no pair is open, Clock Out when one is open (CON-001).
2. The employee presses it; the page-level script stamps the moment of the press and generates one idempotency key for that press (SS-08, AC-005, CON-012).
3. The script POSTs the clocking with the client timestamp and the key.
4. The portal stores the clocking in UTC against that employee's Madrid calendar day and answers with the recorded time.
5. The employee sees the confirmation with the time displayed in Europe/Madrid — within 1 second of the press (NFR-001).
6. The employee opens their current-month history and sees the month's clockings, including any day HR corrected (UC-011).

**Alternatives**

- **A1 — the employee already has a complete pair today.** No second pair can exist (CON-001); the button shows the completed day and a press is refused — no second clocking is stored.
- **A2 — the corporate network is down at press time (AC-005).** The press is held in localStorage and the POST retried for up to 5 minutes with the original client timestamp; a retry carrying a key already seen returns the time the first attempt produced and stores nothing further. Beyond 5 minutes the employee reports the clocking to HR (SS-12).
- **A3 — the clock-out is never made.** The day stays open; at midnight it is fixed as an incomplete day for that calendar date — no pair crosses midnight (CON-001). It surfaces in UC-010 and is resolved by HR under UC-011; the employee has no self-service correction screen (CON-002, SS-12).
- **A4 — the employee presses twice in a row (double submit or retry).** The two presses carry one idempotency key: the second POST returns the first recorded time and writes no second clocking (SS-08).
- **A5 — the session is no longer authenticated.** The request is refused by SS-01; no clocking is stored.

**Exception paths**

| Path | Portal response | Left behind |
|---|---|---|
| The clocking POST is refused by authorization (SS-01, SS-02) | the press is not stored; the employee is asked to sign in again | no clocking, no audit record |
| A Clock Out press arrives with no clock-in recorded for today | refused — there is no open pair to close (CON-001) | no clocking |
| The 5-minute retry window expires | the browser stops retrying and tells the employee to report the clocking to HR (AC-005) | the browser holds no stale press |

**Scenario walk — concrete cases**

| # | Employee | Situation | Expected outcome |
|---|---|---|---|
| 1 | Ana, office Madrid, 08:02 | First press of the day; network healthy | Clock-in stored at 08:02 (stored in UTC, shown as 08:02); confirmation within 1 s |
| 2 | Ana, 17:03 | Second press; network dropped for 90 s at 17:03 | Press held in localStorage; POST retried at 17:04:30 carrying the 17:03 timestamp; stored as 17:03, not 17:04 |
| 3 | Ana, 17:03 | The retry is submitted twice (browser redelivery) | One clocking row; both responses carry 17:03 |
| 4 | Luis, office Valencia | Clocks in 08:10, leaves without clocking out | Day stays open, fixed incomplete at midnight for that date; HR sees it in UC-010 and corrects under UC-011 with a reason |
| 5 | Marta, office Sevilla, 23:58 | Presses Clock Out at 23:58 after a 23:55 clock-in | Both belong to that one calendar date; the pair never crosses midnight (CON-001) |

**Quantified acceptance points**

| Point | Threshold | Source |
|---|---|---|
| Clocking press to confirmation | under 1 second | NFR-001 |
| Retry window after a network loss | up to 5 minutes, the recorded time being the press time | AC-005, SS-08 |
| Duplicate rejection | a repeated idempotency key stores no second clocking | AC-005, SS-08 |
| Pairs per employee per calendar day | at most 1; none crossing midnight | CON-001 |
| Audit record on the ordinary press | none — the stored clocking row already carries who and when | SS-03 |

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

```plantuml
@startuml
title UC-001 — the clocking press, the AC-005 retry and the idempotency boundary

actor "Employee" as EMP
boundary "Clocking page\nRazor Pages + one page-level script (CON-012)" as PAGE
control "Clocking endpoint\nREST API, .NET 10 (CON-011)" as API
database "PostgreSQL 18\nclockings (CON-013)" as DB

EMP -> PAGE : open the clocking page
PAGE -> API : GET today's clocking status
API -> DB : read today's record for the sAMAccountName in the session
DB --> API : none | clock-in only | complete pair
API --> PAGE : status
PAGE --> EMP : the one button matching the status (CON-001)

EMP -> PAGE : press the button
note right of PAGE
  The script stamps the moment of the press and generates
  one idempotency key for THIS press (SS-08). The press stays
  in localStorage until the server answers.
end note
PAGE -> API : POST clocking { clientTimestamp, idempotencyKey }

alt server reachable, key not seen before
  API -> DB : store the clocking in UTC against the employee's\nMadrid calendar day (CON-008, SS-04)
  DB --> API : stored
  API --> PAGE : created — the recorded time
  PAGE --> EMP : confirmation, time in Europe/Madrid (NFR-001 under 1 s)
else server reachable, key already seen — a retry or a double submit
  API -> DB : look the key up
  DB --> API : the record that key produced
  API --> PAGE : the same recorded time — no second clocking
  note right of API
    AC-005: a duplicate press is a no-op. One action, one queue,
    one entity — there is nothing to reconcile.
  end note
  PAGE --> EMP : confirmation — the same time as the first answer
else server unreachable — corporate network down
  PAGE -> PAGE : keep the press in localStorage,\nretry the POST for up to 5 minutes
  note right of PAGE
    The timestamp is never rewritten on retry: the recorded time stays
    the moment the employee pressed the button. Beyond 5 minutes the
    employee reports it to HR (SS-12).
  end note
  PAGE --> EMP : no confirmation until the POST answers
end

EMP -> PAGE : open own current-month history
PAGE -> API : GET own clockings for the current month
API -> DB : read this employee's month
DB --> API : clockings, stored in UTC
API --> PAGE : times in Europe/Madrid (CON-008)
PAGE --> EMP : the month's clockings, including any HR correction
@enduml
```

### UC-007 Search Employee Directory

**Primary actor:** Employee (the HR Administrator performs the same use case; the category write is UC-008).
**Priority:** Must. **Volatility:** High.
**Trigger:** the employee enters a name, department or office, optionally picks a worker category.
**Precondition:** the employee is authenticated (SS-01); Active Directory is reachable over LDAP.
**Postcondition:** the employee sees the matching colleagues with name, job title, department, office, email, extension and worker category. Nothing is written and nothing is cached — the portal holds no local copy of the six AD fields (CON-006).

**Main flow**

1. The employee submits a search — a name, a department or an office — optionally with a worker category filter (FR-007).
2. The portal reads the six AD-owned fields over LDAP and matches the entries on the submitted criteria (CON-006).
3. The portal joins each entry by AD user id to the portal's own worker-category link (CON-007).
4. The portal applies the category filter when one was given — an entry with no category never matches a filter (CON-005).
5. The portal renders the list; each entry carries the six fields and its category, the category column also acting as the filter (FR-007).

**Alternatives**

- **A1 — an AD entry has an empty job title or extension (R001).** The field renders empty; no default is invented. The same holds for a worker with no category: the entry appears with the column blank (CON-005).
- **A2 — LDAP is unreachable, or the corporate network is down.** The page shows the no-connection message; nothing is cached locally, so there is no stale copy to serve (AC-005).
- **A3 — the category filter is applied and a colleague has no category.** That entry is excluded from the filtered result; unfiltered it appears with a blank category column (CON-005).
- **A4 — the criteria match no entry.** The empty result list is shown; the four category values remain the only filter values.
- **A5 — a category filter is applied with no text criterion.** The filter alone is a search: every entry whose category matches is listed (FR-007 — the category also filters the directory).
- **A6 — no criterion and no filter are given.** `[RECOMMENDATION — requires CR]` The declared scope settles only the three search criteria and the category filter; what an empty search returns — the whole directory or nothing — is a stakeholder decision, not one this specification takes.

**Exception paths**

| Path | Portal response | Left behind |
|---|---|---|
| The LDAP read times out or fails | the no-connection message; a retry re-reads AD (AC-005) | no cached directory page, no partial list |
| The session is no longer authenticated (SS-01) | the request is refused; the page asks to sign in again | no directory data rendered |
| An AD entry carries an attribute the portal does not map | the entry shows the six declared fields only | no employee field beyond the declared six plus category |

**Scenario walk — concrete cases**

| # | Employee searching | Situation | Expected outcome |
|---|---|---|---|
| 1 | Ana, office Madrid | Searches "Bermúdez" by name | Entry shows name, job title, department, office, email, extension and category; phone and email found inside 10 seconds (AC-003) |
| 2 | Ana | Filters by worker category "Contractor" with no text criterion | Every entry whose category is Contractor; interns and uncategorised colleagues are not listed |
| 3 | Luis, office Valencia | Searches by department "Finance" | Entries of that department across all three offices; an entry with an empty extension shows the field blank (R001) |
| 4 | Marta, office Sevilla | Searches while the network is down | The no-connection message; no cached list is shown (AC-005) |
| 5 | Ana | Searches a colleague with no worker category | The entry appears with the category column blank — no default invented (CON-005) |

**Quantified acceptance points**

| Point | Threshold | Source |
|---|---|---|
| Time to find a colleague's phone or email | under 10 seconds, from the directory page | AC-003 |
| Page load for a directory search | under 3 seconds, full page as the employee experiences it | NFR-001 |
| Fields shown per entry | exactly the six AD fields plus the worker category — no private personal information | FR-007, CON-006 |
| Employee fields editable in the portal | none — read-only from AD | CON-006 |
| Cached copy of the directory | none | AC-005, SS-11 |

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

```plantuml
@startuml
title UC-007 Search Employee Directory — criteria, the LDAP read and the category link

|Employee|
start
:Open the directory page (already signed in — SS-01);

if (LDAP reachable and portal reachable?) then (no — AC-005)
  |Portal|
  :Show the no-connection message —\nnothing is cached locally (AC-005);
  stop
else (yes)
endif

|Employee|
:Enter a name, department or office,\nand optionally pick a worker category;

|Portal|
:Read the six AD-owned fields over LDAP —\nname, job title, department, office, email, extension (CON-006);
:Join each entry by AD user id to the portal's own\nworker-category link (CON-007);

if (A category filter was applied?) then (yes)
  :Keep only entries whose category matches —\nan entry with no category never matches (CON-005);
else (no)
  :Apply no category filter;
endif

if (Any entry matches?) then (no)
  :Show the empty result list — no match for these criteria;
  stop
else (yes)
endif

:Render each entry with the six fields and its category —\nan empty job title or extension renders empty, no default invented (R001, CON-005);
|Employee|
:Find the colleague's phone and email (AC-003 — under 10 seconds);
note right
  Nothing is written and nothing is cached:
  the portal keeps no local copy of the six fields (CON-006)
end note
stop

legend right
  FR-007 search by name, department or office, six READ-ONLY AD fields plus category
  CON-005 the category column also filters the directory
  R001 AD job title or extension may be empty
  AC-003 find a colleague's phone or email in under 10 seconds
endlegend
@enduml
```

### UC-009 Export Monthly Clocking CSV

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** High.
**Trigger:** HR asks for the export of one calendar month.
**Precondition:** the caller is a member of the HR AD group (SS-02); the month is identified — a calendar month of a named year.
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
- **A8 — the request carries no month, or a month and year pair that is not a calendar month (a month outside 1–12, or a year that is absent or not a four-digit year).** The portal refuses inline on the screen that raised the request: nothing is read and no file is produced, the page stays rendered with the refusal in place. This is the same inline refusal pattern as A7 — no new screen, no partial download, and never an unhandled error.

**Exception paths**

| Path | Portal response | Left behind |
|---|---|---|
| The caller is not in the HR AD group (SS-02) | refused server-side; nothing is read and nothing is exported | no file, no partial download |
| The month parameter is absent, or is not a calendar month (A8) | refused inline on the screen that raised it; nothing is read, no file is produced | the page stays rendered; no partial download; no unhandled error |
| LDAP fails mid-export | the no-connection state; no partial file is produced | no half-written file |
| The month window holds no clocking | the header-row-only file (A5) | nothing modified |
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
| 7 | June 2026 | An export is requested with a month and no year, or with month 13 | Refused inline on the screen that raised it — nothing read, no file produced, the page stays rendered; no unhandled error |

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
| Absent or invalid month parameter | refused inline on the screen that raised it — nothing read, no file produced, never surfaced as an unhandled error | FR-009, SS-07 |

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

if (Is the month a valid calendar month?) then (no)
  :Refuse inline on the screen that raised it —\nthe page stays rendered, nothing is read,\nno file is produced;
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
  FR-009 the CSV contract — one calendar month per export
  SS-07 column order, formats, Madrid month window
  CON-009 EmployeeId is the sAMAccountName, no mapping table
  CON-005 worker category may be empty
  CON-006 FullName lives in AD — no local copy
  A request without a valid calendar month is refused inline
  on the screen that raised it, like the no-connection state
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
  API -> API : validate the month is a calendar month (A8)
  alt month absent or not a calendar month
    API --> PAGE : inline refusal — nothing read, no file produced
    PAGE --> HR : the page stays rendered, refusal in place
  else valid month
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
end
@enduml
```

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

**Exception paths**

| Path | Portal response | Left behind |
|---|---|---|
| The session is no longer authenticated (SS-01) | the request is refused; the page asks the employee to sign in again | no news content rendered, nothing cached |
| The network drops between opening the list and filtering it | the no-connection message replaces the list; nothing is cached, so no stale copy is served (AC-005, SS-11) | no local copy of any item |
| A category outside the four declared values is submitted (CON-021) | refused as a filter value; the list still renders over the four declared values | nothing written; no fifth filter value is accepted |
| The employee attempts to write — a comment or a reaction (FR-002) | no such control exists on any screen | nothing written |

**Scenario walk — concrete cases**

| # | Reader | Situation | Expected outcome |
|---|---|---|---|
| 1 | Ana, office Madrid | Opens the news list on a normal working day | The featured item appears as a banner at the top; the list runs newest first; each item shows title, body, date and category |
| 2 | Ana | Filters by category "Events" | Only Events items are listed; the banner still shows the featured item when one is flagged (FR-002) |
| 3 | Luis, office Valencia | Filters by category "IT" while no item carries it | The empty list is shown; the four category values remain the only filter values |
| 4 | Laura, HR Director, on a morning with nothing featured | Opens the news list | No banner appears — HR may un-feature and leave none (CON-003); no item is promoted by a rule of the portal's own |
| 5 | Marta, office Sevilla | Opens the list while the corporate network is down | The no-connection message; no cached list is shown (AC-005) |
| 6 | Ana | Looks for an item HR unpublished yesterday | It is absent from the list and from every other screen — no archive screen exists (CON-004) |

**Quantified acceptance points**

| Point | Threshold | Source |
|---|---|---|
| Page load for the news list | under 3 seconds, full page as the employee experiences it | NFR-001 |
| Items shown | published items only — an unpublished item is never rendered | CON-004 |
| Featured items at any moment | at most 1; 0 is a valid state and renders no banner | CON-003 |
| Filter values offered | exactly the 4 declared news categories — no fifth value | CON-021 |
| Sort order | newest first by date, as declared | FR-002 |
| Writes an employee can make on news | none — no comment, no reaction, no edit | FR-002 |
| Cached copy of the news | none | AC-005, SS-11 |

```plantuml
@startuml
title UC-002 Read Internal News — featured banner, category filter and the failure paths

|Employee|
start
:Open the news list from the main page (already signed in — SS-01);

|Portal|
if (Session authenticated?) then (no — SS-01)
  :Refuse the request — the page asks to sign in again;
  stop
else (yes)
endif

if (Corporate network reachable?) then (no — AC-005)
  :Show the no-connection message —\nnothing is cached locally (SS-11);
  |Employee|
  :News unavailable until the network returns;
  stop
else (yes)
endif

|Portal|
:Read the published items only —\nan unpublished item never appears (CON-004);

if (Is an item featured?) then (yes)
  :Show the featured item as a banner at the top (FR-002);
else (no)
  :Show no banner — HR may leave none featured (CON-003);
endif

:List the items newest first, each with title,\nbody, date and category;
:Offer the category filter over the four declared\nvalues only — General, HR, IT, Events (CON-021);

|Employee|
if (Filter by one category?) then (yes)
  |Portal|
  if (Any published item carries that category?) then (yes)
    :Show the matching items;
  else (no)
    :Show the empty list;
  endif
else (no)
endif

|Employee|
:Read an item — reading is one-way,\nno comment and no reaction (FR-002);
stop

legend right
  FR-002 read internal news: newest first, category filter, featured banner
  CON-003 at most one featured item; featuring is manual only
  CON-004 unpublishing hides, never deletes; no archive screen
  CON-021 news category closed list of four values
  AC-005 the news needs the network; nothing is cached
endlegend
@enduml
```

### UC-003 Publish News Item

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** Low.
**Trigger:** HR opens the publish form and submits a new item.
**Precondition:** the caller is a member of the HR AD group (NFR-005, SS-02).
**Postcondition:** the item is stored as published, the audit record carries author, timestamp and the news item as subject, and employees see it in UC-002.

**Main flow**

1. HR enters the title, body and date and picks the category from the closed list General, HR, IT, Events (CON-021).
2. HR optionally sets the featured flag on the same form (UC-006).
3. The portal validates the required fields and that the category is one of the four declared values.
4. The portal stores the item as published.
5. The portal writes the audit record — author, timestamp, subject the news item (NFR-003, SS-03).

**Alternatives**

- **A1 — the featured flag is set and another item is currently featured.** The previous item is un-featured in the same action, so at most one item is featured at any moment (CON-003).
- **A2 — the caller is not in the HR AD group.** The portal refuses server-side; nothing is stored and nothing is audited (SS-02).
- **A3 — a required field is missing, or the category is not one of the four declared values.** The portal refuses; nothing is stored and nothing is audited — no fifth category value is possible without a Change Request (CON-021).
- **A4 — the featured flag is left unset.** The item publishes without a banner; no criterion promotes it later (CON-003).

**Exception paths**

| Path | Portal response | Left behind |
|---|---|---|
| The session is no longer authenticated at submit (SS-01) | the request is refused; HR is asked to sign in again | nothing stored, no audit record |
| Two HR users submit a featured publish at the same moment (CON-003) | both commits pass the invariant where the change is made, so the store ends with at most one item featured | at most one featured item; both items published |
| The store write fails mid-publish | the item is not published and no audit record is written — the audit row and the change share one transaction (SS-03) | no partial item, no orphan audit row |
| HR submits a category value absent from the four (CON-021) | refused; the item is not stored | nothing stored, nothing audited |

**Scenario walk — concrete cases**

| # | HR user | Situation | Expected outcome |
|---|---|---|---|
| 1 | Laura, HR Director, Havana | Publishes "New summer schedule starting July 1", category HR, no feature flag | Item stored as published; audit record author = Laura, timestamp; employees see it in UC-002 newest first |
| 2 | Laura | Publishes an item with the featured flag set while "Open house" is featured | The item is published and featured; "Open house" is un-featured in the same action — exactly one featured item (CON-003) |
| 3 | Laura | Submits the form with the category field left on a value outside the four | Refused; nothing stored and nothing audited (CON-021) |
| 4 | Miguel, Engineering | Calls the publish endpoint directly while not in the HR AD group | Refused server-side; nothing stored, nothing audited (SS-02) |
| 5 | Laura | Publishes an item and unpublishes it the same day (UC-005) | The publication audit row and the unpublish audit row both exist; the item is hidden, never deleted (CON-004) |

**Quantified acceptance points**

| Point | Threshold | Source |
|---|---|---|
| Fields required to publish | title, body, date, category — all four | FR-003 |
| Category values accepted | exactly the 4 declared news categories — no fifth value | CON-021 |
| Audit record written per publication | exactly 1, carrying author, timestamp and the news item as subject | NFR-003, SS-03 |
| Featured items after the action | at most 1 across the whole store | CON-003 |
| Actors who can publish | HR AD group members only — enforced server-side | NFR-005, SS-02 |
| Publish without technical assistance | one form carrying title, body, date, category and the feature flag | AC-002 |

```plantuml
@startuml
title UC-003 Publish News Item — publish, audit, the featured invariant and the refusal paths

|HR Administrator|
start
:Open the publish form (already signed in — SS-01);

|Portal|
if (Is the caller in the HR AD group?) then (no — SS-02)
  :Refuse server-side — only HR publishes;\nnothing stored, nothing audited;
  stop
else (yes)
endif

|HR Administrator|
:Enter title, body and date;
:Pick the category from the closed list —\nGeneral, HR, IT, Events (CON-021);
:Optionally set the featured flag (UC-006);

|Portal|
if (Title, body and category present,\nand the category is one of the four?) then (no)
  :Refuse — nothing stored, nothing audited (CON-021);
  |HR Administrator|
  :Correct the form and resubmit;
  stop
else (yes)
endif

|Portal|
if (Featured flag set?) then (yes)
  :Un-feature the previously featured item\nin the same action (CON-003);
else (no)
  :Publish with no banner — no criterion promotes it later;
endif

:Store the item as published;
:Write the audit record — author, timestamp (SS-03),
naming the news item as its subject (NFR-003);
note right
  The publication is audited: who and when.
  The audit is read from the database —
  there is no in-portal audit view (SS-03)
end note

|Employee|
:See the item on the main page (UC-002) —\nnewest first, with banner if featured;
stop

legend right
  FR-003 publish a news item; publication is audited (who, when)
  CON-003 at most one item featured; featuring is manual only
  CON-021 news category closed list of four values
  SS-02 HR AD group only
  SS-03 audit record, read from the database
endlegend
@enduml
```

### UC-004 Edit Published News Item

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** Low.
**Trigger:** HR opens a published item for editing and saves a correction.
**Precondition:** the caller is a member of the HR AD group (SS-02); the item is published.
**Postcondition:** the corrected content is stored and visible to employees, and the edit is audited with author, timestamp and the news item as subject exactly like the publication.

**Main flow**

1. HR opens a published item and changes title, body, date, category or the featured flag (UC-006).
2. The portal validates the edited values, including the category against the closed list (CON-021).
3. The portal stores the corrected item.
4. The portal writes the audit record — author, timestamp, subject the news item (NFR-003, SS-03).
5. Employees see the corrected content in UC-002 — a typo never forces a republish (FR-004).

**Alternatives**

- **A1 — the featured flag is newly set on this edit.** The previously featured item is un-featured in the same action (CON-003).
- **A2 — the caller is not in the HR AD group.** The portal refuses server-side; nothing is stored and nothing is audited (SS-02).
- **A3 — the edited category is not one of the four declared values, or a required field would become empty.** The portal refuses; the item keeps its previous content.
- **A4 — the item is not published.** There is nothing to edit: an unpublished item is hidden, never deleted, and is not republished by an edit (CON-004).

**Exception paths**

| Path | Portal response | Left behind |
|---|---|---|
| The session is no longer authenticated at save (SS-01) | the request is refused; HR is asked to sign in again | the item keeps its previous content, no audit record |
| Two HR users edit the same item concurrently | each save is stored and audited as its own edit record, so the trail shows both authors and both timestamps | the later save's content is what employees read; both audit rows stand |
| The store write fails mid-edit | the item keeps its previous content and no audit record is written — the change and its audit row share one transaction (SS-03) | no partial edit, no orphan audit row |
| A featured edit collides with a featured publish at the same moment (CON-003) | the invariant holds where the change is made; the store ends with at most one featured item | at most one featured item |

**Scenario walk — concrete cases**

| # | HR user | Situation | Expected outcome |
|---|---|---|---|
| 1 | Laura, HR Director | Corrects a typo in the title of a published item | The corrected title is shown to employees on the same item; one audit row: Laura, timestamp, the news item — no republish (FR-004) |
| 2 | Laura | Sets the featured flag on an edit while another item is featured | This item becomes the banner; the previous item is un-featured in the same action; one audit row for this edit (CON-003) |
| 3 | Laura | Saves an edit carrying a category outside the four | Refused; the item keeps its previous content; no audit row (CON-021) |
| 4 | Laura | Opens an item she unpublished yesterday | It is not editable as published — it stays hidden and the edit does not republish it (CON-004) |
| 5 | Laura | Edits the same item three times in a day | Three audit rows, one per edit, each with author and timestamp; employees read the third version; the trail holds all three (NFR-003) |

**Quantified acceptance points**

| Point | Threshold | Source |
|---|---|---|
| Audit records written per saved edit | exactly 1, carrying author, timestamp and the news item as subject | NFR-003, SS-03 |
| Audit content for an edit | identical to the publication's — author and timestamp | FR-004, NFR-003 |
| Category values accepted | exactly the 4 declared news categories — no fifth value | CON-021 |
| Featured items after the edit | at most 1 across the whole store | CON-003 |
| Edits that create a new item or a new publication | none — the item keeps its identity and its publication row | FR-004 |
| Actors who can edit | HR AD group members only — enforced server-side | NFR-005, SS-02 |

```plantuml
@startuml
title UC-004 Edit Published News Item — a correction that keeps the audit trail whole

|HR Administrator|
start
:Open a published news item for editing (HR AD group — SS-02);

|Portal|
if (Caller in the HR AD group?) then (no — SS-02)
  :Refuse server-side — nothing stored, nothing audited;
  stop
else (yes)
endif

if (Is the item published?) then (no — CON-004)
  :Not editable as published — an unpublished item is\nhidden, never deleted, and no edit republishes it;
  stop
else (yes)
endif

|HR Administrator|
:Change title, body, date, category\nor the featured flag (UC-006);
note right
  FR-004: a typo never forces a republish
end note

|Portal|
if (Edited value valid — required fields present,\ncategory in the closed list?) then (no — CON-021)
  :Refuse — the item keeps its previous content,\nnothing audited;
  |HR Administrator|
  :Correct the form and resubmit;
  stop
else (yes)
endif

|Portal|
if (Featured flag newly set?) then (yes)
  :Un-feature the previously featured item\nin the same action (CON-003);
else (no)
endif

:Store the corrected item;
:Write the audit record — author, timestamp,\nsubject the news item (SS-03);
note right
  NFR-003: the edit is audited exactly like the
  publication, so the trail records what
  employees actually read
end note

|Employee|
:See the corrected item (UC-002) —\nthe same item, same date, corrected content;
stop

legend right
  FR-004 edit a published item; the edit is audited like the publication
  CON-003 at most one featured item; manual only
  CON-004 unpublish hides, never deletes
  CON-021 news category closed list of four values
  NFR-003 audit content: author and timestamp
endlegend
@enduml
```

### UC-005 Unpublish News Item

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** Low.
**Trigger:** HR unpublishes a published news item.
**Precondition:** the caller is a member of the HR AD group (SS-02); the item is published.
**Postcondition:** the item is hidden from employees and still exists — the record is never deleted; if it was featured it is un-featured and no other item is promoted; the unpublish is audited with author, timestamp and the news item as subject.

**Main flow**

1. HR chooses a published item and unpublishes it.
2. The portal marks the item unpublished — it is hidden from the news list.
3. The portal writes the audit record — author, timestamp, subject the news item (NFR-003, SS-03).
4. Employees no longer see the item in UC-002.

**Alternatives**

- **A1 — the item was the featured one.** The portal clears the featured flag in the same action and promotes no other item (CON-003); the banner simply does not appear.
- **A2 — the caller is not in the HR AD group.** The portal refuses server-side (SS-02).
- **A3 — the item is already unpublished.** Nothing changes and no second audit record is written.

**Rules this use case must not break**

- The record is never deleted — deletion would destroy the audit trail (CON-004). There is no hard delete and no archive screen.
- At most one item is featured wherever the change comes from, not only in the form HR happens to use (CON-003).

**Exception paths**

| Path | Portal response | Left behind |
|---|---|---|
| The session is no longer authenticated at the unpublish (SS-01) | the request is refused; HR is asked to sign in again | the item stays published, no audit record |
| The store write fails mid-unpublish | the item stays published and no audit record is written — the change and its audit row share one transaction (SS-03) | no hidden item without its audit row |
| An unpublish and a feature of the same item collide (CON-003) | the invariant holds where the change is made: the store ends with the item hidden and not featured, and no other item featured | at most one featured item, never the hidden one |
| An unpublish is requested for an item that does not exist | refused as an unknown item | nothing changed, nothing audited |

**Scenario walk — concrete cases**

| # | HR user | Situation | Expected outcome |
|---|---|---|---|
| 1 | Laura, HR Director | Unpublishes "Old parking notice" | The item disappears from the employee news list; the record and its audit rows stay in the store (CON-004); one new audit row: Laura, timestamp, the news item |
| 2 | Laura | Unpublishes the item that is currently featured | The item is hidden and its featured flag cleared; no other item is promoted; the banner is absent (CON-003) |
| 3 | Laura | Unpublishes the same item twice | The second attempt changes nothing and writes no second audit record (A3) |
| 4 | Laura | Unpublishes an item whose publication was audited last month | Both audit rows exist — publication and unpublish — because nothing is ever deleted (NFR-003, CON-004) |
| 5 | Miguel, Engineering | Calls the unpublish endpoint directly while not in the HR AD group | Refused server-side; the item stays published (SS-02) |

**Quantified acceptance points**

| Point | Threshold | Source |
|---|---|---|
| Items deleted by an unpublish | 0 — the record is never deleted | CON-004 |
| Audit records written per unpublish | exactly 1 for a published item, 0 for an already-unpublished one | NFR-003, SS-03 |
| Featured items after unpublishing the featured one | 0 — no other item is promoted | CON-003 |
| Screens showing an unpublished item to an employee | 0 — there is no archive screen | CON-004 |
| Actors who can unpublish | HR AD group members only — enforced server-side | NFR-005, SS-02 |

```plantuml
@startuml
title UC-005 Unpublish News Item — hide, never delete; the featured invariant holds

|HR Administrator|
start
:Choose a published news item and unpublish it (HR AD group — SS-02);

|Portal|
if (Caller in the HR AD group?) then (no — SS-02)
  :Refuse server-side — nothing changes, nothing audited;
  stop
else (yes)
endif

if (Is the item already unpublished?) then (yes — A3)
  :Nothing changes — no second audit record is written;
  stop
else (no)
endif

if (Was the item the featured one?) then (yes)
  :Clear the featured flag in the same action —\nno other item is promoted (CON-003);
  note right
    FR-005: the banner simply does not appear.
    HR may leave none featured
  end note
else (no)
endif

:Mark the item unpublished — it is hidden from the news list;
note right
  CON-004: the record is never deleted.
  Deletion would destroy the audit trail.
  There is no archive screen and no hard delete
end note

:Write the audit record — author, timestamp,\nsubject the news item (SS-03);

|Employee|
:No longer sees the item in UC-002 —\nno screen shows it, and no archive exists;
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
**Postcondition:** the flag has the value HR chose, at most one item is featured, and no item was promoted by any rule of the portal's own. Featuring rides the publish (UC-003) or the edit (UC-004); that action writes the audit record — a stand-alone feature toggle is not one of the five audited events SS-03 declares.

**Main flow**

1. HR sets or clears the featured flag on the item's form.
2. The portal reads the currently featured item.
3. When the flag is set and another item is featured, the portal un-features that item in the same action so the at-most-one invariant holds (CON-003).
4. The portal persists the flag with the publish or the edit it rode.
5. Employees see the item as the banner at the top of the news list (UC-002, FR-002).

**Alternatives**

- **A1 — HR clears the flag.** No replacement is chosen; the banner does not appear (CON-003).
- **A2 — no item is featured at all.** A valid state: the news list renders without a banner.
- **A3 — the caller is not in the HR AD group.** The portal refuses server-side (SS-02).
- **A4 — the item is unpublished while featured.** Unpublishing un-features it and promotes nothing (UC-005, CON-003).
- **A5 — the flag is set on an item whose publish edit fails validation.** The whole action is refused: the flag does not change and no item is un-featured (CON-003, CON-021).

**Rules this use case must not break**

Featuring is a manual flag only — no criterion, date or rule promotes an item by itself (CON-003). The invariant is enforced where the change is made, not only in the form HR happens to use, so two concurrent featuring actions cannot leave two items featured.

**Exception paths**

| Path | Portal response | Left behind |
|---|---|---|
| The session is no longer authenticated at save (SS-01) | the request is refused; the flag does not change | no featured state change |
| Two featured actions commit at the same moment (CON-003) | the invariant is enforced where the change is made, not only in the form, so the store ends with exactly one item featured | at most one featured item — never two |
| A featured action collides with the unpublish of the featured item (UC-005) | the unpublish wins: the item is hidden and un-featured, no other item is promoted | featured items = 0; banner absent |
| The store write fails | the item is not saved and the flag does not change — the change and its audit row share one transaction (SS-03) | no partial state |

**Scenario walk — concrete cases**

| # | HR user | Situation | Expected outcome |
|---|---|---|---|
| 1 | Laura, HR Director | Sets the featured flag while publishing a new item, with "Open house" currently featured | The new item becomes the banner; "Open house" is un-featured in the same action; exactly one featured item (CON-003) |
| 2 | Laura | Clears the featured flag on the featured item during an edit | No item is featured; the news list renders with no banner (CON-003); the edit is audited with author and timestamp (SS-03) |
| 3 | Laura | Leaves the featured flag unset when publishing | The item publishes without a banner; no criterion, date or rule promotes it later (CON-003) |
| 4 | Laura | Unpublishes the featured item (UC-005) | The item is hidden and un-featured; no other item is promoted; the banner is absent |
| 5 | Laura | Sets a featured flag on an edit that fails the category validation | Nothing changes: the previously featured item stays featured, the edited item keeps its content (CON-021) |

**Quantified acceptance points**

| Point | Threshold | Source |
|---|---|---|
| Featured items at any moment | at most 1 across the whole store — wherever the change comes from | CON-003 |
| Featured items when HR clears the flag | 0 is a valid state, rendering no banner | CON-003 |
| Rules that promote an item by itself | 0 — featuring is a manual flag only | CON-003 |
| Items un-featured by one featuring action | exactly 1 (the previously featured one), 0 if none was featured | CON-003 |
| Audit records for the flag change | 0 of its own — the publish (UC-003) or edit (UC-004) writes it | NFR-003, SS-03 |
| Actors who can set or clear the flag | HR AD group members only — enforced server-side | NFR-005, SS-02 |

```plantuml
@startuml
title UC-006 Feature News Item — the manual flag, the at-most-one invariant and the empty banner

|HR Administrator|
start
:Set or clear the featured flag on the form —
when publishing (UC-003) or editing (UC-004),
HR AD group only (SS-02);

|Portal|
if (Caller in the HR AD group?) then (no — SS-02)
  :Refuse server-side — the flag does not change;
  stop
else (yes)
endif

:Read the currently featured item;
note right
  CON-003: featuring is manual only.
  No criterion, date or rule promotes an item by itself.
  The flag rides the publish (UC-003) or the edit (UC-004):
  that action writes the audit record — featuring alone
  is not one of the five audited events of SS-03
end note

if (Is the flag being set or cleared?) then (set)
  if (Another item is currently featured?) then (yes)
    :Un-feature that item and set this one\nin the same action (CON-003 — at most one featured);
  else (no)
    :Set the flag — no other item was featured;
  endif
  |Employee|
  :Sees this item as the banner at the top of\nthe news list (UC-002, FR-002);
else (clear)
  |Portal|
  :Clear the flag — no replacement is chosen (CON-003);
  |Employee|
  :Sees no banner — HR may leave none featured;
endif

|Portal|
:Persist the flag with the publish or the edit it rode —
the change and its audit row share one transaction (SS-03);
stop

legend right
  FR-006 HR sets or clears the featured flag manually, when publishing or editing
  CON-003 at most one featured item at any moment; featuring one un-features
          the previous; unpublishing the featured item un-features it and
          promotes nothing; HR may leave none
  FR-002 the featured item appears with a banner at the top
  SS-03 the five audited events do not include a stand-alone feature toggle
endlegend
@enduml
```

### UC-008 Assign Worker Category

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** Low.
**Trigger:** HR assigns or clears a worker's category from the entry on the directory screen.
**Precondition:** the caller is a member of the HR AD group (SS-02); the worker exists in Active Directory and was found through UC-007.
**Postcondition:** the two-column link AD user id → category holds the chosen value or no link at all, the change is audited with author, timestamp and the worker as subject, and nothing was written to Active Directory.

**Main flow**

1. HR finds the worker on the directory screen (UC-007 — HR uses the same search).
2. HR chooses a category from the closed list or clears the current one.
3. The portal validates the value against the four declared categories — Full-time, Part-time, Contractor, Intern (CON-005).
4. The portal writes the two-column link AD user id → category, or removes the link on a clear (CON-007).
5. The portal writes the audit record — author, timestamp, subject the worker (NFR-003, SS-03).

**Alternatives**

- **A1 — HR clears the category.** The link is removed; the employee still appears in the directory and in the export with the field blank — no default value is invented (CON-005).
- **A2 — the caller is not in the HR AD group.** The portal refuses server-side (SS-02).
- **A3 — a value outside the four declared categories is submitted.** The portal refuses: there is no fifth value without a Change Request and no screen creates or renames one (CON-005).
- **A4 — the worker has no category yet.** The link is created on the first assignment; at most one category exists per worker.
- **A5 — the worker is not found in Active Directory.** No assignment is possible: the portal creates no person record of its own — the link is keyed by an AD user id that must exist (CON-007).

**Rules this use case must not break**

This is the only write the portal makes about a person, and it writes only to the portal's own link — nothing is written to Active Directory (CON-006). The category is descriptive only: it never drives access control (CON-005, NFR-005); it is used in the directory column that filters it and in the CSV export column, and nowhere else.

**Exception paths**

| Path | Portal response | Left behind |
|---|---|---|
| The session is no longer authenticated at save (SS-01) | the request is refused; HR is asked to sign in again | the link is unchanged, no audit record |
| Active Directory is unreachable while the directory screen is open (AC-005) | the no-connection message; no category can be assigned because no worker can be found | nothing written, nothing audited |
| Two HR users assign different categories to the same worker at the same moment (CON-007) | the store keeps exactly one link row per AD user id, so one value stands as the later write | at most one category per worker; both audit rows stand |
| The store write fails | the link is unchanged and no audit record is written — the change and its audit row share one transaction (SS-03) | no partial change, no orphan audit row |

**Scenario walk — concrete cases**

| # | HR user | Situation | Expected outcome |
|---|---|---|---|
| 1 | Laura, HR Director | Assigns "Full-time" to Laura Gómez from her directory entry | The two-column link row holds a.gomez → Full-time; one audit row: Laura, timestamp, the worker; nothing written to AD (CON-006) |
| 2 | Laura | Clears the category of Miguel Torres (currently blank) | No link row exists for m.torres; his directory entry and export row show the field blank; no default invented (CON-005) |
| 3 | Laura | Assigns "Intern" to a worker who had "Contractor" | The link row is replaced with Intern — still one row per AD user id; one audit row records the change of that worker's category (NFR-003) |
| 4 | Laura | Submits "Seasonal" as a category through the endpoint | Refused: no fifth value exists and no screen creates one (CON-005) |
| 5 | Laura | Assigns a category to a worker in the Santiago office | The link is written by AD user id — the office does not enter the record (CON-007); the entry shows the category in UC-007 |

**Quantified acceptance points**

| Point | Threshold | Source |
|---|---|---|
| Category values accepted | exactly the 4 declared categories — no fifth, no rename | CON-005 |
| Categories per worker | at most 1; empty is a valid state | CON-005 |
| Person records the portal owns | exactly 1 link pair (AD user id → category) — no other employee field | CON-007 |
| Fields written to Active Directory | 0 — the portal never writes to AD | CON-006 |
| Audit records written per change | exactly 1, carrying author, timestamp and the worker as subject | NFR-003, SS-03 |
| Access-control decisions the category drives | 0 — descriptive only, used in the directory filter and the export column | CON-005, NFR-005 |

```plantuml
@startuml
title UC-008 Assign Worker Category — the one write the portal makes about a person

|HR Administrator|
start
:Find the worker on the directory screen
(UC-007 — HR uses the same search);

if (Worker found in Active Directory?) then (no)
  |Portal|
  :No such worker — nothing to assign;
  stop
else (yes)
endif

|HR Administrator|
:Choose a category from the closed list or clear the current one;

|Portal|
if (Caller in the HR AD group?) then (no — SS-02)
  :Refuse server-side — only HR manages categories;
  stop
else (yes)
endif

if (Chosen value in {Full-time, Part-time, Contractor, Intern}
or a clear?) then (no — CON-005)
  :Refuse — no fifth value, no invented default, no rename screen;
  stop
else (yes)
endif

:Write the two-column link — AD user id to category —
or remove the link on a clear (CON-007);
note right
  The portal owns exactly one person field.
  Nothing is written to Active Directory (CON-006)
end note

:Write the audit record — author, timestamp,
subject the worker (SS-03);

|Employee|
:Sees the category in the directory entry (UC-007)
and as the WorkerCategory column of the export (UC-009);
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
**Postcondition:** HR has seen every employee's clockings for the chosen month, one row per employee per day that has at least one clocking, each row stating whether the day carries a correction (SS-07); nothing in the database has been modified.

**Main flow**

1. HR chooses the calendar month to view.
2. The portal reads every employee's clockings for that month, calendar days evaluated in Europe/Madrid and times displayed in Europe/Madrid (CON-008).
3. The portal groups by employee and calendar date — at most one clocking pair per employee per calendar day (CON-001).
4. The portal shows, per employee per day, the clock-in and clock-out times, whether the day is complete, and whether HR corrected or inserted a clocking of that day (the `Corrected` state of SS-07).
5. HR spots the incomplete day — the outcome of this view (FR-010).

**Alternatives**

- **A1 — a day has no clock-out.** It shows as incomplete for that calendar date; a clocking still open at midnight never carries into the next day (CON-001). Acting on it is UC-011; the view itself changes nothing.
- **A2 — a day has no clocking at all.** No row appears for either the employee or the day — the portal records clockings, not absences (FR-009).
- **A3 — the caller is not in the HR AD group.** The portal refuses server-side (SS-02).
- **A4 — the month is empty.** HR sees an empty overview; the CSV export of that month produces a header row and no data rows.
- **A5 — a day was corrected or inserted by HR.** The row states `Corrected` = Y and shows the corrected times; the audit record holds who, when, previous value and reason (UC-011, SS-03, SS-12).
- **A6 — the request carries no month, or a month and year pair that is not a calendar month (a month outside 1–12, or a year that is absent or not a four-digit year).** The portal refuses inline on the screen that raised the request: nothing is read, the page stays rendered with the refusal in place. No new screen and never an unhandled error — the same inline refusal pattern the export states (UC-009 A8).

**Rules this use case must not break**

The view changes nothing: it is the surface from which HR runs the export (UC-009) and the correction (UC-011), each of which is its own use case. No correction is reachable from this screen without UC-011's audited path (CON-002).

**Exception paths**

| Path | Portal response | Left behind |
|---|---|---|
| The session is no longer authenticated (SS-01) | the request is refused; HR is asked to sign in again | no clocking data rendered |
| The month parameter is absent, or is not a calendar month (A6) | refused inline on the screen that raised it; nothing is read | the page stays rendered; no unhandled error |
| The store read fails | the overview is not rendered; no partial list is presented as complete | nothing modified |
| An employee recorded a clocking in an earlier or later month (CON-008, SS-07) | the row belongs to the month whose Madrid calendar date it falls in, not to the month of the UTC timestamp | the month view stays consistent with the export window (SS-07) |
| An employee has no AD account resolvable for a clocking of the month | the row still appears keyed by the sAMAccountName recorded on the clocking (CON-009) | no row is dropped |

**Scenario walk — concrete cases**

| # | Month | Situation | Expected outcome |
|---|---|---|---|
| 1 | June 2026 | Ana, office Madrid, clocks 08:02–17:03 on 22 June | One row: 08:02, 17:03, complete, `Corrected` = N |
| 2 | June 2026 | Ana clocks in 08:02 on 23 June and never clocks out | One row showing a missing clock-out, incomplete for 23 June only; it never carries into 24 June (CON-001) |
| 3 | June 2026 | Luis was on leave 25–26 June | No rows for those dates — the portal records clockings, not absences (FR-009) |
| 4 | June 2026 | HR corrected Ana's 23 June clock-out to 17:03 under UC-011 | The row shows 08:02–17:03, complete, `Corrected` = Y (SS-07) |
| 5 | June 2026 | A colleague of the Santiago office has no worker category | The row appears; the overview states no worker category at all — the category is a directory and export field (CON-005) |
| 6 | June 2026 | HR opens the overview and only reads | Nothing in the store changed; the view is a read (FR-010) |
| 7 | June 2026 | The overview is opened with a month and no year | Refused inline on the screen that raised it — nothing read, the page stays rendered; no unhandled error |

**Quantified acceptance points**

| Point | Threshold | Source |
|---|---|---|
| Store writes made by the view | 0 — the view changes nothing | FR-010 |
| Rows per employee-day | at most 1 per employee per calendar date, produced only when the day has at least one clocking | CON-001, FR-009 |
| Day window | one calendar day in Europe/Madrid — 00:00 to 23:59:59, never crossing midnight | CON-001, CON-008 |
| `Corrected` state shown per day | `Y` or `N`, matching the export's column | SS-07 |
| Employees visible | every employee with at least one clocking in the month — no filter by category, office or department | FR-010, CON-005 |
| Actors who can view | HR AD group members only — enforced server-side | NFR-005, SS-02 |
| Page load | under 3 seconds, full page as HR experiences it | NFR-001 |
| Absent or invalid month parameter | refused inline on the screen that raised it — nothing read, never surfaced as an unhandled error | FR-010, SS-07 |

```plantuml
@startuml
title UC-010 View All Employees' Clockings — the oversight surface that changes nothing

|HR Administrator|
start
:Open the clocking overview and choose the month (HR AD group — SS-02);

|Portal|
if (Caller in the HR AD group?) then (no — SS-02)
  :Refuse server-side — nothing is read for this caller;
  stop
else (yes)
endif

if (Is the month a valid calendar month?) then (no — A6)
  :Refuse inline on the screen that raised it —
the page stays rendered, nothing is read;
  stop
else (yes)
endif

:Read every employee's clockings for the chosen month,
calendar days evaluated in Europe/Madrid (CON-008);
:Group by employee and calendar date —
one pair per employee per day (CON-001);

if (Does the month hold any clocking?) then (no — A4)
  :Show an empty overview — no row exists for any employee;
  stop
else (yes)
endif

|HR Administrator|
:See, per employee per day, the clock-in and clock-out times,
whether the day is complete, and whether the day carries a
correction (Corrected — SS-07);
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
  SS-07 the export's Corrected column — Y when HR corrected or inserted that day
  NFR-002 viewed during extended working hours, Mon-Fri 07:00-19:00
  A request without a valid calendar month is refused inline
  on the screen that raised it
endlegend
@enduml
```

### UC-011 Correct or Insert Clockings

**Primary actor:** HR Administrator. **Priority:** Must. **Volatility:** Medium.
**Trigger:** HR corrects a clocking — typically the clock-out an employee forgot and reported — or inserts a clocking that was never recorded.
**Precondition:** the caller is a member of the HR AD group (SS-02, SS-12); the employee and the calendar date are identified.
**Postcondition:** the incomplete day is a complete, true record for the monthly export; the original record is still present and never overwritten in place; the audit record holds who, when, the previous value, the free-text reason and the subject (the worker and the calendar date); the day exports with `Corrected` = Y.

**Main flow**

1. HR picks the employee and the calendar date — the incomplete day seen in UC-010, or the one an employee reported to HR (FR-001, CON-002).
2. HR chooses correct or insert and enters the times.
3. The portal validates that the times belong to that single calendar day in Europe/Madrid and that the day would not hold a second pair (CON-001).
4. HR enters the free-text reason that the audit record must carry (CON-002).
5. The portal records the correction as a new fact — the original record is never overwritten in place and never deleted.
6. The portal writes the audit record — who, when, previous value, free-text reason, subject the worker and the calendar date (NFR-003, SS-03).
7. The portal marks the day as corrected so the export states `Corrected` = Y (SS-07).

**Alternatives**

- **A1 — the employee has no self-service path.** The employee who forgot to clock out asks HR; there is no self-service correction screen (CON-002, SS-12). The request reaches HR outside the portal and HR performs the correction here.
- **A2 — the caller is not in the HR AD group.** The portal refuses server-side (SS-02, SS-12).
- **A3 — a day already has a complete pair.** The portal refuses a second pair (CON-001); a needed change to the existing pair is made as a correction that keeps the original.
- **A4 — the requested time would cross midnight.** The portal refuses: Cuba Corp runs no shift spanning a date boundary (CON-001).
- **A5 — the reason is empty.** The portal refuses — the free-text reason is part of the audit record (CON-002, NFR-003).
- **A6 — an insertion for a day that had no clocking at all.** Allowed, and the day then has a row in the export; a day with no clocking at all still produces no row (SS-07).

**Exception paths**

| Path | Portal response | Left behind |
|---|---|---|
| The session is no longer authenticated at save (SS-01) | the request is refused; HR is asked to sign in again | no correction recorded, no audit row |
| The store write fails | the correction is not recorded and no audit row is written — the correction, its supersession of the original and its audit row share one transaction (SS-03) | the original stands untouched, no orphan audit row |
| Two HR users correct the same employee-day at the same moment (CON-002) | both corrections are recorded as new facts in sequence; the later one is the effective value, the earlier one remains in the trail | the original still present; both audit rows carry their own who, when, previous value and reason |
| The employee has no clocking at all and HR submits a correction rather than an insertion | refused as a correction with no original to supersede — HR inserts instead (A6) | nothing recorded |
| The times submitted span two calendar dates (CON-001) | refused — the pair belongs to one calendar day in Europe/Madrid | nothing recorded |

**Scenario walk — concrete cases**

| # | HR user | Situation | Expected outcome |
|---|---|---|---|
| 1 | Laura, HR Director | Ana reported she forgot to clock out on 23 June; her clock-in 08:02 is stored | HR inserts the clock-out 17:03 with reason "Employee forgot to clock out — reported to HR". A new fact is recorded; the original clock-in is untouched; one audit row: Laura, timestamp, previous value (empty clock-out), the reason, the worker and 2026-06-23; the day exports with `Corrected` = Y |
| 2 | Laura | Ana's clock-out on 24 June was recorded 17:50 and is wrong — the real time was 17:03 | HR corrects it: the original 17:50 stays in the record, the correction is a new fact carrying the previous value 17:50 (CON-002); the row exports 17:03 with `Corrected` = Y |
| 3 | Laura | Tries to save a correction with the reason field empty | Refused — the free-text reason is part of the audit record (CON-002, NFR-003); nothing recorded |
| 4 | Laura | Enters a clock-out of 00:15 on 24 June for a clock-in of 23:55 on 23 June | Refused — no pair crosses midnight (CON-001); the pair belongs to one calendar date |
| 5 | Laura | Ana already has a complete 08:02–17:03 pair on 26 June; HR tries to add a second pair | Refused (CON-001); a change to the existing pair is made as a correction that keeps the original (A3) |
| 6 | Luis, office Valencia | Asks HR to fix a forgotten clock-out through the portal himself | No self-service correction screen exists (CON-002, SS-12); the request reaches HR and HR performs it under this use case (A1) |
| 7 | Laura | Corrects the same employee-day twice in a day | Two audit rows, each carrying its own previous value and reason; the second correction's previous value is the first correction's value; the original is still present |

**Quantified acceptance points**

| Point | Threshold | Source |
|---|---|---|
| Originals overwritten in place or deleted | 0 — every correction is a new fact; the original stays | CON-002 |
| Audit records written per correction or insertion | exactly 1, carrying who, when, previous value and free-text reason, subject the worker and the calendar date | NFR-003, SS-03 |
| Empty reason accepted | 0 — the free-text reason is mandatory | CON-002, NFR-003 |
| Pairs per employee per calendar day after the action | at most 1, contained within one date in Europe/Madrid | CON-001 |
| `Corrected` value in the export for that day | `Y` from the moment HR corrected or inserted any clocking of it | SS-07 |
| Self-service correction screens for employees | 0 | CON-002, SS-12 |
| Actors who can correct or insert | HR AD group members only — enforced server-side | NFR-005, SS-02 |

```plantuml
@startuml
title UC-011 Correct or Insert Clockings — HR-only, original never overwritten, audited with previous value and reason

|HR Administrator|
start
:Pick an employee and a calendar date —
the incomplete day seen in UC-010, or the one an
employee reported (FR-001, CON-002);

|Portal|
if (Caller in the HR AD group?) then (no — SS-02, SS-12)
  :Refuse server-side — there is no self-service
correction screen for employees;
  stop
else (yes)
endif

if (Is the date a single calendar day in Europe/Madrid?) then (no — CON-001)
  :Refuse — no pair crosses midnight;
  stop
else (yes)
endif

|HR Administrator|
:Choose correct or insert, and enter the times;

|Portal|
if (Times valid for that date, and the day would
not hold a second pair?) then (no — CON-001)
  :Refuse — one pair per employee per day;
  |HR Administrator|
  :Adjust the times or the date and resubmit;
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
if (Is the reason empty?) then (yes — A5)
  :Refuse — the free-text reason is part of the audit record;
  stop
else (no)
endif

:Record the correction as a NEW fact —
the original record is never overwritten in place
and never deleted (CON-002);
:Write the audit record — who, when, previous value,
free-text reason, subject the worker and the calendar date (SS-03);
note right
  NFR-003: the only audited event that also
  carries a previous value and a reason
end note
:Mark the day as corrected for the export (SS-07);

|Employee|
:Sees the corrected day in own current-month history (UC-001);
|HR Administrator|
:Sees the corrected day in UC-010 and exports it with
Corrected = Y under UC-009;
stop

legend right
  FR-011 HR corrects or inserts a clocking
  CON-002 HR only; original never overwritten or deleted; audited with reason
  CON-001 one pair per employee per calendar day; no pair crosses midnight
  SS-07 Corrected = Y when HR corrected or inserted any clocking of that day
  SS-12 the correction rule; no self-service correction for employees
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

### Interaction storyboards

Screen inventory, navigation topology and Salt wireframes for the eleven use cases. The visual layer is fixed by `docs/inputs/employee-portal-design.html` — CON-019 — and every wireframe below follows the layout, components, states, palette and tokens that file declares: topbar with the user chip, sidebar navigation, cards, the clocking status chip, the featured banner, category chips, the person cards and the 40px control geometry.

Two refusal states are inline states of the page that raised them and enter no separate screen: the directory unreachable at export time (UC-009 A7) and a month that is not a calendar month (UC-009 A8, UC-010 A6). Both render on the page that raised the request with the page still standing, nothing read and no partial file produced. A third inline state is the refused clocking press (UC-001 exception path — refused by CON-001, or the session has ended by SS-01): it renders on the clocking card, clears the pending press and never retries.

#### Screen inventory

| Screen | Serves | Actor | Design reference section |
|---|---|---|---|
| Sign-in — Keycloak OIDC | every use case (SS-01) | Employee, HR Administrator | not in the reference — the portal's own screens begin after the OIDC redirect |
| Clocking view (Home) | UC-001, the featured banner of UC-002, the HR export entry of UC-009, the malformed-month refusal of UC-009 A8 | Employee; HR Administrator sees the same view plus the Export CSV button | Home · Today's clocking · My clocking history |
| News view | UC-002 | Employee, HR Administrator | News and announcements |
| Directory view | UC-007, and the category control of UC-008 | Employee; HR Administrator sees the same view plus the category control | Employee directory |
| News view — HR | UC-004, UC-005, UC-006 | HR Administrator | HR Administrator actions |
| News form — HR | UC-003, UC-004, UC-006 | HR Administrator | HR Administrator actions |
| Clocking report — HR | UC-010, UC-009, and the inline refusals of UC-009 A7 / A8 and UC-010 A6 | HR Administrator | HR Administrator actions |
| Correction form — HR | UC-011 | HR Administrator | HR Administrator actions |
| No connection — News | UC-002 A3 | Employee, HR Administrator | none — the reference carries no failure state |
| No connection — Directory | UC-007 A2 | Employee, HR Administrator | none — the reference carries no failure state |
| Clocking press held | UC-001 A2 | Employee | none — page-level state of the clocking card (CON-012) |
| Press reported to HR | UC-001 A2, retry window expired | Employee | none — page-level state of the clocking card |
| Clocking press refused | UC-001 exception path — refused by CON-001, or the session has ended (SS-01) | Employee | none — page-level state of the clocking card |
| Session expired | every use case (SS-01) | Employee, HR Administrator | none — SS-01 |
| Signed out | — | Employee, HR Administrator | Sign out, topbar |

#### Navigation topology

```plantuml
@startuml
title Portal — navigation topology: every screen, the guard on each transition, and the terminal states

[*] --> SignIn

state "Sign-in\nKeycloak OIDC — SS-01" as SignIn
state "Clocking view — Home\ntoday's clocking · featured banner · my clocking history" as Home
state "News view\nlist newest first · category filter chips" as News
state "Directory view\nsearch and results · HR-only category control" as Dir
state "News view — HR\npublished and unpublished items · edit / unpublish / feature" as NewsAdmin
state "News form — HR\npublish one item · edit a published item" as NewsForm
state "Clocking report — HR\nevery employee per month · export · correction entry" as Report
state "Correction form — HR\ncorrect or insert one clocking" as Corr
state "No connection — News\nnothing cached — AC-005" as OffNews
state "No connection — Directory\nnothing cached — AC-005" as OffDir
state "Clocking press held\nlocalStorage retry up to 5 minutes — SS-08" as Held
state "Press reported to HR\nretry window expired — AC-005" as ReportToHR
state "Clocking press refused\ninline notice on the clocking card — CON-001, SS-01" as Refused
state "Session expired\nre-authenticate — SS-01" as Expired
state "Signed out" as Out

SignIn --> Home : session established (employee level — NFR-005); a pending press left by an earlier session is discarded
SignIn --> SignIn : authentication refused (SS-01)

Home --> News : open News (sidebar)
Home --> Dir : open Directory (sidebar)
Home --> NewsAdmin : open Publish news (sidebar — HR AD group, SS-02)
Home --> Report : open Clocking report (sidebar — HR AD group, SS-02)
Home --> Held : press the one button matching current status, network down or 5xx (AC-005)
Home --> Home : press confirmed — the button flips to the new status (NFR-001 under 1 s)
Home --> Refused : press answered 4xx — a complete pair already exists today, or Clock Out with no open pair (CON-001), or the session has ended (SS-01)
Home --> Home : Export CSV — HR AD group — the month's file is produced (UC-009)
Home --> Home : Export CSV refused — directory unreachable, no file produced (UC-009 A7)
Home --> Home : Export CSV refused — the month is not a calendar month, inline, nothing read (UC-009 A8)
Home --> Out : sign out
Home --> Expired : session lost (SS-01)

Held --> Home : POST answered within 5 minutes, press time recorded (SS-08)
Held --> ReportToHR : 5 minutes elapsed with no answer (AC-005)
Held --> Held : retry — same client timestamp, same idempotency key
Held --> Refused : POST answered 4xx — a rule refusal (CON-001) or the session has ended (SS-01); pending press cleared, no retry
ReportToHR --> Home : employee dismisses the notice
ReportToHR --> Out : employee reports the clocking to HR outside the portal (SS-12)
Refused --> Home : rule refusal dismissed — the page shows the current status and its one button
Refused --> Expired : session answer — sign in again; the press was not recorded (SS-01)

News --> News : apply or clear a category filter (CON-021)
News --> Dir : open Directory (sidebar)
News --> Home : open Home (sidebar)
News --> NewsAdmin : open Publish news (sidebar — HR AD group)
News --> Report : open Clocking report (sidebar — HR AD group)
News --> OffNews : the page cannot reach the portal (AC-005)
News --> Expired : session lost (SS-01)
OffNews --> News : retry, network returns

Dir --> Dir : search by name, department or office; category filter (FR-007)
Dir --> Dir : HR assigns or clears a category from the entry (UC-008, HR AD group)
Dir --> News : open News (sidebar)
Dir --> Home : open Home (sidebar)
Dir --> NewsAdmin : open Publish news (sidebar — HR AD group)
Dir --> Report : open Clocking report (sidebar — HR AD group)
Dir --> OffDir : the page cannot reach the portal, or the LDAP read fails (AC-005)
Dir --> Expired : session lost (SS-01)
OffDir --> Dir : retry, network returns

NewsAdmin --> NewsForm : Publish new item (HR AD group)
NewsAdmin --> NewsForm : Edit a published item (HR AD group)
NewsAdmin --> NewsAdmin : Unpublish — hidden from employees, never deleted (CON-004)
NewsAdmin --> NewsAdmin : Feature or unfeature — the item featured now is un-featured (CON-003)
NewsAdmin --> News : open News (sidebar)
NewsAdmin --> Dir : open Directory (sidebar)
NewsAdmin --> Report : open Clocking report (sidebar)
NewsAdmin --> Home : open Home (sidebar)
NewsAdmin --> Expired : session lost (SS-01)

NewsForm --> NewsAdmin : saved — audited: author, timestamp (SS-03)
NewsForm --> NewsAdmin : cancel
NewsForm --> NewsForm : refused — required field missing, or category outside the four values (CON-021)
NewsForm --> Expired : session lost (SS-01)

Report --> Corr : Correct or insert a clocking (HR AD group)
Report --> Report : choose another calendar month
Report --> Report : Export CSV — HR AD group — the month's file is produced (UC-009)
Report --> Report : Export CSV refused — directory unreachable, no file produced (UC-009 A7)
Report --> Report : chosen month is not a calendar month — refused inline, nothing read, no file (UC-009 A8, UC-010 A6)
Report --> News : open News (sidebar)
Report --> Dir : open Directory (sidebar)
Report --> NewsAdmin : open Publish news (sidebar)
Report --> Home : open Home (sidebar)
Report --> Expired : session lost (SS-01)

Corr --> Report : saved — reason present, the day marked Corrected (SS-07)
Corr --> Report : cancel
Corr --> Corr : refused — second pair that day, a time crossing midnight, empty reason (CON-001, CON-002)
Corr --> Expired : session lost (SS-01)

OffNews --> Expired : session lost (SS-01)
OffDir --> Expired : session lost (SS-01)
Expired --> SignIn : re-authenticate
Expired --> Out : abandon

Out --> [*]

note right of SignIn
  Every screen is reachable only through an authenticated session (SS-01).
  The first screen after sign-in is the clocking view — AC-004: the one
  button matching the employee's status, no training needed. A press left
  in this browser by an earlier session is discarded here, never delivered
  under the new employee's session (AC-005).
end note
note right of Home
  Two sidebar entries render this one state: Home and Clock In/Out, as the
  design reference (CON-019) draws the clocking card once on the landing view.
  The button is the only clocking control: Clock In while no pair is open,
  Clock Out while a pair is open (CON-001).
end note
note right of Held
  The only client-side state in the portal (CON-012). The recorded time is
  the press time, never the retry time (AC-005), dated in Europe/Madrid.
  One press, one idempotency key — a duplicate is a no-op. A 4xx answer is
  permanent and leaves this state for Refused; a 5xx answer and a lost
  network stay in the five-minute window.
end note
note bottom of Refused
  The refusal is inline on the clocking card: the page stays rendered, the
  notice states the server's reason once, the pending press is cleared and
  the button returns to the status the page now shows. A rule refusal
  dismisses back to the clocking view; a session that has ended exits to
  sign in again — the employee cannot act on this page without a session.
  No retry and no "report it to HR" — that notice belongs to the expired
  retry window (AC-005), never to a press the portal answered.
end note
note bottom of NewsAdmin
  No archive screen and no delete screen exists (CON-004). An unpublished
  item stays in this list and has no employee-facing screen that can show it.
end note
note bottom of Dir
  One screen for both roles: the category control renders for the HR AD group
  only (UC-008, NFR-005). The sidebar entry "Worker categories" opens this view.
end note
note bottom of Report
  Export CSV produces the month's file and enters no screen. Both refusals —
  the directory unreachable (UC-009 A7) and the month not a calendar month
  (UC-009 A8, UC-010 A6) — are inline states of the screen that raised the
  request: the page stays rendered, nothing is read, no partial file is
  produced, never an unhandled error.
end note
note bottom of OffDir
  The clocking view has no no-connection state: a clocking press while the
  network is down goes to Held instead — the press is kept, nothing else is
  (AC-005). Two separate no-connection states keep the retry deterministic:
  each returns to the screen that raised it.
end note
@enduml
```

**What the topology establishes.** Fifteen states. Every one is reachable from Sign-in; the only terminal states are Signed out and the sign-in refusal loop; every non-terminal screen carries the sidebar exits — Home, News, Directory, and for the HR AD group Publish news and Clocking report — back to a peer screen; every transition carries the use-case step and the constraint that guards it. The export action appears on two screens (the clocking view's history card and the report page), both as a self-transition that enters no new screen, and so do its two inline refusals — the directory unreachable (UC-009 A7) and a month that is not a calendar month (UC-009 A8, UC-010 A6) — which leave the page standing, read nothing and produce no file. The clocking press has three outcomes and the topology separates them: confirmed (Home → Home), unanswered on a network that is down or a 5xx (Home → Held, retried up to five minutes), and answered 4xx (Home → Refused, inline, no retry, and from Held → Refused when a retry is answered). A refusal is an answer — it is never retried, never reported to HR, and never shares a screen state with the expired retry window. A session that ends with the press held is answered 4xx as well and lands on the same inline notice: the pending press is cleared, nothing is replayed under another employee's session, and the exit goes to sign in again because the employee cannot act on the page without a session. There is no screen for a news archive (CON-004), none for an audit view (NFR-003), none for role or category administration (CON-005, CON-021, NFR-005), and none for a self-service clocking correction (CON-002) — the declared exclusions hold structurally, not by convention.

#### Wireframes — employee surfaces

```plantuml
@startsalt
{
  { CC Employee Portal · Cuba Corp | MT Miguel Torres · Engineering · Havana | Sign out }
  ==
  {
    * Home
    * Clock In/Out
    * News
    * Directory
    .
    -- HR Administrator --
    * Publish news
    * Clocking report
    * Worker categories
  } | {
    <b>Good morning, Miguel</b>
    Monday, June 22 · 08:14 · Corporate network
    .
    {
      <b>Today's clocking</b> | (Present since 08:02)
      .
      <b>08:14</b> | [Clock Out]
      .
      Clock-in recorded today at <b>08:02</b>.
      Press "Clock Out" when your shift ends.
    }
    .
    {
      <b>Featured</b>
      .
      HR — <b>New summer schedule starting July 1</b>
      Compressed hours 7:00-15:00 Monday to Friday.
      .
      View all news ->
    }
    .
    { <b>My clocking history — June 2026</b> | [Export CSV (HR only)] }
    { | Date | Clock In | Clock Out | Hours | Status |
      | Mon Jun 22 | 08:02 | — | — | In progress |
      | Fri Jun 19 | 07:58 | 17:03 | 9h 05m | Complete |
      | Thu Jun 18 | 08:10 | 17:00 | 8h 50m | Complete |
    }
  }
}
@endsalt
```

```plantuml
@startsalt
{
  <b>Today's clocking</b>
  .
  { <b>08:02</b> | (Clocking recorded · Present) }
  .
  Clock In recorded at <b>08:02</b> (Europe/Madrid).
  .
  The button now reads [Clock Out] — press it when your shift ends.
}
@endsalt
```

```plantuml
@startsalt
{
  { CC Employee Portal · Cuba Corp | MT Miguel Torres · Engineering · Havana | Sign out }
  ==
  {
    * Home
    * Clock In/Out
    * News
    * Directory
  } | {
    <b>News and announcements</b>
    .
    [All] [General] [HR] [IT] [Events]
    .
    {
      HR — <b>New summer schedule starting July 1</b> (featured)
      Jun 20, 2026 · by Laura Gómez
      Compressed hours 7:00-15:00 Monday to Friday during July and August.
      .
      IT — <b>Corporate email migration on Saturday</b>
      Jun 18, 2026 · by IT Support
      Email service will be unavailable on Saturday from 8:00 to 12:00.
      .
      Events — <b>Open house — Havana office</b>
      Jun 15, 2026 · by Laura Gómez
      We hold our annual open house on Friday the 27th.
    }
    .
    Read-only for employees · no comments or reactions · sorted by date descending
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { CC Employee Portal · Cuba Corp | MT Miguel Torres · Engineering · Havana | Sign out }
  ==
  {
    * Home
    * Clock In/Out
    * News
    * Directory
  } | {
    <b>Employee directory</b>
    .
    { "Search by name" | "All departments" | "All offices" | "All categories" | [Search] }
    .
    {
      { LG Laura Gómez | HR Director
        .
        Department  HR
        Office  Havana
        Email  l.gomez@cubacorp.cu
        Extension  1201
        Worker category  Full-time
      } | {
        MT Miguel Torres | Software Engineer
        .
        Department  Engineering
        Office  Havana
        Email  m.torres@cubacorp.cu
        Extension  1450
        Worker category  (blank)
      } | {
        AR Ana Ramírez | IT Analyst
        .
        Department  IT
        Office  Santiago
        Email  a.ramirez@cubacorp.cu
        Extension  2310
        Worker category  Contractor
      }
    }
    .
    Corporate data only · six fields read from Active Directory, read-only
    .
    HR Administrator only: [Worker category] [Save category]
  }
}
@endsalt
```

#### Wireframes — the AC-005 failure states and the refused press

```plantuml
@startsalt
{
  { CC Employee Portal · Cuba Corp | MT Miguel Torres · Engineering · Havana | Sign out }
  ==
  {
    * Home
    * Clock In/Out
    * News
    * Directory
  } | {
    <b>Today's clocking</b>
    .
    Network unavailable. Your clocking press is held on this
    page and retried for up to 5 minutes. The time you pressed
    is the time that will be recorded.
    .
    { Pressed at 17:03 | Retrying to reach the portal ... }
    .
    [Stop waiting]
    .
    After 5 minutes the portal stops retrying —
    report the clocking to HR.
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { CC Employee Portal · Cuba Corp | MT Miguel Torres · Engineering · Havana | Sign out }
  ==
  {
    * Home
    * Clock In/Out
    * News
    * Directory
  } | {
    <b>Today's clocking</b>
    .
    The 5-minute retry window has expired. This press was not recorded.
    .
    { Pressed at 17:03 | Not recorded }
    .
    Report the clocking to HR — HR corrects or inserts it for you.
    .
    [Dismiss]
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { CC Employee Portal · Cuba Corp | MT Miguel Torres · Engineering · Havana | Sign out }
  ==
  {
    * Home
    * Clock In/Out
    * News
    * Directory
  } | {
    <b>Today's clocking</b>
    .
    { <b>08:02</b> | (Present since 08:02) }
    .
    This press was not recorded: you already have a complete
    clocking pair for today.
    .
    Clock In 08:02 · Clock Out 17:03 · Complete
    .
    [Dismiss]
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { CC Employee Portal · Cuba Corp | MT Miguel Torres · Engineering · Havana | Sign out }
  ==
  {
    * Home
    * Clock In/Out
    * News
    * Directory
  } | {
    <b>Today's clocking</b>
    .
    This press was not recorded: your session has ended.
    .
    { Pressed at 17:03 | Not recorded }
    .
    [Sign in again]
    .
    Sign in again to clock in or out. Do not press again
    until the page has reloaded.
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { CC Employee Portal · Cuba Corp | MT Miguel Torres · Engineering · Havana | Sign out }
  ==
  {
    * Home
    * Clock In/Out
    * News
    * Directory
  } | {
    <b>News and announcements</b>
    .
    No connection. News needs the corporate network.
    Nothing is kept on this device, so nothing is shown.
    .
    [Try again]
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { CC Employee Portal · Cuba Corp | MT Miguel Torres · Engineering · Havana | Sign out }
  ==
  {
    * Home
    * Clock In/Out
    * News
    * Directory
  } | {
    <b>Employee directory</b>
    .
    No connection. This page needs the corporate network.
    Nothing is kept on this device — try again when it returns.
    .
    [Try again]
  }
}
@endsalt
```

```plantuml
@startsalt
{
  <b>Your session has expired</b>
  .
  Sign in again to continue. Any unsaved action was not recorded.
  .
  [Sign in again]
}
@endsalt
```

#### Wireframes — HR Administrator surfaces

```plantuml
@startsalt
{
  { CC Employee Portal · Cuba Corp | HR Administrator · HR AD group | Sign out }
  ==
  {
    * Home
    * Clock In/Out
    * News
    * Directory
    .
    -- HR Administrator --
    * Publish news
    * Clocking report
    * Worker categories
  } | {
    <b>Publish news item</b>
    .
    Title  [New summer schedule starting July 1   ]
    Body   [Compressed hours 7:00-15:00 Mon-Fri  ]
    Date   [2026-06-20]
    Category  ^HR        ^
    .
    Feature this item on the news banner
    .
    [Publish]  [Cancel]
    .
    Category is one of General, HR, IT, Events — no other value
    Featuring this un-features the item featured now
    The publication is audited: author, timestamp
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { CC Employee Portal · Cuba Corp | HR Administrator · HR AD group | Sign out }
  ==
  {
    * Home
    * Clock In/Out
    * News
    * Directory
    .
    -- HR Administrator --
    * Publish news
    * Clocking report
    * Worker categories
  } | {
    <b>Edit news item</b>
    .
    Title  [New summer schedule starting July 2   ]
    Body   [Compressed hours 7:00-15:00 Mon-Fri  ]
    Date   [2026-06-20]
    Category  ^IT        ^
    .
    Feature this item on the news banner
    .
    [Save changes]  [Cancel]
    .
    The same item keeps its identity — no new publication is created
    Category is one of General, HR, IT, Events — no other value
    Saving is audited: author, timestamp — exactly like the publication
    Featuring this item un-features the item featured now
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { CC Employee Portal · Cuba Corp | HR Administrator · HR AD group | Sign out }
  ==
  {
    * Home
    * Clock In/Out
    * News
    * Directory
    .
    -- HR Administrator --
    * Publish news
    * Clocking report
    * Worker categories
  } | {
    { <b>News items — HR</b> | [Publish new item] }
    .
    { | Title | Category | Date | Status | Featured | Actions |
      | New summer schedule starting July 1 | HR | Jun 20 | Published | Featured | [Edit] [Unpublish] [Unfeature] |
      | Corporate email migration on Saturday | IT | Jun 18 | Published | — | [Edit] [Feature] |
      | Open house — Havana office | Events | Jun 15 | Published | — | [Edit] [Feature] |
      | Old parking notice | General | Jun 02 | Unpublished | — | (hidden from employees) |
    }
    .
    [Unpublish] hides the item — it is never deleted
    [Feature] un-features the item featured now
    Every publish, edit and unpublish is audited: author, timestamp
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { CC Employee Portal · Cuba Corp | HR Administrator · HR AD group | Sign out }
  ==
  {
    * Home
    * Clock In/Out
    * News
    * Directory
    .
    -- HR Administrator --
    * Publish news
    * Clocking report
    * Worker categories
  } | {
    { <b>Clocking report — June 2026</b> | [< May] [June 2026] [July >] [Export CSV] }
    .
    { | Employee | Date | Clock In | Clock Out | Hours | Status | Corrected |
      | a.gomez — Ana Gómez | Mon Jun 22 | 08:02 | 17:03 | 8.25 | Complete | N |
      | a.gomez — Ana Gómez | Tue Jun 23 | 08:02 | — | — | Incomplete | N |
      | l.ruiz — Luis Ruiz | Wed Jun 24 | 08:10 | 16:40 | 8.50 | Complete | N |
      | a.gomez — Ana Gómez | Thu Jun 25 | 08:01 | 17:05 | 9.07 | Complete | Y |
    }
    .
    [Correct or insert clocking]  opens the correction form
    .
    A day with no clocking shows no row — the portal records clockings, not absences
    Export CSV writes exactly: EmployeeId, FullName, WorkerCategory, Date,
    ClockIn, ClockOut, HoursWorked, Corrected
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { CC Employee Portal · Cuba Corp | HR Administrator · HR AD group | Sign out }
  ==
  {
    * Home
    * Clock In/Out
    * News
    * Directory
    .
    -- HR Administrator --
    * Publish news
    * Clocking report
    * Worker categories
  } | {
    { <b>Clocking report</b> | Month [June 2026] | [Export CSV] }
    .
    <b>This month cannot be read</b>
    .
    Choose a month from January to December with a four-digit year.
    Nothing was read and no file was produced.
  }
}
@endsalt
```

The last wireframe is the inline refusal of UC-009 A8 and UC-010 A6 — the same pattern as UC-009 A7 (directory unreachable): it is an inline state of the page that raised the request, not a screen of its own. The Clocking view's export control raises the same refusal in the same way.

```plantuml
@startsalt
{
  <b>Correct or insert clocking</b>
  .
  Employee  Ana Gómez (a.gomez)
  Date      2026-06-23
  .
  ( ) Correct the existing clocking
  ( ) Insert a clocking that was never recorded
  .
  Clock In    [08:02]
  Clock Out   [17:03]
  .
  Reason (required)
  [Employee forgot to clock out — reported to HR   ]
  .
  [Save correction]  [Cancel]
  .
  The original record is kept — never overwritten, never deleted
  The correction is audited: who, when, previous value, reason
  The day then exports with Corrected = Y
  A clocking never crosses midnight
}
@endsalt
```

```plantuml
@startsalt
{
  { <b>Employee directory — HR Administrator</b> }
  .
  { "Search by name" | "All departments" | "All offices" | "All categories" | [Search] }
  .
  {
    { LG Laura Gómez | HR Director
      .
      Department  HR
      Office  Havana
      Email  l.gomez@cubacorp.cu
      Extension  1201
      Worker category  ^Full-time      ^
    } | {
      MT Miguel Torres | Software Engineer
      .
      Department  Engineering
      Office  Havana
      Email  m.torres@cubacorp.cu
      Extension  1450
      Worker category  ^(blank)        ^
    }
  }
  .
  [Save category]  [Clear category]
  .
  Worker category is the only field the portal owns — the other six are
  read from Active Directory and cannot be edited here
  Four values only: Full-time, Part-time, Contractor, Intern
  Saving or clearing is audited: author, timestamp
}
@endsalt
```

#### Storyboard walks

Two walks draw the screen path across screens, naming the boundary class of the Design Model on each step: the HR oversight walk (UC-010 → UC-011 → UC-009) and the news lifecycle (UC-003 → UC-002 → UC-004 → UC-005).

```plantuml
@startuml
title Storyboard walk — HR oversight: spot the incomplete day, correct it, export the month (UC-010, UC-011, UC-009)

|HR Administrator|
start
:Sidebar "Clocking report" — CLS-007 Clocking report;

if (Is the chosen month a calendar month?) then (no — UC-010 A6, UC-009 A8)
  |Portal|
  :Inline refusal on this same screen — the page stays
rendered, nothing is read, no file is produced;
  stop
else (yes)
  |Portal|
  :CLS-007 Clocking report — the chosen month;
  :One row per employee per calendar day with a clocking;
endif

|HR Administrator|
:Sees a row: Tue Jun 23 · 08:02 · — · Incomplete · Corrected N;

if (Act on it now?) then (no)
  |HR Administrator|
  :Press [Export CSV] — the file carries the same rows;
  stop
else (yes)
  |HR Administrator|
  :Press [Correct or insert clocking];
  |Portal|
  :CLS-008 Correction form — employee and date carried over;
endif

|HR Administrator|
:Choose Insert or Correct, enter the times, enter the reason;
|Portal|
if (Valid: one Madrid day, no second pair, reason present?) then (no)
  :Inline refusal — form stays open, nothing recorded;
  |HR Administrator|
  :Correct the form and resubmit;
  stop
else (yes)
  :Record the correction as a new fact — the original is kept;
  :Write the audit record — who, when, previous value, reason;
  :Mark the day Corrected = Y;
  |HR Administrator|
  :Back on Clocking report — the row reads 08:02 · 17:03 · 8.25 · Complete · Corrected Y;
  :Press [Export CSV];
  |Portal|
  :The month's file is produced — eight columns in the declared order;
  stop
endif

legend right
  FR-010 the view changes nothing — the correction is UC-011's
  FR-011 one pair per day, original never overwritten, reason mandatory
  FR-009 ClockOut and HoursWorked empty where no clock-out exists — never a zero
  UC-009 A7 directory unreachable — the export is refused inline, no partial file
  UC-009 A8 and UC-010 A6 — a month that is not a calendar month is refused inline
  on the screen that raised the request, never as an unhandled error
endlegend
@enduml
```

```plantuml
@startuml
title Storyboard walk — the news lifecycle across the HR screens and the employee view (UC-002, UC-003, UC-004, UC-005, UC-006)

|HR Administrator|
start
:Sidebar "Publish news" — CLS-005 News view (HR);
:Press [Publish new item] — CLS-006 News form;
:Title, body, date, category from the four declared values;
if (Featured flag set on the same form?) then (yes)
  :The item featured now is un-featured in the same action (CON-003);
else (no)
endif
:Press [Publish] — audited: author, timestamp;

|Employee|
:CLS-003 News view — the item at the top, newest first;
if (Item flagged featured?) then (yes)
  :Shown as the banner at the top — the only banner;
else (no)
  :Listed without a banner;
endif

|HR Administrator|
:Correct a typo — the same item, same identity, no republish (FR-004);
:Saving writes one audit row — author, timestamp;

|HR Administrator|
if (Unpublish the item?) then (yes)
  :Item hidden from employees — never deleted (CON-004);
  if (Was it the featured one?) then (yes)
    :Un-featured in the same action — no other item is promoted;
  else (no)
  endif
  |Employee|
  :The item is gone from the list — no archive screen exists;
else (no)
endif
stop

legend right
  FR-003 publish — CON-021 category closed list of four
  FR-004 edit — audited exactly like the publication
  FR-005 unpublish — hides, never deletes; un-features, promotes nothing
  FR-006 featured flag — manual only, at most one at any moment
  CON-003 the invariant holds wherever the change comes from
endlegend
@enduml
```

```plantuml
@startuml
title Storyboard walk — the clocking press: confirmed, held, refused (UC-001, AC-005, CON-001, SS-01)

|Employee|
start
:CLS-002 Clocking view — the one button matching the status;

if (Press accepted?) then (yes)
  |Portal|
  :INT-001 RecordPressAsync answers with the recorded time;
  |Employee|
  :Confirmation — the time in Europe/Madrid, under 1 second (NFR-001);
  stop
else (no answer — network down or 5xx)
  |Portal|
  :CLS-011 page script holds the press in localStorage
and retries with the same timestamp and idempotency key (AC-005);
  if (Answered 4xx during the window?) then (yes)
    :The retry is answered — the pending press is cleared
and the inline notice names the server's reason;
    stop
  elseif (Answered within 5 minutes?) then (yes)
    |Employee|
    :Confirmation — the time the employee pressed;
    stop
  else (no)
    |Employee|
    :"Press reported to HR" — the clocking is reported outside the portal (SS-12);
    stop
  endif
else (refused — the portal answered 4xx)
  |Portal|
  :Inline refusal on the clocking card — the pending press is cleared,
no retry, no "report it to HR" notice (CON-001, SS-01);
  |Employee|
  :Rule refusal: dismisses the notice — the card shows the status and its one button;
  :Session answer: chooses [Sign in again] — the press was not recorded;
  stop
endif

legend right
  CON-001 at most one pair per employee per calendar day; a pair never crosses midnight
  AC-005 the held press is the ONLY retried path — a 4xx answer is never retried
  SS-08 one press, one idempotency key; a duplicate is a no-op
  SS-01 a press held under an earlier session is discarded at the next sign-in
  NFR-001 the clocking operation answers in under 1 second
endlegend
@enduml
```

#### Acceptance criteria the storyboards carry

| Criterion | What the storyboard shows |
|---|---|
| AC-001 — clock in and out without help from HR or the development team | The clocking view is the landing screen after sign-in; one button, labelled Clock In or Clock Out by the employee's current status (CON-001); the confirmation carries the recorded time |
| AC-002 — HR publishes a news item without technical assistance | The News form holds title, body, date and category on one screen; the category is a select over the four declared values (CON-021); the feature flag sits on the same form |
| AC-003 — a colleague's phone or email found in under 10 seconds | One search field over name, department or office, a category filter, and one person card per colleague carrying the six AD fields plus the category (FR-007) |
| AC-004 — 80% of employees complete one clocking with no prior training | The same single-button clocking view, reached immediately after sign-in — no instruction, no help page, no second control |
| AC-005 — a clocking made during a 5-minute network outage is not lost | The Held state keeps the press in the browser, shows the pressed time and retries; the press reported to HR state follows the expired window; a 4xx answer — a rule refusal or an ended session — clears the pending press, names its reason and does not retry; a press held under an earlier session is discarded at sign-in and never delivered under the next employee's session; the directory and news show the no-connection message and cache nothing |

### Audit subject required per audited use case

Five use cases oblige their audit record to name a subject — the thing the row attests. The record content each event carries is SS-03's (Supplementary Specification); what this model states is the subject obligation, because a row naming only who and when cannot answer which item, whose category or whose day the event touched: the event plus the actor do not identify its subject.

| Requirement in the use case | Subject the audit row must name |
|---|---|
| UC-003 Publish News Item | the news item published |
| UC-004 Edit Published News Item | the news item edited |
| UC-005 Unpublish News Item | the news item unpublished |
| UC-008 Assign Worker Category | the worker whose category changed |
| UC-011 Correct or Insert Clockings | the worker AND the calendar date |

UC-011 is the audited event that also carries a previous value and a free-text reason (CON-002, SS-12). The employee's own clock-in or clock-out press (UC-001) is not an audited event (SS-03).

```plantuml
@startuml
title Portal — the audit subject each audited use case requires (NFR-003, SS-03)

skinparam classAttributeIconSize 0

package "The use-case end — what each postcondition requires" as REQ {
  class "UC-003 Publish News Item" as UC003
  class "UC-004 Edit Published News Item" as UC004
  class "UC-005 Unpublish News Item" as UC005
  class "UC-008 Assign Worker Category" as UC008
  class "UC-011 Correct or Insert Clockings" as UC011
}

class "CLS-025 AuditRecord\nINT-008 IAuditTrail\n(Design Model)" as AUD

UC003 --> AUD : names the news item published
UC004 --> AUD : names the news item edited
UC005 --> AUD : names the news item unpublished
UC008 --> AUD : names the worker whose category changed
UC011 --> AUD : names the worker and the calendar date

note bottom of AUD
  NFR-003 and SS-03 hold the record content.
  An audit row that names only who and when cannot
  answer which item, whose category, or whose day
  it attests — the event plus the actor do not
  identify its subject.
  UC-011 is the audited event that also carries a
  previous value and a free-text reason (CON-002).
end note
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

### Steward review of the use-case ends of traced edges

Formal Trace Registration by the System Analyst — the five edges whose use-case end is declared in this artifact and whose other end changed this cycle. Each changed end was read against the use case it lands on; the use-case specification stands as written.

| Edge | End that changed | What the review reads at the use-case end |
|---|---|---|
| SEQ-001 → UC-001 | the realization amended for the API-001 answer table — the 401 refusal at the clocking POST | UC-001 states the refusal of a press by SS-01: the exception path (the press is not stored, the employee is asked to sign in again) and the inline refused-press state of the clocking card carry it, with no retry and no report-to-HR notice |
| R014 → UC-001 | the retirement the Risk List records | UC-001 A2 and its AC-005 acceptance points hold the press in localStorage and retry it — the use case claims nothing the retirement withdraws |
| R014 → UC-007 | the retirement the Risk List records | UC-007 reads the six AD fields over LDAP by id (CON-006, CON-007) with A1 for an empty job title or extension (R001) — no local copy is claimed |
| TC-057 → UC-009 | the Issue #34 restatement the Test Case records | UC-009 A8 and the exception path carry the inline refusal of an absent or non-calendar month: nothing read, no file produced, the page stays rendered |
| TC-057 → UC-010 | the Issue #34 restatement the Test Case records | UC-010 A6 carries the same inline refusal on the overview screen, matching UC-009 A8 |

This registration covers the use-case ends of these five edges. The opposite ends are registered by the owners of the artifacts that declare them.

```plantuml
@startuml
title Portal — Use-Case Model: steward registration of the five changed use-case ends

skinparam classAttributeIconSize 0

package "Source ends changed this cycle" as SRC {
  class "SEQ-001\n(Design Model)" as SEQ
  class "R014\n(Risk List)" as R014
  class "TC-057\n(Test Case)" as TC057
}

package "Use-case ends — this artifact" as UCE {
  class "UC-001 Clock In and Clock Out" as UC001
  class "UC-007 Search Employee Directory" as UC007
  class "UC-009 Export Monthly Clocking CSV" as UC009
  class "UC-010 View All Employees' Clockings" as UC010
}

SEQ --> UC001 : Realizes — reviewed
R014 --> UC001 : DependsOn — reviewed
R014 --> UC007 : DependsOn — reviewed
TC057 --> UC009 : Tests — reviewed
TC057 --> UC010 : Tests — reviewed

note bottom of UCE
  Formal Trace Registration, System Analyst.
  Each changed source end was read against the use case it lands on, and the
  use-case specification stands as written: UC-001 states the refusal of the
  press (exception path and A5 — SS-01); UC-009 A8 and UC-010 A6 state the
  inline month refusal; UC-007 reads the directory under CON-006 and CON-007.
  This registration covers the use-case ends only; the other ends of these
  edges are registered by their own stewards.
end note
@enduml
```

