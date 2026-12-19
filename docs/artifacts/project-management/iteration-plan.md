## Document Control
- Phase: Inception
- Status: Draft — Inception iteration 2
- Milestone Target: Lifecycle Objectives (LCO)
## Iteration Objectives
**Inception, iteration 2 — the correction iteration.** The stakeholder withheld the sanction to advance past the LCO with two Major findings open on the Software Architecture Document (Software Architecture Document#F1, Software Architecture Document#F2) and two Minors recorded on other artifacts. This iteration closes those findings and returns the corrected baseline to the LCO review; it adds no scope.

| # | Objective | Evidence that closes it |
|---|---|---|
| O1 | Every finding open on the Inception baseline is corrected: the two Major findings on the Software Architecture Document and the two Minor findings on the Development Case and the Use-Case Model | Software Architecture Document#F1, #F2 corrected; Development Case#F1 corrected; Use-Case Model#F1 corrected |
| O2 | The register is re-scored against what the SCM observes now — the project build at the head of `main` is green | Risk List — R011 re-scored; the head-of-main run state recorded |
| O3 | The roadmap carries the second Inception iteration and the gate that ordered it; the current and next iteration plans are rebaselined on the measured actual of a closed iteration | Iteration Plan — Plan and Milestones, Resources |
| O4 | The corrected baseline is in a state the stakeholder can confirm at the LCO gate | Evaluation Criteria, and the LCO milestone review |

**Out of these objectives this iteration.** No functional behaviour is implemented in Inception, in either iteration. The Implementation discipline runs here for the build state at the head of `main` only, not for component implementation, which is Construction's stage. No acceptance criterion is verified by test this iteration; each is bound to the iteration whose exit criteria will name it (see Evaluation Criteria).

**What this iteration does not do.** It does not re-open the declared scope, which the stakeholder confirmed, and it does not re-run the Inception stages that closed without a finding — the Vision, the Supplementary Specification, the use-case survey and the architecture decomposition stand as baselined.
## Plan and Milestones
### Coarse Roadmap

Eight iterations across four phases, seven milestone markers, four stakeholder confirmation gates. The rubber profile's starting point for iteration count is Inception 5 % / Elaboration 20 % / Construction 65 % / Transition 10 %; this roadmap bends it toward Elaboration and toward a second Inception iteration, and states why. Total count 8 sits inside the 6 ± 3 rule.

| Phase | Iterations | Milestone | Milestone exit question |
|---|---|---|---|
| Inception | I-1, I-2 | LCO | Do the stakeholders agree on the scope, is the project viable, are the initial risks identified and answered? |
| Elaboration | E-1, E-2 | LCA | Is the architecture baselined and proven against the three architecturally significant use cases, and is the plan for Construction credible? |
| Construction | C-1, C-2, C-3 | IOC | Is the system usable end to end by the declared actors in the test environment? |
| Transition | T-1 | PR | Are the acceptance criteria met and is the product ready for Infrastructure to deploy? |

**Why the profile bends.**

- **Inception holds two iterations.** I-1 produced the whole declared baseline, but the stakeholder withheld the sanction to advance past the LCO with two Major findings open on the Software Architecture Document (Software Architecture Document#F1, Software Architecture Document#F2) — an audit append on the ordinary clocking press path that the Designer would have built from, and two declared requirements left untraced in the tree. A Major finding is reworked before any role consumes the artifact again, and the milestone is not sanctioned while it is open; the gate's own answer is what orders I-2.
- **Elaboration holds two iterations** because the architectural risk concentrates there — three High-volatility use cases (UC-001, UC-007, UC-009) and the risks scored against them (R001, R003, R006, R009), including the one architecture-baseline gate the process runs.
- **Construction holds three iterations** rather than the profile's default share because the declared scope is eleven use cases over a fixed visual layer and a pinned stack: less behaviour to build, more integration to verify.
- **Transition holds one iteration** with no user-training cycle — the portal is declared to need none (AC-004, NFR-009) and its deployment is Infrastructure's (CON-015).

**Two currencies, never added.** Agent work is measured in tokens and in elapsed time; human gates are measured in days of queue time — waiting, not working. The two are reported side by side and never summed. One measured actual exists: Inception iteration 1 recorded 8,301,832 tokens of agent work, 0:27:53 of agent elapsed time and 0:00:00 of measured stakeholder queue time inside the iteration (Iteration Assessment). No forecast figure is quoted for I-2 or for any later iteration while the phase is open; the measured actual is recorded at each phase close and replaces every assumed share from then on (CON-016 — no token cap exists and none is set; declared scope is never cut or deferred to fit an estimate).

**A human gate is a risk, not an estimate.** Each of the four gates above is bounded in the Risk List (R004): ceiling 14 days of queue time, after which the process suspends and nothing is auto-filled. Its measured queue time is reported apart. No gate is given a forecast, and no calendar date is projected from any figure in this plan — the diagrams below are unanchored.

```plantuml
@startgantt
title Portal — iteration sequence, milestones and human gates (unanchored, no dates)

[I-1 Inception] lasts 1 days
[I-2 Inception] lasts 1 days
[E-1 Elaboration] lasts 1 days
[E-2 Elaboration] lasts 1 days
[C-1 Construction] lasts 1 days
[C-2 Construction] lasts 1 days
[C-3 Construction] lasts 1 days
[T-1 Transition] lasts 1 days

[I-2 Inception] starts at [I-1 Inception]'s end
[E-1 Elaboration] starts at [I-2 Inception]'s end
[E-2 Elaboration] starts at [E-1 Elaboration]'s end
[C-1 Construction] starts at [E-2 Elaboration]'s end
[C-2 Construction] starts at [C-1 Construction]'s end
[C-3 Construction] starts at [C-2 Construction]'s end
[T-1 Transition] starts at [C-3 Construction]'s end

[LCO] happens at [I-2 Inception]'s end
[LCA] happens at [E-2 Elaboration]'s end
[IOC] happens at [C-3 Construction]'s end
[PR] happens at [T-1 Transition]'s end

[Gate A - LCO confirmation] happens at [LCO]'s end
[Gate B - LCA confirmation] happens at [LCA]'s end
[Gate C - IOC confirmation] happens at [IOC]'s end
[Gate D - PR confirmation] happens at [PR]'s end
@endgantt
```

Each bar is a sequencing token, not a duration. An iteration ends when its exit criteria pass, not when a span elapses. The four gates are the only places the roadmap waits on a human, and each is bounded by R004.

```plantuml
@startuml
title Portal — the coarse roadmap: milestone sequence, iteration boundaries, and the gate that ordered the second Inception iteration

start

:Inception — I-1
Environment · Requirements · Project Management · Analysis & Design ·
Implementation · Test · Deployment · Configuration & Change Management;
:LCO — Lifecycle Objectives;
note right
  Exit question: is the declared scope agreed, the project viable,
  and the initial risks identified and answered?
end note

if (Gate A — stakeholder confirms the LCO?) then (no — withheld)
  :Inception — I-2, the correction iteration
SAD F1 and F2 corrected; DC F1 and UCM F1 corrected;
  :LCO — Lifecycle Objectives, re-reviewed on the corrected baseline;
  :Gate A — asked again, once;
else (yes)
  :proceed to Elaboration;
endif

:Elaboration — E-1, E-2
Architecture Baseline on UC-001, UC-007, UC-009; the other eight use cases detailed;
:LCA — Lifecycle Architecture;

if (Gate B — stakeholder confirms the LCA?) then (no)
  :another iteration in the phase the policy names — never a scope cut;
  stop
else (yes)
  :Construction — C-1, C-2, C-3
the eleven use cases implemented, integrated and tested end to end;
  :IOC — Initial Operational Capability;
endif

if (Gate C — stakeholder confirms the IOC?) then (no)
  :another iteration in the phase the policy names — never a scope cut;
  stop
else (yes)
  :Transition — T-1
acceptance tests over the whole declared scope; Release Notes;
  :PR — Product Release;
endif

if (Gate D — stakeholder confirms the PR?) then (yes)
  :close the cycle — deployment is Infrastructure's (CON-015);
else (no)
  :another iteration;
endif

stop

legend right
  Eight iterations across four phases.
  The remedy for a phase that does not close is another iteration.
  Declared scope is never cut, and adding agent roles is never the remedy.
  Business Modeling is inactive (business-process-led = false);
  Capsule Designer — real-time-system = false.
endlegend
@enduml
```

The findings named in the diagram's second Inception block are Software Architecture Document#F1 (Major), Software Architecture Document#F2 (Major), Development Case#F1 (Minor) and Use-Case Model#F1 (Minor); their correction is the work of this iteration (see Current Iteration Plan).

### Current Iteration Plan

Inception iteration 2, work items in the order the IARI DEVELOPMENT PROCESS runs them. Every work item is a stage the process runs in this phase, owned by its role. No work item carries a size in hours, days, weeks or person-anything: this system measures tokens and elapsed time, and no phase has closed so no phase spend actual exists to forecast the phase from. The one measured actual is that of Inception iteration 1 — 8,301,832 tokens of agent work and 0:27:53 of agent elapsed time (Iteration Assessment) — and it is recorded here as the base the next phase's forecast will be built from, not as a per-iteration forecast for I-2.

| # | Work item (process stage) | Owner role | Discipline / intensity | Produces | Exit condition |
|---|---|---|---|---|---|
| 1 | Prepare Environment for an Iteration | Process Engineer | Environment — High | Development Case | Development Case#F1 corrected — the trigger-activation diagram embedded once, referenced from Disciplines and Intensity |
| 2 | Vision & Glossary | System Analyst | Requirements — Critical | Vision | No finding on the Vision — preserved as baselined; the stage re-reads it and changes nothing |
| 3 | Use-Case Model | System Analyst | Requirements — Critical | Use-Case Model | Use-Case Model#F1 corrected — the UC-001 activity diagram carries alternative A1 and agrees with its flow text |
| 4 | Supplementary Specification | System Analyst | Requirements — Critical | Supplementary Specification | No finding on the Supplementary Specification — preserved as baselined; SS-03 stands as the audited-event authority the SAD correction cites |
| 5 | Project Initiation | Project Manager | Project Management — High | Risk List | R011 re-scored against the build state the SCM observes at the head of `main` (run 50516901981, success); every other risk re-read against what the iteration proved |
| 6 | Project Initiation | Project Manager | Project Management — High | Iteration Plan | The roadmap carries I-2 and the gate that ordered it; the current plan is I-2's and the next plan is E-1's |
| 7 | Candidate Architecture | Software Architect | Analysis & Design — Medium | Software Architecture Document | Software Architecture Document#F1 corrected — no audit append on the ordinary clocking press path, SS-03 cited as the audited-event authority; Software Architecture Document#F2 corrected — NFR-002 and NFR-007 registered in the Traceability table |
| 8 | Build Environment Setup | Integrator | Implementation — Medium | Implementation Model (in the SCM) | The project build at the head of `main` is observed green at the commit the run names; the CI holds no credential and never deploys (CON-015) |
| 9 | Test Plan | Test Manager | Test — Low | — (Test Plan OPTIONAL, trigger not fired) | No test is executed in Inception; the Test Evaluation Summary stands as baselined and claims no result for behaviour that does not exist |
| 10 | Deployment Strategy | Deployment Manager | Deployment — Low | `docs/DEPLOYMENT_STRATEGY.md` | No change requested — the document stands |
| 11 | CM Strategy Setup | Configuration Manager | Configuration & Change Management — Medium | `docs/BRANCHING_STRATEGY.md` | No change requested — the document stands |
| 12 | Change Request Management | Change Control Manager | Configuration & Change Management — Medium | — (Change Request ledger only once a change request exists) | No change request exists — the ledger is not opened |
| 13 | Iteration close | Integrator | Implementation — Medium | Implementation Model (in the SCM) | The approved iteration-close pull request is merged where one exists, and its baseline tagged |
| 14 | Iteration close | Project Manager | Project Management — High | Iteration Assessment | Objectives met or missed against the Evaluation Criteria, recorded before the milestone review reads it |
| 15 | LCO milestone review | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | — | Review Record | Every lens has inspected the artifacts its work order names; every concern answered |
| 16 | LCO confirmation gate | stakeholder (STK-001) | — | — | Asked once, by the Management Reviewer, after a satisfactory review; days of queue time, bounded by R004 |

Work items 1, 2, 3, 4, 5, 6, 7 and 8 are the stages where this iteration's findings and the new build observation land. Work items 9 to 12 are stages the process runs in the phase that this iteration does not change; item 12 records the absence of a change request rather than an omission.

```plantuml
@startgantt
title Portal — Inception I-2 work items in process order and the LCO gate (unanchored, no dates)

[Process Engineer - Development Case correction] lasts 1 days
[System Analyst - Use-Case Model correction] lasts 1 days
[Project Manager - Iteration Plan and Risk List] lasts 1 days
[Software Architect - SAD correction] lasts 1 days
[Integrator - build state at head of main] lasts 1 days
[Test Manager - Test Plan stage] lasts 1 days
[Deployment Manager - Deployment Strategy] lasts 1 days
[Configuration Manager - Branching Strategy] lasts 1 days
[Change Control Manager - Change Request Management] lasts 1 days
[Integrator - iteration close merge and baseline tag] lasts 1 days
[Project Manager - Iteration Assessment] lasts 1 days
[LCO milestone review] lasts 1 days
[Stakeholder LCO confirmation gate] lasts 1 days

[System Analyst - Use-Case Model correction] starts at [Process Engineer - Development Case correction]'s end
[Project Manager - Iteration Plan and Risk List] starts at [System Analyst - Use-Case Model correction]'s end
[Software Architect - SAD correction] starts at [Project Manager - Iteration Plan and Risk List]'s end
[Integrator - build state at head of main] starts at [Software Architect - SAD correction]'s end
[Test Manager - Test Plan stage] starts at [Integrator - build state at head of main]'s end
[Deployment Manager - Deployment Strategy] starts at [Test Manager - Test Plan stage]'s end
[Configuration Manager - Branching Strategy] starts at [Deployment Manager - Deployment Strategy]'s end
[Change Control Manager - Change Request Management] starts at [Configuration Manager - Branching Strategy]'s end
[Integrator - iteration close merge and baseline tag] starts at [Change Control Manager - Change Request Management]'s end
[Project Manager - Iteration Assessment] starts at [Integrator - iteration close merge and baseline tag]'s end
[LCO milestone review] starts at [Project Manager - Iteration Assessment]'s end
[Stakeholder LCO confirmation gate] starts at [LCO milestone review]'s end
@endgantt
```

```plantuml
@startuml
title Portal — Inception I-2 critical chain: sequential agent stretches from iteration start to the LCO gate

start

:Process Engineer — Development Case correction
Environment — High
Development Case finding F1: one copy of the trigger diagram;

:System Analyst — Use-Case Model correction
Requirements — Critical
Use-Case Model finding F1: the UC-001 activity diagram shows A1;

:Project Manager — Risk List and Iteration Plan
Project Management — High
R011 re-scored against the observed build state; the roadmap carries I-2;

:Software Architect — candidate architecture correction
Analysis & Design — Medium
the two Major findings corrected: the audit append comes off the ordinary
clocking press path, and NFR-002 and NFR-007 are registered;

:Integrator — build state at the head of main
Implementation — Medium
run 50516901981, success, commit 0c1a5bab;

:Deployment Manager and Configuration Manager
Deployment — Low · Configuration & Change Management — Medium
no change requested; docs/DEPLOYMENT_STRATEGY.md and
docs/BRANCHING_STRATEGY.md stand;

:Change Control Manager — no change request exists
the ledger is not opened;

if (an iteration-close pull request exists?) then (yes)
  :Integrator — merge the approved iteration-close PR and tag the baseline;
else (no)
  :no iteration-close pull request this iteration;
endif

:Project Manager — Iteration Assessment
records the objectives met or missed against the Evaluation Criteria;

:LCO milestone review
Reviewer -> Business Reviewer -> Management Reviewer -> Review Coordinator;

:Stakeholder LCO confirmation gate
human queue time — days of waiting, no estimate;

stop

legend right
  Forecast base: the one measured actual — Inception I-1 recorded 8,301,832 tokens
  of agent work and 0:27:53 of agent elapsed time, with 0:00:00 measured
  stakeholder queue time inside that iteration. The two clocks are never summed,
  and the end-of-iteration gate's own queue is not measured.
  No token cap exists and none is set (CON-016).
  The human gate is risk R004 — ceiling 14 days of queue time, after which the
  process suspends and nothing is auto-filled.
  Business Modeling is inactive (business-process-led = false);
  Capsule Designer — real-time-system = false.
endlegend
@enduml
```

### Next Iteration Plan

Elaboration iteration 1 — built now because its dependencies are resolved by this baseline, and no further. Its fine plan carries work items only; no work item carries a size, because no phase has closed and no phase-level measured actual exists to forecast from.

| # | Work item (process stage) | Owner role | Discipline / intensity | Produces |
|---|---|---|---|---|
| 1 | Development Case · Contribution Guide | Process Engineer | Environment — Medium | Development Case, `docs/CONTRIBUTING.md` |
| 2 | Use-Case Specification | System Analyst | Requirements — High | Use-Case Model, Vision, Supplementary Specification — the eight outlined use cases detailed |
| 3 | Use-Case Detail & NFR Thresholds | Requirements Specifier | Requirements — High | Supplementary Specification, Use-Case Model |
| 4 | Use-Case Storyboard | User Interface Designer | Requirements — High | Supplementary Specification, Use-Case Model |
| 5 | Architecture Baseline · Architectural Proof-of-Concept | Software Architect | Analysis & Design — Critical | Software Architecture Document — the three High-volatility use cases (UC-001, UC-007, UC-009) carried through; the version policy of R009 resolved against the registry |
| 6 | Analysis Classes · Design Model | Designer | Analysis & Design — Critical | Design Model |
| 7 | Capsules, Protocols and Signals | Capsule Designer | — | No turn: `real-time-system = false` |
| 8 | Data Model | Database Designer | Analysis & Design — Critical | Design Model (data model inline: the Data Model OPTIONAL trigger did not fire) |
| 9 | Boundary Classes and Navigation Map | User Interface Designer | Analysis & Design — Critical | Design Model |
| 10 | Detailed Business Process Analysis | Business Process Analyst | — | No turn: Business Modeling inactive |
| 11 | Executable Architecture | Implementer | Implementation — Medium | Implementation Model (in the SCM) |
| 12 | Code Review (evolutionary architectural mechanism) | Code Reviewer | Implementation — Medium | Review Record |
| 13 | PoC Winner Selection · Architecture Baseline Gate | Software Architect | Implementation — Medium | Software Architecture Document — the baseline gate on the architecture build |
| 14 | Architecture Build | Integrator | Implementation — Medium | Implementation Model (in the SCM) — the project build re-established at the head of `main` before any component build rests on it (R011) |
| 15 | Elaboration Planning | Project Manager | Project Management — Medium | Iteration Plan, Risk List |
| 16 | Test Plan | Test Manager | Test — Medium | Test Evaluation Summary evolved from the Inception mission — its Test Summary section recording the first executed results |
| 17 | Test Cases | Test Designer | Test — Medium | Test Case — the AC-005 retry and duplicate-rejection path is a mandatory test case |
| 18 | Architecture Test Execution | Tester | Test — Medium | Test Case |
| 19 | Test Ideas & Coverage Analysis | Test Analyst | Test — Medium | Test Case |
| 20 | Deployment Topology | Deployment Manager | Deployment — Low | No standalone Deployment Model: the Deployment Model OPTIONAL trigger did not fire — topology is a section of the Software Architecture Document |
| 21 | Baseline Identification Scheme | Configuration Manager | Configuration & Change Management — Medium | `docs/BRANCHING_STRATEGY.md` |
| 22 | Change Control | Change Control Manager | Configuration & Change Management — Medium | Change Request ledger, once a change request exists |

**Two adjustments carried in from the Inception iteration 1 assessment.** (a) Work item 14 re-runs the project build at the head of `main` before any component or architecture build rests on it — R011's avoid stage, unchanged in substance. (b) Work item 16 evolves the Test Evaluation Summary from the Inception mission rather than creating it, its mission and testability basis preserved and its Test Summary section recording the first executed results.

**The one question Elaboration 1 must answer.** Whether the architecture baselined on UC-001, UC-007 and UC-009 holds the three things the register is scored against: the clocking page's page-level script inside Razor Pages without an SPA (R006, AC-005, NFR-001), the read-only LDAP read with empty AD attributes (R001, CON-006), and the CSV export contract (FR-009, CON-009). Its exit criteria are written when it becomes the current plan — this plan is not fine-grained beyond one iteration.

```plantuml
@startuml
title Portal — Elaboration E-1 stage sequence, owned by the roles the process runs there

start

:Process Engineer — Development Case · Contribution Guide
Environment — Medium;

:System Analyst — Use-Case Specification
:Requirements Specifier — Use-Case Detail and NFR Thresholds
:User Interface Designer — Use-Case Storyboard
Requirements — High
the eight outlined use cases are detailed;

:Software Architect — Architecture Baseline
:Designer — Analysis Classes · Design Model
:Database Designer — data model inside the Design Model
:User Interface Designer — Boundary Classes and Navigation Map
Analysis & Design — Critical
the three architecturally significant use cases carry it:
UC-001, UC-007, UC-009;

:Implementer — Executable Architecture
:Code Reviewer — Code Review
:Software Architect — Architecture Baseline Gate
:Integrator — Architecture Build
Implementation — Medium;

:Project Manager — Elaboration Planning
Iteration Plan, Risk List;

:Test Manager — Test Plan stage
:Test Designer — Test Cases
:Tester — Architecture Test Execution
:Test Analyst — Test Ideas and Coverage Analysis
Test — Medium;

:Deployment Manager — Deployment Topology
Deployment — Low;

:Configuration Manager — Baseline Identification Scheme
:Change Control Manager — Change Control
Configuration & Change Management — Medium;

:Integrator — merge the approved iteration-close PR and tag the baseline;

:Project Manager — Iteration Assessment;

:LCA milestone review
Reviewer -> Business Reviewer -> Management Reviewer -> Review Coordinator;

:Stakeholder LCA confirmation gate — human queue time;

stop

legend right
  No step above forecasts a token spend: no phase has closed yet,
  so no phase-level measured actual exists to forecast from.
  The Architecture Baseline stage resolves the recorded version
  policy (.NET 10, PostgreSQL 18 major pinned) against the registry (R009).
  The Architectural Proof-of-Concept, the Deployment Model and the
  User-Interface Prototype are OPTIONAL artifacts whose triggers did not fire
  (Development Case, Optional Artifact Triggers): no PoC candidate exists and
  no standalone Deployment Model is written — topology is a section of the SAD.
  Business Modeling is inactive; Capsule Designer: real-time-system = false.
endlegend
@enduml
```

## Resources
The agent role profile of the project: which role works in the iterations of which phase, and which role does not work at all. The IARI DEVELOPMENT PROCESS is the plan the engine runs, tailored by this project's Development Case.

| Role | I-1, I-2 Inception | E-1, E-2 Elaboration | C-1 to C-3 Construction | T-1 Transition |
|---|---|---|---|---|
| Process Engineer | at work — Environment, High | at work — Environment, Medium | at work — Environment, Low | at work — Environment, Low |
| System Analyst | at work — Requirements, Critical | at work — Requirements, High | at work — Requirements, Medium | at work — Requirements, Low |
| Requirements Specifier | — | at work — Requirements, High | at work — Requirements, Medium | — |
| Software Architect | at work — Analysis & Design, Medium | at work — Analysis & Design, Critical; Implementation, Medium | at work — Analysis & Design, High; Implementation, High | at work — Analysis & Design, Low |
| Designer | — | at work — Analysis & Design, Critical | at work — Analysis & Design, High | at work — Analysis & Design, Low |
| Database Designer | — | at work — Analysis & Design, Critical | at work — Analysis & Design, High | at work — Analysis & Design, Low |
| User Interface Designer | — | at work — Requirements, High; Analysis & Design, Critical | at work — Analysis & Design, High | — |
| Capsule Designer | no turn — `real-time-system = false` | no turn | no turn | no turn |
| Business Process Analyst | no turn — `business-process-led = false` | no turn | no turn | no turn |
| SoftwareArchaeologist | no turn — Discovery inactive | no turn | no turn | no turn |
| Implementer | — | at work — Implementation, Medium | at work — Implementation, Critical | at work — Implementation, Medium |
| Integrator | at work — Implementation, Medium | at work — Implementation, Medium | at work — Implementation, Critical | at work — Implementation, Medium |
| Code Reviewer | — | at work — Implementation, Medium | at work — Implementation, Critical | at work — Implementation, Medium |
| Test Manager | at work — Test, Low | at work — Test, Medium | at work — Test, Critical | at work — Test, High |
| Test Designer | — | at work — Test, Medium | at work — Test, Critical | at work — Test, High |
| Tester | — | at work — Test, Medium | at work — Test, Critical | at work — Test, High |
| Test Analyst | — | at work — Test, Medium | at work — Test, Critical | at work — Test, High |
| Deployment Manager | at work — Deployment, Low | at work — Deployment, Low | no stage in this phase's discipline order | at work — Deployment, Critical |
| Technical Writer | — | — | at work — Deployment, Medium | at work — Deployment, Critical |
| Configuration Manager | at work — Cfg & Change Mgmt, Medium | at work — Cfg & Change Mgmt, Medium | at work — Cfg & Change Mgmt, High | at work — Cfg & Change Mgmt, Medium |
| Change Control Manager | at work — Cfg & Change Mgmt, Medium | at work — Cfg & Change Mgmt, Medium | at work — Cfg & Change Mgmt, High | at work — Cfg & Change Mgmt, Medium |
| Project Manager | at work — Project Management, High | at work — Project Management, Medium | at work — Project Management, High | at work — Project Management, Medium |
| Reviewer, Business Reviewer, Management Reviewer, Review Coordinator | milestone review — LCO | milestone review — LCA | milestone review — IOC | milestone review — PR |

**No role is added to recover the withheld sanction.** Inception I-2 runs the same role profile as I-1 — the roles the process runs in an Inception iteration, corrected where a finding names them. Twenty roles executing at once multiply spend and coordination overhead without shortening the stretch that holds the iteration open.

**Human gates — the only human-facing stretches.** The four milestone confirmation gates (A to D above) are the only places a human is awaited. Each is asked once, by the Management Reviewer, and is quoted in days of queue time — never as agent work, never added to it, and never forecast. Each is bounded by R004. The LCO gate was asked once at the end of I-1 and its sanction was withheld; the question is asked again at the end of I-2, once.

**Parallelism.** The plan adds no agent role to recover a slipped iteration. Where a phase does not close, the remedy is another iteration.

```plantuml
@startuml
title Portal — agent role profile across the phase roadmap

start

:Inception — I-1 and I-2;
note right
  at work: Process Engineer, System Analyst, Project Manager,
  Software Architect, Integrator, Test Manager, Deployment Manager,
  Configuration Manager, Change Control Manager
  plus the milestone lenses: Reviewer, Business Reviewer,
  Management Reviewer, Review Coordinator
end note

:Elaboration — E-1 and E-2;
note right
  joined by: Requirements Specifier, User Interface Designer,
  Designer, Database Designer, Implementer, Code Reviewer,
  Test Designer, Tester, Test Analyst
end note

:Construction — C-1 to C-3;
note right
  joined by: Technical Writer (User Documentation);
  Test Manager writes the Test Evaluation Summary
end note

:Transition — T-1;
note right
  Deployment Manager — Production Deployment;
  Technical Writer — User Documentation Finalization;
  Test Designer, Tester, Test Analyst, Test Manager — acceptance tests
end note

:No turn in any phase;
note right
  Business Process Analyst — business-process-led = false
  Capsule Designer — real-time-system = false
  SoftwareArchaeologist — Discovery inactive
end note

stop
@enduml
```
## Use Cases and Scenarios Addressed
The scope of an iteration is a selected set of use cases, by identifier. Inception iteration 2 selects the same declared baseline Iteration 1 baselined — eleven use cases traced 1:1 to FR-001..FR-011, three of them specified. It adds no use case and drops none: what it corrects is the diagram of UC-001 that Use-Case Model#F1 names, and the sequence of UC-001 that Software Architecture Document#F1 names.

| UC | Traces to | Volatility | Inception I-2 | Scenarios addressed this iteration |
|---|---|---|---|---|
| UC-001 | FR-001 | High | Specified — corrected | Main flow; A1 completed pair today (Use-Case Model#F1 — shown in the activity diagram); A2 network down at press time (AC-005); A3 clock-out never made (CON-001, CON-002) |
| UC-007 | FR-007 | High | Specified | Main flow; A1 empty AD job title or extension (R001); A2 LDAP unreachable; A3 no category / category filter |
| UC-009 | FR-009 | High | Specified | Main flow; A1 clock-in without clock-out; A2 day with no clocking; A3 no worker category; A4 corrected or inserted clocking |
| UC-002 | FR-002 | Low | Outlined — detailed in Elaboration E-1 | — |
| UC-003 | FR-003 | Low | Outlined — detailed in Elaboration E-1 | — |
| UC-004 | FR-004 | Low | Outlined — detailed in Elaboration E-1 | — |
| UC-005 | FR-005 | Low | Outlined — detailed in Elaboration E-1 | — |
| UC-006 | FR-006 | Medium | Outlined — detailed in Elaboration E-1 | — |
| UC-008 | FR-008 | Low | Outlined — detailed in Elaboration E-1 | — |
| UC-010 | FR-010 | Medium | Outlined — detailed in Elaboration E-1 | — |
| UC-011 | FR-011 | Medium | Outlined — detailed in Elaboration E-1 | — |

**Use-case allocation across the roadmap.** Each iteration selects its use cases by identifier. No use case is dropped: declared scope is a ceiling and is never cut to fit a plan, and a withheld gate is never answered by cutting one.

| Iteration | Use cases selected | What the iteration adds to them |
|---|---|---|
| Inception I-1 | UC-001..UC-011 baselined; UC-001, UC-007, UC-009 specified | The boundary, the actors, the mechanisms each UC includes, and the risks scored against them |
| Inception I-2 | UC-001 (activity diagram corrected), UC-007, UC-009 | The UC-001 activity diagram carries alternative A1; the UC-001 sequence carries no audit append on the ordinary press (Software Architecture Document#F1) |
| Elaboration E-1 | UC-001, UC-007, UC-009 | Architecture Baseline on the three High-volatility use cases; the other eight detailed |
| Elaboration E-2 | UC-002, UC-003, UC-004, UC-005, UC-006, UC-008, UC-010, UC-011 | Design Model for the news, category and HR-oversight use cases; executable architecture holds |
| Construction C-1 | UC-001, UC-007, UC-009 | Implemented, integrated and tested end to end |
| Construction C-2 | UC-002, UC-003, UC-004, UC-005, UC-006 | News implemented, integrated and tested; the featured-at-most-one invariant (CON-003) verified |
| Construction C-3 | UC-008, UC-010, UC-011 | Category assignment and HR oversight implemented; User Documentation written |
| Transition T-1 | UC-001..UC-011 | Acceptance tests over the whole declared scope; Release Notes |
## Evaluation Criteria
Two layers kept apart: **(a)** every acceptance criterion the stakeholder declared, cited by identifier — each addressed this iteration or deferred to a named iteration, none absent; and **(b)** this iteration's own exit criteria.

### (a) Declared acceptance criteria — AC-001..AC-005

| AC | The condition a reviewer verifies | Addressed in Inception I-2? | Bound to |
|---|---|---|---|
| AC-001 | An employee can clock in and out without help from HR or the development team | No — no behaviour is implemented in Inception | Deferred to Construction C-1 (UC-001 implemented, tested against the AC-005 path), then verified in Transition T-1 by acceptance test execution |
| AC-002 | An HR Administrator can publish a news item without technical assistance | No | Deferred to Construction C-2 (UC-003 implemented and tested), verified in Transition T-1 |
| AC-003 | Any employee finds a colleague's phone or email in under 10 seconds | No | Deferred to Construction C-1 (UC-007 implemented), verified in Transition T-1 |
| AC-004 | 80 % of employees complete at least one clocking with no prior training | No — a condition on 200 employees using the live portal on the corporate network | Deferred to Transition T-1; its mechanism is risk R010 — it cannot close on CI evidence alone |
| AC-005 | A clocking made while the corporate network is down for up to 5 minutes is not lost | Partly — the criterion is stated as SS-08 and specified in UC-001; nothing is executed | Deferred to Elaboration E-1 (Architecture Test Execution of the retry and duplicate-rejection path), verified in Transition T-1 |

No acceptance criterion is verified by test in Inception, in either iteration: the Implementation discipline runs here for the build state at the head of `main` only.

### (b) Inception iteration 1 exit criteria

| # | Exit criterion | Met by | Objective |
|---|---|---|---|
| EC-1 | Eleven use cases are baselined and each traces 1:1 to a declared requirement FR-001..FR-011 | Use-Case Model | O1 |
| EC-2 | Every cross-cutting mechanism the use cases depend on is stated once, outside the use-case boundary | Supplementary Specification SS-01..SS-11 | O2 |
| EC-3 | Every risk in the register carries probability, impact, the magnitude band of its exposure, a strategy, and a mitigation and contingency where accepted | Risk List R001..R010 | O3 |
| EC-4 | No High or Significant risk is recorded as accepted without the stakeholder's grant; each such risk names the class of the recorded pre-granted acceptance policy it falls in, or is left open for the round's question | Risk List — Risk Classification, Risk Register | O3 |
| EC-5 | The coarse roadmap carries the milestone sequence, the iteration boundaries and the agent role profile; the current and next iteration plans are fine-grained and carry no size in a unit this system does not measure | this plan — Plan and Milestones, Resources | O4 |
| EC-6 | No spend figure appears before a phase has closed; the two currencies are reported apart and never summed; no calendar date is projected | this plan; Risk List R004, R007 | O4 |
| EC-7 | The candidate architecture is named inside the recorded version policy | Software Architecture Document | O5 |
| EC-8 | The build environment runs and produces the executable build; the CI holds no credential and never deploys | Implementation Model in the SCM; `.github/workflows/` | O6 |
| EC-9 | The process, contribution, deployment and branching rules are recorded | Development Case, `docs/CONTRIBUTING.md`, `docs/DEPLOYMENT_STRATEGY.md`, `docs/BRANCHING_STRATEGY.md` | O7 |
| EC-10 | The Iteration Assessment records objectives met or missed against EC-1..EC-9 before the milestone review reads it | Iteration Assessment | O8 |
| EC-11 | Every OPTIONAL artifact whose trigger did not fire is omitted, and none is produced | Development Case — optional artifact triggers | O7 |

**LCO readiness.** The milestone is not this iteration's to declare. Its exit question is answered by the LCO milestone review (Reviewer → Business Reviewer → Management Reviewer → Review Coordinator) and then by the stakeholder's confirmation at Gate A. Until that answer arrives the phase is open.

### (b) Inception iteration 2 exit criteria

| # | Exit criterion | Met by | Objective |
|---|---|---|---|
| EC-12 | Software Architecture Document#F1 is corrected — no audit append on the ordinary clocking press path, and the corrected path cites SS-03 as the audited-event authority; the append-only audit insert stays on the correction/insertion path and the news and category paths | Software Architecture Document — Process View, sequence diagram of UC-001, Traceability | O1 |
| EC-13 | Software Architecture Document#F2 is corrected — NFR-002 and NFR-007 are registered in the Traceability table, each on the row that carries its realization | Software Architecture Document — Traceability | O1 |
| EC-14 | Development Case#F1 is corrected — the trigger-activation diagram is embedded once and referenced from Disciplines and Intensity | Development Case | O1 |
| EC-15 | Use-Case Model#F1 is corrected — the UC-001 activity diagram shows alternative A1 and agrees with its flow text | Use-Case Model | O1 |
| EC-16 | R011 is re-scored against the build state the SCM observes at the head of `main` (run 50516901981, success, commit `0c1a5bab`); no risk is recorded as retired without the artifact, result or observation that removes its cause | Risk List — Risk Register, Risk Mitigation and Contingency | O2 |
| EC-17 | The roadmap carries the second Inception iteration and the gate that ordered it; the current plan is I-2's and the next plan is E-1's; no work item carries a size in a unit this system does not measure; the one measured actual is recorded in both currencies, apart | this plan — Plan and Milestones, Resources | O3 |
| EC-18 | No declared scope is cut or deferred, and no agent role is added to recover the withheld sanction | this plan — Use Cases and Scenarios Addressed, Resources | O3 |
| EC-19 | The Iteration Assessment records the objectives met or missed against EC-12..EC-18 before the milestone review reads it | Iteration Assessment | O4 |

**LCO readiness.** The milestone is not this iteration's to declare. Its exit question is answered by the LCO milestone review (Reviewer → Business Reviewer → Management Reviewer → Review Coordinator) and then by the stakeholder's confirmation at Gate A, asked once. Until that answer arrives the phase is open.

