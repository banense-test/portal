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

