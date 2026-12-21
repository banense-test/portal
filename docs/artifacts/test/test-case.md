## Document Control
- Phase: Construction
- Status: Draft — Construction iteration 2; verdicts of record: Construction C-1 read at CI run 50816295162 on `iteration/C1` at e546217c (25 Pass, 0 Fail, 19 Partial, 23 Blocked, 3 Not run); the Construction C-2 execution adds 23 Blocked verdicts for the news family (Issue #45) and no new Fail; 10 cases remain designed and not executed
- Milestone Target: Initial Operational Capability (IOC)
## Test Scope
**What this catalog holds.** One hundred and three Test Cases, TC-001..TC-103, each with a precondition, input data, an expected outcome, a pass/fail criterion, the interface point the outcome is observed at and its automation or evidence source. TC-047..TC-055 were designed in Elaboration iteration 2. TC-056..TC-065 in Elaboration iteration 3. TC-066..TC-068 in Elaboration iteration 4. TC-069..TC-094 were designed in Construction iteration 1. **TC-095..TC-103 are designed in Construction iteration 2**, which selects the news family — UC-002, UC-003, UC-004, UC-005, UC-006 — as its increment: they convert the nine Coverage Gaps rows 22 to 30 that the Construction C-1 test execution exposed, each hunting one failure no registered case reaches.

**The verdicts of record.** The per-case verdicts of Construction iteration 1 stand in **Test Execution Findings — Construction iteration 1** — read at CI run 50816295162 on `iteration/C1` at e546217c: twenty-five Pass, none Fail, nineteen Partial, twenty-three Blocked, three Not run. The Construction iteration 2 execution read no `iteration/C2` build — the branch carries no commit and no CI run — and found no news component, page or test on any ref: the twenty-three news-family cases TC-071..TC-073, TC-077..TC-079, TC-082..TC-089 and TC-095..TC-103 are **Blocked** (Issue #45) and no new Fail is recorded. Ten cases remain **Designed, not executed**: TC-074..TC-076, TC-080, TC-081, TC-090..TC-093 for the three use cases Construction C-3 builds, and TC-094 for the human round. 25 + 19 + 46 + 3 + 10 = 103. The Elaboration verdicts read at CI run 50773104620 on `iteration/E3` at a67c82ca stand as the Elaboration record in **Architecture Test Execution Findings** and decide no case this iteration.

**The use cases this iteration selects.** Construction C-2 delivers UC-002 Read Internal News (FR-002), UC-003 Publish News Item (FR-003), UC-004 Edit Published News Item (FR-004), UC-005 Unpublish News Item (FR-005) and UC-006 Feature News Item (FR-006) as declared behaviour — the featured-at-most-one invariant (CON-003) verified wherever the change comes from, and the audit row written for each publish, edit and unpublish (NFR-003). The cases of those five use cases are this iteration's regression set; the mechanism cases TC-035, TC-040, TC-058 and TC-072 re-run with them.

**The mandatory Test Case.** TC-001 — a clocking press held in localStorage and retried for up to 5 minutes, stored with the client timestamp — with TC-002, TC-003, TC-047, TC-048 and TC-050 carrying the retry window, the duplicate key, the session expiry inside the hold and the terminal refusal; TC-069 extends the same path to the claim-absent session. That set is the Development Case's mandatory Test Case for AC-005 and re-runs as the C-1 regression set.

**How a case is designed.** A case counts as designed only when the assertion that decides its verdict exists (Development Case § Artifacts and Templates): every case below names that assertion. Scripts and suites are code under `tests/` and are materialized there by the Tester and the Integrator; this artifact carries the design and the assertion each case needs, and the suite structure it belongs to.

**Out of this catalog.** Human measurement on the corporate network (TC-043, TC-044, TC-054, TC-094) is the acceptance evidence source and names its human round (R010); no CI suite claims it. Validation of the real Keycloak and Active Directory is Infrastructure's with HR and is not a Test Case of this effort; every case runs against the CON-017 stand-ins.

**Declared requirements that carry no Test Case here.** NFR-002 (availability Mon–Fri 07:00–19:00) and NFR-007 (internal-network-only reachability) are observations on the corporate estate, not CI-testable behaviour; the table under Coverage Gaps names what decides each. No Test Case in this catalog claims either.

**Two evidence sources, kept apart.**

| Evidence source | Cases | What it can close |
|---|---|---|
| Hosted CI of the SCM provider, against the CON-017 stand-ins and an ephemeral PostgreSQL 18 (CON-015, CON-013) | TC-001..TC-042, TC-045..TC-053, TC-055..TC-093, TC-095..TC-103 | the portal's own behaviour — capture and de-duplication, the LDAP read, the CSV contract, the store invariants and baseline constraints, the correction path, authorisation, audit rows, the UI baseline, the report page's month reference, the held press and its boundaries, the accepted client timestamp, the news family and the category write |
| Human measurement on the corporate network (R010) | TC-043, TC-044, TC-054, TC-094 | NFR-001's two thresholds as the employee experiences them — the clocking page, the press, the directory page and the news view; a deviation is a Change Request, never self-granted |

A case whose outcome needs a build run cites the Risk List's R011 row for the condition that the run must describe the then-head of `main`; this catalog restates neither the observation nor a run id. Each Tests edge this catalog registers is written in its own `## Traceability` row.

**[OMITTED: Test Plan — trigger not fired (Development Case § Optional Artifact Triggers: no formal delivery, regulatory audit or contractual test reporting). The Iteration Plan defines this iteration's testing scope; the Test Evaluation Summary carries the mission and its verdict.]**

### Coverage Gaps

**What this enumeration is.** The ranked test ideas derived from the declared boundary — every use case scenario (main, alternative, exception), the twelve supplementary mechanisms SS-01..SS-12, the nine NFRs, the twenty-one constraints and the five acceptance criteria — scored by probability of failure times impact on stakeholder value. An idea that a registered TC-NNN already hunts is recorded in the `Ideas` block of the Test Case group that carries the case, with its boundary values and expected results. An idea whose rank is 1 or 2 and that no TC-NNN hunts stands below as a gap for the Test Designer to turn into a TC-NNN. A gap is a finding, not a waiver.

**Ranking scale.** Rank 1 — the failure silently corrupts a record the export, the audit trail or the directory reports as fact, or lets a declared invariant break where no one sees it. Rank 2 — the failure breaks a declared invariant or refuses a path a stakeholder relies on, visibly. Rank 3 — a visible deviation the employee or HR notices on screen. Rank 4 — cosmetic. Rank 3 and rank 4 ideas stand in the `Ideas` blocks and are not listed as gaps.

**Gaps converted into Test Cases in Elaboration iteration 2 — TC-047..TC-055.**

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

**Gaps converted into Test Cases in Elaboration iteration 3 — TC-056..TC-065.**

| Idea | Now covered by | Targets |
|---|---|---|
| a day corrected twice: the supersession chain resolves to an intermediate row | TC-064 | UC-011, UC-009, FR-009, CON-002, SS-12 |
| a worker category outside the four closed values is accepted and stored | TC-059 | UC-008, CON-005 |
| a clocking correction with an empty free-text reason is stored | TC-065 | UC-011, CON-002, NFR-003 |
| a correction whose time falls on another calendar date is stored | TC-062 | UC-011, CON-001 |
| a published news item carrying a category value outside the four is stored | TC-058 | UC-003, CON-021 |
| a malformed month reference on the HR report page reaches the month window | TC-056 | UC-009, FR-010 |
| a default month resolved from a clock on the HR report page | TC-057 | UC-009, CON-008, FR-009 — restated on Issue #34 to the UC-009 A8 refusal |
| a clocking row whose shape the baseline forbids — kind, key origin, self-supersession | TC-060 | CON-001, CON-002, TBL-001 |
| a reference naming no existing row, or a referenced news item deleted | TC-061 | CON-002, NFR-003, TBL-001, TBL-004 |
| a correction superseding a row of another employee, date or kind | TC-063 | CON-002, TBL-001 |

**Gaps converted into Test Cases in Elaboration iteration 4 — TC-066..TC-068.**

| Idea | Now covered by | Targets |
|---|---|---|
| row 11 — a correction whose clock-out precedes its clock-in is exported as a negative HoursWorked | TC-066 | UC-011, UC-009, FR-009 |
| row 18 — a press held in localStorage on a shared workstation is delivered under the next employee's session | TC-067 | UC-001, FR-001, AC-005, NFR-004, CON-002 |
| row 19 — the client timestamp the server accepts is taken as sent, so a workstation clock set wrong writes a time or a calendar date the export reports as fact | TC-068 | UC-001, UC-009, FR-009, CON-008, AC-005 |

**Gaps converted into Test Cases in Construction iteration 1 — TC-069..TC-081.** All thirteen open rows of the Elaboration enumeration converted. Each keeps its number. Rows 20 and 21 are the UC-001 path's two unasserted failures; the other eleven are the failures of the eight use cases whose screens Construction C-2 and C-3 build.

| Idea | Now covered by | Targets |
|---|---|---|
| row 20 — an authenticated session carrying no AD account claim presses Clock In: the endpoint answers an unhandled server error, the page script reads the 5xx as transient and retries to the 300-second window | TC-069 | UC-001, FR-001, NFR-004, NFR-005, AC-005, SS-01 |
| row 21 — the employee's own current-month history is resolved from the UTC month instead of the Europe/Madrid month | TC-070 | UC-001, FR-001, CON-008 |
| row 2 — an unpublished news item stays reachable by a direct identifier or URL | TC-071 | UC-002, FR-005, CON-004 |
| row 3 — two HR sessions each feature a different item at the same moment | TC-072 | UC-006, FR-006, CON-003 |
| row 4 — unpublishing the featured item leaves the flag on, or promotes another item | TC-073 | UC-005, FR-005, CON-003, CON-004 |
| row 6 — clearing a worker's category leaves the link row, drops the person, or writes no audit row | TC-074 | UC-008, CON-005, CON-007, NFR-003 |
| row 8 — the HR clocking overview writes — a read that inserts a row, or audits every page view | TC-075 | UC-010, FR-010 |
| row 10 — the HR clocking overview omits an incomplete day | TC-076 | UC-010, FR-010, FR-009 |
| row 13 — an edit writes no audit row of its own, or an unpublished item is edited back into view | TC-077 | UC-004, NFR-003, CON-004 |
| row 14 — an item is featured by a rule of the portal's own | TC-078 | UC-006, CON-003 |
| row 15 — the news view shows a cached list while the corporate network is down | TC-079 | UC-002, AC-005 |
| row 16 — a category assignment or a clear writes to Active Directory | TC-080 | UC-008, CON-006, CON-007 |
| row 17 — a screen is rendered outside the mandatory design reference | TC-081 | CON-019, NFR-008 |

**Gaps converted into Test Cases in Construction iteration 2 — TC-095..TC-103.** The nine rows the Construction C-1 test execution exposed, each read off the news family the Use-Case Model now specifies — an alternative flow, an exception path or a declared rule that no TC-NNN hunted. Each keeps its number. They land with Construction C-2; the assertion each names is written in the iteration that lands the screen.

| Idea | Now covered by | Targets |
|---|---|---|
| row 22 — a news change commits while its audit row does not: the item is published and the trail misses it, or an audit row attests an edit that rolled back | TC-095 | UC-003, UC-004, NFR-003, INT-004, INT-008 |
| row 23 — the audit row's actor is taken from the request instead of the session, so HR attributes a change to another employee | TC-096 | UC-004, NFR-003, NFR-005, INT-004, INT-008 |
| row 24 — a featured publish is refused by validation and the previously featured item is left un-featured: a refusal changes the banner | TC-097 | UC-006, CON-003, INT-004 |
| row 25 — an unpublish is requested for an item that does not exist, and the store is written or a second audit row is appended | TC-098 | UC-005, CON-004, INT-004 |
| row 26 — a featured flag set on an edit that fails the category validation leaves the flag set, or un-features the previous item | TC-099 | UC-006, CON-003, CON-021, INT-004 |
| row 27 — the news view renders the featured item twice, or a category filter hides the banner, or the banner shows an item the active filter excludes | TC-100 | UC-002, FR-002, CON-003, CLS-003 |
| row 28 — an unpublish or a refused edit leaves an audit row of its own, so the trail counts changes nobody made | TC-101 | UC-004, UC-005, NFR-003, CON-004, TBL-004 |
| row 29 — a news write is reachable from an employee session, or an expired session's unpublish completes | TC-102 | UC-005, NFR-005, NFR-004, INT-007 |
| row 30 — the trail of a news item is incomplete: a publish, an edit and an unpublish by different HR users do not each carry their own author, timestamp and subject | TC-103 | UC-003, UC-004, NFR-003, TBL-004 |

**The rows still open: none.** Every row of the enumeration is converted; no idea was dropped and every converted row keeps its number. A new row enters this ledger only when a later execution exposes a failure no TC-NNN hunts.

**Why rows 20 and 21 existed, and what closed them.** Both were exposed by the E-4 execution evidence on the two halves of the UC-001 path it proves — the clocking POST endpoint and the employee's own history read — and no earlier idea hunted either. Row 20 is the second half of SS-01: TC-055 hunts an unauthenticated caller and TC-038 and TC-039 hunt an employee session on the HR-only operations, and neither reaches an authenticated session carrying no AD account claim. Its consequence is one step worse than a wrong status code — the 5xx answer is the class the page script retries to the 300-second window (TC-050), so the employee is sent to HR for a loss the product caused. Row 21 is CON-008 on the employee's own surface: TC-008 hunts the UTC-derived calendar date of a stored clocking, TC-028 the export's month window; the HR report page carries no default month at all (TC-057, restated), so it has no month for a clock to resolve. Both rows are now TC-069 and TC-070, and the assertion TC-069 names — `AnswerAsync` translating `UnauthenticatedCallerException` to 401 with the session-ended message and writing no row — exists on the integration line (Implementation Model#F10, PR #36).

**Why rows 22 to 30 existed, and what exposed them.** The Construction C-1 test execution read the news family's designed cases (TC-071..TC-089) against the assertions the Tester could write, and nine failures no case hunted remained: the transaction that binds a news change to its audit row (SS-03's one-transaction rule) and the actor the audit row must name; the invariant of CON-003 on the refusal paths — a failed validation, an edit carrying a fifth category, a featured flag on a refused edit; the banner's behaviour under an active category filter; the second unpublish and the unknown-item unpublish; the audit row a refusal must not write; the employee session and the ended session on a news write; and the trail of one item across two HR authors. Each is a declared rule of UC-002..UC-006 or of NFR-003 that no registered case hunted, so each is now a TC-NNN. TC-040, TC-058, TC-072 and TC-077 hunt neighbouring failures — the audit subject on an ordinary event, the closed-list CHECK, the concurrent featuring race and the ordinary edit's own audit row — and none of them reaches these nine.

**Why the news family was designed now rather than in C-1.** Construction C-2 selects UC-002..UC-006 (Iteration Plan); an idea with no TC-NNN is a finding whichever iteration builds the screen, and the Use-Case Model specifies every one of these nine flows. The case for each is drawn from the main flow, the alternatives and the exception paths the Use-Case Model states, so the Tester has an assertion to write in the iteration that lands the screen — and no screen is designed that the declared exclusions forbid.

```plantuml
@startuml
title Portal — coverage matrix: the declared boundary against the Test Cases now registered (103 cases, no gap row open)

skinparam classAttributeIconSize 0

class "UC-001 Clock In and Clock Out — FR-001" as UC1 {
  registered : TC-001 to TC-011, TC-033, TC-047 to TC-050, TC-060, TC-067, TC-068, TC-069, TC-070
  verdict : executed — regressed this iteration
  gap rows open : none
}

class "UC-007 Search Employee Directory — FR-007" as UC7 {
  registered : TC-012 to TC-019, TC-051, TC-054
  verdict : executed — regressed this iteration
  gap rows open : none
}

class "UC-009 Export Monthly Clocking CSV — FR-009" as UC9 {
  registered : TC-020 to TC-032, TC-052, TC-053, TC-056, TC-057, TC-064, TC-066
  verdict : executed — regressed this iteration
  gap rows open : none
}

class "UC-002 Read Internal News — FR-002" as UC2 {
  registered : TC-071, TC-079, TC-082, TC-083, TC-094, TC-100
  verdict : cases registered — Blocked at the Construction iteration 2 execution (Issue #45)
  gap rows open : none
}

class "UC-003 Publish News Item — FR-003" as UC3 {
  registered : TC-040, TC-058, TC-084, TC-085, TC-095, TC-101, TC-102
  verdict : cases registered — Blocked at the Construction iteration 2 execution (Issue #45)
  gap rows open : none
}

class "UC-004 Edit Published News Item — FR-004" as UC4 {
  registered : TC-040, TC-077, TC-086, TC-087, TC-095, TC-096, TC-101, TC-103
  verdict : cases registered — Blocked at the Construction iteration 2 execution (Issue #45)
  gap rows open : none
}

class "UC-005 Unpublish News Item — FR-005" as UC5 {
  registered : TC-035, TC-040, TC-071, TC-073, TC-088, TC-097, TC-098, TC-101
  verdict : cases registered — Blocked at the Construction iteration 2 execution (Issue #45)
  gap rows open : none
}

class "UC-006 Feature News Item — FR-006" as UC6 {
  registered : TC-035, TC-072, TC-078, TC-089, TC-097, TC-099
  verdict : cases registered — Blocked at the Construction iteration 2 execution (Issue #45)
  gap rows open : none
}

class "UC-008 Assign Worker Category — FR-008" as UC8 {
  registered : TC-040, TC-059, TC-074, TC-080, TC-090
  verdict : cases designed — the screens land with Construction C-3
  gap rows open : none
}

class "UC-010 View All Employees' Clockings — FR-010" as UC10 {
  registered : TC-056, TC-075, TC-076, TC-091
  verdict : cases designed — the screens land with Construction C-3
  gap rows open : none
}

class "UC-011 Correct or Insert Clockings — FR-011" as UC11 {
  registered : TC-036, TC-062 to TC-066, TC-092, TC-093
  verdict : cases designed — the screens land with Construction C-3
  gap rows open : none
}

class "NFR-001 response time" as NFR1 {
  registered : TC-043, TC-044 the clocking page and the press; TC-054 the directory page; TC-094 the news view
  verdict : human-measured
  gap rows open : none
}

class "NFR-003 mandatory audit traceability" as NFR3 {
  registered : TC-040 the audit subject; TC-084, TC-086, TC-088 the three events; TC-095 the one transaction; TC-096, TC-101, TC-103 the attribution and the count
  verdict : cases registered — Blocked at the Construction iteration 2 execution (Issue #45)
  gap rows open : none
}

class "NFR-004 corporate SSO" as NFR4 {
  registered : TC-055, TC-047, TC-067, TC-069, TC-102
  verdict : covered at the anonymous, the claim-absent and the ended-session boundary
  gap rows open : none
}

class "CON-008 Europe/Madrid clocking timezone" as CON8 {
  registered : TC-008, TC-021, TC-028, TC-053, TC-057, TC-070
  verdict : covered
  gap rows open : none
}

class "AC-005 clocking held across a network outage" as AC5 {
  registered : TC-001, TC-002, TC-003, TC-047 to TC-050, TC-067, TC-068, TC-069
  verdict : server half and page script execute; the three client boundaries await Issue #35
  gap rows open : none
}

class "CON-019 design reference conformance" as CON19 {
  registered : TC-041 accessibility thresholds; TC-081 the design reference itself
  verdict : designed
  gap rows open : none
}

class "CON-021 news category closed list" as CON21 {
  registered : TC-058 the store CHECK; TC-082 and TC-083 the filter values; TC-087 the edit refusal; TC-099 the refused featured edit
  verdict : covered at the store and at the screen
  gap rows open : none
}

class "Coverage Gaps — the ranked ledger" as GAPS {
  rows open : none — every rank 1 and rank 2 idea carries a TC-NNN
  converted in Construction iteration 2 : 9 rows became TC-095 to TC-103
  converted in Construction iteration 1 : 13 rows became TC-069 to TC-081
  converted in Elaboration iteration 4 : 3 rows became TC-066 to TC-068
  converted in Elaboration iteration 3 : 7 rows plus 3 constraint cases became TC-056 to TC-065
  converted in Elaboration iteration 2 : 9 ideas became TC-047 to TC-055
}

UC1 ..> GAPS
UC7 ..> GAPS
UC9 ..> GAPS
UC2 ..> GAPS
UC3 ..> GAPS
UC4 ..> GAPS
UC5 ..> GAPS
UC6 ..> GAPS
UC8 ..> GAPS
UC10 ..> GAPS
UC11 ..> GAPS
NFR1 ..> GAPS
NFR3 ..> GAPS
NFR4 ..> GAPS
CON8 ..> GAPS
AC5 ..> GAPS
CON19 ..> GAPS
CON21 ..> GAPS

note bottom of GAPS
  All eleven use cases carry Test Cases. Three (UC-001, UC-007, UC-009) carry
  executed verdicts and are regressed this iteration. Five (UC-002 to UC-006)
  are Construction C-2's and carry registered cases, read Blocked at that
  iteration's execution. Three (UC-008, UC-010, UC-011) are C-3's. A gap is one
  numbered row: the failure, the UC-NNN or NFR-NNN it targets, its rank.
  Row numbers are stable.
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
| AC-001, AC-002, AC-003, AC-004 | conditions on people using the live portal on the corporate network (200 employees, 3 offices) | human measurement bound to Transition T-1 as queue time (R010); AC-005's mechanism is covered by TC-001 to TC-003, TC-047, TC-048, TC-050, TC-067 to TC-069 |
| SS-10 no data migration | a project-level constraint with no runtime path | inspection of the record; the store starts empty |
| SS-11 internal-network-only | the portal's reachability outside the corporate network | inspection of the record; no Test Case proves reachability, as the Test Evaluation Summary records |

**Test ideas for the eight use cases Construction C-2 and C-3 build.** UC-002, UC-003, UC-004, UC-005, UC-006, UC-008, UC-010 and UC-011 carry a designed end-to-end case each (TC-082..TC-093) plus the gap-converted cases TC-071..TC-081 and TC-095..TC-103. Their rank 3 and rank 4 ideas are enumerated when the iteration that builds the screen runs its own test design, from the Use-Case Model's alternatives and exception paths, and are held here in no other form.

### Test automation architecture

```plantuml
@startuml
title Portal — test automation architecture: drivers, the system under test, the stand-ins and the CI boundary

skinparam componentStyle rectangle

package "Test automation — tests/ area of the Implementation View" {
  component "Test Cases TC-001..TC-103\none automated assertion per case" as CASES
  component "Driver — clocking press driver\nPOSTs client timestamp + idempotency key" as DRV_CLK
  component "Driver — clocking page script harness\nlocalStorage queue + retry timer, 5-minute window" as DRV_JS
  component "Driver — HR page driver\nCLS-002 and CLS-007 month reference and default month" as DRV_PAGE
  component "Driver — HR correction driver\nINT-002 CorrectAsync and InsertAsync" as DRV_HRC
  component "Driver — CSV export reader\nparses the header and the eight fields" as DRV_CSV
  component "Driver — audit reader\nreads TBL-004 directly from the store" as DRV_AUD
  component "Driver — news driver\nINT-004 publish, edit, unpublish, feature" as DRV_NEWS
  component "Driver — category driver\nINT-006 AssignAsync and ClearAsync" as DRV_CAT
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
  component "COMP-005 News — INT-004" as SUT_NEWS
  component "COMP-006 Directory Search — INT-005" as SUT_DIR
  component "COMP-007 Worker Category — INT-006" as SUT_CAT
  component "COMP-008 Authorisation — INT-007" as SUT_AUTH
  component "COMP-009 Audit Trail — INT-008" as SUT_AUDIT
  component "COMP-010 AD Directory Gateway — INT-009" as SUT_LDAP
  component "COMP-011 Portal Data Store — PostgreSQL 18" as SUT_DB
}

CASES --> DRV_CLK
CASES --> DRV_JS
CASES --> DRV_PAGE
CASES --> DRV_HRC
CASES --> DRV_CSV
CASES --> DRV_AUD
CASES --> DRV_NEWS
CASES --> DRV_CAT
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
DRV_NEWS --> SUT_NEWS
DRV_CAT --> SUT_CAT
HAR_MIG --> SUT_DB : migration applied, constraints fire
HAR_CHK --> SUT_DB : the CHECKs, the keys and the trigger fire
HAR_LDAP --> SUT_LDAP : LDAP bind and search over the wire
HAR_OIDC --> SUT_AUTH : OIDC sign-in and the HR group claim
SUT_DIR --> SUT_LDAP
SUT_EXP --> SUT_LDAP : resolves FullName
SUT_EXP --> SUT_DB
SUT_HR --> SUT_DB
SUT_HR --> SUT_AUDIT
SUT_NEWS --> SUT_DB
SUT_NEWS --> SUT_AUDIT
SUT_CAT --> SUT_DB
SUT_CAT --> SUT_AUDIT
SUT_AUDIT --> SUT_DB

note bottom of HAR_LDAP
  A directory the gateway binds to — not an object that implements
  IADDirectoryRead in process: an impersonating stand-in exercises
  nothing (R001). Its write counter answers TC-080 and TC-090.
end note
note bottom of SUT_DB
  Ephemeral PostgreSQL 18 with 0001_baseline applied. The unique
  indexes, CHECKs and triggers fire rather than being read as SQL
  text (R008, CON-013).
end note
note bottom of HAR_OIDC
  Placeholder issuer, client id and secret from configuration —
  never the real Keycloak (CON-017). A second claim set without the
  HR group is the employee session TC-038 and TC-039 use, a
  claim-absent session is TC-069, and a short-expiry session is what
  TC-047, TC-067 and TC-102 need.
end note
note bottom of DRV_NEWS
  The news driver answers TC-095, TC-096, TC-097, TC-098, TC-099 and
  TC-102. It also reads a fault-injection hook that makes the audit
  insert fail inside the transaction the news change opened (TC-095):
  the one-transaction rule of SS-03 is only proven when the audit
  insert is made to fail.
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
:Use case selected for this iteration —\nUC-002, UC-003, UC-004, UC-005, UC-006 (Iteration Plan, Construction C-2);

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
    :Tag the suite, the level, the component under test\nand the regression flag;
    :Name the assertion that decides the verdict —\na case without one is a gap, not coverage;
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
note bottom of Designed
  A case restated on an approved change request returns to Designed:
  TC-057 was restated on Issue 34 and its Fail verdict withdrawn.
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
| 1 | A run carries the store assertions as a silent return — the case reports green having asserted no row count and fired no index | `PORTAL_TEST_POSTGRES` unset on the run; the store suite executed with no store to connect to | the run fails or reports the cases skipped by name — never a pass with zero assertions executed | TC-002, TC-033, TC-037 |
| 2 | An authenticated session carrying no AD account claim presses Clock In: the clocking POST answers an unhandled server error, the page script reads a 5xx as transient and retries to the 300-second window, and the employee is then told to report a clocking the product lost | an authenticated principal with no account claim, pressing with the network answering | the inline SS-01 refusal — no clocking row written, no retry, no report-to-HR instruction | TC-069 |
| 2 | The employee's own current-month history is resolved from the UTC month instead of the Europe/Madrid month, so a clocking made just after midnight on the first of the month is absent from the month the page shows | a clocking at 00:30 Madrid on 1 July = 22:30Z on 30 June, read as the current month | the July history carries the 1 July clocking | TC-070 |
| 2 | The held press is refused because the session expired inside the retry window and is then lost | session expires at 120 s of the 5-min hold | zero rows for the key, no confirmation shown, the queue cleared | TC-047 |
| 2 | Reloading the clocking page during the hold drops the press or resends it under a new key | reload at 60 s into the hold, network still down | one row for the original key, no second key minted | TC-048 |
| 2 | After an incomplete day the page still offers Clock Out for yesterday's open pair | Clock In on 23 June, next visit on 24 June | the 24 June page offers Clock In; the 23 June pair stays open on 23 June | TC-049 |
| 2 | A press refused for a completed day keeps retrying from the held queue | refusal arrives while the page holds the press | the queue drops the key, no further retry, the refusal shown | TC-050 |
| 2 | The clocking operation exceeds 1 s from press to confirmation while the network answers | press → confirmation | under 1 s, both presses | TC-044 |
| 2 | The clocking page load exceeds 3 s including its page-level script | browser request → page usable | under 3 s | TC-043 |
| 3 | A press made at the 5-minute limit is retried once more after the window closed | the 300th second | no retry after 300 s | TC-003 |
| 3 | The confirmation shows the server's clock, or a 12-hour format | a press at 17:03 Madrid | 17:03 displayed | TC-004 |
| 3 | A clock-out with no clock-in is offered as the next button after an unsuccessful first press | Clock Out refused, page re-read | the button still offers Clock In | TC-006 |

**Boundary values this group owns.** The clocking day: 00:00:00 and 23:59:59 Europe/Madrid on one date (TC-008, TC-007); one second either side of midnight (TC-007, TC-011). The retry window: 299 s, 300 s, 301 s (TC-003). The pair count: zero, one, two effective rows of a kind on one date (TC-004, TC-005, TC-006). The idempotency key: the same key at 1 s and at 240 s, and two keys racing (TC-002). The held press's owner: the session that created it against the session that delivers it (TC-067). The accepted client time: the server's own instant against a client instant minutes, hours and one day away from it (TC-068). The session's claim set: a session carrying the AD account claim against one carrying none (TC-069; TC-055 covers the anonymous caller and TC-038 the employee on an HR-only operation). The month the employee's own history resolves: 00:30 Madrid on 1 July against 22:30Z on 30 June (TC-070). The store's precondition: the connection variable present against absent (Issue #18 — the run states whether the store assertions executed).

```plantuml
@startuml
title Portal — TC-069 and TC-070: the two rank 2 failures on the UC-001 path, converted from gap rows 20 and 21

participant "Employee browser\nCLS-011 clocking page script" as JS
participant "Clocking endpoint\nClockingModule MapClockingEndpoints" as EP
participant "CLS-023 PortalAuthorizer\nINT-007 ResolveCallerAsync" as AUTH
database "TBL-001 clocking_record" as DB

== TC-069 — an authenticated session carrying no AD account claim presses Clock In ==
JS -> EP : POST { pressedAtUtc, idempotencyKey } — session authenticated,\nno sAMAccountName claim
EP -> AUTH : ResolveCallerAsync(principal)
AUTH --> EP : UnauthenticatedCallerException
EP --> JS : 401 session-ended refusal — the terminal 4xx class\n(TC-050 asserts the class; TC-069 asserts the status)
JS --> JS : pending press cleared, zero timers, no report-to-HR notice
note over DB
  Row count 0 — no clocking is lost and nobody is sent to HR.
end note

== TC-070 — the employee's own current-month history resolved from the Madrid month ==
JS -> EP : the employee clocks in at 00:30 Madrid on 1 July (22:30Z on 30 June)
EP --> JS : the clocking stored against calendar_date 2026-07-01
JS -> EP : open own current-month history at the same instant
note over JS
  Resolved from the UTC date the month is June and the clocking just made
  is absent. Resolved from the Europe/Madrid date the month is July and the
  clocking is in the history the page renders.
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
| 2 | A default month resolved from a clock on the HR report page — the page resolving a month from the UTC or the Madrid date when the request carries none, so HR receives a month nobody asked for | no year and no month at 00:30 on 1 July Madrid = 22:30Z on 30 June | the inline refusal, no month preselected, no interface call | TC-057 (restated on Issue #34) |
| 3 | `Corrected = Y` on every day, or on a day nobody touched | an untouched day | `Corrected = N` | TC-027 |

**Boundary values this group owns.** The month window: 00:00:00 on the first day and 23:59:59 on the last, in Europe/Madrid (TC-028); one second after the last (TC-028); a press whose UTC date is the previous month (TC-028). The month reference the HR report page receives: absent, zero, thirteen, and an absent pair at the Madrid month boundary (TC-056, TC-057). Row cardinality: zero, one, two clockings on one employee-day (TC-023). The empty-versus-zero cell: absent clock-out, absent category (TC-024, TC-025). HoursWorked: a span whose rounded and recorded answers differ (TC-022); a span of exactly zero when clock-out equals clock-in; a DST transition day whose recorded span and wall-clock span differ by an hour (TC-053); a span whose end precedes its start (TC-066). Field content: a `FullName` carrying a comma or a quote (TC-052). Supersession depth: one correction (TC-026) and two (TC-064).

### Test ideas — store invariants, authorisation and audit attribution

| Rank | The idea — the failure it hunts | Boundary value | Expected result | Where it lands |
|---|---|---|---|---|
| 1 | A rule held only in one code path rather than in the store, so a second write path breaks it | a direct second insert on a real PostgreSQL 18 instance | the unique index or trigger fires | TC-033, TC-034, TC-035 |
| 1 | A second effective **ClockOut** on a date that already holds one is accepted — `ux_clocking_root` is asserted for a repeated ClockIn only, while the key it constrains is (employee, date, kind) and a ClockOut is the kind the ordinary press inserts second | a second effective ClockOut insert for `a.gomez` on a date that already holds an effective ClockOut | the insert is rejected with 23505 on `ux_clocking_root`; the row count stays 1 | TC-033 |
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
| 2 | An HR-only read writes a row, or audits every page view | HR renders the clocking overview three times | TBL-001 and TBL-004 row counts unchanged | TC-075 |
| 2 | The HR clocking overview omits an incomplete day | a day with a ClockIn and no ClockOut | the incomplete day is listed as incomplete for its own date | TC-076 |

**Boundary values this group owns.** The reason field: empty string, whitespace only, NULL (TC-065). The supersession predecessor: same employee and date and kind, a different employee, a different kind, a row that does not exist, the row itself (TC-060, TC-061, TC-063). The clocking row's origin: an ordinary press with a key and no predecessor, a correction with no key and a predecessor (TC-060). The chain depth: one correction (TC-036) and two (TC-064). The read that must write nothing: zero rows before and after (TC-075). The effective row per kind: **both** kinds, a repeated ClockIn and a repeated ClockOut, since the index constrains the triple (employee, date, kind) and the ClockOut is the kind a completed day inserts second (TC-033).

### Test ideas — UI baseline, absent screens and the response-time measure

| Rank | The idea — the failure it hunts | Boundary value | Expected result | Where it lands |
|---|---|---|---|---|
| 1 | A clocking press with no authenticated session is served — the SSO boundary bypassed | an anonymous request to a portal route | the sign-in challenge; nothing rendered, nothing written | TC-055 |
| 2 | A control below AA contrast, without a visible focus indicator, under 40px, or unreachable by keyboard | 40px; the AA ratio; a keyboard-only pass of every flow | all four thresholds hold on every screen | TC-041 |
| 2 | A label in another language, or an actor addressed by a name other than the two declared | every screen label | English; Employee and HR Administrator only | TC-042 |
| 2 | A screen that must not exist — archive, delete, audit view, permission screen, category administration, employee edit form, self-service correction | every route and rendered control, both sessions | none exists, none reachable by URL | TC-045 |
| 2 | A client-side framework or client-side router in a page other than the clocking page's one script | every served page asset | one page-level script, nothing else | TC-046 |
| 2 | A screen rendered outside the mandatory design reference | the palette, layout and component geometry of the rendered pages | the palette, layout and component geometry match the design reference | TC-081 |
| 2 | The directory page load exceeds 3 s | browser request → page usable | under 3 s including the result render | TC-054 |
| 2 | The news view load exceeds 3 s | browser request → page usable | under 3 s including the rendered list and the banner | TC-094 |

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
  Every per-case verdict is the Test Execution Findings' to state — the
  Construction iteration 1 and Construction iteration 2 records — with the run
  and the ref it was read at. No result is recorded against a build that does not
  describe the ref read — the head-of-main condition is the Risk List's R011 row.
  NFR-002 and NFR-007 carry no Test Case: both are observations on the corporate estate.
end note
@enduml
```

### Test ideas — the HR clocking oversight surface (UC-010)

UC-010's main flow is TC-091; its two gap-row ideas are converted to TC-075 (the overview is a read and writes nothing) and TC-076 (the incomplete day is surfaced), and the two month-reference ideas already carry TC-056 and TC-057.

| Rank | The idea — the failure it hunts | Boundary value | Expected result | Where it lands |
|---|---|---|---|---|
| 1 | The overview omits an incomplete day — a day carrying a ClockIn and no ClockOut does not appear, so HR never sees the incident the overview exists to surface | one employee-day with a ClockIn and no ClockOut (fixture F2) | the incomplete day is shown as incomplete for its date | TC-076 |
| 1 | The overview writes — a read that inserts a row, or audits every page view | three consecutive reads of one month | TBL-001 and TBL-004 row counts unchanged | TC-075 |
| 1 | The overview omits an employee, drops a day, or shows a `Corrected` state that disagrees with the export | a month with a complete day, an incomplete day and a corrected day | one row per employee-day, `Corrected` agreeing with the export | TC-091 |
| 2 | A month reference that is not a calendar month reaches the month window and an unhandled server error is returned instead of the page's inline refusal | no year, year 0, month 13, month 0 | the page renders its inline refusal and calls neither interface operation | TC-056 |
| 2 | A default month resolved from a clock on the report page | no year and no month at 00:30 on 1 July Madrid | the inline refusal, no month preselected, no interface call | TC-057 |

**Boundary values this group owns.** The overview's read set: a day with a complete pair, a day with a clock-in only, a day with no clocking (TC-091, TC-076). The store writes a read may make: zero (TC-075). The absent month reference at the Europe/Madrid month boundary — 00:30 on 1 July Madrid is 22:30Z on 30 June (TC-057).

### TC-056 to TC-057 — UC-009 A8 and UC-010 A6: the HR report page month reference

TC-057 is restated in Construction iteration 1 on Issue #34's verification row: the declared authority (UC-009 A8, UC-010 A6) refuses an absent month inline, so the page carries no default month to resolve from a clock — the case now hunts the failure that declaration forbids.

| TC | The failure it targets | Precondition | Input data | Expected outcome | Pass/fail criterion | Interface point | Automation / evidence |
|---|---|---|---|---|---|---|---|
| TC-056 | A month reference that is not a calendar month — the year absent or 0, the month 13 or 0 — reaches `ClockingDay.MonthWindow` and surfaces as an unhandled server error instead of the page's inline refusal | HR session on the stand-in OIDC issuer; `0001_baseline` applied; base seed F1..F6; an injected clock fixed at 09:00 on 2026-06-22 Madrid | On CLS-007 ClockingReportPage: (a) no `year` parameter, `month = 6`; (b) `year = 0, month = 6`; (c) `year = 2026, month = 13`; (d) `year = 2026, month = 0`. The same four on the export entry of CLS-002 ClockingView | Every request returns the rendered page with its inline refusal; neither INT-002 `MonthOverviewAsync` nor INT-003 `ExportMonthAsync` is called; nothing is read; no file is produced; no unhandled error | Pass: all four pairs return the rendered page with the inline refusal and neither interface operation is called. Fail: a 500, a stack trace, or a call that reaches `MonthWindow` for any of the four | CLS-007 ClockingReportPage; CLS-002 ClockingView; INT-002; INT-003 | CI — Suite EXPORT-SYS; `IsCalendarMonth(year, month)` asserted false for each pair and `MonthRefused = true` with `spy.Calls == 0` |
| TC-057 | **A default month resolved from a clock.** A request carrying no year and no month resolves to a month of the portal's own — from the UTC date or the Europe/Madrid date — so HR receives a month nobody asked for and the export files it as fact. The declaration forbids it: UC-009 A8 and UC-010 A6 refuse an absent month inline and the page carries no default month | HR session on the stand-in OIDC issuer; base seed F1..F6; the injected clock reading 2026-06-30 22:30:00Z — 00:30 on 1 July in Europe/Madrid, so the UTC date and the Madrid date are different months | GET the report page with no `year` and no `month`; again with `year = 0, month = 0`; again at a clock reading 2026-06-30 23:59:00Z (01:59 on 1 July Madrid); and the same three on the export entry of CLS-002 ClockingView | Every request returns the rendered page with its inline refusal: `MonthRefused = true`, no month preselected, no call to INT-002 `MonthOverviewAsync` or INT-003 `ExportMonthAsync`, no file produced, no unhandled error | Pass: `MonthRefused = true` on all four requests, zero interface calls, no month rendered. Fail: June 2026 or July 2026 preselected — either month would be the portal's own choice — or any interface call, or a 500 | CLS-007 ClockingReportPage; CLS-002 ClockingView; INT-002 `MonthOverviewAsync`; INT-003 `ExportMonthAsync`; the injected clock | CI — Suite EXPORT-SYS; `MonthRefused = true` with `spy.Calls == 0` over the four absent-month inputs |

**TC-057 at the E-4 execution, and what the restatement changes.** The E-4 execution recorded TC-057 Fail (Issue #34) because the case's designed expectation — July 2026 preselected and `MonthOverviewAsync(2026, 7)` called — presumes a default-month mechanism UC-009 A8 forbids; the page correctly refuses the absent month inline. The verdict is withdrawn with the restatement: the case now asserts the refusal that the declaration requires, and it is **Designed, not executed**, until the Tester runs it against the Construction iteration 1 build. No other Test Case changes: TC-056 already asserts the malformed pair and remains Pass at run 50773104620.

#### TC-056 and TC-057 — the month reference the report page receives

```plantuml
@startuml
title TC-056 and TC-057 — the HR report page month reference: a malformed pair and an absent month both refused inline (UC-009 A8, UC-010 A6, CON-008, CR #34)

participant "Driver — HR session\nHR page driver, stand-in OIDC issuer" as HR
participant "CLS-007 ClockingReportPage\nCLS-002 ClockingView" as PAGE
participant "INT-002 IHRClocking\nMonthOverviewAsync" as OV
participant "INT-003 IClockingExport\nExportMonthAsync" as EXP

== TC-056 — a month reference that is not a calendar month ==
HR -> PAGE : GET the report with year 0 month 6; month 13; month 0;\nand with year absent
PAGE -> PAGE : IsCalendarMonth(year, month) — year 1..9999 and month 1..12
PAGE --> HR : the page stays rendered with its inline refusal —\nnothing is read, no file is produced, never an unhandled error
note over PAGE
  Pass: every malformed pair returns the rendered page with its inline
  refusal and the exporter is never called.
  Fail: an unhandled 500, a file produced for a month nobody asked for.
end note

== TC-057 — the request carries no month at all, at the Madrid month boundary ==
HR -> PAGE : GET the report with no year and no month —\nthe injected clock reads 2026-06-30 22:30:00Z\n(00:30 on 1 July in Europe/Madrid)
PAGE -> PAGE : the same guard refuses the pair inline — MonthRefused = true
PAGE --> HR : the inline refusal, no month preselected,\nno call to INT-002 and none to INT-003
note over OV
  A default month would have had to choose between June — the UTC
  date — and July — the Madrid date. The page chooses neither:
  it carries no default month to get wrong.
end note
note over EXP
  Pass: MonthRefused = true and zero calls on all four inputs.
  Fail: June or July preselected, any interface call, or a 500.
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

**The distribution of record.** The C-1 per-case verdicts were read at CI run 50816295162 on `iteration/C1` at e546217c — twenty-five Pass, none Fail, nineteen Partial, twenty-three Blocked, three Not run — and the Construction iteration 2 execution read this iteration's news-family increment as twenty-three further Blocked (Issue #45): **twenty-five Pass, none Fail, nineteen Partial, forty-six Blocked, three Not run, ten Designed**. The ten designed cases are TC-074, TC-075, TC-076, TC-080, TC-081, TC-090, TC-091, TC-092, TC-093 for the three use cases Construction C-3 builds, and TC-094 for the human round. The per-case verdict, the assertion that decides it, the ref it was read at and the change request behind every Partial and Blocked case stand in **Test Execution Findings — Construction iteration 1**; the verdicts of this iteration's increment stand in **Test Execution Findings — Construction iteration 2**.

```plantuml
@startuml
title Portal — verdict distribution over the catalog: 103 cases, the C-1 per-case verdicts and the news family read Blocked at C-2

skinparam classAttributeIconSize 0

class "Pass — 25" as PASS {
  cases : TC-001, TC-003, TC-004, TC-005, TC-012, TC-014, TC-015, TC-016,
  TC-017, TC-018, TC-020 to TC-025, TC-027, TC-029, TC-030, TC-032, TC-033,
  TC-048, TC-050, TC-056, TC-057
  read at : CI run 50816295162 on iteration/C1 at e546217c
}

class "Fail — 0" as FAIL {
  cases : none
  note : TC-057's superseded expectation withdrew with the restatement
  on Issue 34; no Fail is recorded at the Construction iteration 2 read
}

class "Partial — 19" as PART {
  cases : TC-002, TC-006, TC-007, TC-008, TC-009, TC-010, TC-013, TC-019,
  TC-026, TC-028, TC-037, TC-038, TC-046, TC-047, TC-051, TC-052, TC-055,
  TC-069, TC-070
  why : a sub-assertion executed and passed at the ref; the remainder is
  blocked or was never asserted
}

class "Blocked — 46" as BLOCK {
  cause 1 — no correction service, audit writer or overview on the build : Issue 15
  cases : TC-031, TC-036, TC-039, TC-066
  cause 2 — constraint present, never fired : Issues 17, 19
  cases : TC-034, TC-035, TC-040, TC-058 to TC-065
  cause 3 — designed boundary with no assertion at all : Issue 28
  cases : TC-011, TC-041, TC-042, TC-045, TC-049, TC-053
  cause 4 — AC-005 client boundaries the harness does not drive : Issue 35
  cases : TC-067, TC-068
  cause 5 — the news increment is on no ref : Issue 45
  cases : the 23 news-family cases
}

class "Not run — 3" as NRUN {
  cases : TC-043, TC-044, TC-054
  source : human measurement on the corporate network — Risk List R010
}

class "Designed, not executed — 10" as DESIGNED {
  cases : TC-074, TC-075, TC-076, TC-080, TC-081, TC-090, TC-091,
  TC-092, TC-093 — the three use cases Construction C-3 builds;
  TC-094 — the human round on the news view
  owner : Tester — executes in the iteration that lands the screen
}

PASS --> DESIGNED : re-run as the regression set on every iteration build
PART --> DESIGNED : TC-069 and TC-070 close on Issues 41, 40
BLOCK --> DESIGNED : re-run as regression where the cause clears

note bottom of BLOCK
  The 23 news-family cases were Designed at the C-1 read and are read
  Blocked at the Construction iteration 2 execution — the increment
  has no component, page or test on any ref (Issue 45).
end note
note bottom of DESIGNED
  25 + 0 + 19 + 46 + 3 + 10 = 103 of the 103 registered cases.
  A Partial never counts as a Pass; a Blocked case is not a Fail.
end note
@enduml
```

### TC-069 to TC-081 — the thirteen Coverage Gaps rows converted into Test Cases

Each case converts one numbered row of the Coverage Gaps ledger and keeps its number. TC-069 and TC-070 hunt the UC-001 path Construction C-1 delivers; the other eleven hunt a failure on one of the eight use cases whose screens C-2 and C-3 build, and are designed now so the assertion exists before the screen does. None reads the base seed: each arranges its own datum.

| TC | The failure it targets | Precondition | Input data | Expected outcome | Pass/fail criterion | Interface point | Automation / evidence |
|---|---|---|---|---|---|---|---|
| TC-069 | **Gap row 20.** An authenticated session carrying no AD account claim presses Clock In: the endpoint answers an unhandled server error, the page script reads the 5xx as transient and retries to the 300-second window, and the employee is told to report a clocking the product lost | `0001_baseline` applied; an injected clock at 2026-06-22 15:03:05Z; no clocking for `a.gomez`; the session authenticated against the stand-in OIDC issuer with **no** sAMAccountName claim | `POST /api/clocking/press` with `{ kind: ClockIn, pressedAtUtc: 2026-06-22T15:03:05Z, idempotencyKey: K1 }` under that principal; then the same answer read by the page script harness | The endpoint answers **401** with the session-ended message; zero `clocking_record` rows exist for `K1`; the page script treats the 4xx as terminal — pending press cleared, zero timers, no retry, and no report-to-HR notice | Pass: status 401, zero rows for `K1`, no retry and no report-to-HR notice rendered. Fail: a 5xx, a row written, or a retry that runs to 300 s | API-001 `POST /api/clocking/press`; `ClockingPressHandler.AnswerAsync`; INT-007 `ResolveCallerAsync`; CLS-011 script; TBL-001 | CI — Suite CLOCK-SYS; `An_authenticated_session_with_no_account_claim_is_answered_401_and_writes_no_row` plus a harness scenario asserting the terminal 4xx class on a 401 answer |
| TC-070 | **Gap row 21.** The employee's own current-month history is resolved from the UTC month instead of the Europe/Madrid month, so a clocking made just after midnight on the first of the month is absent from the month the page shows | `0001_baseline` applied; an injected clock reading 2026-06-30 22:30:00Z (00:30 on 1 July Madrid); `a.gomez` holds one clocking at 22:30:00Z | Load CLS-002 ClockingView as the `a.gomez` session and read the month the page resolves for its own history, and the arguments of the call it makes | The page resolves the month **July 2026** — the Europe/Madrid month of the instant — calls INT-001 `CurrentMonthHistoryAsync('a.gomez', 2026, 7)` and renders the 2026-07-01 clocking in its history | Pass: the month resolved is (2026, 7) and the clocking just made appears in the history. Fail: June 2026 with an empty history, or any call carrying (2026, 6) | CLS-002 `ClockingModel.LoadAsync`; INT-001 `CurrentMonthHistoryAsync`; `ClockingDay.ResolveCalendarDate`; the injected clock | CI — Suite CLOCK-SYS; the same assertion `The_history_shows_the_callers_own_clockings_with_Madrid_times` carries, at the injected instant, with the month argument asserted (2026, 7) |
| TC-071 | **Gap row 2.** An unpublished news item stays reachable by a direct identifier or URL — the employee reads what HR hid | `0001_baseline` applied; one published item P and one unpublished item U for the same category; employee session | (a) `ListPublishedAsync(category)`; (b) a GET for item U by its identifier on every news route | (a) the returned list carries P and never U; (b) every direct read of U is refused or absent — no screen and no endpoint returns its title or body | Pass: U appears in no list and in no direct read. Fail: U returned by its identifier, or reachable through any route | INT-004 `ListPublishedAsync`; CLS-003 News view; TBL-002 | CI — Suite NEWS-SYS; `an unpublished item is absent from the list and from a direct read by its identifier` |
| TC-072 | **Gap row 3.** Two HR sessions each feature a different item at the same moment — the at-most-one invariant held only in the form HR happens to use | `0001_baseline` applied; two published items A and B, neither featured; two HR sessions | Concurrent `SetFeaturedAsync(A, true)` and `SetFeaturedAsync(B, true)` issued on two connections | The store resolves one winner: after both commit, `count(is_featured) = 1`; the loser either waits and clears the other or is refused, and no exception escapes as an unhandled error | Pass: exactly one featured row after both complete. Fail: two featured rows, or a 500 surfaced to HR | TBL-002 `ux_news_item_featured`, `trg_news_item_featured_clear`; INT-004 `SetFeaturedAsync` | CI — Suite NEWS-STORE; two concurrent transactions on the ephemeral PostgreSQL 18 asserting `count(is_featured) = 1` |
| TC-073 | **Gap row 4.** Unpublishing the featured item leaves the flag on, or promotes another item — the banner still appears, or an item nobody chose becomes the banner | `0001_baseline` applied; item A featured and published; item B published and not featured; HR session | `UnpublishAsync(A)` | A is `IsPublished = false` and `IsFeatured = false`; B stays `IsFeatured = false`; the news list renders with no banner; A's row and its audit rows remain | Pass: zero featured rows after the unpublish and the row still present. Fail: A still featured, or B featured | INT-004 `UnpublishAsync`; TBL-002; CLS-003 News view | CI — Suite NEWS-SYS; `unpublishing the featured item clears the flag, promotes nothing and keeps the row` |
| TC-074 | **Gap row 6.** Clearing a worker's category leaves the link row, drops the person from the directory, or writes no audit row | `0001_baseline` applied; `a.ramirez` linked to `Contractor` in TBL-003; the stand-in directory carries her entry; HR session | `ClearAsync('a.ramirez')`; then read the directory entry, the export row and TBL-004 | No link row exists for `a.ramirez`; her directory entry is still returned with the category column blank; the export row carries an empty `WorkerCategory`; exactly one `CategoryChanged` audit row names her AD user id | Pass: link removed, entry and export row present with a blank category, one audit row. Fail: a default category, the person missing, or no audit row | INT-006 `ClearAsync`; INT-005 `SearchAsync`; INT-008 `AppendAsync`; TBL-003, TBL-004 | CI — Suite CAT-SYS; `clearing the category removes the link, keeps the person and appends one audit row` |
| TC-075 | **Gap row 8.** The HR clocking overview writes — a read that inserts a row, or audits every page view | `0001_baseline` applied; base seed F1..F6; HR session | `MonthOverviewAsync(2026, 6)` called three times; the row counts of TBL-001 and TBL-004 read before and after | Every call returns the same rows; TBL-001 and TBL-004 row counts are unchanged; no audit row is appended for a page view | Pass: both counts unchanged after three reads. Fail: any row inserted or any audit row appended | INT-002 `MonthOverviewAsync`; TBL-001, TBL-004 | CI — Suite HR-SYS; `the overview is a read and changes nothing in either table` |
| TC-076 | **Gap row 10.** The HR clocking overview omits an incomplete day — a day carrying a ClockIn and no ClockOut does not appear, so HR never sees the incident the overview exists to surface | `0001_baseline` applied; base seed F2 (`a.gomez`, 2026-06-23, ClockIn only) and F1 (complete pair, 2026-06-22); HR session | `MonthOverviewAsync(2026, 6)` | A row exists for 2026-06-23 marked incomplete, with the clock-in time and no clock-out; it belongs to 2026-06-23 only and never to 2026-06-24 | Pass: the incomplete day is present and marked incomplete for its own date. Fail: the day missing, or shown complete | INT-002 `MonthOverviewAsync`; CLS-007 ClockingReportPage | CI — Suite HR-SYS; `an incomplete day is listed as incomplete for its own calendar date` |
| TC-077 | **Gap row 13.** An edit writes no audit row of its own, or an unpublished item is edited back into view | `0001_baseline` applied; one published item P and one unpublished item U; HR session | (a) `EditAsync(P, corrected title)`; (b) `EditAsync(U, new title)` | (a) the item keeps its identity and its publication row, and exactly one `NewsEdited` audit row naming P is appended; (b) the edit is refused — U stays unpublished and no audit row is written | Pass: one `NewsEdited` row for (a) and a refusal with zero rows for (b). Fail: no audit row for (a), or U republished by (b) | INT-004 `EditAsync`; INT-008 `AppendAsync`; TBL-004; `ck_audit_subject` | CI — Suite NEWS-SYS; `an edit appends its own audit row and an unpublished item is not edited back into view` |
| TC-078 | **Gap row 14.** An item is featured by a rule of the portal's own — a most-recent, most-read or expiry criterion promotes it | `0001_baseline` applied; three published items, none featured, dated 2026-06-01, 06-10 and 06-20; an injected clock reading 2026-07-30 | `ListPublishedAsync(null)` at the injected instant, and again after a publish with `Feature = false` | No item is featured at any read: `Featured` is null and no banner is rendered; no code path sets `IsFeatured` except an HR command that sets it | Pass: zero featured rows and no banner with HR having set no flag. Fail: any item featured by the portal | INT-004 `ListPublishedAsync`; TBL-002; CLS-003 News view | CI — NEWS-SYS; `no item is featured unless HR set the flag, at an injected clock past every item's date` |
| TC-079 | **Gap row 15.** The news view shows a cached list while the corporate network is down — a stale copy served as current | `0001_baseline` applied; two published items; the portal reachable, then the portal unreachable for the second read | (a) a news read with the portal reachable; (b) a news read with it unreachable | (b) renders the no-connection message and no item list; nothing is stored on the device between the two reads — the second read reads no local copy | Pass: the no-connection state rendered, zero items shown, no client-side store written. Fail: any item rendered from a local copy | CLS-003 News view; `NoConnectionView`; SS-11 | CI — Suite NEWS-SYS; `the news view caches nothing and shows the no-connection state` |
| TC-080 | **Gap row 16.** A category assignment or a clear writes to Active Directory — the portal writes to a system Infrastructure owns | The stand-in directory's write counter at 0; HR session; the stand-in carries `a.ramirez` | `AssignAsync('a.ramirez', WorkerCategory.Intern)` then `ClearAsync('a.ramirez')` | Both succeed against TBL-003; the stand-in directory records **zero** write, modify or delete operations | Pass: the directory's write counter is 0 after both calls. Fail: any write reaching the directory | INT-006 `AssignAsync` / `ClearAsync`; INT-009; the stand-in directory's write counter | CI — Suite CAT-SYS; `assigning and clearing a category issue no write to the directory` |
| TC-081 | **Gap row 17.** A screen is rendered outside the mandatory design reference — a palette token, layout or component geometry the reference does not declare | The portal rendered against the stand-in issuer; `docs/inputs/employee-portal-design.html` as the reference | Every rendered screen of both actors: palette, layout, the topbar and sidebar, the clocking status chip, the featured banner, category chips and the 40px control geometry | Every rendered screen carries the reference's declared tokens, layout and component geometry; no screen introduces a colour, spacing or control the reference does not declare | Pass: every screen matches the reference's declared tokens and geometry. Fail: any screen deviating from the declared visual layer | Rendered UI of CLS-002, CLS-003, CLS-004, CLS-005, CLS-006, CLS-007, CLS-008; CON-019 | CI, corroborated by a human pass — Suite UI-UNIT |

#### TC-069 and TC-070 — the two UC-001 gap rows, as executed assertions

```plantuml
@startuml
title TC-069 and TC-070 — the two rank 2 failures on the UC-001 path: the claim-absent session and the Madrid month of the employee's own history

participant "CLS-011 clocking page script\n(Node harness, virtual clock)" as JS
participant "API-001 endpoint\nClockingModule / ClockingPressHandler" as EP
participant "CLS-023 PortalAuthorizer\nINT-007 ResolveCallerAsync" as AUTH
participant "CLS-002 ClockingView\npage model + injected clock" as PAGE
database "TBL-001 clocking_record\nPostgreSQL 18" as DB

== TC-069 — an authenticated session carrying no AD account claim presses Clock In ==
JS -> EP : POST { kind: ClockIn, pressedAtUtc: 15:03:05Z, idempotencyKey: K1 }\nsession authenticated, no sAMAccountName claim
EP -> AUTH : ResolveCallerAsync(principal)
AUTH --> EP : UnauthenticatedCallerException
EP --> JS : 401 { error: session ended — sign in again, the clocking was not recorded }
JS -> JS : the 4xx class is terminal — pending press cleared,\nzero timers, no retry (the branch TC-050 asserts)
note over DB
  Zero rows for K1.
end note

note over EP
  Pass: 401, zero rows, no retry, no report-to-HR notice.
  Fail: an unhandled 5xx — the script would retry it for 300 s
  and then send the employee to HR for a clocking the product lost.
end note

== TC-070 — the employee's own current-month history resolved from the Madrid month ==
PAGE -> PAGE : injected clock reads 2026-06-30 22:30:00Z\n= 00:30 on 1 July in Europe/Madrid
PAGE -> DB : CurrentMonthHistoryAsync(a.gomez, 2026, 7)
DB --> PAGE : the 2026-07-01 clocking made at 00:30 Madrid
PAGE --> PAGE : history rendered for July 2026\ncarrying the clocking just made

note over PAGE
  Pass: the month resolved is July — the Madrid month.
  Fail: June — the UTC month — with an empty history, so the
  employee reads a true record as absent.
end note
@enduml
```

#### TC-071 to TC-081 — the eleven news, category and overview gap rows, by the invariant each must hold

```plantuml
@startuml
title Portal — TC-071 to TC-081: the invariant each converted gap row asserts, and where it is read

skinparam classAttributeIconSize 0

package "News family — COMP-005 (Construction C-2)" as NF {
  class "TC-071 — an unpublished item is unreachable" as T71 {
    read at : INT-004 ListPublishedAsync, a direct read by id
    asserts : the item appears in no list and in no direct read
  }
  class "TC-072 — two HR sessions feature two items at once" as T72 {
    read at : TBL-002 ux_news_item_featured, trg_news_item_featured_clear
    asserts : count(is_featured) = 1 after both commit
  }
  class "TC-073 — unpublish the featured item promotes nothing" as T73 {
    read at : INT-004 UnpublishAsync, TBL-002
    asserts : zero featured rows, the row and its audit rows remain
  }
  class "TC-077 — an edit audits itself, an unpublished item is not republished" as T77 {
    read at : INT-004 EditAsync, INT-008 AppendAsync
    asserts : one NewsEdited row; refusal and zero rows on an unpublished item
  }
  class "TC-078 — no rule of the portal features an item" as T78 {
    read at : INT-004 ListPublishedAsync at an injected clock
    asserts : Featured is null with HR having set no flag
  }
  class "TC-079 — the news view caches nothing" as T79 {
    read at : CLS-003 News view, SS-11
    asserts : the no-connection state, zero items, no local store written
  }
}

package "Category write — COMP-007 (Construction C-3)" as CF {
  class "TC-074 — a clear keeps the person and writes one audit row" as T74 {
    read at : INT-006 ClearAsync, INT-005 SearchAsync, TBL-004
    asserts : link removed, entry and export row present blank, one CategoryChanged row
  }
  class "TC-080 — the portal writes nothing to AD" as T80 {
    read at : the stand-in directory's write counter
    asserts : the counter is 0 after assign and clear
  }
}

package "HR overview — COMP-003 (Construction C-3)" as HR {
  class "TC-075 — the overview changes nothing" as T75 {
    read at : TBL-001 and TBL-004 row counts before and after
    asserts : both counts unchanged after three reads
  }
  class "TC-076 — the incomplete day is surfaced" as T76 {
    read at : INT-002 MonthOverviewAsync, CLS-007
    asserts : the incomplete day is listed as incomplete for its own date
  }
}

package "Design reference — CON-019" as UI {
  class "TC-081 — the rendered screens match the design reference" as T81 {
    read at : the rendered UI of every screen
    asserts : the declared tokens, layout and 40px geometry, no deviation
  }
}

note bottom of NF
  CON-003's invariant is asserted in the store (TC-035) and again at the
  command boundary (TC-072, TC-073); where the change comes from is
  the point of CON-003, so the assertion is not the form's.
end note
note bottom of CF
  CON-006: the six AD fields are read-only and the portal never writes
  to AD. The count of 0 is read from the stand-in the gateway binds to.
end note
@enduml
```

### TC-082 to TC-094 — one end-to-end scenario case per use case Construction C-2 and C-3 build

Construction C-2 delivers UC-002..UC-006 (the news family, the featured-at-most-one invariant verified wherever the change comes from, the audit row for each publish, edit and unpublish), C-3 delivers UC-008, UC-010 and UC-011 (the category write, the HR oversight view, the correction path). Each of the eight use cases carried no end-to-end Test Case before this iteration; each now carries one for its main flow, its alternatives are carried by the gap-converted cases TC-071..TC-081 and the mechanism cases TC-035, TC-040, TC-058, TC-059, TC-062..TC-066, and its refusal paths are named in the case's criterion. **The verdict of each case is the Test Execution Findings' to state**: the news family TC-082..TC-089 is read at Construction iteration 2, and TC-090..TC-094 belong to the use cases and the human round that follow.

| TC | The failure it targets | Precondition | Input data | Expected outcome | Pass/fail criterion | Interface point | Automation / evidence |
|---|---|---|---|---|---|---|---|
| TC-082 | **UC-002 main flow.** The news list omits a published item, shows an unpublished one, sorts oldest first, or fails to show the single featured item as the banner | `0001_baseline` applied; three published items dated 2026-06-15, 06-18, 06-20 of three categories, the 06-20 item featured; one unpublished item; employee session | `ListPublishedAsync(null)` | The three published items newest first; the featured one is the banner; the unpublished item absent; each entry carries title, body, date and category; no comment or reaction control rendered | Pass: order, membership, banner and the four displayed fields hold, and no write affordance exists. Fail: wrong order, an unpublished item shown, no banner with one flagged, or a write control | INT-004 `ListPublishedAsync`; CLS-003 News view; TBL-002 | CI — Suite NEWS-SYS; `the news list is newest first, shows the featured banner and never an unpublished item` |
| TC-083 | **UC-002 A1 and CON-021 at the screen.** A category filter matching nothing raises an error or retains the previous list; or a value outside the four is offered or accepted as a filter | As TC-082; employee session | (a) filter `General` where no published item is General; (b) a filter request carrying `Finance` | (a) the empty list is rendered and the four category values remain the only filter values; (b) a value outside the four is refused as a filter and the list still renders over the four | Pass: empty list on (a); refusal on (b). Fail: an error page, a retained list, or a fifth filter value accepted | INT-004 `ListPublishedAsync`; CLS-003 News view; CON-021 | CI — Suite NEWS-SYS; `a filter matching nothing returns the empty list and only the four values are offered` |
| TC-084 | **UC-003 main flow.** HR publishes an item and either it is not visible to employees, or the publication is not audited, or a fifth category value is stored | `0001_baseline` applied; HR session on the stand-in OIDC issuer; the audit row count read | `PublishAsync({ title: 'New summer schedule', body: '…', date: 2026-06-20, category: HR, feature: false })`; then `ListPublishedAsync(null)` | The item is stored with `IsPublished = true`; one `NewsPublished` audit row carries the actor account, the timestamp and `subject_news_item_id` = the new item; employees see the item; a publish carrying a category outside the four is refused with no row and no audit row | Pass: item published, exactly one audit row naming its subject, a fifth category refused. Fail: no audit row, a null subject, or a fifth category stored | INT-004 `PublishAsync`; INT-008 `AppendAsync`; TBL-002, TBL-004 | CI — Suite NEWS-SYS; `a publish stores the item and appends one NewsPublished audit row naming it` |
| TC-085 | **UC-003 A1.** A featured publish leaves two items featured — the previous banner is not cleared in the same action | `0001_baseline` applied; item A published and featured; HR session | `PublishAsync(item B, feature: true)` | B is published and featured; A is `IsFeatured = false`; exactly one featured row exists after the action; one `NewsPublished` row for B | Pass: `count(is_featured) = 1` and the featured row is B. Fail: two featured rows, or A still featured | INT-004 `PublishAsync`; TBL-002 `ux_news_item_featured` | CI — Suite NEWS-SYS; `a featured publish clears the previously featured item in the same action` |
| TC-086 | **UC-004 main flow.** HR corrects a typo and the edit creates a new item, changes the item's identity, or writes no audit row of its own. Also **A4**: an unpublished item is edited back into view | `0001_baseline` applied; one published item P; one unpublished item U; HR session; the audit count read | `EditAsync(P, title corrected)`; then `EditAsync(U, new title)` | P keeps its identity and its publication row and carries the corrected title; employees read the corrected content; exactly one `NewsEdited` row naming P is appended; the edit of U is refused — U stays unpublished, no audit row | Pass: one `NewsEdited` row, the corrected content, U unchanged. Fail: a new item created, no audit row, or U republished | INT-004 `EditAsync`; INT-008 `AppendAsync`; TBL-002, TBL-004 | CI — Suite NEWS-SYS; `an edit keeps the item identity, appends one NewsEdited row and never republishes an unpublished item` |
| TC-087 | **UC-004 A3.** An edit carrying a category outside the four, or emptying a required field, is stored — the closed list held only by the form | As TC-086 | `EditAsync(P, category: 'Finance')`; then `EditAsync(P, title: '')` | Both edits are refused; P keeps its previous content; no audit row is appended for either attempt | Pass: content unchanged and zero new audit rows. Fail: a stored fifth category or empty title, or an audit row for a refused edit | INT-004 `EditAsync`; TBL-002 `ck_news_item_category` | CI — Suite NEWS-SYS; `an edit with a fifth category or an empty required field is refused and audits nothing` |
| TC-088 | **UC-005 main flow and A3.** Unpublishing deletes the row, or leaves it visible, or a second unpublish writes a second audit row | `0001_baseline` applied; one published item P with a `NewsPublished` audit row; HR session | `UnpublishAsync(P)`; then `UnpublishAsync(P)` again | P is `IsPublished = false`, hidden from `ListPublishedAsync`, and its row and its `NewsPublished` row remain; exactly one `NewsUnpublished` row is appended — the second call writes none and changes nothing | Pass: row retained, hidden, exactly one `NewsUnpublished` row. Fail: the row deleted, the item visible, or two audit rows | INT-004 `UnpublishAsync`; TBL-002, TBL-004; `fk_audit_news_item` | CI — Suite NEWS-SYS; `an unpublish hides the item, keeps the row, appends one audit row and a repeat is a no-op` |
| TC-089 | **UC-006 main flow, A1 and A2.** The featured flag is set while another item is featured and the previous one is not cleared; or clearing the flag picks a replacement; or leaving none renders a banner | `0001_baseline` applied; two published items A and B; HR session | (a) `SetFeaturedAsync(A, true)`; (b) `SetFeaturedAsync(B, true)`; (c) `SetFeaturedAsync(B, false)` | (a) A featured, exactly one; (b) B featured and A cleared in the same action; (c) zero featured rows and `ListPublishedAsync(null).Featured` is null with no banner rendered | Pass: one featured after (a) and (b), zero after (c) and no banner. Fail: two featured, or a replacement chosen on clear | INT-004 `SetFeaturedAsync`, `ListPublishedAsync`; TBL-002 `trg_news_item_featured_clear` | CI — Suite NEWS-SYS; `setting the flag clears the previous one, clearing leaves none, and no banner renders` |
| TC-090 | **UC-008 main flow.** HR assigns a category from the directory entry and the link is not written, or the directory column and filter do not reflect it, or the export cell is not resolved, or no audit row names the worker | `0001_baseline` applied; the stand-in directory carries `a.ramirez`; no link row for her; HR session; the directory write counter at 0 | `AssignAsync('a.ramirez', Contractor)`; then `SearchAsync(category: Contractor)`; then `ExportMonthAsync` for a month in which she has a clocking; read TBL-004 | One link row `a.ramirez → Contractor`; her entry shows the category and is returned by the Contractor filter; the export row carries `WorkerCategory = Contractor`; exactly one `CategoryChanged` row names her AD user id; the directory's write counter is 0 | Pass: link written, filter and export reflect it, one audit row with its subject, zero writes to AD. Fail: no link, a stale filter, no audit row, or a write to the directory | INT-006 `AssignAsync`; INT-005 `SearchAsync`; INT-003 `ExportMonthAsync`; INT-008 `AppendAsync`; TBL-003, TBL-004 | CI — Suite CAT-SYS; `assigning a category writes the link, the column, the filter, the export cell and one audit row` |
| TC-091 | **UC-010 main flow.** The overview omits an employee or a day, drops an incomplete day, shows a `Corrected` state that disagrees with the export, or writes to the store | `0001_baseline` applied; base seed F1..F6; one corrected day; HR session | `MonthOverviewAsync(2026, 6)` | One row per employee per Madrid calendar date with at least one clocking; a day with no clocking produces no row; the incomplete day appears as incomplete for its own date; the corrected day shows `Corrected = Y` and the corrected times; TBL-001 and TBL-004 counts unchanged | Pass: the row set equals the expected set, the incomplete day is present, the corrected state agrees with the export, and nothing was written. Fail: a missing day, a wrong corrected state, or any write | INT-002 `MonthOverviewAsync`; CLS-007 ClockingReportPage | CI — Suite HR-SYS; `the overview lists one row per employee-day, shows the incomplete day, and writes nothing` |
| TC-092 | **UC-011 main flow and A6.** HR inserts the clock-out an employee forgot and the original is overwritten, the audit row carries no previous value or reason, or the day does not export `Corrected = Y` | `0001_baseline` applied; base seed F2 — `a.gomez`, 2026-06-23, ClockIn 08:02 only; HR session | `InsertAsync(a.gomez, 2026-06-23, ClockOut = 17:03, reason = 'Employee forgot to clock out — reported to HR')`; then `ExportMonthAsync(2026, 6)` and read TBL-004 | A new row is appended with `IsCorrection = true` and `SupersedesClockingId = null`; the original ClockIn row is byte-identical; exactly one `ClockingCorrected` row names the worker, the calendar date, the previous value and the reason; the 2026-06-23 export row reads `08:02, 17:03, 9.00, Y` | Pass: original unchanged, one audit row with value and reason, Corrected = Y with the corrected times. Fail: the original updated or deleted, a missing reason, or Corrected = N | INT-002 `InsertAsync`; INT-008 `AppendAsync`; INT-003 `ExportMonthAsync`; TBL-001, TBL-004 | CI — Suite HR-SYS; `an insertion appends a new fact, audits value and reason, and the day exports Corrected = Y` |
| TC-093 | **UC-011 A3, A4 and the correction-with-no-original exception.** HR tries to add a second pair on a day that already has a complete pair, or a pair crossing midnight, or a correction with no original to supersede — and is accepted | `0001_baseline` applied; a complete pair for `a.gomez` on 2026-06-26; a lone ClockIn on 2026-06-22 with no ClockOut; HR session | (a) `InsertAsync` a second pair on 2026-06-26; (b) `CorrectAsync` a ClockOut at 00:15 Madrid on 2026-06-27 against a 23:55 ClockIn on 2026-06-26; (c) `CorrectAsync` on a date with no clocking at all | Every call is refused, `Succeeded = false`, no clocking row and no audit row is written for any attempt | Pass: all three refused, zero rows and zero audit rows. Fail: any attempt accepted | INT-002 `CorrectAsync` / `InsertAsync`; TBL-001 `trg_clocking_record_guard`, `ux_clocking_root` | CI — Suite HR-SYS; `a second pair, a pair across midnight and a correction with no original are all refused and write nothing` |
| TC-094 | **NFR-001 on the news view.** The news list load exceeds 3 s as the employee experiences it — no Test Case times this page | A deployed build on the corporate network; current Chrome and Edge on the workstation; a category holding 40 published items | Load the news view and apply a category filter; repeat across the three offices | Full page load from the browser's request to the page displayed and usable is under 3 s, including the rendered list and the banner | Pass: the measured span is under 3 s. Fail: 3 s or over — raised as a Change Request, never self-granted | The news view through the corporate browser | **Human measurement** on the corporate network (R010) |

#### TC-082 to TC-094 — where each case is read and what it must refuse

```plantuml
@startuml
title Portal — TC-082 to TC-093: one end-to-end case per use case, its asserted outcome and its refusal path

|Employee|
start
:TC-082 read the news list — published only, newest first,\nfeatured banner, four filter values, one-way reading (UC-002);
:TC-083 filter a category matching nothing — empty list; a fifth value refused (UC-002 A1, CON-021);

|HR Administrator|
:TC-084 publish an item — published, one NewsPublished audit row, visible to employees;
:TC-085 publish featured while another is featured — previous cleared in the same action (UC-003 A1);
:TC-086 edit a typo — same identity, one NewsEdited row; an unpublished item is not republished (UC-004 A4);
:TC-087 edit with a fifth category or an empty title — refused, content kept, no audit row (UC-004 A3);
:TC-088 unpublish — hidden, row kept, one NewsUnpublished row, a repeat writes none (UC-005 A3);
:TC-089 set the featured flag — previous cleared; clear it — no banner, no replacement chosen (UC-006 A1, A2);
:TC-090 assign a worker category — link row, filter, export cell, one CategoryChanged row, zero writes to AD (UC-008);
:TC-091 open the clocking overview — one row per employee-day, the incomplete day present, nothing written (UC-010);
:TC-092 insert the missing clock-out with a reason — new fact, original untouched,\none ClockingCorrected row with value and reason, export Corrected = Y (UC-011, A6);
:TC-093 a second pair, a pair across midnight, a correction with no original — all refused,\nzero rows, zero audit rows (UC-011 A3, A4, exception);
stop

legend right
  TC-082..TC-089 — the news family, Construction C-2
  TC-090..TC-093 — the category write, the overview and the correction, Construction C-3
  TC-094 — NFR-001 on the news view, human-measured on the corporate network (R010)
  Every case names the assertion that decides its verdict; the Tester
  writes and runs it in the iteration that lands the screen.
endlegend
@enduml
```

### Test procedures and suite membership

**The procedure every case follows.** Each case is written Arrange-Act-Assert against the interface point it names: arrange the fixture the case states and the stand-in bindings (an ephemeral PostgreSQL 18 with `deploy/sql/0001_baseline.sql` applied, the stand-in directory the gateway binds to over TCP, the stand-in OIDC issuer with the two claim sets and the short-expiry session, the Node 22 page-script harness); act through the named interface operation, endpoint or injected clock; assert the expected outcome at the named interface point, and assert that a refused path wrote nothing. **A refusal branch asserts the store is unchanged as well as the answer** — TC-095, TC-097, TC-098, TC-099 and TC-101 exist for exactly that. A case whose precondition is absent fails the run or is reported skipped — never a silent return (Development Case, Issue #18). Where the case is human-measured (TC-043, TC-044, TC-054, TC-094) the procedure is the human round on the corporate network and no CI suite claims it.

```plantuml
@startuml
title Portal — test suite structure: suites by component and level, the cases each carries and the stand-in each binds

skinparam componentStyle rectangle

package "Acceptance — human measurement on the corporate network (R010)" as ACC {
  component "Suite ACC-HUMAN — Acceptance — re-measured per release\nTC-043, TC-044, TC-054, TC-094" as S_ACC
}

package "System — the composed host over an ephemeral PostgreSQL 18 and the stand-ins" as SYS {
  component "Suite CLOCK-SYS — System — COMP-002, CLS-002, CLS-011\nTC-001 to TC-005, TC-009, TC-047 to TC-050, TC-067 to TC-070" as S_CLK
  component "Suite DIR-SYS — System — COMP-006, CLS-004\nTC-012, TC-013, TC-016 to TC-019" as S_DIR
  component "Suite EXPORT-SYS — System — COMP-004, CLS-007, CLS-016\nTC-020 to TC-032, TC-056, TC-057" as S_EXP
  component "Suite NEWS-SYS — System — COMP-005, CLS-003, CLS-005, CLS-006\nTC-071, TC-077, TC-078, TC-079, TC-082 to TC-089,\nTC-095 to TC-103" as S_NEWS
  component "Suite CAT-SYS — System — COMP-007, CLS-004\nTC-074, TC-080, TC-090" as S_CAT
  component "Suite HR-SYS — System — COMP-003, CLS-007\nTC-075, TC-076, TC-091 to TC-093" as S_HR
  component "Suite NAV-SYS — System — the navigation map\nTC-045" as S_NAV
}

package "Integration — an ephemeral PostgreSQL 18 and the directory over TCP" as INT {
  component "Suite CLOCK-STORE — Integration — TBL-001\nTC-006 to TC-008, TC-033, TC-034, TC-036, TC-037,\nTC-060 to TC-066" as S_STORE
  component "Suite DIR-WIRE — Integration — COMP-010\nTC-014, TC-015, TC-051" as S_WIRE
  component "Suite NEWS-STORE — Integration — TBL-002, TBL-004\nTC-035, TC-040, TC-058, TC-072, TC-073" as S_NSTORE
  component "Suite CAT-STORE — Integration — TBL-003\nTC-059" as S_CSTORE
}

package "Unit — domain rules, page models and handlers" as UNIT {
  component "Suite CLOCK-UNIT — Unit — INT-001 rules\nTC-010, TC-011" as S_UCLK
  component "Suite EXPORT-UNIT — Unit — CLS-016\nTC-021, TC-022, TC-052, TC-053" as S_UEXP
  component "Suite AUTH-UNIT — Unit — COMP-008\nTC-038, TC-039, TC-055" as S_UAUTH
  component "Suite UI-UNIT — Unit — boundary classes, CON-019\nTC-041, TC-042, TC-046, TC-081" as S_UUI
}

package "Stand-ins and harnesses — CON-017" as HAR {
  component "Ephemeral PostgreSQL 18\n0001_baseline applied" as H_DB
  component "Stand-in directory over TCP\nread, search and write counters" as H_LDAP
  component "Stand-in OIDC issuer\ntwo claim sets, a short-expiry session" as H_OIDC
  component "Page-script harness — Node 22\nstub DOM, localStorage, fetch, virtual clock" as H_JS
}

S_CLK --> H_OIDC
S_CLK --> H_JS
S_CLK --> H_DB
S_DIR --> H_LDAP
S_DIR --> H_OIDC
S_EXP --> H_DB
S_EXP --> H_LDAP
S_NEWS --> H_OIDC
S_NEWS --> H_DB
S_CAT --> H_OIDC
S_CAT --> H_LDAP
S_HR --> H_OIDC
S_NAV --> H_OIDC
S_STORE --> H_DB
S_WIRE --> H_LDAP
S_NSTORE --> H_DB
S_CSTORE --> H_DB
S_UCLK --> H_DB
S_UEXP --> H_DB
S_UAUTH --> H_OIDC
S_UUI --> H_OIDC

note bottom of ACC
  Acceptance evidence is a human round on the corporate network (R010) —
  no CI suite claims it.
end note
note right of S_NEWS
  Every CI suite is a regression suite: it re-runs on every iteration build
  and reports a verdict per case. TC-043, TC-044, TC-054 and TC-094 are
  re-measured per release.
end note
note bottom of HAR
  A stand-in is a service the real adapter binds to over its protocol,
  never an in-process object that replaces it (R001, R008, CON-017).
end note
@enduml
```

**Suite and level of each case designed in Construction iteration 1.** Regression is mandatory for every case from its creation: each is tagged with the suite it belongs to, its level, and the component under test.

| TC | Suite | Level | Component under test | Regression |
|---|---|---|---|---|
| TC-069 | CLOCK-SYS | System | COMP-002, CLS-011, COMP-008 | yes — re-runs every iteration build |
| TC-070 | CLOCK-SYS | System | CLS-002, COMP-002 | yes |
| TC-071 | NEWS-SYS | System | COMP-005, CLS-003 | yes — lands with C-2 |
| TC-072 | NEWS-STORE | Integration | COMP-005, TBL-002 | yes — lands with C-2 |
| TC-073 | NEWS-SYS | System | COMP-005, TBL-002 | yes — lands with C-2 |
| TC-074 | CAT-SYS | System | COMP-007, COMP-009 | yes — lands with C-3 |
| TC-075 | HR-SYS | System | COMP-003 | yes — lands with C-3 |
| TC-076 | HR-SYS | System | COMP-003, CLS-007 | yes — lands with C-3 |
| TC-077 | NEWS-SYS | System | COMP-005, COMP-009 | yes — lands with C-2 |
| TC-078 | NEWS-SYS | System | COMP-005 | yes — lands with C-2 |
| TC-079 | NEWS-SYS | System | CLS-003 | yes — lands with C-2 |
| TC-080 | CAT-SYS | System | COMP-007, COMP-010 | yes — lands with C-3 |
| TC-081 | UI-UNIT | Unit | CLS-002..CLS-008 | yes |
| TC-082 | NEWS-SYS | System | COMP-005, CLS-003 | yes — lands with C-2 |
| TC-083 | NEWS-SYS | System | COMP-005, CLS-003 | yes — lands with C-2 |
| TC-084 | NEWS-SYS | System | COMP-005, COMP-009 | yes — lands with C-2 |
| TC-085 | NEWS-SYS | System | COMP-005, TBL-002 | yes — lands with C-2 |
| TC-086 | NEWS-SYS | System | COMP-005, COMP-009 | yes — lands with C-2 |
| TC-087 | NEWS-SYS | System | COMP-005 | yes — lands with C-2 |
| TC-088 | NEWS-SYS | System | COMP-005, COMP-009 | yes — lands with C-2 |
| TC-089 | NEWS-SYS | System | COMP-005, TBL-002 | yes — lands with C-2 |
| TC-090 | CAT-SYS | System | COMP-007, COMP-004 | yes — lands with C-3 |
| TC-091 | HR-SYS | System | COMP-003, CLS-007 | yes — lands with C-3 |
| TC-092 | HR-SYS | System | COMP-003, COMP-009, COMP-004 | yes — lands with C-3 |
| TC-093 | HR-SYS | System | COMP-003, TBL-001 | yes — lands with C-3 |
| TC-094 | ACC-HUMAN | Acceptance | CLS-003 | re-measured per release |

**The assertions the Tester writes for the Construction iteration 1 cases.** Each case names the assertion that decides its verdict; this is the list the Tester materializes under `tests/`, one assertion per case, and no coverage claim counts a case whose assertion does not exist.

| TC | The assertion to write |
|---|---|
| TC-069 | `POST /api/clocking/press` under an authenticated principal with no sAMAccountName claim answers 401 with the session-ended message and writes no row; the page-script harness answers the 401 with a cleared pending press, zero timers and no report-to-HR notice |
| TC-070 | `ClockingModel.LoadAsync` at an injected clock of 2026-06-30 22:30:00Z calls `CurrentMonthHistoryAsync('a.gomez', 2026, 7)` — the Europe/Madrid month — and renders the 1 July clocking |
| TC-071 | `ListPublishedAsync` never returns the unpublished item; a direct read by its identifier returns nothing or refuses |
| TC-072 | Two concurrent `SetFeaturedAsync` on the ephemeral PostgreSQL 18 leave `count(is_featured) = 1` |
| TC-073 | `UnpublishAsync` on the featured item leaves zero featured rows, promotes nothing, and keeps the row and its audit rows |
| TC-074 | `ClearAsync` removes the link row, keeps the directory entry and the export row with a blank category, and appends one `CategoryChanged` row naming the worker |
| TC-075 | Three `MonthOverviewAsync` reads leave TBL-001 and TBL-004 row counts unchanged |
| TC-076 | `MonthOverviewAsync(2026, 6)` lists 2026-06-23 as incomplete for its own date |
| TC-077 | `EditAsync` on a published item appends one `NewsEdited` row naming it; `EditAsync` on an unpublished item is refused with zero rows |
| TC-078 | At an injected clock past every item's date, `ListPublishedAsync` returns `Featured = null` with no HR flag set |
| TC-079 | With the portal unreachable the news view renders the no-connection state, shows zero items and writes nothing local |
| TC-080 | After `AssignAsync` and `ClearAsync`, the stand-in directory's write counter is 0 |
| TC-081 | Every rendered screen's tokens, layout and 40px control geometry equal the declaration in `docs/inputs/employee-portal-design.html` |
| TC-082 | `ListPublishedAsync(null)` returns the published items newest first with the featured one as the banner and the unpublished one absent, and no write control renders |
| TC-083 | A category filter matching nothing returns the empty list over exactly the four declared values; a fifth value is refused as a filter |
| TC-084 | `PublishAsync` stores the item and appends one `NewsPublished` row carrying the actor, the timestamp and `subject_news_item_id`; a fifth category is refused with no row and no audit row |
| TC-085 | A featured `PublishAsync` leaves `count(is_featured) = 1` with the new item featured |
| TC-086 | `EditAsync` keeps the item identity, appends one `NewsEdited` row, and refuses an unpublished item |
| TC-087 | `EditAsync` with a fifth category or an empty title is refused, leaves the content unchanged and appends no audit row |
| TC-088 | `UnpublishAsync` hides the item, keeps its row and its `NewsPublished` row, appends one `NewsUnpublished` row; a repeat writes none |
| TC-089 | `SetFeaturedAsync` clears the previous item in the same action; clearing the flag leaves zero featured and no banner |
| TC-090 | `AssignAsync` writes the link, the directory filter and the export cell, appends one `CategoryChanged` row, and issues zero directory writes |
| TC-091 | `MonthOverviewAsync` returns one row per employee-day, lists the incomplete day, shows `Corrected = Y` for the corrected day, and writes nothing |
| TC-092 | `InsertAsync` appends a correction row, leaves the original byte-identical, appends one `ClockingCorrected` row with value and reason, and the export reads `Corrected = Y` |
| TC-093 | A second pair, a pair across midnight and a correction with no original are each refused with `Succeeded = false`, zero clocking rows and zero audit rows |
| TC-094 | Human round: the news view loads in under 3 s including the rendered list and the banner, in current Chrome and Edge, across the three offices |

**Suite and level of each case designed in Construction iteration 2.** Regression is mandatory for every case from its creation: each is tagged with the suite it belongs to, its level, and the component under test.

| TC | Suite | Level | Component under test | Regression |
|---|---|---|---|---|
| TC-095 | NEWS-SYS | System | COMP-005, COMP-009 | yes — lands with C-2 |
| TC-096 | NEWS-SYS | System | COMP-005, COMP-009, COMP-008 | yes — lands with C-2 |
| TC-097 | NEWS-SYS | System | COMP-005, TBL-002 | yes — lands with C-2 |
| TC-098 | NEWS-SYS | System | COMP-005 | yes — lands with C-2 |
| TC-099 | NEWS-SYS | System | COMP-005, TBL-002 | yes — lands with C-2 |
| TC-100 | NEWS-SYS | System | COMP-005, CLS-003 | yes — lands with C-2 |
| TC-101 | NEWS-SYS | System | COMP-005, COMP-009 | yes — lands with C-2 |
| TC-102 | NEWS-SYS | System | COMP-005, COMP-008 | yes — lands with C-2 |
| TC-103 | NEWS-SYS | System | COMP-005, COMP-009 | yes — lands with C-2 |

**The assertions the Tester writes for the Construction iteration 2 cases.**

| TC | The assertion to write |
|---|---|
| TC-095 | With the audit insert made to fail inside the transaction, `PublishAsync`, `EditAsync` and `UnpublishAsync` each leave the item row unchanged and zero audit rows; with the hook disarmed each commits exactly one audit row |
| TC-096 | Every audit row of a publish, an edit and an unpublish carries `actor_account` equal to the session account, and no value supplied by the request appears in any audit column |
| TC-097 | A featured publish carrying a fifth category is refused, leaves the previously featured item featured, and appends no audit row |
| TC-098 | `UnpublishAsync` on an identifier naming no row, and on an already-unpublished item, is refused with the TBL-002 and TBL-004 counts unchanged |
| TC-099 | A featured edit carrying a fifth category is refused; neither item's flag changes and no audit row is appended |
| TC-100 | The featured banner renders exactly once and keeps showing the flagged item under a category filter whose list excludes it |
| TC-101 | The audit row for a repeat unpublish, an empty-title edit and a fifth-category edit does not exist; exactly one `NewsUnpublished` row exists for the one change that occurred |
| TC-102 | All four news writes are refused for an employee session and the unpublish is refused for an ended session, with the store byte-identical afterwards |
| TC-103 | Filtering TBL-004 by `subject_news_item_id` for one item returns three rows — `NewsPublished` by `l.gomez`, `NewsEdited` by `c.mendez`, `NewsUnpublished` by `l.gomez` — each with its own timestamp and subject |

**Suite membership of the earlier cases** — carried unchanged, restated here so the Tester has one place to read it: CLOCK-SYS holds TC-001..TC-005, TC-009, TC-047..TC-050, TC-067..TC-070; DIR-SYS holds TC-012, TC-013, TC-016..TC-019; EXPORT-SYS holds TC-020..TC-032, TC-056, TC-057; NEWS-SYS holds TC-071, TC-077, TC-078, TC-079, TC-082..TC-089, TC-095..TC-103; CAT-SYS holds TC-074, TC-080, TC-090; HR-SYS holds TC-075, TC-076, TC-091..TC-093; CLOCK-STORE holds TC-006..TC-008, TC-033, TC-034, TC-036, TC-037, TC-060..TC-066; DIR-WIRE holds TC-014, TC-015, TC-051; NEWS-STORE holds TC-035, TC-040, TC-058, TC-072, TC-073; CLOCK-UNIT holds TC-010, TC-011; EXPORT-UNIT holds TC-021, TC-022, TC-052, TC-053; AUTH-UNIT holds TC-038, TC-039, TC-055; UI-UNIT holds TC-041, TC-042, TC-046, TC-081; NAV-SYS holds TC-045; ACC-HUMAN holds TC-043, TC-044, TC-054, TC-094; CAT-STORE holds TC-059.

### Test Execution Findings — Construction iteration 1

**Smoke gate.** The declared build `.github/workflows/ci.yml` is green at `iteration/C1` — CI run 50816295162 at commit e546217c, success — so detailed testing proceeded. One ref is read for every verdict below; no verdict is restated from an earlier run.

| Ref | Run | Commit | State |
|---|---|---|---|
| `iteration/C1` | 50816295162 | e546217c | success — `build` and `test` both pass; the ephemeral PostgreSQL 18 service with the migration-apply step, the Node 22 runtime and the loopback stand-in directory all execute |

**What the ref carries.** `src/Portal.Web/Program.cs` composing the four modules over one host file (`AddIdentityModule`, `AddDirectoryModule`, `AddClockingModule`, `AddExportModule`); `src/Portal.Api/Clocking` (`ClockingService`, `ClockingPressHandler`, `ClockingStatus`), `Directory` (`DirectorySearchService`), `Export` (`ClockingReportExporter`), `Identity` (`PortalAuthorizer`), `Category` (`WorkerCategoryService`); `src/Portal.Infrastructure/Persistence` (`NpgsqlClockingRepository`, `NpgsqlCategoryRepository`) and `AdDirectory` (`LdapDirectoryGateway`); `src/Portal.Web/Pages` (`Clocking`, `Directory`, `HrClocking/Report`, `Index`) and `wwwroot/js/clocking-retry.js`. The test tree: ten unit suites, `PostgresStoreIntegrationTests` and `LdapDirectoryGatewayWireTests`, the schema suite, the Node script harness and its runner.

**What is not on the ref.** No correction service (INT-002 `CorrectAsync` / `InsertAsync` / `MonthOverviewAsync`), no audit writer (INT-008), no category assignment path (UC-008), no news path (UC-002..UC-006). `Portal.Web.Tests` carries one landing-route test only.

```plantuml
@startuml
title Portal — Construction C-1 test execution: smoke gate, ref selection and the verdict path taken per Test Case

start
:Read the build state of iteration/C1 — CI run 50816295162 at e546217c, success;
note right
  The pipeline read is the declared build .github/workflows/ci.yml;
  the unit suites, the store-integration suite against the ephemeral
  PostgreSQL 18, the LDAP wire suite and the Node 22 script harness
  all execute in it.
end note

if (green on the ref read?) then (yes)
  :Smoke passed — detailed testing proceeds;
else (no)
  :Stop — raise a blocker change request;
  stop
endif

:Read the test tree at iteration/C1 — the unit suites, the store
integration suite, the LDAP wire suite and the script harness;

repeat
  :Take one Test Case in scope — the cases of UC-001, UC-007 and UC-009,
  and the mechanism cases TC-033..TC-046 and TC-058..TC-068;
  if (does an assertion at this ref drive the case's boundary?) then (yes)
    if (does the expected outcome hold in the CI-green run?) then (yes)
      :Record Pass against run 50816295162;
    else (no)
      :Record Fail — and raise a change request for the cause;
    endif
  else (no)
    if (does part of the case carry an executed passed assertion?) then (yes)
      :Record Partial — name the passed sub-assertions
      and the unexercised remainder;
    else (no)
      :Record Blocked — name the cause and the change request that carries it;
    endif
  endif
repeat while (another Test Case in scope?) is (yes) not (no)

:Write the per-case verdicts into Test Execution Findings;
stop

legend right
  A Partial never counts as a Pass. A case whose evidence is a human
  measurement on the corporate network is Not run (Risk List R010).
  TC-071..TC-094 belong to the eight use cases Construction C-2 and C-3
  build: Designed, not executed — not a verdict of this iteration.
endlegend
@enduml
```

**Verdict — per Test Case at CI run 50816295162, `iteration/C1` at e546217c.**

| Test Cases | Verdict | What decides it | Defect |
|---|---|---|---|
| TC-001 | **Pass** | Client half: `The_press_is_held_in_localStorage_and_confirmed_with_the_Madrid_time` and `An_offline_press_is_retried_with_the_same_key_and_the_same_press_timestamp` execute the page script in the Node harness and assert the press held at the press time with a 36-character key and the confirmation `Recorded at 08:02 (Europe/Madrid)`. Server half: `First_press_is_stored_with_the_client_timestamp_and_the_key`, `A_retry_with_a_later_receipt_time_still_reports_the_press_time_and_writes_nothing` and `Two_posts_carrying_the_same_idempotency_key_leave_exactly_one_row_and_return_it` — the last against the ephemeral PostgreSQL 18 — assert one row and a stored `pressed_at_utc` equal to the press time, not the receipt time | — |
| TC-003 | **Pass** | `The_retry_window_expires_to_the_report_it_to_HR_message` runs the virtual clock past 300 s and asserts the message `The clocking could not be sent within 5 minutes. Report it to HR.`, the pending press cleared, zero timers remaining and no further fetch | — |
| TC-004, TC-005 | **Pass** | `A_clock_out_after_a_clock_in_is_stored_and_completes_the_day`, `Today_status_reports_an_open_day_before_the_clock_out`, `A_second_clock_in_on_the_same_calendar_date_is_refused_and_writes_nothing`, `A_day_with_no_clocking_renders_the_Clock_In_button`, `An_open_day_renders_the_Clock_Out_button`, `A_completed_day_renders_no_button_at_all`, `A_press_is_recorded_against_the_account_in_the_session`; the store half is TC-033 | — |
| TC-012, TC-014, TC-015, TC-016, TC-017, TC-018 | **Pass** | `LdapDirectoryGatewayWireTests` binds the gateway to `StandInLdapServer` over TCP (`server.BindCount >= 1`, `LastBindAccount`, `LastBaseDn`) and returns the populated entry and the entry whose `title` and `telephoneNumber` are absent with both fields null; `DirectorySearch_over_the_gateway_joins_the_category_and_keeps_the_empty_attributes_empty`; `Search_with_a_category_filter_excludes_an_entry_that_has_no_category`, `Search_with_a_category_filter_that_matches_nothing_returns_an_empty_list`; `The_directory_markup_renders_the_seven_columns_of_the_colleague_row` | — |
| TC-020, TC-021, TC-022, TC-023, TC-024, TC-025, TC-027, TC-029, TC-030, TC-032 | **Pass** | `The_header_is_the_eight_declared_columns_in_order`, `ClockIn_and_ClockOut_are_Madrid_local_HH_mm_without_seconds`, `Date_is_written_ISO_8601`, `HoursWorked_is_two_decimals_from_the_recorded_times_not_the_minute_rounded_values` (9.03 against the rounded 9.02), `One_row_per_employee_per_day_with_at_least_one_clocking_and_none_for_a_day_without_one`, `A_missing_clock_out_exports_empty_ClockOut_and_HoursWorked_and_the_row_is_still_exported`, `WorkerCategory_is_empty_when_no_link_exists_and_the_declared_text_when_it_does`, `An_empty_month_returns_the_header_only_and_reads_no_directory`, `The_export_reads_the_directory_for_the_accounts_and_uses_the_AD_name`, `When_the_directory_is_unreachable_the_export_fails_and_produces_no_file` | — |
| TC-033 | **Pass** | `A_second_effective_row_for_the_same_employee_date_and_kind_raises_from_the_store_ux_clocking_root` fires `ux_clocking_root` on the ephemeral PostgreSQL 18, translates the 23505 to `ClockingRuleViolationException` and asserts the row count stays 1 | — |
| TC-056 | **Pass** | `A_report_request_with_a_malformed_month_reference_refuses_inline_and_reads_nothing` over six `[InlineData]` pairs (0/0, 0/3, 2026/0, 2026/13, -1/6, 10000/6) asserts `MonthRefused = true`, `Refused = false`, `spy.Calls == 0`; `The_export_action_refuses_a_malformed_month_reference_inline_and_never_calls_the_exporter` asserts the same on the export action | — |
| TC-057 | **Pass** | The restated expectation is produced: an absent month is refused inline and no month is preselected. `A_report_request_with_a_malformed_month_reference_refuses_inline_and_reads_nothing` carries `[InlineData(0, 0)]` — no year and no month — and asserts `MonthRefused = true`, `Refused = false`, equality of the untouched `Year`/`Month` pair and `spy.Calls == 0`; `ReportSessionRefusalTests` asserts `MonthRefused` is false when the session or the HR level refuses first, so the refusal states are separated; `ReportModel` carries no default-month path to resolve from a clock | — |
| TC-048, TC-050 | **Pass** | `A_pending_press_restored_on_the_next_page_load_is_delivered_with_the_same_key_and_timestamp` seeds the held press, reloads the page and asserts one fetch carrying the original key and `pressedAtUtc`, the queue cleared and the confirmation shown. `A_permanent_4xx_refusal_is_not_retried_and_clears_the_pending_press` answers 409 and asserts one fetch only, zero timers, the queue cleared and the server message shown once; `A_5xx_answer_is_retried_within_the_same_window` asserts the opposite class | — |
| TC-002 | **Partial** | Pass: `A_second_row_with_the_same_idempotency_key_raises_from_the_store_ux_clocking_idempotency_key` and `Two_posts_carrying_the_same_idempotency_key_leave_exactly_one_row_and_return_it` fire the index on PostgreSQL 18; `A_repeated_key_answers_the_stored_row_and_writes_nothing` and `A_retry_with_the_same_key_is_answered_200_as_a_duplicate_and_writes_nothing` at the handler. Blocked: the concurrent race runs only against the in-process `RacingPressRepository`; no HTTP client POSTs the endpoint | Issue #15 |
| TC-006, TC-007, TC-008 | **Partial** | Pass at the service: `A_clock_out_without_a_clock_in_on_that_date_is_refused`, `The_calendar_date_is_the_Madrid_date_of_the_press_not_the_UTC_date`, `Today_status_reports_a_day_with_no_clocking_as_open`. Blocked: `trg_clocking_record_guard` has never fired — no insert reaches its branches | Issue #19 |
| TC-009 | **Partial** | Pass: `Current_month_history_returns_only_the_callers_own_rows_of_that_month`, `The_history_shows_the_callers_own_clockings_with_Madrid_times`. Blocked: the HR-corrected day is not asserted — no correction service exists on the ref | Issue #15 |
| TC-010 | **Partial** | Pass: `The_press_path_touches_only_the_clocking_family_and_writes_no_audit_row`. Blocked: no audit row count is read from `TBL-004` — no audit writer exists on the ref | Issue #15 |
| TC-013 | **Partial** | Pass: `ReadEmployeesAsync_sends_the_department_and_office_criteria_in_the_LDAP_filter_over_the_wire`, `BuildFilter_with_department_and_office_pushes_both_into_the_filter`. Blocked: no assertion compares the returned set with the expected set per criterion | Issue #28 |
| TC-019 | **Partial** | Pass: `ReadEmployeesAsync_when_the_directory_is_unreachable_raises_DirectoryReadUnavailableException`, `Search_when_the_directory_is_unreachable_raises_DirectoryReadUnavailable_and_caches_nothing`, `A_failed_directory_read_shows_no_connection_and_returns_no_entries`. Blocked: no test changes a directory attribute between two reads | Issue #28 |
| TC-026 | **Partial** | Pass over a fixture: `Corrected_is_Y_when_HR_corrected_or_inserted_a_clocking_of_the_day_and_N_otherwise`, `The_effective_row_of_a_supersession_chain_is_exported_and_the_original_is_not`. Blocked: the case's input is HR's insertion through INT-002, absent from the ref | Issue #15 |
| TC-028 | **Partial** | Pass over a fixture: `The_month_window_includes_the_first_and_the_last_day_and_excludes_another_month`. Blocked: the window is applied by the fixture repository; `NpgsqlClockingRepository`'s month read is not asserted against PostgreSQL 18 | Issue #6 |
| TC-037 | **Partial** | Pass on `clocking_record`: `The_application_role_holds_no_UPDATE_and_no_DELETE_on_clocking_record`. Blocked on `audit_record`: no assertion reads its privileges | Issue #19 |
| TC-038 | **Partial** | Pass: `RequireHr_refuses_a_non_HR_caller_server_side`, `The_export_action_is_refused_for_an_employee_and_writes_no_file`, `A_press_with_no_authenticated_session_is_refused`, `The_export_action_refuses_an_employee_inline_and_calls_no_exporter`, `An_authenticated_caller_outside_the_HR_group_renders_the_HR_only_refusal_and_not_the_session_expired_state`. Blocked: four of the five named operations do not exist on the ref, and no route-level check exercises the HTTP pipeline | Issue #15 |
| TC-046 | **Partial** | Pass: `The_page_markup_references_one_script_and_one_clocking_button` asserts one `<script` in `Clocking.cshtml`; `The_script_is_a_page_level_script_with_no_client_framework` asserts no `import`, `require(`, framework name or `pushState`. The only script under `wwwroot/js` is `clocking-retry.js` and `ClockingRetryScriptHarnessTests` executes it. Blocked: `Directory.cshtml`, `Report.cshtml` and `Index.cshtml` are not enumerated by an assertion | Issue #28 |
| TC-047 | **Partial** | Pass: the harness executes the 4xx refusal class — a 409 clears the queue, zero timers, the server message shown. Blocked: no scenario drives a 401 session expiry and none asserts zero rows for the key after it | Issue #35 |
| TC-051 | **Partial** | Pass as a pure function: `EscapeAssertionValue_escapes_the_RFC4515_special_characters` for parentheses, asterisk and backslash. Blocked: no search carrying a metacharacter is driven over the wire | Issue #28 |
| TC-052 | **Partial** | Pass: `A_full_name_carrying_a_comma_is_quoted`. Blocked: a quote inside a name and a CSV-reader round-trip of the eight fields are not asserted | Issue #28 |
| TC-055 | **Partial** | Pass at the component: `A_press_with_no_authenticated_session_is_refused`, `An_unauthenticated_principal_is_answered_401_and_writes_no_row`, `ResolveCaller_refuses_an_unauthenticated_principal`, `ResolveCaller_refuses_a_session_without_an_account_claim`. Blocked: no assertion drives an unauthenticated GET over the composed HTTP pipeline | Issue #15 |
| TC-069 | **Partial** | Pass at the server end: `An_authenticated_session_with_no_account_claim_is_answered_401_and_writes_no_row` asserts status 401, `SessionEndedMessage` and zero rows; `A_press_with_no_authenticated_session_is_refused`; and the script's 4xx branch is executed by `A_permanent_4xx_refusal_is_not_retried_and_clears_the_pending_press`. Blocked: no harness scenario answers a **401** — the executed 4xx scenario answers 409 only | Issue #41 |
| TC-070 | **Partial** | Pass for the mechanism: `ClockingModel.LoadAsync` resolves `ClockingDay.ResolveCalendarDate(_time.GetUtcNow())` and `The_history_shows_the_callers_own_clockings_with_Madrid_times` asserts the caller's own 2026-06-22 row at 08:02. Blocked: no assertion injects 2026-06-30T22:30:00Z and reads the `(year, month)` pair the page passes to `CurrentMonthHistoryAsync` — the boundary is not driven | Issue #40 |
| TC-011, TC-041, TC-042, TC-045, TC-049, TC-053 | **Blocked** | No assertion exists at the ref for any of these six boundaries — the mechanisms are present and no test drives them | Issue #28 |
| TC-031, TC-036, TC-039, TC-066 | **Blocked** | No correction service (INT-002), no audit writer (INT-008) and no category assignment path on the ref | Issue #15 |
| TC-034, TC-035, TC-040, TC-058 to TC-065 | **Blocked** | No insert reaches any of these constraints at the ref; `BaselineSchemaTests` matches them as SQL text only | Issues #17, #19 |
| TC-067, TC-068 | **Blocked** | Designed in Elaboration iteration 4 and not scripted: the harness carries no scenario that signs a second employee in on the held press, nor one that submits a client clock away from the server's own | Issue #35 |
| TC-043, TC-044, TC-054 | **Not run** | Evidence source is human measurement on the corporate network (R010); no deployed build exists. `Clocking_press_answers_within_the_NFR001_one_second_budget` measures the server-side engineering target against a stand-in store and is not NFR-001's measure | — |
| TC-071 to TC-081, TC-082 to TC-093 | **Designed, not executed** | The eight use cases Construction C-2 and C-3 build — no news component, no category assignment path, no HR oversight view on this ref. Not a verdict of this iteration and not a defect: the screen the case names is not this iteration's increment | — |
| TC-094 | **Designed, not executed** | NFR-001 on the news view — a human measurement on the corporate network (R010) whose screen lands with Construction C-2 | — |

**Defects raised in this execution.** Each carries the canonical labels (`change-request`, `cr:logged`, `nature:defect`, and its severity); priority is the Change Control Manager's.

| Issue | Defect | Severity | Test Cases it decides |
|---|---|---|---|
| Issue #40 | TC-070's Madrid month-boundary assertion is not driven — the month the employee's own history resolves is never read at the 22:30Z-on-30-June instant | major | TC-070 (Partial) |
| Issue #41 | The 401 answer on the clocking POST has no script-harness scenario — TC-069's client half is asserted only by the 4xx class a 409 exercises | minor | TC-069 (Partial) |

**Defects of earlier executions — what `iteration/C1` at e546217c shows.**

| Issue | Defect | Observation on the ref |
|---|---|---|
| Issue #34 | TC-057's designed expectation superseded by UC-009 A8 | cleared — the case is restated to the refusal and reaches Pass; `ReportModel` carries no default month |
| Issue #27 | The HR report page defaulted a malformed month | corrected — `ClockingDay.IsCalendarMonth` refuses every malformed pair inline before any exporter call; TC-056 Pass |
| Issue #5 | `clocking-retry.js` asserted by substring, never executed | the Node 22 harness executes the script and CI provisions Node 22 — TC-001, TC-003, TC-048, TC-050 Pass. The vehicle's merge is the ledger's |
| Issue #7 | The LDAP gateway never binds to a directory | the wire read binds over TCP on loopback and the empty-attribute entry returns empty — TC-014, TC-015 Pass |
| Issue #8 | CI provisions no PostgreSQL 18 and no stand-in directory | the PostgreSQL 18 service, the migration-apply step and the Node 22 runtime are on the workflow; the stand-in directory is started on loopback by the suite |
| Issue #28 | Twelve designed boundaries carry no assertion | persists — TC-013, TC-019, TC-046, TC-051, TC-052 Partial; TC-011, TC-041, TC-042, TC-045, TC-049, TC-053 Blocked |
| Issue #17, Issue #19 | The remaining baseline constraints never fire | persists — `PostgresStoreIntegrationTests` still asserts only `ux_clocking_idempotency_key`, `ux_clocking_root` and the `clocking_record` privilege trio |
| Issue #18 | A run without the store reports green | persists — `if (admin is null) return;` stands in every `[Fact]` of `PostgresStoreIntegrationTests`. The current CI exports `PORTAL_TEST_POSTGRES`, so the assertions did execute in run 50816295162 |
| Issue #15 | The three mechanism vehicles refused at merge on the shared composition root | the three subsystems are on `iteration/C1`; the correction service, the audit writer and the HR overview are still absent |
| Issue #35 | Three AC-005 client boundaries the script harness does not drive | persists — TC-047 Partial; TC-067, TC-068 Blocked; the harness still carries six scenarios |
| Issue #6 | COMP-004 CSV export contract | the contract half passes; the store-side month read is still unasserted against PostgreSQL 18 |

**What this execution claims.** Twenty-five Test Cases pass at CI run 50816295162 on `iteration/C1` at e546217c: the AC-005 page script held in localStorage and retried for five minutes with the same key and timestamp, the press stored with the client timestamp, the pair and the refusal of a second effective row, `ux_clocking_root` firing on a live PostgreSQL 18, the LDAP read over the wire with the empty-attribute entry, the CSV export contract in its eight columns with Madrid times and empty-never-zero, and the report page's inline refusal of a malformed **and** an absent month (TC-056, TC-057). No Test Case fails. Nineteen are Partial and twenty-three Blocked, each naming the change request that carries its cause; three are Not run as human measurements (R010); twenty-four are designed and not executed — TC-071..TC-093 for Construction C-2 and C-3, TC-094 for the human round.

**What moves a case out of Partial or Blocked.** TC-069 needs a 401 harness scenario (Issue #41) and TC-070 needs the month-boundary assertion (Issue #40). TC-047, TC-067 and TC-068 need the three harness scenarios (Issue #35). TC-006, TC-007, TC-008, TC-034, TC-035, TC-037, TC-040 and TC-058 to TC-065 need the store constraints fired (Issues #17, #19). TC-009, TC-010, TC-026, TC-031, TC-036, TC-038, TC-039, TC-055 and TC-066 need the correction service, the audit writer and the composed HTTP pipeline (Issue #15). TC-011, TC-013, TC-019, TC-041, TC-042, TC-045, TC-046, TC-049, TC-051, TC-052 and TC-053 need the assertions Issue #28 names. TC-028 needs the month read asserted against PostgreSQL 18 (Issue #6). TC-071 to TC-093 land with Construction C-2 and C-3; TC-043, TC-044, TC-054 and TC-094 close in the human round (R010).

### Regression — the prior verdicts re-read at `iteration/C1`

**The regression set.** Every Test Case that carried a verdict at CI run 50773104620 on `iteration/E3` at a67c82ca — the twenty-four Pass, the one Fail, the seventeen Partial, the twenty-three Blocked and the three Not run — was re-read at CI run 50816295162 on `iteration/C1` at e546217c. No verdict is carried forward from the earlier run: each is read from the assertion at the construction ref.

**Verdict — what moved.**

| Prior verdict | Cases | At `iteration/C1` | Observation |
|---|---|---|---|
| Pass (24) | TC-001, TC-003, TC-004, TC-005, TC-012, TC-014 to TC-018, TC-020 to TC-025, TC-027, TC-029 to TC-030, TC-032, TC-033, TC-048, TC-050, TC-056 | **24 still Pass** | no regression — every assertion that passed at the Elaboration ref is present and passes at the Construction ref |
| Fail (1) | TC-057 | **Pass** | the restatement on Issue #34 is satisfied: an absent month is refused inline, no month preselected, zero exporter calls |
| Partial (17) | TC-002, TC-006, TC-007, TC-008, TC-009, TC-010, TC-013, TC-019, TC-026, TC-028, TC-037, TC-038, TC-046, TC-047, TC-051, TC-052, TC-055 | **17 still Partial** | the same sub-assertion passes and the same remainder is unexercised; the change request behind each is unchanged (Issues #6, #15, #17, #19, #28, #35) |
| Blocked (23) | TC-011, TC-031, TC-034 to TC-036, TC-039 to TC-042, TC-045, TC-049, TC-053, TC-058 to TC-068 | **23 still Blocked** | the same cause each; no constraint fired and no absent component landed on this ref |
| Not run (3) | TC-043, TC-044, TC-054 | **3 still Not run** | human measurement on the corporate network (R010); no deployed build exists |

**Newly executed.** TC-069 and TC-070 — designed in Construction iteration 1 and Blocked as Designed in the Elaboration record — are executed here for the first time and reach **Partial**: the mechanism each names is exercised at the ref and the boundary each case's assertion names is not driven. Issue #41 (TC-069) and Issue #40 (TC-070) carry the remainder.

```plantuml
@startuml
title Portal — Construction C-1 regression: the Elaboration verdicts re-read at iteration/C1, and what moved

skinparam classAttributeIconSize 0

class "Elaboration E-4 — CI run 50773104620\niteration/E3 at a67c82ca" as E3 {
  pass : 24
  fail : 1 — TC-057 (Issue 34)
  partial : 17
  blocked : 23
  not run : 3
  designed : TC-069..TC-094
}

class "Construction C-1 — CI run 50816295162\niteration/C1 at e546217c" as C1 {
  pass : 25
  fail : 0
  partial : 19
  blocked : 23
  not run : 3
  designed : 24 — TC-071..TC-094
}

class "What moved" as MOVED {
  TC-057 : Fail -> Pass — the restated expectation is produced;
  an absent month is refused inline and no month is preselected
  TC-069, TC-070 : Designed -> Partial — the mechanism is
  exercised; the boundary each case names is not driven
  the 24 prior Pass cases : re-executed at the new ref — all still Pass
  the 17 prior Partial cases : unchanged, same change request each
  the 23 prior Blocked cases : unchanged, same change request each
  the 3 Not run cases : unchanged — human measurement (R010)
}

class "Prior PASS — re-executed at iteration/C1" as PRIORPASS {
  cases : TC-001, TC-003, TC-004, TC-005, TC-012, TC-014, TC-015, TC-016,
  TC-017, TC-018, TC-020, TC-021, TC-022, TC-023, TC-024, TC-025, TC-027,
  TC-029, TC-030, TC-032, TC-033, TC-048, TC-050, TC-056
  verdict : 24 of 24 still Pass — no regression
}

E3 --> C1 : re-run of the whole C-1 regression set
E3 --> MOVED
C1 --> MOVED
MOVED --> PRIORPASS

note bottom of MOVED
  Every case that passed at the Elaboration ref passes at the
  Construction ref: no regression. TC-057's Fail is cleared. Two new
  defects were raised (Issue 40, Issue 41) on cases that could not
  reach Pass for want of an assertion, not for want of the mechanism.
end note
@enduml
```

### Defect pattern analysis

**The 65 executed non-Pass verdicts of the catalog group into four patterns and three single cases.** The defect ledger is the SCM issue tracker; each pattern below is stated for the Tester or the Implementer to file against the component it names. A pattern is a root cause carrying more than one verdict; the severity is the consequence the stakeholder bears, not the count of cases.

| Pattern | Severity | Cases it carries | Component it concentrates in | Triggering condition | What closes it |
|---|---|---|---|---|---|
| **P-1 — an invariant the store holds and no assertion has ever fired** | Major | 15 — 11 Blocked (TC-034, TC-035, TC-040, TC-058 to TC-065) and 4 Partial (TC-006, TC-007, TC-008, TC-037) | TBL-001..TBL-004; `deploy/sql/0001_baseline.sql` — the CHECKs, the two foreign keys, `ux_clocking_supersedes`, `ux_news_item_featured`, `trg_news_item_featured_clear` and `trg_clocking_record_guard` | any write path that reaches the store outside the one service that also checks the rule in C# — the correction and insertion path of UC-011 and the news write path of UC-002..UC-006 are exactly such paths | Issues #17, #19 — the assertion that makes each constraint fire on the ephemeral PostgreSQL 18 |
| **P-2 — a designed boundary with no assertion** | Major | 14 — 8 Blocked (TC-011, TC-041, TC-042, TC-045, TC-049, TC-053, TC-067, TC-068) and 6 Partial (TC-013, TC-019, TC-046, TC-047, TC-051, TC-052) | the unit suites, the integration project and the script harness | any of the named boundaries regresses and the run stays green, because nothing drives it — the accessibility baseline (NFR-008), the UI language (NFR-009), the absent screens, the DST transition day and the three AC-005 client boundaries among them | Issues #28, #35 |
| **P-3 — a mechanism the build does not carry** | Major | 10 — 4 Blocked (TC-031, TC-036, TC-039, TC-066) and 6 Partial (TC-002, TC-009, TC-010, TC-026, TC-038, TC-055) | COMP-003 HR Clocking Operations (INT-002), COMP-009 Audit Trail (INT-008), COMP-007 Worker Category (INT-006), and the composed HTTP pipeline | a use case read as covered because its mechanism cases stand in the catalog and its screen is read as built; and the concurrent duplicate race, the anonymous route and the employee on an HR-only route asserted only at a component rather than over the composed pipeline | Issue #15 — the three branches merged over the one composition root |
| **P-4 — the iteration's increment has no code on any ref** | Major | 23 — the whole news family: TC-071, TC-072, TC-073, TC-077, TC-078, TC-079, TC-082, TC-083, TC-084, TC-085, TC-086, TC-087, TC-088, TC-089, TC-095, TC-096, TC-097, TC-098, TC-099, TC-100, TC-101, TC-102, TC-103 | COMP-005 News Service (INT-004), COMP-009 Audit Trail (INT-008), CLS-003 News view and the HR news page — none exists in `src/Portal.Api`, `src/Portal.Web/Pages` or `tests/` on the refs read | a case registered for a use case whose screen the iteration was to land is counted as coverage while no assertion can be run at all — five of the eleven declared use cases carry no executed evidence of any kind, and the featured-at-most-one invariant of CON-003 has no code path on which to hold | Issue #45 — the news increment landed on an iteration ref with a CI run at it |

**Three single cases carry no pattern and are not waived for it.** TC-028 (Issue #6 — the store-side month read applied by a fixture repository rather than by the SQL the build ships), TC-069 (Issue #41 — the 401 answer has no script-harness scenario) and TC-070 (Issue #40 — the Madrid month boundary is not driven). Each is one assertion away from its verdict and names its own change request.

**The three Not run cases are not a defect.** TC-043, TC-044 and TC-054 are the human measurement on the corporate network (R010); no CI suite claims them. The ten designed cases belong to the three use cases Construction C-3 builds (TC-074, TC-075, TC-076, TC-080, TC-081, TC-090, TC-091, TC-092, TC-093) and to the human round (TC-094).

**P-1 sits on a second exposure that decides whether a green run is evidence.** `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` holds five `[Fact]`s: the migration applies and its four tables exist, `ux_clocking_idempotency_key` fires, `ux_clocking_root` fires, two posts carrying one key leave one row, and `portal_app` holds no UPDATE or DELETE on `clocking_record`. Those five are the whole store evidence the suite can produce, and each opens with `if (admin is null) return;` on `PORTAL_TEST_POSTGRES` (Issue #18). The consequence to weigh is not the count of unproven constraints — it is that the constraint set is the last place a rule can be true when every code path above it agrees, and no case in this catalog has yet made one of them fire.

**Why P-1 outranks P-2 and P-3 on this project's own values.** The stakeholder's export is a payroll input (FR-009) and the audit trail is the compliance record (NFR-003): a rule broken only in the store is a row exported as fact and read by HR as true, with no screen to show it. P-2 and P-3 fail visibly on a screen or refuse a path a stakeholder relies on; P-1 is the silent class. P-4 is the loudest of the four — a whole use case that cannot be exercised — and its consequence is bounded by visibility: nobody reads a news item the portal never rendered.

```plantuml
@startuml
title Portal — defect pattern analysis: from the verdicts of record to the pattern, its consequence and its closer

start

:Read the per-case verdicts — Test Execution Findings, Construction iteration 1
and Construction iteration 2;

:Group the non-Pass verdicts by the change request that carries each cause;

if (does one cause carry more than one case?) then (yes)
  :Name it a pattern — P-1 to P-4 — and record every case it carries;
else (no)
  :Record the single case against its own cause —
  TC-028, TC-069, TC-070;
endif

if (does the pattern lie in code the iteration was to land?) then (yes)
  :P-4 — the increment is on no ref;
  :the five news use cases carry no executed evidence of any kind;
  :Major — total and visible;
else (no)
  :P-1 to P-3 — the code exists and the proof does not;
  :P-1 is the silent class — the store holds the rule
  and no assertion has fired it;
endif

if (does a pattern touch a verdict already recorded Pass?) then (yes)
  :Re-read the Pass set for the same exposure;
  :no Pass verdict is withdrawn;
else (no)
  :The Pass set is unaffected;
endif

:Record the ideas the execution surfaced —
the store suite's silent return, the constraint set
a second write path will meet;

:Hand each pattern to the Tester or the Implementer —
the defect ledger is the SCM issue tracker and
no second ledger is kept here;

stop

legend right
  A pattern is a root cause carrying more than one Test Case verdict.
  Severity is the consequence the stakeholder bears, not the count of cases.
  The cases that are Not run — TC-043, TC-044, TC-054 — are the human round
  on the corporate network (R010), not a defect.
endlegend
@enduml
```

**Quality against the four dimensions, weighted by the stakeholder who owns each threshold.**

```plantuml
@startuml
title Portal — quality dimension assessment: the four dimensions against the executed evidence and the increment that is on no ref

skinparam classAttributeIconSize 0

package "The four dimensions, weighted by the stakeholder who owns the threshold" as DIM {

  class "Functionality" as FUNC {
    declared : FR-001, FR-007, FR-009, FR-002 to FR-006;
    CON-005, CON-006, CON-008, CON-009, CON-021
    executed : the press pair, the day rule at the service, the LDAP read
    over the wire, the eight-column contract, the month-reference refusal
    not executed : the five news use cases have no component, page or test
    on any ref; 15 store-invariant cases never fired; 14 assertion gaps
    standing : Partial
  }

  class "Reliability" as REL {
    declared : AC-005, CON-001, CON-002, CON-003, NFR-004, NFR-005
    executed : the hold, the client timestamp and the idempotency key;
    ux_clocking_root and ux_clocking_idempotency_key fired on PostgreSQL 18
    not executed : trg_clocking_record_guard never fired; the 5-minute
    window measured on a virtual clock only; the featured-at-most-one
    invariant asserted in the store and never exercised in code
    standing : Partial
  }

  class "Performance" as PERF {
    declared : NFR-001, NFR-002
    executed : none — no deployed build exists
    not executed : TC-043, TC-044, TC-054 Not run — the human round (R010);
    TC-094 designed for the news view
    standing : Not assessed
  }

  class "Usability" as USA {
    declared : NFR-006, NFR-008, NFR-009, AC-003
    executed : none
    not executed : TC-041 and TC-042 Blocked — no assertion exists at the ref;
    TC-081 designed; the human round not run
    standing : Not assessed
  }
}

class "Assessment of record\nCI run 50816295162, iteration/C1 at e546217c" as ASMT {
  verdicts : 25 Pass, 0 Fail, 19 Partial, 23 Blocked, 3 Not run
  the increment of this iteration : the 23 news-family cases,
  read Blocked by the Construction iteration 2 execution
  per-case verdicts : Test Execution Findings
}

FUNC --> ASMT : the contract half carries 25 Pass
REL --> ASMT : the AC-005 mechanism is the strongest executed evidence
PERF --> ASMT : no measurement exists to assess
USA --> ASMT : zero executed coverage

note bottom of REL
  CON-001, CON-002 and CON-003 are proven in C# and not in the store. A second
  write path — the correction service of UC-011, which C-3 builds — meets no
  constraint that has ever fired (Issue 19), and the featured invariant has no
  code path to hold on any ref (Issue 45).
end note
note bottom of USA
  The weakest dimension. NFR-008 (AA contrast, visible focus, 40px targets,
  keyboard operability) and NFR-009 (English UI, two actors) are both declared
  and neither carries an assertion at the ref — TC-041 and TC-042 are Blocked
  under Issue 28. Usability is the dimension a stakeholder weighs on first
  contact (STK-004) and it has no executed evidence of any kind.
end note
note bottom of PERF
  Not a defect: NFR-001's threshold is a human measurement on the corporate
  network (R010) and no deployed build exists. It is recorded Not assessed so
  no reader takes the server-side latency suite as NFR-001's evidence.
end note
@enduml
```

**Regression risk for the next cycle.** The 24 cases that passed at the Elaboration ref were re-executed at `iteration/C1` and all still pass; TC-057 moved from Fail to Pass on its restatement. Three changes drive the next cycle's risk. The Issue #18 remediation turns a silent return into a failure, so the store suite's five assertions become the only thing between a green run and a reported-skipped one the moment the store variable is absent. The Issue #15 merge puts four modules over one composition root, which touches every case that reads an endpoint rather than a component. And the news increment (Issue #45) adds a whole component family whose 23 cases have never executed: they can neither regress nor pass until a build carries them, so the first run of that family is a first execution, not a regression. The C-1 execution set — TC-001..TC-040, TC-047..TC-057, TC-069 and TC-070 — re-runs in full on every iteration build, and the ten designed cases enter it as the screens they name land.

### TC-095 to TC-103 — the nine news-family Coverage Gaps rows converted into Test Cases

Construction C-2 delivers the news family — UC-002..UC-006. Each case below converts one numbered row of the Coverage Gaps ledger and keeps its number; rows 22 to 30 were exposed by the Construction C-1 test execution. Each hunts a failure no registered case hunts: the one-transaction rule that binds a news change to its audit row and the actor that row must name, the featured invariant on the refusal paths of CON-003, the banner under an active filter, the second and the unknown-item unpublish, the audit row a refusal must not write, the employee session and the ended session on a news write, and the trail of one item across two HR authors. None reads the base seed: each arranges its own datum.

**The verdict of this family is the Test Execution Findings' to state** — Construction iteration 2 read it against the refs that exist (Issue #45). The assertion each case names is the Tester's to write in the iteration that lands the screen.

| TC | The failure it targets | Precondition | Input data | Expected outcome | Pass/fail criterion | Interface point | Automation / evidence |
|---|---|---|---|---|---|---|---|
| TC-095 | **Gap row 22 — the one-transaction rule.** A news change commits while its audit row does not, so the item is published and the trail misses it; or an audit row attests a change that rolled back | `0001_baseline` applied; the ephemeral PostgreSQL 18; HR session on the stand-in OIDC issuer; a published item P; the news driver's audit-insert fault hook armed; TBL-002 and TBL-004 row counts read | (a) `PublishAsync` a new item with the audit insert made to fail inside the transaction; (b) `EditAsync(P, corrected title)` with the same fault; (c) `UnpublishAsync(P)` with the same fault | (a), (b) and (c) each fail as a whole: no `news_item` row is created or changed, no `audit_record` row exists for the attempt, and P is byte-identical afterwards; with the hook disarmed the same three calls each commit both the change and its one audit row | Pass: after each faulted call the item row is unchanged and zero audit rows exist for that event; the disarmed re-run commits exactly one. Fail: an edited item with no `NewsEdited` row, a published item with no `NewsPublished` row, or an audit row whose change rolled back | INT-004 `PublishAsync` / `EditAsync` / `UnpublishAsync`; INT-008 `AppendAsync`; TBL-002, TBL-004 | CI — Suite NEWS-SYS; `a news change whose audit insert fails rolls back as a whole and leaves no orphan audit row` |
| TC-096 | **Gap row 23 — the actor the audit row names.** The audit row's actor is taken from a value the request carries instead of the authenticated session, so HR attributes a change to another employee | `0001_baseline` applied; `l.gomez` holding an HR session; `m.torres` a directory entry but no HR claim; one published item P | `PublishAsync` and `EditAsync(P)` and `UnpublishAsync(P)` under the `l.gomez` session, each request body carrying `actorAccount = m.torres` and a header `X-Actor: m.torres`; then read TBL-004 directly | All three audit rows carry `actor_account = l.gomez`, the account of the session that performed the call; no value supplied by the request appears in any audit column | Pass: every `actor_account` equals the session account on all three rows. Fail: any row naming `m.torres`, or carrying a value the request supplied | INT-004; INT-008 `AppendAsync`; INT-007 `ResolveCallerAsync`; TBL-004 | CI — Suite NEWS-SYS; `the audit actor is the session account and never a value the request carries` |
| TC-097 | **Gap row 24 — a refusal that moves the banner.** A featured publish is refused by validation and the previously featured item is left un-featured, so a refused action changes what employees see | `0001_baseline` applied; item A published and featured; HR session; TBL-002 and TBL-004 state read | `PublishAsync({ title: 'New summer schedule', body: '…', date: 2026-06-20, category: 'Finance', feature: true })` — a fifth category, refused under CON-021 | The call is refused; no item is stored; no audit row is appended; A is still `IsFeatured = true` and `count(is_featured) = 1`; employees still see A as the banner | Pass: A still featured, zero new rows in either table, and the banner unchanged. Fail: A un-featured, or a featured row left by the refused publish | INT-004 `PublishAsync`; TBL-002 `ck_news_item_category`, `ux_news_item_featured`; CLS-003 News view | CI — Suite NEWS-SYS; `a refused featured publish leaves the previously featured item featured` |
| TC-098 | **Gap row 25 — an unpublish of an item that does not exist.** The call writes the store or appends a second audit row for an unknown item | `0001_baseline` applied; one published item A; HR session; the row counts of TBL-002 and TBL-004 read | `UnpublishAsync(999999)` on an identifier naming no `news_item` row; and a second call on an item already unpublished | Both calls are refused as an unknown or already-unpublished item; the row counts of TBL-002 and TBL-004 are unchanged; no row is created, updated or deleted | Pass: both refused and the counts unchanged. Fail: an `UPDATE` affecting zero rows reported as success with an audit row, or any row written | INT-004 `UnpublishAsync`; TBL-002, TBL-004 | CI — Suite NEWS-SYS; `unpublishing an unknown or already unpublished item writes nothing and audits nothing` |
| TC-099 | **Gap row 26 — a featured flag on a refused edit.** A featured flag set on an edit that fails the category validation leaves the flag set, or un-features the previously featured item | `0001_baseline` applied; item A published and featured; item B published and not featured; HR session; the TBL-002 and TBL-004 state read | `EditAsync(B, category: 'Finance', feature: true)` — a fifth category with the featured flag newly set on the same call | The edit is refused; B keeps its previous content and `IsFeatured = false`; A is still `IsFeatured = true`; no audit row is appended; `count(is_featured) = 1` | Pass: both items unchanged, A still the one banner, zero new audit rows. Fail: B featured, A un-featured, or an audit row for the refused edit | INT-004 `EditAsync`; TBL-002 `ck_news_item_category`, `ux_news_item_featured`, `trg_news_item_featured_clear` | CI — Suite NEWS-SYS; `a featured edit that fails the category validation changes no flag and audits nothing` |
| TC-100 | **Gap row 27 — the banner on the news view.** The featured item renders twice — once as the banner and once in the list — or a category filter hides the banner, or the banner shows an item the active filter excludes | `0001_baseline` applied; three published items dated 2026-06-15, 06-18, 06-20 of categories General, Events and HR; the 06-20 HR item featured; employee session | (a) `ListPublishedAsync(null)`; (b) `ListPublishedAsync('Events')` | (a) the featured item appears once as the banner and is not duplicated as a list row beyond the declared rendering, with three items total and nothing missing; (b) the banner still shows the featured item when one is flagged (FR-002), the list holds only the Events item, and the banner never shows an item the active filter's list excludes | Pass: the banner renders exactly once and shows the flagged item on both (a) and (b); (b)'s list is the Events set only. Fail: the banner duplicated in the list, no banner under a filter, or a banner naming an item the filter excluded | INT-004 `ListPublishedAsync`; CLS-003 News view | CI — Suite NEWS-SYS; `the featured banner renders once and survives a category filter` |
| TC-101 | **Gap row 28 — the audit row a refusal must not write.** An unpublish of an already-unpublished item, or a refused edit, leaves an audit row of its own, so the trail counts changes nobody made | `0001_baseline` applied; item A published with its `NewsPublished` row; HR session; the `audit_record` count and its `event` histogram read | (a) `UnpublishAsync(A)`; then `UnpublishAsync(A)` again; (b) `EditAsync(A, title: '')`; (c) `EditAsync(A, category: 'Finance')` | One `NewsUnpublished` row for (a); the second `UnpublishAsync` appends none; (b) and (c) each append none; the histogram of `audit_record.event` shows exactly one row per event that actually changed the record | Pass: exactly one `NewsUnpublished` row and zero rows for the repeat, the empty title and the fifth category. Fail: any audit row appended for a call that changed nothing | INT-004; INT-008; TBL-004 | CI — Suite NEWS-SYS, audit reader; `no audit row is written for an unpublish that changed nothing or an edit that was refused` |
| TC-102 | **Gap row 29 — a news write from the wrong or the ended session.** A publish, edit, unpublish or feature is reachable from an employee session; or an unpublish whose session ended mid-flight completes | `0001_baseline` applied; a published item A; an employee session without the HR group claim; a short-expiry HR session; the state of TBL-002 and TBL-004 read | (a) as the employee session: `PublishAsync`, `EditAsync(A)`, `UnpublishAsync(A)`, `SetFeaturedAsync(A, true)`; (b) as the HR session whose expiry elapses between the page load and the unpublish submit | (a) every call is refused server-side with the HR-only refusal; A is unchanged and no audit row is appended; (b) the unpublish is refused with the session-ended answer, A stays published, and no audit row is appended | Pass: every call refused with the store byte-identical afterwards. Fail: any write, or an audit row for a call with no session | INT-004; INT-007 `RequireHrAsync` / `ResolveCallerAsync`; TBL-002, TBL-004; the stand-in OIDC issuer | CI — Suite NEWS-SYS; `a news write is refused for an employee session and for an ended session, with nothing written` |
| TC-103 | **Gap row 30 — the trail of one item across two authors.** A publish, an edit and an unpublish of one item by different HR users do not each carry their own author, timestamp and subject, so the compliance record cannot answer who did what to that item | `0001_baseline` applied; `l.gomez` and a second HR user `c.mendez` each holding an HR session on the stand-in OIDC issuer; the audit count read | `l.gomez` publishes item P; `c.mendez` edits P's title; `l.gomez` unpublishes P; then read TBL-004 filtered by `subject_news_item_id = P` | Three rows exist for P — one `NewsPublished`, one `NewsEdited`, one `NewsUnpublished` — each with its own `actor_account` (`l.gomez`, `c.mendez`, `l.gomez` in that order), its own `occurred_at_utc` and `subject_news_item_id = P`; the rows are ordered and complete after P is hidden | Pass: three rows, each with the right author, a non-null timestamp and the item as subject. Fail: a missing row, a shared actor, a null subject, or rows lost when the item was unpublished | INT-004; INT-008 `AppendAsync`; TBL-004 `ck_audit_subject`, `fk_audit_news_item` | CI — Suite NEWS-SYS, audit reader; `one item published, edited and unpublished by two HR users carries three audit rows, each with its own author` |

#### TC-095 and TC-096 — the one-transaction rule and the actor of the audit row

```plantuml
@startuml
title TC-095 and TC-096 — one transaction for the news change and its audit row, and the actor the session names

participant "Driver — news driver\nHR session on the stand-in OIDC issuer" as DRV
participant "INT-004 NewsService\nCOMP-005" as NEWS
database "TBL-002 news_item" as DB
participant "INT-008 AuditTrail\nCOMP-009" as AUD
database "TBL-004 audit_record" as AUDB
participant "CLS-023 PortalAuthorizer\nINT-007 ResolveCallerAsync" as AUTH

== TC-096 — the actor is the session account, never a value the request carries ==
DRV -> NEWS : PublishAsync(body carrying actorAccount = m.torres,\nheader X-Actor = m.torres) under the l.gomez session
NEWS -> AUTH : ResolveCallerAsync(principal)
AUTH --> NEWS : l.gomez — the HR AD group claim
NEWS -> DB : insert the item — one transaction opens
NEWS -> AUD : AppendAsync(NewsPublished, actor = l.gomez, occurred_at)
AUD -> AUDB : one row — actor_account = l.gomez

== TC-095 — the audit insert is refused inside the transaction ==
DRV -> NEWS : EditAsync(P, corrected title)
NEWS -> DB : update the item row
NEWS -> AUD : AppendAsync(NewsEdited, ...)
AUD -> AUDB : the audit insert fails — privilege or constraint
AUDB --> AUD : error
AUD --> NEWS : exception
NEWS -> DB : ROLLBACK — the item row is as it was before the call
NEWS --> DRV : the call fails; no partial state

note over DB
  Pass: the item row is unchanged and no audit row exists for the attempt.
  Fail: an edited item with no NewsEdited row — the trail misses a change
  employees will read — or an audit row attesting a change that rolled back.
end note
note over AUDB
  Pass: every audit row of the three events names the session account.
  Fail: a row naming m.torres, the account the request supplied.
end note
@enduml
```

#### TC-098, TC-099 and TC-101 — the refusals that must write nothing

```plantuml
@startuml
title Portal — TC-098, TC-099 and TC-101: the refusal paths of the news family where nothing may be written

start

partition "TC-098 — an unpublish of an unknown or already-unpublished item" {
  :UnpublishAsync(999999) and a repeat UnpublishAsync on a hidden item;
  if (does either call write a row or append an audit row?) then (yes)
    :FAIL — a row created, updated or deleted, or a NewsUnpublished row
    for a change nobody made;
  else (no)
    :PASS — both refused, TBL-002 and TBL-004 counts unchanged;
  endif
}

partition "TC-099 — a featured flag on a refused edit" {
  :EditAsync(B, category = Finance, feature = true)
  while item A is the featured one;
  if (is B featured, or A left un-featured, or an audit row appended?) then (yes)
    :FAIL — a refused edit moved the banner (CON-003);
  else (no)
    :PASS — both items unchanged, A still the one banner, zero audit rows;
  endif
}

partition "TC-101 — the audit row a refusal must not write" {
  :the audit_record event histogram read before and after;
  :UnpublishAsync twice, EditAsync with an empty title, EditAsync with a fifth category;
  if (does any call append an audit row?) then (yes)
    :FAIL — the trail counts changes nobody made (NFR-003);
  else (no)
    :PASS — exactly one NewsUnpublished row for the one change that occurred;
  endif
}

stop

legend right
  CON-004: unpublishing hides, never deletes — no call here may delete the row.
  CON-003: at most one item featured at any moment, wherever the change comes from —
  a refused action is one of the "wherever" cases.
  NFR-003: the audit row attests a change that happened; a row for a refusal
  is a false attestation.
endlegend
@enduml
```

#### TC-097, TC-100, TC-102 and TC-103 — the banner, the session and the trail

```plantuml
@startuml
title Portal — TC-097, TC-100, TC-102 and TC-103: the banner's state under refusal and filter, the session that may write, and the trail of one item

rectangle "TC-097 — a refused featured publish leaves the banner where it was" as T97 {
  rectangle "seed: item A published and featured" as S97
  rectangle "PublishAsync(category = Finance, feature = true) — refused (CON-021)" as A97
  rectangle "pass: A still featured, count(is_featured) = 1, zero new audit rows" as P97
  rectangle "fail: A un-featured — a refused action moved the banner" as F97
}

rectangle "TC-100 — the banner and the list under a category filter" as T100 {
  rectangle "seed: three published items of General, Events, HR;\nthe HR one featured" as S100
  rectangle "ListPublishedAsync(null), then ListPublishedAsync(Events)" as A100
  rectangle "pass: the banner renders once on both reads; the filtered list is\nthe Events set only; no banner names an item the filter excluded" as P100
  rectangle "fail: the featured item rendered twice, no banner under a filter,\nor a banner for an excluded item" as F100
}

rectangle "TC-102 — the wrong session and the ended session" as T102 {
  rectangle "precondition: a published item A; an employee session;\na short-expiry HR session" as S102
  rectangle "(a) publish, edit, unpublish, feature as the employee session;\n(b) unpublish as the HR session that expired mid-flight" as A102
  rectangle "pass: every call refused server-side — HR-only refusal,\nand the session-ended answer; A byte-identical; zero audit rows" as P102
  rectangle "fail: any write, or an audit row for a call with no session" as F102
}

rectangle "TC-103 — the trail of one item across two authors" as T103 {
  rectangle "precondition: l.gomez and c.mendez both holding HR sessions" as S103
  rectangle "l.gomez publishes P; c.mendez edits P; l.gomez unpublishes P;\nthen TBL-004 read filtered by subject_news_item_id = P" as A103
  rectangle "pass: three rows — NewsPublished l.gomez, NewsEdited c.mendez,\nNewsUnpublished l.gomez — each with its own occurred_at_utc and subject" as P103
  rectangle "fail: a row missing, a shared actor, a null subject,\nor rows lost when the item was hidden (CON-004)" as F103
}

S97 --> A97
A97 --> P97
A97 --> F97
S100 --> A100
A100 --> P100
A100 --> F100
S102 --> A102
A102 --> P102
A102 --> F102
S103 --> A103
A103 --> P103
A103 --> F103

note bottom of T103
  NFR-003: who published, edited and unpublished each news item, with the item
  as the subject. A trail that cannot separate two authors of one item cannot
  answer which of them made the change a reader sees.
end note
@enduml
```

#### The news item as a test model

```plantuml
@startuml
title Portal — the news item as a test model: every declared state, the transition that reaches it and the Test Case that covers it (CON-003, CON-004, CON-021)

state "Draft — not reachable: HR publishes in one action (FR-003)" as Draft
state "Published, not featured" as Pub
state "Published, featured — the one banner" as Feat
state "Unpublished — hidden, row retained" as Unpub

[*] --> Pub : TC-084 publish with no feature flag — one NewsPublished audit row
[*] --> Feat : TC-084 publish with the feature flag — the previous featured item cleared in the same action

Pub --> Pub : TC-086 edit a typo — same identity, one NewsEdited row
Pub --> Feat : TC-089 set the flag — the previous featured item cleared in the same action
Feat --> Feat : TC-086 edit the featured item — the flag rides the edit's audit row
Feat --> Pub : TC-089 clear the flag — nothing promoted, no banner rendered
Pub --> Unpub : TC-088 unpublish — hidden, row kept, one NewsUnpublished row
Feat --> Unpub : TC-073 unpublish the featured item — flag cleared, nothing promoted
Unpub --> Unpub : TC-088 a second unpublish — no change, no second audit row
Unpub --> Unpub : TC-086 an edit of an unpublished item — refused, no audit row
Pub --> Pub : TC-087 an edit carrying a fifth category or an empty title — refused, content kept
Feat --> Feat : TC-096 a publish whose body supplies another actor — the audit row names the session account

note right of Feat
  CON-003: at most one item featured at any moment, wherever the
  change comes from — TC-072 asserts it in the store after two
  concurrent featuring actions; TC-035 asserts it after a direct
  insert and a direct update; TC-078 asserts no item is featured
  by a rule of the portal's own; TC-097 and TC-099 assert that a
  refused action does not move the banner.
end note
note bottom of Unpub
  CON-004: the record is never deleted — no transition leaves this
  state and no row leaves the table. There is no archive screen
  and no delete screen (TC-045). An unpublished item is unreachable
  by identifier as well as by list (TC-071).
end note
note bottom of Draft
  No draft state exists in the declared model: HR publishes in one
  action and an unpublished item is hidden, never a draft.
  A screen offering drafts would be a screen the declared scope
  excludes (TC-045).
end note
@enduml
```

### Test ideas — the news family (UC-002..UC-006)

Ranked by probability of failure times impact. Each idea names the TC-NNN that hunts it; an idea no TC-NNN hunts is a gap row under Coverage Gaps. The nine rows converted in this iteration now stand here with their cases.

| Rank | The idea — the failure it hunts | Boundary value | Expected result | Where it lands |
|---|---|---|---|---|
| 1 | A news change commits while its audit row does not | the audit insert made to fail inside the transaction, for a publish, an edit and an unpublish | the item row unchanged and zero audit rows for the attempt | TC-095 |
| 1 | Two items featured at once — the invariant held only in the form HR happens to use | two concurrent `SetFeaturedAsync`; a direct insert and a direct update setting the flag | `count(is_featured) = 1` after the write | TC-072, TC-035 |
| 1 | An item featured by a rule of the portal's own | an injected clock past every item's date, 40 published items | no item featured with HR having set no flag | TC-078 |
| 1 | The audit actor taken from the request instead of the session | a body and a header naming `m.torres` under the `l.gomez` session | every audit row names the session account | TC-096 |
| 1 | Unpublishing the featured item leaves the flag on, or promotes another item | the featured item unpublished | zero featured rows, nothing promoted, the row retained | TC-073 |
| 1 | An unpublished item reachable by its identifier or a direct URL | the unpublished item's id, on every news route | absent from every list and every direct read | TC-071 |
| 1 | The archive screen or the delete screen exists | every route, both sessions | neither exists, none reachable by URL | TC-045 |
| 1 | An audit row for a refusal — the trail counting changes nobody made | a repeat unpublish, an empty-title edit, a fifth-category edit | zero audit rows for the three | TC-101 |
| 1 | A news write reachable from an employee session, or from an ended session | the employee claim set; an HR session expiring mid-flight | every call refused, the store unchanged | TC-102 |
| 1 | The trail of one item cannot be separated by author | publish, edit, unpublish by two HR users | three rows, each with its own author, timestamp and subject | TC-103 |
| 1 | A published item carrying a category outside the four is stored | `news_category = 'Finance'` and `''` | the store CHECK refuses the insert | TC-058 |
| 2 | A refused featured publish un-features the previous item — a refusal moves the banner | a fifth-category publish with the feature flag set, while A is featured | A still featured, zero new rows | TC-097 |
| 2 | A featured flag on an edit that fails validation leaves the flag set | a fifth-category edit with the feature flag newly set | both items' flags unchanged, zero audit rows | TC-099 |
| 2 | A featured publish leaves two items featured | a featured publish while A is featured | `count(is_featured) = 1`, the new item featured | TC-085 |
| 2 | An edit creates a new item, or an unpublished item is edited back into view | an edit of a published item; an edit of an unpublished item | same identity, one audit row; the unpublished edit refused | TC-086, TC-077 |
| 2 | An edit carrying a fifth category is stored | `category = 'Finance'`; an empty title | refused, content kept, no audit row | TC-087 |
| 2 | An unpublish deletes the row, or a repeat unpublish audits again | two unpublishes of one item | row retained, exactly one audit row | TC-088, TC-098 |
| 2 | Setting the flag clears the previous one, clearing leaves none | set, set again on another, clear | one featured, then none, no banner on clear | TC-089 |
| 2 | The banner renders twice, or a filter hides it, or it names an excluded item | the featured item under a filter that excludes it | the banner renders once and survives the filter | TC-100 |
| 2 | The news list sorts oldest first, omits a published item or shows an unpublished one | three items of three categories, one unpublished | newest first, published only, the featured one as banner | TC-082 |
| 2 | A filter matching nothing errors or retains the previous list; a fifth filter value accepted | a filter with no match; `Finance` as a filter | empty list; a fifth value refused | TC-083 |
| 2 | A publish is not audited, or a fifth category is stored | a valid publish; a publish with `Finance` | one `NewsPublished` row with subject; fifth category refused | TC-084 |
| 2 | The news view serves a cached list while the network is down | the portal unreachable on a second read | the no-connection state, zero items, nothing stored locally | TC-079 |
| 2 | The news view load exceeds 3 s as the employee experiences it | browser request → page usable, 40 items | under 3 s | TC-094 |
| 3 | `Corrected`-style over-flagging: `IsFeatured` set on every item | a publish with no feature flag | `IsFeatured = false` | TC-084 |
| 3 | An edit of the featured item clears the flag as a side effect | an edit of the featured item's body | the flag survives the edit | TC-086 |
| 3 | An unpublished item rendered in the HR list as if published | the HR list over one published and one unpublished item | the unpublished row marked hidden to employees | TC-088 |

**Boundary values this group owns.** The featured count: zero, one, and the attempt to reach two — by a concurrent pair (TC-072), by a direct insert and a direct update (TC-035), by a featured publish (TC-085), by a featured edit (TC-089), and by a **refused** featured publish or edit (TC-097, TC-099). The category: the four declared values, a fifth (`Finance`), an empty string — on a publish (TC-084, TC-058), on an edit (TC-087) and on a refused featured edit (TC-099); as a filter value (TC-083). The unpublish cardinality: zero prior unpublishes, one, two (TC-088, TC-098, TC-101); an identifier that names no row (TC-098). The audit row count per event: exactly one for a change that occurred, zero for a refusal (TC-084, TC-086, TC-088, TC-101). The actor: the session account against a value supplied by the request (TC-096); two distinct authors on one item (TC-103). The transaction: the audit insert succeeding against failing (TC-095). The list size for the response-time measure: 40 items in one category (TC-094).

```plantuml
@startuml
title Portal — the news family's test ideas: the invariant each case holds and the boundary it drives

skinparam classAttributeIconSize 0

package "The invariant — CON-003 at most one featured, wherever the change comes from" as INV {
  class "count(is_featured) = 1 after every write" as ONE {
    by concurrency : TC-072
    by direct SQL : TC-035
    by featured publish : TC-085
    by featured edit : TC-089
    by refused publish : TC-097
    by refused edit : TC-099
  }
  class "count(is_featured) = 0 when HR leaves none" as ZERO {
    by clearing the flag : TC-089
    by unpublishing the featured item : TC-073
    by no HR flag at all : TC-078
    the banner does not render
  }
}

package "The audit trail — NFR-003, one row per change that occurred" as AUD {
  class "one row per event, zero for a refusal" as ROWS {
    publish : TC-084
    edit : TC-086, TC-077
    unpublish : TC-088
    refused or no-op : TC-098, TC-101
    the actor is the session account : TC-096
    one item across two authors : TC-103
    change and row share one transaction : TC-095
  }
}

package "The visibility contract — CON-004, hide never delete" as VIS {
  class "an unpublished item is unreachable" as HIDE {
    by list : TC-082
    by identifier : TC-071
    by an edit : TC-086
    no archive, no delete screen : TC-045
    the row is retained : TC-088
  }
}

note bottom of ONE
  CON-003 is a system invariant, not a form rule. Every path that can set the
  flag is a boundary: HR's publish, HR's edit, a direct write, two concurrent
  writes, and — the path a form-level rule misses — a write that is refused.
end note
note bottom of ROWS
  A row for a refusal is as much a defect as a missing row: it attests a change
  that did not happen. TC-095 is the only case that makes the audit insert fail
  inside the transaction, which is the only way SS-03's one-transaction rule is
  proven.
end note
@enduml
```

### Test Execution Findings — Construction iteration 2

**Build read.** `iteration/C2` carries no commit and no CI run: `scm_get_build_status(projectId, "iteration/C2")` answers "No CI/CD runs found for branch 'iteration/C2'" and `scm_get_repo_tree(projectId, "iteration/C2")` answers Not Found. The refs that exist and were read this execution: `main` at 9dd742cb, CI run 50782130326, success; `iteration/C1` at 766a61b2, CI run 50843845889, success. The C-1 increment is on `iteration/C1` and not on `main` (Issue #44).

**Entry check.** The iteration's increment — UC-002..UC-006 — has no code on either ref. On `main` (149 entries) and `iteration/C1` (151 entries) `src/Portal.Api/` carries five areas — Category, Clocking, Directory, Export, Identity — and no News area (no COMP-005, no COMP-009 audit writer); `src/Portal.Web/Pages/` carries Clocking, Directory, HrClocking/Report and Index, with no employee news view and no HR news page; `tests/` carries no news or audit suite. The iteration's 23 news-family Test Cases therefore have nothing to execute against and are **Blocked**: Issue #45.

**The carried set, re-read at `iteration/C1` 766a61b2.** The three files that carry the open change requests' boundaries are unchanged in content from the Construction C-1 execution read:

- `tests/scripts/clocking-retry.harness.mjs` (sha bad49819) drives six scenarios and none answers a 401 → TC-069 and TC-047 Partial, TC-067 and TC-068 Blocked (Issues #41, #35);
- `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` (sha fb394502) opens every `[Fact]` with `if (admin is null) return;` (Issue #18) and asserts only `ux_clocking_idempotency_key`, `ux_clocking_root` and the `clocking_record` privilege trio → TC-006, TC-007, TC-008, TC-037 Partial (Issues #17, #19);
- `tests/Portal.Tests/Unit/ClockingPageTests.cs` (sha 2f2dd100) fixes the injected clock at 2026-06-22T12:00:00Z and reads no `(year, month)` argument → TC-070 Partial (Issue #40);
- the eleven designed boundaries of Issue #28 stand as that Issue records them.

**What this execution could not change.** The change requests whose executor is the Tester — Issues #17, #18, #19, #28, #35, #40 and #41 — order assertions under `tests/`. This execution's tool surface reads the repository and the CI state, and files change requests; it writes no file into the repository, so those assertions are not materialized in this turn and the verdicts they would move stand as each Issue records them.

**The verdicts of this execution.** No case changes from Fail to Pass and none regresses: no new Fail is recorded. The C-1 verdicts stand — twenty-five Pass, none Fail, nineteen Partial, twenty-three Blocked, three Not run — and this execution adds twenty-three Blocked verdicts for the news family. Remaining designed and not executed: ten cases (nine for the use cases Construction C-3 builds, one for the human round).

```plantuml
@startuml
title Portal — Construction C-2 test execution: the entry check and the verdicts it yields

start

:Read the iteration scope (Iteration Plan, C-2)
— the increment is UC-002..UC-006, carried UC-001, UC-007, UC-009
— the catalog designs TC-071..TC-089 and TC-095..TC-103 for the news family;

:S2 smoke — scm_get_build_status on iteration/C2
— no CI/CD run found for branch iteration/C2
— scm_get_repo_tree on iteration/C2 returned Not Found;

if (does an iteration/C2 build exist?) then (no)
  :Read the refs that do exist
  main at 9dd742cb (run 50782130326, success)
  iteration/C1 at 766a61b2 (run 50843845889, success);

  :Enumerate both trees
  Portal.Api areas: Category, Clocking, Directory, Export, Identity
  Portal.Web pages: Clocking, Directory, HrClocking, Index
  tests: no news suite;

  :Verdict — the news family is Blocked
  no COMP-005 News component, no news page, no news test exists
  on either ref, so TC-071..TC-089, TC-095..TC-103 and the mechanism
  cases TC-035, TC-040, TC-058, TC-072 carry no code to execute;

  :File the change request — the C-2 increment is on no ref (Issue #45);
else (yes)
  :Run the news-family cases against the increment;
endif

:Read the assertions the open CRs order, at iteration/C1 766a61b2
  clocking-retry.harness.mjs (sha bad49819): six scenarios, none answering 401
   -> TC-069 Partial, TC-047 Partial, TC-067 and TC-068 Blocked (Issues #41, #35)
  PostgresStoreIntegrationTests.cs (sha fb394502): five [Fact]s, each with
  the silent return when PORTAL_TEST_POSTGRES is absent -> Issue #18
  ClockingPageTests.cs (sha 2f2dd100): injected clock fixed at 2026-06-22T12:00Z,
  no (year, month) assertion -> TC-070 Partial (Issue #40)
  PostgresStoreIntegrationTests.cs: only ux_clocking_idempotency_key,
  ux_clocking_root and the clocking_record trio asserted -> Issues #17, #19
  TC-011, TC-013, TC-019, TC-041, TC-042, TC-045, TC-046, TC-049, TC-051,
  TC-052, TC-053 still without their assertions -> Issue #28;

:Record the carried verdicts unchanged and the news-family verdicts Blocked;

:Regression — the carried C-1 set re-read at iteration/C1 766a61b2
run 50843845889 success, the same harness scenarios as the C-1 read,
no prior PASS case shows a regression at that ref;

stop

legend right
  No FAIL verdict is recorded this execution — a case that cannot run
  because its code does not exist is Blocked, not Failed.
  The one defect filed is the missing increment itself.
endlegend
@enduml
```

| Test Cases | Use case | Verdict | Cause |
|---|---|---|---|
| TC-071, TC-079, TC-082, TC-083, TC-100 | UC-002 Read Internal News | Blocked | no employee news view, no COMP-005 on any ref — Issue #45 |
| TC-084, TC-085 | UC-003 Publish News Item | Blocked | no publish screen, no news component, no audit writer — Issue #45 |
| TC-077, TC-086, TC-087, TC-095, TC-096, TC-103 | UC-004 Edit Published News Item | Blocked | no edit path, no audit writer — Issue #45 |
| TC-073, TC-088, TC-098 | UC-005 Unpublish News Item | Blocked | no unpublish path — Issue #45 |
| TC-072, TC-078, TC-089, TC-097, TC-099 | UC-006 Feature News Item | Blocked | no feature operation in code, no featured invariant to fire — Issue #45 |
| TC-101, TC-102 | UC-004, UC-005 | Blocked | no audit writer, no HR-only news write path — Issue #45 |
| TC-035 | UC-005, UC-006 (CON-003) | Blocked | `ux_news_item_featured` and `trg_news_item_featured_clear` never fired — Issue #17 |
| TC-040 | UC-003, UC-004 (NFR-003) | Blocked | `ck_audit_subject` never fired; no audit writer exists — Issues #17, #45 |
| TC-058 | UC-003 (CON-021) | Blocked | `ck_news_item_category` never fired — Issue #19 |
| TC-074, TC-075, TC-076, TC-080, TC-081, TC-090, TC-091, TC-092, TC-093 | UC-008, UC-010, UC-011 | Designed, not executed | Construction C-3's use cases — their screens do not exist |
| TC-094 | NFR-001 news view | Bound to the human round (R010) | human measurement on the corporate network; no CI suite claims it |

**Where each open verdict is tracked.** TC-069 → Issue #41; TC-047, TC-067, TC-068 → Issue #35; TC-070 → Issue #40; TC-006, TC-007, TC-008, TC-037 → Issues #17, #19 (and Issue #18 for the silent return); the eleven Issue #28 boundaries → Issue #28; the news family and the two audit rows above → Issue #45. TC-034 is Blocked on Issue #17 (the store case for the supersession chain, UC-011's, C-3).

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

### Fixture rows for the Construction iteration 1 Test Cases

The rows TC-069..TC-093 read. None is added to the shared base seed: each is applied by the case that names it, on a date or an item the base seed does not touch, so no earlier case's expectation moves. The news and category rows carry no date the clocking fixture uses.

| Fixture row | What it puts in the store, the directory or the session | Which cases read it |
|---|---|---|
| F20 | **not seeded** — applied inside TC-069: an authenticated session carrying no sAMAccountName claim, and a press with key `K1` at 2026-06-22 15:03:05Z | TC-069 |
| F21 | **not seeded** — applied inside TC-070: an injected clock reading 2026-06-30 22:30:00Z, and one clocking for `a.gomez` at that instant (Madrid 2026-07-01 00:30) | TC-070 |
| F22 | three published news items dated 2026-06-15 (General), 2026-06-18 (IT), 2026-06-20 (HR, featured), and one unpublished item (General) | TC-071, TC-079, TC-082, TC-083 |
| F23 | two published items A and B, neither featured | TC-072, TC-073, TC-089 |
| F24 | one published item P with a `NewsPublished` audit row, and one unpublished item U | TC-077, TC-086, TC-087, TC-088 |
| F25 | three published items dated 2026-06-01, 06-10 and 06-20, none featured, with an injected clock reading 2026-07-30 | TC-078 |
| F26 | `a.ramirez` in the stand-in directory with a `Contractor` link row, the directory write counter at 0, and one June clocking for her | TC-074, TC-080, TC-090 |
| F27 | the base seed F1..F6 plus one corrected day (F7 applied) for the overview | TC-075, TC-076, TC-091 |
| F28 | a lone ClockIn on 2026-06-22 for `a.gomez` with no clock-out, and a complete pair on 2026-06-26 | TC-092, TC-093 |
| F29 | a page-script harness scenario answering a 401 to a held press, with the virtual clock at the press instant | TC-069 |
| F30 | 40 published items in one category, for the news view load measurement | TC-094 |

**Test data rules these rows depend on.** An invented value is never a fixture value: a fifth category, an empty title, a malformed month reference and a refused pair are inputs whose expected outcome is the refusal. The news fixture dates are declared, not derived from a clock — TC-078 injects the clock instead, so a rule of the portal's own cannot be hidden by the test's own date. The directory write counter stands at 0 before TC-080 and TC-090 read it: the assertion is the count, not the absence of a code path.

### Fixture rows for the Construction iteration 2 Test Cases

The rows TC-095..TC-103 read. None is added to the shared news seed the Construction iteration 1 cases use (F22..F25): each case arranges its own datum on its own identifiers, so no earlier case's expectation moves and TC-082's list, TC-088's row counts and TC-089's featured state stay exactly as designed.

| Fixture row | What it puts in the store, the directory or the session | Which cases read it |
|---|---|---|
| F31 | **not seeded** — applied inside TC-095: the news driver's audit-insert fault hook, armed to make the `AppendAsync` call fail inside the transaction a news change opens, and disarmed for the control re-run | TC-095 |
| F32 | **not seeded** — applied inside TC-096: a request body carrying `actorAccount = m.torres` and a header `X-Actor: m.torres`, issued under the `l.gomez` HR session | TC-096 |
| F33 | one published item A, featured — the banner state the three refusal cases read | TC-097, TC-099 |
| F34 | **not seeded** — applied inside TC-098: `UnpublishAsync(999999)`, an identifier naming no `news_item` row | TC-098 |
| F35 | **not seeded** — applied inside TC-099: item B, published and not featured, edited with a fifth category and the feature flag newly set | TC-099 |
| F36 | three published items dated 2026-06-15 (General), 2026-06-18 (Events) and 2026-06-20 (HR, featured) — the banner under a filter that excludes it | TC-100 |
| F37 | **not seeded** — applied inside TC-101: the `audit_record` event histogram read before and after the three refused or no-op calls | TC-101 |
| F38 | **not seeded** — applied inside TC-102: an employee session without the HR group claim, and a short-expiry HR session whose expiry elapses between page load and submit | TC-102 |
| F39 | **not seeded** — applied inside TC-103: a second HR user `c.mendez` holding an HR session beside `l.gomez` | TC-103 |

**Test data rules these rows depend on.** A fifth category (`Finance`), an empty title, a request-supplied actor and an unknown identifier are inputs whose expected outcome is a refusal — never seeded as valid data. The audit-insert fault hook of TC-095 is a harness facility, not a store row: it exists because SS-03's one-transaction rule can only be proven by making the audit insert fail. The `audit_record` histogram is read before and after, because a count alone cannot tell an appended row from a replaced one.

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
| TC-069 | UC-001, FR-001, NFR-004, NFR-005, AC-005, INT-007 | Tests | — |
| TC-070 | UC-001, FR-001, CON-008, CLS-002, INT-001 | Tests | — |
| TC-071 | UC-002, FR-005, CON-004, INT-004 | Tests | — |
| TC-072 | UC-006, FR-006, CON-003, TBL-002 | Tests | — |
| TC-073 | UC-005, FR-005, CON-003, CON-004, INT-004 | Tests | — |
| TC-074 | UC-008, CON-005, CON-007, NFR-003, INT-006 | Tests | — |
| TC-075 | UC-010, FR-010, INT-002 | Tests | — |
| TC-076 | UC-010, FR-010, FR-009, INT-002 | Tests | — |
| TC-077 | UC-004, NFR-003, CON-004, INT-004 | Tests | — |
| TC-078 | UC-006, CON-003, INT-004 | Tests | — |
| TC-079 | UC-002, AC-005, CLS-003 | Tests | — |
| TC-080 | UC-008, CON-006, CON-007, INT-006 | Tests | — |
| TC-081 | CON-019, NFR-008 | Tests | — |
| TC-082 | UC-002, FR-002, CON-003, CON-004, CON-021 | Tests | — |
| TC-083 | UC-002, FR-002, CON-021 | Tests | — |
| TC-084 | UC-003, FR-003, NFR-003, CON-021, INT-004 | Tests | — |
| TC-085 | UC-003, FR-006, CON-003, INT-004 | Tests | — |
| TC-086 | UC-004, FR-004, NFR-003, CON-004, INT-004 | Tests | — |
| TC-087 | UC-004, FR-004, CON-021, INT-004 | Tests | — |
| TC-088 | UC-005, FR-005, NFR-003, CON-004, INT-004 | Tests | — |
| TC-089 | UC-006, FR-006, CON-003, INT-004 | Tests | — |
| TC-090 | UC-008, FR-008, NFR-003, CON-005, CON-007, INT-006 | Tests | — |
| TC-091 | UC-010, FR-010, CON-008, INT-002 | Tests | — |
| TC-092 | UC-011, FR-011, CON-002, NFR-003, INT-002 | Tests | — |
| TC-093 | UC-011, FR-011, CON-001, CON-002, INT-002 | Tests | — |
| TC-094 | NFR-001, UC-002, R006 | Tests | — |
| TC-095 | UC-003, UC-004, NFR-003, INT-004, INT-008, TBL-002, TBL-004 | Tests | — |
| TC-096 | UC-004, NFR-003, NFR-005, INT-004, INT-008, INT-007 | Tests | — |
| TC-097 | UC-006, CON-003, CON-021, INT-004, TBL-002 | Tests | — |
| TC-098 | UC-005, CON-004, INT-004, TBL-002 | Tests | — |
| TC-099 | UC-006, CON-003, CON-021, INT-004, TBL-002 | Tests | — |
| TC-100 | UC-002, FR-002, CON-003, CLS-003 | Tests | — |
| TC-101 | UC-004, UC-005, NFR-003, CON-004, TBL-004 | Tests | — |
| TC-102 | UC-005, NFR-005, NFR-004, INT-007, INT-004 | Tests | — |
| TC-103 | UC-003, UC-004, NFR-003, TBL-004, INT-008 | Tests | — |
