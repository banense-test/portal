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
#### UC-007 Search Employee Directory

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
- **A2 — LDAP is unreachable, or the corporate network is down.** The page shows the no-connection message; nothing is cached locally, so there is nothing to serve from a stale copy (AC-005).
- **A3 — the category filter is applied and a colleague has no category.** That entry is excluded from the filtered result; unfiltered it appears with a blank category column (CON-005).
- **A4 — the criteria match no entry.** The empty result list is shown; the four category values remain the only filter values.
- **A5 — the criteria are empty and no filter is chosen.** The directory is not a full dump: an empty search shows no result list until a criterion or a filter is given.

**Exception paths**

| Path | Portal response | Nothing left behind |
|---|---|---|
| LDAP read times out or fails | the no-connection message; a retry re-reads AD (AC-005) | no cached directory page, no partial list |
| The session is no longer authenticated (SS-01) | the request is refused; the page asks to sign in again | no directory data rendered |
| An AD entry carries an attribute the portal does not map | the entry shows the six declared fields only — no extra attribute of AD is surfaced | no employee field beyond the declared six plus category |

**Scenario walk — concrete cases**

| # | Employee searching | Situation | Expected outcome |
|---|---|---|---|
| 1 | Ana, office Madrid | Searches "Bermúdez" by name | Entry shows name, job title, department, office, email, extension and category; phone and email found well inside 10 seconds (AC-003) |
| 2 | Ana | Filters by worker category "Contractor" with no text criterion | Only entries whose category is Contractor; interns and uncategorised colleagues are not listed |
| 3 | Luis, office Valencia | Searches by department "Finance" | Entries of that department across all three offices; an entry with an empty extension shows the field blank (R001) |
| 4 | Marta, office Sevilla | Searches while the network is down | The no-connection message; no cached list is shown (AC-005) |
| 5 | Ana | Searches a colleague with no worker category assigned | The entry appears with the category column blank — no default invented (CON-005) |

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
