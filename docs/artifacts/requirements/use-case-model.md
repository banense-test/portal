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
#### UC-001 Clock In and Clock Out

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

| Path | Portal response | Nothing left behind |
|---|---|---|
| The clocking POST is refused by authorization (SS-01, SS-02) | the press is not stored; the employee is asked to sign in again | no clocking, no audit record |
| A Clock Out press arrives when no clock-in exists for today | refused — there is no open pair to close (CON-001) | no clocking |
| The retry window of 5 minutes expires | the browser stops retrying and tells the employee to report the clocking to HR (AC-005) | the browser holds no stale press |

**Scenario walk — concrete cases**

| # | Employee | Situation | Expected outcome |
|---|---|---|---|
| 1 | Ana, office Madrid, 08:02 | First press of the day; network healthy | Clock-in stored at 08:02 (UTC stored, 08:02 shown); confirmation within 1 s |
| 2 | Ana, 17:03 | Second press; network dropped for 90 s at 17:03 | Press held in localStorage; POST retried at 17:04:30 with the 17:03 timestamp; stored as 17:03, not 17:04 |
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
| Audit record written on the ordinary press | none — the stored clocking row already carries who and when | SS-03 |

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
  CON-001 at most one pair per day, a pair never crosses midnight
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
