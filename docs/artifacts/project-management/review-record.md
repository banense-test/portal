## Document Control
### Reviewer lens
<!-- review: Elaboration I1 -->

- Phase: Elaboration
- Status: Draft — LCA milestone review, Elaboration iteration 1 (Reviewer lens inspection complete)
- Milestone Target: Lifecycle Architecture (LCA) — not achieved; three exit criteria unmet (EC-30, EC-31, EC-33), five Major findings of the Code Reviewer lens open on the Implementation Model, and this lens's two Majors open; the sanction ask is the Management Reviewer's once
- Lens: Reviewer, Project Management discipline — Work Order 2026-12-20
- Inspected set: 11 artifacts (Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Design Model, Test Case, Change Request) — every one carries this lens's inspection of this milestone
- Prior-lens findings reconciled: 4 of 4 closed Resolved (Iteration Plan#F1, Software Architecture Document#F5, Test Evaluation Summary#F3, #F4)
- This milestone's findings of this lens: 2 Major open (Use-Case Model#F4 trace-gap; Iteration Plan#F2 consumed-defect), 1 Minor open (Design Model#F1 contained-defect)
- SCM state read this milestone: 5 change-request issues (#4..#8) open and assigned; build of record success (run 50531663753 at 47818c55 on main); 3 open feature PRs in-flight Elaboration mechanism work, reviewed by the Code Reviewer lens, no sanction from this lens

### Management Reviewer lens
<!-- review: Inception I3 -->

- Phase: Inception
- Status: Draft — Inception iteration 3, LCO milestone review (Gate A pending)
- Milestone Target: Lifecycle Objectives (LCO)

### Review Coordinator lens
<!-- review: Inception I3 -->

- Phase: Inception
- Status: Draft — LCO milestone review, Inception iteration 3, round-1 moderation complete (2 concerns pending the Reviewer lens's answers)
- Milestone Target: Lifecycle Objectives (LCO) — not achieved; the sanction ask is the Management Reviewer's, once, after this moderation closes satisfactory
- Lens: Review Coordinator, Project Management discipline — Work Order 2026-12-19
- Moderation round: 1 of at most 3. This block holds THIS milestone's review (LCO at the Inception I-3 boundary) in every section; the I-1 and I-2 moderation blocks it supersedes live in the repository history and the finding ledgers, not here.

### Code Reviewer lens
<!-- review: Elaboration I1 -->

- Review type: Code Review (evolutionary architectural mechanism) 
- Reviewer: Code Reviewer (Implementation Discipline) — this lens 
- Review date: 2026-12-20 
- Subject: PRs #1, #2, #3 of Elaboration E-1, opened by this lens against `iteration/E1` from branches `feature/E1-R006`, `feature/E1-R008`, `feature/E1-R001` handed off with the `ready-for-review` label. 
- Disposition: **REQUEST CHANGES all three** (5 Major findings, needsRework=true). CI green on all three at review time: PR #1 run 50611468805 (commit b04a6524), PR #2 run 50611024558 (commit bf1b3884), PR #3 run 50611875992 (commit 28470cf0).

## Review Scope and Criteria
### Reviewer lens
<!-- review: Inception I2 -->

**Milestone:** LCO — Inception iteration 2 (the correction iteration the refused Gate A sanction ordered). **Lens:** Reviewer, technical lens (Work Order 2026-12-19). **Phase:** Inception, cycle 1.

**Dispositions summary by artifact** (inspection verdicts: Pass / Fail / NotApplicable per point, from the inspections recorded this milestone):

| Artifact | Points | Pass | Fail | N/A | Findings of this lens |
|---|---|---|---|---|---|
| Development Case | 12 | 12 | 0 | 0 | none new (prior DC#F1 closed Resolved) |
| Vision | 11 | 10 | 1 | 0 | Vision#F1 Minor (dated diagram) |
| Use-Case Model | 28 | 24 | 2 | 2 | UCM#F2 Major (suspect trace), UCM#F3 Minor (dated diagram) |
| Supplementary Specification | 9 | 8 | 0 | 1 | none |
| Risk List | 10 | 10 | 0 | 0 | Risk List#F1 Minor (dangling citation), Risk List#F2 Info (newer build run) |
| Iteration Plan | 12 | 12 | 0 | 0 | none |
| Software Architecture Document | 15 | 13 | 1 | 1 | SAD#F4 Minor (dated diagrams), SAD#F5 Info; SAD#F3 Major withdrawn Rejected |
| Test Evaluation Summary | 8 | 5 | 3 | 0 | TES#F1, TES#F2 Minor (stale observation surface, enumeration) |

**Criteria applied:** each artifact's inspection list as `get_inspection_checklist` returned it, answered point by point from the artifact, its upstream artifacts, the declared input and tool results; severity is the criterion's — no level was felt. Feasibility lens: unchanged from iteration 1 and re-verified — the corrections did not move the boundary (UC-001..UC-011 still refine FR-001..FR-011 one-to-one) and did not add scope.

**Open PRs:** none (verified again this milestone: `scm_list_pull_requests` empty; each PR disposition of S1B is vacuously complete).

**Trace tree (S1, this milestone):** 69 Business roots, 199 nodes. The tree resolves the iteration-1 gate: NFR-002 → COMP-011 and NFR-007 → COMP-012 now Derives (closed SAD#F2). One «SUSPECT → System Analyst» edge stands — COMP-002 → UC-001 — the exact target of UCM#F2. The one «LEAF» declared requirement (NFR-006) is legally a leaf (its single edge is R009's DependsOn): SAD#F3 withdrawn on that rule; the substance is SAD#F5 (Info). The UCM's declared rows and the Risk List's DependsOn rows were verified against the tree — all carried.

### Management Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Milestone:** LCO — Inception iteration 2, the correction iteration the iteration-1 refusal ordered. **Review point:** Lifecycle Milestone — exit criteria, not iteration completion; the Project Approval and Project Planning reviews are held inside the LCO review, so no absence of an earlier approval is ever a finding. **Lens:** Management Reviewer, Project Management discipline.

**Inspected set:** Vision, Risk List, Iteration Plan — the three artifacts the Work Order names. Every applicable point of each artifact's `get_inspection_checklist` list was answered from the artifact, the Use-Case Model and Iteration Assessment it builds on, the declared input, the trace-tree projection (69 Business roots, 199 nodes) and the build observation carried with the Risk List.

**LCO criteria applied by this lens** — the four the baseline names, evaluated on evidence:

| Criterion | Question answered | Where verified |
|---|---|---|
| Scope agreement | Do the stakeholders agree on what is in/out of scope? | Vision boundary verbatim with CON-001..CON-021; UC-001..UC-011 trace 1:1 to FR-001..FR-011 in the tree; the cycle's one open question (news categories) settled as CON-021; the stakeholder confirmed scope and objectives at Gate A (iteration 1) — confirmation stands |
| Risk identification and answering | Have key risks been identified with magnitude ratings? | R001–R012 scored on the IARI scale, magnitude the band of the exposure product; every Significant-accepted risk cites the STK-001 pre-grant and its class; R011 (the build-state risk) re-scored upward on an SCM observation, its avoid stage named (Integrator, Architecture Build, Elaboration E-1) |
| Feasibility of approach and initial plan | Can it be done? | Corrected candidate architecture inside the pinned version policy; the build gap at the head of main carried as R011 at Significant with the remedy stage named in Elaboration E-1, before anything rests on it; the roadmap carries I-2 and the gate that ordered it |
| Plan against the IARI development process | Is the plan process-true? | 12 of 12 Iteration Plan points Pass; no work item, role at work, or exit criterion names work the process does not run in Inception; two currencies reported apart; no unit this system cannot measure; ACs cited by identifier and bound, none claimed verified this iteration |

**What the refusal of iteration 1 changes here.** The sanction refusal mints no finding and imposes no artifact work: it is a Gate answer — and its consequence (a correction iteration) is underway. What it changes for this lens is cadence: the ask happens again at the close of this iteration, once, after the Review Coordinator's moderation of THIS review is satisfactory. This turn records the inspection, the findings and the disposition; the ask is not made now — the work order names the gate, not the sanction, as this turn's target. The iteration-1 precedent stands: confirmation and sanction are independent gate answers, asked once, re-asked next review.

### Review Coordinator lens
<!-- review: Inception I3 -->

**Milestone:** LCO — Inception iteration 3, the second correction iteration the twice-withheld Gate A sanction ordered (Review Record#F1). **Review point:** the phase-level milestone review; the Project Approval Review and the Project Planning Review are held inside it. **Lens:** Review Coordinator — I record no inspection, record no finding and ask the stakeholder nothing; I verify that each executed lens's inspection holds.

**Lens participation in this review** (authoritative, from the Work Order of 2026-12-19 — not inferred from any artifact): Technical/Reviewer **EXECUTED**; Business/BusinessReviewer **EXECUTED** (nothing to inspect — Business Modeling inactive per the Development Case, `business-process-led = false`); Management/ManagementReviewer **EXECUTED**. No lens is INACTIVE.

**Inspection coverage in this review** (authoritative, from the Work Order):

| Lens | Coverage | Artifacts inspected |
|---|---|---|
| Technical/Reviewer | 8 of its 8 artifacts | Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary |
| Business/BusinessReviewer | Nothing to inspect | — (Business Modeling inactive: business-process-led = false) |
| Management/ManagementReviewer | 3 of its 3 artifacts | Vision, Risk List, Iteration Plan |
| Review Coordinator (this lens) | Reviews the lenses | Records no inspection, record no finding, asks the stakeholder nothing |

**Review criteria applied.** Each executed lens answered its artifact's checklist point by point; this moderation read every recorded verdict against the artifact itself, the checklist that names the point, and the Business-level trace tree (69 roots, 199 nodes) — the source that confirms or refutes every trace claim a verdict rests on. Concern mechanism of the two concerns raised: a value an inspected artifact repeats that is not the one the artifact that declares it gives (CopiesMatchTheirOwner), each standing on quotes copied character for character.

**Review schedule.** The event runs at the I-3 iteration boundary — work item 15 of the Iteration Plan; Gate A (work item 16) is held by the Management Reviewer until this moderation closes satisfactory. The forward calendar follows the iteration cadence on the recorded roadmap, never a fixed date: the LCA milestone review at the Elaboration E-2 boundary, the IOC review at the Construction C-3 boundary, the PR review at the Transition T-1 boundary.

```plantuml
@startuml
title Portal — LCO milestone review, Inception I-3: moderation round 1 and the gate that follows

|#LightBlue|Reviewer|
:8 of 8 work-order artifacts inspected:
105 points answered (97 Pass, 1 Fail, 7 NotApplicable),
every Fail carrying its findingKey;

|#LightGreen|Business Reviewer|
:executed, nothing to inspect:
Business Modeling inactive
(business-process-led = false);

|#LightYellow|Management Reviewer|
:3 of 3 artifacts inspected (Vision, Risk List,
Iteration Plan): 33 points answered
(32 Pass, 1 Fail carrying its findingKey);

|Review Coordinator|
:read the 11 recorded inspections against
the artifacts, their checklists and the trace tree
(69 Business roots, 199 nodes);

if (a verdict defeated by the artifact's own text?) then (yes)
  :raise a concern on the lens that inspected;
note right
  Round 1: 2 concerns raised on the Reviewer lens —
  Iteration Plan (IARI-COPY), Test Evaluation
  Summary (IARI-SCM). The lens answers each,
  called at most twice.
end note
else (no)
  :the verdict stands;
endif

:consolidate the ledger:
0 Critical, 1 Major (Review Record#F1,
the gate record), 2 Minor, 1 Info;

|Management Reviewer|
if (review satisfactory, every concern answered?) then (yes)
  :ask STK-001 once at Gate A:
confirm the LCO and sanction advancing,
with the open records inside the question;
  if (sanction given?) then (yes)
    :LCO closes, Elaboration opens;
  else (no)
    :Inception iterates again (R012),
    declared scope is never cut (CON-016);
  endif
else (no)
  :moderation round 2 — the concerns ride
  the lens's answers, at most 3 rounds;
endif
stop
@enduml
```

The Build on green state (R011) is one fact with one owner — the Risk List's R011 row, which the two concerns of this round hold the inspected artifacts to.

### Code Reviewer lens
<!-- review: Elaboration I1 -->

Review performed against `docs/CONTRIBUTING.md` §3 (the conventions the architecture baseline fixes — every finding below cites its rule), the SAD (Top technical risks acceptance criteria, ADR-002/ADR-004/ADR-007, Design guidelines), the Design Model class inventory (CLS-012..CLS-027, INT-001..INT-011, the physical schema TBL-001..TBL-004), the Use-Case Model (UC-001, UC-007, UC-009) and the Iteration Plan (E-1 scope: mechanisms only, the eleven UCs implemented in Construction).

Scope of this review (per PR): the SAD Implementation View modules each PR touches, the RUP Ch.11 dual coverage test (black-box + white-box), the R008 and R001 mechanism acceptance criteria the SAD records for the risks these branches were cut for, the traceability trailer of each PR body, and the build tree.

| Checklist item | #1 | #2 | #3 | Basis |
|---|---|---|---|---|
| C1 pinned stack | Pass | Pass | Pass | .NET 10 target, OpenIdConnect 10.0.0, Npgsql 10.0.0, DirectoryServices.Protocols 10.0.0 |
| C2 interface-only dependencies | Pass | Pass | Pass | pages/handlers bind IClocking, IDirectorySearch, IAuthorisation, ICategoryRegistry, IADDirectoryRead, never concrete types |
| C3 class inventory | Fail | Pass | Fail | F1 (News added), F4 (ITransactionalStore) |
| C4 store access through INT-010 | N/A | N/A | Fail | F5 (UC-008 write outside an INT-010 transaction) |
| C5 configuration, never code | Pass | Pass | Pass | appsettings.json placeholders only; no secret in source |
| C6 closed lists enums + constraints | Pass | Pass | Pass | ClockingKind/WorkerCategory mapped to the exact stored text of ck_* constraints |
| C7 empty is empty | Pass | Pass | Pass | R001 path null-safe both layers |
| C8 time rules | Pass | Pass | Pass | UTC stored; CalendarDate resolved in Europe/Madrid at accept time and stored |
| C9 press writes no audit row | Pass | Pass | N/A | verified on COMP-002 path both PRs |
| C10/C11 dual coverage | Pass | Pass | Pass* | black-box + white-box per module; *with the C16 caveat |
| C12 R008 criterion executed | — | Fail | — | F2 |
| C13 R001 criterion executed | — | — | Fail | F3 |
| C14 traceability trailer | Pass | Pass | Pass | Implements: UC-001 / UC-001 / UC-007 |
| C15 build-tree coverage | Pass | Pass | Pass | all changed files in src/ + tests/; deploy/sql/ is out-of-tree coverage — see Info |
| C16 delivered element tested | Fail | N/A | Fail | covered via F1, F3 |

[PROGRESS] PR #1 modules inspected: COMP-001, COMP-002, COMP-008, COMP-011 (k=4/4). [PROGRESS] PR #2: COMP-011 + migration, COMP-002, COMP-008 (k=3/3). [PROGRESS] PR #3: COMP-010, COMP-006, COMP-007 read/write, COMP-011, COMP-001 (k=5/5). [EXIT] 3 of 3 PRs inspected, 12 of 12 modules.

## Findings
### Reviewer lens
<!-- review: Inception I3 -->

#### LCO exit criteria, iteration 3 (Reviewer lens read)

| Exit criterion | Verdict | Basis this lens verified |
|---|---|---|
| Stakeholders agree on scope | Pass | The Vision carries the declared boundary verbatim (13 exclusions under Not in scope); CON-001..CON-021 all present; UC-001..UC-011 refine FR-001..FR-011 in the tree — no undeclared scope; the stakeholder confirmed scope at Gate A iteration 1 and that confirmation stands; the sanction refusal ordered only finding fixes, not scope changes |
| Key risks identified with magnitude ratings | Pass | R001..R012 on the IARI scale with magnitude bands, re-read this iteration (R011 on the live SCM observation; R012 re-scored High on the materialised refusal); every Significant/High acceptance cites the STK-001 pre-granted policy and its class |
| Feasibility of approach and plan | Pass | The candidate architecture inside the pinned versions with a clean trace tree; the build-head gap carried as R011 with its avoid stage the Integrator's Architecture Build in Elaboration E-1; measured actuals recorded in two currencies, never summed; scope never cut (CON-016) |
| Plan aligned to the process | Pass | 11 of 12 plan points Pass: every work item, Resources role at work and exit criterion process-true for Inception I-3; objectives map to the exact findings this milestone closes; the one Fail (IARI-COPY, Iteration Plan#F1) is the copied-value defect the moderation held, contained |

#### Reviewer lens, iteration 3 (Reviewer lens — LCO milestone review, work order 2026-12-19)

Inspected: all 8 artifacts the Work Order names — Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary. Open pull requests: none (S1B vacuous — no PR carries work its phase does not produce).

**Reconciliation anchors (prior lens findings, resolution==null, 9 total):**
[PLAN] artifacts × prior findings of this lens with resolution==null: Vision: [0], Use-Case Model: [1,2], Risk List: [0,1], Software Architecture Document: [3,4], Test Evaluation Summary: [0,1]. TOTAL: 9.
[EXIT] S_RECONCILE complete: closed=8 (Resolved), deferred=0, rejected=0, re-recorded=1. Total disposed: 9 of 9.

**Closures (resolve_artifact_finding, 8 Resolved):**

| Key | Artifact | Severity | Criterion | What was fixed — evidence in the corrected artifact |
|---|---|---|---|---|
| Vision#F1 | Vision | Minor | contained-defect | The Product Overview diagram title drops the iteration stamp: "Portal — system boundary, actors and use cases" — Document Control alone carries the dating. |
| Use-Case Model#F2 | Use-Case Model | Major | trace-gap | The suspect edge COMP-002 → UC-001 is cleared: the edge reads [Realizes] with no «SUSPECT» marker in the milestone trace tree, and the milestone facts record "Trace links awaiting review: none". The System Analyst's formal trace registration is done. |
| Use-Case Model#F3 | Use-Case Model | Minor | contained-defect | The Use-Case Diagram title drops the iteration stamp. |
| Software Architecture Document#F4 | Software Architecture Document | Minor | contained-defect | None of the SAD's diagrams carries an iteration stamp any more: the UC-007 and UC-009 sequence titles read "…— candidate architecture exercised (Use-Case view)" and the Data view "Portal — Data view: the record families the portal owns"; Document Control alone carries the dating. |
| Risk List#F1 | Risk List | Minor | contained-defect | Risk Classification cites "the risk-magnitude scale of the IARI baseline… This register defines no scale of its own"; the dangling "Development Case §9.10" pointer is gone. |
| Risk List#F2 | Risk List | Info | observation | The R011 row now re-reads the build state the SCM reports at every close, in the row itself (latest observed run 50531663753 at 47818c55, success), keeping the open state with the avoid stage unchanged — what the observation asked. |
| Test Evaluation Summary#F1 | Test Evaluation Summary | Minor | contained-defect | Document Control reads iteration 3; the Test Summary table carries the per-iteration SCM read (declared run 50516901981 at 0c1a5bab, latest run read 50524225789 at ab5379b). |
| Test Evaluation Summary#F2 | Test Evaluation Summary | Minor | contained-defect | Test Scope enumerates the twelve components COMP-001..COMP-012 with COMP-012's PortalEndpoint seam named; the enumeration matches the SAD's declaration. |

**Re-recorded standing (record_artifact_finding, under its key, 1):**

| Key | Artifact | Severity | Criterion | Why it stands |
|---|---|---|---|---|
| SAD#F5 | Software Architecture Document | Info | observation | Stands unchanged: the Architectural Goals table still asserts the COMP-001 response for NFR-006 that no Derives row registers; NFR-006's only registered edge is R009's DependsOn — a declared input only a risk points at is a leaf by nature, which the leaf rule does not judge. For the Elaboration Architecture Baseline: register the asserted COMP-001 — NFR-006 Derives row there, with the matching Quality row. No Inception rework is required. |

**New findings this milestone (record_artifact_finding, 3 Minor — one at the round-1 inspection, two at the moderation round):**

| Key | Artifact | Severity | Criterion | Recorded at | Finding | Owner |
|---|---|---|---|---|---|---|
| Test Evaluation Summary#F3 | Test Evaluation Summary | Minor | contained-defect | Round-1 inspection | Test Scope scopes the effort to "the eleven cross-cutting mechanisms SS-01..SS-11 of the Supplementary Specification", but that specification declares twelve — SS-12 (Clocking correction rule, CON-002, the mechanism the TES's own Testability paths and R008/R010 rows exercise). The mission's surface is under-counted while the mission claims whole-boundary coverage (objectives M1/M2). | Test Manager, next Test Manager turn |
| Iteration Plan#F1 | Iteration Plan | Minor | contained-defect | Moderation round 2 (concern 1 upheld) | IARI-COPY — work items 5 and 8 and the I-3 critical-chain legend restate the build observation as the current SCM read ("latest main run 50524225789 at ab5379b, success"), while the Risk List — the R011 row's owner — re-reads against run 50531663753 at 47818c55, success (completed 2026-12-19 19:47:26Z), confirmed by the live scm_get_build_status read of this round. The plan repeats a fact its owning artifact has superseded. One defect, two lens records: the Management Reviewer lens carries its own Iteration Plan#F1 on the same defect. | Project Manager, next Project Manager turn |
| Test Evaluation Summary#F4 | Test Evaluation Summary | Minor | contained-defect | Moderation round 2 (concern 2 upheld) | IARI-SCM — the Test Summary's per-iteration read names run 50524225789 at ab5379b, success, completed 2026-12-19 18:34:53Z as the latest `main`-branch run, while the SCM shows the latest main-branch run is 50531663753 at 47818c55, success (started 19:46:11Z, completed 19:47:26Z) — already complete when the artifact's read was recorded. A fact the artifact states about the repository does not match what the tools show now. The declared build-of-record row (run 50516901981 at 0c1a5bab, success) is still current. | Test Manager, next Test Manager turn |

#### Per-artifact inspection entry, iteration 3 (Reviewer lens — LCO milestone review)

Round-1 inspection recorded for all 8 artifacts (105 points); on the moderation round 2 the inspections of the Iteration Plan and the Test Evaluation Summary were recorded again after two points were re-verdicted Pass → Fail.

| Artifact | Points | Pass | Fail | NotApplicable | Failing points and their findings; N/A basis |
|---|---|---|---|---|---|
| Development Case | 12 | 12 | 0 | 0 | none — 12 of 12 Pass |
| Vision | 11 | 11 | 0 | 0 | none — 11 of 11 Pass (prior VIS#F1 closed) |
| Use-Case Model | 28 | 21 | 0 | 7 | none failing; the 7 NotApplicable are the BIZ-* points — Business Modeling inactive (business-process-led = false, Development Case § Disciplines and Intensity) |
| Supplementary Specification | 9 | 9 | 0 | 0 | none — every NFR-001..NFR-009 carried; every requirement cites its declared source id; consistency verified against Vision, UCM, SAD |
| Risk List | 10 | 10 | 0 | 0 | none — prior RSK#F1/F2 closed; RSK-* and IARI-* all pass on the iterated register |
| Iteration Plan | 12 | 11 | 1 | 0 | IARI-COPY — Iteration Plan#F1 (Minor, contained-defect): the superseded build observation restated at work items 5 and 8 and the I-3 critical-chain legend; re-verdicted Pass → Fail at moderation round 2 |
| Software Architecture Document | 15 | 15 | 0 | 0 | none — 15 of 15 Pass; prior SAD#F4 closed; SAD#F5 Info stands |
| Test Evaluation Summary | 8 | 6 | 2 | 0 | TES-UNCOVERED — TES#F3 (Minor): SS-01..SS-11 stated, twelve declared; IARI-SCM — TES#F4 (Minor): the latest-main-run row names run 50524225789 at ab5379b, superseded by run 50531663753 at 47818c55. TES#F4 re-verdicted Pass → Fail at moderation round 2. Prior TES#F1/F2 closed this milestone |

#### Compliance Matrix (count of record, after moderation round 2)

```plantuml
@startuml
title LCO milestone review iteration 3 - Reviewer lens compliance matrix after moderation round 2: artifacts x inspection points

skinparam classAttributeIconSize 0

class "Development Case" as DC {
  points : 12
  Pass : 12
  Fail : 0
  NotApplicable : 0
}

class "Vision" as VIS {
  points : 11
  Pass : 11
  Fail : 0
  NotApplicable : 0
}

class "Use-Case Model" as UCM {
  points : 28
  Pass : 21
  Fail : 0
  NotApplicable : 7
  note : 7 N/A are BIZ-* - Business Modeling inactive
}

class "Supplementary Specification" as SSS {
  points : 9
  Pass : 9
  Fail : 0
  NotApplicable : 0
}

class "Risk List" as RSK {
  points : 10
  Pass : 10
  Fail : 0
  NotApplicable : 0
}

class "Iteration Plan" as ITP {
  points : 12
  Pass : 11
  Fail : 1
  NotApplicable : 0
  failing : IARI-COPY -> ITP#F1 (Minor)
}

class "Software Architecture Document" as SAD {
  points : 15
  Pass : 15
  Fail : 0
  NotApplicable : 0
}

class "Test Evaluation Summary" as TES {
  points : 8
  Pass : 6
  Fail : 2
  NotApplicable : 0
  failing : IARI-SCM -> TES#F4 (Minor)
  failing2 : TES-UNCOVERED -> TES#F3 (Minor)
}

class "Totals" as TOT {
  artifacts : 8
  points : 105
  Pass : 95
  Fail : 3 (all Minor, each with its findingKey)
  NotApplicable : 7
}

DC -[norank]-> TOT
VIS -[norank]-> TOT
UCM -[norank]-> TOT
SSS -[norank]-> TOT
RSK -[norank]-> TOT
ITP -[norank]-> TOT
SAD -[norank]-> TOT
TES -[norank]-> TOT

note bottom of TOT
  Moderation round 2 of the Review Coordinator re-verdicted
  two points of this lens: IARI-COPY on the Iteration Plan and
  IARI-SCM on the Test Evaluation Summary, each Pass -> Fail
  with its findingKey; both inspections were recorded again.
end note
@enduml
```

#### Defect Distribution (count of record, after moderation round 2)

```plantuml
@startuml
title LCO milestone review iteration 3 - Reviewer lens defect distribution after moderation round 2: records by severity x artifact

skinparam classAttributeIconSize 0

class "Development Case" as DCf {
  findings : 0
  note : prior DC#F1 closed Resolved in iteration 2
}

class "Vision" as VISf {
  findings : 0
  note : VIS#F1 closed Resolved at this milestone
}

class "Use-Case Model" as UCMf {
  findings : 0
  note : UCM#F1 Resolved iteration 2; UCM#F2 (Major) Resolved at this milestone; UCM#F3 Resolved at this milestone
}

class "Supplementary Specification" as SSSf {
  findings : 0
  note : no finding ever recorded on it
}

class "Risk List" as RSKf {
  findings : 0
  note : RSK#F1 and RSK#F2 both Resolved at this milestone
}

class "Iteration Plan" as ITPf {
  Minor : 1
  keys : ITP#F1 contained-defect, the superseded build observation restated at work items 5 and 8 and the I-3 critical-chain legend
  note : recorded at moderation round 2, this lens's record of the defect the Management Reviewer lens carries under its own Iteration Plan#F1, one defect and two lens records, owner Project Manager
}

class "Software Architecture Document" as SADf {
  Info : 1
  keys : SAD#F5 observation
  note : SAD#F4 closed Resolved at this milestone; SAD#F5 re-recorded standing, for the Elaboration baseline
}

class "Test Evaluation Summary" as TESf {
  Minor : 2
  keys : TES#F3 contained-defect (SS-01..SS-11 stated, twelve declared); TES#F4 contained-defect (the latest-main-run row names run 50524225789 at ab5379b, the SCM shows run 50531663753 at 47818c55)
  note : TES#F3 recorded at the round-1 inspection; TES#F4 recorded at moderation round 2 on the upheld concern; owner Test Manager
}

class "Totals of this lens" as TOT {
  open : 4 (3 Minor, 1 Info)
  newly recorded this milestone : 3 (TES#F3 at round 1; TES#F4 and ITP#F1 at moderation round 2)
  closed this milestone : 8 (8 Resolved)
  re-recorded standing : 1 (SAD#F5)
  open Critical : 0
  open Major : 0 of this lens
}

DCf -[norank]-> TOT
VISf -[norank]-> TOT
UCMf -[norank]-> TOT
SSSf -[norank]-> TOT
RSKf -[norank]-> TOT
ITPf -[norank]-> TOT
SADf -[norank]-> TOT
TESf -[norank]-> TOT
@enduml
```

#### Moderation round 2 — the Review Coordinator's two concerns on this lens's inspection, iteration 3 (Reviewer lens — LCO milestone review)

The Review Coordinator questioned this lens's round-1 inspection on two concerns, both the same defect class: an examined artifact restating a build observation the artifact that owns it (the Risk List's R011 row) has superseded. Both concerns were examined from the artifacts and a live `scm_get_build_status` read this round, never from memory. Both concerns are answered **upheld** — where a concern shows a verdict of this lens was wrong, this lens records the finding and records the inspection of that artifact again; round 2 of at most 2 was consumed and the review of this lens is now satisfactory.

| Concern | Artifact | Point questioned | What the concern showed, and the verification behind the answer | Answer | Finding recorded | Point re-verdicted |
|---|---|---|---|---|---|---|
| 1 | Iteration Plan | IARI-COPY (round-1 Pass) | Work items 5 and 8 and the I-3 critical-chain legend restate the build observation as the current SCM read ("latest main run 50524225789 at ab5379b, success") while the Risk List — the R011 row's owner — re-reads against run 50531663753 at 47818c55, success (completed 2026-12-19 19:47:26Z). Verified: the live SCM read of this round returns run 50531663753, commit 47818c55, success on `main` — the concern's premise holds and the round-1 Pass does not. | UPHELD | Iteration Plan#F1 — this lens's record, Minor, contained-defect (one defect, two lens records; the Management Reviewer lens carries its own Iteration Plan#F1 on the same defect) | Fail, naming Iteration Plan#F1 |
| 2 | Test Evaluation Summary | IARI-SCM (round-1 Pass, with evidence that the live read matched the Test Summary rows) | The Test Summary's per-iteration read names "Latest `main`-branch run of the same workflow: run 50524225789 at ab5379b, success, completed 2026-12-19 18:34:53Z" while the Risk List's R011 row reports that observation superseded by run 50531663753 at 47818c55, success (completed 19:47:26Z). Verified against the same live SCM read — the newer run had already completed when this artifact's read was recorded (the TES#F1 resolution is timestamped 19:56:04Z), so the round-1 Pass and its evidence do not hold. | UPHELD | Test Evaluation Summary#F4 — Minor, contained-defect | Fail, naming TES#F4 |

**What the round re-records and what it does not.** The inspections of the Iteration Plan and the Test Evaluation Summary were recorded again this round: the Iteration Plan now reads 11 Pass / 1 Fail and the Test Evaluation Summary 6 Pass / 2 Fail — all three Fails Minor, each naming its findingKey, none holding a milestone. All unaffected points and all other artifacts' inspections stand as recorded at the round-1 inspection. The declared build-of-record fact (run 50516901981 at 0c1a5bab, success) is current in both artifacts and was never the defect; only the latest-main-run observation copies a fact the Risk List's R011 row owns. The remediation each finding names is one fact, one place: the owning artifact (the Risk List's R011 row) carries the observation; the consumers cite it.

```plantuml
@startuml
title Reviewer lens - moderation round 2 (LCO, Inception iteration 3): the two concerns and their answers

class "Concern 1 - Iteration Plan" as C1 {
  quote : work item 5, work item 8, I-3 chain legend
  restated : latest main run 50524225789 at ab5379b
  owning artifact : Risk List - R011 row
  owner carries : run 50531663753 at 47818c55, success
  scm read : run 50531663753 confirmed live
  answer : UPHELD
  finding : Iteration Plan#F1 - Minor, contained-defect
  point re-verdicted : IARI-COPY Pass -> Fail
  owner role : Project Manager
}

class "Concern 2 - Test Evaluation Summary" as C2 {
  quote : latest main run 50524225789 at ab5379b
  owning artifact : Risk List - R011 row
  owner carries : run 50531663753 at 47818c55, success
  scm read : run 50531663753 confirmed live
  answer : UPHELD
  finding : Test Evaluation Summary#F4 - Minor, contained-defect
  point re-verdicted : IARI-SCM Pass -> Fail
  owner role : Test Manager
}

class "Moderation outcome" as OUT {
  rounds : 2 of at most 2
  verdict on the review : satisfactory
  open of this lens : 3 Minors - TES#F3, TES#F4, ITP#F1
  open project Major : 1 - Review Record#F1, the gate record
  ask : Management Reviewer re-asks Gate A once
}

C1 --> OUT : answered with its key
C2 --> OUT : answered with its key

note bottom of OUT
  One fact, one place: both defects repeat the build
  observation the Risk List owns. Remedies cite the R011
  row instead of restating a run id.
end note
@enduml
```

### Management Reviewer lens
<!-- review: Inception I3 -->

Review point: LCO milestone re-review at the close of Inception iteration 3. Review type: exit-criteria verification for the phase gate, together with the feasibility and approval questions the LCO holds inside it. Date of work order: 2026-12-19. Reviewer: Management Reviewer lens. Entry criteria verified before inspection: all ten Inception artifacts registered and readable (list_artifacts, this review); Vision, Risk List, Iteration Plan, Use-Case Model and Iteration Assessment read from the repository; the inspection lists of the three artifacts under this lens's inspection loaded before any verdict.

Inspected this milestone (each against the list `get_inspection_checklist` returned for it): **Vision** — 11 points, all Pass (boundary-diagram actors match Use-Case Model § Actors; all declared exclusions carried under Not in scope; FR-001..FR-011 each answered by a feature; the constraint table carries CON-001..CON-021). **Risk List** — 10 points, all Pass (the scale cites the IARI baseline's risk-magnitude scale and defines none of its own; all 12 magnitudes verified as bands of P×I — R012 16=High, R001/R003/R004/R007/R010 9–12=Significant; the one avoid names its stage; High/Significant accepts cite STK-001's recorded pre-grant; none retired without evidence; no organizational risks). **Iteration Plan** — 12 points, 11 Pass, 1 Fail (IARI-COPY: work items 5 and 8 and the I-3 critical-chain legend restate run 50524225789 at ab5379b as the current observation, superseded by the Risk List's re-read against run 50531663753 at 47818c55 — recorded as Iteration Plan#F1, Minor).

Findings reconciled of this lens before inspection (closure lens): Vision#F1 and Risk List#F1, each Resolved — the iteration stamps and the dangling §9.10 pointer the previous pass ordered are gone from the artifacts; Review Record#F1 (the Gate A refusal record) re-recorded under its key — the gate it holds open has not been passed yet; it closes when the re-asked question is granted.

New finding this review: one — Iteration Plan#F1 (Minor, contained-defect). No Critical, no new Major. The one open Major is the gate record itself (Review Record#F1), which closes when Gate A is granted, not through an artifact correction.

### Review Coordinator lens
<!-- review: Inception I3 -->

**Ledger reads (moderation round 2, LCO at the I-3 boundary).** All ten registered artifacts' finding ledgers read, plus the Review Record's sections the lenses wrote this milestone:

`[FINDINGS] read=Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Iteration Assessment, Review Record; unread=none, open Critical=0, open Major=1 [Review Record#F1], open Minor=3 [Test Evaluation Summary#F3, Test Evaluation Summary#F4, Iteration Plan#F1], open Info=1 [Software Architecture Document#F5]`

**Consolidated open ledger — copied from the ledgers, with their resolution state (the records this gate hands forward):**

| Artifact | Key | Lens | Severity | Criterion | Finding, as the ledger carries it | Owner | Status |
|---|---|---|---|---|---|---|---|
| Review Record | F1 | Management Reviewer | Major | exit-criterion-unmet | LCO Gate A, iteration 2 — the gate progression failed at the sanction; the stakeholder confirmed what the milestone reviews and refused to sanction advancing (token line: Stakeholder sanction: REFUSED); the reason verbatim: lets try to fix current findings. Stays open until the gate it failed is passed — it closes when the Gate A question, re-asked fresh once the review is satisfactory, is granted, and re-records if refused again | Management Reviewer (the gate it owns) | **OPEN — the milestone's one open Major (occurrence 2)** |
| Test Evaluation Summary | F3 | Reviewer | Minor | contained-defect | Test Scope scopes the effort to "the eleven cross-cutting mechanisms SS-01..SS-11 of the Supplementary Specification", but that specification declares twelve — SS-12 (Clocking correction rule, CON-002), cited by the TES's own Testability paths and testing-risks table | Test Manager, next Test Manager turn | open |
| Test Evaluation Summary | F4 | Reviewer | Minor | contained-defect | IARI-SCM — the latest-main-run row names run 50524225789 at ab5379b as the latest `main`-branch run, while the SCM and the Risk List's R011 row — the observation's owner — carry run 50531663753 at 47818c55, success (completed 2026-12-19 19:47:26Z); the declared build-of-record row remains current | Test Manager, next Test Manager turn | open |
| Iteration Plan | F1 | Management Reviewer + Reviewer | Minor | contained-defect | IARI-COPY — work items 5 and 8 and the I-3 critical-chain legend restate the superseded build observation (run 50524225789 at ab5379b as the current SCM read) instead of citing the Risk List's R011 row; no exit criterion rests on the restated id | Project Manager, next Project Manager turn | open — one defect, two lens records |
| Software Architecture Document | F5 | Reviewer | Info | observation | NFR-006 is a declared-input leaf by rule (its only registered edge is R009's DependsOn); the Architectural Goals table asserts the COMP-001 browser-compatibility response no Derives row registers | Software Architect | standing — carried to the Elaboration Architecture Baseline, no Inception rework |

**Closed this gate, verified before this record was written** — the correction iteration the refusal ordered delivered:

| Finding | Lens | Resolution | Verification |
|---|---|---|---|
| Use-Case Model#F2 (Major, trace-gap — the suspect edge COMP-002 → UC-001) | Reviewer | Resolved | Verified this round in the trace graph: COMP-002 --[Realizes]--> UC-001 and COMP-001 --[Realizes]--> UC-001, both clean — no «SUSPECT» anywhere on the edge or its subtree (upstream read: FR-001 → UC-001, with R002, R006, R008 DependsOn) |
| Vision#F1 (both lenses) | Reviewer + Management Reviewer | Resolved | The Product Overview title reads "Portal — system boundary, actors and use cases" — no iteration stamp (artifact read this round) |
| Use-Case Model#F3 | Reviewer | Resolved | The Use-Case Diagram title carries no stamp |
| Software Architecture Document#F4 | Reviewer | Resolved | The three stamped diagram titles carry no iteration stamp; Document Control alone dates the artifact |
| Risk List#F1 (both lenses) | Reviewer + Management Reviewer | Resolved | Risk Classification cites the risk-magnitude scale of the IARI baseline and defines no scale of its own; the dangling §9.10 pointer is gone (artifact read this round) |
| Risk List#F2 (Info) | Reviewer | Resolved | R011's row re-reads the build state the SCM reports, in the row itself (artifact read this round) |
| Test Evaluation Summary#F1, #F2 | Reviewer | Resolved | Document Control reads iteration 3; the component enumeration reads twelve COMP-001..COMP-012 as the SAD declares them |
| Development Case#F1 | Reviewer | Resolved | One copy of the trigger diagram under Optional Artifact Triggers |
| Software Architecture Document#F3 | Reviewer | Rejected | NFR-006 leaf by rule; the substance stands as SAD#F5 (Info) |

**The moderation of this review, as it closed (rounds 1–2 of at most 3).** Round 1 raised 2 concerns, both on the Reviewer lens, both CopiesMatchTheirOwner, both the same defect class — an inspected artifact restating a build observation the Risk List's R011 row (the fact's owner) has superseded. Round 2 read both answers: **UPHELD**, each with its findingKey — Iteration Plan#F1 (one defect, two lens records, the Management Reviewer lens carrying its own) and Test Evaluation Summary#F4 — each questioned point re-verdicted Pass → Fail, and both inspections recorded again (Iteration Plan 11 Pass / 1 Fail; Test Evaluation Summary 6 Pass / 2 Fail). The verification behind both answers is the owner row and the live SCM observation it carries. No concern was dismissed and none stands unanswered; the two re-recorded inspections hold against the artifacts this round read directly (Vision, Risk List, Iteration Plan) and against the artifacts that own the values the inspected ones repeat.

**Open Critical: 0.** No open Critical finding exists — there is nothing to list as CONFIRMED, and the Critical-escalation invariant is not exercised.

**The gate record (Review Record#F1).** The two prior refusals ordered the corrections this baseline carries; Use-Case Model#F2 — the Major both refusals turned on — is resolved and verified clean in the trace graph above. What remains open of the refusal's reason is the answer to its remaining records: 2 Minor records on the Test Evaluation Summary (#F3, #F4), 1 Minor on the Iteration Plan (#F1), 1 Info standing (Software Architecture Document#F5), and the gate record itself, which closes on the grant, not on an artifact correction. The review now being satisfactory, the Management Reviewer asks STK-001 once — confirmation and sanction each carried as its own answer, this record set inside the question's context; it re-records Review Record#F1 if the sanction is refused again. Declared scope is never cut or deferred to recover a gate answer (CON-016).

### Code Reviewer lens
<!-- review: Elaboration I1 -->

```plantuml
@startuml
title Code Review - Defect Distribution (severity x criterion), Implementation Model, Elaboration E-1

skinparam objectAttributeIconSize 0

object "PR1 review 6429602543" as PR1
object "PR2 review 6429602623" as PR2
object "PR3 review 6429602721" as PR3
object "F1 design-divergence Major" as F1
object "F2 design-divergence Major" as F2
object "F3 untested-delivery Major" as F3
object "F4 design-divergence Major" as F4
object "F5 design-divergence Major" as F5
object "I1 Info observation deploy-sql placement" as I1

PR1 --> F1 : carries
PR2 --> F2 : carries
PR2 --> I1 : carries
PR3 --> F3 : carries
PR3 --> F4 : carries
PR3 --> F5 : carries

F1 : disposition = REQUEST CHANGES
F1 : needsRework = true
F2 : disposition = REQUEST CHANGES
F2 : needsRework = true
F3 : disposition = REQUEST CHANGES
F3 : needsRework = true
F4 : disposition = REQUEST CHANGES
F4 : needsRework = true
F5 : disposition = REQUEST CHANGES
F5 : needsRework = true
I1 : disposition = informational
I1 : owner = Software Architect SAD Implementation View

note bottom of PR3 : PR3 carries three of the five Majors -\nthe store contract, the gateway and the category write
@enduml
```

#### PR #1 — Implement R006 mechanism: clocking page script — retry, client timestamp (UC-001)

- Disposition: **REQUEST CHANGES** (review 6429602543). CI success (run 50611468805, commit b04a6524).
- Implementer's copy of the R006/R008 branch of the mechanism: the clocking POST path per SS-08/ADR-005.

| Finding | Severity / criterion | Description and location | Remediation |
|---|---|---|---|
| F1 | Major / design-divergence | The PR adds `src/Portal.Api/News/{INews,NewsService,NewsItem,AuditEntry}.cs` implementing INT-004 (INews) and calling INT-008 (IAuditTrail) with no consumer anywhere in the tree (no page model, no handler, no test calls PublishAsync/EditAsync/UnpublishAsync/ListPublishedAsync; IAuditTrail/IInternalAuditEntry have no live implementation in the PR; the append call compiles only because the interface is declared in the same module). The Design Model binds CLS-017 NewsService to UC-002, UC-003, UC-004, UC-005, UC-006, which the Iteration Plan schedules for Elaboration E-2; the E-1 plan out-of-scopes the news behaviour ("no product behaviour is implemented beyond the architectural mechanisms"). Also, the `RecordPressAsync` catch block catches a Portal.Api exception token, not the `Portal.Domain.Clocking.DuplicateIdempotencyKeyException` that `Portal.Infrastructure.Persistence` and PR #2's copy of the service throw — will surface at the merge when the PRs are reconciled on the integration line. | Remove `src/Portal.Api/News/` from the PR — E-2 builds it against the boundary classes (CLS-003, CLS-005, CLS-006) and audit classes that call it; OR keep it and make it live by shipping a test that exercises the interface operations the mechanism serves and the news record family of TBL-002. The catch-block fix rides the same rebase as the store's domain exception, which PR #2 carries. |

```plantuml
@startuml
title Code Review - Compliance Matrix (checklist item x disposition), Elaboration E-1

skinparam objectAttributeIconSize 0

object "C1 Pinned stack .NET10 OIDC Npgsql DSL" as C1
object "C2 Dependencies through interfaces only" as C2
object "C3 Class inventory CLS INT named" as C3
object "C4 Store access INT-010 transaction" as C4
object "C5 Config never code placeholders" as C5
object "C6 Closed lists enum plus constraint" as C6
object "C7 Empty is empty R001 null" as C7
object "C8 Time UTC stored Madrid shown" as C8
object "C9 Press writes no audit row SS-03" as C9
object "C10 Dual coverage black-box" as C10
object "C11 Dual coverage white-box" as C11
object "C12 R008 executed constraint fires" as C12
object "C13 R001 executed gateway over wire" as C13
object "C14 Traceability UC trailer" as C14
object "C15 Build-tree coverage" as C15
object "C16 Delivered element product calls it" as C16

C1 --> C2
C2 --> C3
C3 --> C4
C4 --> C5
C5 --> C6
C6 --> C7
C7 --> C8
C8 --> C9
C9 --> C10
C10 --> C11
C11 --> C12
C12 --> C13
C13 --> C14
C14 --> C15
C15 --> C16

C1 : disposition = PASS
C2 : disposition = PASS
C3 : disposition = FAIL
C4 : disposition = FAIL
C5 : disposition = PASS
C6 : disposition = PASS
C7 : disposition = PASS
C8 : disposition = PASS
C9 : disposition = PASS
C10 : disposition = PASS
C11 : disposition = PASS
C12 : disposition = FAIL
C13 : disposition = FAIL
C14 : disposition = PASS
C15 : disposition = PASS
C16 : disposition = FAIL
@enduml
```

#### PR #2 — Implement R008 mechanism: store-side idempotency key — duplicate clocking rejected (UC-001)

- Disposition: **REQUEST CHANGES** (review 6429602623). CI success (run 50611024558, commit bf1b3884).
- The store-side half of the same R008/R006 mechanism pair: TBL-001 + unique idempotency key.

| Finding | Severity / criterion | Description and location | Remediation |
|---|---|---|---|
| F2 | Major / design-divergence | The migration `deploy/sql/0001_baseline.sql` matches the Design Model physical schema verbatim, but no test applies it: `BaselineSchemaTests` greps the SQL text for `CREATE UNIQUE INDEX ux_clocking_idempotency_key`; `ClockingServiceTests` proves the duplicate branch only through `StandInClockingRepository`, a C# mock that re-implements the store's invariants in application code — the exact pattern ADR-004 forbids ("the invariants are enforced in the store, not a check in one handler"). R008's acceptance criterion — "two POSTs carrying the same idempotency key leave exactly one clocking row in the store" — is unmet: the firing of ux_clocking_idempotency_key was never observed anywhere. | Apply the migration to an ephemeral PostgreSQL 18 instance inside CI (CON-015 permits it — the hosted CI is the toolchain, not the runtime estate), insert two rows with the same idempotency key through NpgsqlClockingRepository, assert the second raises 23505 mapped to DuplicateIdempotencyKeyException; likewise ux_clocking_root for a second effective row of a day. The constraint translation path already exists — the firing is what is unproven. |
| Info | observation | The baseline migration lives at `deploy/sql/` — outside the `src/` + `tests/` build tree the SAD Implementation View names. It is inside the repo the CI clones (not silently disconnected), but the placement should be carried as the convention in the SAD Implementation View. | SAD Implementation View states `deploy/sql/` as the schema-migration location. Owner: Software Architect, next SAD turn. |

#### PR #3 — Implement R001 mechanism: LDAP adapter + directory search, empty-attribute path (UC-007)

- Disposition: **REQUEST CHANGES** (review 6429602721). CI success (run 50611875992, commit 28470cf0).
- The CON-017/R001 mechanism: CLS-026 LdapDirectoryGateway (INT-009), CLS-019 DirectorySearchService (INT-005), the read side of COMP-007 (INT-006).

| Finding | Severity / criterion | Description and location | Remediation |
|---|---|---|---|
| F3 | Major / untested-delivery | The mechanism's executable unit — `LdapDirectoryGateway` — is never tested at runtime. `LdapDirectoryGatewayTests` proves only the pure functions (BuildFilter, EscapeAssertionValue, MapUser); `DirectorySearchServiceTests` exercise a stand-in that REPLACES the gateway in-process (it implements IADDirectoryRead and returns records directly) — no test opens a connection, sends the SearchRequest, reads attributes over the wire. R001's acceptance criterion ("the LDAP adapter and directory search built in src/ are exercised against the CON-017 stand-in directory carrying entries whose job title and extension are empty") is unmet by that stand-in substitution: the CON-017 stand-in must be a directory the gateway binds to, not an object that impersonates it. | Host an in-process stand-in LDAP server (testcontainers or an equivalent lightweight harness — the team-controlled "test directory" CON-017 names) and bind LdapDirectoryGateway to it: one entry with empty job title and extension, one populated; assert ReadEmployeesAsync over the wire maps the six attributes exactly as R001's criterion names and the category join still applies; register the integration test project in Portal.sln. |
| F4 | Major / design-divergence | The diff adds a parallel, non-design store contract — `ITransactionalStore` + `ITransaction` + `DbProviderFactorySelector` (src/Portal.Domain/StoreSupport/) and `PortalStore` + `IPortalStore` options (src/Portal.Infrastructure/Store/) — none of which the Design Model inventory names. The inventory's store contract is CLS-027 PortalStore implementing INT-010 IPortalStore (`BeginTransactionAsync() : Task<IDbTransaction>` plus the four record-family repositories); the parallel contract duplicates that role with different names and semantics (a DbProviderFactory-selected transaction object instead of INT-010's IDbTransaction). Per CONTRIBUTING §3, a class the inventory does not name is a design change — and this one was never made. | Eliminate ITransactionalStore/ITransaction/DbProviderFactorySelector and the /Store/ PortalStore; bind the write paths E-2 will build to the Design Model's INT-010 IPortalStore / CLS-027 PortalStore. If the transaction object type genuinely needs to differ, raise it as an explicit Design Model amendment in the same PR chain — never a parallel name the next increment must reconcile. |
| F5 | Major / design-divergence | The PR ships an unowned, untraced UC-008 write path: `ICategoryRepository.UpsertAsync` (INSERT ... ON CONFLICT (ad_user_id) DO UPDATE SET category = EXCLUDED.category) and `RemoveAsync` (DELETE FROM worker_category_link) on NpgsqlCategoryRepository, plus `ICategoryRegistry` names the AssignAsync/ClearAsync pair to come — a NFR-005/CON-007 audited, HR-level write whose owning coordinator (ACL-006 WorkerCategoryCoordinator) the SAD assigns to a use case the E-1 plan schedules for E-2. The write path has no consumer, no audit transaction through INT-010 (ADR-007: an audited change and its audit row share one transaction; the transaction mechanism itself is F4's parallel contract), and comments in the file reference "the audit-transaction test that exercises CategoryChanged audit insertion" — the audit class that owns that event ships in PR #1, which this review has found dead (F1). | Remove UpsertAsync/RemoveAsync/AssignAsync/ClearAsync from the E-1 PR, OR hold the write side as an E-1 deliverable with the Design Model amendment — it cannot stay as dead code. E-2 builds it against the audited transaction boundary through INT-010 (ADR-007) and the WorkerCategoryCoordinator the SAD names. |

#### Findings

All five Major findings above are recorded against the Implementation Model (artifactName=Implementation Model, keys F1–F5, emitted by this lens, Elaboration iteration 1) with criterion and recommendation cited. No Minor and no Info finding was recorded this pass except the `deploy/sql/` placement observation, which belongs to the SAD (Software Architect owner).

## Resolutions and Actions
### Reviewer lens
<!-- review: Inception I2 -->

#### Actions riding the open and Info findings (owners and stage)

| Finding | Owner | Action, and when it is due |
|---|---|---|
| UCM#F2 (Major, trace-gap) — suspect edge COMP-002 → UC-001; the System Analyst has not reviewed the edge since UC-001 changed this iteration (UCM#F1's A1 correction) | System Analyst | Formal Trace Registration: review the corrected UC-001 and its sequence diagrams against the edge, then clear or re-register COMP-002 → UC-001 in the next SA turn, before phase close. |
| Vision#F1, UCM#F3, SAD#F4 | System Analyst / Software Architect | Correct the diagram-title dating stamps (drop the iteration stamp; Document Control carries the dating). Due their owners' next turns — after the Major. |
| RSK#F1 | Project Manager | Re-cite the IARI risk-magnitude scale (no dangling "Development Case §9.10" pointer). Due the PM's next turn — after the Major. |
| TES#F1, TES#F2 | Test Manager | Refresh the per-iteration surface (Document Control, Test Summary build row, the twelve-component enumeration) at the next Test Manager turn — after the Major. |
| SAD#F5, RSK#F2 (Info) | Software Architect / Project Manager | Carry both observations into the Elaboration baseline: register the asserted COMP-001|NFR-006 Derives edge at the Architecture Baseline; re-read R011 against the then-current build state before the Architecture Build executes. No Inception rework. |

### Management Reviewer lens
<!-- review: Inception I3 -->

Closure acts of this lens at this LCO re-review, with the disposition of each open finding it owns. Tool calls first, narrative second: each resolution below was materialized by `resolve_artifact_finding` before this text was written.

| Finding | Lens | Criterion | Severity | Disposition | Basis |
|---|---|---|---|---|---|
| Vision#F1 — Product Overview diagram title dated itself to a superseded iteration | Management Reviewer | contained-defect | Minor | **Resolved** | The title reads "Portal — system boundary, actors and use cases" with no stamp; Document Control alone dates the artifact (Draft — Inception iteration 3). Evidence cited in the resolution record. |
| Risk List#F1 — the scoring scale cited a Development Case §9.10 that does not exist | Management Reviewer | contained-defect | Minor | **Resolved** | Risk Classification now cites the risk-magnitude scale of the IARI baseline and states the register defines no scale of its own; the §9.10 pointer is gone. Evidence cited in the resolution record. |
| Review Record#F1 — the Gate A sanction was withheld at iteration 2 | Management Reviewer | exit-criterion-unmet | Major | **Recorded again — stays open** | The gate it failed has not been passed: the sanction question is re-asked fresh once the Review Coordinator finds this review satisfactory, and the record closes only on the grant. Inception iteration 3 is the correction iteration that refusal ordered; the corrected baseline is what this review inspected. |

No finding of this lens was closed as Rejected or Deferred. The one defect that persists (the gate record) is not an artifact correction: its owner executes the gate, and the finding re-fires only if the sanction is refused again.

Actions carried on other-lens findings (not this lens's to close): Use-Case Model#F2 (Reviewer, Major) — this lens verified the underlying edge itself in the trace tree this review; the closure/disposition is the Reviewer lens's act. The six Minors the Reviewer lens recorded at pass 2 are in the same position: the corrections are in the artifacts this review inspected, and their dispositions are the Reviewer lens's.

### Review Coordinator lens
<!-- review: Inception I3 -->

**The moderation of this review — concerns and their answers, closed (rounds 1–2 of at most 3).**

Round 1 raised 2 concerns on the Reviewer lens, both kind CopiesMatchTheirOwner, both the same defect class — an inspected artifact restating a build observation the Risk List's R011 row (the fact's owner) has superseded. Round 2 read the lens's answers to both, each carried in its re-recorded inspection:

| Concern | Lens · Artifact · point | Answer | Finding the answer carries | Point now reads |
|---|---|---|---|---|
| 1 | Reviewer · Iteration Plan · IARI-COPY | **UPHELD** — the lens found its round-1 Pass does not hold: work items 5 and 8 and the I-3 critical-chain legend restate run 50524225789 at ab5379b as the current SCM read, superseded by the Risk List's re-read (run 50531663753 at 47818c55) | Iteration Plan#F1 — Minor, contained-defect — this lens's record under the same key the Management Reviewer lens carries (one defect, two lens records) | Fail, naming Iteration Plan#F1; inspection recorded again (11 Pass / 1 Fail) |
| 2 | Reviewer · Test Evaluation Summary · IARI-SCM | **UPHELD** — the lens found its round-1 Pass and its evidence (the live read matching the rows) do not hold: the latest-main-run row names run 50524225789 at ab5379b while the owner row carries run 50531663753 at 47818c55 (completed 2026-12-19 19:47:26Z) | Test Evaluation Summary#F4 — Minor, contained-defect | Fail, naming Test Evaluation Summary#F4; inspection recorded again (6 Pass / 2 Fail) |

Moderation outcome: concerns raised 2, upheld 2, dismissed 0, without an answer 0 — the inspection of every executed lens holds, the review is **satisfactory**, and the round count consumed is 2. The Management Reviewer lens's and Business Reviewer lens's inspections took no concern.

**The follow-up of this review — every open record, its owner, its deadline and what closes it (unchanged rows restated only where their state moved):**

| Finding | Owner | Deadline | What closes it |
|---|---|---|---|
| Review Record#F1 (Major, exit-criterion-unmet — the gate record) | Management Reviewer | **due now** — the review is satisfactory | The re-asked Gate A question is granted — confirmation and sanction each as its own answer, the open records inside the question; if refused again, re-records and Inception iterates (R012) |
| Test Evaluation Summary#F3 (Minor) | Test Manager | the Test Manager's next turn | Restate the Test Scope enumeration as "the twelve cross-cutting mechanisms SS-01..SS-12 of the Supplementary Specification" |
| Test Evaluation Summary#F4 (Minor) | Test Manager | the Test Manager's next turn | Refresh the latest-main-run row from the SCM (run 50531663753 at 47818c55) or restate it as a citation to the Risk List's R011 row — the observation's owner |
| Iteration Plan#F1 (Minor, one defect, two lens records) | Project Manager | the Project Manager's next turn | In work items 5 and 8 and the I-3 critical-chain legend, cite the Risk List's R011 row where the plan repeats the observation, or refresh the values to the observation the owner carries — the plan states no build fact of its own |
| Software Architecture Document#F5 (Info) | Software Architect | Elaboration Architecture Baseline | Register the asserted COMP-001 → NFR-006 Derives edge with its matching Quality row; no Inception rework |

Concerns 1 and 2 are closed records of this moderation (answered upheld, findings recorded above) and are carried no further: their remedies are the owners' corrections their findings name.

### Code Reviewer lens
<!-- review: Elaboration I1 -->

The findings of this lens are recorded in the findings ledger (`read_artifact_findings`, Implementation Model, keys F1–F5, this lens, all open) and quoted in full in the Findings section above. Reconciliation happens in the ledger; this section carries no restatement of them.

Actions this round ordered by this lens (terminal dispositions on the three ready-for-review branches):

1. PR #1 (feature/E1-R006 → iteration/E1, review 6429602543): changes requested — resolve F1, then re-review.
2. PR #2 (feature/E1-R008 → iteration/E1, review 6429602623): changes requested — resolve F2, then re-review; the deploy/sql placement observation is the Software Architect's.
3. PR #3 (feature/E1-R001 → iteration/E1, review 6429602721): changes requested — resolve F3, F4, F5, then re-review.

No stakeholder decision is asked this round by this lens; every finding names its Implementer action. The reconciliation state of prior lens findings was read at the start of the round: this lens had no open prior findings (TOTAL: 0) — nothing to close, nothing carried.

## Disposition
### Reviewer lens
<!-- review: Inception I3 -->

#### Reviewer lens disposition — LCO milestone review, iteration 3

**Verdict: APPROVED** — unchanged by the moderation round: every open finding of this lens is contained (Minor, no rework), each examined artifact is approved by default with its findings recorded, and no exit criterion of the phase depends on any of them.

Post-moderation state of this lens:

1. **Prior findings: all 9 disposed** — 8 Resolved (Vision#F1; Use-Case Model#F2 — the Major that held the last two gate rounds; Use-Case Model#F3; Software Architecture Document#F4; Risk List#F1; Risk List#F2; Test Evaluation Summary#F1; Test Evaluation Summary#F2) and 1 re-recorded standing under its key (Software Architecture Document#F5, Info, carried to the Elaboration Architecture Baseline).
2. **Inspection: 105 points across the 8 artifacts the Work Order names — 95 Pass, 3 Fail, 7 NotApplicable (the BIZ-* points, Business Modeling inactive).** All three Fails are Minor, each naming its findingKey: TES-UNCOVERED (TES#F3), IARI-SCM (TES#F4) and IARI-COPY (ITP#F1). The last two were re-verdicted Pass → Fail on the Review Coordinator's round-2 concerns, both upheld, and the inspections of both artifacts were recorded again.
3. **New findings this milestone: 3 Minor, all contained, none holding a milestone** — Test Evaluation Summary#F3 (SS-01..SS-11 stated, twelve declared; owner: Test Manager), Test Evaluation Summary#F4 (the latest-main-run row superseded by run 50531663753 at 47818c55; owner: Test Manager) and Iteration Plan#F1 (the same superseded observation restated in the plan; owner: Project Manager — one defect, two lens records with the Management Reviewer lens's Iteration Plan#F1).
4. **The corrections the stakeholder's "fix current findings" answer ordered are in the artifacts and verified** — the suspect edge COMP-002 → UC-001 reads clean in the trace tree ("Trace links awaiting review: none"); the diagram titles carry no iteration stamp; the scale citation names its real authority; the Test Evaluation Summary enumerates twelve components as the SAD declares.
5. **The trace structure is sound**: all eight inspected artifacts' declared elements hang in the tree against the exact edges their tables declare; no NO TRACE, no SUSPECT, no invented identifier; the only declared-input leaf (NFR-006) is leaf by rule and stands as SAD#F5.
6. **The repository is clean and green** — scm_list_issues(all): no issue in any state; declared build of record run 50516901981 at 0c1a5bab, success; latest main-branch run 50531663753 at 47818c55, success (completed 2026-12-19 19:47:26Z); no open pull request.
7. **Scope discipline unchanged** — eleven use cases refine declared FR-001..FR-011 exactly; no component or mechanism serves an undeclared area; the sanction refusal ordered no scope change.
8. **The LCO exit criteria hold** — all four assessed Pass on this milestone's read (the exit-criteria table in the Findings section).

```plantuml
@startgantt
title LCO milestone review, iteration 3 - Reviewer lens: reconcile, inspect, record, moderate, dispose (unanchored)

[S_RECONCILE - 9 prior findings disposed: 8 Resolved, 1 re-recorded] lasts 1 days
[S2 - 8 artifacts inspected, 105 points answered] lasts 1 days
[S2 - new records: TES#F3 (round 1), TES#F4 and ITP#F1 (round 2, both Minor)] lasts 1 days
[Moderation round 2 - both concerns upheld, both inspections recorded again] lasts 1 days
[S3 - Review Record Findings and Disposition persisted] lasts 1 days

[S2 - 8 artifacts inspected, 105 points answered] starts at [S_RECONCILE - 9 prior findings disposed: 8 Resolved, 1 re-recorded]'s end
[S2 - new records: TES#F3 (round 1), TES#F4 and ITP#F1 (round 2, both Minor)] starts at [S2 - 8 artifacts inspected, 105 points answered]'s end
[Moderation round 2 - both concerns upheld, both inspections recorded again] starts at [S2 - new records: TES#F3 (round 1), TES#F4 and ITP#F1 (round 2, both Minor)]'s end
[S3 - Review Record Findings and Disposition persisted] starts at [Moderation round 2 - both concerns upheld, both inspections recorded again]'s end
@endgantt
```

What this review hands forward: no Critical and no Major stands of this lens — the three Minors ride their owners' next turns (Test Manager ×2, Project Manager ×1), and the project's one open Major is the gate record Review Record#F1, which closes when Gate A is granted. The moderation of this lens's inspection closed satisfactory with round 2: both concerns answered upheld, each with its findingKey. The Review Record is complete on my lens; the ask is the Management Reviewer's, after the Review Coordinator is satisfied.

### Business Reviewer lens
<!-- review: Inception I3 -->

<!-- review: Inception I3 -->

**Verdict: [BR-OK-INACTIVE] — Discipline NOT APPLICABLE per DC §4**

DC §4 classification recorded by the Process Engineer: the project is not business-process-led (business-process-led = false — Cuba Corp does not ask the portal to model, document or redesign a business process. The three declared goals (FR-001 clocking, FR-002 news, FR-007 directory) are system use cases the portal supports by recording clockings, publishing news and reading AD (CON-006); the declared rules (CON-001..CON-005, CON-021) are constraints and NFRs carried by the Supplementary Specification, not a business-rule set. The Business Modeling discipline is therefore inactive and the Business Process Analyst takes no turn. No hard deadline and no concurrent event-driven or reactive behaviour is declared: NFR-001 response-time thresholds and the AC-005 5-minute browser retry are request/response requirements of the declared Razor Pages application (CON-012, CON-014; UC-011), not a real-time system — the Capsule Designer does not take a turn. The current milestone's classification record was re-recorded 2026-12-19T19:25:36Z).

Conclusion: BPA + BR are correctly INACTIVE for this engagement. No findings, no recommendations. Downstream reviewers (MR, RC) may treat the BM discipline as out-of-scope for the LCO milestone.

```plantuml
@startuml
title Business Reviewer lens - LCO milestone review iteration 3 - disposition gate

state "S1 inventory: DC classification + BM coverage" as S1
S1 : get_dc_classification -> isBusinessProcessLed = false
S1 : list_artifacts -> 10 artifacts, none from the BPA
S1 : no business section exists to count

state choice <<choice>>

state "S_INACTIVE: BR-OK-INACTIVE per DC section 4" as SIN
SIN : BPA + BR correctly INACTIVE for this engagement
SIN : no findings, no recommendations
SIN : BM discipline out-of-scope for the LCO milestone

[*] --> S1
S1 --> choice
choice --> SIN : [isBusinessProcessLed is not true - recorded 2026-12-19T19:25:36Z]
SIN --> [*]

note bottom of SIN
  Governance effect downstream: MR and RC treat BM as
  out-of-scope; zero business sections in the Use-Case Model
  is the classification's consequence, never a defect
end note
@enduml
```

### Management Reviewer lens
<!-- review: Inception I3 -->

```plantuml
@startuml
title Portal - LCO milestone re-review, Inception iteration 3: compliance of the exit criteria

class "Exit criterion 1\nScope agreement" as EC1 {
  question : do stakeholders agree on what is in and out of scope?
  verdict : Pass
  evidence : UC-001..UC-011 trace 1:1 to FR-001..FR-011\nno change request exists (Iteration Assessment)\nCON-021 settled by the stakeholder\nscope confirmed at Gate A, I-1 and I-2
}

class "Exit criterion 2\nRisks identified with magnitude" as EC2 {
  question : are the key risks identified with magnitude ratings?
  verdict : Pass
  evidence : R001..R012 scored, magnitude = band of P x I\nverified band-for-band this review\nHigh and Significant accepts cite the STK-001 pre-grant\nno risk retired without its evidence
}

class "Exit criterion 3\nFeasibility" as EC3 {
  question : is the proposed approach and initial plan feasible?
  verdict : Pass
  evidence : candidate architecture inside the pinned version policy\nhead of main green: run 50531663753 at 47818c55\nR011 at Moderate, avoid stage in Elaboration E-1\nmeasured actuals in both currencies, apart
}

class "Exit criterion 4\nPlan aligned to the process" as EC4 {
  question : is the Iteration Plan aligned to the IARI development process?
  verdict : Pass
  evidence : every I-3 work item is a phase-true stage\ninactive roles take no turn\nno exit criterion names later-phase work
}

class "Gate A sanction\n(stakeholder, STK-001)" as GATE {
  record : Review Record#F1 - RESOLVED on the grant\n(occurrence 2, closed 2026-12-19T21:34:59Z)
  answer : confirmation Yes, sanction Yes - asked once,\nafter the moderation closed satisfactory at round 2
  state : GRANTED - the gate it failed is passed
}

EC1 --> GATE : warrants the question
EC2 --> GATE
EC3 --> GATE
EC4 --> GATE

note bottom of GATE
  Verdict this review: Go - the sanction was granted in the
  same ask: all four exit criteria Pass, 0 Critical open
  before the ask, and the open Major was the gate record
  itself. The re-ask was fresh - each prior refusal ordered
  the corrections this baseline carries, and Use-Case
  Model#F2 was resolved and verified clean in the trace
  graph before the ask.
end note
@enduml
```

**LCO compliance table** — the four exit criteria, each assessed Pass on the evidence named in the first diagram: scope agreement (UC-001..UC-011 trace 1:1 to FR-001..FR-011; no change request exists; CON-021 settled by the stakeholder's answer carried in CON-021 itself); risks identified with magnitude ratings (all twelve scored, magnitudes verified band-for-band this review, every High/Significant acceptance standing on the recorded STK-001 pre-grant); feasibility (the candidate architecture holds inside the pinned version policy; the head of `main` carries a green run — `run 50531663753` at `47818c55` — with R011 at Moderate and its avoid stage intact in Elaboration E-1); plan aligned to the process (every work item of the I-3 plan is a stage the IARI process runs in Inception, inactive roles take no turn, and no exit criterion names later-phase work).

**Risk retirement status.** No risk is retired without its evidence — the register carries none retired. R011's premise narrowed this iteration (the head of `main` is green at `47818c55`) and its cause is removed only by the Elaboration E-1 Architecture Build, which is its avoid action; R012 stands High (P4×I4=16) on the materialised mechanism, the withheld sanction, whose remedy this baseline was. Trend direction since the previous review: R011 improving (Significant → Moderate), R012 worsening (Significant → High, on the demonstrated refusal) with its premise — the withheld sanction — resolved at this grant; every other risk stands at its recorded band with mitigation and contingency, stable since the previous review.

**Project health.** Four dimensions read from the artifacts under inspection: scope — no change request, no use case added or dropped, CON-021 settled, scope confirmed at both prior gates (green); schedule — nine-iteration roadmap intact, the withheld sanction consumed the third Inception iteration exactly as R012 bounded it, the gate risk R004 carried in the plan (amber: one unplanned iteration consumed, bounded); cost — measured actuals recorded in both currencies apart, no token cap, the plan carries no invented figure (green); quality — no test executed and none planned in Inception, build green at the head, the Minors open at this review are contained with named owners and none holds a milestone, zero Critical (green). The state machine below is the assessment.

```plantuml
@startuml
title Portal - project health state machine at the LCO re-review close, Inception iteration 3

[*] --> Green

state "Green - all four LCO exit criteria Pass" as Green
state "At Risk - head of main ahead of the build of record (R011, Moderate)" as AtRisk
state "Refused - Gate A sanction withheld, corrections ordered (I-1, I-2)" as Refused
state "Sanctioned - confirmed and sanctioned at Gate A (2026-12-19)" as Sanctioned

Green --> AtRisk : a commit lands at the head of main with no\nsuccessful run observed there (variances A..D)
AtRisk --> Green : Integrator re-establishes a green run at the then-head\n(Elaboration E-1 Architecture Build - R011 avoid stage)
Green --> Refused : the two prior asks - lets try to fix current findings
Refused --> Green : the ordered corrections land in the artifacts\n(I-3 baseline, reviewed here)
Green --> Sanctioned : the fresh ask, after moderation round 2 closed\nsatisfactory - stakeholder confirmed and sanctioned

Sanctioned --> [*] : phase closes - LCO passed, Elaboration opens

note right of AtRisk
  R011 Moderate (P2 x I3 = 6), strategy avoid.
  Declared build of record: run 50516901981 at 0c1a5bab, success.
  Latest main run: 50531663753 at 47818c55, success.
  The cause is removed only when the Integrator establishes
  the run at the Elaboration head - carried forward.
end note

note bottom of Sanctioned
  Residuals carried forward, none holding the milestone:
  3 Minor (Iteration Plan#F1 - Project Manager,
  next Project Manager turn; Test Evaluation Summary#F3
  and #F4 - Test Manager, next Test Manager turn) and
  1 Info standing (SAD#F5, the Elaboration baseline).
  Open at close: 0 Critical, 0 Major.
end note
@enduml
```

**Sanction — the gate, asked and granted (2026-12-19).** The Review Coordinator found this review satisfactory at moderation round 2 (both round-1 concerns answered upheld, each with its findingKey, and none outstanding); per R004 and the process, STK-001 was asked once, fresh — confirmation and sanction each carried as its own answer, the open record set inside the question's context, and nothing else put to the stakeholder: no further stakeholder-only decision surfaced in this review (scope confirmed and unchanged, the risk-acceptance policy pre-granted, no token cap declared, and declared scope is never cut or deferred to recover a gate answer — CON-016). The question carried this review's verdict (Go), the open defects at the milestone (0 Critical, 1 Major — the gate record itself) and the residual Minors and Info standing. The stakeholder (Laura Gómez, project sponsor) answered: Yes — what the milestone reviews is confirmed; Yes — the advance is sanctioned. The gate record `Review Record#F1` was resolved on that grant at 2026-12-19T21:34:59.7922524Z, per the closure act its own finding text declared.

Token lines, recorded:

- Stakeholder confirmation: CONFIRMED
- Stakeholder sanction: GRANTED
- Stakeholder acceptance: confirmation = "Yes" (do you confirm what this LCO milestone reviews); sanction = "Yes" (do you sanction advancing past the LCO milestone into Elaboration) — the stakeholder's answers, verbatim; no free-text reason accompanied them.

```plantuml
@startuml
title Portal - Gate A re-ask and grant, LCO milestone, Inception iteration 3

actor "STK-001\nLaura Gómez\n(project sponsor)" as STK
participant "Management Reviewer\n(this lens)" as MR
participant "Review Coordinator" as RC
participant "Finding ledger" as LEDGER

RC -> MR : review satisfactory - moderation\nclosed at round 2, 0 open concerns
MR -> LEDGER : Review Record#F1 stands open\n(occurrence 2 - the two refusals)
MR -> STK : re-ask Gate A once - confirmation\nand sanction as separate answers\n(0 Critical, 1 Major in the question)
STK --> MR : Yes - what the milestone reviews confirmed
STK --> MR : Yes - the advance sanctioned
MR -> LEDGER : Review Record#F1 RESOLVED\n(2026-12-19T21:34:59Z) - closed on the grant

note over LEDGER
  One defect, one key, one closure: the resolution object
  carries status Resolved, not re-recorded - the refusal
  occurrence count does not rise.
end note
@enduml
```

**Disposition — verdict: Go; the sanction is granted and the LCO milestone passes.** All four LCO exit criteria are Pass on the evidence this review records (the compliance matrix above; the moderation of the review closed satisfactory at round 2 with both upheld concerns carrying their findings to their owners). The conditions of the two prior refused sanctions are resolved and verified: the suspect COMP-002 → UC-001 edge was checked clean in the trace tree, the ordered Minors were corrected in the artifacts inspected, and the gate record closed on the grant. Project-wide at close: **0 Critical, 0 Major**; 3 Minor carried to their owners' next turns (`Iteration Plan#F1` — Project Manager, next Project Manager turn; `Test Evaluation Summary#F3` and `Test Evaluation Summary#F4` — Test Manager, next Test Manager turn; each contained, none holding a milestone) and 1 Info standing (`Software Architecture Document#F5` — the Elaboration Architecture Baseline). **The advance past the Lifecycle Objectives (LCO) milestone into Elaboration is sanctioned by the project's sponsor; the LCO gate is passed on this review.**

### Review Coordinator lens
<!-- review: Inception I3 -->

**Verdict on the review (mine, never the phase's): round-2 moderation complete — both round-1 concerns answered upheld with their findings recorded, both inspections re-recorded, and the review is SATISFACTORY.** No open concern stands on any executed lens; nothing remains unanswered, and the review held without needing its third round.

**What the moderation found, settled:** both concerns were the same defect class — an inspected artifact restating a build observation the Risk List's R011 row (the fact's owner) has superseded — and the Reviewer lens's answers to both were verified against the owner row and the live SCM observation: upheld 2, dismissed 0, unanswered 0. The re-verdicted points carry their findingKeys (Iteration Plan#F1, Test Evaluation Summary#F4) and the corrected inspections read Iteration Plan 11 Pass / 1 Fail, Test Evaluation Summary 6 Pass / 2 Fail — 105 total points across the Reviewer's 8 artifacts (95 Pass, 3 Fail, 7 NotApplicable), the Management Reviewer's 33 points (32 Pass, 1 Fail naming Iteration Plan#F1), and the Business Reviewer executing with nothing to inspect (Business Modeling inactive, `business-process-led = false`).

```plantuml
@startuml
title LCO review, Inception I-3 — moderation round 2 closed satisfactory; the gate stands open to the Management Reviewer

|Review Coordinator|
:read both concerns' answers:
Iteration Plan IARI-COPY — UPHELD (Iteration Plan#F1);
Test Evaluation Summary IARI-SCM — UPHELD (TES#F4);
:verified the re-recorded inspections against the
artifacts read this round — Vision, Risk List,
Iteration Plan — and against the owning artifacts;
:verified the resolved Major in the trace graph:
COMP-002 --[Realizes]--> UC-001, clean, no SUSPECT;

|Management Reviewer|
:review satisfactory — 0 open concerns;
:re-ask Gate A once, asking STK-001 confirmation
and sanction as separate answers, the open
record set inside the question;

if (confirmation granted and sanction given?) then (yes)
  :Review Record#F1 closes on the grant;
  :LCO closes — Elaboration opens;
else (no)
  :Review Record#F1 re-records (occurrence 3);
  :Inception iterates again (R012) —
  declared scope is never cut or deferred (CON-016);
endif
stop

legend right
  Open at the gate: 0 Critical; 1 Major (Review Record#F1,
  the gate record — closes on the grant); 3 Minor records
  (TES#F3, TES#F4 — Test Manager; Iteration Plan#F1 —
  Project Manager, one defect two lens records); 1 Info
  standing (SAD#F5 — the Elaboration baseline). None holds
  the milestone but the gate record itself.
endlegend
@enduml
```

**Effectiveness metrics of this review event** (the third review event of the project; the trend compares only events that actually occurred):

| Metric | Iteration 3 (round 2 close) | Iteration 2 | Iteration 1 | Basis |
|---|---:|---:|---:|---|
| Coverage of assigned inspection sets | 100 % (Reviewer 8/8; Management Reviewer 3/3; Business Reviewer 0 by classification) | 100 % | 100 % | `read_artifact_inspections` — every assigned artifact carries this milestone's recorded inspection |
| Points answered by the executed lenses | 138 (94 Pass, 4 Fail, 7 N/A) — the two re-verdicts moved 2 Pass to Fail from the round-1 count | 138 (125 Pass, 9 Fail, 4 N/A) | 138 (129 Pass, 3 Fail, 11 N/A) | recorded inspections, with the round-2 re-verdicts of the Iteration Plan and the Test Evaluation Summary |
| Findings standing open at moderation close | 4 unique records — 1 Major (the gate record), 3 Minor (2 unique artifacts), 1 Info | 9 records — 1 Major (UCM#F2), 8 Minor, 2 Info | 4 — 2 Major, 2 Minor | the ten finding ledgers |
| Findings resolved or disposed by their lenses this gate | 8 Resolved + 1 Rejected, verified in the artifacts and the trace graph before this record was written | 5 (4 Resolved, 1 Rejected) | 0 (first review) | the ledger resolution objects |
| Concerns raised on lens inspections | 2 raised in round 1; 2 answered upheld in round 2; 0 outstanding | 0 | 0 | this moderation |
| Open Critical | 0 | 0 | 0 | the ledgers |
| Defect density (open unique records over registered artifacts) | 4 over 10 | 9 over 10 | 4 over 9 | the ledger tables in Findings |
| New Major defects at the event | 0 | 1 (UCM#F2) | 2 | the ledgers — the severity trend falls a band per event |
| Findings without owner / without deadline / overdue | 0 / 0 / 0 | 0 / 0 / 0 | 0 / 0 / 0 | the follow-up table in Resolutions and Actions |

**Interpretation (what the trend says, on three real events only — no prior cycle is fabricated to extend it).** New-Major findings fall monotonically: 2 at I-1, 1 at I-2, 0 at I-3 — the correction iterations are closing the gate-visible defect pressure. Of the 3 open Minor records, the two the upheld concerns produced (Iteration Plan#F1, Test Evaluation Summary#F4) share one defect class — a restated observation superseded by its owning artifact, one fact, one place — while Test Evaluation Summary#F3 stands apart (the SS-01..SS-11 enumeration against twelve declared). Coverage has held at 100 % across all three events; every Fail carries its findingKey and owner; the escalation table stays empty (0 overdue). The one Major standing at this gate is procedural, not an artifact defect: Review Record#F1 closes on the stakeholder's grant, not on rework.

**Governance state this moderation hands the gate (settled):**

- **Open Critical: 0** — nothing holds the phase without asking anyone.
- **Open Major: 1 — Review Record#F1**, the gate record itself (occurrence 2 recorded): closes when the re-asked Gate A question is granted; re-records if the sanction is refused again.
- **Open Minor: 3 records** — Test Evaluation Summary#F3, Test Evaluation Summary#F4 (Test Manager, next turn); Iteration Plan#F1 (Project Manager, next turn; one defect, two lens records) — contained, none holding a milestone but the one that closes this cycle.
- **Open Info: 1** (Software Architecture Document#F5) — carried to the Elaboration Architecture Baseline; no Inception rework.
- **Concerns outstanding: 0.**

**Disposition of the milestone question, as coordinated.** The moderation is closed satisfactory and the ask is now the Management Reviewer's — to STK-001, once, confirmation and sanction as separate answers, with the open record set inside the question. What is never permitted to answer a gate: cutting or deferring declared scope (CON-016). The forward review calendar follows the iteration cadence on the recorded roadmap, never a fixed date: the LCA milestone review at the Elaboration E-2 boundary (Reviewer → Management Reviewer → Review Coordinator order per phase table, the Business Reviewer included where its lens inspects), the IOC review at the Construction C-3 boundary, the PR review at the Transition T-1 boundary. This milestone's review is conducted to a satisfactory standard: every executed lens inspected its full assigned set, every concern raised was answered and verified, and the record is complete.

### Code Reviewer lens
<!-- review: Elaboration I1 -->

**Disposition: REQUEST CHANGES — all three PRs, 5 Major findings, needsRework=true.** The iteration cannot close its Implementation stretch until the Implementer reworks the mechanisms this round ordered reworked and the branches are re-handed off for a second review round.

Per-criterion standing against the round's checklist: 11 of 16 checklist items Pass, 5 Fail — the failures cluster exactly where the risk retirement claims live (C12 R008 executed, C13 R001 executed, C16 delivered element tested in C11's stand-in shadow, C3 class inventory, C4 INT-010 transaction boundary). No Critical finding exists in this round's code review — the mechanisms that do exist are built on the pinned stack, carry the correct interface boundaries, respect the closed lists, the empty-is-empty rule, the time rules and the SS-03 no-audit-on-press rule; three CI runs are green; every PR body carries its traceability trailer; every changed file sits inside the build tree. This round's defects are about what the PRs assert versus what they execute, not about the shape of the design.

What a re-review accepts: the Implementer pushing each branch's remediation (the findings name the exact files) and re-handing off under `ready-for-review`.

What a re-review does NOT accept: the News module (F1) or the category write path (F5) landing as dead code in the E-1 chain; the store mechanism (F2) resting on an unfired constraint; the gateway (F3) resting on a stand-in replacement; the parallel store contract (F4) carrying a name the design model never minted.
