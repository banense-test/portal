## Document Control
- Phase: Construction
- Status: Draft — Construction iteration 2
- Milestone Target: Initial Operational Capability (IOC)

## Tailoring Overview
Portal is an internal web portal for Cuba Corp: clocking (FR-001, FR-010, FR-011), internal news (FR-002 to FR-006), corporate directory (FR-007, FR-008) and the monthly CSV export (FR-009). This document holds only the project's deltas from the IARI Development Case baseline; the baseline holds the roster, the CORE catalog, the canonical intensity matrix and the ownership map, and is not restated here.

**Organization assessment.** The development organization is the engine's 26-role roster, one agent per role, every role invoked once per stage of the iteration sequence. No human developer is on the team: the technical roles build and test against the stand-ins named in CON-017, and the real Keycloak and AD are validated by Infrastructure and HR, not by the team. There is no budget cap on token spend (CON-016) — iteration spend is measured and forecast, never used to cut scope. Process maturity: the baseline's discipline ordering, exit criteria and milestone reviews hold unchanged; no discipline is added, no milestone criterion is added.

**What Inception showed, and what it moved in this process.** Three Inception iterations closed for one phase. The first LCO gate confirmed the scope and withheld the sanction with two Major findings open; the second did the same with one Major open; the third was granted. Measured Inception actual: 21,539,828 tokens, agent time 1.2 h, stakeholder queue 60 min — the same phase cost more than twice in agent time than the two iterations the plan first carried, and every added iteration re-read the whole live artifact surface (R007). Two consequences are now process for this project:

- **A finding is closed before the next gate is asked, not answered in prose.** The refusal ordered the correction iteration, and the correction iteration's exit criteria were written from the finding ledger — that is what the Iteration Plan's evaluation criteria carry.
- **One fact, one place is a review criterion here.** Two of the Inception findings were the same defect class: an artifact restating a build observation its owner in the Risk List had superseded. No artifact of this project restates another artifact's observed state; it cites the owner.

**What Elaboration showed, and what it moved in this process.** Elaboration ran four iterations and its milestone records, in the Iteration Assessment, the criteria each iteration carried out unmet. It opened with the architecture baseline designed and unproved on the head of `main`: three approved mechanism branches rewrote one composition root and the SCM refused all three (Issue #15, R014); a run without the store reported green while asserting nothing (Issue #18); three store invariants were asserted as SQL text (Issues #17, #19). E-2 recorded 56,800,968 tokens over a live surface of 1,073,258 characters. E-3 composed the three mechanisms over one composition root on a candidate ref whose CI run was green, and the merge was refused on one Major finding — the clocking POST mapped inline in `Program.cs`, the shared-file rewrite the composition-root rule forbids (Implementation Model#F7, Issue #26). E-4 recorded 47,039,754 tokens over a live surface of 1,116,417 characters, and twelve designed boundaries carried no executed assertion at the composed candidate ref (Issue #28) while the Test Summary restated counts its owner had superseded.

Rules came out of those iterations, each a departure this document declares in § Guidelines and Procedures — Process findings of Elaboration E-2 and Process findings of Elaboration E-3: a component registers itself and maps its own routes through one module file; an assertion whose precondition is absent fails or is reported skipped; a case counts as designed only when the assertion that decides its verdict exists; a reviewer disposes every pull request it reads in the turn its diff is read; a branch name is measured against the published patterns before the handoff; a summary cites its owner rather than restating counts; and where one blocker holds a milestone, its correction is the next iteration's first work item. The remedy for an unmet exit criterion is another iteration of the phase — never a scope cut (CON-016), never a new role.

**What Construction inherits.** Whatever the previous phase recorded unmet enters this phase with its wording intact; nothing in this phase rewords it to what an iteration achieved. The criteria this phase's own exit names are the deliverable: the component implementations on the merged line with the assertion that decides each one's verdict, the test execution on the head of `main` and the Test Evaluation Summary over it. Implementation and Test are Critical here, and the process puts the one blocker ahead of everything that is not a blocker (R007).

**What this project changes.** Three thin plug-ins, one structural classification, the process rules recorded in § Guidelines and Procedures (Process findings of Elaboration E-1, E-2 and E-3), and project references. No structural plug-in alters the process shape beyond the classification recorded in § Disciplines and Intensity.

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
title Portal — the Construction process as this project runs it, and where it departs from the baseline

start

:Process Engineer — Development Case, contribution guide
Environment — Low;

:Requirements — Medium
System Analyst — Use-Case Refinement
Requirements Specifier — Requirements Update;

:Analysis and Design — High
Designer — Design Model
Database Designer — physical schema, a section of the Design Model
User Interface Designer — boundary classes, navigation map
Software Architect — Architecture Refinement;
note right
  Capsule Designer takes no turn — real-time-system = false
  Data Model skipped — four record families, no migration (CON-018)
  User-Interface Prototype skipped — CON-019 design is mandatory
  Architectural Proof-of-Concept skipped — its condition names Elaboration
  Deployment Model skipped — one host, one instance, one environment
end note

:Implementation — Critical
Implementer — Component Implementation, one component per module file
Code Reviewer — Code Review, a terminal decision per pull request read
Integrator — Iteration Build
Software Architect — Iteration Baseline Review, gate on the iteration-close PR;

:Project Management — High
Project Manager — Construction Iteration Planning;

:Test — Critical
Test Designer — Test Cases and Automated Coverage
Tester — Test Execution
Test Analyst — Test Results Analysis
Test Manager — Test Evaluation Summary;
note right
  A case counts as designed only when the assertion
  that decides its verdict exists
  Test Plan skipped — no formal delivery, audit or
  contractual test reporting
end note

:Deployment — Medium
Technical Writer — User Documentation;

:Configuration and Change Management — High
Configuration Manager — Configuration Status
Change Control Manager — Change Request Management;
note right
  Business Modeling — Low: no stage runs here —
  business-process-led = false, so the Business Process
  Analyst takes no turn and no Business Model Validation runs
end note

:IOC milestone review — Reviewer, Management Reviewer, Review Coordinator;

stop
@enduml
```

## Disciplines and Intensity
Discipline intensity per phase is the canonical matrix, unchanged. This project states no deviation from it and none is granted; the matrix is confirmed at the intensity of the phase in progress — **Construction: Requirements Medium, Analysis & Design High, Implementation Critical, Test Critical, Deployment Medium, Configuration & Change Management High, Project Management High, Environment Low** — and no other figure is assigned here.

- **Inactive: Business Modeling** — `business-process-led = false` (§ Tailoring Overview). The Business Process Analyst takes no turn in any phase; the baseline's Business Modeling stage at the intensity the matrix gives this phase does not run. The Glossary optional artifact, whose trigger is specialist vocabulary, is not fired.
- **Inactive: Discovery** — not declared here; this project is not built on an existing system, and the SoftwareArchaeologist does not work here.
- **Active: Requirements, Analysis & Design, Implementation, Test, Deployment, Configuration & Change Management, Project Management, Environment** — the eight always-active disciplines, each at the canonical matrix intensity for the phase in progress.
- **Trigger-conditional role: the Capsule Designer takes no turn** — `real-time-system = false`. The role-activation and OPTIONAL-trigger picture is drawn once, in the diagram of § Optional Artifact Triggers.

**Construction is Implementation's and Test's phase (Critical).** The increment is delivered by the Implementer's component implementation and decided by the Tester's execution, so the intensity the matrix gives those two disciplines applies where the process can carry it: a component is not delivered without the assertion that decides its verdict, and a boundary with no such assertion is a gap against the case it belongs to rather than a coverage claim. The Design Model inventory is the admission test for every branch of this phase, and every criterion the Elaboration milestone left unmet is carried with its wording intact.

**Environment is Low here.** The Development Case changes in this phase only what a finding, an approved change request or a suspect trace names, and `PRESERVED` is its normal outcome for an iteration. What still runs every iteration is the preparation the process names: Document Control dated to the phase and iteration, the classification, the six OPTIONAL triggers and the version policy re-recorded, and `docs/CONTRIBUTING.md` checked against the conventions the architecture and the design now fix.

**No intensity deviation is requested.** The Inception actuals (21,539,828 tokens over three iterations for one phase) are evidence about the cost of re-reading the artifact surface (R007), not about a discipline needing more or less ceremony: the phases' review criteria, milestone reviews and exit criteria are those of the baseline and are applied as written.

## Artifacts and Templates
All 16 CORE artifacts are produced, each with the baseline's primary owner. No CORE artifact is omitted, no ownership is reassigned, and no artifact outside the CORE + OPTIONAL universe is produced.

Project-specific templates and forms — each is a departure the discipline experts set at the Elaboration baseline, not a restatement of the baseline's artifact catalog:

- **Employee data is AD-owned** (CON-006, CON-007). Where the Design Model or the Supplementary Specification describes the directory, the six non-category fields are read-only projections of AD and the portal's own person record is the two-column link `AD user id → category`. No local employee entity, no synchronisation, no reconciliation is modelled. The Design Model carries this as a value object that is never persisted, not as a record family.
- **The store is four record families** — clocking, news item, worker-category link, audit. The column-level physical design (table names, column types, index, constraint, trigger, privilege) is the Database Designer's, stated inside the Design Model; the Design Model is where the persistence model lives because the Data Model optional artifact is not triggered. Record families, invariants and derived values are stated once there and referenced by id elsewhere.
- **The CSV export contract** (FR-009, CON-009) is stated once, in the Supplementary Specification; the Design Model's export row repeats none of it — it cites FR-009.
- **The UI visual layer** (CON-019): `docs/inputs/employee-portal-design.html` is the mandatory authoritative design. UI artifacts, the boundary-class patterns and the navigation map reference it rather than re-deriving a visual language; no screen may exist that the declared exclusions forbid (archive, delete, audit view, permission screen, category administration, employee edit, self-service correction).
- **The UI and the application meet at an interface.** A boundary class calls a component interface of the Software Architecture Document's Logical view and never a design class, and none reaches the Audit Trail, AD Directory Gateway or Portal Store directly. A UI section that describes a screen without naming the interface operation it calls is incomplete.
- **A component's boundary, its registration and its routes are one handoff.** A component registers itself and maps its own endpoints through its own module file under `src/Portal.Web/Composition/`, so the composition root is never a file two components rewrite: `Program.cs` adds one call line per module and reads no request, maps no route and imports no other area's namespace. The convention text is the Software Architecture Document § Implementation View — Composition root, cited from `docs/CONTRIBUTING.md` § Code and test conventions; the rules and the evidence that set them are in § Process findings of Elaboration E-2 and E-3.
- **Test Cases**: each traces to the UC it verifies (`Tests`) and covers its alternative flows; AC-005's 5-minute retry and duplicate rejection is a mandatory test case. A test case counts as designed only when the assertion that decides its verdict exists — a case whose boundary carries no executed assertion is recorded as a gap against the case it belongs to, and no coverage claim counts it. A test case whose evidence is a human measurement on the corporate network (NFR-001, NFR-002, NFR-007, AC-001..AC-005) names the human round as its evidence source rather than claiming it from CI. A test case's evidence is the constraint firing, the adapter binding over its protocol or the script executing — never a match on source text; an assertion whose precondition is absent fails the run or is reported skipped, and never returns silently.
- **One fact, one place.** An artifact states the observed state it owns — the Risk List owns the build observation on its R011 row, the Test Case artifact owns every per-case verdict, the Test Evaluation Summary owns the mission verdict and the executed evidence state — and every other artifact cites it by id. No artifact restates a value another artifact owns: a summary carries the pointer, never the tally. No diagram title carries an iteration stamp: Document Control alone carries the dating.
- **Traceability** is written once, in the row of the more concrete element's author (§6.2 of the baseline); an owner's table never copies an edge into `Traces To` except `DependsOn`. This document carries none.
## Optional Artifact Triggers
All six OPTIONAL artifacts are evaluated against the artifacts now baselined — the Software Architecture Document, its twelve components, the four record families and the Design Model's physical schema. None fires. The evaluation is re-run every iteration and recorded with the optional-artifact trigger record; the roles that read it are the optional-generator roles.

**Glossary — NOT TRIGGERED.** No specialist vocabulary requiring stakeholder-validated definitions is declared. The closed value lists (CON-005 four worker categories, CON-021 four news categories) are constraints in the Supplementary Specification, not a glossary.

**Architectural Proof-of-Concept — NOT TRIGGERED.** The condition names the Elaboration phase, and Elaboration is closed; on the register the retirement-mode question is settled as well — no risk's retirement mode in the Risk List is a candidate comparison. Each architectural risk has one decided mechanism, retired either by the real mechanism built in `src/` (R001, R006, R008 — *single-mechanism*) or by reasoning against the declared constraints (R003, R009 — *analysis-only*). No two mechanisms compete anywhere in this architecture, so there is no candidate set for a proof-of-concept artifact to carry. Should a later iteration introduce a competing set of mechanisms, the trigger re-evaluates against the Risk List as it then reads.

**Data Model — NOT TRIGGERED.** No data migration is in scope (CON-018: the portal starts empty), and the entity count is four record families — not above ten: clocking, news item, worker-category link, audit. The column-level physical design is the Database Designer's and it is stated inside the Design Model (four tables TBL-001..TBL-004, constraints, indexes, triggers, privileges), which is where the persistence model lives when this trigger does not fire.

**Deployment Model — NOT TRIGGERED.** The condition names the Elaboration phase, and Elaboration is closed; the topology half does not hold either — one internal Windows Server estate operated by Infrastructure (CON-010, CON-013) carrying the one ASP.NET Core application and one PostgreSQL instance, with no cluster, no second environment that this project deploys to (CI never deploys — CON-015) and no node outside the corporate network (CON-014, NFR-007). Deployment is a section of the Software Architecture Document; the Deployment Manager's topology output is that section.

**User-Interface Prototype — NOT TRIGGERED.** The visual layer is fixed and mandatory — `docs/inputs/employee-portal-design.html` (CON-019) — and NFR-008, NFR-009 settle contrast, focus, target size, keyboard operability and language. The Design Model's boundary classes and navigation map are drawn against that design; a prototype would elicit nothing the stakeholder has not already fixed.

**Test Plan — NOT TRIGGERED.** No formal delivery, regulatory audit or contractual test reporting is declared. NFR-003 states no external compliance regime applies and no retention period is mandated, and it explicitly excludes an in-portal audit view. The Iteration Plan defines per-iteration testing scope; the Test Evaluation Summary carries the mission and the executed results.

```plantuml
@startuml
title Portal — optional artifact triggers and discipline activation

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
note right of POC : its condition names Elaboration, now closed —\nand no risk is retired by a candidate comparison
note right of DM : four record families; no migration (CON-018);\nphysical design sits in the Design Model\n(TBL-001..TBL-004)
note right of DEP : its condition names Elaboration, now closed —\nand the topology is one internal estate,\none PostgreSQL instance
note right of UIP : CON-019 design is fixed and mandatory
note right of TP : no formal delivery, audit or\ncontractual test reporting

package "Active disciplines — Construction, per canonical matrix" as ACT {
  class "Requirements — Medium" as RQ
  class "Analysis & Design — High" as AD
  class "Implementation — Critical" as IM
  class "Test — Critical" as TS
  class "Deployment — Medium" as DP
  class "Cfg & Change Mgmt — High" as CM
  class "Project Management — High" as PM
  class "Environment — Low" as EN
}
note bottom of ACT : Construction intensities, canonical matrix
@enduml
```

## Roles and Ownership
The 26-role roster and the fixed primary ownership per artifact are the baseline's; this project neither merges nor reassigns them.

Role deltas:

- **Business Process Analyst — no turn.** Inactive discipline (`business-process-led = false`).
- **SoftwareArchaeologist — no turn.** Discovery is inactive.
- **Capsule Designer — no turn.** `real-time-system = false`: no capsule, protocol or signal is designed. The Design Model states under Capsules, Protocols and Signals that there is none to design.
- **Project Manager** scores R001 and R002 and numbers every team-identified risk from R003 onwards, as the risk acceptance policy requires; the Risk List row owns any observed build state a plan needs, and the Iteration Plan cites that row. Where a milestone turns on one blocker, the plan makes that blocker's correction the iteration's first work item and names what it gates.
- **ChangeControlManager** owns the Change Request ledger and is the only role that assigns priority; a `[DERIVED]` element carries its marker until the stakeholder confirms it — no CCB approval retires the marker. The ledger carries every change request the SCM issue tracker holds, and its Decisions and Status section is the record every role reads for the owner role and the change an approved request requires.
- **SoftwareArchitect** anchors the recorded version policy (.NET 10, PostgreSQL 18) in the Software Architecture Document and resolves against the registry the libraries the mechanisms need inside that pin; the Process Engineer records the policy, the Software Architect resolves it. A library the policy does not pin is the Software Architect's to resolve inside the pinned major, never a licence to move the major (R009). The Architecture Baseline Gate rendered its verdict on an architecture build on the merged line — acceptance, or a departure raised as a Change Request. In Construction the gate is the Iteration Baseline Review, applied to the iteration-close pull request (§ Construction process obligations).
- **DatabaseDesigner** states the column-level physical design inside the Design Model — this project has no separate Data Model artifact (§ Optional Artifact Triggers); the Designer's and the Database Designer's blocks of the Design Model are co-owned and each edits only its own section.
- **UserInterfaceDesigner** owns the boundary classes, the navigation map and the UI patterns in the Design Model; the screen-level storyboards stay in the Use-Case Model.
- **CodeReviewer** reviews the components the Implementer builds and records findings against the Review Record; a finding owned by another role is that role's to correct in its next turn, the lens's to close. Every pull request it reads in scope receives its terminal decision in the turn its diff is read, and so does every pull request the Reviewer reads.
- **Implementer** owns each component's module file under `src/Portal.Web/Composition/` — its registrations and its endpoint mappings both: a route, the request parsing it needs and its status translation stay in the component's own area, and `Program.cs` adds one call line per module and nothing else (§ Process findings of Elaboration E-3).
- **TestDesigner** designs a case only with the assertion that decides its verdict; a boundary with no such assertion is recorded as a gap against the case it belongs to and no coverage claim counts it (§ Process findings of Elaboration E-3).
- **TestManager** owns the Test Evaluation Summary's mission verdict and the executed evidence state; the per-case verdicts are the Test Case artifact's, and the summary cites that owner rather than restating a count.
- **ConfigurationManager** owns `docs/BRANCHING_STRATEGY.md`, including its set of published branch-name patterns; a role measures its branch name against that document and this Development Case publishes no pattern of its own.
- **Integrator** owns the CI workflow by path (`.github/workflows/`) and the build environment; a precondition the build provisions (an ephemeral PostgreSQL 18, a stand-in directory, the page-script runtime) is the Integrator's, and no evidence rests on a workstation. Its Construction stage is the Iteration Build at the then-head of `main`; the iteration-close merge is its, and the baseline tag with it.
- **TechnicalWriter** owns User Documentation in this phase: what the portal does, the two actors it addresses (NFR-009) and the screens that exist — never a screen the declared exclusions forbid.

**Who reads the Development Case.** Every role reads this document before its stage — the classification, the optional triggers, the process rules and the tool references are the process it runs. A role that finds the process silent on its stage emits the question in its turn rather than inventing a rule; a role that finds a rule it cannot keep reports it to the Process Engineer in the iteration it occurs.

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
| Contribution guide current | `docs/CONTRIBUTING.md` carries the conventions the architecture and the design now fix (§ Artifacts and Templates) |

**Exit criteria for an iteration (the milestone review's to judge, not the role's).** An iteration ends when its exit criteria pass, the Integrator merges the iteration-close pull request, the Project Manager writes the Iteration Assessment and the milestone review of the phase runs. No role declares an iteration, phase or milestone complete in its own output — the Management Reviewer asks the stakeholder, and the stakeholder's answer is the gate (R004, R012). A phase that does not close takes another iteration; declared scope is never cut or deferred to close it (CON-016).

Four conditions hold on any exit criterion that requires executed evidence:

- **A criterion is met only by the evidence its own text names.** A green build, a match on source text, an in-process stand-in and a design decision in an artifact are none of them an executed result. Where a criterion names an executed result, only a run's own verdict satisfies it.
- **A criterion that carries forward keeps its wording.** An unmet criterion is carried into the next iteration of the phase as written — never reworded to what the iteration achieved, never waived, never converted into a variance note that reads as a pass.
- **A criterion one blocker held is carried, not re-scoped.** Where one unmet blocker explains several unmet criteria, the criteria stand as written and the blocker's correction is the next iteration's first work item, ahead of every other work item the plan names.
- **A process rule that an iteration showed not to hold is corrected before the next iteration runs.** The correction lands in this document in the iteration that showed it.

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

**Version policy.** Recorded for this project and enforced over the registry's latest: `.NET 10` (CON-011), `PostgreSQL 18` — major pinned, patch level floats (CON-013), and the browser target current Chrome and Edge (NFR-006). The Software Architecture Document's Technology baseline anchors the policy and the three libraries the declared mechanisms resolve to inside it (OIDC authentication, LDAP read, PostgreSQL access) — the policy pins no library beyond the framework, so a library resolved inside the pinned major is the Software Architect's and never a licence to move the major (R009). A version outside the policy is a Change Request.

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

:Process findings of the closed iteration assessed —
a rule the iteration showed not to hold is corrected here;
:Downstream roles read the Development Case before their own stage;
stop
@enduml
```

**Process support during the iteration.** Questions of how a guideline applies, a template that proves ambiguous, and tool misbehaviour are Process Engineer work within the iteration in which they arise; a blocking process question is escalated in the same turn it is raised, never carried to the next iteration. A role that cannot apply a tailoring decision reports it with the artifact and the section it tried to follow; the answer is a change to this document or to the guide it references, recorded in the iteration it arrives in.

### Process findings of Elaboration E-3, and the rules they set

Source: the Iteration Assessment, the findings ledgers, the Change Request ledger, the Risk List and the self-audit records. Each rule below sits inside a stage the process already runs; none adds a role, an artifact or an intensity. Convention text lives where its owner authored it — this table names the rule and cites the source, and does not restate it.

| What the iteration showed | Root cause in the process | Rule in force | Source the rule is read from |
|---|---|---|---|
| The composed candidate ref PR #24 was held CHANGES REQUESTED on Implementation Model#F7 — the `/api/clocking/press` mapping written inline in `Program.cs` with the Api and Domain namespaces imported into the host file (Issue #26); `iteration/E3` carries no commit, so EC-30, EC-41 and EC-42 stand unmet | The E-2 rule named the module file a component registers itself through and the one call line `Program.cs` adds; it did not say what else the module carries. A route, its request parsing and its status translation are the component's, and writing them into the shared file is the same shared-file rewrite under another name | **One component, one module file — and the module carries the component's routes too.** `Program.cs` adds one call line per module, reads no request, maps no route and imports no other area's namespace; a route, the request parsing it needs and its status translation stay in the component's own area | Software Architecture Document, § Implementation View — Composition root; `docs/CONTRIBUTING.md` § Code and test conventions |
| Issue #28 — twelve designed boundaries carried no executed assertion at the composed candidate ref (six no verdict, six an unexercised remainder) while the cases were counted as designed | The E-1 evidence rule said a criterion is met only by the evidence its own text names, and bound the Tester. It did not bind the moment a case is called designed: a case whose deciding assertion does not exist still read as coverage | **A case counts as designed only when the assertion that decides its verdict exists.** A boundary with no such assertion is recorded as a gap against the case it belongs to, and no coverage claim counts it | `docs/CONTRIBUTING.md` § Code and test conventions; Design Model § Interface Contracts |
| Test Evaluation Summary#F9 recurred as a contained-defect occurrence, and Implementation Model#F6 to #F9 were re-recorded on a branch that had not merged through three iterations | The E-1 one-fact-one-place rule had no owner-side complement: a summary that keeps its own tally will always be superseded by the artifact that owns the verdicts. And nothing made the blocker a finding kept re-firing against the next iteration's first work item | **A summary cites its owner, never the tally.** The Test Evaluation Summary states the mission verdict, the meaning for the iteration and the pointer to the Test Case artifact for every per-case verdict and for the executed evidence state. **Where one blocker holds a milestone, its correction is the next iteration's first work item**, and the plan names what it gates — the merge, the architecture build behind it and the executed results behind that | `docs/CONTRIBUTING.md` § What a review checks; Iteration Plan — Evaluation Criteria |
| One iteration recorded 47,039,754 tokens over a live surface of 1,116,417 characters while closing none of the criteria the merge held (Iteration Assessment, variance N; Risk List row R007) | The re-read limit binds the working stages and the review; it does not bind the plan. A plan can order its work items by role sequence and leave the one blocker that gates everything until every other item has re-read the surface | **The plan is ordered by what blocks it.** Before a work item that only re-reads an artifact, the plan names the work item that unblocks the milestone; an iteration that repeats a blocker without that blocker's correction as its first work item is re-planned in the next plan, not carried as written | Development Case, § Process findings of Elaboration E-1 — the re-read limit; Iteration Plan |

```plantuml
@startuml
title Portal — the four rules Elaboration E-3 set, and the stage each one sits inside

start

:Implementer prepares a branch that touches a file more than one component claims;

if (does the module carry both halves — registrations and endpoint mappings?) then (yes)
  :Program.cs adds one call line per module and reads
   no request body, maps no route, imports no other
   area's namespace;
else (no)
  :the component's route, its request parsing and its
   status translation stay in its own area -
   the shared file is not rewritten;
endif
note right
  Implementation Model F7, Issue 26 — the clocking POST
  mapping inline in Program.cs held the composed ref
  CHANGES REQUESTED and held EC-30, EC-41 and EC-42 open
end note

:Test Designer designs a case against a boundary;

if (does the assertion that decides its verdict exist?) then (yes)
  :the case counts as designed;
else (no)
  :recorded as a gap against the case it belongs to -
   no coverage claim counts it;
endif
note right
  Issue 28 — twelve designed boundaries at the composed
  candidate ref carried six no verdict and six an
  unexercised remainder
end note

:Test Manager writes the Test Summary;

:the summary states the mission verdict, the meaning for the
 iteration and the pointer to its owner — the Test Case artifact
 for every per-case verdict — and no count, no tally,
 no build or candidate ref of its own;

:Process Engineer opens the next iteration;

if (did the milestone turn on one blocker?) then (yes)
  :that blocker's correction is the iteration's first
   work item, and the plan names what it gates -
   the merge, the architecture build behind it and
   the executed results behind that;
else (no)
  :the plan carries its work items in the order
   the risk register ranks them;
endif
note right
  Variance M — five exit criteria unmet behind one
  unmerged branch; the criteria carry with their
  wording intact, never re-scoped
end note

stop

legend right
  Source of each rule: the Elaboration E-3 process findings.
  No new role, no new artifact, no intensity deviation.
endlegend
@enduml
```

### Process assessment and improvement actions

The assessment runs at every iteration close on four sources: the Iteration Assessment, the findings ledgers, the Change Request ledger and the Risk List. Its output is a decision per process area — keep, correct or drop — each with the evidence that decided it. A change is made here only where evidence names a defect of the process; a process that showed no defect is confirmed as it stands, not rewritten.

| Process area | What the evidence showed | Decision |
|---|---|---|
| Entry criteria for an iteration | Every role's entry checkpoint ran; the open findings each had an owner and a stage, and no role worked around a missing upstream | Keep — the four conditions stand |
| Exit criteria and checkpoints inside the iteration | The gate-readiness checkpoint ran; the five unmet criteria of the E-3 close share one cause — the unmerged composed candidate ref — and none is a scope or design gap | Correct — the criterion one blocker held is carried with its wording intact, and the blocker's correction is the next iteration's first work item; an executed verdict on an unmerged ref is not a result on the head (the additional condition above) |
| Guideline coverage — design and integration | The composition-root rule the E-2 assessment set named the module file and the call line, and PR #24 mapped a route, parsed a request and imported another area's namespace inside `Program.cs` (Implementation Model#F7, Issue #26) | Correct — the module carries the component's registrations **and** its endpoint mappings; `Program.cs` reads no request, maps no route and imports no other area's namespace |
| Guideline coverage — test evidence | Twelve designed boundaries carried no executed assertion at the composed candidate ref (Issue #28): six no verdict, six an unexercised remainder | Correct — a case counts as designed only when the assertion that decides its verdict exists; a gap is recorded as a gap |
| Review procedure | Every pull request read in scope received a terminal decision, and the PR #24 verdict reached the Implementer as Issue #26 in the same iteration; no self-audit record of a silent review this iteration | Keep — the E-2 rule holds; the finding it produced was acted on, not left unanswered |
| Branch naming | Issue #20 rides the Issue #15 rebase and no new naming defect appeared | Keep — the author measures the name against `docs/BRANCHING_STRATEGY.md`; the pattern set stays the Configuration Manager's |
| Artifact re-read cost | 47,039,754 tokens over 1,116,417 characters in E-3 while closing none of the criteria the merge held (variance N; R007): the plan ordered its work by role sequence and put the blocker that gates everything last | Correct — the plan is ordered by what blocks it: the blocker's correction is the first work item and the criteria one blocker holds carry with their wording intact |
| Summary ownership | The Test Evaluation Summary restated counts its owner had superseded (Test Evaluation Summary#F9) for the second occurrence | Correct — a summary cites its owner, never the tally: the mission verdict, the meaning and the pointer to the Test Case artifact |
| Disciplines and intensity | No discipline failed to act at the intensity the matrix gives it; no stage was skipped; the five unmet criteria are one merge, not five gaps of ceremony | Keep — canonical matrix confirmed, Elaboration figures restated in § Disciplines and Intensity, no deviation requested |
| Optional artifact triggers | Six evaluated against the artifacts now baselined; none met its trigger condition | Keep — all six NOT TRIGGERED, re-recorded every iteration through the trigger record |
| Classification (`business-process-led`, `real-time-system`) | Neither classification changed: no business process to assess, no hard deadline or reactive behaviour | Keep — `false` / `false`, re-recorded every iteration |
| Version policy | The architecture baselined inside the declared pin; no library was added outside it | Keep — `.NET 10`, `PostgreSQL 18` major pinned, current Chrome and Edge, re-recorded every iteration |
| Guidelines and tool references | Every convention the Software Architecture Document and the Design Model fix is carried by `docs/CONTRIBUTING.md`; the guide is referenced, never duplicated here | Correct — the two conventions the E-3 findings set are carried into the guide's code and test conventions and its review checklist, each citing its source |
| Process support | No blocking process question and no ambiguous template was raised in the iteration | Keep — the support path stands unused |
| Roles and artifacts | No role was added, merged or reassigned; no artifact outside the CORE + OPTIONAL universe was produced; no declared scope was cut or deferred to close a criterion | Keep — ownership, the 16 CORE artifacts and the declared scope are unchanged |

**What the assessment does not change, and why.** A criterion that failed is not a licence for ceremony: the remedy is a rule inside a stage the process already runs, not a new artifact, a new role or a higher intensity. No intensity deviates from the canonical matrix; no CORE artifact is dropped or added; no OPTIONAL trigger is promoted; no declared scope is cut, deferred or added. The risk this assessment watches is the one the Risk List's R007 row owns, and its remedy is convergence on the one blocker — Implementation Model#F7 corrected so PR #24 merges — not a wider surface.

**What the next iteration's evidence would change the process for.** A checkpoint that does not hold is re-stated as a rule in this document; a rule that a role cannot keep is reported to the Process Engineer in the iteration it occurs, and it is corrected here or in the guide the rule references. Where the Elaboration milestone turns again on the same merge, the plan is re-planned rather than re-run: no iteration of this phase repeats a blocker without that blocker's correction as its first work item.

### Process findings of Elaboration E-2, and the rules they set

Source: the Iteration Assessment, the findings ledgers, the Change Request ledger, the Risk List and the self-audit records. Each rule below sits inside a stage the process already runs; none adds a role, an artifact or an intensity. Convention text lives where its owner authored it — this table names the rule and cites the source, and does not restate it.

| What the iteration showed | Root cause in the process | Rule in force | Source the rule is read from |
|---|---|---|---|
| Three approved mechanism branches rewrote one composition root independently and the SCM refused all three with merge conflicts — Issue #15; R014 materialised; EC-30, EC-31, EC-41 and EC-42 unmet | The process fixed *when* a component boundary is agreed — before the Implementer codes — and said nothing about the one file every component claims. Nothing made the composition root a per-component handoff the way a design class and its schema are one handoff | **One component, one module file.** A component registers itself through its own module; a branch that needs another component's module rebases on the branch that landed it and never rewrites the shared file | Software Architecture Document, § Implementation View — Composition root; `docs/CONTRIBUTING.md` § Code and test conventions |
| A run without the store reported green while asserting nothing (Issue #18); the guard trigger, the CHECKs, the foreign keys and the audit privilege half asserted as SQL text and never fired (Issues #17, #19) | The E-1 evidence rule said what counts as evidence and said nothing about what an assertion does when its precondition is absent. A silent `return` is indistinguishable from an executed assertion in a green build | **An assertion whose precondition is absent fails the run or is reported by the runner as skipped** — never a silent return. A constraint is evidenced by the store refusing the write, not by a match on the migration's text. A store precondition is provisioned by the build (CON-015), never by the workstation | `docs/CONTRIBUTING.md` § Code and test conventions |
| Four self-audit records of pull requests read and left without a terminal decision (Issues #9, #14, #21, #22) | The review rule named what a review checks and not that a verdict is emitted. A diff read without a verdict is read as "nothing to dispose of" by everything downstream | **Every pull request a reviewer reads in scope receives its terminal decision — approve or request changes — in the same turn its diff is read.** A verdict that is not emitted does not exist; a deferred verdict is recorded as a request for changes, never as silence | `docs/CONTRIBUTING.md` § What a review checks |
| Issue #20: a branch name matched no published pattern — an Elaboration prefix carrying a use-case segment | The published branching strategy names the risk a branch retires on Elaboration and the use case on Construction; no pattern covered Elaboration work driven by a use case, and this document does not author the branching strategy | **A branch name is measured against the published patterns by its author before the handoff.** Whether a new pattern is added is the branch-strategy owner's decision in that document | `docs/BRANCHING_STRATEGY.md` — Branch naming conventions |
| One iteration recorded 56,800,968 tokens and a live surface of 1,073,258 characters over 13 artifacts while closing one of its six objectives (Iteration Assessment, variance K; Risk List row R007) | The E-1 re-read rule was addressed to the working stages. The milestone review reads every artifact its Work Order names, and a lens that restates a value it read is reading a second time for a fact an owner already holds | A lens reads the artifacts its Work Order names and the sections the finding it records cites, and cites a value another artifact owns by its element id rather than restating it. The re-read limit binds the working stages and the review alike | Development Case, § Process findings of Elaboration E-1 — the re-read limit |

```plantuml
@startuml
title Portal — the rules an Elaboration iteration applies before a branch, an assertion or a review is called done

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

### Phase process obligations (this phase, not permanent)

**Construction process obligations.**

- **Implementation and Test are Critical here.** A component is delivered with the assertion that decides its verdict, or the boundary is recorded as a gap against the case it belongs to — no coverage claim counts it. A component the Design Model's inventory does not name is a design change raised in the same change, not code added on the way past.
- **A route, its request parsing and its status translation stay in the component's own area.** One component, one module file under `src/Portal.Web/Composition/`; `Program.cs` adds one call line per module, reads no request, maps no route and imports no other area's namespace. A refusal the architecture defines is answered inline at every entry that can reach it — a page handler's branch and a POST endpoint's branch are one obligation, and an exception left untranslated is a finding on the pull request that adds it.
- **The head of `main` is the only line a result counts on.** A verdict executed on a branch, a candidate ref or an in-process stand-in is evidence about that ref and nothing else; the criterion that asks for an executed result on the head is met by a run on the head, after the merge. A branch that is not merged delivers nothing the milestone can count.
- **An unmet criterion is carried with its wording intact.** What the Elaboration milestone left unmet is carried into Construction as written — never reworded to what an iteration achieved, never waived, never converted into a variance note that reads as a pass. Declared scope is never cut or deferred to close a criterion (CON-016), and the remedy for a criterion the phase has not met is another iteration of the phase.
- **The blocker goes first.** Where one blocker holds the milestone, its correction is the iteration's first work item and the plan names what it gates; an iteration that repeats a blocker without that correction as its first work item is re-planned rather than re-run (R007).
- **Every requirement the phase's increments carry is traced by element, not by document.** A component, class, interface, table or test case added in this phase carries its trace edge in the row of its own author; a suspect trace is cleared in the iteration it is raised, by the element's author, before the milestone is asked.
- **A test case whose evidence is a human measurement names the human round.** NFR-001, NFR-002, NFR-007 and AC-001..AC-005 are measured on the corporate network by people; a case claims from CI only what CI executed, and states its evidence source otherwise.
- **The human validation still owed to the phase is not team work to plan.** Validation of the real Keycloak and AD is Infrastructure's with HR (CON-017); it arrives as queue time. A stand-in is never promoted to the real system, and a delay it causes is answered by another iteration.

```plantuml
@startuml
title Portal — the order a Construction iteration runs in, and what each step is decided by

start

:Process Engineer — iteration entry checkpoint
Document Control dated to this phase and iteration;
classification, six OPTIONAL triggers and version policy re-recorded;

if (a finding, an approved CR or a suspect trace names the Development Case?) then (yes)
  :Correct the named section — and nothing else;
else (no)
  :PRESERVED — Environment is Low in this phase;
endif

:Requirements — Use-Case Refinement, Requirements Update
only what the criteria the Elaboration milestone carried need;

:Analysis and Design — Design Model, physical schema,
boundary classes and navigation map, architecture refinement;

if (is the element in the Design Model inventory and consumed by this increment?) then (yes)
  :Implementer — component implementation, its module filing
   its own registrations and its own routes;
else (no)
  :Design Model amendment in the same change —
   a dead element is a review finding;
endif

:Code Reviewer — a terminal decision on every pull request read;
:Integrator — merge, then the Iteration Build at the then-head of main;

if (did the executed result run on the head of main?) then (yes)
  :Tester — execution; Test Analyst — analysis;
   Test Manager — Test Evaluation Summary, owner-pointer form;
  :the criterion is met on its own evidence;
else (no)
  :the criterion is carried with its wording intact —
   never reworded to what the branch achieved;
endif

:Configuration Manager — configuration status; Change Control Manager — CR ledger;
:IOC milestone review — Reviewer, Management Reviewer, Review Coordinator;

stop

legend right
  Each step sits inside a stage the Construction sequence already runs.
  No new role, no new artifact, no intensity deviation.
endlegend
@enduml
```

### Process findings of Construction C-1, and the rules they set

Source: the Construction iteration 1 close record — the Iteration Assessment, the findings ledgers, the Change Request ledger and the Risk List. Each rule sits inside a stage the process already runs; none adds a role, an artifact or an intensity.

| What the iteration showed | Root cause in the process | Rule in force | Source the rule is read from |
|---|---|---|---|
| Six vehicle pull requests of Elaboration merges stayed open after their content was on the mainline, and the closure guard held two approved CRs on them (Implementation Model#F2; Change Request ledger, Issues #5 and #7) | The process named the iteration-close merge and its tag; it said nothing about a vehicle whose content lands by another merge. An open vehicle therefore reads as unlanded work to the guard that reads the open-PR surface | **A vehicle merged through another line is closed without merging.** A branch owner closes its vehicle as soon as the content it carried is on the mainline, and the open-PR list then reads the truth | `docs/BRANCHING_STRATEGY.md` — the branch owner's closure; Change Request ledger, Issues #5 and #7 |
| The iteration-close pull request carried a second copy of the declared pipeline at a path the SCM provider does not read, already diverged from the declared one, and the Iteration Baseline Review returned changes requested on build structure (Implementation Model#F1) | The composition-root rule made one file two components never rewrite. Nothing made the build configuration a single-path artifact the way a component module is one handoff | **The build is declared at one path.** A pipeline file anywhere other than the path the Integrator owns is a second copy, not a backup — it is deleted, never reconciled. The Iteration Baseline Review reads the build tree for a duplicate before it renders its verdict | Software Architecture Document, § Implementation View — Composition root; `docs/CONTRIBUTING.md` § Code and test conventions |
| The Defects and Incidents lead cited a tracker read its owner had superseded on the day it claimed freshness (Test Evaluation Summary#F10, occurrence 2) | The one-fact-one-place rule said a summary cites its owner and restates no tally; it did not bind the moment an observed-state lead is read. A lead read at an earlier turn is stale by the turn it is written | **An observed state written into an artifact is read in the turn the section is written.** A tracker count, a pull-request state and a build state are read live in the turn of the write, never carried from an earlier turn's read | `docs/CONTRIBUTING.md` § What a review checks; Change Request ledger — Closure |

**Assessment of this close on the process areas the iteration touched.**

| Process area | What the evidence showed | Decision |
|---|---|---|
| Trace stewardship at a changed element | Four trace-gap records, one steward act each (Design Model#F7, Use-Case Model#F7, Software Architecture Document#F7, Test Case#F3): an element that changed this cycle left its edge SUSPECT | Keep the rule as it stands and confirm its timing — the steward registration is due in the iteration that changed the end, not at the close of the phase. What the milestone records is its absence |
| Iteration close and the baseline | EC-62 and EC-63 unmet behind one open iteration-close pull request; one remediation named by the baseline review was not executed and the re-verdict never rendered (Implementation Model#F1) | Correct — the build is declared at one path, reviewed for a duplicate before the verdict; the blocker goes first as the E-3 rule already orders |
| Open pull-request surface | Six stale vehicles held two approved CRs (Implementation Model#F2) | Correct — a vehicle merged through another line is closed without merging |
| Observed-state leads | A tracker lead restated a superseded read on the day it claimed freshness (Test Evaluation Summary#F10, occurrence 2) | Correct — the state is read in the turn the section is written |
| Evidence read on a branch | Executed verdicts existed at the iteration ref and none on the head of `main` (EC-64, EC-65 partly met) | Keep — the rule that a verdict counts only on the head already holds; the merge, not the verdict, is the gap |
| Disciplines, intensity, roles, artifacts | No stage was skipped, no intensity deviated, no role added, no artifact outside the CORE + OPTIONAL universe produced, no declared scope cut (CON-016) | Keep — canonical matrix confirmed, ownership unchanged |
| Classification, optional triggers, version policy | Re-recorded this iteration: `business-process-led = false`, `real-time-system = false`, six OPTIONAL triggers none fired, `.NET 10` and `PostgreSQL 18` pinned | Keep — no change |

```plantuml
@startuml
title Portal — the rules the Construction C-1 close set, and the stage each one sits inside

start

:Change Control Manager evaluates an approved CR's evidence clause;

if (is the evidence satisfied while a linked vehicle PR is still open?) then (yes)
  :the branch owner closes that vehicle without merging
   where its content is on the mainline through another merge;
  :the open-PR surface then reads the truth and the
   closure guard refuses nothing it need not hold;
else (no)
  :the CR rides its vehicle PR — the guard holds as written;
endif
note right
  Implementation Model F2 — vehicle PRs of the
  Elaboration merges stayed open after their content
  landed, and the closure guard held approved CRs
  on them
end note

:Implementer prepares a branch that carries a build or pipeline file;

if (does the file sit at the path the Integrator owns, declared once?) then (yes)
  :the build is declared once, at that path;
else (no)
  :delete it — a second copy of the build elsewhere in the
   repository is a divergence, never a backup;
endif
note right
  Implementation Model F1 — the iteration-close pull
  request carried a second copy of the declared
  pipeline at a path the SCM provider does not read,
  and the baseline review returned changes requested
  on build structure
end note

:any role writes an observed state — a tracker count, a PR state, a build state;

if (was that state read in this turn?) then (yes)
  :the state is cited with the read that produced it;
else (no)
  :read it live in the turn the section is written —
   a state carried from an earlier turn is stale;
endif
note right
  Test Evaluation Summary F10, occurrence 2 — the lead
  cited a tracker read its owner had superseded on the
  day it claimed freshness
end note

:Software Architect — Iteration Baseline Review reads the build tree
for a duplicate before the iteration-close verdict;

stop

legend right
  Source of each rule: the Construction C-1 close record.
  No new role, no new artifact, no intensity deviation.
  The CI workflow's path and state stay the Integrator's;
  this document names the path and its owner only.
endlegend
@enduml
```

