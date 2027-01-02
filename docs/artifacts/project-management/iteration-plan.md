## Document Control

Phase: Inception
Status: Draft
Milestone Target: Lifecycle Objectives (LCO) — end-of-Inception milestone (not yet achieved)

## Iteration Objectives

Inception Iteration 1 (Cycle 1) establishes the project baseline required to reach the Lifecycle Objectives (LCO) milestone review. LCO is **not yet achieved**; this iteration produces the artifacts and repository setup that the LCO milestone review will inspect.

Objectives of this iteration:
1. **Process and repository foundation:** Development Case current and `docs/CONTRIBUTING.md` published in the repository (Process Engineer, order 1).
2. **Requirements baseline:** Vision, Use-Case Model (12 use cases UC-001 to UC-012 covering FR-001 to FR-013) and Supplementary Specification (NFR-001 to NFR-006, CON-001 to CON-020, MECH-01 to MECH-04) established and mutually consistent (System Analyst, order 2).
3. **Project initiation baseline:** Risk List scoring declared risks R001 and R002 on the IARI scale with strategies, mitigations, contingencies and bounded human gates; Iteration Plan carrying the coarse cross-iteration roadmap and this iteration's fine plan (Project Manager, order 3).
4. **Candidate architecture:** Software Architecture Document with candidate architecture addressing OIDC client integration (CON-004, CON-005), read-only LDAP directory projection (CON-006, CON-012), two-level AD-group authorization (NFR-005), audit persistence (NFR-004), offline clocking retry/idempotency (FR-013), CSV export rules (FR-004), single-featured news invariant (FR-010), deployment topology on internal Windows Server with PostgreSQL 18 (CON-003, CON-007), and stand-in configuration boundaries (CON-014) (Software Architect, order 4).
5. **Build environment and CI:** Build environment setup with .NET 10 solution skeleton, hosted SCM CI running build and automated tests against stand-ins only (no production data/credentials, no deploy step — CON-008), producing Implementation Model in the SCM (Integrator, order 5).
6. **Test, deployment and CM strategy setup:** Test Manager defines per-iteration testing scope (Test Plan optional trigger NOT fired; Test Evaluation Summary only once there is something to record); Deployment Manager writes `docs/DEPLOYMENT_STRATEGY.md`; Configuration Manager writes `docs/BRANCHING_STRATEGY.md`; Change Control Manager maintains Change Request ledger only once a change request exists (orders 6–7).
7. **Iteration close and LCO review readiness:** Integrator merges approved iteration-close PR and tags baseline, Software Architect records architecture state in SAD, Project Manager writes Iteration Assessment with measured tokens and two separate clocks, and LCO milestone review runs (Reviewer → Business Reviewer → Management Reviewer → Review Coordinator), followed by the single stakeholder confirmation asked by Management Reviewer.

### Use-Case Scope of This Iteration

Inception Iteration 1 addresses **all 12 declared use cases at Inception identification and specification depth** (scope, actors, flows, cross-cutting mechanisms, candidate architecture and build/test environment) — it does **not** implement production use-case code. Executable implementation of use cases begins in Elaboration (Executable Architecture) and Construction (Component Implementation) per the IARI Development Process.

| Use Case | Declared Source | Inception Iteration 1 Scope | Later Phase Implementation Focus |
|---|---|---|---|
| UC-001 Clock In or Out (incl. FR-013 offline retry flow A2, MECH-04) | FR-001, FR-013 | Specified in Use-Case Model & Supplementary Specification; candidate architecture in SAD; build/CI skeleton | Elaboration executable architecture; Construction component implementation |
| UC-002 View Own Clocking History | FR-002 | Specified; candidate architecture in SAD | Construction |
| UC-003 View All Employee Clockings | FR-003 | Specified; candidate architecture in SAD | Construction |
| UC-004 Export Monthly Clocking CSV | FR-004 | Specified (exact 8-column/timezone/format contract); candidate architecture in SAD | Construction |
| UC-005 Correct or Insert Clocking | FR-005 | Specified (audit with previous value + reason); candidate architecture in SAD | Construction |
| UC-006 Read and Filter News | FR-006 | Specified; candidate architecture in SAD | Construction |
| UC-007 Publish News | FR-007 | Specified; candidate architecture in SAD | Construction |
| UC-008 Edit News | FR-008 | Specified; candidate architecture in SAD | Construction |
| UC-009 Unpublish News | FR-009 | Specified (no hard delete); candidate architecture in SAD | Construction |
| UC-010 Feature or Unfeature News | FR-010 | Specified (at most one featured); candidate architecture in SAD | Construction |
| UC-011 Search Employee Directory | FR-011 | Specified (LDAP read-only, 7 fields, R001 empty-attribute handling); candidate architecture in SAD | Elaboration executable architecture (LDAP stand-in); Construction component implementation |
| UC-012 Assign Worker Category | FR-012 | Specified (only person write, audited, non-authorizing); candidate architecture in SAD | Construction |

## Plan and Milestones

### Coarse Cross-Iteration Roadmap

Milestone sequence: **LCO → LCA → IOC → PR**. Total planned iteration count is **6 iterations** across 4 phases: Inception 1, Elaboration 2, Construction 2, Transition 1. This sits inside the 6 ± 3 heuristic and bends the rubber profile (Inception ~5% starting point) toward a single Inception iteration because scope is small and sharply bounded (12 UCs, 200 users, fixed UI design CON-019, pre-existing Keycloak/AD, no migration CON-017), while Elaboration receives 2 iterations to retire architectural and integration risks (R001 LDAP attribute mapping and empty-value handling, offline retry/idempotency, CSV exactness, audit atomicity) and absorb human validation feedback from real Keycloak/AD before LCA closes (CON-014). Construction receives 2 iterations to deliver employee-facing and HR-facing increments with executable tests; Transition receives 1 iteration for acceptance verification, documentation, release and handover to Infrastructure (CON-016).

Spend policy (CON-009, DC §8.1): no token budget or cap is declared and none is set. No iteration has completed yet, so **no measured actual exists and no token or elapsed-time forecast is stated anywhere in this plan**. Once Inception Iteration 1 closes, its measured token spend and agent elapsed time (reported separately from human queue days) become the basis for forecasting the next iteration and, before LCO, the next phase. Declared scope is never cut or deferred to fit an estimate. Human gates carry estimate **NONE** and a **14-day queue-time ceiling** (at 14 days the process SUSPENDS, nothing auto-filled); queue days are never added to agent tokens or agent elapsed time.

```plantuml
@startgantt
title Coarse Cross-Iteration Roadmap — Unanchored Sequence and Human Gates (No Calendar Dates)

[Inception I1 - LCO baseline (all 12 UCs scoped, candidate SAD, build env)] lasts 0 day
[LCO milestone review] happens at [Inception I1 - LCO baseline (all 12 UCs scoped, candidate SAD, build env)]'s end
[Human gate LCO confirm - est NONE, ceiling 14d queue] lasts 0 day
[Human gate LCO confirm - est NONE, ceiling 14d queue] starts at [LCO milestone review]'s end

[Elaboration I1 - executable architecture core (UC-001, UC-011, MECH-01/02)] lasts 0 day
[Elaboration I1 - executable architecture core (UC-001, UC-011, MECH-01/02)] starts at [Human gate LCO confirm - est NONE, ceiling 14d queue]'s end
[Elaboration I2 - architecture baseline completion + CON-014 feedback intake] lasts 0 day
[Elaboration I2 - architecture baseline completion + CON-014 feedback intake] starts at [Elaboration I1 - executable architecture core (UC-001, UC-011, MECH-01/02)]'s end
[Human gate CON-014 real Keycloak/AD validation feedback - est NONE, ceiling 14d queue] lasts 0 day
[Human gate CON-014 real Keycloak/AD validation feedback - est NONE, ceiling 14d queue] starts at [Elaboration I1 - executable architecture core (UC-001, UC-011, MECH-01/02)]'s end
[LCA milestone review] happens at [Elaboration I2 - architecture baseline completion + CON-014 feedback intake]'s end
[Human gate LCA confirm - est NONE, ceiling 14d queue] lasts 0 day
[Human gate LCA confirm - est NONE, ceiling 14d queue] starts at [LCA milestone review]'s end

[Construction I1 - employee self-service and directory (UC-001, UC-002, UC-006, UC-011, UC-012)] lasts 0 day
[Construction I1 - employee self-service and directory (UC-001, UC-002, UC-006, UC-011, UC-012)] starts at [Human gate LCA confirm - est NONE, ceiling 14d queue]'s end
[Construction I2 - HR administration and reporting (UC-003, UC-004, UC-005, UC-007 to UC-010)] lasts 0 day
[Construction I2 - HR administration and reporting (UC-003, UC-004, UC-005, UC-007 to UC-010)] starts at [Construction I1 - employee self-service and directory (UC-001, UC-002, UC-006, UC-011, UC-012)]'s end
[IOC milestone review] happens at [Construction I2 - HR administration and reporting (UC-003, UC-004, UC-005, UC-007 to UC-010)]'s end
[Human gate IOC confirm - est NONE, ceiling 14d queue] lasts 0 day
[Human gate IOC confirm - est NONE, ceiling 14d queue] starts at [IOC milestone review]'s end

[Transition I1 - acceptance verification, docs, release and handover (all 12 UCs)] lasts 0 day
[Transition I1 - acceptance verification, docs, release and handover (all 12 UCs)] starts at [Human gate IOC confirm - est NONE, ceiling 14d queue]'s end
[PR milestone review] happens at [Transition I1 - acceptance verification, docs, release and handover (all 12 UCs)]'s end
[Human gate PR confirm - est NONE, ceiling 14d queue] lasts 0 day
[Human gate PR confirm - est NONE, ceiling 14d queue] starts at [PR milestone review]'s end

note bottom
  UNANCHORED topological plan: every bar is a 0-day sequence marker, NOT a duration estimate.
  No project start date and no absolute calendar dates are projected.
  Agent spend: no measured actual exists yet (Inception I1 not run) -> no token/time forecast stated.
  Human gates: estimate NONE, queue ceiling 14 days (then process SUSPENDS, nothing auto-filled).
  Queue days are never added to agent tokens or agent elapsed time.
  Milestones LCO, LCA, IOC, PR are targets, none achieved at plan creation.
end note
@endgantt
```

| Milestone | Phase | Planned Iterations | Coarse Iteration Boundaries and Use-Case Focus | Milestone Exit Focus (Decided by Milestone Review, Not by This Plan) |
|---|---|---|---|---|
| LCO | Inception | 1 (Inception I1 — current) | All 12 UCs (UC-001 to UC-012) identified and specified at Inception depth; Vision, Supplementary Specification, Risk List, Iteration Plan, candidate SAD, build environment + CI on stand-ins, deployment/branching/contribution docs. | Stakeholders agree on scope; project viable; initial risks identified and strategies set; candidate architecture and build environment in place. |
| LCA | Elaboration | 2 (Elaboration I1–I2) | Elaboration I1: executable architecture core confronting highest technical risks — UC-001 (clocking + FR-013 offline retry/idempotency), UC-011 (LDAP directory + R001 empty attributes), MECH-01/MECH-02 (OIDC + two-level authorization), Design Model, data structures inline (Data Model NOT TRIGGERED), UI conformance to CON-019/NFR-006. Elaboration I2: complete architecture baseline across remaining UCs (UC-004 CSV, UC-005 audit, UC-007–UC-010 news invariants, UC-012 category), test cases and architecture test execution, intake of CON-014 human validation feedback via CRs. | Architecture baseline proven by executable architecture against stand-ins; CON-014 human validation feedback received before Elaboration closes; Design Model and SAD consistent. |
| IOC | Construction | 2 (Construction I1–I2) | Construction I1: employee self-service and directory increment — UC-001, UC-002, UC-006, UC-011, UC-012 with tests. Construction I2: HR administration and reporting increment — UC-003, UC-004, UC-005, UC-007, UC-008, UC-009, UC-010 with tests, completing all 12 UCs; User Documentation drafted. | All declared use cases implemented and integrated; test evaluation supports operational readiness; no open Critical/Major findings holding IOC. |
| PR | Transition | 1 (Transition I1) | All 12 UCs: acceptance test design/execution against AC-001 to AC-005 and NFRs, final Test Evaluation Summary, User Documentation finalization, Release Notes, release build, deployment and handover to Infrastructure (CON-016), requirements/design closure. | Product accepted for release; stakeholder confirms at PR (one question by Management Reviewer); handover to Infrastructure complete. |

### Current Iteration Plan — Inception Iteration 1

Fine plan for the current iteration only, built strictly on the IARI Development Process for Inception (orders 1–7 plus iteration close and LCO milestone review). Every work item is a stage the process runs in Inception, owned by its role. No size in hours, days, weeks or person-units is assigned to any work item; spend is recorded from measured actuals once the iteration runs.

```plantuml
@startgantt
title Inception Iteration 1 Fine Plan — Unanchored Stage Sequence (IARI Development Process Order)

[1 PE Development Case & Contribution Guide] lasts 0 day
[2 SA Vision, Use-Case Model, Supplementary Spec] lasts 0 day
[2 SA Vision, Use-Case Model, Supplementary Spec] starts at [1 PE Development Case & Contribution Guide]'s end
[3 PM Project Initiation (Risk List, Iteration Plan)] lasts 0 day
[3 PM Project Initiation (Risk List, Iteration Plan)] starts at [2 SA Vision, Use-Case Model, Supplementary Spec]'s end
[4 SA Candidate Architecture (SAD)] lasts 0 day
[4 SA Candidate Architecture (SAD)] starts at [3 PM Project Initiation (Risk List, Iteration Plan)]'s end
[5 Integrator Build Environment Setup] lasts 0 day
[5 Integrator Build Environment Setup] starts at [4 SA Candidate Architecture (SAD)]'s end
[6 TM Test Strategy Scope (no Test Plan artifact)] lasts 0 day
[6 TM Test Strategy Scope (no Test Plan artifact)] starts at [5 Integrator Build Environment Setup]'s end
[6 DM Deployment Strategy doc] lasts 0 day
[6 DM Deployment Strategy doc] starts at [5 Integrator Build Environment Setup]'s end
[7 CM Branching Strategy doc] lasts 0 day
[7 CM Branching Strategy doc] starts at [6 TM Test Strategy Scope (no Test Plan artifact)]'s end
[7 CM Branching Strategy doc] starts at [6 DM Deployment Strategy doc]'s end
[7 CCM Change Request ledger (if CR exists)] lasts 0 day
[7 CCM Change Request ledger (if CR exists)] starts at [7 CM Branching Strategy doc]'s end
[Iteration close: Integrator merge/tag -> SA SAD state -> PM Iteration Assessment] lasts 0 day
[Iteration close: Integrator merge/tag -> SA SAD state -> PM Iteration Assessment] starts at [7 CCM Change Request ledger (if CR exists)]'s end
[LCO Milestone Review (Reviewer -> BR -> MR -> RC)] happens at [Iteration close: Integrator merge/tag -> SA SAD state -> PM Iteration Assessment]'s end
[Human gate LCO stakeholder confirm - est NONE, ceiling 14d queue] lasts 0 day
[Human gate LCO stakeholder confirm - est NONE, ceiling 14d queue] starts at [LCO Milestone Review (Reviewer -> BR -> MR -> RC)]'s end

note bottom
  0-day bars are topological sequence markers only — NOT duration estimates.
  Parallel branches at order 6 (Test Manager, Deployment Manager) and order 7 (CM, CCM) converge before iteration close.
  Business Modeling (BPA) inactive; Capsule Designer and Software Archaeologist do not work.
  Optional artifacts (all 6) NOT TRIGGERED: no Glossary, PoC, Data Model, Deployment Model, UI Prototype, Test Plan.
  Test Evaluation Summary and Change Request written only once their process conditions hold.
  Agent spend: no measured actual yet -> no forecast. Human gate: estimate NONE, ceiling 14 days queue.
end note
@endgantt
```

```plantuml
@startuml
title Inception Iteration 1 Critical Chain — Sequential Agent Stretches to LCO Gate

start
:Stretch 1 — Process Engineer (Environment, order 1):
Development Case + docs/CONTRIBUTING.md
[spend: no measured actual yet];
:Stretch 2 — System Analyst (Requirements, order 2):
Vision + Use-Case Model + Supplementary Specification
[spend: no measured actual yet];
:Stretch 3 — Project Manager (Project Management, order 3):
Risk List + Iteration Plan
[spend: no measured actual yet];
:Stretch 4 — Software Architect (Analysis & Design, order 4):
Candidate Architecture in Software Architecture Document
[spend: no measured actual yet];
:Stretch 5 — Integrator (Implementation, order 5):
Build Environment Setup (Implementation Model in SCM, CI build/test on stand-ins)
[spend: no measured actual yet];
:Stretch 6 — Parallel convergence (order 6 -> order 7):
Test Manager (test scope; Test Plan NOT TRIGGERED) || Deployment Manager (docs/DEPLOYMENT_STRATEGY.md)
then Configuration Manager (docs/BRANCHING_STRATEGY.md) || Change Control Manager (Change Request only if CR exists)
[spend: no measured actual yet];
:Stretch 7 — Iteration close sequence:
Integrator merges iteration-close PR & tags baseline
-> Software Architect records architecture state in SAD
-> Project Manager writes Iteration Assessment
[spend: no measured actual yet];
:Stretch 8 — LCO Milestone Review lenses (sequential):
Reviewer -> Business Reviewer -> Management Reviewer -> Review Coordinator
[spend: no measured actual yet];
:Human gate — LCO stakeholder confirmation (Management Reviewer asks once):
estimate NONE; queue ceiling 14 days (separate clock, never summed);
stop

note right
  Depth = 8 sequential agent stretches from iteration start to LCO gate
  (plus 1 human gate on a separate queue-time clock).
  No measured actual exists before Iteration 1 completes,
  so no token or elapsed-time forecast is stated (CON-009, DC §8.1).
end note
@enduml
```

| Order | Process Stage (IARI Development Process — Inception) | Owner Role | Work Item Output (Artifact or Repository Path) | Depends On | Size / Spend |
|---|---|---|---|---|---|
| 1 | Development Case · Contribution Guide | Process Engineer | Development Case; `docs/CONTRIBUTING.md` (repository) | — | No size; measured actual recorded at iteration close |
| 2 | Vision & Glossary · Use-Case Model · Supplementary Specification | System Analyst | Vision; Use-Case Model; Supplementary Specification (Glossary NOT TRIGGERED — omitted) | Order 1 | No size; measured actual recorded at iteration close |
| 3 | Project Initiation | Project Manager | Risk List; Iteration Plan | Order 2 | No size; measured actual recorded at iteration close |
| 4 | Candidate Architecture | Software Architect | Software Architecture Document (candidate architecture, deployment section inline — Deployment Model NOT TRIGGERED) | Order 3 | No size; measured actual recorded at iteration close |
| 5 | Build Environment Setup | Integrator | Implementation Model (in SCM: .NET 10 solution skeleton, `.github/workflows/` CI build/test on stand-ins, no deploy step per CON-008) | Order 4 | No size; measured actual recorded at iteration close |
| 6 | Test Plan (stage) | Test Manager | Per-iteration testing scope in Iteration Plan (Test Plan artifact NOT TRIGGERED — omitted; Test Evaluation Summary only once there is something to record) | Order 5 | No size; measured actual recorded at iteration close |
| 6 | Deployment Strategy | Deployment Manager | `docs/DEPLOYMENT_STRATEGY.md` (repository) | Order 5 | No size; measured actual recorded at iteration close |
| 7 | CM Strategy Setup | Configuration Manager | `docs/BRANCHING_STRATEGY.md` (repository) | Orders 6 (Test Manager, Deployment Manager) | No size; measured actual recorded at iteration close |
| 7 | Change Request Management | Change Control Manager | Change Request ledger — only once a change request exists (SCM issues carry live CR state) | Order 7 (Configuration Manager) | No size; measured actual recorded at iteration close |
| Close | Iteration close sequence | Integrator → Software Architect → Project Manager | Approved iteration-close PR merged and baseline tagged (Integrator); architecture state recorded in SAD (Software Architect); Iteration Assessment with measured tokens, agent elapsed time and human queue days apart (Project Manager) | Orders 1–7 | Measured actuals recorded here |
| Gate | LCO milestone review | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator; Management Reviewer asks stakeholder confirmation once | Review Record findings/inspections; stakeholder LCO confirmation (human gate: estimate NONE, ceiling 14 days queue) | Iteration close | Agent spend from measured actuals; human queue days reported separately |

### Next Iteration Plan — Elaboration Iteration 1 (Building)

Next iteration to be built once LCO is sanctioned: **Elaboration Iteration 1**. Fine detail is bounded to stage-level scope and use-case selection; it will be refined with Inception measured actuals in the next Iteration Plan update. No token or time forecast is stated because no measured iteration actual exists yet.

| Order | Process Stage (IARI Development Process — Elaboration) | Owner Role | Planned Focus for Elaboration Iteration 1 |
|---|---|---|---|
| 1 | Use-Case Specification · Use-Case Detail & NFR Thresholds · Use-Case Storyboard | System Analyst, Requirements Specifier, User Interface Designer | Detail priority use cases UC-001 (incl. FR-013 flows), UC-011 (incl. R001 empty attributes), UC-002, UC-006 and cross-cutting MECH-01/MECH-02/MECH-04; quantify NFR thresholds; storyboards conforming to `docs/inputs/employee-portal-design.html` (CON-019, NFR-006, CON-020). User-Interface Prototype NOT TRIGGERED. |
| 2 | Development Case · Contribution Guide | Process Engineer | Re-evaluate DC triggers and contribution conventions against Inception Iteration Assessment. |
| 2 | Architecture Baseline · Architectural Proof-of-Concept · Analysis Classes · Design Model · Data Model · Boundary Classes | Software Architect, Designer, Database Designer, User Interface Designer | Architecture baseline for OIDC, LDAP, persistence, audit, offline retry and CSV; analysis/design classes and inline data structures (Data Model NOT TRIGGERED); boundary classes and navigation map. Architectural Proof-of-Concept NOT TRIGGERED unless a technical risk requiring empirical validation emerges and trigger fires. Capsule Designer does not work (`real-time-system = false`). |
| 3 | Executable Architecture · Code Review · Architecture Build | Implementer, Code Reviewer, Integrator | Executable architecture slice for UC-001 (clocking + offline retry/idempotency against stand-ins) and UC-011 (LDAP directory search against stand-in with empty job title/extension entries), integrated and built on hosted CI (CON-008). |
| 3 | Elaboration Planning | Project Manager | Update Risk List (R001/R002 status, human gate queue actuals) and Iteration Plan from Inception measured actuals. |
| 4 | Evaluation Mission · Test Cases · Architecture Test Execution · Test Ideas & Coverage | Test Manager, Test Designer, Tester, Test Analyst | Test cases and execution for executable architecture slice (FR-013 retry window/idempotency, R001 empty attributes, NFR-005 authorization, NFR-004 audit SQL checks); Test Evaluation Summary once there is something to record; Test Plan NOT TRIGGERED. |
| 4 | Deployment Topology | Deployment Manager | Deployment topology section in SAD / `docs/DEPLOYMENT_STRATEGY.md` (Deployment Model NOT TRIGGERED). |
| 5 | Baseline Identification Scheme · Change Control | Configuration Manager, Change Control Manager | Baseline tagging rules; CR ledger updated for any CRs raised (including CON-014 human validation feedback intake preparation). |

## Resources

Agent role assignment profile follows the IARI Development Process as tailored by the Development Case: 26 roles remain on the roster, but Business Process Analyst (`business-process-led = false`), Capsule Designer (`real-time-system = false`) and Software Archaeologist (Discovery inactive on greenfield) never take a turn. All 6 optional artifacts are NOT TRIGGERED (`get_optional_artifact_triggers` confirmed `fired: false` for each). Canonical discipline intensity matrix applies unchanged (Project Management: High in Inception, Medium in Elaboration, High in Construction, Medium in Transition).

```plantuml
@startuml
title Agent Role Assignment Profile Across Phases (Active Roles Only — DC Tailoring Applied)

skinparam packageStyle rectangle

package "Inception (LCO)" as P_Inc {
  [Process Engineer] as R_PE_I
  [System Analyst] as R_SA_I
  [Project Manager] as R_PM_I
  [Software Architect] as R_SA_A_I
  [Integrator] as R_INT_I
  [Test Manager] as R_TM_I
  [Deployment Manager] as R_DM_I
  [Configuration Manager] as R_CM_I
  [Change Control Manager] as R_CCM_I
}

package "Elaboration (LCA)" as P_Ela {
  [System Analyst] as R_SA_E
  [Requirements Specifier] as R_RS_E
  [User Interface Designer] as R_UID_E
  [Process Engineer] as R_PE_E
  [Software Architect] as R_SA_A_E
  [Designer] as R_DES_E
  [Database Designer] as R_DB_E
  [Implementer] as R_IMP_E
  [Code Reviewer] as R_CR_E
  [Integrator] as R_INT_E
  [Project Manager] as R_PM_E
  [Test Manager] as R_TM_E
  [Test Designer] as R_TD_E
  [Tester] as R_TST_E
  [Test Analyst] as R_TA_E
  [Deployment Manager] as R_DM_E
  [Configuration Manager] as R_CM_E
  [Change Control Manager] as R_CCM_E
}

package "Construction (IOC)" as P_Con {
  [Process Engineer] as R_PE_C
  [System Analyst] as R_SA_C
  [Requirements Specifier] as R_RS_C
  [Designer] as R_DES_C
  [Database Designer] as R_DB_C
  [User Interface Designer] as R_UID_C
  [Software Architect] as R_SA_A_C
  [Implementer] as R_IMP_C
  [Code Reviewer] as R_CR_C
  [Integrator] as R_INT_C
  [Project Manager] as R_PM_C
  [Test Manager] as R_TM_C
  [Test Designer] as R_TD_C
  [Tester] as R_TST_C
  [Test Analyst] as R_TA_C
  [Technical Writer] as R_TW_C
  [Deployment Manager] as R_DM_C
  [Configuration Manager] as R_CM_C
  [Change Control Manager] as R_CCM_C
}

package "Transition (PR)" as P_Tra {
  [Process Engineer] as R_PE_T
  [Deployment Manager] as R_DM_T
  [Technical Writer] as R_TW_T
  [Test Manager] as R_TM_T
  [Test Designer] as R_TD_T
  [Tester] as R_TST_T
  [Test Analyst] as R_TA_T
  [Project Manager] as R_PM_T
  [Implementer] as R_IMP_T
  [Code Reviewer] as R_CR_T
  [Integrator] as R_INT_T
  [System Analyst] as R_SA_T
  [Designer] as R_DES_T
  [Database Designer] as R_DB_T
  [Software Architect] as R_SA_A_T
  [Configuration Manager] as R_CM_T
  [Change Control Manager] as R_CCM_T
}

note bottom of P_Inc
  Never assigned in any phase (DC activation switches):
  Business Process Analyst (business-process-led = false),
  Capsule Designer (real-time-system = false),
  Software Archaeologist (Discovery inactive, greenfield).
  Review lenses (Reviewer, Business Reviewer, Management Reviewer,
  Review Coordinator) run at milestone reviews per process.
end note
@enduml
```

| Role | Inception | Elaboration | Construction | Transition | Inception Iteration 1 Assignment |
|---|---|---|---|---|---|
| Process Engineer | Active (High) | Active (Medium) | Active (Low) | Active (Low) | Development Case, `docs/CONTRIBUTING.md` (order 1) |
| System Analyst | Active (Critical) | Active (High) | Active (Medium) | Active (Low) | Vision, Use-Case Model, Supplementary Specification (order 2); SAD state at close is Architect's |
| Requirements Specifier | Not run in phase | Active (High) | Active (Medium) | Not run in phase | None in Inception |
| User Interface Designer | Not run in phase | Active (High) | Active (High) | Not run in phase | None in Inception (UI authority is CON-019 HTML reference) |
| Project Manager | Active (High) | Active (Medium) | Active (High) | Active (Medium) | Risk List, Iteration Plan (order 3); Iteration Assessment at iteration close |
| Software Architect | Active (Medium) | Active (Critical) | Active (High) | Active (Low) | Candidate Architecture in SAD (order 4); architecture state at iteration close |
| Designer | Not run in phase | Active (Critical) | Active (High) | Active (Low) | None in Inception |
| Database Designer | Not run in phase | Active (Critical) | Active (High) | Active (Low) | None in Inception (Data Model NOT TRIGGERED; inline data in Design Model later) |
| Implementer | Not run in phase (Integrator runs build setup) | Active (Medium) | Active (Critical) | Active (Medium) | None in Inception (Integrator owns build environment setup) |
| Code Reviewer | Not run in phase | Active (Medium) | Active (Critical) | Active (Medium) | None in Inception |
| Integrator | Active (Medium) | Active (Medium) | Active (Critical) | Active (Medium) | Build Environment Setup (order 5); iteration-close PR merge and baseline tag |
| Test Manager | Active (Low) | Active (Medium) | Active (Critical) | Active (High) | Per-iteration testing scope (order 6); Test Plan NOT TRIGGERED; Test Evaluation Summary only once there is something to record |
| Test Designer / Tester / Test Analyst | Not run in phase | Active (Medium) | Active (Critical) | Active (High) | None in Inception |
| Deployment Manager | Active (Low) | Active (Low) | Not run in phase (Technical Writer runs User Documentation at order 6) | Active (Critical) | `docs/DEPLOYMENT_STRATEGY.md` (order 6) |
| Technical Writer | Not run in phase | Not run in phase | Active (Medium) | Active (Critical) | None in Inception |
| Configuration Manager | Active (Medium) | Active (Medium) | Active (High) | Active (Medium) | `docs/BRANCHING_STRATEGY.md` (order 7) |
| Change Control Manager | Active (Medium) | Active (Medium) | Active (High) | Active (Medium) | Change Request ledger only once a CR exists (order 7) |
| Reviewer / Business Reviewer / Management Reviewer / Review Coordinator | Milestone review (LCO) | Milestone review (LCA) | Milestone review (IOC — Business Reviewer not listed for IOC in process) | Milestone review (PR — Business Reviewer not listed for PR in process) | LCO milestone review after Iteration Assessment; Management Reviewer alone asks stakeholder confirmation |
| Business Process Analyst / Capsule Designer / Software Archaeologist | Do not work | Do not work | Do not work | Do not work | Never assigned (DC activation switches) |

External human participants (not agent roles, never assigned agent work items): Infrastructure team (STK-003) and HR Director (STK-001) perform real Keycloak/AD validation before Elaboration closes (CON-014) and Infrastructure operates production after handover (CON-016); Software Engineer (STK-002) clarifies engineering doubts. Human gates are bounded in Risk List with estimate NONE and 14-day queue ceiling.

## Use Cases and Scenarios Addressed

Inception Iteration 1 addresses all 12 use cases at Inception scope/specification/architecture level. Scenarios named below are the ones specified in Use-Case Model and carried into candidate architecture and test scope this iteration; executable verification of these scenarios occurs in Elaboration and Construction as shown.

| Use Case | Scenarios / Flows Addressed This Iteration | Inception Evidence Produced | Executable Verification Phase |
|---|---|---|---|
| UC-001 Clock In or Out | Main online clock-in/out (FR-001); A1 toggle state; A2 offline retry up to 5 min from `t_press` (FR-013, AC-005); A3 duplicate idempotency key; A4 expired OIDC session | Use-Case Model UC-001 flows; Supplementary Specification MECH-01, MECH-02, MECH-04 rules; SAD candidate components for clocking, idempotency and retry; CI build skeleton | Elaboration (executable architecture) and Construction (full component tests) |
| UC-002 View Own Clocking History | Current-month own history; A1 empty month; A2 missing clock-out shown open (never fabricated hours) | Use-Case Model UC-002; SAD candidate query/projection design | Construction |
| UC-003 View All Employee Clockings | HR views all clockings with live AD identity projection; A1 non-HR denied; A2 AD unreachable message; A3 unknown AD id indicator | Use-Case Model UC-003; SAD LDAP projection and authorization design | Construction |
| UC-004 Export Monthly Clocking CSV | Exact 8 columns/order; Europe/Madrid month bounds and local `HH:mm`; `HoursWorked` from recorded timestamps (2 decimals); missing clock-out empty `ClockOut`/`HoursWorked`; `Corrected` Y/N; no row for clocking-free day; A3 non-HR denied; A4 AD unreachable | Use-Case Model UC-004; Supplementary Specification; SAD export component boundary (volatility locus) | Construction |
| UC-005 Correct or Insert Clocking | HR-only correction/insertion with non-blank free-text reason; atomic business + audit write (who, when, previous value, reason); A1 blank reason rejected; A2 non-HR denied; A3 invalid time order rejected | Use-Case Model UC-005; Supplementary Specification NFR-004-R5/R9; SAD transaction/audit design | Construction |
| UC-006 Read and Filter News | Newest-first published list; category filter (General, HR, IT, Events); featured banner iff one published featured item; A1 no featured → no banner; A3 network down → "no connection" with nothing cached | Use-Case Model UC-006; Supplementary Specification FR-013-R5; SAD news query and no-cache design | Construction |
| UC-007 Publish News | HR publishes title/body/date/category with optional featured flag; audit author + timestamp; A2 featured flag un-features previous atomically; A3 non-HR denied | Use-Case Model UC-007; Supplementary Specification NFR-004-R1; SAD news/audit design | Construction |
| UC-008 Edit News | HR edits fields and/or featured flag without republish; audit who + when; single-featured invariant | Use-Case Model UC-008; Supplementary Specification NFR-004-R2; SAD news/audit design | Construction |
| UC-009 Unpublish News | HR unpublishes → hidden from employees, row retained (never hard-deleted), audit author + timestamp; A1 featured item unpublished → banner omitted, no auto-featuring | Use-Case Model UC-009; Supplementary Specification NFR-004-R3; SAD state model | Construction |
| UC-010 Feature or Unfeature News | Manual set/clear featured; at most one featured under concurrency; zero featured valid; audit author + timestamp | Use-Case Model UC-010; Supplementary Specification NFR-004-R2; SAD transaction/constraint design | Construction |
| UC-011 Search Employee Directory | Search by name/department/office and filter by worker category; seven fields; A1 empty job title/extension rendered cleanly (`—`, R001); A2 unset category `—`; A3 network/AD down → "no connection", nothing cached; AC-003 <10 s lookup target | Use-Case Model UC-011; Supplementary Specification CON-014-STANDIN, CON-012-R1; SAD LDAP read-only projection and configurable attribute mapping (R001 avoidance) | Elaboration (LDAP stand-in executable architecture) and Construction |
| UC-012 Assign Worker Category | HR assigns or clears category from directory screen; only person write in portal; audit author + timestamp; never affects permissions (NFR-005); AD untouched (CON-013) | Use-Case Model UC-012; Supplementary Specification worker category value set (Full-time, Part-time, Contractor, Intern from CON-019, configurable) and NFR-004-R4; SAD mapping table design | Construction |

## Evaluation Criteria

### (a) Declared Acceptance Criteria (AC-001 to AC-005) — Disposition and Evidence

Every declared AC-NNN is accounted for below. None is closed by Inception documentation alone: Inception produces the specification, architecture and environment evidence that makes each criterion testable, and names the later iteration where executable/acceptance evidence closes it. No AC-NNN is invented.

| Acceptance Criterion | Addressed This Iteration (Inception I1) — Evidence Produced Now | Deferred To (Named Iteration for Closure Evidence) | Closure Evidence Required at That Iteration |
|---|---|---|---|
| AC-001 An employee can clock in and out without help from HR or the development team. | Yes — UC-001 main flow and A1 specified in Use-Case Model; usability rule AC-001-R1 in Supplementary Specification; candidate clocking UI/API architecture in SAD; build/CI environment ready. | Elaboration I1 (executable architecture slice) and Construction I1 (full UC-001 implementation); final acceptance confirmation in Transition I1. | Passing unassisted clock-in and clock-out test on implemented UC-001 in current Chrome and Edge (CON-011) against stand-in OIDC, recorded in Test Case / Test Evaluation Summary; final acceptance verification at Transition I1. |
| AC-002 An HR Administrator can publish a news item without technical assistance. | Yes — UC-007 flow and validation specified in Use-Case Model; usability rule AC-002-R1 and audit rule NFR-004-R1 in Supplementary Specification; candidate news/audit design in SAD. | Construction I2 (UC-007 implementation); final acceptance confirmation in Transition I1. | Passing unaided HR publish test (title, body, date, category, optional featured flag) with direct-SQL audit verification and non-HR denial check, recorded in Test Case / Test Evaluation Summary. |
| AC-003 Any employee finds a colleague's phone/email in under 10 seconds. | Yes — UC-011 search/filter and seven-field contract specified; R001 empty-attribute handling and AC-003-PERF measurement boundary in Supplementary Specification; LDAP read-only projection and configurable mapping in SAD scope. | Elaboration I1 (LDAP stand-in query performance and empty-attribute rendering) and Construction I1 (full UC-011 UI); timed human-task acceptance in Transition I1. | Timed lookup test from directory screen open to locating target extension/email < 10 s on current Chrome/Edge over corporate network, plus LDAP query timing leaving budget within NFR-001; recorded in Test Case / Test Evaluation Summary. |
| AC-004 80% of employees complete at least one clocking with no prior training. | Yes — single prominent Clock In/Clock Out design mandated by CON-019 and specified in UC-001 / CON-019-R1; learnability rule AC-004-R1 and R002 mitigation linked in Risk List. | Construction I1 (implemented clocking UI usability verification) and Transition I1 (adoption/usability validation). | Untrained usability/adoption test evidence showing >= 80% of participating employees complete at least one clocking with no prior training, recorded in Test Evaluation Summary (and post-launch adoption tracked against BG-003 by sponsor). |
| AC-005 A clocking made while the corporate network is down for up to 5 minutes is not lost (retried and recorded with press time); beyond 5 minutes reported to HR; directory and news show "no connection" with nothing copied locally. | Yes — UC-001 A2/A3 and MECH-04 rules FR-013-R1 to FR-013-R6 specified (5-minute window from `t_press`, client timestamp stored, idempotency key uniqueness, expiry never auto-POSTs, directory/news "no connection" with zero local cache); candidate retry/idempotency architecture in SAD scope. | Elaboration I1 (executable architecture fault-injection tests) and Construction I1 (full browser + server verification); final acceptance in Transition I1. | Automated boundary tests at < 5 min (e.g., 4 min 59 s → recorded with original `t_press`) and >= 5 min (no further auto-POST, HR instruction shown, reload does not resume), concurrent duplicate POST test (exactly 1 row), and offline directory/news inspection confirming "no connection" and zero service worker / Cache Storage / local payload copies — recorded in Test Case / Test Evaluation Summary. |

### (b) Inception Iteration 1 Exit Criteria (This Iteration's Own Gate to LCO Review)

| Exit Criterion | Verification Evidence | Owner |
|---|---|---|
| EC-1 Development Case is current and `docs/CONTRIBUTING.md` exists in repository with Working with IARI section, label table and strategy pointers. | Development Case artifact; `docs/CONTRIBUTING.md` in SCM. | Process Engineer |
| EC-2 Vision, Use-Case Model (UC-001 to UC-012 tracing FR-001 to FR-013, cross-cutting mechanisms via `<<include>>` only) and Supplementary Specification (NFR-001 to NFR-006, CON-001 to CON-020, MECH-01 to MECH-04) are persisted and consistent. | Artifacts in SCM; trace links UC → FR registered. | System Analyst |
| EC-3 Risk List scores R001 and R002 on IARI P/I scale with correct magnitude bands, explicit strategies, mitigation and contingency, human gates bounded at estimate NONE / 14-day queue ceiling, and `DependsOn` traces registered; no High/Significant risk self-accepted. | Risk List artifact and trace graph. | Project Manager |
| EC-4 Iteration Plan carries coarse roadmap (LCO/LCA/IOC/PR, 6 iterations), current and next iteration plans, role profile excluding BPA/Capsule Designer/Software Archaeologist, all AC-001 to AC-005 accounted for, and no token box or person-unit sizes. | Iteration Plan artifact. | Project Manager |
| EC-5 Software Architecture Document contains candidate architecture covering all 12 UCs and MECH-01 to MECH-04, deployment section placing Keycloak inside corporate network as external pre-existing system (CON-005) and portal + PostgreSQL 18 on internal Windows Server (CON-003, CON-007), stand-in configuration boundaries (CON-014), and R001 avoidance design. | Software Architecture Document artifact. | Software Architect |
| EC-6 Build environment setup committed to SCM: .NET 10 (`net10.0`) solution builds on hosted SCM CI (`.github/workflows/`) and runs automated smoke tests against stand-ins only; CI holds no production secrets and has no deploy step (CON-008). | SCM commit/PR and CI build status from `scm_get_build_status` (cited by observed run id only, never fabricated). | Integrator |
| EC-7 `docs/DEPLOYMENT_STRATEGY.md` and `docs/BRANCHING_STRATEGY.md` exist in repository; per-iteration testing scope is defined in this plan; Test Plan, Glossary, Architectural Proof-of-Concept, Data Model, Deployment Model and User-Interface Prototype are NOT produced (triggers not fired); Test Evaluation Summary and Change Request produced only if their process conditions hold. | Repository files; artifact registry check. | Deployment Manager, Configuration Manager, Test Manager, Change Control Manager |
| EC-8 Iteration close sequence executed: Integrator merges approved iteration-close PR and tags baseline; Software Architect records architecture state in SAD; Project Manager writes Iteration Assessment recording measured tokens, agent elapsed time and human queue days separately (never summed) and updates Risk List with what the iteration proved. | SCM merge/tag evidence; SAD; Iteration Assessment; Risk List. | Integrator, Software Architect, Project Manager |
| EC-9 LCO milestone review completed by Reviewer → Business Reviewer → Management Reviewer → Review Coordinator with no open Critical finding holding the phase; Management Reviewer asks stakeholder once for LCO confirmation and sanction to advance (human gate estimate NONE, 14-day queue ceiling). | Review Record and recorded inspections; stakeholder answer via Management Reviewer. | Review lenses / Management Reviewer |

### LCO Readiness Assessment (Initial — Pre-Execution)

At plan creation (before Iteration 1 closes), LCO readiness is **On track — not yet achieved**. Scope is unambiguous and fully traced to 13 FRs, 6 NFRs, 20 CONs, 5 ACs and 3 BGs; Keycloak OIDC client is already registered with credentials held by the development team (STK-003); UI visual authority is committed (CON-019); no token budget cap constrains scope (CON-009). The two declared risks are manageable without stakeholder risk-acceptance grants: R001 (Significant, exposure 9) is avoided through stand-in fixtures, configurable LDAP mappings, tolerant rendering and CON-014 human validation; R002 (Moderate, exposure 6) is accepted under PM authority with usability and sponsor-communication mitigations. The principal watch item for LCO is completing the downstream Inception stages (candidate SAD, build environment + CI on stand-ins, deployment/branching docs) and closing the iteration with measured actuals before the LCO milestone review.
