## Document Control
- Phase: Elaboration
- Status: Draft — Elaboration iteration 1
- Milestone Target: Lifecycle Architecture (LCA)
## Iteration Objectives
**Elaboration, iteration 1 — the architecture baseline iteration.** The LCO milestone was granted at its third ask, with the declared scope confirmed and the findings that held the gate cleared. Elaboration opens with the declared baseline and a measured Inception actual behind it (21,539,828 tokens of agent work, 1.2 h of agent elapsed time, 60 min of stakeholder queue time over three iterations — Iteration Assessment). This iteration proves the candidate architecture on the three High-volatility use cases and turns it into an executable mechanism the Implementer builds; it opens no scope.

| # | Objective | Evidence that closes it |
|---|---|---|
| O1 | The architecture is baselined and PROVEN on the three High-volatility use cases — UC-001 (clocking page script inside Razor Pages, R006), UC-007 (read-only LDAP read, R001), UC-009 (the CSV contract) | Software Architecture Document and Design Model carry the three realizations; the Implementer's executable architecture is in `src/` and the Integrator's Architecture Build runs green at the then-head of `main` (R011, its row) |
| O2 | The mechanisms the register's top technical risks name are built, not asserted — the empty-AD-attribute path (R001), the AC-005 retry with the idempotency key (R006, R008), the version pin inside the registry (R009) | Implementation Model in the SCM; Architecture Test Execution produces the first executed results, not a claim; R001, R006, R008, R009 re-read against them |
| O3 | The remaining eight use cases are detailed and the NFR thresholds are fixed in the Supplementary Specification | Use-Case Model; Supplementary Specification; User Interface Designer's storyboards |
| O4 | The Design Model carries the analysis classes, the design classes, the interface contracts, the physical schema and the navigation map the Architecture Baseline Gate accepts | Design Model; the Code Reviewer's findings; the Software Architect's Architecture Baseline Gate |
| O5 | The risk register is re-read against what Elaboration proved — nothing retired without the artifact, test result or observation that removes its cause; R011's avoid stage executed | Risk List; the build observation on its R011 row; the Iteration Assessment |

**Out of these objectives this iteration.** No product behaviour is implemented beyond the architectural mechanisms: the eleven use cases are implemented, integrated and tested in Construction. No use case is verified end to end by test this iteration — the architecture is tested, not the product. No acceptance criterion is verified by test here; each stays bound to the iteration whose exit criteria name it.

**What this iteration does not do.** It does not re-open the declared scope, confirmed at Gate A. It does not cut or defer any declared use case; the eleven stand. It does not add an agent role to shorten the iteration.
## Plan and Milestones
### Coarse Roadmap

Nine iterations across four phases, seven milestone markers, four stakeholder confirmation gates. The rubber profile's starting point for iteration count is Inception 5 % / Elaboration 20 % / Construction 65 % / Transition 10 %; this roadmap bends it toward Elaboration and toward a third Inception iteration, and states why. Total count 9 sits inside the 6 ± 3 rule.

| Phase | Iterations | Milestone | Milestone exit question |
|---|---|---|---|
| Inception | I-1, I-2, I-3 | LCO | Do the stakeholders agree on the scope, is the project viable, are the initial risks identified and answered? |
| Elaboration | E-1, E-2 | LCA | Is the architecture baselined and proven against the three architecturally significant use cases, and is the plan for Construction credible? |
| Construction | C-1, C-2, C-3 | IOC | Is the system usable end to end by the declared actors in the test environment? |
| Transition | T-1 | PR | Are the acceptance criteria met and is the product ready for Infrastructure to deploy? |

**Why the profile bends.**

- **Inception holds three iterations.** I-1 produced the whole declared baseline; the stakeholder withheld the sanction at Gate A with two Major findings open on the Software Architecture Document (Software Architecture Document#F1, Software Architecture Document#F2). I-2 corrected those and two Minors; at the LCO re-review the stakeholder withheld the sanction again — one Major stands open (Use-Case Model#F2, the suspect edge COMP-002 → UC-001) with six Minors recorded, and the stakeholder's instruction is to fix the current findings. I-3 is that correction iteration: it adds no scope, fixes every finding open on the baseline, and returns the corrected baseline to the gate.
- **Elaboration holds two iterations** because the architectural risk concentrates there — three High-volatility use cases (UC-001, UC-007, UC-009) and the risks scored against them (R001, R003, R006, R009), including the one architecture-baseline gate the process runs.
- **Construction holds three iterations** rather than the profile's default share because the declared scope is eleven use cases over a fixed visual layer and a pinned stack: less behaviour to build, more integration to verify.
- **Transition holds one iteration** with no user-training cycle — the portal is declared to need none (AC-004, NFR-009) and its deployment is Infrastructure's (CON-015).

**Two currencies, never added.** Agent work is measured in tokens and in elapsed time; human gates are measured in days of queue time — waiting, not working. The two are reported side by side and never summed. Two measured actuals exist, one per closed iteration: Inception iteration 1 recorded 8,301,832 tokens of agent work and 0:27:53 of agent elapsed time; Inception iteration 2 recorded 13,030,511 tokens and 0:29:42, with 0:00:00 of measured stakeholder queue time inside each iteration (Iteration Assessment). No forecast figure is quoted for I-3 or for any later iteration while the phase is open; the measured actual is recorded at each phase close and replaces every assumed share from then on (CON-016 — no token cap exists and none is set; declared scope is never cut or deferred to fit an estimate).

**A human gate is a risk, not an estimate.** Each of the four gates above is bounded in the Risk List (R004): ceiling 14 days of queue time, after which the process suspends and nothing is auto-filled. Its measured queue time is reported apart. No gate is given a forecast, and no calendar date is projected from any figure in this plan — the diagrams below are unanchored.

**The gate that ordered this iteration.** Gate A was asked at the close of I-2 and the sanction to advance past the LCO was withheld — one Major finding open (Use-Case Model#F2) and six Minors. The remedy the policy names for a phase that does not close is another iteration, never a scope cut; R012 is re-scored High on that answer (Risk List).

```plantuml
@startgantt
title Portal — iteration sequence, milestones and human gates (unanchored, no dates)

[I-1 Inception] lasts 1 days
[I-2 Inception] lasts 1 days
[I-3 Inception] lasts 1 days
[E-1 Elaboration] lasts 1 days
[E-2 Elaboration] lasts 1 days
[C-1 Construction] lasts 1 days
[C-2 Construction] lasts 1 days
[C-3 Construction] lasts 1 days
[T-1 Transition] lasts 1 days

[I-2 Inception] starts at [I-1 Inception]'s end
[I-3 Inception] starts at [I-2 Inception]'s end
[E-1 Elaboration] starts at [I-3 Inception]'s end
[E-2 Elaboration] starts at [E-1 Elaboration]'s end
[C-1 Construction] starts at [E-2 Elaboration]'s end
[C-2 Construction] starts at [C-1 Construction]'s end
[C-3 Construction] starts at [C-2 Construction]'s end
[T-1 Transition] starts at [C-3 Construction]'s end

[LCO] happens at [I-3 Inception]'s end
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
title Portal — the coarse roadmap: milestone sequence, iteration boundaries, and the gate that ordered the third Inception iteration

start

:Inception — I-1, I-2, I-3
Environment · Requirements · Project Management · Analysis & Design ·
Implementation · Test · Deployment · Configuration & Change Management;
note right
  I-1 baselined the declared scope.
  I-2 corrected the two Major findings on the Software Architecture
  Document and two Minors after Gate A withheld the sanction.
  I-3 corrects the one Major finding and six Minors the LCO
  re-review left open, and returns the corrected baseline to the gate.
end note

:LCO — Lifecycle Objectives;

if (Gate A — stakeholder confirms the LCO?) then (yes)
  :Elaboration — E-1, E-2
Architecture Baseline on UC-001, UC-007, UC-009; the other eight use cases detailed;
  :LCA — Lifecycle Architecture;
else (no — withheld again)
  :another iteration of the phase the policy names — never a scope cut;
  stop
endif

if (Gate B — stakeholder confirms the LCA?) then (yes)
  :Construction — C-1, C-2, C-3
the eleven use cases implemented, integrated and tested end to end;
  :IOC — Initial Operational Capability;
else (no)
  :another iteration in the phase the policy names — never a scope cut;
  stop
endif

if (Gate C — stakeholder confirms the IOC?) then (yes)
  :Transition — T-1
acceptance tests over the whole declared scope; Release Notes;
  :PR — Product Release;
else (no)
  :another iteration in the phase the policy names — never a scope cut;
  stop
endif

if (Gate D — stakeholder confirms the PR?) then (yes)
  :close the cycle — deployment is Infrastructure's (CON-015);
else (no)
  :another iteration;
endif

stop

legend right
  Nine iterations across four phases.
  The remedy for a phase that does not close is another iteration.
  Declared scope is never cut, and adding agent roles is never the remedy.
  Business Modeling is inactive (business-process-led = false);
  Capsule Designer — real-time-system = false.
endlegend
@enduml
```

### Current Iteration Plan

Inception iteration 3, work items in the order the IARI DEVELOPMENT PROCESS runs them. Every work item is a stage the process runs in this phase, owned by its role. No work item carries a size in hours, days, weeks or person-anything: this system measures tokens and elapsed time. The two measured actuals of closed iterations — I-1: 8,301,832 tokens and 0:27:53; I-2: 13,030,511 tokens and 0:29:42 (Iteration Assessment) — are recorded here as the base the next phase's forecast will be built from, not as a per-iteration forecast for I-3.

| # | Work item (process stage) | Owner role | Discipline / intensity | Produces | Exit condition |
|---|---|---|---|---|---|
| 1 | Prepare Environment for an Iteration | Process Engineer | Environment — High | Development Case | No finding open on the Development Case — preserved as baselined; the stage re-reads it and changes nothing |
| 2 | Vision & Glossary | System Analyst | Requirements — Critical | Vision | Vision#F1 corrected (both lenses) — the Product Overview diagram title drops the iteration stamp |
| 3 | Use-Case Model | System Analyst | Requirements — Critical | Use-Case Model | Use-Case Model#F2 (Major) cleared — the suspect edge COMP-002 → UC-001 reviewed against the corrected UC-001 and cleared or re-registered by formal trace registration; Use-Case Model#F3 corrected — the diagram title drops the iteration stamp |
| 4 | Supplementary Specification | System Analyst | Requirements — Critical | Supplementary Specification | No finding — preserved as baselined; SS-03 stands as the audited-event authority |
| 5 | Project Initiation | Project Manager | Project Management — High | Risk List | Risk List#F1 corrected — the scoring scale cites the IARI baseline's risk-magnitude scale, no dangling section pointer; R011 re-read on the SCM observation now (latest main run 50524225789 at ab5379b, success; declared build of record 50516901981 at 0c1a5bab); R012 re-scored High on the withheld sanction |
| 6 | Project Initiation | Project Manager | Project Management — High | Iteration Plan | The roadmap carries I-3 and the gate that ordered it; the current plan is I-3's and the next plan is Elaboration E-1's |
| 7 | Candidate Architecture | Software Architect | Analysis & Design — Medium | Software Architecture Document | Software Architecture Document#F4 corrected — the three diagram titles (UC-007 sequence, UC-009 sequence, Data view) drop the iteration stamp |
| 8 | Build Environment Setup | Integrator | Implementation — Medium | Implementation Model (in the SCM) | No new build required in this iteration; the observation of record is the latest main-branch run 50524225789 at ab5379b, success — carried as R011 at Moderate, its avoid stage the Integrator's Architecture Build in Elaboration E-1. The CI holds no credential and never deploys (CON-015) |
| 9 | Test Plan | Test Manager | Test — Low | — (Test Plan OPTIONAL, trigger not fired) | Test Evaluation Summary#F1 corrected — the per-iteration surface refreshed (Document Control and Test Summary build row from the SCM); Test Evaluation Summary#F2 corrected — the twelve components COMP-001..COMP-012 restated from the SAD. No test is executed in Inception |
| 10 | Deployment Strategy | Deployment Manager | Deployment — Low | `docs/DEPLOYMENT_STRATEGY.md` | No change requested — the document stands |
| 11 | CM Strategy Setup | Configuration Manager | Configuration & Change Management — Medium | `docs/BRANCHING_STRATEGY.md` | No change requested — the document stands |
| 12 | Change Request Management | Change Control Manager | Configuration & Change Management — Medium | — (Change Request ledger only once a change request exists) | No change request exists — the ledger is not opened |
| 13 | Iteration close | Integrator | Implementation — Medium | Implementation Model (in the SCM) | The approved iteration-close pull request is merged where one exists, and its baseline tagged |
| 14 | Iteration close | Project Manager | Project Management — High | Iteration Assessment | Objectives met or missed against the Evaluation Criteria, recorded before the milestone review reads it |
| 15 | LCO milestone review | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | — | Review Record | Every lens has inspected the artifacts its work order names; every concern answered; the six findings of the prior review reconciled by their lenses |
| 16 | LCO confirmation gate | stakeholder (STK-001) | — | — | Asked once, by the Management Reviewer, after a satisfactory review; days of queue time, bounded by R004 |

Work items 2, 3, 5, 6, 7 and 9 are the stages where this iteration's findings land. Work items 1, 4, 8, 10, 11 and 12 are stages the process runs in this phase that this iteration does not change; item 12 records the absence of a change request rather than an omission.

```plantuml
@startgantt
title Portal — Inception I-3 work items in process order and the LCO gate (unanchored, no dates)

[Process Engineer - Development Case stage] lasts 1 days
[System Analyst - trace reconciliation and diagram titles] lasts 1 days
[Project Manager - Risk List and Iteration Plan] lasts 1 days
[Software Architect - SAD diagram titles] lasts 1 days
[Integrator - build state at head of main] lasts 1 days
[Test Manager - Test Evaluation Summary refresh] lasts 1 days
[Deployment Manager - Deployment Strategy] lasts 1 days
[Configuration Manager - Branching Strategy] lasts 1 days
[Change Control Manager - Change Request Management] lasts 1 days
[Integrator - iteration close merge and baseline tag] lasts 1 days
[Project Manager - Iteration Assessment] lasts 1 days
[LCO milestone review] lasts 1 days
[Stakeholder LCO confirmation gate] lasts 1 days

[System Analyst - trace reconciliation and diagram titles] starts at [Process Engineer - Development Case stage]'s end
[Project Manager - Risk List and Iteration Plan] starts at [System Analyst - trace reconciliation and diagram titles]'s end
[Software Architect - SAD diagram titles] starts at [Project Manager - Risk List and Iteration Plan]'s end
[Integrator - build state at head of main] starts at [Software Architect - SAD diagram titles]'s end
[Test Manager - Test Evaluation Summary refresh] starts at [Integrator - build state at head of main]'s end
[Deployment Manager - Deployment Strategy] starts at [Test Manager - Test Evaluation Summary refresh]'s end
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
title Portal — Inception I-3 critical chain: sequential agent stretches from iteration start to the LCO gate

start

:Process Engineer — Development Case stage
Environment — High
no finding open on the Development Case — preserved as baselined;

:System Analyst — Use-Case Model and Vision
Requirements — Critical
Use-Case Model F2 Major — the suspect edge COMP-002 to UC-001 is reviewed
against the corrected UC-001 and cleared or re-registered by formal trace registration
Use-Case Model F3 and Vision F1 — the iteration stamps come off the diagram titles;

:Project Manager — Risk List and Iteration Plan
Project Management — High
Risk List F1 — the scoring scale cites the IARI baseline, no dangling section pointer
R011 re-read on the green run at ab5379b, R012 re-scored High on the withheld sanction;

:Software Architect — Candidate Architecture
Analysis & Design — Medium
Software Architecture Document F4 — three diagram titles drop the iteration stamp;

:Integrator — build state at the head of main
Implementation — Medium
latest main-branch run 50524225789 at ab5379b is success
the declared build of record is run 50516901981 at 0c1a5bab — R011 carried;

:Test Manager — Test Plan stage
Test — Low
Test Evaluation Summary F1 and F2 — the per-iteration surface refreshed
the twelve components COMP-001..COMP-012 restated from the SAD;

:Deployment Manager and Configuration Manager
Deployment — Low · Configuration & Change Management — Medium
no change requested — docs/DEPLOYMENT_STRATEGY.md and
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
  Forecast base: the two measured actuals carried from the closed iterations —
  I-1 recorded 8,301,832 tokens of agent work and 0:27:53 of agent elapsed time;
  I-2 recorded 13,030,511 tokens and 0:29:42. Stakeholder queue time is reported
  apart and never summed into agent time. No token cap exists (CON-016).
  The human gate is risk R004 — ceiling 14 days of queue time, after which the
  process suspends and nothing is auto-filled.
  Business Modeling is inactive (business-process-led = false);
  Capsule Designer — real-time-system = false.
endlegend
@enduml
```

### Next Iteration Plan

Elaboration iteration 1 — built now because its dependencies are resolved by this baseline, and no further. Its fine plan carries work items only; no work item carries a size, and the forecast base is the two measured actuals of the closed Inception iterations, not an assumption.

| # | Work item (process stage) | Owner role | Discipline / intensity | Produces |
|---|---|---|---|---|
| 1 | Development Case · Contribution Guide | Process Engineer | Environment — Medium | Development Case, `docs/CONTRIBUTING.md` |
| 2 | Use-Case Specification | System Analyst | Requirements — High | Use-Case Model, Vision, Supplementary Specification — the eight outlined use cases detailed |
| 3 | Use-Case Detail & NFR Thresholds | Requirements Specifier | Requirements — High | Supplementary Specification, Use-Case Model |
| 4 | Use-Case Storyboard | User Interface Designer | Requirements — High | Supplementary Specification, Use-Case Model |
| 5 | Architecture Baseline · Architectural Proof-of-Concept | Software Architect | Analysis & Design — Critical | Software Architecture Document — the three High-volatility use cases (UC-001, UC-007, UC-009) carried through; the version policy of R009 resolved against the registry; the asserted COMP-001 → NFR-006 Derives edge registered at the baseline (Software Architecture Document#F5) |
| 6 | Analysis Classes · Design Model | Designer | Analysis & Design — Critical | Design Model |
| 7 | Capsules, Protocols and Signals | Capsule Designer | — | No turn: `real-time-system = false` |
| 8 | Data Model | Database Designer | Analysis & Design — Critical | Design Model (data model inline: the Data Model OPTIONAL trigger did not fire) |
| 9 | Boundary Classes and Navigation Map | User Interface Designer | Analysis & Design — Critical | Design Model |
| 10 | Detailed Business Process Analysis | Business Process Analyst | — | No turn: Business Modeling inactive |
| 11 | Executable Architecture | Implementer | Implementation — Medium | Implementation Model (in the SCM) |
| 12 | Code Review (evolutionary architectural mechanism) | Code Reviewer | Implementation — Medium | Review Record |
| 13 | PoC Winner Selection · Architecture Baseline Gate | Software Architect | Implementation — Medium | Software Architecture Document — the baseline gate on the architecture build |
| 14 | Architecture Build | Integrator | Implementation — Medium | Implementation Model (in the SCM) — the project build re-established at the then-head of `main` before any component build rests on it (R011, re-read against the build state at that stage) |
| 15 | Elaboration Planning | Project Manager | Project Management — Medium | Iteration Plan, Risk List — R011 re-read against the then-current build state before the Architecture Build executes it |
| 16 | Test Plan | Test Manager | Test — Medium | Test Evaluation Summary evolved from the Inception mission — its Test Summary section recording the first executed results |
| 17 | Test Cases | Test Designer | Test — Medium | Test Case — the AC-005 retry and duplicate-rejection path is a mandatory test case |
| 18 | Architecture Test Execution | Tester | Test — Medium | Test Case |
| 19 | Test Ideas & Coverage Analysis | Test Analyst | Test — Medium | Test Case |
| 20 | Deployment Topology | Deployment Manager | Deployment — Low | No standalone Deployment Model: the Deployment Model OPTIONAL trigger did not fire — topology is a section of the Software Architecture Document |
| 21 | Baseline Identification Scheme | Configuration Manager | Configuration & Change Management — Medium | `docs/BRANCHING_STRATEGY.md` |
| 22 | Change Control | Change Control Manager | Configuration & Change Management — Medium | Change Request ledger, once a change request exists |

**Two standing adjustments carried in from the Inception assessments.** (a) Work item 14 re-runs the project build at the then-head of `main` before any component or architecture build rests on it — R011's avoid stage, at Moderate as the register now reads. (b) Work item 16 evolves the Test Evaluation Summary from the Inception mission rather than creating it, its mission and testability basis preserved and its Test Summary section recording the first executed results.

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
  Forecast base: the two measured actuals of the closed Inception iterations —
  8,301,832 tokens / 0:27:53 (I-1) and 13,030,511 tokens / 0:29:42 (I-2),
  with stakeholder queue time reported apart and never summed in. No token
  cap exists (CON-016). No step above forecasts a token spend.
  The Architecture Baseline stage resolves the recorded version policy
  (.NET 10, PostgreSQL 18 major pinned) against the registry (R009).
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

| Role | I-1, I-2, I-3 Inception | E-1, E-2 Elaboration | C-1 to C-3 Construction | T-1 Transition |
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

**No role is added to recover the withheld sanction.** Inception I-3 runs the same role profile as I-1 and I-2 — the roles the process runs in an Inception iteration, corrected where a finding names them. Twenty roles executing at once multiply spend and coordination overhead without shortening the stretch that holds the iteration open.

**Human gates — the only human-facing stretches.** The four milestone confirmation gates (A to D above) are the only places a human is awaited. Each is asked once, by the Management Reviewer, and is quoted in days of queue time — never as agent work, never added to it, and never forecast. Each is bounded by R004. The LCO gate has been asked twice and the sanction was withheld both times; the question is asked again at the end of I-3, once.

**Parallelism.** The plan adds no agent role to recover a slipped iteration. Where a phase does not close, the remedy is another iteration.

```plantuml
@startuml
title Portal — agent role profile across the phase roadmap

start

:Inception — I-1, I-2 and I-3;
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
The scope of an iteration is a selected set of use cases, by identifier. Inception iteration 3 selects the same declared baseline iteration 1 baselined — eleven use cases traced 1:1 to FR-001..FR-011, three of them specified. It adds no use case and drops none: what it corrects is the trace edge UC-001 declares (Use-Case Model#F2) and the diagram titles that name it.

| UC | Traces to | Volatility | Inception I-3 | Scenarios addressed this iteration |
|---|---|---|---|---|
| UC-001 | FR-001 | High | Specified — trace edge re-verified | Main flow; A1 completed pair today; A2 network down at press time (AC-005); A3 clock-out never made (CON-001, CON-002). The Realizes edge COMP-002 → UC-001 is reviewed against the corrected UC-001 and cleared or re-registered |
| UC-007 | FR-007 | High | Specified | Main flow; A1 empty AD job title or extension (R001); A2 LDAP unreachable; A3 no category / category filter. Its sequence diagram title on the SAD drops the iteration stamp |
| UC-009 | FR-009 | High | Specified | Main flow; A1 clock-in without clock-out; A2 day with no clocking; A3 no worker category; A4 corrected or inserted clocking. Its sequence diagram title on the SAD drops the iteration stamp |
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
| Inception I-3 | UC-001 (trace edge re-verified), UC-007, UC-009 | The COMP-002 → UC-001 Realizes edge is reviewed against the corrected UC-001 and cleared or re-registered (Use-Case Model#F2); the diagram titles naming the use cases drop the iteration stamp |
| Elaboration E-1 | UC-001, UC-007, UC-009 | Architecture Baseline on the three High-volatility use cases; the other eight detailed |
| Elaboration E-2 | UC-002, UC-003, UC-004, UC-005, UC-006, UC-008, UC-010, UC-011 | Design Model for the news, category and HR-oversight use cases; executable architecture holds |
| Construction C-1 | UC-001, UC-007, UC-009 | Implemented, integrated and tested end to end |
| Construction C-2 | UC-002, UC-003, UC-004, UC-005, UC-006 | News implemented, integrated and tested; the featured-at-most-one invariant (CON-003) verified |
| Construction C-3 | UC-008, UC-010, UC-011 | Category assignment and HR oversight implemented; User Documentation written |
| Transition T-1 | UC-001..UC-011 | Acceptance tests over the whole declared scope; Release Notes |
## Evaluation Criteria
Two layers kept apart: **(a)** every acceptance criterion the stakeholder declared, cited by identifier — each addressed this iteration or deferred to a named iteration, none absent; and **(b)** this iteration's own exit criteria.

### (a) Declared acceptance criteria — AC-001..AC-005

| AC | The condition a reviewer verifies | Addressed in Inception I-3? | Bound to |
|---|---|---|---|
| AC-001 | An employee can clock in and out without help from HR or the development team | No — no behaviour is implemented in Inception | Deferred to Construction C-1 (UC-001 implemented, tested against the AC-005 path), then verified in Transition T-1 by acceptance test execution |
| AC-002 | An HR Administrator can publish a news item without technical assistance | No | Deferred to Construction C-2 (UC-003 implemented and tested), verified in Transition T-1 |
| AC-003 | Any employee finds a colleague's phone or email in under 10 seconds | No | Deferred to Construction C-1 (UC-007 implemented), verified in Transition T-1 |
| AC-004 | 80 % of employees complete at least one clocking with no prior training | No — a condition on 200 employees using the live portal on the corporate network | Deferred to Transition T-1; its mechanism is risk R010 — it cannot close on CI evidence alone |
| AC-005 | A clocking made while the corporate network is down for up to 5 minutes is not lost | Partly — the criterion is stated as SS-08 and specified in UC-001; nothing is executed | Deferred to Elaboration E-1 (Architecture Test Execution of the retry and duplicate-rejection path), verified in Transition T-1 |

No acceptance criterion is verified by test in Inception, in any of its three iterations: the Implementation discipline runs here for the build state at the head of `main` only.

### (b) Iteration exit criteria

| # | Exit criterion | Met by | Objective |
|---|---|---|---|
| EC-20 | Use-Case Model#F2 is resolved — the edge COMP-002 → UC-001 is reviewed against the corrected UC-001 and reads OK in the trace tree, cleared or re-registered by the System Analyst | Use-Case Model, Software Architecture Document — Traceability | O1 |
| EC-21 | Vision#F1 and Use-Case Model#F3 are corrected — the Product Overview diagram and the use-case diagram titles drop the iteration stamp | Vision — Product Overview; Use-Case Model | O2 |
| EC-22 | Software Architecture Document#F4 is corrected — the UC-007 sequence, UC-009 sequence and Data view titles drop the iteration stamp | Software Architecture Document | O2 |
| EC-23 | Risk List#F1 is corrected — the Risk Classification cites the risk-magnitude scale of the IARI baseline and carries no pointer to a section the Development Case does not have | Risk List — Risk Classification | O2 |
| EC-24 | Test Evaluation Summary#F1 and #F2 are corrected — Document Control and the Test Summary build row are refreshed from the SCM, and the enumeration reads the twelve components COMP-001..COMP-012 as the SAD declares them | Test Evaluation Summary | O2 |
| EC-25 | R011 is re-read against the build state the SCM observes now, with no risk retired without the artifact, result or observation that removes its cause; R012 is re-scored on the withdrawn sanction | Risk List — Risk Register, Risk Mitigation and Contingency | O3 |
| EC-26 | The roadmap carries the third Inception iteration and the gate that ordered it; the current plan is the current iteration's and the next plan is Elaboration E-1's; no work item carries a size in a unit this system does not measure; the measured actuals are recorded in both currencies, apart | this plan — Plan and Milestones, Resources | O4 |
| EC-27 | No declared scope is cut or deferred, and no agent role is added to recover the withheld sanction | this plan — Use Cases and Scenarios Addressed, Resources | O4 |
| EC-28 | The Iteration Assessment records the objectives met or missed against these exit criteria before the milestone review reads it | Iteration Assessment | O5 |

**LCO readiness.** The milestone is not this iteration's to declare. Its exit question is answered by the LCO milestone review (Reviewer → Business Reviewer → Management Reviewer → Review Coordinator) and then by the stakeholder's confirmation at Gate A, asked once. Until that answer arrives the phase is open.

