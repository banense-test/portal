## Document Control
- Phase: Construction
- Status: Draft — Construction iteration 2 evaluation
- Milestone Target: Initial Operational Capability (IOC) — not achieved
## Test Scope
### Evaluation Mission

**Purpose.** Two criteria decide this iteration: **EC-65** — executed results **on the head of `main`** for the AC-005 retry and duplicate-rejection path, the empty AD attribute over the wire and the CSV export contract, each a Pass or a Fail, never a Blocked verdict standing in for execution; and **EC-76** — the assertions Issues #17, #19, #28, #35, #40 and #41 name run on a live PostgreSQL 18 and against the CON-017 stand-ins, with Issue #18's silent return replaced by an explicit failure, so no designed boundary is left with no assertion. The C-2 increment — **the news family, UC-002..UC-006** — is the use-case scope the mission reads its evidence on.

**Objectives.**

| # | Objective | Met by |
|---|---|---|
| M1 | The increment's boundary is scoped once: the five news use cases UC-002..UC-006 with FR-002..FR-006, CON-003, CON-004, CON-021, NFR-003; and the carried UC-001, UC-007, UC-009 with FR-001, FR-007, FR-009, AC-005, CON-001, CON-002, CON-005, CON-006, CON-008, CON-009, NFR-001, NFR-005, NFR-008, NFR-009 | Scope of the test effort below |
| M2 | Every case the eight use cases own carries its verdict, read at a named ref, and the prior verdicts are re-executed rather than carried forward | Test types; the Test Case artifact owns each verdict |
| M3 | The mission is judged on declared thresholds only — EC-65, EC-75, EC-76 and the declared requirements — nothing set here | Acceptance thresholds below |
| M4 | Each testing risk is cited to its owner row with the test consequence stated | Testing Risks below |
| M5 | No result is claimed that was not executed, and the defect ledger stays the SCM issue tracker read live | Test Summary; Defects and Incidents |

**Scope of the test effort.** The increment: **UC-002 Read Internal News** (FR-002), **UC-003 Publish News Item** (FR-003), **UC-004 Edit Published News Item** (FR-004), **UC-005 Unpublish News Item** (FR-005), **UC-006 Feature News Item** (FR-006) — the cases TC-071..TC-073, TC-077..TC-079, TC-082..TC-089 and TC-095..TC-103, plus the mechanism cases TC-035, TC-040, TC-058 and TC-072. Carried to the head of `main`: **UC-001 Clock In and Clock Out** (FR-001), **UC-007 Search Employee Directory** (FR-007) and **UC-009 Export Monthly Clocking CSV** (FR-009) — the mechanism cases TC-033..TC-046, TC-058..TC-068 — and the regression set, every case that carried a verdict at the Construction C-1 execution, re-executed at this ref.

**Out of the test effort's scope.** The three use cases Construction C-3 builds — UC-008 Assign Worker Category, UC-010 View All Employees' Clockings, UC-011 Correct or Insert Clockings — whose cases TC-074..TC-076, TC-080, TC-081, TC-090..TC-093 stand designed and not executed against this iteration's increment. Human measurement on the corporate network (TC-043, TC-044, TC-054, TC-094) stays bound to the round that runs it (R010). Validation of the real Keycloak and Active Directory is Infrastructure's with HR (CON-017). PostgreSQL backup and restore is Infrastructure's existing practice (CON-020).

**Acceptable outcome of the Construction C-2 evaluation mission.** EC-65 met: a Pass or a Fail at the head of `main` for the AC-005 retry and duplicate-rejection path, the empty AD attribute over the wire and the CSV export contract; EC-76 met: every assertion the gap issues name executed on a live PostgreSQL 18 and against the stand-ins, and Issue #18's silent return replaced by an explicit failure; EC-75 met: the news family implemented, integrated and tested on the head, with CON-003 asserted at the store so the invariant holds wherever the change comes from. A green build is not a result; a verdict read at an iteration ref is not a verdict on the head; a Blocked verdict never stands in for execution.

### Testability — whether each declared item can be proven

```plantuml
@startuml
title Portal — testability: how a declared item becomes evidence

start

:Declared item — FR, NFR, AC or CON;

if (is the behaviour in the portal's own code and store?) then (yes)
  :Evidence from a Test Case executed by the team
  against the CON-017 stand-ins;
  if (does it depend on AD attribute data quality?) then (yes — R001)
    :The stand-in directory carries the declared cases,
    including entries with empty job title and extension;
  endif
  :Closable on the team's own evidence and the CI run;
else (no)
  if (is it measured by people or on the corporate network?) then (yes — NFR-001, NFR-007, AC-001..AC-005)
    :Evidence is human-measured on Infrastructure's estate;
    :Bound to Transition T-1 and recorded as queue time (R010);
    :The test effort supplies only the supporting Test Case;
  else (no — Infrastructure's practice or an external validation)
    :Not testable by the test effort;
    :Verified by inspection of the record:
    CON-015 CI never deploys, CON-020 backup,
    CON-017 real Keycloak and AD validation;
  endif
endif

stop
@enduml
```

| Evidence source | Items it closes | Who produces the evidence |
|---|---|---|
| Test Case executed by the team, against the CON-017 stand-ins and on the hosted CI | FR-001..FR-011 the portal's own behaviour: clocking capture and de-duplication, the news lifecycle and the featured-at-most-one invariant, the category link, the CSV contract, the audit rows, AD-group authorization, keyboard operability and the English UI. CON-001, CON-002, CON-003, CON-004, CON-005, CON-006, CON-007, CON-008, CON-009, CON-011, CON-012, CON-013, CON-017, CON-018, CON-021. NFR-003, NFR-004, NFR-005, NFR-006, NFR-008, NFR-009 | Test Designer (TC-NNN), Tester, on the CI run of the project build |
| Human measurement on the corporate network | NFR-001's two thresholds as the employee experiences them, NFR-002, NFR-007, AC-001, AC-002, AC-003, AC-004, AC-005 at the 5-minute boundary | Infrastructure and HR on the estate (R010); the test effort supplies the procedure and the supporting Test Case |
| Inspection of the record only | CON-010, CON-014, CON-015, CON-016, CON-019, CON-020, CON-017's real-system validation; COMP-012's PortalEndpoint binding (NFR-007) as the SAD declares it | No Test Case proves these; the evidence is the written record already named by the constraint |

### Test approach across the roadmap

```plantuml
@startuml
title Portal — initial test workflow: the Evaluation Mission across the roadmap

start

:Inception — Evaluation Mission fixed;
note right
  Every declared requirement and constraint
  carries a stated way of being proven.
  No test is executed: nothing is implemented yet.
end note

if (can the team prove it against the CON-017 stand-ins?) then (yes)
  :It becomes a Test Case in the Test Designer's turn;
else (no — evidence needs a human, the corporate network or Infrastructure)
  :Record it as human-measured evidence,
  bound to the iteration and the role that produces it;
endif

:Elaboration E-1 — Test Cases for UC-001, UC-007, UC-009;
note right
  Test Designer owns TC-NNN, each with a Tests link.
  The AC-005 retry and duplicate-rejection path
  is a mandatory test case (Development Case).
end note

:Architecture Test Execution against the test OIDC issuer
and the stand-in directory;

:Test Ideas and Coverage Analysis — every use case covered?;

:Construction C-1 to C-3 — Test Cases for the remaining use cases;
:Test Execution each iteration;
:Regression — the Test Cases of the use cases already built
re-executed every iteration;

if (does a Test Case fail?) then (yes)
  :Record the defect in the SCM issue tracker;
  :Fix, re-run the Test Case and the regression set, close;
else (no)
  :Outcome recorded against the Evaluation Mission;
endif

:Transition T-1 — Acceptance Test Design and Execution;
note right
  AC-001..AC-005 are conditions on people using the portal
  on the corporate network. Their evidence is human and
  recorded as queue time, not as agent work (R010).
end note

:Test Evaluation Summary — the mission verdict per iteration;
stop
@enduml
```

**Mandatory test case.** The AC-005 path — a clocking press held in localStorage, retried for up to 5 minutes, stored with the client timestamp, a duplicate POST rejected by its idempotency key — is the Development Case's mandatory Test Case. It is the evidence for AC-005, SS-08 and R008, and it re-runs here as the carried regression set, with the three client boundaries Issue #35 names and the 401 scenario Issue #41 names.

**Regression obligation.** Every iteration whose Construction work adds a use case re-executes the Test Cases of the use cases already built. A use case is not counted as still passing because it passed in an earlier iteration.

**Coverage measure.** Coverage is counted against the use-case boundary: a use case is covered when a Test Case links to it and to the declared requirement it refines. All eleven use cases are Must, so a use case with no Test Case is a finding, not a deferred item.

### Resources and monitoring

- **Roles at Construction intensity — Critical.** Test Designer (one case per scenario, each with its `Tests` edge), Tester (execution on the hosted CI against the CON-017 stand-ins), Test Analyst (coverage over the news family and the carried three use cases), Test Manager (this Evaluation Mission, the verdict and the summary). The Development Case's intensity matrix sets all four at Critical in this phase.
- **Monitoring.** The declared build at the head of `main` and at the iteration ref; the SCM issue tracker as the only defect record; the findings ledger read where it names a mechanism never exercised. Each read live per iteration, never from memory.
- **Size.** No test effort is stated in hours, days or person-weeks — this system measures tokens and elapsed time. The forecast base is the measured actuals the system records: Inception 21,539,828 tokens / 1.2 h agent time / 60 min queue over 3 iterations; Elaboration 95,516,963 tokens / 3.2 h agent time / 60 min queue over 4 iterations — the two clocks apart, never summed. No per-iteration figure is quoted and none derived by arithmetic.

### Testing Risks

Each risk is scored and owned in the Risk List; what is stated here is the test consequence and the contingency.

| Risk | Test consequence | What is done if it comes true |
|---|---|---|
| R001 — AD attributes may be empty across the three offices | A directory read proven only against an in-process stand-in would not exercise the wire | Stand-in directory over TCP carries entries with empty job title and extension; the affected field renders empty, no default invented |
| R006 — the clocking script inside Razor Pages may not hold NFR-001's thresholds | The page load cannot be approximated by a server-response measure | Both thresholds measured as the employee experiences them; a deviation raised as a Change Request, never self-granted |
| R008 — a retried clocking POST may be accepted twice | A duplicate on a day is a silent error the CSV exports as a fact | The duplicate path executed against PostgreSQL 18 where the unique index fires; the day-rule half at the store (Issue #19) |
| R010 — the acceptance criteria are conditions on people on the corporate network | AC-001..AC-005 cannot close on CI evidence alone | Each AC bound to the evidence that closes it; human validation recorded as queue time |
| R015 — the duplicate pipeline file at a path the provider does not read | A build definition that is not the declared one can pass review while the declared build never runs | The duplicate deleted, the declared build run at the then-head, the gate re-verdict; no result recorded against a build that does not describe the ref read |
| R016 — the executed evidence reports green while the assertions never ran | A designed boundary with no assertion, or a suite that returns silently, reads as a pass | Each named assertion executed on a live PostgreSQL 18 and the stand-ins; Issue #18's silent return replaced by an explicit failure |
| R011 — the build's green state may describe an earlier commit than the head of `main` | A result read at an iteration ref rather than at the then-head proves nothing about the head | No result recorded against a build that does not describe the ref read; the observation is the Risk List's R011 row, read live |
| R003 — the human validation of the real Keycloak and AD arrives late | Nothing in the team's own evidence substitutes for it | The team proves the whole path against the stand-ins; the gap stays named |

### Test configurations required

```plantuml
@startuml
title Portal — test configurations the Construction C-2 evaluation mission requires

skinparam componentStyle rectangle

package "Hosted CI — CON-015 builds and tests only, never deploys" as CI {
  component "Declared build\n.github/workflows/ci.yml" as BUILD
  component "Test Cases — execution and regression" as TC
  component "Ephemeral PostgreSQL 18\nmigration applied, constraints fired (CON-013)" as PG
  component "Node 22 runtime\npage-script harness (AC-005)" as NODE
}

package "Stand-ins the team controls — CON-017" as STANDIN {
  component "Stand-in OIDC issuer\ntwo claim sets — HR and employee" as OIDC
  component "Stand-in directory over TCP\nentries with empty job title and extension" as DIR
}

package "Corporate network — human measurement (R010)" as HUMAN {
  component "Live pages, 200 employees, 3 offices" as LIVE
}

package "Not a test configuration of this effort" as NOTOURS {
  component "Real Keycloak and AD — Infrastructure with HR" as REAL
}

TC --> PG : constraints fired, not read as SQL text
TC --> NODE : the page script is executed
TC --> OIDC
TC --> DIR : LDAP read over the wire
LIVE ..> REAL : validated by its owner, not by a Test Case

note bottom of STANDIN
  A stand-in that impersonates the adapter exercises nothing:
  the gateway binds to the directory over TCP.
end note
@enduml
```

| Configuration | What it is | Constraint it answers |
|---|---|---|
| Declared build `.github/workflows/ci.yml` | The one pipeline; holds no production credential and never deploys | CON-015 |
| Ephemeral PostgreSQL 18 instance | The migration applied so the constraints fire | CON-013, AC-005, CON-001, CON-003 |
| Node 22 runtime and page-script harness | Executes `clocking-retry.js` against a stub DOM, localStorage, fetch and virtual clock | AC-005, CON-012 |
| Stand-in OIDC issuer, two claim sets | The team-controlled issuer the placeholder client id and secret point at; a short-expiry session is what the 401 scenarios need | CON-017 |
| Stand-in directory over TCP | A directory the gateway binds to, with entries whose job title and extension are empty | CON-017, R001 |
| Corporate network | The live pages for the human-measured thresholds | NFR-001, NFR-002, NFR-007, AC-001..AC-005 (R010) |

### Acceptance thresholds the mission is judged on

```plantuml
@startuml
title Portal — the Construction C-2 mission verdict: the criteria that decide it and the evidence source of each threshold

package "EC-65 and EC-76 — the criteria of this iteration" as EC {
  rectangle "EC-65 — executed results on the head of main for\n— the AC-005 retry and duplicate-rejection path\n— the empty AD attribute over the wire\n— the CSV export contract\nPass or Fail, never a Blocked verdict" as C65
  rectangle "EC-76 — the assertions Issues #17, #19, #28, #35, #40, #41\nname run on a live PostgreSQL 18 and the stand-ins;\nIssue #18's silent return replaced by an explicit failure;\nno designed boundary with no assertion" as C76
  rectangle "EC-75 — the news family implemented, integrated and tested\non the head; CON-003 asserted at the store" as C75
  rectangle "Regression — every case that carried a verdict at the\nprior execution, re-executed at this ref" as REG
}

package "Declared thresholds the cases decide" as DEC {
  rectangle "CON-001 one effective pair per employee per day" as T1
  rectangle "CON-003 at most one featured item" as T2
  rectangle "FR-009 eight CSV columns in order;\nempty, not zero, on an incomplete day" as T3
  rectangle "NFR-003 audit row per audited event, with its subject" as T4
  rectangle "NFR-005 two AD-group levels, refused server-side" as T5
  rectangle "NFR-008 AA contrast, visible focus,\n40px targets, keyboard-only" as T6
  rectangle "NFR-009 English UI, Employee and HR Administrator" as T7
  rectangle "AC-005 a press survives a 5-minute outage" as T8
  rectangle "CON-021 news category closed list of four values" as T9
  rectangle "CON-004 unpublishing hides and never deletes" as T10
  rectangle "CON-008 Europe/Madrid month window and HH:mm" as T11
}

package "Evidence source" as EV {
  rectangle "Test Case on the hosted CI against\nthe CON-017 stand-ins" as E1
  rectangle "Human measurement on the\ncorporate network (R010)" as E2
}

package "Not declared — no threshold set here" as NONE {
  rectangle "no throughput or concurrent-user figure" as N1
  rectangle "no CSV export duration or file size" as N2
  rectangle "no availability percentage, no RTO or RPO" as N3
}

C65 ..> E1
C76 ..> E1
C75 ..> E1
REG ..> E1
T1 ..> E1
T2 ..> E1
T3 ..> E1
T4 ..> E1
T5 ..> E1
T6 ..> E1
T7 ..> E1
T9 ..> E1
T10 ..> E1
T11 ..> E1
T8 ..> E1
T8 ..> E2 : the 5-minute boundary on the corporate network
@enduml
```

| Threshold | Value | Decided by |
|---|---|---|
| EC-65 — the mission's criterion | executed results on the head for the three named paths — Pass or Fail, never Blocked | Test Case artifact, per-case verdicts |
| EC-76 — executed assertions | the assertions Issues #17, #19, #28, #35, #40 and #41 name run; Issue #18's silent return replaced by an explicit failure | Test Case artifact, per-case verdicts |
| EC-75 — the news family on the head | implemented, integrated and tested on the head; CON-003 asserted at the store | Test Case artifact, per-case verdicts |
| Regression | the prior verdict set re-executed; a case does not hold because it passed before | Test Case artifact, per-case verdicts |
| CON-001, CON-003, CON-004, CON-021, FR-009, NFR-003, NFR-005, NFR-008, NFR-009, AC-005 | as declared | Test Case against the stand-ins |
| NFR-001 page load, clocking operation; NFR-002; NFR-007 | as declared | Human measurement on the corporate network (R010) |

**Not declared, and no threshold set here.** No throughput figure, no concurrent-user profile, no percentile, no CSV export duration or file size, no availability percentage and no recovery-time or recovery-point objective. A figure any of these needs enters as `[RECOMMENDATION — requires CR]`.

### Test types the evaluation mission requires

The eight use cases fix the test types. Each type is a kind of evidence, not a document; the Test Case artifact carries the case and its verdict.

| Test type | What it proves at this iteration | Configuration it runs in |
|---|---|---|
| Mechanism over the wire — LDAP | CLS-026 binds to a directory and reads the six AD-owned fields; an empty job title and extension return empty, no default invented (R001, CON-006) | Stand-in directory over TCP, hosted CI |
| Store invariant execution — PostgreSQL 18 | The migration applied to an instance; the unique indexes, the CHECKs, the triggers and the foreign keys fire on a real write, including `trg_news_item_featured_clear` (CON-003) and `ck_audit_subject` (NFR-003) | Ephemeral PostgreSQL 18, hosted CI |
| News lifecycle and its audit row | Publish, edit, unpublish and feature each write their audit row with author, timestamp and subject in the one transaction; the featured-at-most-one invariant holds by insert and by update; unpublishing hides and never deletes; no rule features an item by itself (FR-002..FR-006, CON-003, CON-004, CON-021, NFR-003) | Hosted CI against the stand-ins and the store |
| Retry and duplicate rejection — mandatory | The press held in localStorage, retried up to 5 minutes with the client timestamp and the same idempotency key; a duplicate POST rejected; the 401 session-expiry path terminal (AC-005, SS-08, Issues #35 and #41) | Hosted CI, Node 22 script harness, stand-in OIDC issuer |
| Contract — CSV export | Eight columns in the declared order, the Europe/Madrid month window, `HH:mm` without seconds, two-decimal hours from the recorded times, empty rather than zero, `Corrected` Y/N (FR-009, CON-008, CON-009) | Hosted CI against the stand-ins |
| Authorisation | The two AD-group levels granted and refused server-side; the worker category never participates (NFR-005) | Hosted CI, stand-in OIDC issuer with two claim sets |
| Audit and UI baseline | The audit row carries its subject (NFR-003); AA contrast, visible focus, 40px targets, keyboard-only, English labels (NFR-008, NFR-009) | Hosted CI |
| Regression | Every case that carried a verdict at the Construction C-1 execution re-executed at this ref — no case counted as still passing because it passed before | Hosted CI |
| Performance, availability and reachability | NFR-001's two thresholds as the employee experiences them; NFR-002's window; NFR-007's internal-only reachability | Human measurement on the corporate network (R010) — not closable on CI evidence |

### Evidence seam by component family

Components as the Software Architecture Document declares them, COMP-001..COMP-012; where this iteration's increment touches a component, the seam under test is named.

| Component family | Components | Seam under test | Evidence source that closes it |
|---|---|---|---|
| Presentation | COMP-001 Portal Pages | The interfaces it consumes — Clocking, HRClocking, ClockingExport, DirectorySearch, CategoryRegistry, News — and the clocking page-level script; the news list with the category filter and the featured banner | Test Case against the CON-017 stand-ins; NFR-001's two thresholds human-measured (R006, R010) |
| Application — this increment | COMP-005 News Service | INT-004 publish, edit, unpublish and feature; the featured-at-most-one rule wherever the change comes from | Test Case against the CON-017 stand-ins on the hosted CI |
| Application | COMP-002 Clocking Service, COMP-004 Clocking Report Export, COMP-006 Directory Search, COMP-007 Worker Category Registry | The interface each offers and the single decision each encapsulates | Test Case against the CON-017 stand-ins on the hosted CI |
| Application — not this increment | COMP-003 HR Clocking Operations | Its interface; the cases stand designed (TC-074..TC-076, TC-090..TC-093) and not executed against C-2 | Construction C-3 |
| Cross-cutting | COMP-008 Identity and Authorisation, COMP-009 Audit Trail | Authorisation, AuditTrail — the audit row per news action with its subject columns, in the one transaction | Test Case: the two AD-group levels refused and granted (NFR-005); the audit rows read from the store with their subject columns (NFR-003, R013) |
| Integration | COMP-010 AD Directory Gateway | ADDirectoryRead | Test Case with the gateway bound to a stand-in directory over TCP, including entries whose job title and extension are empty (R001, CON-017) |
| Persistence | COMP-011 Portal Data Store | PortalStore — TBL-001..TBL-004, `trg_news_item_featured_clear`, `ux_news_item_featured`, `ck_audit_subject`, the closed-list CHECKs | Test Case against an ephemeral PostgreSQL 18 with the migration applied: the constraints fire rather than being read as SQL text (AC-005, CON-001, CON-003, CON-021, R008) |
| Hosting boundary | COMP-012 Portal Host and Publication Boundary | PortalEndpoint — the HTTPS endpoint bound to the internal network only | Inspection of the record for the bound endpoint (NFR-007), corroborated by human measurement (R010) |

## Test Summary
**The Test Case artifact owns every per-case verdict; this section states the surface and the refs read live, and restates no count and no verdict.** The Test Case artifact's **Test Scope** carries the verdicts of record and the execution that produced them; its **Test Execution Findings — Construction iteration 1** carries each case's verdict, its deciding assertion and the change request behind every Partial and Blocked case. Construction iteration 2 added the news-family and gap-converted cases TC-095..TC-103 to the catalog; their verdicts are that artifact's record.

Observation read live at this iteration (2026-12-21), not carried from an earlier turn:

| Signal | Observation | What it says about quality |
|---|---|---|
| Declared build `.github/workflows/ci.yml` — build of record | declared by the Integrator from run 50516901981 at 0c1a5bab on `main`, success | The build of record predates the iteration; the criteria turn on the run the head now carries |
| Head of `main` — build state | cited from the Risk List's R011 row, the observation's owner — not restated here | The head does not carry the C-1 increment; no criterion that names the head is closed |
| `iteration/C1`, read live | run 50843845889 at 766a61b2, success, completed 2026-12-21 16:17:32Z | The iteration ref the C-1 verdicts were read at is green at a later head than the run first read; nothing regressed on that movement |
| `iteration/C2`, read live | no CI run on this branch — the branch carries no commit | The C-2 increment is on no ref: no news component, no news page, no news test suite, no audit writer (Issue #45) |
| SCM issue tracker, all states | 32 issues — 28 open, 4 closed; listed in Defects and Incidents | The ledger carries two change requests raised at this iteration (Issues #44, #45) and Issue #34 closed since the prior read on its verification row |
| Test Case artifact | exists: the news-family and gap-converted cases registered; the verdicts of record are the artifact's own | The artifact owns each verdict; this summary cites it |

**The criteria this iteration is judged on — EC-65 and EC-76.** Executed results **on the head of `main`** for the AC-005 retry and duplicate-rejection path, the empty AD attribute over the wire and the CSV export contract — each a Pass or a Fail, never a Blocked verdict standing in for execution; and the assertions Issues #17, #19, #28, #35, #40 and #41 name executed on a live PostgreSQL 18 and against the stand-ins, with Issue #18's silent return replaced by an explicit failure. The head read live this turn does not carry the C-1 increment, and the C-2 increment is on no ref at all, so neither criterion closes.

**What the execution surface reads at this iteration.** The Test Case artifact's record is the authority; the evidence state of the mechanisms this mission is accountable for is:

```plantuml
@startuml
title Portal — Construction C-2 evidence state: the three refs, what each carries, and where the verdicts were read

skinparam classAttributeIconSize 0

package "iteration/C1 — the C-1 increment, the ref of record" as BR {
  class "CI run 50843845889 · 766a61b2 · success" as RUN {
    carries : the four modules over one composition root;
    the clocking POST answering 401 for a claim-absent session;
    the directory page; the HR monthly export and its month guard;
    the six-scenario Node 22 script harness
    verified this iteration : the 401 translation on the integration line
    is in the file state (Implementation Model F10)
    verdicts of record : the Test Case artifact —
    Test Execution Findings, Construction iteration 1
  }
}

package "iteration/C2 — the C-2 iteration branch" as C2 {
  class "No branch, no CI run" as NONE {
    state : scm_get_build_status returns no run for iteration/C2
    reads this turn : no News area in src/Portal.Api, no news page,
    no news test suite, no audit writer (Issue #45)
    therefore : the news family's cases are Blocked on absence of the
    component, not on an unasserted boundary
  }
}

package "main — the head of main" as MAIN {
  class "CI run 50782130326 · 9dd742cb · success" as HEAD {
    carries : the E-4 composition — four modules over one composition root
    read live this turn : the C-1 increment is not merged to this ref
  }
}

class "EC-65 — executed results on the head" as EC65 {
  condition : a verdict read at a ref that is not the then-head of main
  does not close the criterion
}

RUN --> EC65 : verdicts read here
HEAD --> EC65 : no verdict read here
C2 --> EC65 : the C-2 increment is on no ref

note bottom of EC65
  The head-of-main build observation is the Risk List's R011 row,
  read live this turn at 9dd742cb.
end note
@enduml
```

| Mechanism | Test Cases the catalog registers for it | Evidence state this iteration |
|---|---|---|
| R001 — the empty AD attribute | TC-012..TC-019, TC-051 | Read live at `iteration/C1`: the gateway binds to the stand-in directory over TCP and the entry whose job title and extension are absent returns both empty, no default invented. Designed boundaries remain unasserted — Issue #28 |
| R006 — the clocking script inside Razor Pages | TC-001, TC-003, TC-047, TC-048, TC-050, TC-067..TC-070; TC-043, TC-044 | The mandatory AC-005 path executes in the six-scenario Node 22 harness at `iteration/C1`. The client boundaries Issue #35 names, the 401 scenario Issue #41 names and the Madrid month-boundary assertion Issue #40 names are not driven; TC-043 and TC-044 remain human-measured (R010) |
| R008 — the duplicate clocking POST | TC-002, TC-005, TC-033, TC-006..TC-010 | `ux_clocking_idempotency_key` and `ux_clocking_root` fire on the ephemeral PostgreSQL 18. `trg_clocking_record_guard` has never fired — Issue #19; the concurrent race against an in-process stand-in stands — Issue #15 |
| UC-009 — the CSV export contract | TC-020..TC-032, TC-052, TC-053, TC-056, TC-057, TC-064, TC-066 | The eight-column contract, Madrid `HH:mm`, two-decimal hours from the recorded times, empty-never-zero, `Corrected` Y/N and the month refusal execute at `iteration/C1`. The store-side month read is unasserted against PostgreSQL 18 — Issue #6; the DST transition day is unasserted — Issue #28 |
| R013 — the audit row names its subject | TC-040, TC-095, TC-096, TC-101, TC-103 | Blocked — no audit writer (INT-008) on the ref (Issue #15) and `ck_audit_subject` never fired (Issue #17) |
| The news family — UC-002..UC-006 | TC-071..TC-073, TC-077..TC-079, TC-082..TC-089, TC-095..TC-103; TC-035, TC-040, TC-058, TC-072 | Blocked — the component, the pages and the suites are on no ref (Issue #45); the featured-at-most-one invariant at the store (`trg_news_item_featured_clear`, `ux_news_item_featured`) is behind Issues #17 and #45 |
| Authorisation, UI baseline, store constraints | TC-037..TC-042, TC-045, TC-046, TC-055, TC-058..TC-065 | Partial or Blocked — the mechanism exists and no assertion fires it (Issues #15, #17, #19, #28) |

**What the mission does not claim.** That the increment is on the head of `main`; that the news family exists on any ref; that any acceptance criterion is verified; that a Partial is a Pass; or that a Blocked verdict is an executed result. A Pass read at an iteration branch is a result at that branch, not at the head EC-65 names.

**The mission verdict.** **MISSION NOT MET for Construction iteration 2.** The evidence that closes it is named in Conclusions.
## Defects and Incidents
**The SCM issue tracker is the defect ledger of this effort, and it was read live at this iteration (2026-12-21): 32 issues returned — 28 open and 4 closed.** What the repository tracks, as the tracker records it:

**Open change requests — `cr:approved`, each with a CCB disposition.**

| Issue | What the tracker records | Severity | Priority | Assigned executor |
|---|---|---|---|---|
| Issue #15 | integration blocker — PRs #10, #12 and #13 refused on the shared composition root `src/Portal.Web/Program.cs`; the correction service, audit writer and HR overview absent from the ref | blocker | critical | Implementer |
| Issue #8 | the CI provisions no stand-in directory the gateway binds to — the directory half of the verification criterion | major | critical | Integrator |
| Issue #18 | `PostgresStoreIntegrationTests` returns without asserting when `PORTAL_TEST_POSTGRES` is absent — a run without the store reports green | major | critical | Tester |
| Issue #5 | the AC-005 retry path — the evidence clause satisfied at the ref; open on its open linked pull request PR #13 | major | high | Tester |
| Issue #6 | the CSV export store-side month read unasserted against PostgreSQL 18 | major | high | Implementer |
| Issue #7 | the LDAP gateway bound to the stand-in directory — the evidence clause satisfied; open on its open linked pull request PR #12 | major | high | Tester |
| Issue #17 | `ux_clocking_supersedes`, `ux_news_item_featured`, `trg_news_item_featured_clear`, `ck_audit_subject` and `ck_audit_clocking_carries_value_and_reason` never fire — asserted as SQL text only | major | high | Tester |
| Issue #19 | `trg_clocking_record_guard` and the remaining baseline constraints never fire — the day rule proven in C# only, not at the store | major | high | Tester |
| Issue #28 | designed Test Case boundaries carry no assertion at the ref — TC-011, TC-013, TC-019, TC-041, TC-042, TC-045, TC-046, TC-049, TC-051, TC-052, TC-053 | major | high | Tester |
| Issue #35 | three AC-005 client boundaries the script harness does not drive — TC-047, TC-067, TC-068 | major | high | Tester |
| Issue #40 | TC-070's Madrid month-boundary assertion is not driven — the page's month resolution is exercised at a mid-month instant only | major | high | Tester |
| Issue #41 | the 401 answer on the clocking POST has no script-harness scenario — TC-069's client half asserted only by the 4xx class a 409 exercises | minor | medium | Tester |
| Issue #20 | branch `feature/E2-uc009-clocking-report-export` matches no published branch pattern | minor | low | Implementer |

**Open change request — `cr:logged`, raised by the Construction C-2 test execution.**

| Issue | What the tracker records | Severity | Test Case it decides |
|---|---|---|---|
| Issue #45 | the C-2 increment (UC-002..UC-006 news family) is on no ref — no `iteration/C2` branch, no news component, no news page, no news test suite; the news-family cases are Blocked on absence of the component, not on an unasserted boundary | major | TC-071..TC-073, TC-077..TC-079, TC-082..TC-089, TC-095..TC-103 |

**Open integration blocker — `integration-blocked`, no CR label, raised by the Integrator.**

| Issue | What the tracker records | Severity | What it holds |
|---|---|---|---|
| Issue #44 | PR #39 (`iteration/C1` → `main`) refused on build structure — the only accepted remediation is a file deletion the SCM tools cannot express; `github/workflows/ci.yml` reads an emptied 0-byte file at a path the CI provider does not read | blocker | the merge of PR #39, the baseline tag and the declared build run at the then-head (EC-62, EC-63) |

**Closed — `cr:complete`.**

| Issue | What the tracker records | Verification checkpoint the closure cites |
|---|---|---|
| Issue #4 | `deploy/sql/0001_baseline.sql` aborted on a fresh PostgreSQL 18 — four GRANTs named a role the file never creates | the migration applies on a fresh PostgreSQL 18 and the two unique indexes fire (PR #11 merged) |
| Issue #26 | Elaboration E3 integration blocked — `iteration/E3` carried no commit; the iteration-close pull request refused | the composition over one composition root merged into the iteration branch at a67c82ca, CI run 50773104620 green |
| Issue #27 | the HR report page defaulted a malformed month reference instead of refusing it — TC-056 failed at the composed candidate ref | TC-056 reaches Pass at the ref — every malformed month reference is refused inline, no exporter call |
| Issue #34 | TC-057's designed expectation superseded by UC-009 A8 — the HR report page refuses an absent month inline and carries no default month | TC-057 restated to the UC-009 A8 refusal and reaching Pass at CI run 50816295162 on `iteration/C1` at e546217c; the prior Fail withdrawn with the restatement |

**Open self-audit process defects — `process-defect`, not change requests.** Issues #9, #14, #21, #22, #23, #25, #29, #30, #31, #32, #38, #42 and #43 were raised by IARI's self-audit of a role's recorded tool calls. They carry no CR label and no CCB disposition. #42 and #43 are Construction iteration 2 records; #38 is a Construction iteration 1 record; #31 and #32 are Elaboration iteration 4 records.

**Reading of the ledger.** Issue #45 was raised from this iteration's Test Execution; Issue #44 is the Integrator's integration-blocked record on PR #39. Issue #34 closed since the prior read on the verification its Issue names. Issues #5 and #7 stand approved with their evidence clause satisfied and stay open on the closure guard while their linked pull requests are open. Priority is the Change Control Manager's; the Change Request artifact is the registry of the CCB dispositions and the SCM tracker carries the live state, which is read per iteration rather than carried forward.

**What the findings ledger holds is not a defect record.** The review lenses' findings on the artifacts are a review record against those artifacts, not test results and not defect records of this effort. Findings on this artifact are corrected in its own sections; the defects above are the tracker's.

**A defect enters this ledger from a Test Case result** — a failure, or a case that cannot be executed because the mechanism it names is absent or unexercised. No second defect ledger is kept: the test effort contributes the reproduction, the Test Case and the severity evidence; the Change Control Manager assigns priority.

```plantuml
@startuml
title Portal — the defect ledger at Construction iteration 2: the SCM issue tracker, read live (2026-12-21)

skinparam classAttributeIconSize 0

package "Open change requests — cr:approved (13)" as APR {
  class "Issue #15" as I15 {
    severity : blocker
    priority : critical
    executor : Implementer
  }
  class "Issue #8" as I8 {
    severity : major
    priority : critical
    executor : Integrator
  }
  class "Issue #18" as I18 {
    severity : major
    priority : critical
    executor : Tester
  }
  class "Issue #5" as I5 {
    severity : major
    priority : high
    executor : Tester
  }
  class "Issue #6" as I6 {
    severity : major
    priority : high
    executor : Implementer
  }
  class "Issue #7" as I7 {
    severity : major
    priority : high
    executor : Tester
  }
  class "Issue #17" as I17 {
    severity : major
    priority : high
    executor : Tester
  }
  class "Issue #19" as I19 {
    severity : major
    priority : high
    executor : Tester
  }
  class "Issue #28" as I28 {
    severity : major
    priority : high
    executor : Tester
  }
  class "Issue #35" as I35 {
    severity : major
    priority : high
    executor : Tester
  }
  class "Issue #40" as I40 {
    severity : major
    priority : high
    executor : Tester
  }
  class "Issue #41" as I41 {
    severity : minor
    priority : medium
    executor : Tester
  }
  class "Issue #20" as I20 {
    severity : minor
    priority : low
    executor : Implementer
  }
}

package "Raised at this iteration — not yet dispositioned (2)" as NEW {
  class "Issue #45" as I45 {
    state : cr:logged
    severity : major
    what : the C-2 news increment is on no ref —
    TC-071..TC-103 news cases Blocked
  }
  class "Issue #44" as I44 {
    state : integration-blocked — no CR label
    severity : blocker
    what : PR #39 refused on build structure;
    the deletion the SCM tools cannot express
  }
}

package "Open self-audit process defects — not change requests (13)" as SA {
  class "Issues #9, #14, #21, #22, #23, #25, #29, #30" as SA1 {
    roles : Reviewer, Code Reviewer
  }
  class "Issues #31, #32, #38, #42, #43" as SA2 {
    roles : Implementer, Code Reviewer
  }
}

package "Closed — cr:complete (4)" as CL {
  class "Issue #4" as I4 {
    verification : the migration applies on a fresh PostgreSQL 18
    and the two unique indexes fire
  }
  class "Issue #26" as I26 {
    verification : the composition merged into the iteration branch
    at a67c82ca, CI run 50773104620
  }
  class "Issue #27" as I27 {
    verification : TC-056 reaches Pass at the ref
  }
  class "Issue #34" as I34 {
    verification : TC-057 restated to the UC-009 A8 refusal,
    Pass at CI run 50816295162
  }
}

class "SCM issue tracker — the only defect ledger" as LEDGER {
  live read : 32 issues — 28 open, 4 closed
  read : at this iteration, 2026-12-21
  priority owner : Change Control Manager
}

I15 --> LEDGER
I8 --> LEDGER
I18 --> LEDGER
I5 --> LEDGER
I6 --> LEDGER
I7 --> LEDGER
I17 --> LEDGER
I19 --> LEDGER
I28 --> LEDGER
I35 --> LEDGER
I40 --> LEDGER
I41 --> LEDGER
I20 --> LEDGER
I45 --> LEDGER
I44 --> LEDGER
SA1 --> LEDGER
SA2 --> LEDGER
I4 --> LEDGER
I26 --> LEDGER
I27 --> LEDGER
I34 --> LEDGER

note bottom of LEDGER
  Priority is the Change Control Manager's; the executor named on each change request
  is the assigned label the tracker carries. No second defect ledger is kept.
end note
@enduml
```

```plantuml
@startuml
title Portal — defect lifecycle: a change request in the SCM issue tracker at Construction iteration 2

[*] --> Logged : a Test Case result shows the expected behaviour is absent
Logged --> Triaged : Change Control Manager assigns priority and executor
Triaged --> Approved : CCB approves — cr:approved
Triaged --> Rejected : not a defect — the behaviour is declared
Approved --> Verified : the fix is delivered and a Test Case reaches Pass at the ref
Verified --> Closed : the closure guard finds no open linked pull request
Verified --> Approved : a linked pull request is still open
Approved --> Reopened : a closure is reversed where a linked pull request stands open
Reopened --> Approved
Rejected --> [*]
Closed --> [*]

note right of Verified
  Issue #34 closed cr:complete on 2026-12-21 on the TC-057
  restatement and its Pass at CI run 50816295162 — no linked
  pull request stood against it.
end note
note right of Approved
  Issues #5 and #7 stand approved with their evidence satisfied
  and stay open while their linked pull requests are open.
  Issues #44 and #45 were raised this iteration and await the
  Change Control Manager's disposition.
end note
@enduml
```
## Conclusions
**Mission verdict — Construction iteration 1: MISSION NOT YET MET.** The declared criterion of this iteration is EC-65: executed results **on the head of `main`** for the AC-005 retry and duplicate-rejection path, the empty AD attribute over the wire and the CSV export contract — each a Pass or a Fail, never a Blocked verdict standing in for execution. The execution ran and its per-case verdicts are the Test Case artifact's record, read at CI run 50816295162 on `iteration/C1` at e546217c. The head of `main`, read live this turn at run 50782130326 on 9dd742cb, does not carry the increment: `ClockingModule.cs` there translates only `ClockingRuleViolationException`, `ClockingPressHandler.cs` carries no claim-absent translation, and the script harness carries six scenarios. A verdict read at an iteration ref is not a verdict on the head, so EC-65 is not closed.

**Observation of this iteration.** Read live at 2026-12-21: the declared build of record is run 50516901981 at 0c1a5bab on `main`; the head of `main` reads run 50782130326 at 9dd742cb, success, completed 10:40:25Z; `iteration/C1` reads run 50816295162 at e546217c, success, completed 13:58:13Z. The head-of-`main` build observation is the Risk List's R011 row, which owns it. The SCM issue tracker returned 28 issues — 25 open, 3 closed — restated in Defects and Incidents.

**Evidence state.** The execution at `iteration/C1` produced 25 Pass, no Fail, 19 Partial, 23 Blocked, 3 Not run, 24 designed and not executed; the per-case verdicts, the assertion that decides each and the change request behind every Partial and Blocked case are the Test Case artifact's record. The regression set was re-read at this ref and no case that had passed regressed; the prior Fail (TC-057) is withdrawn with the restatement Issue #34 ordered. On the three named paths: the AC-005 retry path executes at the iteration ref and three client boundaries remain undriven (Issue #35) with the 401 scenario missing (Issue #41) and the Madrid month boundary undriven (Issue #40); the empty AD attribute executes over the wire and three designed boundaries remain unasserted (Issue #28); the CSV export contract executes, the store-side month read is unasserted against PostgreSQL 18 (Issue #6) and the DST transition day has no assertion (Issue #28). R008 is proven at the store for the two unique indexes and `trg_clocking_record_guard` has never fired (Issue #19); R013's audit subject constraint never fired (Issue #17) and the audit writer is absent from the ref (Issue #15).

**Residual risk of the open defects.** Three defects carry the residual risk of this iteration and none of them is visible on a screen. `trg_clocking_record_guard`, `ux_clocking_supersedes`, `ck_audit_subject` and the closed-list CHECKs have never fired on a live PostgreSQL 18 (Issues #17, #19) — the correction and insertion path Construction C-3 builds is a second write path that meets a constraint which has never caught anything. `PostgresStoreIntegrationTests` returns silently when `PORTAL_TEST_POSTGRES` is absent (Issue #18): a green build becomes indistinguishable from a build in which no store assertion executed, and the store evidence this summary cites rests on that variable. Designed boundaries with no assertion (Issue #28) cannot fail: a DST error in `HoursWorked`, an unasserted accessibility baseline or an archive route left reachable would ship green. Against these stands a narrower exposure on the AC-005 client boundaries (Issue #35): the mechanism is proven at each end and the harness does not drive the three scenarios that would catch a regression between them. The defect ledger carries 25 open issues, 2 of them raised by this execution and 2 closed since the Elaboration read.

**Testability assessment.** The increment's own behaviour — the press and the day rule, the LDAP read, the CSV contract, the store constraints, the audit rows, authorisation, the UI baseline — is closable by the team's Test Cases against the CON-017 stand-ins and the hosted CI. NFR-001's two thresholds, NFR-002, NFR-007 and AC-001..AC-005 close only on human measurement on the corporate network (R010) and remain bound to that round. The operational constraints (CON-010, CON-014, CON-015, CON-016, CON-020) close by inspection of the record. No declared item was found untestable for a reason the team could fix.

**Test scope boundary.** The increment is UC-001, UC-007 and UC-009, with the twelve components COMP-001..COMP-012 the Software Architecture Document declares as the units under test where this increment touches them. The eight use cases Construction C-2 and C-3 build carry designed cases (TC-071..TC-093) that stand designed and not executed against this increment — not a gap, not a waiver, the increment of another iteration. The twelve cross-cutting mechanisms SS-01..SS-12 are the cross-cutting surface the mission scopes.

**What closes the gap this iteration.** The iteration-close merge must reach the head of `main` and its baseline be tagged; the Integrator's build at the then-head, read live, then carries the increment. The executed results are then re-read there — the same cases at the same ref the head carries — and EC-65 closes on that read. Behind it the change requests the execution raised are the work: Issue #40 (the Madrid month boundary assertion) and Issue #41 (the 401 harness scenario) join Issue #35 (three AC-005 client boundaries), Issues #17, #19 and #18 (the store constraints fired, the silent return), Issue #28 (the designed boundaries with no assertion), Issue #6 (the store-side month read) and Issue #15 (the correction service, the audit writer and the HR overview). No declared scope is cut and no agent role is added; the remedy is the merge, then the re-read.

**What this summary is not.** It is not the milestone verdict. The IOC milestone is the milestone review's and the stakeholder's to declare; this record states the mission verdict, the evidence it rests on, the residual risk and what would close it.

```plantuml
@startuml
title Portal — Construction iteration 1 Evaluation Mission verdict: from the executed results to the recommendation

start

:Evaluation Mission for Construction C-1 — EC-65:
executed results on the head of main for the three named paths;

:Executed results read at CI run 50816295162 on iteration/C1 at e546217c —
the AC-005 retry and duplicate-rejection path,
the empty AD attribute over the wire,
the CSV export contract;

if (are those results on the head of main?) then (no)
  :The head carries the E-4 composition —
  the increment is not merged there, so the criterion is not closed;
else (yes)
  :The criterion closes on the head;
endif

if (does any Test Case fail?) then (yes)
  :Raise the change request in the SCM issue tracker;
else (no)
  :No Fail at this execution —
  the prior Fail is withdrawn with the restatement;
endif

if (do Partial or Blocked cases hold a declared requirement?) then (yes)
  :The residual risk stands — the store invariants never fired,
  the unasserted boundaries, the AC-005 client boundaries;
else (no)
  :No residual risk;
endif

:MISSION NOT YET MET for Construction iteration 1;

:Recommendation — the iteration-close merge reaches the head and
the executed results are re-read there;

stop

legend right
  The IOC milestone is the milestone review's and the stakeholder's to declare.
  No declared scope is cut, no agent role is added.
  The defect ledger is the SCM issue tracker.
endlegend
@enduml
```

```plantuml
@startuml
title Portal — Construction iteration 1: the Evaluation Mission from the increment to the verdict

start

:Iteration Plan C-1 selects UC-001, UC-007 and UC-009
and fixes EC-65 — executed results on the head of main;
note right
  The declared boundary is unchanged: FR-001, FR-007, FR-009,
  AC-005, CON-001, CON-002, CON-005, CON-006, CON-008, CON-009,
  NFR-001, NFR-003, NFR-005, NFR-008, NFR-009.
end note

:Test Designer — one case per scenario of the three use cases,
each carrying its Tests edge in the Test Case artifact;

:Test Execution reads the declared build .github/workflows/ci.yml —
the iteration ref and the head of main, read live;

if (do both refs carry the increment?) then (no)
  :A verdict read at the iteration ref is not a verdict on
  the head of main — the mission is not yet met;
else (yes)
  :The verdicts are read at the head;
endif

:Tester — executed results for the three named paths:
the AC-005 retry and duplicate-rejection path,
the empty AD attribute over the wire,
the CSV export contract;

if (does a case fail?) then (yes)
  :Raise a change request in the SCM issue tracker —
  the Change Control Manager assigns priority;
else (no)
  :Record the executed verdict against the mission;
endif

:Test Analyst — coverage over the three use cases,
and a gap is a finding, never a waiver;

:Test Manager — Test Evaluation Summary,
the mission verdict, the evidence, the residual risk and the recommendation;

stop

legend right
  A Blocked verdict never stands in for execution.
  A Partial never counts as a Pass.
  The per-case verdict is the Test Case artifact's record;
  this mission judges it against the declared threshold.
endlegend
@enduml
```

```plantuml
@startuml
title Portal — Construction C-1 evidence state: the two refs, what each carries and where the verdicts were read

skinparam classAttributeIconSize 0

package "iteration/C1 — the iteration ref" as BR {
  class "CI run 50816295162 · e546217c · success" as RUN {
    carries : the four modules over one composition root;
    the clocking POST answering 401 for a claim-absent session;
    the directory page; the HR monthly export and its month guard;
    the six-scenario Node 22 script harness
    verdicts read here : recorded in the Test Case artifact —
    Test Execution Findings, Construction iteration 1
  }
}

package "main — the head of main" as MAIN {
  class "CI run 50782130326 · 9dd742cb · success" as HEAD {
    carries : the E-4 composition — four modules over one composition root
    read live this turn : ClockingModule.cs carries the 409 catch only
    and no 401 translation; the script harness carries six scenarios
    therefore : the C-1 increment is not on this ref
  }
}

class "EC-65 — executed results on the head" as EC65 {
  condition : a verdict read at a ref that is not the then-head of main
  does not close the criterion
}

RUN --> EC65 : verdicts read here
HEAD --> EC65 : no verdict read here

note bottom of EC65
  The iteration-close merge and its baseline tag are the Iteration Plan's
  EC-63 and EC-65; the head-of-main build observation is the Risk List's
  R011 row, read live this turn at 9dd742cb.
end note
@enduml
```

