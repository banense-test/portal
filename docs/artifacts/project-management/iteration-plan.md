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

Nine iterations across four phases, seven milestone markers, four stakeholder confirmation gates. Inception closed in three iterations and Elaboration is in progress at its first. The rubber profile's starting point for iteration count is Inception 5 % / Elaboration 20 % / Construction 65 % / Transition 10 %; this roadmap bends it toward Elaboration and keeps Construction at three iterations; it states why. Total count 9 sits inside the 6 ± 3 rule.

| Phase | Iterations | State | Milestone | Milestone exit question |
|---|---|---|---|---|
| Inception | I-1, I-2, I-3 | Closed — measured actual recorded | LCO | Do the stakeholders agree on the scope, is the project viable, are the initial risks identified and answered? — asked and granted at Gate A |
| Elaboration | E-1, E-2 | In progress | LCA | Is the architecture baselined and proven against the three architecturally significant use cases, and is the plan for Construction credible? |
| Construction | C-1, C-2, C-3 | Planned | IOC | Is the system usable end to end by the declared actors in the test environment? |
| Transition | T-1 | Planned | PR | Are the acceptance criteria met and is the product ready for Infrastructure to deploy? |

**Why the profile bends.**

- **Inception took three iterations.** I-1 produced the declared baseline; the stakeholder withheld the sanction at Gate A with two Major findings open on the Software Architecture Document. I-2 corrected those; the LCO re-review withheld the sanction again with one Major finding open on the Use-Case Model and six Minors recorded. I-3 corrected every finding the review left open, and the LCO was granted at the third ask.
- **Elaboration holds two iterations** because the architectural risk concentrates there — three High-volatility use cases (UC-001, UC-007, UC-009) and the risks scored against them (R001, R006, R008, R009), plus the one Architecture Baseline Gate the process runs.
- **Construction holds three iterations** rather than the profile's default share because the declared scope is eleven use cases over a fixed visual layer and a pinned stack: less behaviour to build, more integration to verify.
- **Transition holds one iteration** with no user-training cycle — the portal is declared to need none (AC-004, NFR-009) and its deployment is Infrastructure's (CON-015).

**Two currencies, never added.** Agent work is measured in tokens and in elapsed time; human gates are measured in days of queue time — waiting, not working. The two are reported side by side and never summed. One phase has closed, so one measured actual exists and it replaces every assumed share in the forecasts below: Inception, 3 iterations, **21,539,828 tokens** of agent work and **1.2 h** of agent elapsed time, with **60 min** of stakeholder queue time measured for the phase (Iteration Assessment). No per-iteration figure is quoted — the phase actual is the only measured figure this system records. No token budget exists and none is set (CON-016): an iteration ends when its exit criteria pass, and declared scope is never cut or deferred to fit an estimate.

**The forecast basis, stated plainly.** The Inception actual is the base: one closed phase cost 21.5 M tokens of agent work and 1.2 h of agent time over three iterations for one phase, and every added iteration re-read the live artifact surface (R007). Elaboration differs in what it exercises — Analysis & Design is Critical here and the Implementation and Test disciplines join — so a phase-sized figure for Elaboration is **not** derived from the Inception share; the measured actual of Elaboration replaces it at the phase close, exactly as the Inception actual replaced the assumed share. No per-iteration forecast is quoted.

**A human gate is a risk, not an estimate.** Each of the four gates above is bounded in the Risk List (R004): ceiling 14 days of queue time, after which the process suspends and nothing is auto-filled. Gate A took three asks; its measured queue time is the phase figure of 60 min recorded at the Inception close. No gate is given a forecast, and no calendar date is projected from any figure in this plan — the diagrams below are unanchored.

**What the register looks like going into Elaboration.** R012 is re-scored to Significant (P3 × I4 = 12) on the Inception close: the mechanism — a stakeholder withholding a milestone sanction — recurred at every ask it was put to and materialised twice, and it lies ahead at LCA, IOC and PR. One risk is new: R013, the audit record cannot name its subject, raised from the Database Designer's feedback in the Design Model and avoided by the Designer's Design Model stage in this iteration.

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

[Gate A - LCO - granted] happens at [LCO]'s end
[Gate B - LCA confirmation] happens at [LCA]'s end
[Gate C - IOC confirmation] happens at [IOC]'s end
[Gate D - PR confirmation] happens at [PR]'s end
@endgantt
```

Each bar is a sequencing token, not a duration. An iteration ends when its exit criteria pass, not when a span elapses. The four gates are the only places the roadmap waits on a human, and each is bounded by R004.

```plantuml
@startuml
title Portal — the coarse roadmap: milestone sequence, iteration boundaries, and where the roadmap stands

start

:Inception — I-1, I-2, I-3 — closed
Environment · Requirements · Project Management · Analysis & Design ·
Implementation · Test · Deployment · Configuration & Change Management;
note right
  I-1 baselined the declared scope.
  I-2 and I-3 corrected the findings the LCO review left open.
  Measured at the phase close — 21,539,828 tokens of agent work,
  1.2 h of agent elapsed time, 60 min of stakeholder queue time,
  the two clocks reported apart and never added.
end note

:LCO — Lifecycle Objectives — granted at Gate A
the stakeholder confirmed the declared scope and sanctioned advancing into Elaboration;

:Elaboration — E-1, E-2 — in progress
Architecture Baseline on UC-001, UC-007, UC-009; the other eight use cases detailed;
note right
  E-1 — the architecture baseline, the executable architecture, the
  Architecture Baseline Gate and the architecture test execution.
  E-2 — the news, category and HR-oversight design closed against
  the baseline; the executable architecture holds.
end note

:LCA — Lifecycle Architecture;

if (Gate B — does the stakeholder confirm the LCA?) then (yes)
  :Construction — C-1, C-2, C-3
C-1 — UC-001, UC-007, UC-009 implemented, integrated and tested
C-2 — UC-002..UC-006 implemented, the featured invariant verified
C-3 — UC-008, UC-010, UC-011 implemented, User Documentation written;
  :IOC — Initial Operational Capability;
else (no — withheld)
  :another iteration of the phase the policy names — never a scope cut;
  stop
endif

if (Gate C — does the stakeholder confirm the IOC?) then (yes)
  :Transition — T-1
acceptance tests over the whole declared scope; Release Notes;
  :PR — Product Release;
else (no)
  :another iteration in the phase the policy names — never a scope cut;
  stop
endif

if (Gate D — does the stakeholder confirm the PR?) then (yes)
  :close the cycle — deployment is Infrastructure's (CON-015);
else (no)
  :another iteration;
endif

stop

legend right
  Nine iterations across four phases; Inception closed in three.
  The remedy for a phase that does not close is another iteration.
  Declared scope is never cut, and adding agent roles is never the remedy.
  Business Modeling is inactive (business-process-led = false);
  Capsule Designer — real-time-system = false.
endlegend
@enduml
```

### Current Iteration Plan

Elaboration iteration 1, work items in the order the IARI DEVELOPMENT PROCESS runs them in this phase. Every work item is a stage the process runs in Elaboration, owned by its role. No work item carries a size in hours, days, weeks or person-anything: this system measures tokens and elapsed time, and the only measured figure is the closed Inception phase actual in the Coarse Roadmap. **The plan states no build observation of its own** — the R011 row of the Risk List owns it and is cited by id wherever a work item depends on it.

| # | Work item (process stage) | Owner role | Discipline / intensity | Produces | Exit condition |
|---|---|---|---|---|---|
| 1 | Development Case · Contribution Guide | Process Engineer | Environment — Medium | Development Case, `docs/CONTRIBUTING.md` | The Development Case checkpoint passes: classification, the six OPTIONAL triggers and the version policy re-recorded for this iteration; `docs/CONTRIBUTING.md` carries the conventions the Architecture Baseline fixes |
| 2 | Use-Case Specification | System Analyst | Requirements — High | Use-Case Model, Supplementary Specification, Vision | The eight outlined use cases (UC-002, UC-003, UC-004, UC-005, UC-006, UC-008, UC-010, UC-011) detailed against the three already specified; UC-001, UC-007, UC-009 unchanged |
| 3 | Use-Case Detail & NFR Thresholds | Requirements Specifier | Requirements — High | Supplementary Specification, Use-Case Model | NFR-001's two thresholds, NFR-002's window and the export contract stated once; no mechanism restated as a use case |
| 4 | Use-Case Storyboard | User Interface Designer | Requirements — High | Supplementary Specification, Use-Case Model | The screen-level storyboards drawn against the CON-019 design; no screen for an excluded capability |
| 5 | Architecture Baseline · Architectural Proof-of-Concept | Software Architect | Analysis & Design — Critical | Software Architecture Document | The architecture baselined on UC-001, UC-007, UC-009 — the clocking invariant, the read-only LDAP read and the CSV contract; the version policy resolved against the registry (R009); the `COMP-001 → NFR-006 Derives` edge registered (Software Architecture Document#F5); the Architectural Proof-of-Concept OPTIONAL trigger not fired — no candidate comparison exists |
| 6 | Analysis Classes · Design Model | Designer | Analysis & Design — Critical | Design Model | The design resolves the analysis classes into design classes on the interface contracts; **R013's avoid stage** — CLS-025 AuditRecord, the AuditEntry command and INT-008 carry the subject columns (`ck_audit_subject`) so the audit row can attribute a change to its news item, worker or day |
| 7 | Capsules, Protocols and Signals | Capsule Designer | — | No turn: `real-time-system = false` | — |
| 8 | Data Model | Database Designer | Analysis & Design — Critical | Design Model | The physical schema TBL-001..TBL-004, the indexes, the triggers and the privileges stated inside the Design Model — the Data Model OPTIONAL trigger did not fire |
| 9 | Boundary Classes and Navigation Map | User Interface Designer | Analysis & Design — Critical | Design Model | Boundary classes per screen; the navigation map binds every state to its class, its interface operation and its guard |
| 10 | Detailed Business Process Analysis | Business Process Analyst | — | No turn: `business-process-led = false` | — |
| 11 | Executable Architecture | Implementer | Implementation — Medium | Implementation Model (in the SCM) | The mechanisms the register's top technical risks name are built in `src/` — the AC-005 retry and the idempotency key (R006, R008), the empty-AD-attribute path (R001); no product feature beyond the mechanism |
| 12 | Code Review (evolutionary architectural mechanism) | Code Reviewer | Implementation — Medium | Review Record | Every mechanism the Implementer built reviewed against the Design Model and the interface contracts; a finding owned by another role is that role's to correct |
| 13 | PoC Winner Selection · Architecture Baseline Gate | Software Architect | Implementation — Medium | Software Architecture Document | The Architecture Baseline Gate on the architecture build: the baseline holds as built, or a departure is a Change Request (R009's deviation path) |
| 14 | Architecture Build | Integrator | Implementation — Medium | Implementation Model (in the SCM) | **R011's avoid stage** — a successful run of `.github/workflows/ci.yml` established at the then-head of `main` before any component build or architecture build rests on it; the observation is the Risk List's R011 row, not restated here. CI holds no credential and never deploys (CON-015) |
| 15 | Elaboration Planning | Project Manager | Project Management — Medium | Iteration Plan, Risk List | R011 re-read at the then-head before item 14 executes it; R013 re-read after item 6 lands its avoid action; the plan carries E-2 as the next plan |
| 16 | Test Plan | Test Manager | Test — Medium | Test Evaluation Summary | Evolved from the Inception mission — its mission and testability basis preserved, its Test Summary section recording the first executed results; the Test Plan OPTIONAL trigger not fired |
| 17 | Test Cases | Test Designer | Test — Medium | Test Case | The AC-005 5-minute retry and duplicate-rejection path is a mandatory test case; each case traces to the UC it verifies and names its evidence source |
| 18 | Architecture Test Execution | Tester | Test — Medium | Test Case | First executed results — the retry and duplicate path, the empty AD attribute, the CSV contract — against the CON-017 stand-ins |
| 19 | Test Ideas & Coverage Analysis | Test Analyst | Test — Medium | Test Case | Coverage of the three architecturally significant use cases analysed; a gap is a finding, not a waiver |
| 20 | Deployment Topology | Deployment Manager | Deployment — Low | — (no standalone Deployment Model: the OPTIONAL trigger did not fire) | The topology stays a section of the Software Architecture Document: one internal estate, one PostgreSQL instance, Keycloak internal to the corporate network (CON-014, NFR-007) |
| 21 | Baseline Identification Scheme | Configuration Manager | Configuration & Change Management — Medium | `docs/BRANCHING_STRATEGY.md` | The baseline identification scheme for the architecture baseline |
| 22 | Change Control | Change Control Manager | Configuration & Change Management — Medium | — (Change Request ledger only once a change request exists) | No change request exists — the ledger is not opened |
| 23 | Iteration close — merge and tag | Integrator | Implementation — Medium | Implementation Model (in the SCM) | The approved iteration-close pull request is merged where one exists, and its baseline tagged |
| 24 | Iteration close — Iteration Assessment | Project Manager | Project Management — Medium | Iteration Assessment | Objectives met or missed against the Evaluation Criteria, recorded before the milestone review reads it |
| 25 | LCA milestone review | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | — | Review Record | Every lens has inspected the artifacts its work order names; every concern answered |
| 26 | LCA confirmation gate | stakeholder (STK-001) | — | — | Asked once, by the Management Reviewer, after a satisfactory review; days of queue time, bounded by R004 |

Work items 2, 3, 4, 5, 6, 8, 9, 11, 12, 13, 14, 16, 17, 18 and 19 are where this iteration's content lands. Items 7 and 10 record the two roles the process does not run on this project rather than an omission; items 20, 21 and 22 record stages the process runs that this iteration does not change (the OPTIONAL triggers of item 20 not fired, no change request for item 22).

**The two standing adjustments carried from the Inception assessments.** (a) Work item 14 re-runs the project build at the then-head of `main` before any component or architecture build rests on it — R011's avoid stage, bounded by the Risk List's R011 row. (b) Work item 16 evolves the Test Evaluation Summary from the Inception mission rather than creating it.

**Three findings of the prior milestone review land in this plan.** Iteration Plan#F1 (both lenses, Minor) — the plan restated a build observation its owner had superseded. It resolves here by removing every restated run id and timestamp from the plan and citing the Risk List's R011 row instead. Software Architecture Document#F5 (Info) — the asserted `COMP-001 → NFR-006 Derives` edge and its browser-compatibility Quality row land in work item 5. Test Evaluation Summary#F3 and #F4 (Minor) — the mechanism enumeration and the latest main-branch run row are the Test Manager's to correct in work item 16.

```plantuml
@startgantt
title Portal — Elaboration E-1 work items in process order and the LCA gate (unanchored, no dates)

[Process Engineer - Development Case and Contribution Guide] lasts 1 days
[System Analyst - Use-Case Specification] lasts 1 days
[Requirements Specifier - Use-Case Detail and NFR Thresholds] lasts 1 days
[UI Designer - Use-Case Storyboard] lasts 1 days
[Software Architect - Architecture Baseline] lasts 1 days
[Designer - Analysis Classes and Design Model] lasts 1 days
[Database Designer - data model in the Design Model] lasts 1 days
[UI Designer - Boundary Classes and Navigation Map] lasts 1 days
[Implementer - Executable Architecture] lasts 1 days
[Code Reviewer - Code Review] lasts 1 days
[Software Architect - Architecture Baseline Gate] lasts 1 days
[Integrator - Architecture Build] lasts 1 days
[Project Manager - Elaboration Planning] lasts 1 days
[Test Manager - Test Plan stage] lasts 1 days
[Test Designer - Test Cases] lasts 1 days
[Tester - Architecture Test Execution] lasts 1 days
[Test Analyst - Test Ideas and Coverage Analysis] lasts 1 days
[Deployment Manager - Deployment Topology] lasts 1 days
[Configuration Manager - Baseline Identification Scheme] lasts 1 days
[Change Control Manager - Change Control] lasts 1 days
[Integrator - iteration close merge and baseline tag] lasts 1 days
[Project Manager - Iteration Assessment] lasts 1 days
[LCA milestone review] lasts 1 days
[Stakeholder LCA confirmation gate] lasts 1 days

[System Analyst - Use-Case Specification] starts at [Process Engineer - Development Case and Contribution Guide]'s end
[Requirements Specifier - Use-Case Detail and NFR Thresholds] starts at [System Analyst - Use-Case Specification]'s end
[UI Designer - Use-Case Storyboard] starts at [Requirements Specifier - Use-Case Detail and NFR Thresholds]'s end
[Software Architect - Architecture Baseline] starts at [UI Designer - Use-Case Storyboard]'s end
[Designer - Analysis Classes and Design Model] starts at [Software Architect - Architecture Baseline]'s end
[Database Designer - data model in the Design Model] starts at [Designer - Analysis Classes and Design Model]'s end
[UI Designer - Boundary Classes and Navigation Map] starts at [Database Designer - data model in the Design Model]'s end
[Implementer - Executable Architecture] starts at [UI Designer - Boundary Classes and Navigation Map]'s end
[Code Reviewer - Code Review] starts at [Implementer - Executable Architecture]'s end
[Software Architect - Architecture Baseline Gate] starts at [Code Reviewer - Code Review]'s end
[Integrator - Architecture Build] starts at [Software Architect - Architecture Baseline Gate]'s end
[Project Manager - Elaboration Planning] starts at [Integrator - Architecture Build]'s end
[Test Manager - Test Plan stage] starts at [Project Manager - Elaboration Planning]'s end
[Test Designer - Test Cases] starts at [Test Manager - Test Plan stage]'s end
[Tester - Architecture Test Execution] starts at [Test Designer - Test Cases]'s end
[Test Analyst - Test Ideas and Coverage Analysis] starts at [Tester - Architecture Test Execution]'s end
[Deployment Manager - Deployment Topology] starts at [Test Analyst - Test Ideas and Coverage Analysis]'s end
[Configuration Manager - Baseline Identification Scheme] starts at [Deployment Manager - Deployment Topology]'s end
[Change Control Manager - Change Control] starts at [Configuration Manager - Baseline Identification Scheme]'s end
[Integrator - iteration close merge and baseline tag] starts at [Change Control Manager - Change Control]'s end
[Project Manager - Iteration Assessment] starts at [Integrator - iteration close merge and baseline tag]'s end
[LCA milestone review] starts at [Project Manager - Iteration Assessment]'s end
[Stakeholder LCA confirmation gate] starts at [LCA milestone review]'s end
@endgantt
```

```plantuml
@startuml
title Portal — Elaboration E-1 critical chain: sequential agent stretches from iteration start to the LCA gate

start

:Process Engineer — Development Case · Contribution Guide
Environment — Medium
the Development Case for Elaboration; the contribution guide's code and test conventions;

:Requirements — Use-Case Specification
System Analyst — Requirements — High
the eight outlined use cases detailed: UC-002..UC-006, UC-008, UC-010, UC-011;

:Requirements — detail, thresholds, storyboard
Requirements Specifier and User Interface Designer — Requirements — High
NFR thresholds fixed; the screen storyboards drawn against the CON-019 design;

:Analysis & Design — Architecture Baseline
Software Architect, Designer, Database Designer, User Interface Designer — Critical
the architecture proven on the three High-volatility use cases: UC-001, UC-007, UC-009
the physical schema TBL-001..TBL-004 stated inside the Design Model;

:Implementation — Executable Architecture
Implementer, Code Reviewer, Software Architect, Integrator — Medium
the mechanisms the top technical risks name built in src/ — R001, R006, R008
the Architecture Baseline Gate on the architecture build
the Architecture Build: R011's avoid stage — a green run at the then-head of main;

:Project Management — Elaboration Planning
Iteration Plan, Risk List — Medium
R011 re-read at the then-head; R012 re-scored after the LCO grant;

:Test — Architecture Test Execution
Test Manager, Test Designer, Tester, Test Analyst — Medium
the AC-005 retry and duplicate-rejection path; the empty AD attribute; the CSV contract;

:Deployment — Deployment Topology
Deployment Manager — Low
a section of the Software Architecture Document — no standalone Deployment Model;

:Configuration & Change Management — two stages
Configuration Manager — Baseline Identification Scheme
Change Control Manager — Change Control;

if (an iteration-close pull request exists?) then (yes)
  :Integrator — merge the approved iteration-close PR and tag the baseline;
else (no)
  :no iteration-close pull request this iteration;
endif

:Project Manager — Iteration Assessment
records the objectives met or missed against the exit criteria;

:LCA milestone review
Reviewer -> Business Reviewer -> Management Reviewer -> Review Coordinator;

:Stakeholder LCA confirmation gate
human queue time — days of waiting, no estimate;

stop

legend right
  Forecast base: the measured actual of the one closed phase — Inception,
  3 iterations, 21,539,828 tokens of agent work, 1.2 h of agent elapsed time,
  60 min of stakeholder queue time. The phase actual is the only measured
  figure; no per-stretch apportionment of it is quoted, and no token cap
  exists (CON-016). Stakeholder queue time is reported apart and never summed
  into agent time. The human gate is risk R004 — ceiling 14 days of queue
  time, after which the process suspends and nothing is auto-filled.
  Business Modeling is inactive (business-process-led = false);
  Capsule Designer — real-time-system = false.
endlegend
@enduml
```

### Next Iteration Plan

Elaboration iteration 2 — built now because its dependencies are resolved by this baseline, and no further. Every work item is a stage the IARI DEVELOPMENT PROCESS runs in Elaboration, owned by its role; no work item carries a size, and E-2's own exit criteria are written when it becomes the current plan.

| # | Work item (process stage) | Owner role | Discipline / intensity | Produces |
|---|---|---|---|---|
| 1 | Development Case · Contribution Guide | Process Engineer | Environment — Medium | Development Case, `docs/CONTRIBUTING.md` |
| 2 | Use-Case Specification | System Analyst | Requirements — High | Use-Case Model, Supplementary Specification, Vision |
| 3 | Use-Case Detail & NFR Thresholds | Requirements Specifier | Requirements — High | Supplementary Specification, Use-Case Model |
| 4 | Use-Case Storyboard | User Interface Designer | Requirements — High | Supplementary Specification, Use-Case Model |
| 5 | Architecture Baseline | Software Architect | Analysis & Design — Critical | Software Architecture Document — the baseline E-1 proved, refined for the news, category and HR-oversight use cases |
| 6 | Analysis Classes · Design Model | Designer | Analysis & Design — Critical | Design Model — UC-002..UC-006, UC-008, UC-010, UC-011 designed against the baseline; **R013's avoid stage**: CLS-025 AuditRecord and the AuditEntry command carry the three subject attributes and INT-008 requires them per event |
| 7 | Capsules, Protocols and Signals | Capsule Designer | — | No turn: `real-time-system = false` |
| 8 | Data Model | Database Designer | Analysis & Design — Critical | Design Model (data model inline — the Data Model OPTIONAL trigger did not fire) |
| 9 | Boundary Classes and Navigation Map | User Interface Designer | Analysis & Design — Critical | Design Model |
| 10 | Detailed Business Process Analysis | Business Process Analyst | — | No turn: `business-process-led = false` |
| 11 | Executable Architecture | Implementer | Implementation — Medium | Implementation Model (in the SCM) — **the five Major findings on the Implementation Model reworked**, and the five approved change requests #4, #6, #8 executed |
| 12 | Code Review (evolutionary architectural mechanism) | Code Reviewer | Implementation — Medium | Review Record — every reworked mechanism re-reviewed |
| 13 | PoC Winner Selection · Architecture Baseline Gate | Software Architect | Implementation — Medium | Software Architecture Document — the gate verdict on the architecture build E-1 did not reach |
| 14 | Architecture Build | Integrator | Implementation — Medium | Implementation Model (in the SCM) — **R011's avoid stage**, executed after the three mechanism branches merge (R014); **CR #8**: the CI services the mission's Test configurations require |
| 15 | Elaboration Planning | Project Manager | Project Management — Medium | Iteration Plan, Risk List — the first Construction iteration built from the measured Elaboration actual |
| 16 | Test Plan | Test Manager | Test — Medium | Test Evaluation Summary |
| 17 | Test Cases | Test Designer | Test — Medium | Test Case — **CR #5, #6, #7**: the executed evidence for TC-001, TC-003, TC-014, TC-015, TC-019, TC-020..TC-032 |
| 18 | Architecture Test Execution | Tester | Test — Medium | Test Case — the first executed results, after CR #4, #5, #6, #7 and #8 have landed |
| 19 | Test Ideas & Coverage Analysis | Test Analyst | Test — Medium | Test Case |
| 20 | Deployment Topology | Deployment Manager | Deployment — Low | — (no standalone Deployment Model: the OPTIONAL trigger did not fire — topology stays a section of the Software Architecture Document) |
| 21 | Baseline Identification Scheme | Configuration Manager | Configuration & Change Management — Medium | `docs/BRANCHING_STRATEGY.md` |
| 22 | Change Control | Change Control Manager | Configuration & Change Management — Medium | Change Request ledger — five approved CRs open at the E-1 close, none closed |

**What Elaboration E-1's close moved into this plan.** Three exit criteria carried, two avoid stages moved, five change requests approved and open, one new risk:

- **EC-30, EC-31 and EC-33 carry into E-2 with their wording intact** — no criterion reworded, none waived. EC-36's gate verdict is work items 13 and 14.
- **The five approved change requests are the first Implementation and Test work of E-2** — #4 and #8 `priority:critical` and gate the other three; #5, #6 and #7 each unblock one of the executed results EC-31 names.
- **R011's avoid stage moves to work item 14** and **R013's avoid stage to work item 6** — neither executed in E-1, and both are recorded open in the Risk List at their row.
- **R014 is raised** — the three mechanism branches merge into one line for the first time; the store contract is merged first because the other two call it.
- **The E-2 forecast is rebuilt from the Elaboration E-1 measurement** — 59,110,372 tokens of agent work and 1:55:33 of agent elapsed time for one iteration, the live surface at 773,296 characters. Stakeholder queue time is reported apart and never added. No token cap is set (CON-016); no declared scope is cut or deferred.

**What E-2 is not yet.** It is not fine-grained: its exit criteria, its critical chain and its risk re-read are written when it becomes the current plan, from the measured Elaboration E-1 actual. One thing is fixed now — E-2 closes the declared scope E-1 does not reach, and it cuts none of it: eleven use cases stand, none deferred.

```plantuml
@startuml
title Portal — Elaboration E-2 stage sequence, owned by the roles the process runs there

start

:Process Engineer — Development Case · Contribution Guide
Environment — Medium;

:System Analyst — Use-Case Specification
:Requirements Specifier — Use-Case Detail and NFR Thresholds
:User Interface Designer — Use-Case Storyboard
Requirements — High
the news, category and HR-oversight use cases closed against the baseline;

:Software Architect — Architecture Baseline
:Designer — Analysis Classes · Design Model
:Database Designer — Data Model inside the Design Model
:User Interface Designer — Boundary Classes and Navigation Map
Analysis & Design — Critical
UC-002, UC-003, UC-004, UC-005, UC-006, UC-008, UC-010, UC-011 designed
against the architecture baseline E-1 proved, and R013's avoid stage landed;

:Implementer — Executable Architecture
:Code Reviewer — Code Review
:Software Architect — Architecture Baseline Gate
:Integrator — Architecture Build
Implementation — Medium
the five Major findings reworked, the five approved change requests executed,
the three branches merged and R011's avoid stage run at the then-head;

:Project Manager — Elaboration Planning
Iteration Plan, Risk List;

:Test Manager — Test Plan; Test Designer — Test Cases
:Tester — Architecture Test Execution; Test Analyst — Test Ideas and Coverage Analysis
Test — Medium
the first executed results the mission is accountable for;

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
  Two iterations to the LCA. E-1 proved the architecture on the three
  High-volatility use cases; E-2 closes the rest of the declared scope
  against it.
  No step above forecasts a token spend: the forecast base is the measured
  Elaboration E-1 actual and the closed Inception phase actual, reported in
  two currencies and never summed. No token cap exists (CON-016).
endlegend
@enduml
```

## Resources
The agent role profile of the project: which role works in the iterations of which phase, and which role does not work at all. The IARI DEVELOPMENT PROCESS is the plan the engine runs, tailored by this project's Development Case. The profile below is the same roster that carried Inception — Elaboration activates the Analysis & Design, Requirements-detail, Implementation and Test roles the process runs there; it adds none beyond them.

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

**No role is added to shorten a phase.** Elaboration runs the roster the process names for it; the twenty-odd roles of the phase execute in sequence and no role is added in parallel to compress a stretch the phase holds open. Parallelism buys clock and pays in spend and coordination overhead; where a phase does not close, the remedy is another iteration.

**Human gates — the only human-facing stretches.** Gate B (LCA confirmation) is the one gate Elaboration asks; it is asked once, by the Management Reviewer, after a satisfactory milestone review. It is quoted in days of queue time — never as agent work, never added to it, and never forecast. It is bounded by R004 at a ceiling of 14 days, after which the process suspends and nothing is auto-filled. Gate A was asked three times and granted at the third: the measured stakeholder queue time for the Inception phase is 60 min (Iteration Assessment).

**Where the register's avoid stages sit in this iteration.** Two risks are avoided by a stage, both in Elaboration E-1: R011's avoid stage is the Integrator's Architecture Build (work item 14), which establishes a successful run of the project build at the then-head of `main`; R013's avoid stage is the Designer's Design Model stage (work item 6), which adds the audit row's subject columns. Every other risk is accepted and carries a mitigation and a contingency in the Risk List.

```plantuml
@startuml
title Portal — agent role profile across the phase roadmap

start

:Inception — I-1, I-2 and I-3 — closed;
note right
  at work: Process Engineer, System Analyst, Project Manager,
  Software Architect, Integrator, Test Manager, Deployment Manager,
  Configuration Manager, Change Control Manager
  plus the milestone lenses: Reviewer, Business Reviewer,
  Management Reviewer, Review Coordinator
end note

:Elaboration — E-1 and E-2 — in progress;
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
The scope of an iteration is a selected set of use cases, by identifier. Elaboration E-1 selects the three High-volatility use cases — the ones the architecture is baselined and proven against — and details the other eight. It drops none: eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011.

| UC | Traces to | Volatility | Elaboration E-1 | Scenarios addressed this iteration |
|---|---|---|---|---|
| UC-001 | FR-001 | High | Architecture baseline — proven | Main flow; A1 completed pair today; A2 network down at press time (AC-005); A3 clock-out never made (CON-001, CON-002); A4 double submit. The clocking page's page-level script inside Razor Pages (R006), the idempotency key (R008) and the supersession chain (CON-002) are the mechanisms built in `src/` and tested |
| UC-007 | FR-007 | High | Architecture baseline — proven | Main flow; A1 empty AD job title or extension (R001); A2 LDAP unreachable; A3 no category / category filter. The read-only LDAP read (CON-006) and the category join are the mechanism built and tested |
| UC-009 | FR-009 | High | Architecture baseline — proven | Main flow; A1 clock-in without clock-out; A2 day with no clocking; A3 no worker category; A4 corrected or inserted clocking. The CSV export contract (FR-009, CON-009) is the mechanism built and tested |
| UC-002 | FR-002 | Low | Detailed | — |
| UC-003 | FR-003 | Low | Detailed | — |
| UC-004 | FR-004 | Low | Detailed | — |
| UC-005 | FR-005 | Low | Detailed | — |
| UC-006 | FR-006 | Medium | Detailed | — |
| UC-008 | FR-008 | Low | Detailed | — |
| UC-010 | FR-010 | Medium | Detailed | — |
| UC-011 | FR-011 | Medium | Detailed | — |

**Use-case allocation across the roadmap.** Each iteration selects its use cases by identifier. No use case is dropped: declared scope is a ceiling and is never cut to fit a plan.

| Iteration | Use cases selected | What the iteration adds to them |
|---|---|---|
| Inception I-1 | UC-001..UC-011 baselined; UC-001, UC-007, UC-009 specified | The boundary, the actors, the mechanisms each UC includes, the risks scored against them |
| Inception I-2, I-3 | UC-001, UC-007, UC-009 | The corrections the LCO review ordered — finding by finding, none on scope |
| Elaboration E-1 | UC-001, UC-007, UC-009 | Architecture baseline, executable architecture and the architecture test execution; the other eight detailed |
| Elaboration E-2 | UC-002, UC-003, UC-004, UC-005, UC-006, UC-008, UC-010, UC-011 | Design Model for the news, category and HR-oversight use cases; the executable architecture holds |
| Construction C-1 | UC-001, UC-007, UC-009 | Implemented, integrated and tested end to end |
| Construction C-2 | UC-002, UC-003, UC-004, UC-005, UC-006 | News implemented, integrated and tested; the featured-at-most-one invariant (CON-003) verified |
| Construction C-3 | UC-008, UC-010, UC-011 | Category assignment and HR oversight implemented; User Documentation written |
| Transition T-1 | UC-001..UC-011 | Acceptance tests over the whole declared scope; Release Notes |
## Evaluation Criteria
Two layers kept apart: **(a)** every acceptance criterion the stakeholder declared, cited by identifier — each addressed this iteration or deferred to a named iteration, none absent; and **(b)** this iteration's own exit criteria.

### (a) Declared acceptance criteria — AC-001..AC-005

| AC | The condition a reviewer verifies | Addressed in Elaboration E-1? | Bound to |
|---|---|---|---|
| AC-001 | An employee can clock in and out without help from HR or the development team | No — the architecture is tested, not the product | Construction C-1 (UC-001 implemented, the AC-005 path tested), verified in Transition T-1 |
| AC-002 | An HR Administrator can publish a news item without technical assistance | No | Construction C-2 (UC-003 implemented and tested), verified in Transition T-1 |
| AC-003 | Any employee finds a colleague's phone or email in under 10 seconds | No — the directory read is tested as a mechanism, not as a timed task | Construction C-1 (UC-007 implemented), verified in Transition T-1 |
| AC-004 | 80 % of employees complete at least one clocking with no prior training | No — a condition on 200 employees using the live portal on the corporate network | Transition T-1; its mechanism is risk R010 — it cannot close on CI evidence alone |
| AC-005 | A clocking made while the corporate network is down for up to 5 minutes is not lost | Partly — the retry, client timestamp and idempotency-key path is the mechanism E-1 builds and Architecture Test Execution exercises against the stand-ins | Executed in Elaboration E-1 (work items 11, 17, 18); verified in Transition T-1 |

No acceptance criterion is verified by test in Elaboration E-1: the iteration tests architectural mechanisms, not product behaviour. AC-005 is the one whose mechanism is built and exercised here.

### (b) Iteration exit criteria

| # | Exit criterion | Met by | Objective |
|---|---|---|---|
| EC-29 | The architecture is baselined and proven on UC-001, UC-007, UC-009 — the three realizations hold in the Design Model and the Software Architecture Document carries the baseline, with the `COMP-001 → NFR-006 Derives` edge registered (Software Architecture Document#F5) | Software Architecture Document; Design Model | O1 |
| EC-30 | The executable architecture is in `src/` and the Integrator's Architecture Build establishes a successful run of `.github/workflows/ci.yml` at the then-head of `main` — R011's avoid stage executed, its observation read from the Risk List's R011 row | Implementation Model (in the SCM); Risk List R011 row | O1, O5 |
| EC-31 | Architecture Test Execution produces the first executed results against the CON-017 stand-ins — the AC-005 retry and duplicate-rejection path, the empty AD attribute path, the CSV export contract — and the Test Evaluation Summary records them in its Test Summary section, evolved from the Inception mission | Test Case; Test Evaluation Summary | O2 |
| EC-32 | The physical schema TBL-001..TBL-004 is stated inside the Design Model (design classes, interfaces, invariants, column-level design, indexes, triggers, privileges) — the Data Model OPTIONAL trigger not fired; the navigation map binds every state to its boundary class, interface operation and guard | Design Model | O4 |
| EC-33 | R013 is avoided — CLS-025 AuditRecord, the AuditEntry command and INT-008 carry the subject columns so an audit row attributes a change to its news item, worker or day; R013 is re-read against the Design Model | Design Model; Risk List R013 row | O2, O5 |
| EC-34 | The eight outlined use cases are detailed, the NFR thresholds fixed in the Supplementary Specification, and the screen storyboards drawn against the CON-019 design — no screen for an excluded capability | Use-Case Model; Supplementary Specification | O3 |
| EC-35 | The risk register is re-read against what Elaboration E-1 proved — no risk retired without the artifact, test result or observation that removes its cause; R001, R006, R008, R009 re-read against the executable architecture and the first executed results | Risk List — Risk Register, Risk Mitigation and Contingency | O5 |
| EC-36 | The Code Reviewer's findings are recorded against the mechanisms the Implementer built, and the Software Architect's Architecture Baseline Gate accepts the architecture build or raises a departure as a Change Request | Review Record; Software Architecture Document | O4 |
| EC-37 | The roadmap carries Elaboration E-1 as the current plan and E-2 as the next; no work item carries a size in a unit this system does not measure; the measured Inception actual is the forecast base in both currencies, apart; no declared scope is cut or deferred and no agent role is added | this plan — Plan and Milestones, Resources | O1–O5 |
| EC-38 | The Iteration Assessment records the objectives met or missed against these exit criteria before the milestone review reads it | Iteration Assessment | O5 |

**LCA milestone readiness — assessed at this planning stage: NOT YET READY.** The LCA exit question is whether the architecture is baselined and PROVEN and the plan for Construction credible. At the moment this plan is written the architecture is baselined in the Software Architecture Document and carried through the Design Model against the three architecturally significant use cases, but it is not yet proven by execution: the executable architecture is not built in `src/`, Architecture Test Execution has produced no result, and R011's avoid stage has not run — the Risk List's R011 row carries that observation, and the plan cites it rather than restating it. The Architectural Proof-of-Concept OPTIONAL trigger did not fire (the Development Case records no risk retired by a candidate comparison — one decided mechanism per risk, built in `src/` or reasoned), so there is no proof-of-concept separate from the executable architecture; the executable architecture IS the proof, and producing it with a first executed result is what E-1 must do.

**The milestone is the milestone review's and the stakeholder's to declare, not this plan's.** Neither this iteration nor this plan marks it achieved; the LCA milestone review and Gate B decide afterwards.

