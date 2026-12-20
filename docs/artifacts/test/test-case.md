## Document Control
- Phase: Elaboration
- Status: Draft — Elaboration iteration 3; verdicts recorded from Architecture Test Execution at CI run 50650173709 (composed candidate ref) and run 50634013952 (head of `main`)
- Milestone Target: Lifecycle Architecture (LCA)
## Test Scope
**What this catalog holds.** Sixty-five Test Cases, TC-001..TC-065, each with a precondition, input data, an expected outcome, a pass/fail criterion, the interface point the outcome is observed at and its automation or evidence source. TC-047..TC-055 were designed in Elaboration iteration 2 out of the Coverage Gaps enumeration. TC-056..TC-065 were designed in Elaboration iteration 3: TC-056 and TC-057 out of two gap rows on the HR report page, TC-058..TC-065 out of the constraints `deploy/sql/0001_baseline.sql` declares and no Test Case fired.

**The verdicts after the Elaboration iteration 3 Architecture Test Execution**, read at CI run 50650173709 on the composed candidate ref `feature/E3-R014-composition-root` at e94517a2, and for the store cases at run 50634013952 on the head of `main` at 4734ab45. Nineteen **Pass**, one **Fail** (TC-056 — Issue #27), eighteen **Partial**, twenty-four **Blocked**, three **Not run** (the human-measured thresholds, TC-043, TC-044, TC-054). The per-case verdict, the assertion that decides it and the change request behind every Partial and Blocked case are in **Architecture Test Execution Findings** under Test Case Catalog.

**The regression set this execution re-runs.** The cases that had reached Pass or Partial at the E-2 execution — TC-033 Pass, TC-002 and TC-037 Partial — are re-executed on the ref read: TC-033 repeats as Pass, TC-002 and TC-037 repeat as Partial with a further sub-assertion each. No case that had passed before regressed.

**The use cases this iteration selects.** Elaboration E-3 proves the three High-volatility use cases of the Use-Case Model by execution: UC-001 Clock In and Clock Out (FR-001), UC-007 Search Employee Directory (FR-007), UC-009 Export Monthly Clocking CSV (FR-009). The store invariants, the two AD-group authorisation levels and the audit attribution that these rest on are covered at the boundary the Software Architecture Document names, and the UI baseline is covered by the accessibility and language cases.

**The mandatory Test Case.** TC-001 — a clocking press held in localStorage and retried for up to 5 minutes, stored with the client timestamp — with TC-002 (a repeated idempotency key stores no second clocking) and TC-003 (the window expires at 5 minutes) are the Development Case's mandatory Test Case for AC-005. TC-047 and TC-048 extend the same path to the two failures the first three cannot see: the session expiring inside the hold, and the page reloading during it. TC-001 and TC-002 are Partial and TC-003 is Blocked at this execution: the server half executes, the client half awaits the harness Issue #5 names.

**Out of this catalog.** End-to-end verification of product behaviour, which is Construction's (Construction C-1 to C-3). Test Cases for UC-002, UC-003, UC-004, UC-005, UC-006, UC-008, UC-010 and UC-011 land with the iterations that build them — except where a mechanism of one of them is a store invariant, a baseline constraint or an audit row this iteration already exercises (TC-035, TC-036, TC-040, TC-058, TC-059, TC-061, TC-062, TC-063, TC-064, TC-065). Validation of the real Keycloak and Active Directory is Infrastructure's with HR and is not a Test Case of this effort; every case runs against the CON-017 stand-ins.

**Declared requirements that carry no Test Case here.** NFR-002 (availability Mon–Fri 07:00–19:00) and NFR-007 (internal-network-only reachability) are observations on the corporate estate, not CI-testable behaviour; the Test Evaluation Summary assigns each to human measurement or inspection of the record. No Test Case in this catalog claims either.

**Two evidence sources, kept apart.**

| Evidence source | Cases | What it can close |
|---|---|---|
| Hosted CI of the SCM provider, against the CON-017 stand-ins and an ephemeral PostgreSQL 18 (CON-015, CON-013) | TC-001..TC-042, TC-045..TC-053, TC-055..TC-065 | the portal's own behaviour — capture and de-duplication, the LDAP read, the CSV contract, the store invariants and baseline constraints, the correction path, authorisation, audit rows, the UI baseline, the report page's month reference |
| Human measurement on the corporate network (R010) | TC-043, TC-044, TC-054 | NFR-001's two thresholds as the employee experiences them, on the clocking page and on the directory page; a deviation is a Change Request, never self-granted |

A case whose outcome needs a build run cites the Risk List's R011 row for the condition that the run must describe the then-head of `main`; this catalog restates neither the observation nor a run id. The audit-class Realizes edges whose use-case ends this catalog's Tests edges reach through are recorded at Use-Case Model#F5.

**[OMITTED: Test Plan — trigger not fired (Development Case § Optional Artifact Triggers: no formal delivery, regulatory audit or contractual test reporting). The Iteration Plan defines this iteration's testing scope; the Test Evaluation Summary carries the mission and its verdict.]**

### Coverage Gaps

**What this enumeration is.** The ranked test ideas derived from the declared boundary — every use case scenario (main, alternative, exception), the twelve supplementary mechanisms SS-01..SS-12, the nine NFRs, the twenty-one constraints and the five acceptance criteria — scored by probability of failure times impact on stakeholder value. An idea that a registered TC-NNN already hunts is recorded in the `Ideas` block of the Test Case group that carries the case, with its boundary values and expected results. An idea whose rank is 1 or 2 and that no TC-NNN hunts stands below as a gap for the Test Designer to turn into a TC-NNN. A gap is a finding, not a waiver.

**Ranking scale.** Rank 1 — the failure silently corrupts a record the export, the audit trail or the directory reports as fact, or lets a declared invariant break where no one sees it. Rank 2 — the failure breaks a declared invariant or refuses a path a stakeholder relies on, visibly. Rank 3 — a visible deviation the employee or HR notices on screen. Rank 4 — cosmetic. Rank 3 and rank 4 ideas stand in the `Ideas` blocks and are not listed as gaps.

**Gaps converted into Test Cases in Elaboration iteration 2.** Nine ideas of the enumeration were turned into TC-047..TC-055, because each hunts a failure on one of the three use cases E-2 proves.

| Idea | Now covered by | Targets |
|---|---|---|
| a session expiring inside the 5-minute retry hold | TC-047 | UC-001, AC-005, NFR-004, SS-01 |
| a page reload inside the hold losing the press or minting a new key | TC-048 | UC-001, AC-005, SS-08 |
| the day after an incomplete day offering Clock Out for yesterday | TC-049 | UC-001, CON-001 |
| a refused press retrying from the held queue | TC-050 | UC-001, CON-001, AC-005 |
| LDAP filter metacharacters in a search criterion | TC-051 | UC-007, CON-006 |
| a `FullName` carrying a comma or a quote misaligning the CSV columns | TC-052 | UC-009, FR-009, SS-07 |
| `HoursWorked` on a DST transition day computed from wall-clock | TC-053 | UC-009, FR-009, CON-008 |
| the directory page load exceeding NFR-001's threshold | TC-054 | NFR-001, UC-007, R006 |
| an anonymous request served — the SSO boundary bypassed | TC-055 | NFR-004, SS-01, every UC |

**Gaps converted into Test Cases in Elaboration iteration 3.** Seven rank 1 and rank 2 rows of this ledger became TC-056..TC-059 and TC-062, TC-064, TC-065 — each hunts a failure on one of the three use cases E-3 proves (UC-001, UC-007, UC-009) or on the store constraint that decides its export. Three further cases, TC-060, TC-061 and TC-063, were minted from the baseline schema read for the constraint assertions Issue #19 names and no TC-NNN hunted; they carry no gap-row number.

| Idea | Now covered by | Targets |
|---|---|---|
| a day corrected twice: the supersession chain resolves to an intermediate row | TC-064 | UC-011, UC-009, FR-009, CON-002, SS-12 |
| a worker category outside the four closed values is accepted and stored | TC-059 | UC-008, CON-005 |
| a clocking correction with an empty free-text reason is stored | TC-065 | UC-011, CON-002, NFR-003 |
| a correction whose time falls on another calendar date is stored | TC-062 | UC-011, CON-001 |
| a published news item carrying a category value outside the four is stored | TC-058 | UC-003, CON-021 |
| a malformed month reference on the HR report page reaches the month window | TC-056 | UC-009, FR-010 |
| the report page's default month resolved from the UTC date | TC-057 | UC-009, CON-008, FR-009 |
| a clocking row whose shape the baseline forbids — kind, key origin, self-supersession | TC-060 | CON-001, CON-002, TBL-001 |
| a reference naming no existing row, or a referenced news item deleted | TC-061 | CON-002, NFR-003, TBL-001, TBL-004 |
| a correction superseding a row of another employee, date or kind | TC-063 | CON-002, TBL-001 |

**The rows still open.** Twelve ideas carry no TC-NNN, numbered by rank; no idea was dropped and every converted row keeps its number.

| Idea | Now covered by | Targets |
|---|---|---|
| row 2 — an unpublished news item stays reachable by a direct identifier or URL | open — no TC-NNN | UC-002, FR-005, CON-004 |
| row 3 — two HR sessions each feature a different item at the same moment | open — no TC-NNN | UC-006, FR-006, CON-003 |
| row 4 — unpublishing the featured item leaves the flag on, or promotes another item | open — no TC-NNN | UC-005, FR-005, CON-003, CON-004 |
| row 6 — clearing a worker's category leaves the link row, drops the person, or writes no audit row | open — no TC-NNN | UC-008, CON-005, CON-007, NFR-003 |
| row 8 — the HR clocking overview writes — a read that inserts a row, or audits every page view | open — no TC-NNN | UC-010, FR-010 |
| row 10 — the HR clocking overview omits an incomplete day | open — no TC-NNN | UC-010, FR-010, FR-009 |
| row 11 — a correction whose clock-out precedes its clock-in is exported as a negative HoursWorked | open — no TC-NNN | UC-011, UC-009, FR-009 |
| row 13 — an edit writes no audit row of its own, or an unpublished item is edited back into view | open — no TC-NNN | UC-004, NFR-003, CON-004 |
| row 14 — an item is featured by a rule of the portal's own | open — no TC-NNN | UC-006, CON-003 |
| row 15 — the news view shows a cached list while the corporate network is down | open — no TC-NNN | UC-002, AC-005 |
| row 16 — a category assignment or a clear writes to Active Directory | open — no TC-NNN | UC-008, CON-006, CON-007 |
| row 17 — a screen is rendered outside the mandatory design reference | open — no TC-NNN | CON-019, NFR-008 |

```plantuml
@startuml
title Portal — coverage matrix: the declared boundary against the Test Cases registered in the catalog

skinparam classAttributeIconSize 0

class "UC-001 Clock In and Clock Out — FR-001" as UC1 {
  registered : TC-001 to TC-011, TC-033, TC-047 to TC-050, TC-060
  verdict : covered
  gap rows naming this item : none
}

class "UC-007 Search Employee Directory — FR-007" as UC7 {
  registered : TC-012 to TC-019, TC-051, TC-054
  verdict : covered
  gap rows naming this item : none
}

class "UC-009 Export Monthly Clocking CSV — FR-009" as UC9 {
  registered : TC-020 to TC-032, TC-052, TC-053, TC-056, TC-057, TC-064
  verdict : covered
  gap rows naming this item : none
}

class "UC-010 View All Employees Clockings — FR-010" as UC10 {
  registered : none — TC-056 and TC-057 at the report page's month guard and default month only
  verdict : no Test Case
  gap rows naming this item : 8, 10
}

class "UC-011 Correct or Insert Clockings — FR-011" as UC11 {
  registered : none — TC-062, TC-063, TC-064 at the correction path, TC-036 and TC-040 at mechanism level
  verdict : no Test Case
  gap rows naming this item : 11
}

class "UC-002 Read Internal News — FR-002" as UC2 {
  registered : none
  verdict : no Test Case
  gap rows naming this item : 2, 15
}

class "UC-003 Publish News Item — FR-003" as UC3 {
  registered : none — the audit mechanism TC-040, the category CHECK TC-058
  verdict : no Test Case
  gap rows naming this item : 12
}

class "UC-004 Edit Published News Item — FR-004" as UC4 {
  registered : none — the audit mechanism only, TC-040
  verdict : no Test Case
  gap rows naming this item : 13
}

class "UC-005 Unpublish News Item — FR-005" as UC5 {
  registered : none — the store invariant only, TC-035
  verdict : no Test Case
  gap rows naming this item : 2, 4
}

class "UC-006 Feature News Item — FR-006" as UC6 {
  registered : none — the store invariant only, TC-035
  verdict : no Test Case
  gap rows naming this item : 3, 14
}

class "UC-008 Assign Worker Category — FR-008" as UC8 {
  registered : none — the audit row TC-040, the category CHECK TC-059
  verdict : no Test Case
  gap rows naming this item : 5, 6, 16
}

class "NFR-001 response time" as NFR1 {
  registered : TC-043, TC-044 — the clocking page and the press; TC-054 — the directory page load
  verdict : partly covered
  gap rows naming this item : none
}

class "NFR-004 corporate SSO — no anonymous route" as NFR4 {
  registered : TC-055 — the anonymous request; TC-038 and TC-039 use authenticated sessions
  verdict : covered at the anonymous boundary
  gap rows naming this item : none
}

class "CON-019 design reference conformance" as CON19 {
  registered : none — TC-041 checks the accessibility thresholds only
  verdict : no Test Case
  gap rows naming this item : 17
}

class "CON-021 news category closed list" as CON21 {
  registered : TC-058 — the store CHECK; no screen path until UC-003 is built
  verdict : covered at the store
  gap rows naming this item : 12
}

class "Coverage Gaps — the ranked rows" as GAPS {
  rows still open : 12 — rows 2, 3, 4, 6, 8, 10, 11, 13, 14, 15, 16, 17
  converted in Elaboration iteration 3 : 7 gap rows plus 3 constraint cases became TC-056 to TC-065
  converted in Elaboration iteration 2 : 9 ideas became TC-047 to TC-055
  owner of the remedy : Test Designer — mints the TC-NNN
}

class "Mechanism coverage already registered" as MECH {
  store invariants : TC-033, TC-034, TC-035, TC-037
  baseline CHECKs and keys : TC-058, TC-059, TC-060, TC-061
  correction path : TC-036, TC-062, TC-063, TC-064, TC-065
  authorisation : TC-038, TC-039
  audit subject columns : TC-040
  UI baseline : TC-041, TC-042, TC-045, TC-046
  anonymous route : TC-055
  report page month reference : TC-056, TC-057
}

UC1 ..> GAPS
UC7 ..> GAPS
UC9 ..> GAPS
UC10 ..> GAPS
UC11 ..> GAPS
UC2 ..> GAPS
UC3 ..> GAPS
UC4 ..> GAPS
UC5 ..> GAPS
UC6 ..> GAPS
UC8 ..> GAPS
NFR1 ..> GAPS
NFR4 ..> GAPS
CON19 ..> GAPS
CON21 ..> GAPS

MECH ..> GAPS : covers the mechanism surface of the three use cases

note bottom of GAPS
  Sixty-five Test Cases are registered. Three use cases carry end-to-end
  Test Cases: UC-001, UC-007 and UC-009 — the three the Iteration Plan
  selects for Elaboration E-3. The other eight land with the iterations
  that build them; until then a high-risk idea for one of them is a gap,
  not a waiver. A gap is one numbered row: the failure, the UC-NNN or
  NFR-NNN it targets, its rank. Row numbers are stable — a converted row
  keeps its number in the converted table.
end note
@enduml
```

#### Declared items that carry no test idea

A declared item with no test idea is a finding unless the evidence that decides it is not a test. Each row names what decides it instead, and none is waived silently.

| Declared item | Why no test idea is stated | What decides it instead |
|---|---|---|
| NFR-002 availability Mon–Fri 07:00–19:00 | an observation of the portal answering throughout the window on the corporate network — not CI-testable behaviour | human observation inside the window (R010) |
| NFR-007 internal-network-only reachability | reachability of the bound endpoint on the corporate estate | inspection of the record for the PortalEndpoint binding, corroborated by human measurement (R010) |
| NFR-006 current Chrome and Edge | a condition on the workstations the employees use; no Test Case renders the portal in those two browsers beyond TC-043's named browser | the human-measured round TC-043 runs in current Chrome and Edge; a browser outside the two is a `[RECOMMENDATION — requires CR]`, not a test |
| CON-010, CON-014 | Infrastructure's operating arrangement and the intra-network position of Keycloak — a property of the estate, not of the portal's behaviour | inspection of the record; the deployment view |
| CON-015 | the hosted CI holding no production credential and never deploying | inspection of the CI workflow and the record |
| CON-016 | no token cap exists and none is to be set | the Iteration Assessment's measured spend |
| CON-018 | the portal starts empty and records clockings from go-live — a property of the first deployment, with no import path to exercise | inspection of the record; no migration exists to test |
| CON-020 | PostgreSQL backup and restore is Infrastructure's existing practice | Infrastructure's written confirmation and verified restore test |
| CON-011, CON-013 | the pinned stack — .NET 10 and PostgreSQL 18 major | the build the Test Cases run against reports both; the version is a property of the run, not a test idea |
| AC-001, AC-002, AC-003, AC-004 | conditions on people using the live portal on the corporate network (200 employees, 3 offices) | human measurement bound to Transition T-1 as queue time (R010); AC-005's mechanism is covered by TC-001 to TC-003 and TC-047, TC-048, TC-050 |
| SS-10 no data migration | a project-level constraint with no runtime path | inspection of the record; the store starts empty |
| SS-11 internal-network-only | the portal's reachability outside the corporate network | inspection of the record; no Test Case proves reachability, as the Test Evaluation Summary records |

**Ideas for the eight use cases the Iteration Plan does not select this iteration.** UC-002, UC-003, UC-004, UC-005, UC-006, UC-008, UC-010 and UC-011 carry no end-to-end Test Case at Elaboration E-3 — they are designed against the baseline and built in Construction C-2 and C-3. Their rank 1 and rank 2 ideas stand above as gap rows, so the Test Designer finds them before the iteration that builds them. The rank 3 and rank 4 ideas for those use cases are not yet enumerated; they are derived when those use cases enter an iteration's test scope, from the Use-Case Model's alternatives and exception paths, and are held here in no other form.

### Test automation architecture

```plantuml
@startuml
title Portal — test automation architecture: drivers, the system under test, the stand-ins and the CI boundary

skinparam componentStyle rectangle

package "Test automation — tests/ area of the Implementation View" {
  component "Test Cases TC-001..TC-065\none automated assertion per case" as CASES
  component "Driver — clocking press driver\nPOSTs client timestamp + idempotency key" as DRV_CLK
  component "Driver — clocking page script harness\nlocalStorage queue + retry timer, 5-minute window" as DRV_JS
  component "Driver — HR page driver\nCLS-002 and CLS-007 month reference and default month" as DRV_PAGE
  component "Driver — CSV export reader\nparses the header and the eight fields" as DRV_CSV
  component "Driver — audit reader\nreads TBL-004 directly from the store" as DRV_AUD
  component "Harness — schema migrator\napplies deploy/sql/0001_baseline.sql" as HAR_MIG
  component "Harness — constraint prober\ndirect INSERT and DELETE against PostgreSQL 18" as HAR_CHK
  component "Harness — stand-in LDAP directory\nentries with empty job title and extension" as HAR_LDAP
  component "Harness — stand-in OIDC issuer\nplaceholder client id and secret" as HAR_OIDC
}

package "System under test" {
  component "COMP-001 Portal Pages\n+ CLS-011 clocking page script" as SUT_PAGES
  component "COMP-002 Clocking Service — INT-001" as SUT_CLK
  component "COMP-003 HR Clocking Operations — INT-002" as SUT_HR
  component "COMP-004 Clocking Report Export — INT-003" as SUT_EXP
  component "COMP-006 Directory Search — INT-005" as SUT_DIR
  component "COMP-010 AD Directory Gateway — INT-009" as SUT_LDAP
  component "COMP-008 Authorisation — INT-007" as SUT_AUTH
  component "COMP-009 Audit Trail — INT-008" as SUT_AUDIT
  component "COMP-011 Portal Data Store — PostgreSQL 18" as SUT_DB
}

CASES --> DRV_CLK
CASES --> DRV_JS
CASES --> DRV_PAGE
CASES --> DRV_CSV
CASES --> DRV_AUD
CASES --> HAR_MIG
CASES --> HAR_CHK
CASES --> HAR_LDAP
CASES --> HAR_OIDC

DRV_CLK --> SUT_CLK
DRV_JS --> SUT_PAGES
DRV_PAGE --> SUT_PAGES
DRV_CSV --> SUT_EXP
DRV_AUD --> SUT_DB
HAR_MIG --> SUT_DB : migration applied, constraints fire
HAR_CHK --> SUT_DB : the CHECKs, the keys and the trigger fire
HAR_LDAP --> SUT_LDAP : LDAP bind and search over the wire
HAR_OIDC --> SUT_AUTH : OIDC sign-in and the HR group claim
SUT_DIR --> SUT_LDAP
SUT_EXP --> SUT_LDAP : resolves FullName
SUT_EXP --> SUT_DB
SUT_HR --> SUT_DB
SUT_HR --> SUT_AUDIT
SUT_AUDIT --> SUT_DB

note bottom of HAR_LDAP
  A directory the gateway binds to — not an object that implements
  IADDirectoryRead in process: an impersonating stand-in exercises
  nothing (R001).
end note
note bottom of SUT_DB
  Ephemeral PostgreSQL 18 with 0001_baseline applied. The unique
  indexes, CHECKs and triggers fire rather than being read as SQL
  text (R008, CON-013).
end note
note bottom of HAR_OIDC
  Placeholder issuer, client id and secret from configuration —
  never the real Keycloak (CON-017). A second claim set without the
  HR group is the employee session TC-038 and TC-039 use, and a
  short-expiry session is what TC-047 needs.
end note
note bottom of CASES
  Hosted CI of the SCM provider builds and tests only, holds no
  production credential and never deploys (CON-015).
end note
@enduml
```

### Test design workflow

```plantuml
@startuml
title Portal — test design workflow: from a selected use case to a Test Case handed to the Tester

start
:Use case selected for this iteration —\nUC-001, UC-007, UC-009 (Iteration Plan);

repeat
  :Take one scenario — main flow, alternative or exception path;
  if (does the scenario name a failure the portal could show?) then (no)
    :Drop it — a test that cannot fail proves nothing;
  else (yes)
    :Assign TC-NNN;
    :Write the preconditions, the input data,\nthe expected outcome and the pass/fail criterion;
    :Name the observable interface point — INT-NNN,\nscreen or table — the outcome is read from;
    if (is the evidence a human measurement\non the corporate network?) then (yes)
      :Name the human round as the evidence source (R010);
    else (no)
      :Name the driver, the stand-in and the store\nthe case runs against (CON-017);
    endif
    :Register the Tests edge to the use case and to\nthe declared FR, NFR, AC, CON or R it verifies;
  endif
repeat while (another scenario of this use case?) is (yes) not (no)

:Hand the catalog to the Tester —\nthe case is Designed, not executed and not passed;
stop
@enduml
```

### Test Case lifecycle

```plantuml
@startuml
title Portal — Test Case lifecycle: Designed, Scripted, Executed, Passed | Failed | Blocked

[*] --> Designed
Designed : Test Designer writes TC-NNN — preconditions,\ninput data, expected outcome and the pass/fail criterion
Designed --> Scripted : Tester automates the case against a driver\nand the CON-017 stand-ins, or binds it to a human round
Scripted --> Blocked : no build run describes the then-head of main\n(the condition the Risk List's R011 row owns)
Blocked --> Executed : a build run at the then-head exists and the case is run
Scripted --> Executed : run against the build at the then-head of main
Executed --> Passed : every step produced the expected outcome
Executed --> Failed : an expected outcome was not produced
Executed --> Blocked : the mechanism was never exercised —\na stand-in impersonated the adapter, or a constraint\nwas read as SQL text instead of fired
Failed --> Reported : change request raised in the SCM issue tracker
Reported --> Executed : the fix is integrated — the failing case\nand the iteration's regression set re-run
Passed --> Executed : regression in every later iteration

note right of Blocked
  A case leaves Blocked only when the mechanism is actually run:
  the LDAP gateway bound to a directory (R001), the migration
  applied to PostgreSQL 18 (R008).
end note
note right of Failed
  The defect ledger is the SCM issue tracker — one record
  per defect, no second ledger.
end note
@enduml
```

## Test Case Catalog
#### TC-047 and TC-048 — the held press across a session expiry and a page reload

```plantuml
@startuml
title TC-047 and TC-048 — the held press across a session expiry and a page reload (AC-005, SS-08, SS-01)

participant "Driver — clocking page\nscript harness" as JS
participant "Stand-in OIDC issuer\nCON-017 placeholder" as OIDC
participant "CLS-012 ClockingService\nINT-001" as SVC
database "TBL-001 clocking_record\nPostgreSQL 18" as DB

== TC-048 — the page is reloaded inside the 5-minute hold ==
JS -> JS : press at 17:03:05 Madrid (15:03:05Z), key K1\nheld in localStorage; network down
JS -> JS : the page is reloaded at 60 s —\nthe harness reads the queue back from localStorage
JS -> SVC : POST { pressedAtUtc = 15:03:05Z, idempotencyKey = K1 }\nwhen the network returns at 90 s
SVC -> DB : FindByIdempotencyKeyAsync(K1)
DB --> SVC : none
SVC -> DB : InsertAsync(2026-06-22, ClockOut, 15:03:05Z, K1)
DB --> SVC : clocking_id
SVC --> JS : RecordedClocking(15:03:05Z, WasDuplicate = false)

note over JS
  Pass: one row for K1 and no second key minted for the press.
  Fail: the press is lost on reload, or a fresh key stores a second clocking.
end note

== TC-047 — the session expires inside the retry window ==
JS -> JS : press at 17:03:05 Madrid, key K1; network down
JS -> OIDC : the session expires at 120 s of the hold
JS -> SVC : retry at 125 s carrying the expired session
SVC --> JS : the sign-in challenge — the press is refused (SS-01)
JS --> JS : the press leaves the queue; no confirmation is rendered;\nthe employee is told the clocking was not recorded

note over SVC
  Pass: zero rows for K1, no confirmation shown, the queue is cleared.
  Fail: a confirmation for a press that was not stored, a row stored under
  a refused session, or a retry loop that never ends.
  The in-page wording is not declared — RECOMMENDATION, requires a CR.
end note
@enduml
```

#### TC-049, TC-050 and TC-051 — three boundaries the first execution could not see

```plantuml
@startuml
title Portal — TC-049, TC-050 and TC-051: three boundaries the first execution could not see

rectangle "TC-049 — the day after an incomplete day" as T49 {
  rectangle "seed: a ClockIn on 2026-06-23, no ClockOut" as S49
  rectangle "the employee opens the page on 2026-06-24" as A49
  rectangle "pass: the button offers Clock In for 24 June;\nthe 23 June pair stays open on 23 June" as P49
  rectangle "fail: Clock Out is offered for yesterday's\nopen pair, so the employee cannot clock in" as F49
}

rectangle "TC-050 — a refusal while the page holds the press" as T50 {
  rectangle "seed: a complete pair already on 2026-06-22" as S50
  rectangle "press with key K3 while the network is down,\nthen the network returns and the POST is refused" as A50
  rectangle "pass: the queue drops K3, no further retry\nis attempted, the refusal is shown" as P50
  rectangle "fail: the harness retries K3 until the\n5-minute window expires" as F50
}

rectangle "TC-051 — LDAP filter metacharacters in a search criterion" as T51 {
  rectangle "criteria: *, (, ), backslash, )(uid=*" as S51
  rectangle "searched against the stand-in directory" as A51
  rectangle "pass: each value is escaped and matched literally;\nthe result is the literal-matching set or empty" as P51
  rectangle "fail: the whole directory is returned,\nor the directory raises an LDAP error" as F51
}

S49 --> A49
A49 --> P49
A49 --> F49
S50 --> A50
A50 --> P50
A50 --> F50
S51 --> A51
A51 --> P51
A51 --> F51

note bottom of T51
  CON-006: the directory is read over LDAP and is read-only.
  INT-009 ReadEmployeesAsync takes the query; the escaping belongs to
  the gateway, not to the caller.
end note
@enduml
```

#### TC-052 and TC-053 — the two boundary conditions the CSV contract is read against

```plantuml
@startuml
title Portal — TC-052 and TC-053: the two boundary conditions the CSV contract is read against

rectangle "TC-052 — a FullName carrying a comma or a quote" as T52 {
  rectangle "seed: FullName = Gomez, Ana\nand O'Brien, Seamus" as S52
  rectangle "the writer emits one field per column,\nquoting a field that carries a comma or a quote" as W52
  rectangle "pass: the row splits into exactly eight fields\nand FullName round-trips with its comma intact" as P52
  rectangle "fail: nine fields, a shifted WorkerCategory,\nor a value truncated at the comma" as F52
}

rectangle "TC-053 — the Europe/Madrid DST transition day" as T53 {
  rectangle "spring: 2026-03-29\n01:30 CET = 00:30Z to 04:30 CEST = 02:30Z\nrecorded instants span 2 h; wall clock reads 3 h" as SP53
  rectangle "autumn: 2026-10-25\n01:30 CEST = 23:30Z on 24 Oct to 03:30 CET = 02:30Z\nrecorded instants span 3 h; wall clock reads 2 h" as AU53
  rectangle "pass: HoursWorked 2.00 and 3.00\ncomputed from the recorded instants" as P53
  rectangle "fail: 3.00 and 2.00 — computed from the\ndisplayed Madrid wall-clock hours" as F53
}

S52 --> W52
W52 --> P52
W52 --> F52
SP53 --> P53
AU53 --> P53
SP53 --> F53
AU53 --> F53

note bottom of T53
  CON-008: clockings are stored in UTC and displayed in Europe/Madrid.
  The calendar date of each row is the Madrid date of the recorded instant,
  so the autumn pair belongs to 2026-10-25 even though its clock-in is
  24 October in UTC.
end note
@enduml
```
## Test Data
**The fixture.** One seed set, reused by TC-004 to TC-011 (UC-001), TC-016 and TC-019 (UC-007) and TC-020 to TC-032 (UC-009), so a case result is comparable across the three use cases. It is seeded into `TBL-001 clocking_record`, `TBL-003 worker_category_link` and the stand-in directory; it holds no employee row anywhere, because no employee table exists (CON-006). The seed stops at F6: **F7 is applied by TC-026's own step**, because TC-024 reads the same day before the correction exists.

```plantuml
@startuml
title Portal — test data fixture and the export row each seeded day must produce (TC-020..TC-032)

rectangle "Base seed — rows present before any case runs" as FIX {
  rectangle "F1 — a.gomez, Ana Gómez, Full-time\n2026-06-22  ClockIn  06:02:50Z  = 08:02:50 Madrid\n             ClockOut 15:03:05Z  = 17:03:05 Madrid" as F1
  rectangle "F2 — a.gomez, 2026-06-23\nClockIn 06:02:50Z = 08:02:50 Madrid — no ClockOut row" as F2
  rectangle "F3 — l.ruiz, Luis Ruiz, NO category link\n2026-06-24  ClockIn 06:10:00Z / ClockOut 14:40:00Z" as F3
  rectangle "F4 — a.gomez, 2026-06-30\nClockIn 21:59:30Z = 23:59:30 Madrid — no ClockOut" as F4
  rectangle "F5 — a.gomez, pressed 2026-06-30 22:00:30Z\n= 2026-07-01 00:00:30 Madrid — calendar_date 2026-07-01" as F5
  rectangle "F6 — a.gomez, 2026-06-01 00:00:00 Madrid\n= 2026-05-31 22:00:00Z — calendar_date 2026-06-01" as F6
}

rectangle "Applied by TC-026's own step, not seeded" as ACT {
  rectangle "F7 — a.gomez, 2026-06-23, inserted by HR's correction\nkind ClockOut, pressed 15:03:05Z = 17:03:05 Madrid,\nis_correction = true, supersedes_clocking_id = null" as F7
}

rectangle "Expected June 2026 export rows — declared column order" as EXP {
  rectangle "a.gomez,Ana Gómez,Full-time,2026-06-01,00:00,,,N" as R6
  rectangle "a.gomez,Ana Gómez,Full-time,2026-06-22,08:02,17:03,9.00,N" as R1
  rectangle "a.gomez,Ana Gómez,Full-time,2026-06-23,08:02,,,N   (TC-024, before F7)" as R2A
  rectangle "a.gomez,Ana Gómez,Full-time,2026-06-23,08:02,17:03,9.00,Y   (TC-026, after F7)" as R2B
  rectangle "l.ruiz,Luis Ruiz,,2026-06-24,08:10,16:40,8.50,N" as R3
  rectangle "a.gomez,Ana Gómez,Full-time,2026-06-30,23:59,,,N" as R4
}

F1 --> R1
F2 --> R2A
F7 --> R2B
F3 --> R3
F4 --> R4
F6 --> R6
F5 --> EXP : NOT in the June file — its Madrid date is 1 July

note right of R1
  HoursWorked 9.00 is computed from the recorded times
  08:02:50 to 17:03:05 = 9 h 0 m 15 s. The minute-rounded
  display values 08:02 and 17:03 would give 9.02 — the
  fixture is chosen so the two answers differ (FR-009).
end note
note right of R2A
  ClockOut and HoursWorked are EMPTY — never 0, never 0.00.
  The row stays so the incomplete day remains visible.
end note
note right of R2B
  The same day after HR's correction: Corrected = Y and the
  corrected times. TC-024 and TC-026 are two states of one
  day, so TC-026 applies F7 after TC-024 has read the seed.
end note
note bottom of EXP
  A day with no clocking produces no row at all. A month
  with no clocking produces the header row and no data row.
  EmployeeId is the sAMAccountName written as-is (CON-009).
end note
@enduml
```

| Fixture row | What it puts in the store | Which cases read it |
|---|---|---|
| F1 | a complete pair on 2026-06-22 for `a.gomez` (Full-time), recorded at second resolution | TC-021, TC-022, TC-023, TC-027, TC-050 |
| F2 | a ClockIn on 2026-06-23 with no ClockOut — an incomplete day | TC-011, TC-024, TC-049 |
| F3 | a complete pair on 2026-06-24 for `l.ruiz`, who has no row in `TBL-003` | TC-016, TC-025 |
| F4 | a ClockIn at 23:59:30 Madrid on 2026-06-30 with no ClockOut | TC-023, TC-024, TC-028 |
| F5 | a press whose Madrid date is 1 July but whose UTC date is 30 June | TC-008, TC-028 |
| F6 | a press at 00:00:00 Madrid on 1 June — the first second of the window | TC-028 |
| F7 | **not seeded** — applied inside TC-026: HR's inserted ClockOut on 2026-06-23, `is_correction = true`, no predecessor | TC-026 |

TC-031, TC-036 and TC-040 each seed their own row for their own date and purpose; none of them reads the fixture.

**Fixture additions for the Elaboration iteration 2 Test Cases.** Eight rows the nine new cases read. F8 and F9 live in the stand-in directory, not in the portal store: `FullName` is an AD-owned field the export resolves through INT-009 (CON-006).

```plantuml
@startuml
title Portal — fixture additions for the Elaboration iteration 2 Test Cases, and the cases that read them

rectangle "Base seed F1..F6 plus F7 — unchanged" as BASE
rectangle "F8 — directory entry: FullName = Gomez, Ana\none clocking on 2026-06-22" as F8
rectangle "F9 — directory entry: FullName = O'Brien, Seamus\none clocking on 2026-06-22" as F9
rectangle "F10 — spring DST pair, 2026-03-29\n01:30 CET (00:30Z) to 04:30 CEST (02:30Z)" as F10
rectangle "F11 — autumn DST pair, 2026-10-25\n01:30 CEST (23:30Z on 24 Oct) to 03:30 CET (02:30Z)" as F11
rectangle "F12 — a held press, key K1, 2026-06-22 15:03:05Z\napplied inside TC-047 and TC-048, not seeded" as F12
rectangle "F13 — a press against a completed day, key K3\napplied inside TC-050 over F1, not seeded" as F13

rectangle "TC-052 reads F8 and F9 in the same June export" as C52
rectangle "TC-053 reads F10 in March and F11 in October" as C53
rectangle "TC-047 and TC-048 read F12" as C47
rectangle "TC-050 reads F13" as C50
rectangle "TC-049, TC-051, TC-054 and TC-055 read the base seed and the stand-in directory" as COTH

F8 --> C52
F9 --> C52
F10 --> C53
F11 --> C53
F12 --> C47
F13 --> C50
BASE --> COTH

note bottom of C52
  F8 and F9 live in the stand-in directory, not the portal store: FullName
  is an AD-owned field the export resolves through INT-009 (CON-006).
  F10 and F11 are clocking rows on two dates the base seed does not touch,
  so they are added for TC-053 only.
end note
@enduml
```

| Fixture row | What it puts in the store or the directory | Which cases read it |
|---|---|---|
| F8 | directory entry with `FullName = Gomez, Ana` and one June clocking | TC-052 |
| F9 | directory entry with `FullName = O'Brien, Seamus` and one June clocking | TC-052 |
| F10 | a complete pair on 2026-03-29 spanning the spring DST transition — recorded span 2 h, wall-clock span 3 h | TC-053 |
| F11 | a complete pair on 2026-10-25 spanning the autumn DST transition — recorded span 3 h, wall-clock span 2 h, clock-in 23:30Z on 24 October | TC-053 |
| F12 | **not seeded** — applied inside TC-047 and TC-048: the held press with key `K1` at 15:03:05Z on 2026-06-22 | TC-047, TC-048 |
| F13 | **not seeded** — applied inside TC-050: a press with key `K3` on 2026-06-22, over the complete pair F1 | TC-050 |

**Stand-in directory data.** Entries across the three offices and several departments, of which four are load-bearing:

| Entry | Fields | Category link |
|---|---|---|
| **A** — `a.ramirez` | name `Ana Ramírez`, job title `Finance Analyst`, department `Finance`, office `Santiago`, email `a.ramirez@cubacorp.cu`, extension `2310` | `Contractor` |
| **B** — `p.bermudez` | name `Pilar Bermúdez`, department `Finance`, office `Havana`, email present, **`jobTitle` and `extension` absent** | no row in `TBL-003` |
| **C** — `m.torres` | name `Miguel Torres`, job title `Software Engineer`, department `Engineering`, office `Havana`, extension `1450` | no row in `TBL-003` |
| **D** — `a.gomez`, `s.obrien` | `FullName` values `Gomez, Ana` and `O'Brien, Seamus` — a comma and an apostrophe in an AD-owned field | no row in `TBL-003` |

Entry B is the R001 case: it is the entry TC-015 reads, and it is returned with both fields empty. Entry A is the fully-populated entry TC-012 and TC-019 read. Entry D is the TC-052 case: it exercises the CSV quoting rule on a directory-owned value the portal does not control. The directory stands in for AD and is never written by the portal (CON-006, CON-017).

**Environment prerequisites, common to every CI case.**

| Prerequisite | What it must be | Constraint |
|---|---|---|
| Hosted CI of the SCM provider | the project build; holds no production data or credential and never deploys | CON-015 |
| PostgreSQL 18 instance, ephemeral | major 18, `deploy/sql/0001_baseline.sql` applied inside the run so the constraints fire | CON-013, R008 |
| Stand-in OIDC issuer | the team-controlled issuer the placeholder client id and secret point at; two claim sets — with and without the HR group — and a short-expiry session for TC-047 | CON-017 |
| Stand-in directory | a directory the gateway binds to over TCP, carrying the entries above; its connection and search counters are readable by the harness (TC-014, TC-051) | CON-017, R001 |
| Configuration | issuer, client id, client secret, LDAP host, bind account, base DN read from configuration, never from code | CON-017 |

**No case in this catalog runs against the real Keycloak or Active Directory.** That validation is Infrastructure's with HR.

**Test data rules the cases depend on.** No fixture value is an invented default: an absent category is an absent link row, an absent extension is absent in the directory, a missing clock-out has no row. Order matters in one place — TC-024 reads 2026-06-23 before F7 exists, and TC-026 applies F7 and reads the same day after it; a run that applies F7 first turns TC-024 into a false failure. The fixture is the only source of `HoursWorked` expectations, so a change to it changes TC-022 first, and TC-053 for the two DST dates.

### Fixture rows for the Elaboration iteration 3 Test Cases

Four rows the Elaboration iteration 3 cases read, and one injection. TC-058, TC-059, TC-060, TC-061, TC-062, TC-063 and TC-065 seed their own single row for the constraint under test and read the base seed only where a date is named; F14 and F15 are applied by TC-064's own steps, never seeded — a seeded F15 would let TC-064 read a chain it did not build.

| Fixture row | What it puts in the store | Which cases read it |
|---|---|---|
| F14 | **not seeded** — applied inside TC-064: `a.gomez`, 2026-06-25, a correction row superseding the root ClockOut with `17:03:05 Madrid` (15:03:05Z), `is_correction = true`, one `ClockingCorrected` audit row | TC-064 |
| F15 | **not seeded** — applied inside TC-064: `a.gomez`, 2026-06-25, a second correction superseding F14 with `17:10:00 Madrid` (15:10:00Z), `is_correction = true` — the effective row of the chain | TC-064 |
| F16 | **not seeded** — applied inside TC-064: the root pair for `a.gomez` on 2026-06-25, ClockIn 06:02:50Z and ClockOut 15:00:00Z, `is_correction = false`, both with idempotency keys — the two rows the chain starts from | TC-064 |
| the injected clock | the test host's clock, not a store row: fixed at 2026-06-30 22:30:00Z (00:30 on 1 July Madrid) for TC-057, at 2026-06-30 23:59:00Z (01:59 on 1 July Madrid) for its second reading, and at 09:00 on 2026-06-22 Madrid for TC-056 so the default month is unambiguous | TC-056, TC-057 |
| the HR page driver's session | an authenticated HR session on the stand-in OIDC issuer, carrying the HR AD-group claim — the same claim set TC-038 uses | TC-056, TC-057 |

**Expected 2026-06-25 export row after the TC-064 chain.** `a.gomez,Ana Gómez,Full-time,2026-06-25,08:02,17:10,9.12,Y` — HoursWorked computed from the recorded 08:02:50 to 17:10:00 = 9 h 7 m 10 s = 9.12 h. The intermediate correction F14 would give `17:03, 9.00`; the superseded root F16 would give `17:00, 8.95`. Both are wrong answers the case fails on.

**Test data rules these rows depend on.** An invented value is never a fixture value: the constraint cases submit an out-of-list value intending refusal, and the refusal itself is the expected outcome. TC-056's four malformed references and TC-057's two clock readings are inputs, not data — the same seeded rows are read whatever the month reference. TC-061 deletes the news item its audit row names: the delete is refused, so the fixture is unchanged whether the case runs before or after any other.

## Traceability
| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| TC-001 | UC-001, FR-001, AC-005, CON-001, NFR-001, R008 | Tests | — |
| TC-002 | UC-001, AC-005, CON-001, R008 | Tests | — |
| TC-003 | UC-001, AC-005 | Tests | — |
| TC-004 | UC-001, FR-001, CON-001, NFR-001, INT-001 | Tests | — |
| TC-005 | UC-001, CON-001 | Tests | — |
| TC-006 | UC-001, CON-001 | Tests | — |
| TC-007 | UC-001, CON-001 | Tests | — |
| TC-008 | UC-001, CON-008 | Tests | — |
| TC-009 | UC-001, FR-001 | Tests | — |
| TC-010 | UC-001, NFR-003 | Tests | — |
| TC-011 | UC-001, CON-001, CON-002 | Tests | — |
| TC-012 | UC-007, FR-007 | Tests | — |
| TC-013 | UC-007, FR-007 | Tests | — |
| TC-014 | UC-007, CON-006, CON-017, R001 | Tests | — |
| TC-015 | UC-007, R001, CON-006 | Tests | — |
| TC-016 | UC-007, CON-005 | Tests | — |
| TC-017 | UC-007, FR-007, CON-005 | Tests | — |
| TC-018 | UC-007, FR-007 | Tests | — |
| TC-019 | UC-007, CON-006, AC-005 | Tests | — |
| TC-020 | UC-009, FR-009 | Tests | — |
| TC-021 | UC-009, FR-009, CON-008 | Tests | — |
| TC-022 | UC-009, FR-009 | Tests | — |
| TC-023 | UC-009, FR-009 | Tests | — |
| TC-024 | UC-009, FR-009, CON-001 | Tests | — |
| TC-025 | UC-009, CON-005 | Tests | — |
| TC-026 | UC-009, FR-009, CON-002 | Tests | — |
| TC-027 | UC-009, FR-009 | Tests | — |
| TC-028 | UC-009, FR-009, CON-008 | Tests | — |
| TC-029 | UC-009, FR-009 | Tests | — |
| TC-030 | UC-009, CON-009 | Tests | — |
| TC-031 | UC-009, FR-009, CON-002 | Tests | — |
| TC-032 | UC-009, CON-006, AC-005 | Tests | — |
| TC-033 | UC-001, CON-001, TBL-001 | Tests | — |
| TC-034 | CON-002, TBL-001 | Tests | — |
| TC-035 | CON-003, TBL-002 | Tests | — |
| TC-036 | CON-002, TBL-001, INT-002 | Tests | — |
| TC-037 | CON-002, NFR-003 | Tests | — |
| TC-038 | NFR-005, INT-007 | Tests | — |
| TC-039 | NFR-005, CON-005 | Tests | — |
| TC-040 | NFR-003, R013, TBL-004 | Tests | — |
| TC-041 | NFR-008 | Tests | — |
| TC-042 | NFR-009 | Tests | — |
| TC-043 | NFR-001, R006 | Tests | — |
| TC-044 | NFR-001, R006 | Tests | — |
| TC-045 | CON-004, CON-005, CON-002, NFR-003 | Tests | — |
| TC-046 | CON-012 | Tests | — |
| TC-047 | UC-001, FR-001, AC-005, NFR-004 | Tests | — |
| TC-048 | UC-001, FR-001, AC-005 | Tests | — |
| TC-049 | UC-001, FR-001, CON-001 | Tests | — |
| TC-050 | UC-001, CON-001, AC-005 | Tests | — |
| TC-051 | UC-007, FR-007, CON-006 | Tests | — |
| TC-052 | UC-009, FR-009 | Tests | — |
| TC-053 | UC-009, FR-009, CON-008 | Tests | — |
| TC-054 | NFR-001, R006, UC-007 | Tests | — |
| TC-055 | NFR-004, INT-011 | Tests | — |
| TC-056 | UC-009, UC-010, FR-010, CLS-007, CLS-002, INT-002, INT-003 | Tests | — |
| TC-057 | UC-009, UC-010, FR-009, CON-008, CLS-007 | Tests | — |
| TC-058 | UC-003, CON-021, TBL-002 | Tests | — |
| TC-059 | UC-008, CON-005, TBL-003 | Tests | — |
| TC-060 | UC-001, CON-001, CON-002, TBL-001 | Tests | — |
| TC-061 | CON-002, NFR-003, TBL-001, TBL-004 | Tests | — |
| TC-062 | UC-011, CON-001, TBL-001, INT-002 | Tests | — |
| TC-063 | UC-011, CON-002, TBL-001, INT-002 | Tests | — |
| TC-064 | UC-011, UC-009, FR-009, CON-002, TBL-001, INT-002 | Tests | — |
| TC-065 | UC-011, CON-002, NFR-003, INT-002, TBL-004 | Tests | — |
