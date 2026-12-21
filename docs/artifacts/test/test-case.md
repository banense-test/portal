## Document Control
- Phase: Construction
- Status: Draft — Construction iteration 1; TC-001..TC-056 and TC-058..TC-068 carry the Elaboration iteration 4 execution verdicts at CI run 50773104620 on `iteration/E3` at a67c82ca; TC-069..TC-093 are designed for Construction C-1, not yet executed
- Milestone Target: Initial Operational Capability (IOC)
## Test Scope
**What this catalog holds.** Sixty-eight Test Cases, TC-001..TC-068, each with a precondition, input data, an expected outcome, a pass/fail criterion, the interface point the outcome is observed at and its automation or evidence source. TC-047..TC-055 were designed in Elaboration iteration 2 out of the Coverage Gaps enumeration. TC-056..TC-065 were designed in Elaboration iteration 3: TC-056 and TC-057 out of two gap rows on the HR report page, TC-058..TC-065 out of the constraints `deploy/sql/0001_baseline.sql` declares and no Test Case fired. TC-066..TC-068 were designed in Elaboration iteration 4 out of three gap rows that hunt the two paths this iteration proves on the head — the clocking press and its export row.

**The verdicts after the Elaboration iteration 4 Architecture Test Execution**, read at CI run 50773104620 on the merged iteration branch `iteration/E3` at a67c82ca. Twenty-four **Pass**, one **Fail** (TC-057 — Issue #34), seventeen **Partial**, twenty-three **Blocked**, three **Not run** (the human-measured thresholds, TC-043, TC-044, TC-054). The per-case verdict, the assertion that decides it and the change request behind every Partial and Blocked case are in **Architecture Test Execution Findings** under Test Case Catalog.

**The regression set this execution re-runs.** The cases that had reached Pass or Partial at the E-3 execution are re-executed on the ref read: TC-033, TC-004, TC-005, TC-012, TC-014..TC-018, TC-020..TC-025, TC-027, TC-029, TC-030, TC-032 repeat as Pass; TC-001 and TC-003 move from Partial and Blocked to Pass now that the Node script harness executes the page script; TC-056 moves from Fail to Pass on the Issue #27 correction; TC-002, TC-006..TC-010, TC-013, TC-019, TC-026, TC-028, TC-037, TC-038, TC-046, TC-051, TC-052, TC-055 repeat as Partial. No case that had passed before regressed.

**The use cases this iteration selects.** Elaboration E-4 proves the three High-volatility use cases of the Use-Case Model on the merged iteration branch: UC-001 Clock In and Clock Out (FR-001), UC-007 Search Employee Directory (FR-007), UC-009 Export Monthly Clocking CSV (FR-009). The store invariants, the two AD-group authorisation levels and the audit attribution that these rest on are covered at the boundary the Software Architecture Document names, and the UI baseline is covered by the accessibility and language cases.

**The mandatory Test Case.** TC-001 — a clocking press held in localStorage and retried for up to 5 minutes, stored with the client timestamp — with TC-002 (a repeated idempotency key stores no second clocking) and TC-003 (the window expires at 5 minutes) are the Development Case's mandatory Test Case for AC-005. TC-047 and TC-048 extend the same path to the two failures the first three cannot see: the session expiring inside the hold, and the page reloading during it. TC-067 and TC-068 extend it to two further rank 1 failures: the held press delivered under another employee's session, and the client timestamp the server accepts as sent. At the recorded execution TC-001, TC-003, TC-048 and TC-050 are Pass; TC-002 is Partial; TC-047 is Partial; TC-067 and TC-068 are Blocked behind Issue #35.

**Out of this catalog.** End-to-end verification of product behaviour, which is Construction's (Construction C-1 to C-3). Test Cases for UC-002, UC-003, UC-004, UC-005, UC-006, UC-008, UC-010 and UC-011 land with the iterations that build them — except where a mechanism of one of them is a store invariant, a baseline constraint or an audit row this iteration already exercises (TC-035, TC-036, TC-040, TC-058, TC-059, TC-061, TC-062, TC-063, TC-064, TC-065, TC-066). Validation of the real Keycloak and Active Directory is Infrastructure's with HR and is not a Test Case of this effort; every case runs against the CON-017 stand-ins.

**Declared requirements that carry no Test Case here.** NFR-002 (availability Mon–Fri 07:00–19:00) and NFR-007 (internal-network-only reachability) are observations on the corporate estate, not CI-testable behaviour; the Test Evaluation Summary assigns each to human measurement or inspection of the record. No Test Case in this catalog claims either.

**Two evidence sources, kept apart.**

| Evidence source | Cases | What it can close |
|---|---|---|
| Hosted CI of the SCM provider, against the CON-017 stand-ins and an ephemeral PostgreSQL 18 (CON-015, CON-013) | TC-001..TC-042, TC-045..TC-053, TC-055..TC-068 | the portal's own behaviour — capture and de-duplication, the LDAP read, the CSV contract, the store invariants and baseline constraints, the correction path, authorisation, audit rows, the UI baseline, the report page's month reference, the held press and its boundaries, the accepted client timestamp |
| Human measurement on the corporate network (R010) | TC-043, TC-044, TC-054 | NFR-001's two thresholds as the employee experiences them, on the clocking page and on the directory page; a deviation is a Change Request, never self-granted |

A case whose outcome needs a build run cites the Risk List's R011 row for the condition that the run must describe the then-head of `main`; this catalog restates neither the observation nor a run id. Each Tests edge this catalog registers is written in its own `## Traceability` row; the audit classes that realize the use cases some of those rows end on — CLS-025 AuditRecord, INT-008 IAuditTrail, ACL-014 — declare their Realizes edges to UC-003, UC-004, UC-005, UC-008 and UC-011 in the Design Model and the Use-Case Model, and those edges are read in the trace graph rather than restated here.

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

**Gaps converted into Test Cases in Elaboration iteration 4.** Three rows of this ledger became TC-066, TC-067 and TC-068: the two rank 1 rows that hunt the clocking press path this iteration proves on the ref (rows 18 and 19), and the rank 2 row that hunts the export `HoursWorked` cell (row 11). Each converted row keeps its number.

| Idea | Now covered by | Targets |
|---|---|---|
| row 11 — a correction whose clock-out precedes its clock-in is exported as a negative HoursWorked | TC-066 | UC-011, UC-009, FR-009 |
| row 18 — a press held in localStorage on a shared workstation is delivered under the next employee's session | TC-067 | UC-001, FR-001, AC-005, NFR-004, CON-002 |
| row 19 — the client timestamp the server accepts is taken as sent, so a workstation clock set wrong writes a time or a calendar date the export reports as fact | TC-068 | UC-001, UC-009, FR-009, CON-008, AC-005 |

**The rows still open.** Thirteen ideas carry no TC-NNN, numbered by rank; no idea was dropped and every converted row keeps its number. Eleven hunt a failure on one of the eight use cases this iteration does not select, or on a declared constraint those use cases carry. Rows 20 and 21 are new this iteration: both hunt the UC-001 path E-4 executes, and neither is hunted by any TC-NNN registered so far.

| Idea | Now covered by | Targets |
|---|---|---|
| row 2 — an unpublished news item stays reachable by a direct identifier or URL | open — no TC-NNN | UC-002, FR-005, CON-004 |
| row 3 — two HR sessions each feature a different item at the same moment | open — no TC-NNN | UC-006, FR-006, CON-003 |
| row 4 — unpublishing the featured item leaves the flag on, or promotes another item | open — no TC-NNN | UC-005, FR-005, CON-003, CON-004 |
| row 6 — clearing a worker's category leaves the link row, drops the person, or writes no audit row | open — no TC-NNN | UC-008, CON-005, CON-007, NFR-003 |
| row 8 — the HR clocking overview writes — a read that inserts a row, or audits every page view | open — no TC-NNN | UC-010, FR-010 |
| row 10 — the HR clocking overview omits an incomplete day | open — no TC-NNN | UC-010, FR-010, FR-009 |
| row 13 — an edit writes no audit row of its own, or an unpublished item is edited back into view | open — no TC-NNN | UC-004, NFR-003, CON-004 |
| row 14 — an item is featured by a rule of the portal's own | open — no TC-NNN | UC-006, CON-003 |
| row 15 — the news view shows a cached list while the corporate network is down | open — no TC-NNN | UC-002, AC-005 |
| row 16 — a category assignment or a clear writes to Active Directory | open — no TC-NNN | UC-008, CON-006, CON-007 |
| row 17 — a screen is rendered outside the mandatory design reference | open — no TC-NNN | CON-019, NFR-008 |
| row 20 — an authenticated session carrying no AD account claim presses Clock In: the endpoint answers an unhandled server error, the page script reads the 5xx as transient and retries to the 300-second window, and the employee is told to report a clocking the product lost | open — no TC-NNN | UC-001, FR-001, NFR-004, NFR-005, AC-005, SS-01 |
| row 21 — the employee's own current-month history is resolved from the UTC month instead of the Europe/Madrid month, so a clocking made just after midnight on the first of the month is absent from the month the page shows | open — no TC-NNN | UC-001, FR-001, CON-008 |

**Why rows 18 and 19 existed, and what closed them.** AC-005's client mechanism is on the ref and read: the press is held in localStorage with a key the browser mints, and the server accepts the timestamp the client sends. Those two properties are what make the failure reachable — a held press outliving its session's owner, and a client-supplied time no threshold bounds. Both were rank 1: each silently attaches a false fact — an employee's clocking, or a date — to the record the CSV export hands HR as fact. TC-047 and TC-048 hold the session and the reload inside one employee's own hold, TC-001 and TC-002 hold the timestamp's origin and the duplicate key within one press, TC-008 holds the Madrid date of a server-accepted instant, and TC-050 states the refusal branch a held press meets; none of them held the key's owner across sessions (TC-067) nor the accepted client instant against a wrong workstation clock (TC-068). Row 11 closed with TC-066, which reads the export row a corrected inverted pair would produce.

**Why rows 20 and 21 existed, and what closes them.** Both were exposed by the E-4 execution evidence on the two halves of the UC-001 path it proves — the clocking POST endpoint and the employee's own history read — and no earlier idea hunted either.

Row 20 is the second half of SS-01. TC-055 hunts an *unauthenticated* caller on every route; TC-038 and TC-039 hunt an employee session on the HR-only operations. Neither reaches an authenticated session that carries no AD account claim — the branch Implementation Model#F10 records on the clocking POST endpoint, where the page handlers answer with the inline refusal and the POST entry point does not. The consequence is one step worse than a wrong status code: the page script's response-class branch (TC-050) classifies a 5xx as transient, so the press is retried to the 300-second window and the employee is then told to report to HR for a loss the product caused. Rank 2: the clocking is never stored and the employee acts on a false instruction, visibly. It closes when the Test Designer mints the case — an authenticated principal with no account claim POSTing the clocking endpoint, expected answer the inline SS-01 refusal with no retry and no row written, the same assertion the page handlers carry.

Row 21 is CON-008 on the employee's own surface. TC-057 hunts the UTC-derived month on the *HR report page*; TC-008 hunts the UTC-derived `calendar_date` of a stored clocking; TC-028 hunts the Madrid month window of the *export*. The employee's own current-month read — the surface FR-001 grants and TC-009 reads — has no case carrying a clock reference on either side of the Madrid month boundary. A history resolved from the UTC month at 00:30 on 1 July Madrid (22:30Z on 30 June) shows June and hides the clocking just made: the employee reads a true record as empty. Rank 2: a path the employee relies on is refused, visibly, on a boundary the constraint declares. It closes when the Test Designer mints the case — the injected clock at 2026-06-30 22:30:00Z against `CurrentMonthHistoryAsync`, expected month 2026-07 carrying the 1 July clocking.

Both rows are the Test Designer's to convert. Until then they stand as findings: a rank 2 failure no TC-NNN hunts is not a waiver.

```plantuml
@startuml
title Portal — coverage matrix: the declared boundary against the Test Cases registered in the catalog

skinparam classAttributeIconSize 0

class "UC-001 Clock In and Clock Out — FR-001" as UC1 {
  registered : TC-001 to TC-011, TC-033, TC-047 to TC-050, TC-060, TC-067, TC-068
  verdict : covered
  gap rows naming this item : 20, 21
}

class "UC-007 Search Employee Directory — FR-007" as UC7 {
  registered : TC-012 to TC-019, TC-051, TC-054
  verdict : covered
  gap rows naming this item : none
}

class "UC-009 Export Monthly Clocking CSV — FR-009" as UC9 {
  registered : TC-020 to TC-032, TC-052, TC-053, TC-056, TC-057, TC-064, TC-066
  verdict : covered
  gap rows naming this item : none open
}

class "UC-010 View All Employees Clockings — FR-010" as UC10 {
  registered : none — TC-056 and TC-057 at the report page's month guard
  verdict : no Test Case
  gap rows naming this item : 8, 10
}

class "UC-011 Correct or Insert Clockings — FR-011" as UC11 {
  registered : none — TC-062, TC-063, TC-064 and TC-066 at the correction path, TC-036 and TC-040 at mechanism level
  verdict : no Test Case
  gap rows naming this item : none open
}

class "UC-002 Read Internal News — FR-002" as UC2 {
  registered : none
  verdict : no Test Case
  gap rows naming this item : 2, 15
}

class "UC-003 Publish News Item — FR-003" as UC3 {
  registered : none — the audit mechanism TC-040, the category CHECK TC-058
  verdict : no Test Case
  gap rows naming this item : none open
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
  gap rows naming this item : 6, 16
}

class "NFR-001 response time" as NFR1 {
  registered : TC-043, TC-044 — the clocking page and the press; TC-054 — the directory page load
  verdict : partly covered
  gap rows naming this item : none
}

class "NFR-004 corporate SSO" as NFR4 {
  registered : TC-055 — the anonymous request; TC-047 — the session expiring inside the hold; TC-067 — the held press under another session
  verdict : covered at the anonymous boundary
  gap rows naming this item : 20
}

class "CON-008 Europe/Madrid clocking timezone" as CON8 {
  registered : TC-008 the stored calendar date; TC-021 and TC-028 the export; TC-053 the DST day; TC-057 the HR report month
  verdict : partly covered
  gap rows naming this item : 21
}

class "AC-005 clocking held across a network outage" as AC5 {
  registered : TC-001, TC-002, TC-003, TC-047, TC-048, TC-049, TC-050, TC-067, TC-068
  verdict : the server half and the page script execute; TC-047, TC-067 and TC-068
  await the harness scenarios Issue 35 names
  gap rows naming this item : 20
}

class "CON-019 design reference conformance" as CON19 {
  registered : none — TC-041 checks the accessibility thresholds only
  verdict : no Test Case
  gap rows naming this item : 17
}

class "CON-021 news category closed list" as CON21 {
  registered : TC-058 — the store CHECK; no screen path until UC-003 is built
  verdict : covered at the store
  gap rows naming this item : none open
}

class "Coverage Gaps — the ranked rows" as GAPS {
  rows still open : 13 — rows 2, 3, 4, 6, 8, 10, 13, 14, 15, 16, 17, 20, 21
  added by the E-4 execution coverage analysis : rows 20 and 21
  converted in Elaboration iteration 4 : 3 gap rows became TC-066 to TC-068
  converted in Elaboration iteration 3 : 7 gap rows plus 3 constraint cases became TC-056 to TC-065
  converted in Elaboration iteration 2 : 9 ideas became TC-047 to TC-055
  owner of the remedy : Test Designer — mints the TC-NNN
}

class "Mechanism coverage already registered" as MECH {
  store invariants : TC-033, TC-034, TC-035, TC-037
  baseline CHECKs and keys : TC-058, TC-059, TC-060, TC-061
  correction path : TC-036, TC-062, TC-063, TC-064, TC-065, TC-066
  authorisation : TC-038, TC-039
  audit subject columns : TC-040
  UI baseline : TC-041, TC-042, TC-045, TC-046
  anonymous route : TC-055
  report page month reference : TC-056, TC-057
  held press and client timestamp : TC-067, TC-068
  claim-absent session on the clocking POST : gap row 20 — no TC-NNN
  Madrid month of the employee's own history : gap row 21 — no TC-NNN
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
CON8 ..> GAPS
AC5 ..> GAPS
CON19 ..> GAPS
CON21 ..> GAPS

MECH ..> GAPS : covers the mechanism surface of the three use cases

note bottom of GAPS
  Sixty-eight Test Cases are registered. Three use cases carry end-to-end
  Test Cases: UC-001, UC-007 and UC-009 — the three the Iteration Plan
  selects for Elaboration E-4. The other eight land with the iterations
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
| AC-001, AC-002, AC-003, AC-004 | conditions on people using the live portal on the corporate network (200 employees, 3 offices) | human measurement bound to Transition T-1 as queue time (R010); AC-005's mechanism is covered by TC-001 to TC-003, TC-047, TC-048, TC-050, TC-067, TC-068 |
| SS-10 no data migration | a project-level constraint with no runtime path | inspection of the record; the store starts empty |
| SS-11 internal-network-only | the portal's reachability outside the corporate network | inspection of the record; no Test Case proves reachability, as the Test Evaluation Summary records |

**Ideas for the eight use cases the Iteration Plan does not select this iteration.** UC-002, UC-003, UC-004, UC-005, UC-006, UC-008, UC-010 and UC-011 carry no end-to-end Test Case at Elaboration E-4 — they are designed against the baseline and built in Construction C-2 and C-3. Their rank 1 and rank 2 ideas stand above as gap rows, so the Test Designer finds them before the iteration that builds them. The rank 3 and rank 4 ideas for those use cases are not yet enumerated; they are derived when those use cases enter an iteration's test scope, from the Use-Case Model's alternatives and exception paths, and are held here in no other form.

### Test automation architecture

```plantuml
@startuml
title Portal — test automation architecture: drivers, the system under test, the stand-ins and the CI boundary

skinparam componentStyle rectangle

package "Test automation — tests/ area of the Implementation View" {
  component "Test Cases TC-001..TC-068\none automated assertion per case" as CASES
  component "Driver — clocking press driver\nPOSTs client timestamp + idempotency key" as DRV_CLK
  component "Driver — clocking page script harness\nlocalStorage queue + retry timer, 5-minute window" as DRV_JS
  component "Driver — HR page driver\nCLS-002 and CLS-007 month reference and default month" as DRV_PAGE
  component "Driver — HR correction driver\nINT-002 CorrectAsync and InsertAsync" as DRV_HRC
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
CASES --> DRV_HRC
CASES --> DRV_CSV
CASES --> DRV_AUD
CASES --> HAR_MIG
CASES --> HAR_CHK
CASES --> HAR_LDAP
CASES --> HAR_OIDC

DRV_CLK --> SUT_CLK
DRV_JS --> SUT_PAGES
DRV_PAGE --> SUT_PAGES
DRV_HRC --> SUT_HR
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
  short-expiry session is what TC-047 and TC-067 need.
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
Every case below states the failure it is built to find, its precondition, its input data, the expected outcome read at a named interface point, and the criterion that decides pass or fail.

### TC-001 to TC-011 — UC-001 Clock In and Clock Out (FR-001)

| TC | The failure it targets | Precondition | Input data | Expected outcome | Pass/fail criterion | Interface point | Automation / evidence |
|---|---|---|---|---|---|---|---|
| TC-001 | **Mandatory AC-005.** A press made while the network is down is lost, or is stored at the time the server received it instead of the time the employee pressed | Employee session for `a.gomez`; no clocking for 2026-06-22; `0001_baseline` applied to an ephemeral PostgreSQL 18 | Press at 17:03:05 Madrid (15:03:05Z), key `K1`; the POST is unanswered for 90 s; the POST is delivered at 17:04:40 Madrid | One `clocking_record` row, `kind = ClockOut`, `pressed_at_utc = 15:03:05Z`, `idempotency_key = K1`, `calendar_date = 2026-06-22`; the confirmation reads 17:03 | Pass: exactly one row exists and `pressed_at_utc` equals the press time. Fail: no row, two rows, or a stored time equal to the receipt time | INT-001 `RecordPressAsync`; TBL-001 | CI — clocking page script harness, schema migrator |
| TC-002 | **Mandatory AC-005.** A retried or double-submitted press is accepted twice, and the CSV later exports a duplicate as a fact | As TC-001, plus the row `K1` already stored | (a) the identical payload `{15:03:05Z, K1}` replayed; (b) two concurrent POSTs carrying a fresh key `K2` | (a) `WasDuplicate = true`, the first recorded time returned, no second row; (b) one insert wins, the loser resolves to the stored row | Pass: `count(idempotency_key = K1) = 1` and `count(idempotency_key = K2) = 1`. Fail: any count of 2, or a 23505 surfaced to the employee | INT-001 `RecordPressAsync`; TBL-001 `ux_clocking_idempotency_key` | CI — against PostgreSQL 18, not a repository stand-in (R008) |
| TC-003 | The browser retries past the 5-minute window, or a stale press is left behind | As TC-001; the POST is never answered | Press at 17:03:05 Madrid; the harness runs the timer to 300 s | No retry after 300 s; no row exists for that key; the page shows the notice to report the clocking to HR | Pass: the last retry is at or before 300 s, the key has no row, the notice is rendered. Fail: a retry later than 300 s, or a row stored for the expired key | INT-001; the clocking page state `ToHR` (CLS-002) | CI — script harness |
| TC-004 | The main flow: a pair is recorded, or the two presses land on different calendar days | Employee session; no clocking for 2026-06-22 | Press 08:02:50 Madrid, then press 17:03:05 Madrid, each carrying its own key | Two rows, both `calendar_date = 2026-06-22`, `kind` = ClockIn then ClockOut; the button reads Clock Out after the first press; the confirmation shows 08:02 then 17:03 | Pass: one effective row of each kind on that date, `TodayStatusAsync.IsComplete = true`, the displayed time equals the press time. Fail: a second pair, or a day assigned to the wrong date | INT-001 `TodayStatusAsync` / `RecordPressAsync`; CLS-002; TBL-001 | CI |
| TC-005 | A1 — a second pair on a completed day, which CON-001 forbids | A complete pair already exists on 2026-06-22 for `a.gomez` | A third press on the same day with a fresh key | The press is refused; no new row; the view renders the completed day with no button | Pass: row count unchanged and the refusal is shown. Fail: a second ClockIn or ClockOut effective on that date | INT-001 `TodayStatusAsync`; TBL-001 `ux_clocking_root` | CI |
| TC-006 | A Clock Out with no clock-in — a pair that would be incomplete by construction | No clocking for 2026-06-25 | A ClockOut press at 17:03 Madrid with a fresh key | The press is refused; no row exists; the store's `trg_clocking_record_guard` rejects the insert | Pass: refusal returned and zero rows. Fail: a ClockOut row with no ClockIn on that date | INT-001 `RecordPressAsync`; TBL-001 trigger | CI — against PostgreSQL 18 |
| TC-007 | A pair crossing midnight — a shift recorded as two half-days, or as one impossible day | No clocking for 2026-06-26 | ClockIn 23:55 Madrid, ClockOut 23:58 Madrid, same date | Both rows carry `calendar_date = 2026-06-26`; the day is complete; nothing spills to 27 June | Pass: both rows on 2026-06-26 and zero rows on 2026-06-27. Fail: a row dated 27 June. A requested time on another date is refused | INT-001; TBL-001 trigger | CI |
| TC-008 | The calendar day derived from the UTC date instead of the Madrid date | No clocking for 2026-07-01 | A press at 00:00:30 Madrid on 1 July, i.e. 22:00:30Z on 30 June, submitted with `calendar_date = 2026-07-01` | The row is accepted with `calendar_date = 2026-07-01`; a row submitted with `calendar_date = 2026-06-30` for that timestamp is rejected by the trigger | Pass: the accepted row carries 2026-07-01. Fail: the day differs from the Europe/Madrid date of `pressed_at_utc` | TBL-001 `trg_clocking_record_guard`; INT-001 | CI |
| TC-009 | Own history leaking another employee's clockings, or omitting an HR correction | `a.gomez` and `l.ruiz` both have rows in June 2026; one `a.gomez` day carries a correction row | `CurrentMonthHistoryAsync('a.gomez', 2026, 6)` from an employee session | Only `a.gomez`'s rows for June, the corrected day showing the corrected times in Europe/Madrid; no `l.ruiz` row reachable | Pass: the result set contains no other account. Fail: any foreign row, or an empty view for a month that has rows | INT-001 `CurrentMonthHistoryAsync` | CI |
| TC-010 | An audit row written on the ordinary press, which inflates the compliance record and adds a write to the 1-second path | The store's `audit_record` row count recorded | A normal ClockIn press | No `audit_record` row is added; the clocking row itself carries `employee_account` and `pressed_at_utc` | Pass: audit count unchanged. Fail: any new audit row | TBL-004; INT-001; INT-008 is never called on this path | CI — audit reader |
| TC-011 | A3 — a clock-out never made carrying into the next day instead of staying an incomplete day | A ClockIn on 2026-06-23 with no ClockOut | The clock rolls to 24 June; no press is made | 23 June shows as incomplete for that date; 24 June has no inherited clocking; no row dated 24 June exists | Pass: the incomplete day stays on 23 June. Fail: a clocking dated 24 June, or a zero-filled clock-out | INT-001; TBL-001 | CI |

#### TC-001, TC-002 and TC-003 — the mandatory AC-005 procedure

```plantuml
@startuml
title TC-001, TC-002 and TC-003 — the mandatory AC-005 retry and duplicate-rejection test executed against PostgreSQL 18

participant "Driver — clocking page\nscript harness" as JS
participant "CLS-012 ClockingService\nINT-001" as SVC
database "TBL-001 clocking_record\nPostgreSQL 18, 0001_baseline applied" as DB
participant "Driver — audit reader\nreads TBL-004" as AUD

== TC-001 — a press made while the network is down is not lost ==
JS -> JS : employee presses at 17:03:05 Madrid (15:03:05Z);\nidempotencyKey = K1
JS -> JS : network to the portal is cut for 90 s —\nthe POST cannot be answered
JS -> JS : press held in localStorage;\nretry every 5 s, window 5 minutes

JS -> SVC : POST { pressedAtUtc = 15:03:05Z, idempotencyKey = K1 }\nat 17:04:40 Madrid
SVC -> DB : FindByIdempotencyKeyAsync(K1)
DB --> SVC : none
SVC -> DB : InsertAsync(a.gomez, calendar_date = 2026-06-22,\nkind = ClockOut, pressed_at_utc = 15:03:05Z, idempotency_key = K1)
DB --> SVC : clocking_id
SVC --> JS : RecordedClocking(15:03:05Z, WasDuplicate = false)
JS --> JS : confirmation reads 17:03 — the press time,\nnot 17:04:40

note over DB
  Pass/fail: exactly one row, pressed_at_utc = 15:03:05Z.
  FAIL if the stored time is the receipt time — the trail would
  record something the employee did not do (AC-005).
end note

== TC-002 — the same key submitted twice stores no second clocking ==
JS -> SVC : POST the same payload again { 15:03:05Z, K1 }
SVC -> DB : FindByIdempotencyKeyAsync(K1)
DB --> SVC : the row K1 produced
SVC --> JS : RecordedClocking(15:03:05Z, WasDuplicate = true) — nothing written

JS -> SVC : concurrent duplicate — two POSTs carrying K2 race
SVC -> DB : InsertAsync(... K2) — both attempts
DB --> SVC : 23505 on ux_clocking_idempotency_key for the loser
SVC --> JS : the loser resolves to the stored row — no second row

JS -> AUD : count audit_record rows before and after
AUD --> JS : unchanged — the ordinary press is not an audited event (SS-03)

note over DB
  Pass/fail: count(clocking_record where idempotency_key = K1) = 1;
  count for K2 = 1; audit_record count unchanged.
  This runs against PostgreSQL 18 with 0001_baseline applied: a repository
  stand-in that re-implements the invariant proves nothing (R008).
end note

== TC-003 — the retry window expires at 5 minutes ==
JS -> JS : the POST is never answered for 5 minutes
JS --> JS : the driver stops retrying at 300 s\nand the notice tells the employee to report to HR
JS -> AUD : confirm no clocking row was created for the expired key

note over JS
  Pass/fail: no retry is attempted after 300 s; no row exists for that key.
  The employee's escalation to HR is a declared process (SS-12), not code.
end note
@enduml
```

#### The clocking day as a test model

```plantuml
@startuml
title Portal — the clocking day as a test model: each state, the transition that reaches it and the Test Case that covers it (CON-001, CON-002, SS-12)

state "None — no clocking row for the date" as None
state "Open — a clock-in recorded, no clock-out" as Open
state "Complete — clock-in and clock-out" as Complete
state "Incomplete at midnight" as Incomplete
state "Corrected — a correction row exists for the date" as Corrected

[*] --> None

None --> Open : TC-004 press Clock In — one effective ClockIn row
None --> None : TC-006 a ClockOut press with no ClockIn is refused
Open --> Complete : TC-004 press Clock Out on the same calendar date
Open --> Open : TC-001, TC-002 a retried or duplicated press — no second row
Complete --> Complete : TC-005 a press on a completed day is refused
Open --> Incomplete : TC-011 the calendar date ends with no clock-out
Incomplete --> Corrected : TC-036 an HR correction supersedes the effective row
Complete --> Corrected : TC-036 an HR correction supersedes the effective row
None --> Corrected : TC-031 an HR insertion adds the missing clocking — no predecessor
Corrected --> Corrected : TC-036 a further correction supersedes the last effective row

note right of Open
  The date boundary: TC-007 — a 23:58 clock-out after a 23:55 clock-in stays
  on the same calendar date. TC-008 — calendar_date is the Europe/Madrid
  date of pressed_at_utc, never the UTC date.
end note
note bottom of Incomplete
  A clocking still open at midnight is an incomplete day for that date only
  and never carries into the next day (CON-001). It exports with ClockOut
  and HoursWorked empty — TC-024.
end note
note bottom of Corrected
  The original row is never updated and never deleted; the effective row is the
  one no other row supersedes (SS-12). The day exports Corrected = Y — TC-026.
end note
@enduml
```

### TC-012 to TC-019 — UC-007 Search Employee Directory (FR-007)

| TC | The failure it targets | Precondition | Input data | Expected outcome | Pass/fail criterion | Interface point | Automation / evidence |
|---|---|---|---|---|---|---|---|
| TC-012 | The main flow: an entry missing one of the seven displayed fields, or showing a field that is not one of them | Employee session; stand-in directory seeded; `TBL-003` links `a.ramirez` to `Contractor` | Search by name `Ramírez` — entry A, all six AD fields populated | One entry carrying name, job title, department, office, email, extension and worker category — exactly those seven | Pass: all six AD fields plus the category present, no private field rendered. Fail: a missing field the directory holds, or a field outside the declared set | INT-005 `SearchAsync`; CLS-004 | CI |
| TC-013 | A criterion that silently stops matching, e.g. the department filter only finding the Havana office | Stand-in directory with entries across the three offices and several departments | (a) department `Finance`; (b) office `Santiago` | (a) the Finance entries of every office; (b) every entry of that office only | Pass: each criterion returns its expected set. Fail: a missing office, or a superset | INT-005 `SearchAsync`; INT-009 `ReadEmployeesAsync` | CI |
| TC-014 | **R001 mechanism.** The LDAP read never leaves the process: an in-process object impersonates the gateway and nothing about the wire is proven | Stand-in LDAP directory listening on a TCP port; the gateway's host, bind account and base DN read from configuration (CON-017) | Any search | The stand-in records one bind and one search request carrying the criteria in the LDAP filter | Pass: the directory's connection and search counters are 1 for the search and the wire log shows the filter. Fail: zero connections, or a result returned with no connection — the gateway was replaced in process | INT-009 `ReadEmployeesAsync`; the stand-in directory | CI — `tests/` integration project against the stand-in |
| TC-015 | **R001 mechanism.** A directory entry with an empty job title or extension throws, renders a placeholder, or invents a value | Stand-in directory carries entry B (`p.bermudez`) with `jobTitle` and `extension` absent, and entry A fully populated | Search by department `Finance` | Entry B is returned with both fields empty; entry A carries its values | Pass: entry B present, neither field carries a value the directory does not hold — no `N/A`, no dash-string, no zero. Fail: an exception, or any invented value | INT-005 `SearchAsync`; INT-009; the stand-in directory | CI |
| TC-016 | A category filter that also lists the uncategorised, or that hides an uncategorised colleague when no filter is applied | `a.ramirez` has `Contractor`; `m.torres` has no link row in `TBL-003` | (a) filter `Contractor`; (b) no filter | (a) only the Contractor entries — `m.torres` excluded; (b) `m.torres` present with a blank category | Pass: (a) excludes the uncategorised entry, (b) includes it with the category column blank. Fail: a default category invented for `m.torres` | INT-005; INT-006 `ReadAsync`; TBL-003 | CI |
| TC-017 | A5 — the category filter is treated as a refinement that needs a text criterion | As TC-016 | Category filter `Contractor` with no name, department or office | Every entry whose category is `Contractor` is listed — `a.ramirez` among them | Pass: the filtered set equals the Contractor set. Fail: an empty result, or the whole directory | INT-005 `SearchAsync` | CI |
| TC-018 | A4 — no match producing an error or a stale previous result instead of an empty list | Populated stand-in directory | A name matching no entry; and a category filter whose value no entry holds | An empty result list; the four category values remain the only filter values offered | Pass: empty list, no exception, no previous result retained. Fail: an error page, or a partial list | INT-005 `SearchAsync`; CLS-004 | CI |
| TC-019 | A2 — LDAP unreachable: an error page instead of the no-connection message, or a cached directory served; and a cached copy of the six AD fields that drifts from AD | Stand-in directory reachable, then stopped; `extension` of entry A changed in the directory between the two searches | (a) search with the directory stopped; (b) search, change `extension` in the directory, search again | (a) the no-connection message, nothing rendered as a result; (b) the second search returns the new extension | Pass: (a) no result rows and the message rendered; (b) the changed value appears — no local copy exists (CON-006). Fail: a cached list, or a stale value | INT-005; INT-009; CLS-009 `NoConnectionView` | CI |

### TC-020 to TC-032 — UC-009 Export Monthly Clocking CSV (FR-009)

The fixture these cases read is in **Test Data** below. Cases are listed in the order a run applies them: TC-024 reads 2026-06-23 before HR's correction exists; TC-026 applies it and reads the same day again.

| TC | The failure it targets | Precondition | Input data | Expected outcome | Pass/fail criterion | Interface point | Automation / evidence |
|---|---|---|---|---|---|---|---|
| TC-020 | A column missing, renamed, or reordered — the contract an external reader depends on | HR session; the June 2026 base seed (F1..F6) | `ExportMonthAsync(2026, 6)` | The header row reads exactly `EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected` | Pass: the header split on `,` equals the eight names in that order, and every data row carries eight fields. Fail: any difference of name, count or order | INT-003 `ExportMonthAsync`; CLS-016 `ToCsvLine` | CI — CSV export reader |
| TC-021 | A date written in a display format, or a time with seconds or in 12-hour form — and a time in UTC instead of Madrid | F1 seeded: 06:02:50Z and 15:03:05Z on 2026-06-22 | The exported row for 2026-06-22 | `Date = 2026-06-22`; `ClockIn = 08:02`; `ClockOut = 17:03` — ISO 8601 date, 24-hour `HH:mm` without seconds, Madrid local | Pass: the three fields match those exact strings. Fail: a localized date, seconds, AM/PM, or the UTC time (06:02 / 15:03) | INT-003; CLS-016 | CI |
| TC-022 | `HoursWorked` computed from the minute-rounded display values instead of the recorded times — a rounding error exported as a payroll fact | F1 seeded, chosen so the two answers differ: 08:02:50 → 17:03:05 | The exported 2026-06-22 row | `HoursWorked = 9.00` — the recorded span is 9 h 0 m 15 s; the rounded 08:02 → 17:03 would give 9.02 | Pass: the cell reads `9.00`. Fail: `9.02`, or any value derived from the rounded times | INT-003; CLS-016 | CI |
| TC-023 | A row per clocking instead of per employee-day; a row for a day with no clocking; a missing row for a day that has one | Base seed (F1..F6); 2026-06-29 deliberately holds no clocking | `ExportMonthAsync(2026, 6)` | Exactly one row per employee per calendar date that has at least one clocking; 2026-06-29 produces no row | Pass: the row set equals the fixture's expected set, and no row exists for 2026-06-29. Fail: a duplicate employee-day row, an absence row, or a missing clocking day | INT-003 `ExportMonthAsync` | CI |
| TC-024 | **A1 — the empty-versus-zero rule.** A missing clock-out exported as `0` or `0.00` (which asserts the employee worked no hours), or the row dropped (which hides the incident) | Base seed only — **F7 not yet applied**; F2 gives 2026-06-23 one ClockIn and no ClockOut | The exported 2026-06-23 row | The row is present with `ClockOut` and `HoursWorked` both empty; `Corrected = N` | Pass: the row exists, both cells are the empty string, `Corrected = N`. Fail: `0`, `0.00`, `-`, the row absent, or a run that applied F7 first and so reads a corrected day | INT-003; CLS-016 | CI |
| TC-025 | **A3 — a default worker category invented for a worker with no link row** | F3 seeded: `l.ruiz` has no row in `TBL-003` | The exported 2026-06-24 row | `WorkerCategory` is empty; `FullName = Luis Ruiz` is still resolved | Pass: the cell is empty and the name is present. Fail: any category value not held in `TBL-003` | INT-003; INT-006 `ReadAsync` | CI |
| TC-026 | **A4 — `Corrected` not set, or the superseded (original) times exported instead of the corrected ones** | Base seed, then this case applies F7 — HR's inserted ClockOut on 2026-06-23, `is_correction = true`, `supersedes_clocking_id = null` | `ExportMonthAsync(2026, 6)` after F7 | The 2026-06-23 row now reads `ClockIn = 08:02`, `ClockOut = 17:03`, `HoursWorked = 9.00`, `Corrected = Y` | Pass: `Corrected` is `Y` and the times come from the correction row. Fail: `N`, or an empty `ClockOut` | INT-003; TBL-001 effective-row derivation | CI |
| TC-027 | `Corrected = Y` on every day, or on a day nobody touched | F1 seeded; 2026-06-22 untouched by HR | The exported 2026-06-22 row | `Corrected = N` | Pass: the cell is `N`. Fail: `Y`, or any value other than `Y`/`N` | INT-003; CLS-016 | CI |
| TC-028 | **The Madrid month window.** A clocking of another month inside the file, or a boundary clocking left out | F5 (1 July, 00:00:30 Madrid) and F6 (1 June, 00:00:00 Madrid = 31 May 22:00Z) seeded | `ExportMonthAsync(2026, 6)` | 1 June is included and dated 2026-06-01; the 1 July clocking is absent from the June file | Pass: the 2026-06-01 row present and no row dated 2026-07-01. Fail: a row dated 2026-07-01, or the absence of the 2026-06-01 row | INT-003; TBL-001 `ix_clocking_calendar_date` | CI |
| TC-029 | **A5 — a month with no clocking producing an error or a file with no header** | No clocking rows in 2026-04 | `ExportMonthAsync(2026, 4)` | A file with the eight-column header row and no data row | Pass: one line, equal to the header. Fail: an exception, an empty file, or a stray blank line | INT-003 | CI |
| TC-030 | `EmployeeId` mapped to another identifier, or transformed | A clocking row whose `employee_account` is `a.gomez` | The exported row | `EmployeeId = a.gomez` — the sAMAccountName written as-is, no mapping table | Pass: the cell equals the account recorded on the clocking row. Fail: a transformed or looked-up identifier | INT-003; TBL-001 `employee_account` | CI |
| TC-031 | **A6 — an inserted clocking on a day that had no clocking at all** | HR inserts a ClockIn and a ClockOut for 2026-06-26, a date with no clocking in the seed | The exported 2026-06-26 row | The day now produces a row, with `Corrected = Y` | Pass: the row exists with `Corrected = Y`. Fail: no row, or `N` | INT-003; TBL-001 | CI |
| TC-032 | **A7 — AD unreachable at export time: a partial or truncated file downloaded as if complete** | Stand-in directory stopped; base seed present | `ExportMonthAsync(2026, 6)` | The call fails and no file is produced; the page stays rendered with the no-connection message | Pass: no download, no partial stream, the message shown. Fail: a file with empty `FullName` cells, or a truncated file | INT-003; INT-009; CLS-007 | CI |

### TC-033 to TC-040 — store invariants, authorisation, audit attribution

These cases verify the cross-cutting mechanisms the three use cases rest on, at the boundary the Software Architecture Document names. They are not end-to-end verification of product behaviour.

| TC | The failure it targets | Precondition | Input data | Expected outcome | Pass/fail criterion | Interface point | Automation / evidence |
|---|---|---|---|---|---|---|---|
| TC-033 | **CON-001 in the store.** A second effective row of a kind on one date — the rule held only in one code path, not in the store | `0001_baseline` applied; an effective ClockIn for `a.gomez` on 2026-06-22 | A second `clocking_record` insert, `kind = ClockIn`, same account and date, `supersedes_clocking_id` null | The insert is rejected by `ux_clocking_root` with 23505 | Pass: the second insert fails; row count stays 1. Fail: the insert succeeds — the invariant is not held where every write path meets | TBL-001 `ux_clocking_root` | CI — against PostgreSQL 18 |
| TC-034 | **SS-12 in the store.** One row superseded twice — two corrections claiming the same predecessor, which would fork the effective row | An effective row and one correction row superseding it | A second correction row naming the same `supersedes_clocking_id` | The insert is rejected by `ux_clocking_supersedes` | Pass: the insert fails. Fail: two rows superseding one predecessor | TBL-001 `ux_clocking_supersedes` | CI |
| TC-035 | **CON-003 in the store.** Two items featured at once — the invariant held only in the form HR happens to use | `0001_baseline` applied; one published item featured | A second published item inserted with `is_featured = true`, and again as an update setting the flag | The store resolves it: exactly one row is featured after the write | Pass: `count(is_featured) = 1` after both a direct insert and a direct update. Fail: two featured rows, or an unhandled constraint error surfacing | TBL-002 `ux_news_item_featured`, `trg_news_item_featured_clear` | CI — the UC-006 screen path is E-2's case |
| TC-036 | **CON-002.** A correction overwriting the original in place — the previous value destroyed and the audit trail with it | An effective ClockIn on 2026-06-23; HR session | `CorrectAsync` superseding that row with a corrected time and a reason | A new row is appended with `IsCorrection = true` and `SupersedesClockingId` = the effective row; the original row is byte-identical afterwards | Pass: original row unchanged, new row present, exactly one audit row `ClockingCorrected`. Fail: the original row updated or deleted | INT-002 `CorrectAsync`; TBL-001 | CI |
| TC-037 | **Append-only broken.** The application role able to UPDATE or DELETE a clocking or an audit row | Migration applied; the application role connected | `UPDATE clocking_record SET …`; `DELETE FROM clocking_record`; the same on `audit_record` | All four statements are refused by privilege | Pass: every statement fails with a privilege error. Fail: any statement succeeds | TBL-001, TBL-004 privileges for `portal_app` | CI |
| TC-038 | **NFR-005.** An HR-only operation reachable by an employee session — the check only in the navigation | Two sessions against the stand-in OIDC issuer: one carrying the HR group claim, one without | As the employee session: `ExportMonthAsync`, `AssignAsync`, `PublishAsync`, `CorrectAsync`, `MonthOverviewAsync` | Every call is refused server-side; nothing is read, written or audited | Pass: each call refuses and leaves the store unchanged. Fail: any call succeeds, or is refused only by hiding a control | INT-007 `RequireHrAsync` on INT-002, INT-003, INT-004, INT-006 | CI |
| TC-039 | **NFR-005 / CON-005.** The worker category participating in an access decision | A worker with category `Intern` holding an employee session; a worker with `Full-time` holding an HR session | The HR-only operations as each session | The access decision depends only on the AD group claim: the Intern with the HR claim is granted, the Full-time without it is refused | Pass: both outcomes follow the group claim alone. Fail: the category changes any outcome | INT-007 `ResolveCallerAsync`; INT-006 | CI |
| TC-040 | **R013 — the audit row cannot name its subject.** A row that says who and when but not which news item, which worker or which day; and a correction row without its previous value and reason | HR session; one publish, one edit, one unpublish, one category change, one clocking correction performed | Read `TBL-004` directly from the store after each event | Five rows, each with `event`, `actor_account`, `occurred_at_utc` and its own subject column populated (`subject_news_item_id` for the three news events, `subject_ad_user_id` for the category change, both it and `subject_calendar_date` for the correction); `previous_value` and `reason` non-null for `ClockingCorrected` only | Pass: every subject column matches the event and the correction row carries both value and reason. Fail: a subject column null, or a value/reason on the other four events | TBL-004 `ck_audit_subject`, `ck_audit_clocking_carries_value_and_reason`; INT-008 `AppendAsync` | CI — audit reader, read from the store (no in-portal view is built) |

### TC-041 to TC-046 — UI baseline, absent screens and the human-measured thresholds

| TC | The failure it targets | Precondition | Input data | Expected outcome | Pass/fail criterion | Interface point | Automation / evidence |
|---|---|---|---|---|---|---|---|
| TC-041 | **NFR-008.** A control below AA contrast, without a visible focus indicator, under 40px, or unreachable by keyboard | Portal rendered against the stand-in issuer | Keyboard traversal of every screen; contrast and target-size measurement on every interactive pair | Every focusable element shows a visible focus indicator; every foreground/background pair meets AA; every target is at least 40px; every flow completes by keyboard alone | Pass: all four hold on every screen, including the clocking confirmation and the no-connection message. Fail: any single element below any of the four | CLS-002, CLS-003, CLS-004, CLS-007 — rendered UI | CI, corroborated by a human pass |
| TC-042 | **NFR-009.** A label in another language, or an actor addressed by a name other than the two declared | Portal rendered | Every screen label and actor address | All labels are English; the two actors are addressed as Employee and HR Administrator | Pass: no other language, no third actor name. Fail: any non-English string or other actor label | Rendered UI — every boundary class | CI |
| TC-043 | **R006 / NFR-001.** The page load exceeding 3 s as the employee experiences it — a server-response measure is not the measure | A deployed build on the corporate network; current Chrome and Edge on the workstation | Load the clocking page including its page-level script; repeat across the three offices | Full page load from the browser's request to the page displayed and usable is under 3 s | Pass: the measured span is under 3 s including the script. Fail: 3 s or over — raised as a Change Request, never self-granted | The clocking page through the corporate browser | **Human measurement** on the corporate network (R010) |
| TC-044 | **R006 / NFR-001.** The clocking operation exceeding 1 s from press to confirmation while the network answers | As TC-043; the network healthy | Press Clock In, then Clock Out; time from press to confirmation | Confirmation shown in under 1 s | Pass: under 1 s on both presses. Fail: 1 s or over. The AC-005 retry path does not carry this threshold | INT-001; the clocking page | **Human measurement** on the corporate network (R010) |
| TC-045 | **A screen that must not exist.** An archive, a delete, an audit view, a permission screen, a category administration, an employee edit form or a self-service clocking correction reachable anywhere | Portal built | Enumerate every route, navigation entry and rendered control in employee and HR sessions | None of the seven exists; no route resolves to one | Pass: no such route or control in either session. Fail: any one present, even reachable only by URL — an excluded capability has no screen and none is stubbed | The route table and the rendered navigation of COMP-001 | CI |
| TC-046 | **CON-012.** A client-side framework or router in a page other than the clocking page's one script | Portal built | Inspect the served page assets for each screen | The only client-side script is the clocking page's page-level script; no framework bundle, no client-side router | Pass: one page-level script, nothing else. Fail: a framework bundle or a router | Served assets of COMP-001 | CI |

### Architecture Test Execution Findings

**Smoke gate.** Both refs read are green, so detailed testing proceeded.

| Ref | Run | Commit | State |
|---|---|---|---|
| `iteration/E3` — the merged iteration branch | 50773104620 | a67c82ca | success — the four modules composed over one host file; the unit suites, the store-integration suite, the LDAP-wire suite and the Node script harness all execute |
| `main` (head) | 50775995499 | 87bd5502 | success — the store half only: `AddClockingModule` alone, no directory, no export, no identity, no page script |
| `feature/E3-R014-composition-root` — the composed candidate | 50770928471 | 4d963235 | success — the same four modules over one composition root |

**Which ref the verdicts are read at.** The head of `main` carries the store half only, so every verdict below is read at the merged iteration branch, run 50773104620 at a67c82ca, which is green and carries the composed architecture.

```plantuml
@startuml
title Portal — Elaboration E-4 architecture test execution: smoke gate, ref selection and verdict path

start

:Read the build state of main — run 50775995499 at 87bd5502, success;
note right
  The head of main carries the store half only — the condition
  the Risk List R011 row owns.
end note

:Read the build state of the merged iteration branch —
iteration/E3, run 50773104620 at a67c82ca, success;

if (green on the ref read?) then (yes)
  :Smoke passed — detailed testing proceeds;
else (no)
  :Stop — raise a blocker change request;
  stop
endif

:Read the composed candidate — feature/E3-R014-composition-root,
run 50770928471 at 4d963235, success;
:Read the test tree at iteration/E3 — the unit suites, the store
integration suite, the LDAP wire suite and the Node script harness;

if (does the ref carry the mechanism and does the run execute it?) then (yes)
  :Read the executed assertion from the test tree at that ref;
  if (the expected outcome holds in the CI-green run?) then (yes)
    :Record Pass against run 50773104620;
  else (no)
    :Record Fail — and raise a change request for the cause;
  endif
else (no)
  :Record Blocked — name the cause and the change request that carries it;
endif

if (a sub-assertion passed and the rest is blocked or unasserted?) then (yes)
  :Record Partial and its passed sub-assertions — a Partial never counts as a Pass;
else (no)
  :Keep the verdict recorded above;
endif

:Write the verdicts into Architecture Test Execution Findings;
stop
@enduml
```

**What the merged ref carries.** The four modules over one composition root — `src/Portal.Web/Program.cs` calling `AddIdentityModule`, `AddDirectoryModule`, `AddClockingModule` and `AddExportModule` with `UseAuthentication`/`UseAuthorization`, `MapRazorPages().RequireAuthorization()` and `MapClockingEndpoints()`; `src/Portal.Infrastructure/AdDirectory` (CLS-026 `LdapDirectoryGateway`); `src/Portal.Api/Directory`, `/Export`, `/Identity`, `/Category`; `src/Portal.Web/Pages/Clocking`, `Directory`, `HrClocking/Report`; `src/Portal.Web/wwwroot/js/clocking-retry.js` (CLS-011). The test tree: the store-integration suite against PostgreSQL 18, `LdapDirectoryGatewayWireTests` over `StandInLdapServer`, the exporter, page, authoriser, handler, service and latency suites, and `tests/Portal.Tests/Script/ClockingRetryScriptHarnessTests.cs` executing the page script through `tests/scripts/clocking-retry.harness.mjs` (Node 22, provisioned by `.github/workflows/ci.yml`).

**What is not on the ref.** No correction service (INT-002), no audit writer (INT-008), no category assignment path (UC-008), no news path (UC-002..UC-006), no HR overview (INT-002 `MonthOverviewAsync`).

**Verdict — per architectural mechanism.**

```plantuml
@startuml
title Portal — Elaboration E-4: the three architecturally significant paths and the ref that evidences each

skinparam componentStyle rectangle

package "Executed at run 50773104620 — iteration/E3, a67c82ca (the merged composed ref)" {
  component "UC-007 — LDAP read over TCP\nStandInLdapServer + LdapDirectoryGatewayWireTests\nPass: TC-012, TC-014 to TC-018\nPartial: TC-013, TC-019, TC-051" as P7
  component "UC-009 — CSV export contract\nClockingReportExporterTests + the report page month guard\nPass: TC-020 to TC-025, TC-027, TC-029, TC-030, TC-032, TC-056\nFail: TC-057 — Issue 34; Partial: TC-026, TC-028, TC-052\nBlocked: TC-053" as P9
  component "UC-001 — clocking POST, clocking page and the page script\nClockingServiceTests, ClockingPressHandlerTests,\nClockingPageTests, ClockingPostLatencyTests,\nClockingRetryScriptHarnessTests (Node)\nPass: TC-001, TC-004, TC-005, TC-048, TC-050\nPartial: TC-002, TC-003, TC-006 to TC-010, TC-047" as P1
}

package "Executed at run 50773104620 — the store integration suite on the same ref" {
  component "Store invariants — PostgreSQL 18, 0001_baseline applied\nux_clocking_idempotency_key, ux_clocking_root, clocking_record privileges\nTC-033 Pass; TC-002 and TC-037 Partial" as ST
}

package "Not executed on any ref" {
  component "Store guard and remaining constraints\ntrg_clocking_record_guard, CHECKs, foreign keys — Issues 17, 19\nTC-034, TC-035, TC-040, TC-058 to TC-065; TC-006 to TC-008 Partial" as ST2
  component "Correction service, audit writer, HR overview and category write\nINT-002 and INT-008 absent on the ref — Issue 15\nTC-031, TC-036, TC-039; TC-009, TC-010, TC-026, TC-038 Partial" as CORR
  component "Designed boundaries with no assertion — Issues 28, 35\nTC-011, TC-013, TC-019, TC-041, TC-042, TC-045,\nTC-046, TC-049, TC-051, TC-052, TC-053, TC-066 to TC-068" as GAP
}

P1 --> ST : ClockingService over the store, proven separately
P9 ..> ST2 : the month-window read is asserted over an in-process fixture
CORR ..> ST2

note bottom of P1
  The Node script harness executes CLS-011 through a stub DOM, stub
  localStorage, stub fetch and a virtual clock: the client half of
  AC-005 now carries executed evidence (TC-001, TC-003, TC-048, TC-050).
end note
note bottom of P9
  TC-056 passes on the Issue 27 correction: IsMonthInRange refuses all
  four malformed pairs inline before any exporter call.
  TC-057 fails on Issue 34: its designed expectation presumes a default
  month the page no longer has — UC-009 A8 refuses it inline.
end note
note bottom of GAP
  Issue 28 carries the designed boundaries with a passed sub-assertion
  and an unexercised remainder, or no assertion at all; Issue 35 carries
  the three AC-005 client boundaries the script harness does not drive.
end note
@enduml
```

**Verdict — per Test Case group.**

| Test Cases | What the run executed | Verdict | What decides it | Defect |
|---|---|---|---|---|
| TC-056 | The malformed month reference on the HR report page | **Pass** | `Report.cshtml.cs` refuses a year outside 1..9999 or a month outside 1..12 inline before any exporter call; `A_report_request_with_a_malformed_month_reference_refuses_inline_and_reads_nothing` (six `[InlineData]` pairs: 0/0, 0/3, 2026/0, 2026/13, -1/6, 10000/6) asserts `MonthRefused = true`, `Refused = false`, `spy.Calls == 0`; `The_export_action_refuses_a_malformed_month_reference_inline_and_never_calls_the_exporter` asserts the same on the export action with a `SpyClockingExport`. The case's expected outcome — the rendered inline refusal, neither interface operation called — is produced | — |
| TC-001 | The press made while the network is down; the stored time is the press time | **Pass** | Client half: `a press is held in localStorage and confirmed with the Madrid time` asserts the press is held with `pressedAtUtc = the press time`, a 36-character key, and the confirmation `Recorded at 08:02 (Europe/Madrid)`; `an offline press is retried with the same key and the same press timestamp` asserts one key and one timestamp across three attempts. Server half: `First_press_is_stored_with_the_client_timestamp_and_the_key` and `A_retry_with_a_later_receipt_time_still_reports_the_press_time_and_writes_nothing` assert one row and a stored `pressed_at_utc` equal to the press time, not the receipt time; `Two_posts_carrying_the_same_idempotency_key_leave_exactly_one_row_and_return_it` asserts one row on PostgreSQL 18 | — |
| TC-003 | The retry window expires at 5 minutes | **Pass** | `the retry window expires to the report it to HR message` runs the virtual clock to 300 s and asserts the message `The clocking could not be sent within 5 minutes. Report it to HR.`, the pending press cleared, zero timers remaining and no further fetch | — |
| TC-048 | A reload during the hold loses the press or mints a new key | **Pass** | `a pending press restored on the next page load is delivered with the same key and timestamp` seeds the held press, reloads the page and asserts exactly one fetch carrying the original key and the original `pressedAtUtc`, the queue cleared and the confirmation shown | — |
| TC-050 | A refused press keeps retrying from the held queue | **Pass** | `a permanent 4xx refusal is not retried and clears the pending press` answers 409 and asserts one fetch only, zero timers, the pending press cleared and the server's message shown once; `a 5xx answer is retried like a network failure` asserts the opposite class for 503 | — |
| TC-004, TC-005 | The main flow pair; a press on a completed day refused | **Pass** | `A_clock_out_after_a_clock_in_is_stored_and_completes_the_day`, `Today_status_reports_an_open_day_before_the_clock_out`, `A_second_clock_in_on_the_same_calendar_date_is_refused_and_writes_nothing`, `A_day_with_no_clocking_renders_the_Clock_In_button`, `An_open_day_renders_the_Clock_Out_button`, `A_completed_day_renders_no_button_at_all`, `A_press_is_recorded_against_the_account_in_the_session`; the store half of the day rule is TC-033 | — |
| TC-012, TC-014, TC-015, TC-016, TC-017, TC-018 | UC-007 — the read over the wire, the empty attribute, the category join and filter, no match | **Pass** | `LdapDirectoryGatewayWireTests` binds the gateway to `StandInLdapServer` over TCP (`server.BindCount >= 1`, `LastBindAccount`, `LastBaseDn`), returns the populated entry and the entry whose `title` and `telephoneNumber` are absent with both fields null and no default invented; `DirectorySearch_over_the_gateway_joins_the_category_and_keeps_the_empty_attributes_empty`, `Search_with_a_category_filter_excludes_an_entry_that_has_no_category`, `Search_with_a_category_filter_that_matches_nothing_returns_an_empty_list`, `The_directory_markup_renders_the_seven_columns_of_the_colleague_row` | — |
| TC-020, TC-021, TC-022, TC-023, TC-024, TC-025, TC-027, TC-029, TC-030, TC-032 | UC-009 — the eight-column contract, Madrid `HH:mm`, hours from the recorded times, one row per employee-day, empty-never-zero, `Corrected` N on an untouched day, the header-only file, `EmployeeId` as-is, the unreachable directory | **Pass** | `The_header_is_the_eight_declared_columns_in_order`, `ClockIn_and_ClockOut_are_Madrid_local_HH_mm_without_seconds`, `Date_is_written_ISO_8601`, `HoursWorked_is_two_decimals_from_the_recorded_times_not_the_minute_rounded_values` (9.03 against the rounded 9.02), `One_row_per_employee_per_day_with_at_least_one_clocking_and_none_for_a_day_without_one`, `A_missing_clock_out_exports_empty_ClockOut_and_HoursWorked_and_the_row_is_still_exported`, `WorkerCategory_is_empty_when_no_link_exists_and_the_declared_text_when_it_does`, `An_empty_month_returns_the_header_only_and_reads_no_directory`, `When_the_directory_is_unreachable_the_export_fails_and_produces_no_file`, `The_export_action_stays_inline_with_no_file_when_the_directory_is_unreachable` | — |
| TC-033 | CON-001 at the store — one effective row per employee, date and kind | **Pass** | `A_second_effective_row_for_the_same_employee_date_and_kind_raises_from_the_store_ux_clocking_root` fired `ux_clocking_root` on the ephemeral PostgreSQL 18, translated the 23505 to `ClockingRuleViolationException` and asserted the row count stays 1 | — |
| TC-057 | The report page's default month resolved from the Europe/Madrid date | **Fail** | The page carries no default month: `IsMonthInRange()` refuses an absent or zero month reference inline (`MonthRefused = true`, zero exporter calls), which is the UC-009 A8 and UC-010 A6 behaviour TC-056 asserts. The case's expected outcome — July 2026 preselected and `MonthOverviewAsync(2026, 7)` called — is not produced, and the authority it was designed against forbids it. The failure the case hunts no longer exists in the mechanism | Issue #34 |
| TC-002 | The repeated and concurrent key stores no second clocking | **Partial** | Pass: `A_second_row_with_the_same_idempotency_key_raises_from_the_store_ux_clocking_idempotency_key` and `Two_posts_carrying_the_same_idempotency_key_leave_exactly_one_row_and_return_it` fired `ux_clocking_idempotency_key` on PostgreSQL 18 and asserted one row and the stored row returned with `WasDuplicate = true`; `A_repeated_key_answers_the_stored_row_and_writes_nothing` at the handler. Blocked: the concurrent race runs only against `RacingPressRepository`, an in-process stand-in; no HTTP client POSTs the endpoint | Issue #15 |
| TC-006, TC-007, TC-008 | Clock Out with no Clock In; the midnight pair; the Europe/Madrid calendar date | **Partial** | Pass at the service: `A_clock_out_without_a_clock_in_on_that_date_is_refused`, `The_calendar_date_is_the_Madrid_date_of_the_press_not_the_UTC_date`, `Today_status_reports_a_day_with_no_clocking_as_open`. Blocked: `trg_clocking_record_guard` has never fired — no insert reaches its branches | Issue #19 |
| TC-009 | Own history: the caller's rows only, the corrected day in Madrid time | **Partial** | Pass: `Current_month_history_returns_only_the_callers_own_rows_of_that_month`, `The_history_shows_the_callers_own_clockings_with_Madrid_times`. Blocked: the HR-corrected day is not asserted — no correction service exists on the ref | Issue #15 |
| TC-010 | No audit row written on an ordinary press | **Partial** | Pass: `The_press_path_touches_only_the_clocking_family_and_writes_no_audit_row`. Blocked: no audit row count is read from `TBL-004` — no audit writer exists on the ref | Issue #15 |
| TC-013 | Department and office criteria find the right set | **Partial** | Pass: `ReadEmployeesAsync_sends_the_department_and_office_criteria_in_the_LDAP_filter_over_the_wire`, `BuildFilter_with_department_and_office_pushes_both_into_the_filter`. Blocked: no assertion compares the returned set with the expected set per criterion | Issue #28 |
| TC-019 | LDAP unreachable: the message, no cache, no local copy | **Partial** | Pass: `ReadEmployeesAsync_when_the_directory_is_unreachable_raises_DirectoryReadUnavailableException`, `Search_when_the_directory_is_unreachable_raises_DirectoryReadUnavailable_and_caches_nothing`, `A_failed_directory_read_shows_no_connection_and_returns_no_entries`. Blocked: no test changes a directory attribute between two reads | Issue #28 |
| TC-026 | `Corrected = Y` and the corrected times on the day HR touched | **Partial** | Pass over a fixture: `Corrected_is_Y_when_HR_corrected_or_inserted_a_clocking_of_the_day_and_N_otherwise`, `The_effective_row_of_a_supersession_chain_is_exported_and_the_original_is_not`. Blocked: the case's input is HR's insertion through INT-002, which does not exist on the ref | Issue #15 |
| TC-028 | The Madrid month window | **Partial** | Pass over a fixture: `The_month_window_includes_the_first_and_the_last_day_and_excludes_another_month`. Blocked: the window is applied by the fixture repository; `NpgsqlClockingRepository`'s month read is not asserted against PostgreSQL 18 | Issue #6 |
| TC-037 | Append-only and least privilege for the application role | **Partial** | Pass on `clocking_record`: `The_application_role_holds_no_UPDATE_and_no_DELETE_on_clocking_record`. Blocked on `audit_record`: no assertion reads its privileges | Issue #19 |
| TC-038 | An HR-only operation refused server-side for an employee session | **Partial** | Pass: `RequireHr_refuses_a_non_HR_caller_server_side`, `The_export_action_is_refused_for_an_employee_and_writes_no_file`, `A_press_with_no_authenticated_session_is_refused`. Blocked: four of the five named operations do not exist on the ref, and no route-level check exercises the HTTP pipeline | Issue #15 |
| TC-046 | One page-level script, no client framework | **Partial** | Pass: `The_page_markup_references_one_script_and_one_clocking_button` asserts one `<script` in `Clocking.cshtml`; `The_script_is_a_page_level_script_with_no_client_framework` asserts no `import`, `require(`, framework name or `pushState` in the script. Blocked: `Directory.cshtml`, `Report.cshtml` and `Index.cshtml` are not enumerated | Issue #28 |
| TC-047 | A session expiring inside the retry window | **Partial** | Pass: the harness executes the 4xx refusal class — `a permanent 4xx refusal is not retried and clears the pending press` asserts one fetch, zero timers, the queue cleared and the server's message shown. Blocked: no scenario drives a 401 session expiry and none asserts zero rows for the key after it | Issue #35 |
| TC-051 | LDAP filter metacharacters in a search criterion | **Partial** | Pass as a pure function: `EscapeAssertionValue_escapes_the_RFC4515_special_characters` for parentheses, asterisk and backslash. Blocked: no search carrying a metacharacter is driven over the wire | Issue #28 |
| TC-052 | A `FullName` carrying a comma or a quote | **Partial** | Pass: `A_full_name_carrying_a_comma_is_quoted`. Blocked: a quote inside a name and a CSV-reader round-trip of the eight fields are not asserted | Issue #28 |
| TC-055 | An unauthenticated request refused — no route served | **Partial** | Pass at the component: `A_press_with_no_authenticated_session_is_refused`, `ResolveCaller_refuses_an_unauthenticated_principal`, `ResolveCaller_refuses_a_session_without_an_account_claim`. Blocked: no assertion drives an unauthenticated GET over the composed HTTP pipeline | Issue #15 |
| TC-011, TC-041, TC-042, TC-045, TC-049, TC-053 | The day after an incomplete day; the accessibility baseline; the UI language; the absent screens; the day after an incomplete day on the page; the DST transition day | **Blocked** | No assertion exists at the ref for any of these six boundaries — the mechanisms are present and no test drives them | Issue #28 |
| TC-031, TC-036, TC-039, TC-066 | An inserted clocking; a correction that appends; the category not driving access; a correction inverting the pair | **Blocked** | No correction service (INT-002), no audit writer (INT-008) and no category assignment path on the ref | Issue #15 |
| TC-034, TC-035, TC-040, TC-058 to TC-065 | Single supersession, one featured item, the audit subject and value constraints, the closed-list CHECKs, the clocking row-shape CHECKs, the two foreign keys, the trigger's correction branches, the blank reason, the two-deep chain | **Blocked** | No insert reaches any of these constraints at the ref; `BaselineSchemaTests` matches them as SQL text only | Issues #17, #19 |
| TC-067, TC-068 | The held press under another employee's session; the client timestamp accepted as sent | **Blocked** | Designed in Elaboration iteration 4 and not scripted: the harness carries no scenario that signs a second employee in on the held press, nor one that submits a client clock away from the server's own | Issue #35 |
| TC-043, TC-044, TC-054 | NFR-001's thresholds as the employee experiences them | **Not run** | Evidence source is human measurement on the corporate network (R010); no deployed build exists. `Clocking_press_answers_within_the_NFR001_one_second_budget` measures the server-side engineering target against a stand-in store and is not NFR-001's measure | — |

**Defects raised in this execution.** Each carries the canonical labels (`change-request`, `cr:logged`, `nature:defect`, and its severity); priority is the Change Control Manager's.

| Issue | Defect | Severity | Test Cases it decides |
|---|---|---|---|
| Issue #34 | TC-057's designed expectation is superseded by UC-009 A8 — the HR report page refuses an absent month inline and carries no default month, so the case's expected outcome is one the declared authority forbids | minor | TC-057 (Fail) |
| Issue #35 | Three AC-005 client boundaries the script harness does not drive: a session expiring inside the hold (TC-047), a held press delivered under the next employee's session (TC-067), the accepted client timestamp against a wrong workstation clock (TC-068) | major | TC-047 (Partial), TC-067, TC-068 (Blocked) |

**Defects of earlier executions — what the ref shows this round.**

| Issue | Defect | Observation on the merged ref |
|---|---|---|
| Issue #27 | The HR report page defaulted a malformed month instead of refusing it | corrected — `IsMonthInRange()` refuses all four malformed pairs inline before any exporter call; TC-056 reaches Pass |
| Issue #5 | `clocking-retry.js` asserted by substring, never executed | the Node harness `tests/scripts/clocking-retry.harness.mjs` executes the script through a stub DOM, stub localStorage, stub fetch and a virtual clock, and CI provisions Node 22 — TC-001, TC-003, TC-048, TC-050 reach Pass |
| Issue #28 | Twelve designed boundaries carry no assertion | persists — TC-013, TC-019, TC-046, TC-051, TC-052 remain Partial; TC-011, TC-041, TC-042, TC-045, TC-049, TC-053 remain Blocked |
| Issue #15 | The three approved mechanism vehicles refused at merge on the shared composition root | the three subsystems are on `iteration/E3`; the correction service, the audit writer and the HR overview are still absent |
| Issue #6 | COMP-004 CSV export contract | the contract tests execute; the store-side month read is still unasserted against PostgreSQL 18 |
| Issue #7 | The LDAP gateway never binds to a directory | the wire read binds over TCP and the empty-attribute entry returns empty — TC-014 and TC-015 reach Pass |
| Issue #8 | CI provisions no PostgreSQL 18 and no stand-in directory | the PostgreSQL 18 service and the migration step are on the workflow; the stand-in directory is started in-process on loopback by the test suite; Node 22 is provisioned |
| Issue #17, Issue #19 | The remaining baseline constraints never fire | persists — `PostgresStoreIntegrationTests` performs the same five assertions and still returns when `PORTAL_TEST_POSTGRES` is absent (Issue #18) |
| Issue #18 | A run without the store reports green | persists — `if (admin is null) return;` stands in every `[Fact]` of `PostgresStoreIntegrationTests` |

**Observation for the next execution.** Three gaps were seen and not raised separately because the mechanism behind each is proven: TC-002(b) — the concurrent duplicate race runs only against `RacingPressRepository`; TC-028 — the exporter's month window is applied by the fixture repository rather than by the SQL the ref ships; TC-055 — the anonymous boundary is asserted at the authoriser and the handler, not over the composed HTTP pipeline.

**What moves a case out of Blocked or Partial.** TC-067 and TC-068 need harness scenarios (Issue #35); TC-047 needs the 401 scenario (Issue #35). TC-006, TC-007, TC-008, TC-034, TC-035, TC-037, TC-040 and TC-058 to TC-065 need the store constraints fired (Issues #17, #19). TC-009, TC-010, TC-026, TC-031, TC-036, TC-038, TC-039, TC-055 and TC-066 need the correction service, the audit writer and the composed HTTP pipeline (Issue #15). TC-011, TC-013, TC-019, TC-041, TC-042, TC-045, TC-046, TC-049, TC-051, TC-052 and TC-053 need the assertions Issue #28 names. TC-028 needs the month read asserted against PostgreSQL 18 (Issue #6). TC-057 returns to a Pass only when the case is restated to the UC-009 A8 refusal its authority declares (Issue #34).

**What this execution claims.** Twenty-four Test Cases pass at run 50773104620 at a67c82ca: the LDAP read over the wire with the empty-attribute entry, the CSV export contract in its eight columns with Madrid times and empty-never-zero, the report page's inline refusal of a malformed month, the clocking day's pair and its refusal of a second effective row, the AC-005 page script held in localStorage and retried for five minutes with the same key and timestamp, the category join and filter, and `ux_clocking_root` on a live PostgreSQL 18. One fails: TC-057, on the supersession of its designed expectation by UC-009 A8 (Issue #34). Every other case is Partial or Blocked, each naming the change request that carries its cause. The verdict distribution stands in **Verdicts** below.

### Test ideas — UC-001 clocking press, retry and the day rule

Ranked by probability of failure times impact. Each idea names the TC-NNN that hunts it; an idea no TC-NNN hunts is a gap row under Coverage Gaps.

| Rank | The idea — the failure it hunts | Boundary value | Expected result | Where it lands |
|---|---|---|---|---|
| 1 | A retried POST is accepted twice and the CSV later exports the duplicate as fact | the same idempotency key, replayed 1 s and 240 s after the press, and twice concurrently | one `clocking_record` row per key; the second answer carries the first recorded time | TC-001, TC-002 |
| 1 | The stored time is the receipt time, not the press time — the trail records what the employee did not do | press at 17:03:05 Madrid, POST delivered at 17:04:40 | `pressed_at_utc = 15:03:05Z`; the confirmation reads 17:03 | TC-001 |
| 1 | The day the clocking belongs to is the UTC date, not the Europe/Madrid date | 00:00:30 Madrid on 1 July = 22:00:30Z on 30 June | `calendar_date = 2026-07-01`; a row submitted as 2026-06-30 is refused | TC-008 |
| 1 | A pair is recorded twice on one day, or a Clock Out is stored with no clock-in | a third press on a completed day; a Clock Out on an empty day | refusal, no new row | TC-005, TC-006 |
| 1 | An overnight pair is recorded as two half-days, or the open day carries into the next date | Clock In 23:55, Clock Out 23:58, same date; then the date rolls with no press | both rows on that date; the next date holds no inherited clocking | TC-007, TC-011 |
| 1 | The ordinary press writes an audit row, inflating the compliance record and adding a write to the 1-second path | a normal Clock In press | `audit_record` count unchanged | TC-010 |
| 1 | The employee's own history leaks another employee's rows, or omits a day HR corrected | two employees with June rows, one corrected day | only the caller's rows, the corrected day showing the corrected times | TC-009 |
| 1 | A press held in localStorage is delivered under another employee's session — the held press outlives its owner on a shared workstation, so the clocking is recorded against whoever signs in next | press held by `a.gomez`, the session ends with the hold open, the next employee signs in on the same browser inside the 5-minute window | no clocking row for the second employee: the press is refused or discarded with the session that made it | TC-067 |
| 1 | The client timestamp the server accepts is taken as sent, so a workstation clock set wrong writes a time, or a whole calendar date, the export reports as fact | a client clock 3 h ahead of the receipt; a client clock set to the previous day; a press at 23:59:30 Madrid | `pressed_at_utc` equals the sent instant and `calendar_date` is its Europe/Madrid date — never the receipt time; a press on a date already holding a complete pair is refused | TC-068 |
| 2 | An authenticated session carrying no AD account claim presses Clock In: the clocking POST answers an unhandled server error, the page script reads a 5xx as transient and retries to the 300-second window, and the employee is then told to report a clocking the product lost | an authenticated principal with no account claim, pressing with the network answering | the inline SS-01 refusal — no clocking row written, no retry, no report-to-HR instruction | **gap row 20** — no TC-NNN |
| 2 | The employee's own current-month history is resolved from the UTC month instead of the Europe/Madrid month, so a clocking made just after midnight on the first of the month is absent from the month the page shows | a clocking at 00:30 Madrid on 1 July = 22:30Z on 30 June, read as the current month | the July history carries the 1 July clocking | **gap row 21** — no TC-NNN |
| 2 | The held press is refused because the session expired inside the retry window and is then lost | session expires at 120 s of the 5-min hold | zero rows for the key, no confirmation shown, the queue cleared | TC-047 |
| 2 | Reloading the clocking page during the hold drops the press or resends it under a new key | reload at 60 s into the hold, network still down | one row for the original key, no second key minted | TC-048 |
| 2 | After an incomplete day the page still offers Clock Out for yesterday's open pair | Clock In on 23 June, next visit on 24 June | the 24 June page offers Clock In; the 23 June pair stays open on 23 June | TC-049 |
| 2 | A press refused for a completed day keeps retrying from the held queue | refusal arrives while the page holds the press | the queue drops the key, no further retry, the refusal shown | TC-050 |
| 2 | The clocking operation exceeds 1 s from press to confirmation while the network answers | press → confirmation | under 1 s, both presses | TC-044 |
| 2 | The clocking page load exceeds 3 s including its page-level script | browser request → page usable | under 3 s | TC-043 |
| 3 | A press made at the 5-minute limit is retried once more after the window closed | the 300th second | no retry after 300 s | TC-003 |
| 3 | The confirmation shows the server's clock, or a 12-hour format | a press at 17:03 Madrid | 17:03 displayed | TC-004 |
| 3 | A clock-out with no clock-in is offered as the next button after an unsuccessful first press | Clock Out refused, page re-read | the button still offers Clock In | TC-006 |

**Boundary values this group owns.** The clocking day: 00:00:00 and 23:59:59 Europe/Madrid on one date (TC-008, TC-007); one second either side of midnight (TC-007, TC-011). The retry window: 299 s, 300 s, 301 s (TC-003). The pair count: zero, one, two effective rows of a kind on one date (TC-004, TC-005, TC-006). The idempotency key: the same key at 1 s and at 240 s, and two keys racing (TC-002). The held press's owner: the session that created it against the session that delivers it (TC-067). The accepted client time: the server's own instant against a client instant minutes, hours and one day away from it (TC-068). The session's claim set: a session carrying the AD account claim against one carrying none (gap row 20; TC-055 covers the anonymous caller and TC-038 the employee on an HR-only operation). The month the employee's own history resolves: 00:30 Madrid on 1 July against 22:30Z on 30 June (gap row 21).

```plantuml
@startuml
title Portal — gap rows 20 and 21: the two uncovered rank 2 failures on the UC-001 path

participant "Employee browser\nCLS-011 clocking page script" as JS
participant "Clocking endpoint\nClockingModule MapClockingEndpoints" as EP
participant "CLS-023 PortalAuthorizer\nINT-007 ResolveCallerAsync" as AUTH
database "TBL-001 clocking_record" as DB

== gap row 20 — an authenticated session carrying no AD account claim presses Clock In ==
JS -> EP : POST { pressedAtUtc, idempotencyKey } — session authenticated,\nno sAMAccountName claim
EP -> AUTH : ResolveCallerAsync(principal)
AUTH --> EP : throws UnauthenticatedCallerException
EP --> JS : no handler for that exception — an unhandled 500
JS -> JS : the response-class branch reads the 5xx as transient —\nretry every 5 s to the 300-second window (the rule TC-050 asserts)
JS --> JS : at 300 s the notice tells the employee to report the clocking to HR
note over DB
  Row count 0 — the clocking is lost, and the employee is sent to a
  manual HR correction for a failure the product caused.
  What a TC must assert: the inline SS-01 refusal, no retry, no row
  written — the branch every page handler already carries.
end note

== gap row 21 — the employee's own current-month history resolved from the UTC month ==
JS -> EP : the employee clocks in at 00:30 Madrid on 1 July\n(22:30Z on 30 June)
JS -> EP : opens own current-month history
note over JS
  Resolved from the UTC date the month is June: the clocking just made
  is absent from the month the page shows. Resolved from the Europe/Madrid
  date the month is July and the clocking is in it.
  TC-057 hunts this boundary on the HR report page; no TC-NNN hunts it here.
end note
@enduml
```

### Test ideas — UC-007 directory read, categories and the empty attribute

| Rank | The idea — the failure it hunts | Boundary value | Expected result | Where it lands |
|---|---|---|---|---|
| 1 | The LDAP read never leaves the process — an in-process object impersonates the gateway | any search | one bind and one search request recorded by the stand-in directory | TC-014 |
| 1 | An entry with an empty job title or extension throws, or invents a value | `jobTitle` and `extension` absent on an entry | both fields rendered empty; no `N/A`, no dash-string, no zero | TC-015 |
| 1 | A local copy of the six AD fields drifts from AD | the directory attribute changed between two searches | the second search reads the new value | TC-019 |
| 2 | A criterion carrying LDAP filter metacharacters returns the whole directory or raises an LDAP error | `*`, `(`, `)`, `\`, `)(uid=*` | each escaped and matched literally; the literal-matching set or an empty list | TC-051 |
| 2 | The directory page load exceeds 3 s as the employee experiences it | browser request → page usable | under 3 s including the result render | TC-054 |
| 2 | The category filter also lists the uncategorised, or hides them when no filter is applied | one worker with a link row, one with none | filtered: uncategorised excluded; unfiltered: present, column blank | TC-016, TC-017 |
| 2 | A category filter applied with no text criterion is treated as a refinement needing a text term | filter `Contractor` alone | every Contractor entry listed | TC-017 |
| 2 | LDAP unreachable renders an error page, or a cached list, rather than the no-connection message | directory stopped, then restarted | the message, no result rows, no cache | TC-019 |
| 3 | A criterion silently stops matching one of the three offices | department `Finance`; office `Santiago` | the expected set per criterion | TC-013 |
| 3 | An entry shows a field outside the declared six plus the category | a populated entry | exactly seven fields | TC-012 |
| 3 | No match raises an error or retains a previous result | a name matching nothing | empty list | TC-018 |

**Boundary values this group owns.** Field emptiness: an absent attribute, an attribute present with an empty value, an attribute with a single character (TC-015). The category column: no link row, one of the four values, a clear (TC-016, TC-017). The result set: zero matches, one match, every entry (TC-013, TC-018). AC-003's 10 seconds is a human-measured threshold and names no CI Test Case.

### Test ideas — UC-009 the CSV contract and the month window

| Rank | The idea — the failure it hunts | Boundary value | Expected result | Where it lands |
|---|---|---|---|---|
| 1 | `HoursWorked` is computed from the minute-rounded display values instead of the recorded times | 08:02:50 → 17:03:05 | `9.00`; the rounded values would give `9.02` | TC-022 |
| 1 | A missing clock-out exports `0` or `0.00`, or the row is dropped | a Clock In with no Clock Out | `ClockOut` and `HoursWorked` empty, `Corrected = N`; the row present | TC-024 |
| 1 | `Corrected` is not set, or the superseded times are exported instead of the corrected ones | HR inserts the missing Clock Out (F7) | `Corrected = Y`, the corrected times | TC-026 |
| 1 | A row per clocking instead of per employee-day, or a row for a day with no clocking | 29 June with no clocking | one row per employee-day with a clocking; no row for 29 June | TC-023 |
| 1 | A column missing, renamed or reordered | the header row | the eight names in the declared order | TC-020 |
| 1 | A clocking of another month inside the file, or a boundary clocking left out | 1 June 00:00:00 and 1 July 00:00:30 Madrid | 1 June present, 2026-07-01 absent | TC-028 |
| 1 | A date in a display format, a time with seconds, or a time left in UTC | 06:02:50Z → 15:03:05Z | `2026-06-22`, `08:02`, `17:03` | TC-021 |
| 1 | A default worker category is invented for a worker with no link row | a worker with no link row | `WorkerCategory` empty, `FullName` resolved | TC-025 |
| 1 | The export writes an HoursWorked one hour wrong on a DST transition day | 2026-03-29 and 2026-10-25 Europe/Madrid | `2.00` and `3.00` from the recorded instants; the wall-clock answers would give `3.00` and `2.00` | TC-053 |
| 1 | An inserted clocking on a day that had no clocking produces no row | insert on a date with no seed clocking | row present, `Corrected = Y` | TC-031 |
| 1 | `EmployeeId` is mapped to another identifier or transformed | account `a.gomez` | the cell equals the recorded account | TC-030 |
| 1 | A day corrected twice: the export reads the intermediate correction rather than the effective row | two corrections superseding one another, same day | the latest effective row, `Corrected = Y`, HoursWorked from the recorded times | TC-064 |
| 2 | A `FullName` carrying a comma or a quote misaligns the eight columns | `Gomez, Ana` and `O'Brien, Seamus` | eight fields per row, the quoted value round-tripped | TC-052 |
| 2 | A clock-out preceding its clock-in exports a negative HoursWorked — an export row asserting an employee worked less than no hours | a corrected pair whose clock-out is 07:30 against a clock-in of 08:02, same date | the cell is never negative: the correction is refused with no clocking row and no audit row, or the pair it stores computes to a span of time | TC-066 |
| 2 | AD unreachable at export time produces a partial or truncated file downloaded as complete | directory stopped mid-export | no download, no partial stream, the no-connection message | TC-032 |
| 2 | A month with no clocking produces an error or a file with no header | a month with no rows | the header row and no data row | TC-029 |
| 2 | A malformed month reference on the HR report page reaches the month window and an unhandled server error is returned instead of the page's inline refusal | no year, year 0, month 13, month 0 | the page renders its inline refusal and calls neither interface operation | TC-056 |
| 2 | The report page's default month resolved from the UTC date instead of Europe/Madrid | 00:30 on 1 July Madrid = 22:30Z on 30 June | July 2026 preselected | TC-057 |
| 3 | `Corrected = Y` on every day, or on a day nobody touched | an untouched day | `Corrected = N` | TC-027 |

**Boundary values this group owns.** The month window: 00:00:00 on the first day and 23:59:59 on the last, in Europe/Madrid (TC-028); one second after the last (TC-028); a press whose UTC date is the previous month (TC-028). The month reference the HR report page receives: absent, zero, thirteen (TC-056); the instant the page preselects a month, on either side of the Madrid month boundary (TC-057). Row cardinality: zero, one, two clockings on one employee-day (TC-023). The empty-versus-zero cell: absent clock-out, absent category (TC-024, TC-025). HoursWorked: a span whose rounded and recorded answers differ (TC-022); a span of exactly zero when clock-out equals clock-in; a DST transition day whose recorded span and wall-clock span differ by an hour (TC-053); a span whose end precedes its start (TC-066). Field content: a `FullName` carrying a comma or a quote (TC-052). Supersession depth: one correction (TC-026) and two (TC-064).

### Test ideas — store invariants, authorisation and audit attribution

| Rank | The idea — the failure it hunts | Boundary value | Expected result | Where it lands |
|---|---|---|---|---|
| 1 | A rule held only in one code path rather than in the store, so a second write path breaks it | a direct second insert on a real PostgreSQL 18 instance | the unique index or trigger fires | TC-033, TC-034, TC-035 |
| 1 | A correction overwrites the original in place, destroying the previous value and the trail | one correction superseding an effective row | a new row appended; the original row byte-identical | TC-036 |
| 1 | The application role can UPDATE or DELETE a clocking or an audit row | UPDATE and DELETE on both tables | privilege refusal on all four statements | TC-037 |
| 1 | An HR-only operation is reachable from an employee session, refused only by hiding the control | an employee session on five HR operations | every call refused server-side, store unchanged | TC-038 |
| 1 | The worker category participates in an access decision | an Intern with the HR claim; a Full-time worker without it | the outcome follows the AD group claim alone | TC-039 |
| 1 | The audit row cannot name its subject — who and when but not which item, worker or day | one of each audited event | every subject column populated; `previous_value` and `reason` on the correction row only | TC-040 |
| 1 | A second correction names the same predecessor, forking the effective row | two corrections, one predecessor | the second insert refused | TC-034 |
| 1 | Two featured flags exist at once after a direct update | a second item set featured | exactly one featured row after the write | TC-035 |
| 1 | A request with no authenticated session is served — the SSO boundary bypassed | an unauthenticated GET on every route, and an unauthenticated POST to the clocking endpoint | the sign-in challenge on every route, nothing read, nothing written | TC-055 |
| 1 | A published news item carrying a category value outside the four is stored | `news_category` = `Finance`, and `''` | insert refused, no row stored | TC-058 |
| 1 | A worker category outside the four closed values is accepted and stored | `category` = `FullTime`, and `''` | insert refused, no row stored | TC-059 |
| 1 | A clocking row whose shape the baseline forbids is stored — an unknown kind, a correction carrying a key, an ordinary press carrying none, a row naming itself as its predecessor | each of the four shapes | insert refused with 23514, no row stored | TC-060 |
| 1 | A reference naming no existing row is stored, or an audited news item is deleted from under its audit rows | `supersedes_clocking_id` / `subject_news_item_id` = 999999; DELETE of the news row | 23503 on the insert, `ON DELETE RESTRICT` on the delete | TC-061 |
| 1 | A correction whose time falls on another calendar date is stored — the pair spans midnight through the correction path | a time on the neighbouring date | the trigger refuses the insert | TC-062 |
| 1 | A correction superseding a row of another employee, another date or another kind is stored | a mismatched predecessor | the trigger refuses the insert | TC-063 |
| 1 | A day corrected twice resolves to the intermediate correction row | two corrections superseding one another | the export and the employee's own history read the effective row | TC-064 |
| 1 | A clocking correction with an empty free-text reason is stored, leaving an audit row that cannot be explained | `reason = ""`, `reason = "   "`, `reason = NULL` | the service refuses the blank reason; the CHECK refuses the audit insert | TC-065 |
| 2 | An HR-only read writes a row, or audits every page view | HR renders the clocking overview | **gap row 8** — no TC-NNN |
| 2 | The HR clocking overview omits an incomplete day | a day with a ClockIn and no ClockOut | **gap row 10** — no TC-NNN |

**Boundary values this group owns.** The reason field: empty string, whitespace only, NULL (TC-065). The supersession predecessor: same employee and date and kind, a different employee, a different kind, a row that does not exist, the row itself (TC-060, TC-061, TC-063). The clocking row's origin: an ordinary press with a key and no predecessor, a correction with no key and a predecessor (TC-060). The chain depth: one correction (TC-036) and two (TC-064).

### Test ideas — UI baseline, absent screens and the response-time measure

| Rank | The idea — the failure it hunts | Boundary value | Expected result | Where it lands |
|---|---|---|---|---|
| 1 | A clocking press with no authenticated session is served — the SSO boundary bypassed | an anonymous request to a portal route | the sign-in challenge; nothing rendered, nothing written | TC-055 |
| 2 | A control below AA contrast, without a visible focus indicator, under 40px, or unreachable by keyboard | 40px; the AA ratio; a keyboard-only pass of every flow | all four thresholds hold on every screen | TC-041 |
| 2 | A label in another language, or an actor addressed by a name other than the two declared | every screen label | English; Employee and HR Administrator only | TC-042 |
| 2 | A screen that must not exist — archive, delete, audit view, permission screen, category administration, employee edit form, self-service correction | every route and rendered control, both sessions | none exists, none reachable by URL | TC-045 |
| 2 | A client-side framework or client-side router in a page other than the clocking page's one script | every served page asset | one page-level script, nothing else | TC-046 |
| 2 | A screen rendered outside the mandatory design reference | the palette, layout and component geometry of the rendered pages | the palette, layout and component geometry match the design reference | **gap row 17** — no TC-NNN |
| 2 | The directory page load exceeds 3 s | browser request → page usable | under 3 s including the result render | TC-054 |

### Workload basis for the response-time ideas

The declared load basis is the declared population only: **200 employees across 3 offices (STK-004)**. No concurrent-user profile, throughput figure, percentile or resource-usage ceiling is declared, and none is set here — a figure any of these needs enters as `[RECOMMENDATION — requires CR]`.

| Threshold | Load variables the idea is measured against | Evidence source |
|---|---|---|
| NFR-001 page load — under 3 s | the whole span from the browser's request to the page displayed and usable, including the clocking page's page-level script; measured at the browser on the corporate network; the corporate population of 200 employees over 3 offices | human measurement (R010) — TC-043 |
| NFR-001 clocking operation — under 1 s | the span from the press of the Clock In / Clock Out button to the confirmation shown, with the network answering; the 200-employee population | human measurement (R010) — TC-044 |
| NFR-002 availability | the declared window Monday–Friday 07:00–19:00 Europe/Madrid, with fault tolerance inside the corporate network; 24/7 is not required | human observation inside the window — no Test Case |
| the monthly CSV export | no threshold of its own is declared; the export is read for its contract, not its duration | TC-020 to TC-032 |

**What the workload model does not cover.** The AC-005 retry path carries no response-time threshold: in that path the network is down and the confirmation is not shown until the network returns. The clocking press is measured while the network answers. The server response time is an engineering target that makes the 3-second span achievable and is not the measure. No availability percentage, recovery-time objective or recovery-point objective is declared; the CON-020 backup position is Infrastructure's.

### TC-047 to TC-055 — the nine boundaries the first execution could not see

Designed in Elaboration iteration 2 from the Coverage Gaps enumeration, for the three use cases the iteration proves. The verdicts are in Architecture Test Execution Findings: TC-048 and TC-050 are Pass — the Node script harness executes the page script; TC-047 is Partial — the 4xx refusal class is executed and no scenario drives a 401 session expiry (Issue #35); TC-049 is Blocked — no assertion drives the day after an incomplete day (Issue #28); TC-051 is Partial — the escaping is asserted as a pure function and no search carrying a metacharacter is driven over the wire (Issue #28); TC-052 is Partial — the comma is asserted and a quote and a reader round-trip are not (Issue #28); TC-053 is Blocked — no DST transition day is fed to the exporter (Issue #28); TC-054 is Not run — human measurement (R010); TC-055 is Partial — the refusal is asserted at the authoriser and the handler and not over the composed pipeline (Issue #15).

| TC | The failure it targets | Precondition | Input data | Expected outcome | Pass/fail criterion | Interface point | Automation / evidence |
|---|---|---|---|---|---|---|---|
| TC-047 | A press held in localStorage is refused when the session expires inside the retry window, and the employee never learns it was not recorded | Employee session for `a.gomez` with a short expiry; no clocking for 2026-06-22; `0001_baseline` applied | Press at 17:03:05 Madrid (15:03:05Z), key `K1`; the POST unanswered; the session expires at 120 s of the hold; the retry at 125 s carries the expired session | The retry is refused with the sign-in challenge; no `clocking_record` row exists for `K1`; the queue no longer holds the press and no confirmation is rendered | Pass: zero rows for `K1` and no confirmation shown. Fail: a confirmation for a press that was not stored, a row stored under a refused session, or a retry loop that survives the refusal | INT-001 `RecordPressAsync`; CLS-011 script; the stand-in OIDC issuer; TBL-001 | CI — clocking page script harness |
| TC-048 | A reload during the 5-minute hold loses the press, or resends it under a new idempotency key and stores a second clocking | As TC-001; the press is held and the network is down | Press at 17:03:05 Madrid, key `K1`; the page is reloaded at 60 s of the hold; the network returns at 90 s | The queue is read back from localStorage; the POST carries the original `K1` and the original `pressed_at_utc = 15:03:05Z`; exactly one row | Pass: one row for `K1`, no second key minted, the stored time is the press time. Fail: the press lost, or a second row under a fresh key | CLS-011 script; INT-001; TBL-001 `ux_clocking_idempotency_key` | CI — script harness |
| TC-049 | On the day after an incomplete day the page offers Clock Out for yesterday's open pair, so the employee cannot clock in | Fixture F2 seeded: one ClockIn on 2026-06-23, no ClockOut | The employee opens the clocking page on 2026-06-24 | `TodayStatusAsync` for 2026-06-24 reports not complete and the page offers Clock In; the 2026-06-23 pair stays open on 2026-06-23 | Pass: the 24 June page offers Clock In and no row dated 2026-06-24 exists. Fail: Clock Out offered for 23 June, or a 24 June row created | INT-001 `TodayStatusAsync`; CLS-002; TBL-001 | CI |
| TC-050 | A press refused because the day already holds a complete pair keeps retrying from the held queue until the window expires | Complete pair on 2026-06-22 (fixture F1); the clocking page holds a press | A press with fresh key `K3` made while the network is down; the network returns and the POST is refused as a completed day | The queue drops `K3` and no further retry is attempted; the refusal is shown to the employee | Pass: zero retries after the refusal and no row for `K3`. Fail: the harness retries `K3` to the 300 s limit | CLS-011 script; INT-001; TBL-001 `ux_clocking_root` | CI — script harness |
| TC-051 | A search criterion carrying LDAP filter metacharacters returns the whole directory or raises an LDAP error | Stand-in directory seeded with entries A, B and C; the gateway bound to it over TCP | Each of `*`, `(`, `)`, `\` and `)(uid=*` submitted as the name criterion | Each value is escaped and matched literally: the result is the literal-matching set or an empty list; no LDAP error; the stand-in log shows one escaped filter per search | Pass: every criterion returns the literal-matching set. Fail: the whole directory returned, or a directory error raised | INT-009 `ReadEmployeesAsync`; INT-005 `SearchAsync`; the stand-in directory | CI — integration project against the stand-in |
| TC-052 | A `FullName` carrying a comma or a quote misaligns the eight columns of the export | Base seed plus directory entries F8 and F9 whose `FullName` is `Gomez, Ana` and `O'Brien, Seamus`, each with a clocking in June 2026 | `ExportMonthAsync(2026, 6)` | Each row parses as exactly eight fields; the quoted field round-trips; `WorkerCategory` and every later column stay in place | Pass: a CSV reader returns eight fields per row and `FullName` equals the directory name. Fail: nine fields, a shifted column, or a value truncated at the comma | INT-003 `ExportMonthAsync`; CLS-016 `ToCsvLine` | CI — CSV export reader |
| TC-053 | On a DST transition day `HoursWorked` is computed from the displayed Madrid wall-clock instead of the recorded instants | Fixtures F10 and F11: a pair spanning 2026-03-29 01:30 CET (00:30Z) to 04:30 CEST (02:30Z), and one spanning 2026-10-25 01:30 CEST (23:30Z on 24 Oct) to 03:30 CET (02:30Z) | `ExportMonthAsync(2026, 3)` and `ExportMonthAsync(2026, 10)` | `HoursWorked = 2.00` for the spring day and `3.00` for the autumn day — the recorded spans; the autumn row is dated 2026-10-25 | Pass: the two cells read `2.00` and `3.00` and both dates are the Madrid date of the recorded instant. Fail: `3.00` and `2.00` — the wall-clock answers | INT-003; CLS-016; TBL-001 `calendar_date` | CI — CSV export reader |
| TC-054 | The directory page load exceeds NFR-001's threshold — TC-043 times the clocking page only | A deployed build on the corporate network; current Chrome and Edge on the workstation | Load the directory page and run a search whose result renders; repeat across the three offices | Full page load from the browser's request to the page displayed and usable is under 3 s | Pass: the measured span is under 3 s including the result render. Fail: 3 s or over — raised as a Change Request, never self-granted | The directory page through the corporate browser | **Human measurement** on the corporate network (R010) |
| TC-055 | A request reaches a portal route with no authenticated session and is served — the SSO boundary bypassed | Portal rendered against the stand-in OIDC issuer; one row seeded in TBL-001 | An unauthenticated GET on each portal route — clocking page, own history, directory, news, export, HR pages — and an unauthenticated POST to the clocking endpoint | Every request is answered with the OIDC sign-in challenge; nothing is rendered from the store and no row is written | Pass: every route challenges an anonymous caller. Fail: any route served, or any row written without a session | INT-011 `PortalEndpoint`; COMP-008 INT-007 `ResolveCallerAsync`; SS-01 | CI — the stand-in OIDC issuer |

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

### Coverage of the iteration's use cases

```plantuml
@startuml
title Portal — Test Case coverage of the three architecturally significant use cases and the mechanisms that decide them

skinparam componentStyle rectangle

package "Use cases under test this iteration — High volatility" as UCS {
  rectangle "UC-001 Clock In and Clock Out\nFR-001" as UC1
  rectangle "UC-007 Search Employee Directory\nFR-007" as UC7
  rectangle "UC-009 Export Monthly Clocking CSV\nFR-009" as UC9
}

package "Test Case groups" as TCS {
  rectangle "TC-001..TC-011, TC-047..TC-050, TC-060,\nTC-067, TC-068\nUC-001 — the press, the idempotency key,\nthe day rule, own history, no audit on the press path,\nthe held press across a session expiry and a reload,\nthe clocking row-shape CHECKs, the held press under\nanother employee's session, the client timestamp" as G1
  rectangle "TC-012..TC-019, TC-051\nUC-007 — the LDAP read over the wire,\nempty attributes, the category filter, read-only,\nthe filter metacharacter boundary" as G7
  rectangle "TC-020..TC-032, TC-052, TC-053,\nTC-056, TC-057, TC-064, TC-066\nUC-009 — the eight-column contract,\nthe Madrid month window, empty rather than zero,\na name carrying a comma, the DST transition day,\nthe report page's month guard and default month,\nthe correction chain two deep, an inverted corrected pair" as G9
  rectangle "TC-033..TC-040, TC-058, TC-059, TC-061,\nTC-062, TC-063, TC-065\nstore invariants, baseline CHECKs and keys,\ncorrection path, authorisation levels,\naudit subject attribution" as GM
  rectangle "TC-041..TC-046, TC-054, TC-055\naccessibility, language, one page script,\nabsent screens, the anonymous route,\nthe human-measured thresholds" as GN
}

package "The risk or threshold each group answers" as RSK {
  rectangle "R008 — a retried POST accepted twice\nAC-005, CON-001" as R8
  rectangle "R001 — empty AD attribute\nCON-006, CON-017" as R1
  rectangle "FR-009, CON-008, CON-009" as R9C
  rectangle "R013 — the audit row cannot name its subject\nCON-002, CON-003, NFR-003, NFR-005" as R13
  rectangle "R006 — the clocking script in Razor Pages\nNFR-001, NFR-008, NFR-009, CON-012" as R6
}

package "Evidence source" as EV {
  rectangle "Hosted CI against the CON-017 stand-ins\nand an ephemeral PostgreSQL 18" as E1
  rectangle "Human measurement on the corporate network — R010" as E2
}

UC1 --> G1
UC7 --> G7
UC9 --> G9
UC1 --> GM
UC7 --> GM
UC9 --> GM
G1 --> R8
G7 --> R1
G9 --> R9C
GM --> R13
GN --> R6
G1 --> E1
G7 --> E1
G9 --> E1
GM --> E1
GN --> E1 : TC-041, TC-042, TC-045, TC-046, TC-055
GN --> E2 : TC-043, TC-044, TC-054

note bottom of GM
  These verify the store invariants and the cross-cutting mechanisms at the boundary
  the Software Architecture Document names. They are not end-to-end verification of
  the product behaviour, which is Construction's.
end note
note bottom of EV
  Every verdict is in Architecture Test Execution Findings under Test Case Catalog,
  with the run and the ref it was read at. No result is recorded against a build that
  does not describe the ref read — the head-of-main condition is the Risk List's R011
  row. NFR-002 and NFR-007 carry no Test Case: both are observations on the corporate
  estate.
end note
@enduml
```

### Test ideas — the HR clocking oversight surface (UC-010)

UC-010 carries no end-to-end Test Case in this catalog; its ideas stand as gap rows under Coverage Gaps until the iteration that builds the overview takes them. Gap row 8 (the overview writes — a read that inserts a row or audits every page view) is carried in the store-invariants and audit block above and is not restated here.

| Rank | The idea — the failure it hunts | Boundary value | Expected result | Where it lands |
|---|---|---|---|---|
| 1 | The overview omits an incomplete day — a day carrying a ClockIn and no ClockOut does not appear, so HR never sees the incident the overview exists to surface | one employee-day with a ClockIn and no ClockOut (fixture F2) | the incomplete day is shown as incomplete for its date | **gap row 10** — no TC-NNN |
| 2 | A month reference that is not a calendar month reaches the month window and an unhandled server error is returned instead of the page's inline refusal | no year, year 0, month 13, month 0 | the page renders its inline refusal and calls neither interface operation | TC-056 |
| 2 | The report page's default month resolved from the UTC date instead of Europe/Madrid | 00:30 on 1 July Madrid = 22:30Z on 30 June | July 2026 preselected | TC-057 |

**Boundary values this group owns.** The overview's read set: a day with a complete pair, a day with a clock-in only, a day with no clocking. The month the overview and the report page open on at the Europe/Madrid month boundary — 00:30 on 1 July Madrid is 22:30Z on 30 June (TC-057).

### TC-056 to TC-057 — UC-009 A8 and UC-010 A6: the HR report page month reference

| TC | The failure it targets | Precondition | Input data | Expected outcome | Pass/fail criterion | Interface point | Automation / evidence |
|---|---|---|---|---|---|---|---|
| TC-056 | A month reference that is not a calendar month — the year absent or 0, the month 13 or 0 — reaches `ClockingDay.MonthWindow` and surfaces as an unhandled server error instead of the page's inline refusal | HR session on the stand-in OIDC issuer; `0001_baseline` applied; base seed F1..F6; an injected clock fixed at 09:00 on 2026-06-22 Madrid | On CLS-007 ClockingReportPage: (a) no `year` parameter, `month = 6`; (b) `year = 0, month = 6`; (c) `year = 2026, month = 13`; (d) `year = 2026, month = 0`. The same four on the export entry of CLS-002 ClockingView | Every request returns the rendered page with its inline refusal; neither INT-002 `MonthOverviewAsync` nor INT-003 `ExportMonthAsync` is called; nothing is read; no file is produced; no unhandled error | Pass: all four pairs return the rendered page with the inline refusal and neither interface operation is called. Fail: a 500, a stack trace, or a call that reaches `MonthWindow` for any of the four | CLS-007 ClockingReportPage; CLS-002 ClockingView; INT-002; INT-003 | CI — HR page driver against the stand-in issuer |
| TC-057 | The report page's default month resolved from the UTC date instead of the Europe/Madrid date — HR opening the report at 00:30 on 1 July Madrid (22:30Z on 30 June) gets June preselected, and the default export files June as fact | HR session on the stand-in OIDC issuer; base seed F1..F6; the injected clock reading 2026-06-30 22:30:00Z | GET the report page with no `year` and no `month` parameter, and read the month the page preselects and the arguments of the call it makes | The page preselects July 2026 and calls INT-002 `MonthOverviewAsync(2026, 7)`; the same at 23:59Z on 30 June (01:59 Madrid on 1 July) | Pass: the month preselected is July 2026 and the call carries (2026, 7). Fail: June 2026 — the UTC date — or a call carrying 2026-06 | CLS-007 ClockingReportPage; INT-002 `MonthOverviewAsync`; the injected clock | CI — HR page driver |

**TC-057 at the E-4 execution.** The page carries no default month: `IsMonthInRange()` refuses an absent or zero month reference inline, which is the UC-009 A8 and UC-010 A6 behaviour TC-056 asserts. TC-057's expected outcome presumes a default-month mechanism the declared authority forbids, so the case is recorded Fail on the design, not on the page — Issue #34 carries the restatement for the Test Designer.

#### TC-056 and TC-057 — the month reference the report page receives

```plantuml
@startuml
title TC-056 and TC-057 — the HR report page month reference: the page's own guard and what an absent month resolves to (UC-009 A8, UC-010 A6, CON-008)

participant "Driver — HR session\nHR page driver, stand-in OIDC issuer" as HR
participant "CLS-007 ClockingReportPage\nCLS-002 ClockingView" as PAGE
participant "INT-003 IClockingExport\nExportMonthAsync" as EXP

== TC-056 — a month reference that is not a calendar month ==
HR -> PAGE : GET the report with year absent; then year 0, month 6;\nthen month 13; then month 0
PAGE -> PAGE : IsMonthInRange() — the year in 1..9999 and the month in 1..12
PAGE --> HR : the page stays rendered with its inline refusal —\nnothing is read, no file is produced, never an unhandled error
note over PAGE
  Pass: every malformed pair returns the rendered page with its inline
  refusal and the exporter is never called.
  Fail: an unhandled 500, a file produced for a month nobody asked for.
end note

== TC-057 — the request carries no month at all ==
HR -> PAGE : GET the report with no year and no month —\nat 22:30Z on 30 June (00:30 on 1 July Madrid)
PAGE -> PAGE : the same guard refuses the pair inline —\nMonthRefused = true, nothing read
PAGE --> HR : the inline refusal, not a preselected month
note over PAGE
  The case, as designed, expected July 2026 preselected and
  MonthOverviewAsync(2026, 7) called. UC-009 A8 refuses an absent
  month instead, so the page carries no default month to get wrong.
  Issue 34 restates the case to the declared refusal.
end note
@enduml
```

### TC-058 to TC-065 — the baseline constraints and the correction chain

These six cases verify constraints that `deploy/sql/0001_baseline.sql` declares at the store and that no earlier Test Case fired: the two closed-list CHECKs, the three clocking row-shape CHECKs, the two foreign keys, the trigger's two correction branches, the correction reason, and the effective row of a two-deep supersession chain. Each seeds its own row; none reads the base seed. They are the Test Designer's half of Issues #17 and #19 — the Tester's assertion fires each against the ephemeral PostgreSQL 18.

| TC | The failure it targets | Precondition | Input data | Expected outcome | Pass/fail criterion | Interface point | Automation / evidence |
|---|---|---|---|---|---|---|---|
| TC-058 | A news item carrying a category outside the four declared values is stored — the closed list held only in the form HR happens to use | `0001_baseline` applied to the ephemeral PostgreSQL 18 | Insert a `news_item` with `news_category = 'Finance'`, and again with `''` | Both inserts are refused with 23514 (`ck_news_item_category`); the row count is unchanged | Pass: each insert fails and no row is stored. Fail: a row stored with a value outside General, HR, IT, Events | TBL-002 `ck_news_item_category` | CI — integration project against PostgreSQL 18 |
| TC-059 | A worker category outside the four declared values is accepted and stored | `0001_baseline` applied | Insert `worker_category_link` with `category = 'FullTime'`, and again with `''` | Both inserts are refused with 23514 (`ck_worker_category_link_category`); the row count is unchanged | Pass: each insert fails and no row is stored. Fail: a fifth value or a blank stored as a category | TBL-003 `ck_worker_category_link_category` | CI — integration project against PostgreSQL 18 |
| TC-060 | A clocking row whose shape the baseline forbids is stored: a kind other than ClockIn/ClockOut, a correction carrying an idempotency key, an ordinary press carrying none, a row naming itself as its own predecessor | `0001_baseline` applied; one effective ClockIn for `a.gomez` on 2026-06-22 | (a) `kind = 'Break'`; (b) `is_correction = true` with an `idempotency_key` present; (c) `is_correction = false` with `idempotency_key = NULL`; (d) `supersedes_clocking_id` set to the row's own `clocking_id` | Every insert is refused with 23514 — `ck_clocking_kind`, `ck_clocking_key_matches_origin`, `ck_clocking_no_self_supersede` respectively; no row is stored | Pass: all four inserts fail and the row count is unchanged. Fail: any of the four stored | TBL-001 `ck_clocking_kind`, `ck_clocking_key_matches_origin`, `ck_clocking_no_self_supersede` | CI — integration project against PostgreSQL 18 |
| TC-061 | A row whose reference names no existing row is stored — the supersession chain or the audit subject loses its target — or the referenced news item is deleted from under its audit rows | `0001_baseline` applied; one published news item and its `NewsPublished` audit row | (a) a clocking row with `supersedes_clocking_id = 999999`; (b) an `audit_record` with `event = 'NewsPublished'` and `subject_news_item_id = 999999`; (c) `DELETE` of the news item row the audit row names | (a) and (b) are refused with 23503 (`fk_clocking_supersedes`, `fk_audit_news_item`); (c) is refused by `ON DELETE RESTRICT`; the audit row and its subject both remain | Pass: all three statements fail and no orphan row is stored. Fail: an orphan reference stored, or the referenced news row deleted | TBL-001 `fk_clocking_supersedes`; TBL-004 `fk_audit_news_item` | CI — integration project against PostgreSQL 18 |
| TC-062 | A correction whose time falls on another Europe/Madrid calendar date is stored — the pair spans midnight through the correction path, CON-001 not held there | `0001_baseline` applied; `trg_clocking_record_guard` present | An HR correction row for `a.gomez` with `calendar_date = 2026-06-25`, `kind = 'ClockOut'`, `is_correction = true`, `pressed_at_utc = 2026-06-25 22:30:00Z` (00:30 Madrid on 26 June) — through INT-002 `CorrectAsync` and again as a direct insert | Both attempts are refused with 23514 by the trigger's date branch; no row is stored | Pass: the correction is refused and zero rows exist for it. Fail: a correction row whose `calendar_date` is not the Europe/Madrid date of its `pressed_at_utc` | TBL-001 `trg_clocking_record_guard`; INT-002 `CorrectAsync` | CI — integration project against PostgreSQL 18 |
| TC-063 | A correction superseding a row of another employee, another date or another kind is stored — the supersession chain attaches to a row it cannot correct | `0001_baseline` applied; an effective ClockIn and an effective ClockOut for `a.gomez` on 2026-06-25, and a ClockIn for `l.ruiz` on the same date | (a) a correction for `l.ruiz` on 2026-06-25 with `supersedes_clocking_id` = `a.gomez`'s ClockIn row; (b) a correction with `kind = 'ClockOut'` superseding `a.gomez`'s ClockIn row of the same date | Both inserts are refused with 23514 by the trigger's supersession branch; no row is stored | Pass: both refused and zero rows stored. Fail: a correction row superseding a row of another employee, date or kind | TBL-001 `trg_clocking_record_guard`; INT-002 `CorrectAsync` | CI — integration project against PostgreSQL 18 |
| TC-064 | A day corrected twice: the supersession chain resolves to the intermediate correction row, so the export and the employee's own history report a value HR already replaced | Base seed; `0001_baseline` applied; HR session on the stand-in OIDC issuer; seed applied by this case — `a.gomez` on 2026-06-25: ClockIn 06:02:50Z, ClockOut root 15:00:00Z | INT-002 `CorrectAsync` twice on 2026-06-25: (1) supersedes the root ClockOut with 17:03:05 Madrid (15:03:05Z), reason `employee forgot to clock out` → row F14; (2) supersedes F14 with 17:10:00 Madrid (15:10:00Z), reason `time was transcribed from the paper slip` → row F15. Then `ExportMonthAsync(2026, 6)` and `CurrentMonthHistoryAsync('a.gomez', 2026, 6)` | The export row reads `a.gomez, Ana Gómez, Full-time, 2026-06-25, 08:02, 17:10, 9.12, Y` — HoursWorked from the recorded 08:02:50 to 17:10:00; the history shows 17:10; neither 17:03 nor 17:00 appears in either surface | Pass: both surfaces show the effective row F15 and `Corrected = Y`; two `ClockingCorrected` audit rows exist, one per correction. Fail: the intermediate F14 (17:03, 9.00) or the superseded root (17:00) is read | TBL-001 effective-row derivation; INT-002; INT-003 `ExportMonthAsync`; INT-001 `CurrentMonthHistoryAsync`; INT-008 | CI — HR and employee drivers, CSV export reader |
| TC-065 | A clocking correction with an empty free-text reason is stored, leaving an audit row that cannot be explained | `0001_baseline` applied; an effective ClockIn for `a.gomez` on 2026-06-25; HR session | (a) INT-002 `CorrectAsync` on that row with `reason = ""` and again with `reason = "   "`; (b) a direct `audit_record` insert with `event = 'ClockingCorrected'`, `subject_ad_user_id` and `subject_calendar_date` populated, and `reason = NULL`, and again with `previous_value = NULL` | (a) the service refuses the blank reason; no clocking row and no audit row is written for the attempt; (b) each insert is refused with 23514 (`ck_audit_clocking_carries_value_and_reason`) | Pass: every attempt is refused and the store is unchanged — no correction row and no audit row for the refused attempts. Fail: a correction stored with a blank reason, or an audit row without its previous value | INT-002 `CorrectAsync`; TBL-004 `ck_audit_clocking_carries_value_and_reason` | CI — integration project against PostgreSQL 18 |

#### TC-058 to TC-064 — the constraint or guard that must fire for each

```plantuml
@startuml
title TC-058 to TC-064 — the baseline constraints and the guard that must fire for each: a constraint read as SQL text is not proven

start

partition "TC-058, TC-059, TC-060 — the closed-value CHECKs and the clocking row-shape CHECKs" {
  if (news_category outside General, HR, IT, Events\n  or category outside Full-time, Part-time, Contractor, Intern\n  or kind outside ClockIn, ClockOut\n  or a correction carrying a key or a press carrying none\n  or a row naming itself as its predecessor?) then (yes)
    :TC-058 ck_news_item_category (CON-021);
    :TC-059 ck_worker_category_link_category (CON-005);
    :TC-060 ck_clocking_kind, ck_clocking_key_matches_origin,\nck_clocking_no_self_supersede;
    :each insert is refused with 23514 and the row count is unchanged;
  else (no)
    :the insert is accepted — the CHECK never fired;
  endif
}

partition "TC-061 — the two foreign keys" {
  if (supersedes_clocking_id or subject_news_item_id\n  names no existing row, or a referenced news item is deleted?) then (yes)
    :TC-061 fk_clocking_supersedes, fk_audit_news_item —\n23503 on the insert, ON DELETE RESTRICT on the delete;
  else (no)
    :the orphan row is stored — the trail loses its subject;
  endif
}

partition "TC-062, TC-063 — trg_clocking_record_guard on the correction path" {
  if (the correction's pressed_at_utc is on another\nEurope/Madrid calendar date?) then (yes)
    :TC-062 — the trigger raises 23514 (CON-001);
  else (no)
    if (the superseded row belongs to another employee,\n  another date or another kind?) then (yes)
      :TC-063 — the trigger raises 23514 (CON-002);
    else (no)
      :the correction row is stored;
    endif
  endif
}

partition "TC-064 — the correction chain two deep" {
  :a second correction supersedes the first correction row;
  :the export and the employee's own history read\nthe effective row — the one no row supersedes;
  if (the intermediate correction row is read instead?) then (yes)
    :FAIL — the export reports a value HR already replaced;
  else (no)
    :PASS — Corrected = Y with the latest corrected times;
  endif
}

stop
@enduml
```

#### TC-064 — the correction chain two deep

```plantuml
@startuml
title TC-064 — the correction chain two deep: the export and the employee's own history read the effective row (CON-002, SS-12, FR-009)

participant "Driver — HR correction driver\nHR session on the stand-in OIDC issuer" as DRV
participant "INT-002 HRClocking\nCOMP-003" as HRC
database "TBL-001 clocking_record\nPostgreSQL 18" as DB
participant "INT-008 AuditTrail\nCOMP-009" as AUD
database "TBL-004 audit_record" as AUDB
participant "INT-003 ClockingExport\nCOMP-004" as EXP
participant "INT-001 Clocking\nCOMP-002" as CLK

== Seed — 2026-06-25 for a.gomez: ClockIn 06:02:50Z, ClockOut root 15:00:00Z ==
DRV -> HRC : CorrectAsync(a.gomez, 2026-06-25, ClockOut = 17:03,\nreason, supersedes = the root ClockOut)
HRC -> DB : insert F14 — is_correction = true, supersedes_clocking_id = the root
HRC -> AUD : AppendAsync(ClockingCorrected, actor, occurred_at, day, 17:00, reason)
AUD -> AUDB : one row, same transaction

== The second correction of the same day — the chain two deep ==
DRV -> HRC : CorrectAsync(a.gomez, 2026-06-25, ClockOut = 17:10,\nreason, supersedes = F14)
HRC -> DB : insert F15 — is_correction = true, supersedes_clocking_id = F14
note over DB
  ux_clocking_supersedes rejects a second correction naming the
  same predecessor (TC-034); ux_clocking_root keeps one effective
  row per kind per day (TC-033). The effective row is the one no
  row supersedes — F15.
end note

== The export reads the effective row ==
DRV -> EXP : ExportMonthAsync(2026, 6) as an HR session
EXP -> DB : read the effective clocking rows of the Madrid month window
DB --> EXP : F15 — ClockOut 15:10:00Z
EXP --> DRV : a.gomez, Ana Gómez, Full-time, 2026-06-25, 08:02, 17:10, 9.12, Y

== The employee's own current-month history ==
DRV -> CLK : CurrentMonthHistoryAsync(a.gomez, 2026, 6) as the employee session
CLK -> DB : read the effective rows of the month
CLK --> DRV : 17:10 — never the intermediate 17:03 and never the root 17:00

note over EXP
  Pass: the export and the history show the effective row. Fail: the
  intermediate correction (17:03, 9.00) or the superseded root (17:00).
end note
@enduml
```

### TC-066 to TC-068 — three Coverage Gaps rows converted into Test Cases

Each of these three cases converts a numbered row of the Coverage Gaps ledger: row 11 (rank 2), row 18 (rank 1) and row 19 (rank 1). All three hunt a failure on a use case this iteration proves — UC-001 and UC-009 — and none reads the base seed: each arranges its own datum. TC-066 is Blocked — the correction service it drives (INT-002) is not on the ref (Issue #15). TC-067 and TC-068 are Blocked — the script harness carries no scenario that signs a second employee in on the held press, nor one that submits a client clock away from the server's own (Issue #35).

| TC | The failure it targets | Precondition | Input data | Expected outcome | Pass/fail criterion | Interface point | Automation / evidence |
|---|---|---|---|---|---|---|---|
| TC-066 | **Gap row 11.** A correction whose clock-out precedes its clock-in is stored and exported, so `HoursWorked` carries a negative number — an export row asserting an employee worked less than no hours | An effective pair for `a.gomez` on 2026-06-25 — ClockIn 06:02:50Z (08:02:50 Madrid), ClockOut 15:03:05Z (17:03:05 Madrid); HR session on the stand-in OIDC issuer; `0001_baseline` applied | INT-002 `CorrectAsync` superseding the effective ClockOut with a ClockOut of `07:30` Madrid (05:30Z) on the same date, reason non-empty; then `ExportMonthAsync(2026, 6)` | The correction is refused — no clocking row and no `ClockingCorrected` audit row is appended, and the 2026-06-25 export row still reads `08:02, 17:03, 9.00, N`. If the implementation stores the pair instead, the `HoursWorked` cell is computed as a span of time and is never negative | Pass: the 2026-06-25 `HoursWorked` cell is never a negative number, and no correction row exists that inverts the pair. Fail: a negative `HoursWorked` on any export row | INT-002 `CorrectAsync`; INT-003 `ExportMonthAsync`; TBL-001; TBL-004 | CI — HR correction driver, CSV export reader |
| TC-067 | **Gap row 18.** A press held in localStorage outlives its owner's session on a shared workstation: the held POST is delivered under the next employee's session, so the clocking is stored against whoever signed in next | `a.gomez` presses at 17:03:05 Madrid (15:03:05Z) with key `K1` while the network is down and the press is held in localStorage; the `a.gomez` session then ends with the hold still open; no clocking for 2026-06-22 for either employee | `l.ruiz` signs in on the same browser inside the 5-minute window; the held POST carrying `K1` and 15:03:05Z is delivered under that session | No `clocking_record` row is attributed to `l.ruiz` for that date; the press is either refused or discarded with the session that made it, and the confirmation is not shown under `l.ruiz` | Pass: zero rows for `l.ruiz`. Fail: a row for `l.ruiz` carrying 15:03:05Z — a clocking the employee never made, exported to HR as fact | INT-001 `RecordPressAsync`; CLS-011 script; TBL-001 | CI — clocking page script harness, against the stand-in OIDC issuer |
| TC-068 | **Gap row 19.** The client timestamp the server accepts is taken as sent, so a workstation clock set wrong writes a time, or a whole calendar date, that the export reports as fact | No clocking for the client's own date; the server's clock reads the receipt time; `0001_baseline` applied; TBL-001 unique indexes in place | (a) a press whose client timestamp is 3 h ahead of the receipt; (b) a press whose client timestamp falls on the previous calendar day (23:59:30 Madrid = 21:59:30Z); (c) the same press submitted on a date that already holds a complete effective pair | (a) and (b) `pressed_at_utc` equals the client timestamp sent, never the receipt time, and `calendar_date` is the Europe/Madrid date of it; (c) refused — CON-001 holds one effective pair per employee per date however the pair was produced | Pass: the stored instant equals the sent instant and the date equals its Madrid date; (c) leaves the row count unchanged. Fail: a stored time equal to the receipt time, or (c) storing a second effective pair | INT-001 `RecordPressAsync`; TBL-001 `trg_clocking_record_guard` and `ux_clocking_root` | CI — clocking driver against PostgreSQL 18 |

#### TC-066, TC-067 and TC-068 — what each case reads and the answer it fails on

```plantuml
@startuml
title TC-066, TC-067 and TC-068 — the three Coverage Gaps rows converted into Test Cases

rectangle "TC-066 — gap row 11: a correction whose clock-out precedes its clock-in" as T66 {
  rectangle "precondition: an effective ClockIn 08:02:50 Madrid on 2026-06-25 for a.gomez;\nHR session on the stand-in OIDC issuer; 0001_baseline applied" as S66
  rectangle "input: INT-002 CorrectAsync superseding the effective pair with a\nClockOut of 07:30 Madrid on the same date and a non-empty reason" as A66
  rectangle "pass: the export of 2026-06-25 carries a non-negative HoursWorked in every\nreading — either the correction is refused with no row and no audit row,\nor the pair it stores computes to a span of time" as P66
  rectangle "fail: the cell carries a negative number — a payroll input row\nstating an employee worked less than no hours" as F66
}

rectangle "TC-067 — gap row 18: a held press delivered under the next employee's session" as T67 {
  rectangle "precondition: a.gomez presses at 17:03:05 Madrid with key K1 while the\nnetwork is down; the press is held in localStorage; the session ends" as S67
  rectangle "input: l.ruiz signs in on the same browser inside the 5-minute window\nand the held POST carrying K1 is delivered under that session" as A67
  rectangle "pass: zero clocking rows for l.ruiz — no clocking is attributed to an\nemployee who did not press the button" as P67
  rectangle "fail: a row for l.ruiz carrying 15:03:05Z — a clocking nobody made,\nexported to HR as a fact" as F67
}

rectangle "TC-068 — gap row 19: the client timestamp the server accepts as sent" as T68 {
  rectangle "precondition: no clocking for the client date; the server's own clock\nreads otherwise; TBL-001 unique indexes applied" as S68
  rectangle "input: (a) a press whose client timestamp is 3 h ahead of the receipt;\n(b) a press whose client timestamp falls on the previous calendar day;\n(c) that second press on a date that already holds a complete pair" as A68
  rectangle "pass: pressed_at_utc equals the client timestamp sent and calendar_date\nis the Europe/Madrid date of it — never the receipt time; (c) is refused\nby CON-001 with no second effective row" as P68
  rectangle "fail: the server substitutes its own clock, so the stored time or the\ndate is one the employee did not clock, or a second pair is stored" as F68
}

S66 --> A66
A66 --> P66
A66 --> F66
S67 --> A67
A67 --> P67
A67 --> F67
S68 --> A68
A68 --> P68
A68 --> F68

note bottom of T68
  No bound on client clock skew is declared: SS-08 states that the server accepts
  the timestamp the client sends. TC-068 asserts only what is declared — the stored
  time is the client's and the calendar date is the Madrid date of it. Refusing a
  press outside a skew bound would be a RECOMMENDATION requiring a Change Request,
  not a pass/fail criterion of this case.
end note
@enduml
```

### Verdicts — the catalog distribution

**Distribution over the 68 registered cases**, read at the Elaboration iteration 4 Architecture Test Execution — CI run 50773104620 on the merged iteration branch `iteration/E3` at a67c82ca (success). The per-case verdict, the assertion that decides it and the change request behind every Partial and Blocked case are stated in **Architecture Test Execution Findings** above. 24 + 1 + 17 + 23 + 3 = 68.

```plantuml
@startuml
title Portal — verdict distribution over the catalog: Elaboration E-4 execution at iteration/E3, run 50773104620

skinparam classAttributeIconSize 0

class "Build state read" as B {
  main head : run 50775995499 at 87bd5502 — success — store half only
  iteration/E3 : run 50773104620 at a67c82ca — success — the merged composed ref
  candidate : feature/E3-R014-composition-root, run 50770928471 at 4d963235 — success
}

class "Pass — 24" as PASS {
  cases : TC-001, TC-003, TC-004, TC-005, TC-012, TC-014, TC-015, TC-016,
  TC-017, TC-018, TC-020, TC-021, TC-022, TC-023, TC-024, TC-025, TC-027,
  TC-029, TC-030, TC-032, TC-033, TC-048, TC-050, TC-056
  ref : run 50773104620 at a67c82ca
}

class "Fail — 1" as FAIL {
  cases : TC-057
  actual : the report page refuses an absent month inline and
  carries no default month — UC-009 A8
  defect : Issue 34
}

class "Partial — 17" as PART {
  cases : TC-002, TC-006, TC-007, TC-008, TC-009, TC-010, TC-013, TC-019,
  TC-026, TC-028, TC-037, TC-038, TC-046, TC-047, TC-051, TC-052, TC-055
  why : a sub-assertion executed and passed; the remainder is blocked or
  was never asserted — a Partial never counts as a Pass
}

class "Blocked — 23" as BLOCK {
  cases : TC-011, TC-031, TC-034, TC-035, TC-036, TC-039, TC-040, TC-041,
  TC-042, TC-045, TC-049, TC-053, TC-058 to TC-065, TC-066, TC-067, TC-068
  cause 1 — no correction service or audit writer on the ref : Issue 15
  cause 2 — constraint present, never fired : Issues 17, 19
  cause 3 — designed boundary with no assertion at all : Issue 28
  cause 4 — AC-005 client boundaries the harness does not drive : Issue 35
}

class "Not run — 3" as NRUN {
  cases : TC-043, TC-044, TC-054
  source : human measurement on the corporate network — Risk List R010
}

PASS --> B
FAIL --> B
PART --> B
BLOCK --> B
NRUN --> B

note bottom of B
  24 + 1 + 17 + 23 + 3 = 68 of the 68 registered cases. Every verdict names
  the run and the ref it was read at. No verdict is recorded against a build
  that does not describe the ref read.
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

### Fixture rows for the Elaboration iteration 4 Test Cases

Three rows the three new cases read. None is seeded into the shared base: each is applied by the case that names it, on a date the base seed does not touch, so no earlier case's expectation moves.

| Fixture row | What it puts in the store or the session | Which cases read it |
|---|---|---|
| F17 | **not seeded** — applied inside TC-066: an effective pair for `a.gomez` on 2026-06-25 — ClockIn 06:02:50Z (08:02:50 Madrid), ClockOut 15:03:05Z (17:03:05 Madrid), `is_correction = false`, each with its idempotency key | TC-066 |
| F18 | **not seeded** — applied inside TC-067: a press by `a.gomez` at 15:03:05Z on 2026-06-22 with key `K1`, held in the browser's localStorage, followed by the end of that session and the sign-in of `l.ruiz` on the same browser | TC-067 |
| F19 | **not seeded** — applied inside TC-068: a client clock reading 3 h ahead of the server's own clock, and a second reading set to the previous calendar day (23:59:30 Madrid = 21:59:30Z), with the server's clock and the injected clock reading the receipt time | TC-068 |

**Expected rows these cases read.** TC-066: the 2026-06-25 export row must read `a.gomez, Ana Gómez, Full-time, 2026-06-25, 08:02, 17:03, 9.00, N` — the inverted correction refused, the pair as it stood. TC-067: no row exists for `l.ruiz` on 2026-06-22. TC-068: `pressed_at_utc` equals the instant the client sent and `calendar_date` equals its Europe/Madrid date — for the 23:59:30 Madrid press that is the earlier date, not the server's date.

**Test data rule these rows depend on.** No skew bound is invented: TC-068 does not require the server to refuse a wrong client clock, because SS-08 states that the server accepts the timestamp the client sends and no constraint bounds it. The case asserts the recorded instant equals the sent instant. A bound would be a `[RECOMMENDATION — requires CR]`, not a fixture value.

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
| TC-066 | UC-011, UC-009, FR-009, CON-002, INT-002 | Tests | — |
| TC-067 | UC-001, FR-001, AC-005, NFR-004, CON-002 | Tests | — |
| TC-068 | UC-001, UC-009, FR-009, CON-008, AC-005 | Tests | — |
