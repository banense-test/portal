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
- **A component's boundary and its registration are one handoff.** A component registers itself through its own module file under `src/Portal.Web/Composition/`, so the composition root is never a file two components rewrite. The convention text is the Software Architecture Document § Implementation View — Composition root, cited from `docs/CONTRIBUTING.md` § Code and test conventions; the rule and the evidence that set it are in § Process findings of Elaboration E-2.
- **Test Cases**: each traces to the UC it verifies (`Tests`) and covers its alternative flows; AC-005's 5-minute retry and duplicate rejection is a mandatory test case. A test case whose evidence is a human measurement on the corporate network (NFR-001, NFR-002, NFR-007, AC-001..AC-005) names the human round as its evidence source rather than claiming it from CI. A test case's evidence is the constraint firing, the adapter binding over its protocol or the script executing — never a match on source text; an assertion whose precondition is absent fails the run or is reported skipped, and never returns silently.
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
- **ChangeControlManager** owns the Change Request ledger and is the only role that assigns priority; a `[DERIVED]` element carries its marker until the stakeholder confirms it — no CCB approval retires the marker. The ledger carries every change request the SCM issue tracker holds, and its Decisions and Status section is the record every role reads for the owner role and the change an approved request requires.
- **SoftwareArchitect** anchors the recorded version policy (.NET 10, PostgreSQL 18) in the Software Architecture Document and resolves against the registry the libraries the mechanisms need inside that pin; the Process Engineer records the policy, the Software Architect resolves it. A library the policy does not pin is the Software Architect's to resolve inside the pinned major, never a licence to move the major (R009).
- **DatabaseDesigner** states the column-level physical design inside the Design Model — this project has no separate Data Model artifact (§ Optional Artifact Triggers); the Designer's and the Database Designer's blocks of the Design Model are co-owned and each edits only its own section.
- **UserInterfaceDesigner** owns the boundary classes, the navigation map and the UI patterns in the Design Model; the screen-level storyboards stay in the Use-Case Model.
- **CodeReviewer** reviews the mechanisms the Implementer builds in this phase and records findings against the Review Record; a finding owned by another role is that role's to correct in its next turn, the lens's to close. Every pull request it reads in scope receives its terminal decision in the turn its diff is read, and so does every pull request the Reviewer reads.
- **Implementer** owns each component's module file under `src/Portal.Web/Composition/`; the composition root is a per-component handoff, so no branch rewrites another component's module (§ Process findings of Elaboration E-2).
- **ConfigurationManager** owns `docs/BRANCHING_STRATEGY.md`, including its set of published branch-name patterns; a role measures its branch name against that document and this Development Case publishes no pattern of its own.
- **Integrator** owns the CI workflow by path (`.github/workflows/`) and the build environment; a precondition the build provisions (an ephemeral PostgreSQL 18, a stand-in directory, the page-script runtime) is the Integrator's, and no evidence rests on a workstation.

**Who reads the Development Case.** Every role reads this document before its stage — the classification, the optional triggers, the process rules and the tool references are the process it runs. A role that finds the process silent on its stage emits the question in its turn rather than inventing a rule; a role that finds a rule it cannot keep reports it to the Process Engineer in the iteration it occurs.
## Guidelines and Procedures
**Exit criteria for an iteration (the milestone review's to judge, not the role's).** An iteration ends when its exit criteria pass, the Integrator merges the iteration-close pull request, the Project Manager writes the Iteration Assessment and the milestone review of the phase runs. No role declares an iteration, phase or milestone complete in its own output — the Management Reviewer asks the stakeholder, and the stakeholder's answer is the gate (R004, R012). A phase that does not close takes another iteration; declared scope is never cut or deferred to close it (CON-016).

Three conditions hold on any exit criterion that requires executed evidence, and Elaboration E-2 is the evidence that set them:

- **A criterion is met only by the evidence its own text names.** A green build, a match on source text, an in-process stand-in and a design decision in an artifact are none of them an executed result. Where a criterion names an executed result, only a run's own verdict satisfies it.
- **A criterion that carries forward keeps its wording.** An unmet criterion is carried into the next iteration of the phase as written — never reworded to what the iteration achieved, never waived, never converted into a variance note that reads as a pass.
- **No criterion is recorded met while a process rule it depends on is unexecuted.** Where an iteration showed that a rule the process set did not hold (variance K of Elaboration E-2), the rule is corrected in this document in the iteration that showed it, before the next iteration runs against the same process.
