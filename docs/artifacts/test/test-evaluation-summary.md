## Document Control
- Phase: Inception
- Status: Draft — Inception iteration 3
- Milestone Target: Lifecycle Objectives (LCO)
## Test Scope
### Evaluation Mission

**Purpose.** Establish, before any behaviour exists, the basis on which the project will be judged ready: what the test effort exists to prove, what evidence closes each declared item, and what the test effort cannot close on its own.

**Objectives.**

| # | Objective | Met by |
|---|---|---|
| M1 | Every declared requirement, acceptance criterion and constraint carries a stated way of being proven | the Testability assessment below |
| M2 | Each item is assigned to the evidence source that can actually close it — the team's own Test Cases, a human measurement on the corporate network, or inspection of a record | the Testability assessment below |
| M3 | The testing risks of the register are named against the items they threaten, each with what is done if it comes true | Testing Risks below |
| M4 | The defect ledger and its lifecycle are fixed, and the regression obligation is stated | Defects and Incidents |
| M5 | No test result is claimed for behaviour that does not exist | Test Summary |

**Scope of the test effort.** The whole declared boundary: UC-001..UC-011 traced 1:1 to FR-001..FR-011, the eleven cross-cutting mechanisms SS-01..SS-11 of the Supplementary Specification, NFR-001..NFR-009, AC-001..AC-005 and the business rules CON-001..CON-021. The twelve components COMP-001..COMP-012 the Software Architecture Document declares are the units under test at the boundary — COMP-012 (Portal Host and Publication Boundary, deriving from NFR-007) included; the interfaces the Software Architecture Document names are the seams where an integration Test Case is possible.

**Evidence seam by component family** (components as the Software Architecture Document declares them, COMP-001..COMP-012):

| Component family | Components | Seam under test | Evidence source that closes it |
|---|---|---|---|
| Presentation | COMP-001 Portal Pages | The six application interfaces it consumes — Clocking, HRClocking, ClockingExport, News, DirectorySearch, CategoryRegistry — and the clocking page-level script | Test Case against the CON-017 stand-ins on the hosted CI; NFR-001's two thresholds as the employee experiences them are human-measured (R006) |
| Application | COMP-002 Clocking Service, COMP-003 HR Clocking Operations, COMP-004 Clocking Report Export, COMP-005 News Service, COMP-006 Directory Search, COMP-007 Worker Category Registry | The interface each offers — Clocking, HRClocking, ClockingExport, News, DirectorySearch, CategoryRegistry — and the single decision each component encapsulates | Test Case against the CON-017 stand-ins on the hosted CI; COMP-006's empty-attribute path against the stand-in directory (R001) |
| Cross-cutting | COMP-008 Identity and Authorisation, COMP-009 Audit Trail | Authorisation, AuditTrail | Test Case: the two AD-group levels refused and granted per operation (NFR-005); the audit rows read directly from the store (NFR-003 — no in-portal read path exists to exercise) |
| Integration | COMP-010 AD Directory Gateway | ADDirectoryRead | Test Case against the stand-in directory, including entries whose job title and extension are empty (R001, CON-017); the real Keycloak/AD validation is Infrastructure's, not a Test Case |
| Persistence | COMP-011 Portal Data Store | PortalStore | Test Case against the PostgreSQL 18 test store: the four record families and the invariants held in the store (CON-003 featured-at-most-one, AC-005 duplicate rejection) |
| Hosting boundary | COMP-012 Portal Host and Publication Boundary | PortalEndpoint — the HTTPS endpoint bound to the internal network only | Inspection of the record for the bound endpoint (NFR-007), corroborated by human measurement of reachability on the corporate network (R010); no Test Case proves reachability |

**Acceptable outcome of this iteration's mission.** Not a pass rate. The mission is met when this document states the mission, the evidence source of every declared item, and the testing risks — and when it claims no result it does not have.

**Out of the test effort's scope.** Validation of the real Keycloak and Active Directory, which Infrastructure performs with HR against CON-017's declaration that it reaches the team before Elaboration closes. The test effort proves behaviour against the team-controlled stand-in OIDC issuer and stand-in directory; the real-system validation is recorded as queue time under R003, not planned as test work. PostgreSQL backup and restore are Infrastructure's existing practice (CON-020).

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
| Test Case executed by the team, against the CON-017 stand-ins and on the hosted CI | FR-001..FR-011 the portal's own behaviour: clocking capture and de-duplication, news lifecycle and the featured-at-most-one invariant, the category link, the CSV contract, the audit rows, AD-group authorization, keyboard operability and the English UI. CON-001, CON-002, CON-003, CON-004, CON-005, CON-006, CON-007, CON-008, CON-009, CON-011, CON-012, CON-013, CON-017, CON-018, CON-021. NFR-003, NFR-004, NFR-005, NFR-006, NFR-008, NFR-009 | Test Designer (TC-NNN), Tester, on the CI run of the project build |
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

**Mandatory test case.** The AC-005 path — a clocking press held in localStorage, retried for up to 5 minutes, stored with the client timestamp, a duplicate POST rejected by its idempotency key — is the Development Case's mandatory Test Case. It is the evidence for AC-005, SS-08 and R008, and it is executed from Elaboration E-1, not first in Transition.

**Regression obligation.** Every iteration whose Construction work adds a use case re-executes the Test Cases of the use cases already built. A use case is not counted as still passing because it passed in an earlier iteration.

**Coverage measure.** Coverage is counted against the use-case boundary: a use case is covered when a Test Case links to it and to the declared requirement it refines. All eleven use cases are Must, so a use case with no Test Case is a finding, not a deferred item. AC-005 is additionally covered at the Elaboration Architecture Test Execution, before its owning use case is fully built.

### Resources and monitoring

- **Roles.** Test Manager (this Evaluation Mission, the verdict per iteration), Test Designer (TC-NNN, each with a `Tests` link), Tester (execution on the hosted CI and against the stand-ins), Test Analyst (coverage against the use-case boundary). The Development Case's intensity matrix sets their level per phase — Low here, Medium in Elaboration, Critical in Construction, High in Transition.
- **Environments.** The project build on the hosted CI (`.github/workflows/ci.yml`, CON-015, which never deploys and holds no production credential), the CON-017 stand-in OIDC issuer, and the CON-017 stand-in directory including entries whose job title and extension are empty. No environment is planned for the real Keycloak or AD: that validation is Infrastructure's.
- **Monitoring.** The CI run of the project build is the quality signal of the build; the SCM issue tracker is the only defect record. Both are read per iteration, not summarised from memory.
- **Size.** No test effort is estimated in hours, days or person-weeks — this project measures tokens and elapsed time, and no phase has closed so no measured actual exists. The first measured spend is recorded at the Inception close, and every later forecast is built from that measurement (CON-016).

### Testing Risks

Each risk below is already scored and owned in the Risk List; what is stated here is the test consequence and what is done if it comes true.

| Risk | Test consequence | What is done if it comes true |
|---|---|---|
| R001 — AD attributes may be empty across the three offices | The directory's empty-attribute path would only be discovered against real AD if the stand-in did not carry it | The stand-in directory carries entries with empty job title and extension from Elaboration E-1; the affected field renders empty and no default is invented |
| R006 — the clocking page script inside Razor Pages may not hold NFR-001's two thresholds | The page-load measure cannot be approximated by a server-response measure | Both thresholds are measured as the employee experiences them, including the script; a deviation is raised as a Change Request, never self-granted |
| R008 — a retried clocking POST may be accepted twice | A duplicate on a day is a silent error the CSV would export as a fact | The duplicate path is a Test Case against the store from Elaboration E-1, verifying one stored row per press |
| R010 — the acceptance criteria are conditions on people on the corporate network | AC-001..AC-005 cannot close on CI evidence alone | Each AC is bound to the iteration and the evidence that closes it; human validation is recorded as queue time, not as agent work |
| R003 — the human validation of the real Keycloak and AD arrives late | Nothing in the team's own evidence substitutes for it | The team proves the whole path against the stand-ins; the gap stays named until the validation arrives |

## Test Summary
**No test has been executed.** Nothing in the declared scope is implemented in Inception: the Implementation discipline runs in this phase for the build state at the head of `main` only, and the Iteration Plan states that no acceptance criterion is verified by test here. This section therefore records what is observed, and claims no pass or fail.

Observation read from the SCM at this iteration (2026-12-19), not carried from an earlier iteration:

| Signal | Observation | What it says about quality |
|---|---|---|
| Build of the project `.github/workflows/ci.yml`, declared build of record by the Integrator: run 50516901981, commit 0c1a5babc04e41802b38102c26e2170f5f071f13, branch `main` | success | The build environment stands up and produces the project's executable build. It says nothing about behaviour — no use case is exercised by it yet |
| Latest `main`-branch run of the same workflow: run 50524225789, commit ab5379b38fd1d37dea802c1c860ba0e16a0b1d18 | success, started 2026-12-19 18:33:28Z, completed 2026-12-19 18:34:53Z | The head of `main` compiles and passes its pipeline; still no use case is exercised. The declared build of record remains run 50516901981 — the Integrator's Architecture Build in Elaboration E-1 re-establishes the build at the then-head of `main` (R011) |
| SCM issue tracker, all states | no issue recorded | No defect and no change request exists; the defect ledger is empty |

**Evidence state of the declared items.** Every item listed in Test Scope is at *planned* — its evidence source is assigned, none executed. AC-005 is the one criterion whose mechanism is stated (SS-08, specified in UC-001); it is still unexecuted, and binds to Elaboration E-1 for the retry and duplicate-rejection path and to Transition T-1 for the boundary measure.

**What the mission does not claim.** That the portal works, that any requirement is met, or that any acceptance criterion is verified. The mission claims only the basis on which those will be judged.

## Defects and Incidents

**No defect and no incident is recorded.** The SCM issue tracker holds no issue in any state.

**The defect ledger is the SCM issue tracker** — one record per defect, carrying its state, its labels, the Test Case that showed it and the build run that proves the fix. No second defect ledger is kept. Priority is the Change Control Manager's; the test effort contributes the reproduction, the Test Case and the severity evidence.

```plantuml
@startuml
title Portal — defect lifecycle: the SCM issue tracker is the only defect ledger

start

:Test Case fails —
expected behaviour stated by a declared requirement or constraint;

:Raise a change request in the SCM issue tracker;
note right
  One record per defect: its state, its labels,
  the Test Case and the build run that showed it.
  No separate defect ledger is kept.
end note

:Change Control Manager assigns priority;
note right
  Priority is the Change Control Manager's.
  The test effort contributes the reproduction and the severity evidence.
end note

if (does the fix change declared scope or a constraint?) then (yes)
  :The CCB decides — a change request, not a test decision;
else (no)
  :Fix implemented and integrated;
endif

:Re-run the failing Test Case and the iteration's regression set;

if (does it pass?) then (yes)
  :Close the change request, citing the run that proves it;
else (no)
  :The change request stays in the tracker;
endif

:Outcome reported in the Test Evaluation Summary;
stop
@enduml
```

## Conclusions
**Mission verdict — Inception: MISSION MET for the planning scope.** The Evaluation Mission is fixed, every declared requirement, acceptance criterion and constraint carries an evidence source it can actually be closed by, the testing risks are named against the items they threaten, and the defect ledger and regression obligation are stated. No result is claimed for behaviour that does not exist — and that is the correct outcome for Inception, in any of its iterations.

**Observation of this iteration.** The SCM read at this iteration records the declared build of record as run 50516901981 at commit 0c1a5bab (`main`, success), the latest `main`-branch run as 50524225789 at commit ab5379b (success, completed 2026-12-19 18:34:53Z), and the issue tracker empty. Neither run exercises a use case; no acceptance criterion is verified. R011 carries the build-state observation in the Risk List and is re-read at the Integrator's Architecture Build in Elaboration E-1.

**Testability assessment.** Of the declared items, the portal's own behaviour — clocking, news, directory, category link, CSV contract, audit rows, authorization, UI baseline — is closable by the team's Test Cases against the CON-017 stand-ins and the hosted CI. The response-time thresholds, network reachability and the five acceptance criteria tied to 200 employees are closable only by human measurement on Infrastructure's estate, and are bound to Transition T-1. The operational constraints (CON-010, CON-014, CON-015, CON-016, CON-020) and COMP-012's PortalEndpoint binding (NFR-007) are verified by inspection of the record and get no Test Case. No declared item was found untestable for a reason the team could fix.

**Test scope boundary.** The twelve components COMP-001..COMP-012 the Software Architecture Document declares are the units under test; the evidence seam is named per component family in Test Scope, including COMP-012's PortalEndpoint closed by inspection of the record.

**Recommendation for Elaboration E-1.** Open the Test Designer's turn with the three High-volatility use cases — UC-001, UC-007, UC-009 — and make the AC-005 retry and duplicate-rejection path the first mandatory Test Case (R006, R008). Build the stand-in directory with empty job title and extension entries before the directory Test Cases are written (R001). Measure NFR-001's two thresholds as the employee experiences them from the first executable architecture so a deviation surfaces in Elaboration and not in Transition (R006). Keep AC-001..AC-005 bound to the human measurement that closes them and record that measurement as queue time (R010). Re-establish the project build at the then-head of `main` before any component build rests on it (R011).

