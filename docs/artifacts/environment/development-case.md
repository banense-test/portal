## Document Control
- Phase: Elaboration
- Status: Draft — Elaboration iteration 3
- Milestone Target: Lifecycle Architecture (LCA)
## Tailoring Overview
Portal is an internal web portal for Cuba Corp: clocking (FR-001, FR-010, FR-011), internal news (FR-002 to FR-006), corporate directory (FR-007, FR-008) and the monthly CSV export (FR-009). This document holds only the project's deltas from the IARI Development Case baseline; the baseline holds the roster, the CORE catalog, the canonical intensity matrix and the ownership map, and is not restated here.

**Organization assessment.** The development organization is the engine's 26-role roster, one agent per role, every role invoked once per stage of the iteration sequence. No human developer is on the team: the technical roles build and test against the stand-ins named in CON-017, and the real Keycloak and AD are validated by Infrastructure and HR, not by the team. There is no budget cap on token spend (CON-016) — iteration spend is measured and forecast, never used to cut scope. Process maturity: the baseline's discipline ordering, exit criteria and milestone reviews hold unchanged; no discipline is added, no milestone criterion is added.

**What Inception showed, and what it moved in this process.** Three Inception iterations closed for one phase. The first LCO gate confirmed the scope and withheld the sanction with two Major findings open; the second did the same with one Major open; the third was granted. Measured Inception actual: 21,539,828 tokens, agent time 1.2 h, stakeholder queue 60 min — the same phase cost more than twice in agent time than the two iterations the plan first carried, and every added iteration re-read the whole live artifact surface (R007). Two consequences are now process for this project:

- **A finding is closed before the next gate is asked, not answered in prose.** The refusal ordered the correction iteration, and the correction iteration's exit criteria were written from the finding ledger — that is what the Iteration Plan's evaluation criteria carry in Elaboration too.
- **One fact, one place is a review criterion here.** Two of the Inception findings were the same defect class: an artifact restating a build observation its owner in the Risk List had superseded. No artifact of this project restates another artifact's observed state; it cites the owner.

**What this project changes.** Three thin plug-ins, one structural classification, and project references. No structural plug-in alters the process shape beyond the classification recorded in § Disciplines and Intensity.

```plantuml
@startuml
title Portal — process configuration: baseline, thin plug-ins, project record, references

component "RUP Library" as LIB
component "IARI DC baseline\n26 roles · 16 CORE artifacts · 6 OPTIONAL artifacts\ncanonical intensity matrix" as BASE
component "Thin plug-in A\nbusiness-process-led = false" as PA
component "Thin plug-in B\nreal-time-system = false" as PB
component "Thin plug-in C\nsix OPTIONAL triggers evaluated — none fired" as PC
component "Project record\nversion policy: .NET 10 · PostgreSQL 18" as PD
component "Portal Development Case\n(delta only — this document)" as DC
component "docs/CONTRIBUTING.md\ncontribution guide" as CG
component ".github/workflows\nCI workflow — owned by Integrator" as CI
component "docs/BRANCHING_STRATEGY.md\nConfiguration Manager" as BS
component "docs/DEPLOYMENT_STRATEGY.md\nDeployment Manager" as DS
component "docs/inputs/employee-portal-design.html\nproject input (CON-019)" as DES

LIB --> BASE : instantiated by
BASE --> PA
BASE --> PB
BASE --> PC
BASE --> PD
PA --> DC
PB --> DC
PC --> DC
PD --> DC
DC ..> CG : references
DC ..> CI : references by path and owner
DC ..> BS : references
DC ..> DS : references
DC ..> DES : references
@enduml
```

**Classification (DC §4 and §10).**

- **business-process-led = false.** Cuba Corp does not ask the portal to model, document or redesign a business process. The three declared employee/HR goals (FR-001, FR-002, FR-007 and their derived companions) are system use cases the portal supports by recording clockings, publishing news and reading AD (CON-006). There is no business-rule set, no business vocabulary and no to-be process for the Business Process Analyst to assess; the Business Modeling discipline is inactive and the Business Process Analyst does not take a turn. The rules the stakeholder declared (CON-001 to CON-005, CON-021) are constraints and NFRs, carried by the Supplementary Specification.
- **real-time-system = false.** No hard deadline and no concurrent event-driven or reactive behaviour is declared. NFR-001 sets response-time thresholds (page under 3 s, clocking under 1 s), and AC-005 sets a 5-minute browser retry window for one clocking press — both are response-time and retry requirements of a request/response Razor Pages application (CON-012), not a real-time system. The Capsule Designer does not take a turn.

```plantuml
@startuml
title Portal — the Elaboration process as this project runs it, and where it departs from the baseline

start

:Process Engineer — Development Case, contribution guide
Environment — Medium;
note right
  docs/CONTRIBUTING.md takes the conventions the Software
  Architecture Document and the Design Model now fix:
  Implementation View layout, dependency rules, design
  guidelines, pinned libraries, physical schema naming
end note

:Requirements — High
System Analyst — Use-Case Specification
Requirements Specifier — Use-Case Detail and NFR thresholds
User Interface Designer — Use-Case Storyboard;
note right
  Glossary skipped — trigger not fired
  User-Interface Prototype skipped — CON-019 design is mandatory
end note

:Analysis and Design — Critical
Software Architect — Architecture Baseline (COMP-001..COMP-012,
INT-001..INT-011, ADR-001..ADR-009, SS-01..SS-12 resolved)
Designer — Analysis Classes, Design Model
Database Designer — physical schema, a section of the Design Model
User Interface Designer — boundary classes, navigation map;
note right
  Architectural Proof-of-Concept skipped — one retirement mode
  recorded per architectural risk; no two mechanisms compete
  Capsule Designer takes no turn — real-time-system = false
  Data Model skipped — 4 record families, no data migration (CON-018)
  Deployment Model skipped — one host, one instance, one environment
end note

:Implementation — Medium
Implementer — Executable Architecture (R001, R006, R008 mechanisms
in src/ — the mechanism is the Construction baseline)
Code Reviewer — code review
Integrator — Architecture Build (R011 avoid stage first);

:Project Management — Medium
Iteration Plan, Risk List;

:Test — Medium
Test Designer — Test Case (AC-005 retry and duplicate rejection mandatory)
Tester — Architecture Test Execution
Test Analyst — Test Ideas and Coverage Analysis
Test Manager — Test Evaluation Summary, evolved from the Inception mission;
note right
  Test Plan skipped — no formal delivery, audit or
  contractual test reporting
end note

:Deployment — Low
Deployment Manager — Deployment Topology, a section of the SAD;

:Configuration and Change Management — Medium
Configuration Manager — Baseline Identification Scheme
Change Control Manager — Change Request ledger, opened when a change request exists;

:LCA milestone review — Reviewer, Business Reviewer,
Management Reviewer, Review Coordinator;

stop
@enduml
```
## Disciplines and Intensity
Discipline intensity per phase is the canonical matrix, unchanged. This project states no deviation from it and none is granted; the matrix is confirmed at the intensity of the phase in progress — **Elaboration: Requirements High, Analysis & Design Critical, Implementation Medium, Test Medium, Deployment Low, Configuration & Change Management Medium, Project Management Medium, Environment Medium** — and no other figure is assigned here.

- **Inactive: Business Modeling** — `business-process-led = false` (§ Tailoring Overview). The Business Process Analyst takes no turn in any phase. The Glossary optional artifact, whose trigger is specialist vocabulary, is not fired.
- **Inactive: Discovery** — not declared here; this project is not built on an existing system, and the SoftwareArchaeologist does not work here.
- **Active: Requirements, Analysis & Design, Implementation, Test, Deployment, Configuration & Change Management, Project Management, Environment** — the eight always-active disciplines, each at the canonical matrix intensity for the phase in progress.
- **Trigger-conditional role: the Capsule Designer takes no turn** — `real-time-system = false`. The role-activation and OPTIONAL-trigger picture is drawn once, in the diagram of § Optional Artifact Triggers.

**Elaboration is Analysis & Design's phase (Critical).** The architecture baseline is the deliverable the phase is judged on, so the intensity the matrix already gives that discipline is applied where the process can carry it: the Software Architect and Designer stages precede the Implementer's executable architecture in the same iteration, and a component boundary, interface contract or design guideline is fixed in the Design Model or the Software Architecture Document before the Implementer codes against it. The Implementer's Elaboration work is the mechanisms the Software Architecture Document's top technical risks name — not a first slice of product features.

**No intensity deviation is requested.** The Inception actuals (21,539,828 tokens over three iterations for one phase) are evidence about the cost of re-reading the artifact surface (R007), not about a discipline needing more or less ceremony: the phases' review criteria, milestone reviews and exit criteria are those of the baseline and are applied as written.
## Artifacts and Templates
All 16 CORE artifacts are produced, each with the baseline's primary owner. No CORE artifact is omitted, no ownership is reassigned, and no artifact outside the CORE + OPTIONAL universe is produced.

Project-specific templates and forms — each is a departure the discipline experts set at the Elaboration baseline, not a restatement of the baseline's artifact catalog:

- **Employee data is AD-owned** (CON-006, CON-007). Where the Design Model or the Supplementary Specification describes the directory, the six non-category fields are read-only projections of AD and the portal's own person record is the two-column link `AD user id → category`. No local employee entity, no synchronisation, no reconciliation is modelled. The Design Model carries this as a value object that is never persisted, not as a record family.
- **The store is four record families** — clocking, news item, worker-category link, audit. The column-level physical design (table names, column types, index, constraint, trigger, privilege) is the Database Designer's, stated inside the Design Model; the Design Model is where the persistence model lives because the Data Model optional artifact is not triggered. Record families, invariants and derived values are stated once there and referenced by id elsewhere.
- **The CSV export contract** (FR-009, CON-009) is stated once, in the Supplementary Specification; the Design Model's export row repeats none of it — it cites FR-009.
- **The UI visual layer** (CON-019): `docs/inputs/employee-portal-design.html` is the mandatory authoritative design. UI artifacts, the boundary-class patterns and the navigation map reference it rather than re-deriving a visual language; no screen may exist that the declared exclusions forbid (archive, delete, audit view, permission screen, category administration, employee edit, self-service correction).
- **The UI and the application meet at an interface.** A boundary class calls a component interface of the Software Architecture Document's Logical view and never a design class, and none reaches the Audit Trail, AD Directory Gateway or Portal Store directly. A UI section that describes a screen without naming the interface operation it calls is incomplete.
- **Test Cases**: each traces to the UC it verifies (`Tests`) and covers its alternative flows; AC-005's 5-minute retry and duplicate rejection is a mandatory test case. A test case whose evidence is a human measurement on the corporate network (NFR-001, NFR-002, NFR-007, AC-001..AC-005) names the human round as its evidence source rather than claiming it from CI.
- **One fact, one place.** An artifact states the observed state it owns — the Risk List owns the build observation on its R011 row, the Test Evaluation Summary owns its build-of-record row — and every other artifact cites it by id. No artifact restates a value another artifact owns, and no diagram title carries an iteration stamp: Document Control alone carries the dating.
- **Traceability** is written once, in the row of the more concrete element's author (§6.2 of the baseline); an owner's table never copies an edge into `Traces To` except `DependsOn`. This document carries none.
## Optional Artifact Triggers
All six OPTIONAL artifacts were re-evaluated against the artifacts this Elaboration iteration baselined — the Software Architecture Document, its twelve components, the four record families and the Deployment view. None fires. The evaluation is re-run every iteration and recorded with the optional-artifact trigger record; the roles that read it are the optional-generator roles.

**Glossary — NOT TRIGGERED.** No specialist vocabulary requiring stakeholder-validated definitions is declared. The closed value lists (CON-005 four worker categories, CON-021 four news categories) are constraints in the Supplementary Specification, not a glossary.

**Architectural Proof-of-Concept — NOT TRIGGERED.** The Elaboration half of the condition holds; the second half does not, as the Software Architecture Document's Top technical risks records it. No risk's retirement mode in the Risk List is a candidate comparison: each architectural risk has one decided mechanism, retired either by the real mechanism built in `src/` (R001, R006, R008 — *single-mechanism*, evolutionary, the code becomes the Construction baseline) or by reasoning against the declared constraints (R003, R009 — *analysis-only*). No two mechanisms compete anywhere in this architecture, so there is no candidate set for a proof-of-concept artifact to carry; the acceptance criterion that retires each risk is stated on the risk's row of that table and is executed by the Implementer and Tester in this iteration. Should a later iteration introduce a competing set of mechanisms, the trigger re-evaluates on that Risk List.

**Data Model — NOT TRIGGERED.** No data migration is in scope (CON-018: the portal starts empty), and the entity count is four record families — not above ten: clocking, news item, worker-category link, audit. The column-level physical design is the Database Designer's and it is stated inside the Design Model (four tables TBL-001..TBL-004, constraints, indexes, triggers, privileges), which is where the persistence model lives when this trigger does not fire.

**Deployment Model — NOT TRIGGERED.** The Elaboration half of the condition holds and the topology half does not: one internal Windows Server estate operated by Infrastructure (CON-010, CON-013) carrying the one ASP.NET Core application and one PostgreSQL instance, with no cluster, no second environment that this project deploys to (CI never deploys — CON-015) and no node outside the corporate network (CON-014, NFR-007). Deployment is a section of the Software Architecture Document; the Deployment Manager's topology output is that section.

**User-Interface Prototype — NOT TRIGGERED.** The visual layer is fixed and mandatory — `docs/inputs/employee-portal-design.html` (CON-019) — and NFR-008, NFR-009 settle contrast, focus, target size, keyboard operability and language. The Design Model's boundary classes and navigation map are drawn against that design; a prototype would elicit nothing the stakeholder has not already fixed.

**Test Plan — NOT TRIGGERED.** No formal delivery, regulatory audit or contractual test reporting is declared. NFR-003 states no external compliance regime applies and no retention period is mandated, and it explicitly excludes an in-portal audit view. The Iteration Plan defines per-iteration testing scope; the Test Evaluation Summary carries the mission and the first executed results.

```plantuml
@startuml
title Portal — optional artifact triggers (evaluated against the Elaboration baseline) and discipline activation

package "Inactive on Portal" {
  class "Business Modeling discipline" as BM
  class "SoftwareArchaeologist role" as SA
}
note bottom of BM : business-process-led = false
note bottom of SA : Discovery inactive — not built on an existing system

package "OPTIONAL artifacts — all NOT TRIGGERED" as OPT {
  class "Glossary" as GL
  class "Architectural Proof-of-Concept" as POC
  class "Data Model" as DM
  class "Deployment Model" as DEP
  class "User-Interface Prototype" as UIP
  class "Test Plan" as TP
}
note right of GL : no specialist vocabulary requiring\nstakeholder-validated definitions
note right of POC : no risk retired by a candidate comparison —\none decided mechanism per risk, built in src/\nor reasoned (SAD Top technical risks)
note right of DM : four record families; no migration\n(CON-018). Physical design sits in the\nDesign Model (TBL-001..TBL-004)
note right of DEP : one internal estate, one PostgreSQL\ninstance, one deployed environment —\nthe SAD Deployment View
note right of UIP : CON-019 design is fixed and mandatory
note right of TP : no formal delivery, audit or\ncontractual test reporting

package "Active disciplines — per canonical matrix" as ACT {
  class "Requirements — High" as RQ
  class "Analysis & Design — Critical" as AD
  class "Implementation — Medium" as IM
  class "Test — Medium" as TS
  class "Deployment — Low" as DP
  class "Cfg & Change Mgmt — Medium" as CM
  class "Project Management — Medium" as PM
  class "Environment — Medium" as EN
}
note bottom of ACT : Elaboration intensities, canonical matrix
@enduml
```
## Roles and Ownership
The 26-role roster and the fixed primary ownership per artifact are the baseline's; this project neither merges nor reassigns them.

Role deltas:

- **Business Process Analyst — no turn.** Inactive discipline (`business-process-led = false`).
- **SoftwareArchaeologist — no turn.** Discovery is inactive.
- **Capsule Designer — no turn.** `real-time-system = false`: no capsule, protocol or signal is designed. The Design Model states under Capsules, Protocols and Signals that there is none to design.
- **Project Manager** scores R001 and R002 and numbers every team-identified risk from R003 onwards, as the risk acceptance policy requires; the Risk List row owns any observed build state a plan needs, and the Iteration Plan cites that row.
- **ChangeControlManager** owns the Change Request ledger and is the only role that assigns priority; a `[DERIVED]` element carries its marker until the stakeholder confirms it — no CCB approval retires the marker. The ledger is opened when the first change request exists: no change request exists at this point of the project.
- **SoftwareArchitect** anchors the recorded version policy (.NET 10, PostgreSQL 18) in the Software Architecture Document and resolves against the registry the libraries the mechanisms need inside that pin; the Process Engineer records the policy, the Software Architect resolves it. A library the policy does not pin is the Software Architect's to resolve inside the pinned major, never a licence to move the major (R009).
- **DatabaseDesigner** states the column-level physical design inside the Design Model — this project has no separate Data Model artifact (§ Optional Artifact Triggers); the Designer's and the Database Designer's blocks of the Design Model are co-owned and each edits only its own section.
- **UserInterfaceDesigner** owns the boundary classes, the navigation map and the UI patterns in the Design Model; the screen-level storyboards stay in the Use-Case Model.
- **CodeReviewer** reviews the mechanisms the Implementer builds in this phase and records findings against the Review Record; a finding owned by another role is that role's to correct in its next turn, the lens's to close.

**Who reads the Development Case.** Every role reads this document before its stage — the classification, the optional triggers and the tool references are the process it runs. A role that finds the process silent on its stage emits the question in its turn rather than inventing a rule; a role that finds a rule it cannot keep reports it to the Process Engineer in the iteration it occurs.
## Guidelines and Procedures
**Measurement policy for this project.** Two quantities are tracked — tokens consumed, and elapsed time split into agent time and human queue time. This project's use of them, since no budget cap or cap on spend exists (CON-016):

| Quantity | What this project does with it | Who reads it |
|---|---|---|
| Tokens consumed per iteration | Recorded at iteration close; forecasts the next iteration's spend; never used to cut, defer or re-scope declared scope | Project Manager (Iteration Plan, Iteration Assessment) |
| Elapsed time — agent time | Shows which discipline stage holds the iteration open | Project Manager, Process Engineer |
| Elapsed time — human queue time | A human gate (stakeholder answer, Infrastructure validation per CON-017) measured in days of queue time; a human gate is a risk, bounded in the Risk List (R004), never forecast | Project Manager (Risk List) |

No metric is tracked for which a decision cannot be named. No per-iteration velocity is quoted: the only measured figure quoted is the phase actual of a closed phase.

**Entry criteria for an iteration (checked before any stage of it runs).** Every iteration starts with the Development Case checkpoint, and the checkpoint is the Process Engineer's, on these four conditions:

| Entry criterion | What satisfies it |
|---|---|
| Development Case current | Every finding, approved change request and suspect trace on it is dispositioned; its classification, optional triggers and version policy re-recorded this iteration |
| Prior iteration's findings dispositioned | Each finding the prior milestone review left open has an owner and a stage in this iteration — a Critical or Major finding is reworked before any role consumes the artifact again |
| Baseline exists to build on | The artifacts the phase's first stage consumes exist at their baseline; a mandatory upstream missing is reported as BLOCKED by the consuming role, never worked around |
| Contribution guide current | `docs/CONTRIBUTING.md` carries the conventions the architecture now fixes (§ Artifacts and Templates) |

**Exit criteria for an iteration (the milestone review's to judge, not the role's).** An iteration ends when its exit criteria pass, the Integrator merges the iteration-close pull request, the Project Manager writes the Iteration Assessment and the milestone review of the phase runs. No role declares an iteration, phase or milestone complete in its own output — the Management Reviewer asks the stakeholder, and the stakeholder's answer is the gate (R004, R012). A phase that does not close takes another iteration; declared scope is never cut or deferred to close it (CON-016).

**Process rules Inception established, now standing for this project.**

- **A finding is corrected in the artifact, not answered in prose.** The correction lands in the artifact, the recording lens verifies it and closes it by `resolve_artifact_finding`; "addressed" in a note closes nothing.
- **One fact, one place.** An artifact states the observed state it owns and every other artifact cites the owner's row by id. The Risk List's R011 row owns the build observation; the Test Evaluation Summary owns its own build row. No artifact restates a value its owner supersedes.
- **No diagram title carries an iteration stamp.** Document Control alone dates an artifact.
- **A suspect trace is cleared in the iteration it is raised** — formal trace registration by the element's author, before phase close.
- **A `[DERIVED]` marker survives only until the stakeholder answers;** the answer is written into the artifact in the stakeholder's own words and the marker deleted. A CCB decision does not retire it.
- **Nothing outside the declared scope is produced.** Every capability the exclusions name has no screen, no state and no component; a `[RECOMMENDATION — requires CR]` is written in the artifact, not built.

**Tool references (by path and owning role).**

| Tool configuration | Path | Owning role |
|---|---|---|
| CI workflow | `.github/workflows/` | Integrator |
| Contribution guide and conventions | `docs/CONTRIBUTING.md` | Process Engineer |
| Branching strategy | `docs/BRANCHING_STRATEGY.md` | Configuration Manager |
| Deployment strategy | `docs/DEPLOYMENT_STRATEGY.md` | Deployment Manager |
| Authoritative UI design | `docs/inputs/employee-portal-design.html` | Project input |

**Version policy.** Recorded for this project and enforced over the registry's latest: `.NET 10` (CON-011), `PostgreSQL 18` — major pinned, patch level floats (CON-013), and the browser target current Chrome and Edge (NFR-006). The Software Architecture Document's Technology baseline anchors the policy and the three libraries the declared mechanisms resolve to inside it (OIDC authentication, LDAP read, PostgreSQL access) — the policy pins no library beyond the framework, so a library resolved inside the pinned major is the Software Architect's and is never a licence to move the major (R009). A version outside the policy is a Change Request.

**Contribution contract.** `docs/CONTRIBUTING.md` holds the one authoritative statement of how a change is requested, labelled, branched and reviewed in this repository and what the architecture fixes as code and test conventions. Its label vocabulary, branch rules and review checklist govern every role's handoff; where another guide in the repository differs, `docs/CONTRIBUTING.md` holds. Conventions that belong to a discipline (design guidelines, dependency rules, the physical-schema naming convention) are authored by that discipline in its own artifact and only cited by the Development Case — the Development Case does not restate them.

**Iteration preparation (repeats every iteration).**

```plantuml
@startuml
title Portal — Prepare Environment for an Iteration (runs every iteration)

start
:Process Engineer reads the findings ledger, the change request ledger
and the prior iteration's assessment;
if (a finding, a CR or a suspect trace targets the Development Case?) then (yes)
  :Evolve the Development Case — the departure it names, with its reason;
else (no)
  :PRESERVE: Development Case — no changes requested;
endif

:Re-evaluate the six OPTIONAL triggers against the artifacts now baselined;
:record_optional_artifact_triggers — the full list, it replaces the prior one;
:Re-record record_dc_classification — business-process-led, real-time-system;
:Re-record record_version_policy — .NET 10, PostgreSQL 18, current Chrome and Edge;

:Check docs/CONTRIBUTING.md against the architecture —
a convention the Software Architecture Document fixes and the guide does not carry;
if (any such convention?) then (yes)
  :Update the guide's code and test conventions;
else (no)
  :leave the guide unchanged;
endif

:Downstream roles read the Development Case before their own stage;
stop
@enduml
```

**Process support during the iteration.** Questions of how a guideline applies, a template that proves ambiguous, and tool misbehaviour are Process Engineer work within the iteration in which they arise; a blocking process question is escalated in the same turn it is raised, never carried to the next iteration. A role that cannot apply a tailoring decision reports it with the artifact and the section it tried to follow; the answer is a change to this document or to the guide it references, recorded in the iteration it arrives in.

**Elaboration process obligations (this phase, not permanent).**

- **Analysis & Design is Critical here.** A component boundary, interface contract or design guideline is fixed in the Software Architecture Document or the Design Model before the Implementer codes against it; a design decision left implicit is a finding at the LCA review.
- **The architecture baseline is verified by evidence, not by assertion.** Each architectural risk the Software Architecture Document records as a retirement mode is closed by the Implementer's mechanism built in `src/` and the Tester's execution against the CON-017 stand-ins, or by recorded reasoning where the mode is analysis-only. A number in the Software Architecture Document is not a measurement until a test run produces it.
- **The human validation round (R003) is not team work to plan.** Validation of the real Keycloak and AD is Infrastructure's with HR; it arrives as queue time, and if it delays a milestone the remedy is another iteration — never a scope cut, never a stand-in promoted to the real system.
- **R011's avoid stage runs first.** The Integrator's Architecture Build re-establishes a successful run of the project build at the then-head of `main` before any component build or architecture build rests on it; the Risk List's R011 row carries the observation and the plan cites it.
- **Every component the architecture names carries an analysis-class and design-class trace**; a component with no design class is a boundary carrier only, and the Design Model says so.

### Process assessment and improvement actions

The assessment runs at every iteration close on four sources: the Iteration Assessment, the findings ledgers, the Change Request ledger and the Risk List. Its output is a decision per process area — keep, correct or drop — each with the evidence that decided it. A change is made here only where evidence names a defect of the process; a process that showed no defect is confirmed as it stands, not rewritten.

| Process area | What the evidence showed | Decision |
|---|---|---|
| Entry criteria for an iteration | Every role's entry checkpoint ran; the open findings each had an owner and a stage, and no role worked around a missing upstream | Keep — the four conditions stand |
| Exit criteria and checkpoints inside the iteration | The gate-readiness checkpoint ran; the unmet criteria of the close share one cause — the merge — and none is a scope or design gap | Keep — the checkpoint stands; the remedy for the unmet criteria is the next iteration of the phase, never a waiver |
| Guideline coverage — design and integration | Three branches rewrote one composition root and the SCM refused all three (Issue #15, R014) while the architecture already named the module pattern | Correct — one component, one module file; the convention is cited from the Software Architecture Document and carried into `docs/CONTRIBUTING.md` |
| Guideline coverage — test evidence | A run without the store reported green (Issue #18) and three store invariants were asserted as SQL text (Issues #17, #19) | Correct — the precondition rule (fails or is reported skipped, never a silent return); a constraint is evidenced by the store refusing the write |
| Review procedure | Four self-audit records of pull requests read without a terminal decision (Issues #9, #14, #21, #22) | Correct — a terminal decision in the same turn its diff is read |
| Branch naming | Issue #20 — a branch name matched no published pattern | Correct — the author measures the name against `docs/BRANCHING_STRATEGY.md` before the handoff; the pattern set stays the Configuration Manager's |
| Artifact re-read cost | The live surface reached 1,073,258 characters and the iteration recorded 56,800,968 tokens for one of six objectives closed (variance K; R007) | Correct — the re-read limit extended to the review lens: cite an owner's value by id, never restate it |
| Disciplines and intensity | No discipline failed to act at the intensity the matrix gives it; no stage was skipped | Keep — canonical matrix confirmed, Elaboration figures restated in § Disciplines and Intensity, no deviation requested |
| Optional artifact triggers | Six evaluated against the artifacts now baselined; none met its trigger condition | Keep — all six NOT TRIGGERED, re-recorded every iteration through the trigger record |
| Classification (`business-process-led`, `real-time-system`) | Neither classification changed between Inception and the Elaboration baseline: no business process to assess, no hard deadline or reactive behaviour | Keep — `false` / `false`, re-recorded every iteration |
| Version policy | The architecture baselined inside the declared pin; no library was added outside it | Keep — `.NET 10`, `PostgreSQL 18` major pinned, current Chrome and Edge, re-recorded every iteration |
| Guidelines and tool references | Every convention the Software Architecture Document and the Design Model fix is cited from `docs/CONTRIBUTING.md`; the guide is referenced, never duplicated here | Correct — the Composition root conventions the guide did not yet carry are added to the guide |
| Process support | No blocking process question and no ambiguous template was raised in the iteration | Keep — the support path stands unused |
| Roles and artifacts | No role was added, merged or reassigned; no artifact outside the CORE + OPTIONAL universe was produced; no declared scope was cut or deferred to close a criterion | Keep — ownership, the 16 CORE artifacts and the declared scope are unchanged |

**What the assessment does not change, and why.** A criterion that failed is not a licence for ceremony: the remedy is a checkpoint and a rule, not a new artifact, a new role or a higher intensity. No intensity deviates from the canonical matrix; no CORE artifact is dropped or added; no OPTIONAL trigger is promoted; no declared scope is cut, deferred or added. The risk this assessment watches is the one the Risk List's R007 row owns, and its remedy is convergence on the unmet criteria in the next iteration rather than a wider surface.

**What the next iteration's evidence would change the process for.** A checkpoint that does not hold is re-stated as a rule in this document; a rule that a role cannot keep is reported to the Process Engineer in the iteration it occurs, and it is corrected here or in the guide the rule references.

### Elaboration E-1 process findings, and the rules they set for E-2

Source of the findings: the Iteration Assessment, the findings ledgers, the Change Request ledger and the Risk List. Each finding of the process is paired with the rule now in force, so the next iteration runs against the corrected process rather than the same one again.

| What the iteration showed | Root cause in the process | Rule in force from Elaboration E-2 |
|---|---|---|
| Criteria that require an executed result were carried out of the iteration with their wording intact (Iteration Assessment — EC-30, EC-31, EC-33) | The iteration had no checkpoint between its plan and its milestone review: what the Test stage would run against, and whether a design attribute had reached its class, was left to each stage's judgment | The Elaboration gate-readiness checkpoint (diagram below): the substrate the executed results need is provisioned before the Test stage runs, and a design column and the class it serves change in one handoff |
| A stand-in that replaced the adapter in process, a migration read as text, a page script asserted by substring (Issues #5, #6, #7, #8; Risk List rows R001, R008) | CON-017 was read as a rule about intent — "build and test against the stand-ins" — and not about mechanism | A stand-in is a **service the real adapter binds to over its own protocol**, never an in-process object that replaces it. An invariant is evidenced by its constraint firing in the store; a script by being executed. A criterion is met only by the evidence its own text names — a green build, a text match and a mock are none of them executed evidence |
| A physical-schema column landed in the table and in no design class (Risk List row R013) | The Database Designer's and the Designer's handoffs were treated as independent deliveries | A schema column, constraint or trigger and the design class and interface contract it serves are **one handoff**: the physical-schema block and the design-class block move together, or the column is not yet in the table |
| A branch carried a store contract the design inventory does not name and a write path with no consumer (Implementation Model#F1, #F4, #F5) | Nothing named the design inventory as the admission test for a branch | **The design inventory is the admission test**: a class the Design Model inventory does not name is a design change — raise the Design Model amendment in the same change, or do not add the class. No element without a consumer in the same increment: dead code is a review finding |
| One iteration's spend rose above the closed-phase base on a live surface that had more than doubled (Risk List row R007; Iteration Assessment — Elaboration I-1) | No limit on what a stage reads and no discipline on when an artifact is written | A role reads its upstream artifact and the sections the iteration touches, not the whole live surface, and cites an owner's element id rather than re-reading the owner's document. **An artifact is not upserted without a finding, a change request or a suspect trace that demands it** — `PRESERVED:` is the normal outcome of an iteration, not an omission |

### Elaboration E-2 process findings, and the rules in force from the next iteration

Source: the Iteration Assessment, the findings ledgers, the Change Request ledger, the Risk List and the self-audit records. Four rules come out of this iteration; each sits inside a stage the process already runs, and none adds a role, an artifact or an intensity.

| What the iteration showed | Root cause in the process | Rule in force from the next iteration |
|---|---|---|
| Three approved mechanism branches rewrote one composition root independently and the SCM refused all three with merge conflicts — Issue #15; R014 materialised; EC-30, EC-31, EC-41 and EC-42 unmet | The process fixed *when* a component boundary is agreed (before the Implementer codes) and said nothing about the one file every component claims. Nothing made the composition root a per-component handoff the way a design class and its schema are one handoff | **One component, one module file.** A component registers itself in `src/Portal.Web/Composition/<Component>Module.cs` with `Add<Component>Module(IServiceCollection, IConfiguration)`; `Program.cs` calls the module extensions and nothing else; configuration sections are keyed per component (`Portal:Ldap`, `Portal:Store`, `Portal:Identity`) and merged, never replaced. A branch that needs another component's module rebases on the branch that landed it — it never rewrites the shared file. Convention and its source: `docs/CONTRIBUTING.md` § Code and test conventions, Software Architecture Document § Implementation View — Composition root |
| A run without the store reported green while asserting nothing (Issue #18); the guard trigger, the CHECKs, the foreign keys and the audit privilege half asserted as SQL text and never fired (Issues #17, #19) | The E-1 evidence rule said what counts as evidence and said nothing about what an assertion does when its precondition is absent. A silent `return` is indistinguishable from an executed assertion in a green build | **An assertion whose precondition is absent fails the run or is reported by the runner as skipped** — never a silent return. A constraint is evidenced by the store refusing the write; a string match on the migration is not evidence that the constraint fires. A store precondition is provisioned by the build (CON-015), never by the workstation |
| Four self-audit records of pull requests read and left without a terminal decision (Issues #9, #14, #21, #22) | The review rule named what a review checks and not that a verdict is emitted. A diff read without a verdict is read as "nothing to dispose of" by everything downstream | **Every pull request a reviewer reads in scope receives its terminal decision — approve or request changes — in the same turn its diff is read.** A verdict that is not emitted does not exist; a deferred verdict is recorded as a request for changes, never as silence |
| Issue #20: a branch name matched no published pattern (`feature/E2-uc009-…` — an Elaboration prefix carrying a use-case segment) | The published branching strategy names the risk a branch retires on Elaboration and the use case on Construction; no pattern covered Elaboration work driven by a use case, and the Process Engineer does not author the branching strategy | **A branch name is measured against `docs/BRANCHING_STRATEGY.md` by its author before the handoff.** Whether a published pattern is added is the Configuration Manager's decision in its own document; this Development Case cites that document and states no pattern of its own |
| 56,800,968 tokens and a live surface of 1,073,258 characters over 13 artifacts for one of six objectives closed (Iteration Assessment — variance K; Risk List row R007) | The E-1 re-read rule was addressed to the working stages. The milestone review reads every artifact its Work Order names, and a lens that restates a value it read is reading a second time for a fact an owner already holds | A lens reads the artifacts its Work Order names and the sections the finding it records cites; a value another artifact owns is cited by its element id, never restated. The re-read limit is a rule on the working stages and the review alike |

```plantuml
@startuml
title Portal — the rules Elaboration iteration 3 applies before a branch, an assertion or a review is called done

start

:Implementer opens or reworks a branch;

if (does the change need a file more than one component claims?) then (yes)
  :add the component's own module in src/Portal.Web/Composition/
   and one call line in Program.cs;
  :one branch owns the composition change -
   the next rebases on it, never rewrites it;
else (no)
  :the change stays inside its component's area;
endif

:Tester writes or runs an assertion against a stand-in, a store or a script;

if (is the assertion's precondition absent?) then (yes)
  :the run fails, or the runner reports it skipped -
   never a silent return that reads as green;
else (no)
  :the assertion runs and its result names the constraint that fired;
endif

:Code Reviewer and Reviewer dispose every pull request read in scope -
approve or request changes, in the turn its diff is read;

stop

legend right
  Source of each rule: the Elaboration E-2 process findings.
  No new role, no new artifact and no intensity change follows from
  any of the three rules - each sits inside a stage the process
  already runs.
endlegend
@enduml
```

### Process findings of Elaboration E-1, and the rules they set

Source of the findings: the Iteration Assessment, the findings ledgers, the Change Request ledger and the Risk List. Each finding of the process is paired with the rule it set, so the next iteration runs against the corrected process rather than the same one again.

| What the iteration showed | Root cause in the process | Rule in force |
|---|---|---|
| Criteria that require an executed result were carried out of the iteration with their wording intact (Iteration Assessment — EC-30, EC-31, EC-33) | The iteration had no checkpoint between its plan and its milestone review: what the Test stage would run against, and whether a design attribute had reached its class, was left to each stage's judgment | The Elaboration gate-readiness checkpoint (diagram below): the substrate the executed results need is provisioned before the Test stage runs, and a design column and the class it serves change in one handoff |
| A stand-in that replaced the adapter in process, a migration read as text, a page script asserted by substring (Issues #5, #6, #7, #8; Risk List rows R001, R008) | CON-017 was read as a rule about intent — "build and test against the stand-ins" — and not about mechanism | A stand-in is a **service the real adapter binds to over its own protocol**, never an in-process object that replaces it. An invariant is evidenced by its constraint firing in the store; a script by being executed. A criterion is met only by the evidence its own text names — a green build, a text match and a mock are none of them executed evidence |
| A physical-schema column landed in the table and in no design class (Risk List row R013) | The Database Designer's and the Designer's handoffs were treated as independent deliveries | A schema column, constraint or trigger and the design class and interface contract it serves are **one handoff**: the physical-schema block and the design-class block move together, or the column is not yet in the table |
| A branch carried a store contract the design inventory does not name and a write path with no consumer (Implementation Model#F1, #F4, #F5) | Nothing named the design inventory as the admission test for a branch | **The design inventory is the admission test**: a class the Design Model inventory does not name is a design change — raise the Design Model amendment in the same change, or do not add the class. No element without a consumer in the same increment: dead code is a review finding |
| One iteration's spend rose above the closed-phase base on a live surface that had more than doubled (Risk List row R007; Iteration Assessment — Elaboration I-1) | No limit on what a stage reads and no discipline on when an artifact is written | A role reads its upstream artifact and the sections the iteration touches, not the whole live surface, and cites an owner's element id rather than re-reading the owner's document. **An artifact is not upserted without a finding, a change request or a suspect trace that demands it** — `PRESERVED:` is the normal outcome of an iteration, not an omission |

**The Elaboration gate-readiness checkpoint — where it sits and who owns each step.** It sits inside the iteration, after the plan and before the milestone review; no new role, artifact or discipline is added, and each step is one the stages of this phase already own.

```plantuml
@startuml
title Portal — the checkpoints an Elaboration iteration passes before its milestone gate is asked

start

:Process Engineer — iteration entry checkpoint
the Development Case checkpoint and the conditions of this section;

if (substrate provisioned before the Test stage?) then (yes)
  :Test stage runs against it — an ephemeral PostgreSQL 18 carrying
  the baseline migration, a directory the gateway binds to over TCP,
  the runtime the page script needs;
else (no)
  :the criterion that needs an executed result cannot be met
  in this pass — recorded as a variance, never asserted;
endif

:Designer, Database Designer, UI Designer — Design Model handoff
a schema column, constraint or trigger and the design class and
interface contract it serves change in the same handoff;

:Implementer — mechanism delivery;

if (named in the Design Model inventory and consumed in this increment?) then (yes)
  :branch handed off ready-for-review;
else (no)
  :Design Model amendment in the same change —
  a parallel contract or a dead element is a review finding;
endif

:Code Reviewer — review;
:Tester — execution;

if (every criterion that requires executed evidence has an executed result?) then (yes)
  :milestone review — Reviewer, Business Reviewer,
  Management Reviewer, Review Coordinator;
  :stakeholder gate — asked once, by the Management Reviewer;
else (no)
  :criterion recorded not met with its variance;
  :the phase takes another iteration — declared scope is never cut;
endif

stop

legend right
  The CI workflow (.github/workflows/) is the Integrator's;
  this diagram names its owner, never its state.
  No intensity deviates from the canonical matrix.
endlegend
@enduml
```

### Process findings of Elaboration E-2, and the rules they set

Source: the Iteration Assessment, the findings ledgers, the Change Request ledger, the Risk List and the self-audit records. Each rule below sits inside a stage the process already runs; none adds a role, an artifact or an intensity.

| What the iteration showed | Root cause in the process | Rule in force |
|---|---|---|
| Three approved mechanism branches rewrote one composition root independently and the SCM refused all three with merge conflicts — Issue #15; R014 materialised; EC-30, EC-31, EC-41 and EC-42 unmet | The process fixed *when* a component boundary is agreed — before the Implementer codes — and said nothing about the one file every component claims. Nothing made the composition root a per-component handoff the way a design class and its schema are one handoff | **One component, one module file.** A component registers itself in `src/Portal.Web/Composition/<Component>Module.cs` with `Add<Component>Module(IServiceCollection, IConfiguration)`; `Program.cs` calls the module extensions and nothing else; configuration sections are keyed per component (`Portal:Ldap`, `Portal:Store`, `Portal:Identity`) and merged, never replaced. A branch that needs another component's module rebases on the branch that landed it — it never rewrites the shared file. Source: Software Architecture Document, § Implementation View — Composition root |
| A run without the store reported green while asserting nothing (Issue #18); the guard trigger, the CHECKs, the foreign keys and the audit privilege half asserted as SQL text and never fired (Issues #17, #19) | The E-1 evidence rule said what counts as evidence and said nothing about what an assertion does when its precondition is absent. A silent `return` is indistinguishable from an executed assertion in a green build | **An assertion whose precondition is absent fails the run or is reported by the runner as skipped** — never a silent return. A constraint is evidenced by the store refusing the write; a string match on the migration is not evidence that the constraint fires. A store precondition is provisioned by the build (CON-015), never by the workstation |
| Four self-audit records of pull requests read and left without a terminal decision (Issues #9, #14, #21, #22) | The review rule named what a review checks and not that a verdict is emitted. A diff read without a verdict is read as "nothing to dispose of" by everything downstream | **Every pull request a reviewer reads in scope receives its terminal decision — approve or request changes — in the same turn its diff is read.** A verdict that is not emitted does not exist; a deferred verdict is recorded as a request for changes, never as silence |
| Issue #20: a branch name matched no published pattern — an Elaboration prefix carrying a use-case segment | The published branching strategy names the risk a branch retires on Elaboration and the use case on Construction; no pattern covered Elaboration work driven by a use case, and this document does not author the branching strategy | **A branch name is measured against `docs/BRANCHING_STRATEGY.md` by its author before the handoff.** Whether a published pattern is added is the Configuration Manager's decision in that document |
| One iteration recorded 56,800,968 tokens and a live surface of 1,073,258 characters over 13 artifacts while closing one of its six objectives (Iteration Assessment, variance K; Risk List row R007) | The E-1 re-read rule was addressed to the working stages. The milestone review reads every artifact its Work Order names, and a lens that restates a value it read is reading a second time for a fact an owner already holds | A lens reads the artifacts its Work Order names and the sections the finding it records cites, and cites a value another artifact owns by its element id rather than restating it. The re-read limit binds the working stages and the review alike |

```plantuml
@startuml
title Portal — the rules Elaboration iteration 3 applies before a branch, an assertion or a review is called done

start

:Implementer opens or reworks a branch;

if (does the change need a file more than one component claims?) then (yes)
  :add the component's own module in src/Portal.Web/Composition/
   and one call line in Program.cs;
  :one branch owns the composition change -
   the next rebases on it, never rewrites it;
else (no)
  :the change stays inside its component's area;
endif

:Tester writes or runs an assertion against a stand-in, a store or a script;

if (is the assertion's precondition absent?) then (yes)
  :the run fails, or the runner reports it skipped -
   never a silent return that reads as green;
else (no)
  :the assertion runs and its result names the constraint that fired;
endif

:Code Reviewer and Reviewer dispose every pull request read in scope -
approve or request changes, in the turn its diff is read;

stop

legend right
  Source of each rule: the Elaboration E-2 process findings.
  No new role, no new artifact and no intensity change follows from
  any of the three rules - each sits inside a stage the process
  already runs.
endlegend
@enduml
```

