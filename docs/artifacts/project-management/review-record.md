## Document Control
### Reviewer lens
<!-- review: Inception I2 -->

- Phase: Inception
- Status: Draft — LCO milestone review, Inception iteration 2 (Reviewer lens complete)
- Milestone Target: Lifecycle Objectives (LCO) — iteration 1's refusal ordered this iteration's corrections; the gate question is asked again, once, after a satisfactory review
- Lens: Reviewer, Project Management discipline — Work Order 2026-12-19
- Inspected set: 8 artifacts — Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary
- Prior-lens findings reconciled at the gate: 4 of 4 closed Resolved (Development Case#F1, Use-Case Model#F1, Software Architecture Document#F1, #F2) — iteration 1's holding Majors are corrected in the artifacts and closed by this lens; no Critical exists
- New state of this lens at this milestone: 2 Major trace findings (Use-Case Model#F2; Software Architecture Document#F4 — see Findings), 6 Minor, 2 Info, and 1 finding withdrawn on re-assessment (SAD#F3, Rejected under the phase leaf rule)

### Management Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

- Phase: Inception
- Status: LCO milestone review, Inception iteration 1, cycle 1 — Gate A asked once and answered; verdict recorded
- Milestone Target: Lifecycle Objectives (LCO) — not achieved: sanction REFUSED at Gate A; Inception iterates
- Lens: Management Reviewer, Project Management discipline — Work Order 2026-12-19
- Inspected set at this milestone: Vision, Risk List, Iteration Plan — 33/33 inspection points Pass
- Gate A: STK-001 confirmation CONFIRMED (scope acceptance: Yes); sanction REFUSED (advance into Elaboration: No) — no reason given, none recorded
- Disposition: Recommendation to advance — NO, under the refused sanction; basis and diagrams in Disposition

### Review Coordinator lens
<!-- review: Inception I1 -->

- Phase: Inception
- Status: Draft — LCO milestone review, Inception iteration 1, round-1 moderation complete
- Milestone Target: Lifecycle Objectives (LCO) — not achieved; the sanction question is not yet asked
- Lens: Review Coordinator, Project Management discipline — Work Order 2026-12-19
- Moderation round: 1 of at most 3 — this block holds only this milestone's coordination

## Review Scope and Criteria
### Reviewer lens
<!-- review: Inception I1 -->

**Milestone:** LCO — Inception iteration 1. **Lens:** Reviewer, technical lens (Work Order 2026-12-19). **Phase:** Inception, cycle 1.

**Dispositions summary by artifact** (inspection verdicts: Pass / Fail / NotApplicable per point):

| Artifact | Points | Pass | Fail | N/A | Findings |
|---|---|---|---|---|---|
| Development Case | 12 | 12 | 0 | 0 | DC#F1 Minor (duplicate diagram) |
| Vision | 11 | 11 | 0 | 0 | none |
| Use-Case Model | 28 | 18 | 1 | 9 | UCM#F1 Minor (UC-001 activity diagram) |
| Supplementary Specification | 8... see below | | | | none |
| Supplementary Specification (28-pt UCM list minus 20 BIZ points) | 9-point list | 8 | 0 | 1 | none |
| Risk List | 10 | 10 | 0 | 0 | none |
| Iteration Plan | 12 | 12 | 0 | 0 | 30-edge line predates R011 (not a finding) |
| Software Architecture Document | 15 | 12 | 2 | 1 | SAD#F1 Major, SAD#F2 Major |
| Test Evaluation Summary | 8 | 8 | 0 | 0 | none |

**Review criteria applied:** each artifact's inspection list as recorded via `get_inspection_checklist` — answered point by point, with criterion-backed findings. The severity is the criterion's: two `consumed-defect`/`trace-gap` Majors hold the gate (rework before any role consumes the artifact; the milestone is not sanctioned while open); two `contained-defect` Minors are recorded without rework demand.

**Feasibility lens (Inception LCO):** declared scope is feasible — the eleven use cases traced 1:1 to FR-001..FR-011, closed value lists settled (CON-021 settled by the stakeholder), the fixed CON-019 design, the CON-017 stand-in strategy, no data migration risk, build environment stood up (green build at the head of main, run 50516901981).

**Open PRs:** none (verified `scm_list_pull_requests` — empty).

**Trace tree:** 66 Business roots, 190 nodes; no «SUSPECT» edges; the two NO TRACE leaves (NFR-002, NFR-007) are exactly the SAD#F2 finding target, and I verified the declared Traceability rows of the UCM and the Risk List against the tree (all carried).

### Management Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

**Milestone:** LCO — Inception iteration 1. **Review point:** Lifecycle Milestone — exit criteria, not iteration completion. **Lens:** Management Reviewer; the Project Approval Review is held inside this milestone as the sanction question, never verified earlier.

**Inspections recorded** (each point of the artifact's inspection list answered from the artifact, the declared input, the trace tree and the tool results):

| Artifact | Points | Pass | Fail | NotApplicable | Findings of this lens |
|---|---|---|---|---|---|
| Vision | 11 | 11 | 0 | 0 | none |
| Risk List | 10 | 10 | 0 | 0 | none |
| Iteration Plan | 12 | 12 | 0 | 0 | none |

Thirty-three points, thirty-three Pass, zero failing points, zero findings. Full point-by-point evidence is in the recorded inspections; the disposition below states what the four LCO criteria rest on.

**LCO exit criteria as assessed by this lens:** scope agreement — Pass; risk identification and answering — Pass; feasibility of approach and initial plan — Pass; plan is process-true under the IARI DEVELOPMENT PROCESS — Pass. Basis in Disposition.

### Review Coordinator lens
<!-- review: Inception I1 -->

**Milestone:** LCO — Inception iteration 1, round-1 moderation of the recorded inspections. **Lens:** Review Coordinator.

**Lens participation in this review** (as the Work Order states it, authoritative): Technical/Reviewer **EXECUTED**; Business/BusinessReviewer **EXECUTED**; Management/ManagementReviewer **EXECUTED**. A lens that did not execute would be recorded as INACTIVE — did not evaluate this review; none is.

**Inspection coverage in this review** (as the Work Order states it, authoritative):

| Lens | Coverage | Artifacts |
|---|---|---|
| Technical/Reviewer | 8 of its 8 artifacts | Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary |
| Business/BusinessReviewer | Nothing to inspect | — (Business Modeling inactive per Development Case: business-process-led = false) |
| Management/ManagementReviewer | 3 of its 3 artifacts | Vision, Risk List, Iteration Plan |
| Review Coordinator (this lens) | 0 of 10 upserts before this block | Reviews the lenses; records no inspection, records no finding |

**The review process this project runs** — review types and their triggering activities, the framework this milestone instantiated. The Project Approval Review (scope feasibility against Vision and Risk List) and the Project Planning Review (Development Case tailoring and Iteration Plan feasibility) are held inside the LCO milestone review — never as separate events, never as work items another role holds. The diagram is the calendar and the process specification; prose carries only what it cannot.

```plantuml
@startuml
title Portal — review process framework and calendar: the LCO milestone review at the I-1 iteration boundary (unanchored)

start
:Iteration I-1 artifacts complete and inspected —
entry criterion: artifacts in target state,
lenses assigned and briefed, checklists distributed;
:LCO milestone review opens at the iteration boundary
(Project Approval and Project Planning reviews held
inside the milestone — never as separate events);
partition "Lens sequence, in Review Record order" {
  :Reviewer — technical lens
  inspects 8 of 8 artifacts its Work Order names;
  :Business Reviewer — EXECUTED
  nothing to inspect (Business Modeling inactive
  per Development Case: business-process-led = false);
  :Management Reviewer
  inspects 3 of 3: Vision, Risk List, Iteration Plan;
}
:Finding ledger consolidated from every artifact
before moderation (one read per artifact);
#PaleGreen:Review Coordinator moderation — round 1 of 3:
each recorded verdict read against its artifact
and against the artifacts that declare its elements;
if (a verdict does not hold against its artifact?) then (yes)
  :concern raised to the lens that inspected it,
  quoting the artifact verbatim — the lens answers,
  called at most twice;
else (no)
endif
if (round raised no unanswered concern?) then (yes)
  :Management Reviewer asks STK-001 once at Gate A —
  confirm the LCO and sanction advancing (human gate
  risk R004, days of queue time, never a forecast);
  if (sanction given?) then (yes)
    :requiresIteration = false recorded;
  else (no)
    :another Inception iteration —
    declared scope never cut;
    stop
  endif
else (no)
  :round 2: the lenses answer,
  moderation repeats;
  stop
endif
:LCO closes — Elaboration opens;
:calendar continues — one milestone review per phase exit,
driven by iteration closes: LCA at the E-2 boundary,
IOC at the C-3 boundary, PR at the T-1 boundary;
stop
@enduml
```

**Review criteria applied:** each lens answered its artifact's inspection checklist point by point (the lists as `get_inspection_checklist` returns them — no lens writes its own); the finding ledger was consolidated from the artifacts themselves before moderation, a finding open unless it carries a resolution; this round verified every recorded verdict against the artifact text and the trace tree. **Effectiveness metrics of this review event — its first of the project, current metrics only; no prior review event exists to trend against:**

| Metric | Value | Basis |
|---|---|---|
| Review coverage (registered artifacts formally inspected) | 9 of 9 registered project artifacts = 100 % | 8 inspected by the Reviewer, 3 by the Management Reviewer, 3 inspected by both, 1 (Test Evaluation Summary) by the Reviewer alone; the Review Record itself is the review's output |
| Findings raised | 4 (2 Major, 2 Minor, 0 Critical) | the consolidated [FINDINGS] line of this round |
| Open at round-1 close | 4 — `Software Architecture Document#F1` (Major), `Software Architecture Document#F2` (Major), `Development Case#F1` (Minor), `Use-Case Model#F1` (Minor) | `read_artifact_findings`, resolutions null |
| Concerns raised on lens inspections (round 1) | 0 | every verdict read held; the two consolidation notes in Findings are narrative corrections, not verdict defeats |
| Defect density | 2 Major per Major-bearing SAD (2/15 points failed); 4 findings across 9 artifacts | inspections + artifact reads |
| Trend data | none — first review event | trend analysis begins with the second review |

**Review schedule alignment:** the LCO milestone review ran at the I-1 iteration boundary with the Iteration Plan's work item 15; Gate A (work item 16, bounded by R004) is the sanction question the Management Reviewer holds until this review is satisfactory. The forward calendar follows the iteration cadence on the recorded roadmap: LCA review at the Elaboration E-2 boundary, IOC review at the Construction C-3 boundary, PR review at the Transition T-1 boundary — each opens when the phase's iteration closes, never on a fixed date.

## Findings
### Reviewer lens
<!-- review: Inception I1 -->

Four findings recorded this milestone:

| # | Artifact | Criterion | Severity | Finding | Recommendation |
|---|---|---|---|---|---|
| F1 | Development Case | `contained-defect` | Minor | The PlantUML diagram "Portal — optional artifact triggers and discipline activation" is embedded verbatim twice (under "Disciplines and Intensity" and under "Optional Artifact Triggers") — one fact in two places; a future one-sided edit of a trigger evaluation would leave the artifact self-contradictory. | Keep the copy under "Optional Artifact Triggers" and reference it from "Disciplines and Intensity" instead of re-embedding. |
| F1 | Use-Case Model | `contained-defect` | Minor | The UC-001 activity diagram omits alternative A1 (employee already has a complete pair today — button reflects the completed day, new press refused) which the flow text states; diagram and text disagree. | Add the A1 branch to the UC-001 activity diagram: if a complete pair exists today, the portal refuses a second press (CON-001) and no clocking is stored. |
| F1 | Software Architecture Document | `consumed-defect` | Major | The UC-001 sequence diagram shows every ordinary clocking press appending an audit record with "who, when, previous value, reason", and the Process View states the clocking transaction as "clocking + its audit row". This contradicts NFR-003 / SS-03: the audited events are news publish, edit, unpublish, worker-category change and HR clocking correction or insertion — the employee's own press is not one, and only corrections keep a previous value and a reason. The Designer realizes UC-001 from this sequence and would build an audit write onto the 1-second clocking path (NFR-001). | Remove the audit append from the ordinary-press path and the Process View transaction note; the stored clocking row already carries who (sAMAccountName) and when (client timestamp in UTC). Keep the append-only audit insert only on the correction/insertion path (UC-011) and the news/category paths, citing SS-03 as the audited-event authority. |
| F2 | Software Architecture Document | `trace-gap` | Major | Two declared requirements are untraced: NFR-002 and NFR-007 carry NO TRACE in the tree. The SAD's own Architectural Goals table names the architectural response for each (COMP-011 for NFR-002 — one application process backed by the one PostgreSQL instance on the estate; the deployment topology for NFR-007) but registers neither in the document's Traceability table. | Register the edge the document asserts: add the row COMP-011 | NFR-002 | Derives to the Traceability table. For NFR-007, whose carrier is the deployment topology, state the realization on the row the table can carry (against the Portal application element of the Deployment View) — either way the gap stops being silent and the Elaboration baseline inherits a deliberate decision. |

**Inspection compliance matrix** (points × verdicts, from the inspections recorded at this milestone):

```plantuml
@startuml
title LCO review - inspection compliance: artifacts x inspection-list points

skinparam classAttributeIconSize 0

class "Development Case" as DC {
  points : 12
  Pass : 12
  Fail : 0
  NotApplicable : 0
  verdict : Points pass
  note : defect F1 Minor stands where no list point fails
}
class "Vision" as VIS {
  points : 11
  Pass : 11
  Fail : 0
  NotApplicable : 0
  verdict : Pass
}
class "Use-Case Model" as UCM {
  points : 28
  Pass : 18
  Fail : 1
  NotApplicable : 9
  failedPoints : UCM-DIAGRAM
}
class "Supplementary Specification" as SSS {
  points : 9
  Pass : 8
  Fail : 0
  NotApplicable : 1
  naPoint : SSP-VERIFIABLE (Elaboration gate)
}
class "Risk List" as RSK {
  points : 10
  Pass : 10
  Fail : 0
  NotApplicable : 0
  verdict : Pass
}
class "Iteration Plan" as ITP {
  points : 12
  Pass : 12
  Fail : 0
  NotApplicable : 0
  verdict : Pass
}
class "Software Architecture Document" as SAD {
  points : 15
  Pass : 12
  Fail : 2
  NotApplicable : 1
  failedPoints : IARI-COPY, IARI-TRACE
}
class "Test Evaluation Summary" as TES {
  points : 8
  Pass : 8
  Fail : 0
  NotApplicable : 0
  verdict : Pass
}

note bottom of SAD
  F1 Major consumed-defect on IARI-COPY:
  false audit row on the ordinary clocking press.
  F2 Major trace-gap on IARI-TRACE:
  NFR-002 and NFR-007 unregistered.
end note

note bottom of UCM
  F1 Minor contained-defect on UCM-DIAGRAM:
  the UC-001 activity diagram omits alternative A1.
end note
@enduml
```

**Defect distribution** (severity × artifact):

```plantuml
@startuml
title LCO review - defect distribution: severity x artifact

skinparam classAttributeIconSize 0

class "Development Case\n[Minor x1]" as DC {
  findings : F1
  F1_criteria : contained-defect
  F1_subject : duplicate trigger-activation diagram embedded twice
  severity : Minor
  rework : no
}
class "Use-Case Model\n[Minor x1]" as UCM {
  findings : F1
  F1_criteria : contained-defect
  F1_subject : UC-001 activity diagram omits alternative A1
  severity : Minor
  rework : no
}
class "Software Architecture Document\n[Major x2]" as SAD {
  findings : F1, F2
  F1_criteria : consumed-defect
  F1_subject : audit row with previous value and reason on the ordinary press
  F1_severity : Major
  F1_rework : yes
  F2_criteria : trace-gap
  F2_subject : NFR-002 and NFR-007 unregistered in the Traceability table
  F2_severity : Major
  F2_rework : yes
}
class "Vision [0 findings]" as VIS {
  findings : none
}
class "Supplementary Specification [0 findings]" as SSS {
  findings : none
}
class "Risk List [0 findings]" as RSK {
  findings : none
}
class "Iteration Plan [0 findings]" as ITP {
  findings : none
}
class "Test Evaluation Summary [0 findings]" as TES {
  findings : none
}

DC -[norank]-> UCM
UCM -[norank]-> SAD

note bottom of SAD
  Four findings total: 2 Major, 2 Minor.
  The two Major findings hold the LCO gate:
  the artifact is reworked before any role
  consumes it again; the milestone is not
  sanctioned while they are open.
  F1 blocks the Designer's Design Model and
  F2 must close before the Elaboration
  architecture baseline inherits the tree.
end note
@enduml
```

#### Development Case
Inspection recorded: 12/12 points Pass. The document is deltas-only over the IARI baseline (no roster, no catalog, no matrix restated); the canonical intensity matrix is confirmed unchanged with no self-granted deviation; the inactivity declarations are lawful (Business Modeling on `business-process-led = false`, Capsule Designer on `real-time-system = false`, Discovery correctly not declared); all six OPTIONAL triggers carry their NOT-TRIGGERED project fact; ownership and the CORE+OPTIONAL universe are intact; tools are referenced by path and owner; measures name their decision and reader; every tailoring decision carries its rationale. Finding F1 (Minor, duplicate diagram) stands as recorded — it is the only defect, and no inspection-list point fails on it.

#### Vision
Inspection recorded: 11/11 points Pass. Problem/who/objective all stated; STK-001..STK-004 carried; the full exclusion list verbatim; all 21 constraints; every FR answered by a feature; every feature consistent with the constraints; actors match the Use-Case Model. No finding.

#### Use-Case Model
Inspection recorded: 27 Pass/NotApplicable, 1 Fail (UCM-DIAGRAM on finding F1, Minor). Trace tree verified: UC-001..UC-011 refine FR-001..FR-011, all carried; no phantom use case; no cross-cutting mechanism as a use case (SS-01..SS-11 hold them); three specifications complete (trigger/pre/post, alternatives, step sizes 3–9). One diagram-text disagreement recorded.

#### Supplementary Specification
Inspection recorded: 8 Pass, 1 NotApplicable (SSP-VERIFIABLE is phase-gated to Elaboration). All nine declared NFRs carried; every requirement cites its declared item; contents consistent with the Vision and the Use-Case Model (audit-event table, CSV contract, closed lists); no open question left (CON-021 settled). No finding.

#### Risk List
Inspection recorded: 10/10 points Pass. All 11 risks scored on the IARI scale with correct magnitude bands; every open risk carries strategy, owner, mitigation and contingency; no High/Significant acceptance without the pre-grant citation; the R011 DependsOn edge is in the tree; the Iteration Plan's "R001..R010 / 30 edges" line predates R011 (raised at iteration close — reaches the plan only at Elaboration planning, never a finding against the plan).

#### Iteration Plan
Inspection recorded: 12/12 points Pass. Work items 1..16 map one-to-one to the IARI Inception process stages; the eight outlined use cases stay in scope; AC-001..AC-005 cited with deferral to named iterations; exit criteria kept apart from the declared ACs; no spend figure, no human units, no calendar dates; both mandatory diagrams present; the four human gates bounded by R004.

#### Software Architecture Document
Inspection recorded: 12 Pass, 2 Fail (IARI-COPY, IARI-TRACE on findings F1 and F2, both Major), 1 NotApplicable (SAD-PROCESS phase-gated). The eleven-component decomposition maps each component to an area of change behind declared High-volatility use cases; ten interfaces bound the components; ADR-001..ADR-008 each carry context, alternatives and consequences; the technology baseline holds exactly the declared pins; the Deployment View keeps Keycloak inside the corporate network (CON-014) with no cloud node. The two Major findings above hold this artifact's approval.

#### Test Evaluation Summary
Inspection recorded: 8/8 points Pass. Repository facts verified against the SCM tools at review time: no issue in any state; the Integrator's declared build (run 50516470407, commit 7737fb2f) is success, and the latest run at the head of main (run 50516901981, commit 0c1a5bab) is also success — the R011 stale-green premise is materially superseded without contradicting anything the summary claims. The summary claims no result for behaviour that does not exist and binds every declared item to an evidence source.

### Management Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

**No management-lens finding was recorded this milestone.** [PLAN] management artifacts with NEW defects: none — TOTAL defects: 0. [EXIT] S3 complete: records emitted=0, LCO verdict=Conditional (Recommendation to advance).

The four questions the exit criteria turn on, each verified where it was answered:

1. **Scope agreement** — the Vision carries the declared exclusion list verbatim under Not in scope and all 21 constraints (CON-001..CON-021); UC-001..UC-011 refine FR-001..FR-011 one-to-one and the trace tree carries every declared row; the one open question of the cycle, whether news categories are a closed list, is settled — CON-021 records the stakeholder's answer in the artifact.
2. **Risk identification with magnitude, not concerns** — R001..R011 all carry IARI probability and impact with their magnitude read off the exposure band; every accepted risk of Significant magnitude cites the pre-granted acceptance policy of STK-001 and the class it falls in, so no acceptance rides on the Project Manager's authority alone; R011's avoid names the stage, role and phase that removes the cause. No risk mechanism needs a development organization of people; no risk was claimed retired without the artifact or result that removes it.
3. **Feasibility** — the Iteration Assessment records the four phase objectives with criteria evidence; the one honest gap is the build state: the declared successful run stands at an earlier commit than the head of main. The Risk List carries that gap as R011 (Significant, avoid) whose remedy stage is the Integrator's first work in Elaboration, before anything rests on it; no declared requirement or constraint is touched. Declared scope was never cut or deferred — the assessment says so and the plan's allocation table shows no use case dropped.
4. **The plan against the IARI DEVELOPMENT PROCESS** — all 16 Inception work items are stages this process runs in this phase, each owned by its role; Resources shows the roles at work only where the process runs them (Requirements Specifier and the construction-era design and test roles carry no Inception turn; no role added to recover slip); no work item is sized in a unit this system does not measure; no spend figure predates the first phase close; the two currencies are reported apart, never summed; the four human gates are bounded in R004, a risk, never a forecast.

**Findings of other lenses are not restated here.** The SAD's two findings (SAD#F1, SAD#F2) and the two Minors on the Development Case and the Use-Case Model are the Reviewer lens's record with their own owners and criteria; the NFR-002 and NFR-007 no-trace state is owned by SAD#F2 and is not recorded again from this lens — one defect, one finding.

### Review Coordinator lens
<!-- review: Inception I1 -->

**Consolidated finding ledger of this milestone** — copied verbatim from the artifacts' finding records (`read_artifact_findings`, resolutions null); a finding is the lens's record, not mine; I count and track it.

| Artifact | Key | Severity | Criterion | Finding verbatim | Lens that recorded it | Owner to correct | Deadline |
|---|---|---|---|---|---|---|---|
| Software Architecture Document | F1 | Major | `consumed-defect` | The UC-001 sequence diagram shows every ordinary clocking press appending an audit record with 'who, when, previous value, reason', and the Process View states the clocking transaction as 'clocking + its audit row'. This contradicts NFR-003 and SS-03: the audited events are publish, edit, unpublish, worker-category change, and clocking correction or insertion by HR — the employee's own press is not one, and only corrections keep a previous value and a reason. The Designer realizes UC-001 from this sequence and would build an audit write onto the 1-second clocking path. | Reviewer | Software Architect | Before any role consumes the SAD again |
| Software Architecture Document | F2 | Major | `trace-gap` | Two declared requirements are untraced: NFR-002 (extended-hours availability) and NFR-007 (internal-network-only access). The SAD's own Architectural Goals table names the architectural response for each — COMP-011 for NFR-002 (one application process backed by the one PostgreSQL instance on the estate) and the deployment topology for NFR-007 — but neither appears in the document's Traceability table, so the trace tree carries both as NO TRACE. A requirement nothing derives from is silent at every later realization check. | Reviewer | Software Architect | Before any role consumes the SAD again |
| Development Case | F1 | Minor | `contained-defect` | The same PlantUML diagram ("Portal — optional artifact triggers and discipline activation") is embedded twice verbatim: once under "Disciplines and Intensity" and once under "Optional Artifact Triggers". One fact stated in two places; a future trigger re-evaluation edited in only one copy would leave the artifact self-contradictory. | Reviewer | Process Engineer | Next Process Engineer turn (after Major) |
| Use-Case Model | F1 | Minor | `contained-defect` | The UC-001 activity diagram does not show alternative A1 (employee already has a complete pair today — button reflects the completed day, a new press is refused). The text of A1 and the diagram disagree: UCM-DIAGRAM requires the diagram to show the same alternatives and exceptions as the text. | Reviewer | System Analyst | Next System Analyst turn (after Major) |

**Round-1 counts line of this review:** [FINDINGS] read=Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Iteration Assessment, Review Record, unread=none, open Critical=0, open Major=2; open Minor=2 (Development Case#F1, Use-Case Model#F1). **No open Critical exists — nothing to list as CONFIRMED**; the milestone's holding findings are the two Majors above, which hold the gate while open. Management Reviewer findings: none on its three inspected artifacts. Business Reviewer findings: none (nothing to inspect).

**Findings' premise verified at the source this round:** the trace-tree projection (66 Business roots, 190 nodes) shows NFR-002 and NFR-007 as its only two «NO TRACE» entries — the gap `Software Architecture Document#F2` records is real in the tree, not only in the document's table.

**Reviewers' inspection compliance, as recorded** (points × verdicts per lens per artifact — no lens inspection unanswered):

```plantuml
@startuml
title LCO review, round-1 moderation — inspection compliance: artifacts x inspection-list points

skinparam classAttributeIconSize 0

class "Development Case" as DC {
  Reviewer : 12 Pass / 0 Fail / 0 N/A
  holds : yes — 1 Minor stands (DC#F1)
}
class "Vision" as VIS {
  Reviewer : 11 Pass / 0 Fail / 0 N/A
  ManagementReviewer : 11 Pass / 0 Fail / 0 N/A
  holds : yes
}
class "Use-Case Model" as UCM {
  Reviewer : 18 Pass / 1 Fail / 9 N/A
  holds : yes — Fail UCM-DIAGRAM carries UCM#F1
}
class "Supplementary Specification" as SSS {
  Reviewer : 8 Pass / 0 Fail / 1 N/A
  N : SSP-VERIFIABLE — phase-gated to Elaboration
  holds : yes
}
class "Risk List" as RSK {
  Reviewer : 10 Pass / 0 Fail / 0 N/A
  ManagementReviewer : 10 Pass / 0 Fail / 0 N/A
  holds : yes
}
class "Iteration Plan" as ITP {
  Reviewer : 12 Pass / 0 Fail / 0 N/A
  ManagementReviewer : 12 Pass / 0 Fail / 0 N/A
  holds : yes
}
class "Software Architecture Document" as SAD {
  Reviewer : 12 Pass / 2 Fail / 1 N/A
  N : SAD-PROCESS — phase-gated to Elaboration
  holds : yes — Fail IARI-COPY carries SAD#F1,
  Fail IARI-TRACE carries SAD#F2
}
class "Test Evaluation Summary" as TES {
  Reviewer : 8 Pass / 0 Fail / 0 N/A
  holds : yes
}

note bottom of SAD
  The two Major findings hold the gate:
  rework before any role consumes the SAD again;
  the milestone is not sanctioned while open.
end note
@enduml
```

**Two consolidation notes for the lenses' next pass** (narrative corrections, not point verdicts — they defeat no verdict and raise no concern):
1. The Reviewer lens's Disposition line "105 inspection points answered (94 Pass, 3 Fail, 10 NotApplicable)" states the total correctly but the split incorrectly: the recorded inspections of its eight artifacts total 105 points = 91 Pass (12+11+18+8+10+12+12+8) + 3 Fail (1 UCM, 2 SAD) + 11 NotApplicable (9 UCM, 1 SS, 1 SAD). The per-artifact tables and the recorded inspections are the count of truth; the narrative line is corrected to them.
2. The Reviewer lens's Test Evaluation Summary evidence observed the SCM build state at review time — run 50516901981 on commit `0c1a5bab` green at the head of `main`. That observation supersedes risk R011's stale-green premise materially without contradicting anything the Test Evaluation Summary claims; the registered avoid stage (the Integrator re-runs the build at the head of `main` as the first work of Elaboration) stands regardless and is unchanged.

## Resolutions and Actions
### Reviewer lens
<!-- review: Inception I1 -->

**Prior findings of this lens:** none existed (`read_artifact_findings` returned the empty set at review entry) — there was nothing to close, defer or re-record; S_RECONCILE closed zero findings.

**Findings recorded this milestone and their owners:**

| Finding | Key | Severity | Owner to correct | By when |
|---|---|---|---|---:|
| Duplicate trigger-activation diagram | Development Case#F1 | Minor | Process Engineer | Next Process Engineer turn (after Major) |
| UC-001 activity diagram omits A1 | Use-Case Model#F1 | Minor | System Analyst | Next System Analyst turn (after Major) |
| False audit row on the ordinary clocking press | Software Architecture Document#F1 | Major | Software Architect | Before any role consumes the SAD again |
| NFR-002 and NFR-007 unregistered | Software Architecture Document#F2 | Major | Software Architect | Before any role consumes the SAD again |

**Actions:**
1. **Software Architect** — correct the SAD for both Major findings: remove the audit append from the ordinary-press path (cite SS-03 as the audited-event authority; the stored clocking row already carries who and when) and register the two untraced declared requirements in the Traceability table. The Design Model must not be realized from the false sequence until F1 is closed.
2. **System Analyst** — add the A1 branch to the UC-001 activity diagram (Elaboration E-1 specification turn or a correction before it).
3. **Process Engineer** — remove the duplicate diagram from the Development Case at its next turn.
4. **Reviewer** — closes each of these four findings via `resolve_artifact_finding` in the review cycle where the defect is addressed; a defect that still stands at the next milestone review is re-recorded under its findingKey and stays open.

**No Critical findings:** the milestone question can be asked once the two Major findings are corrected — no stakeholder escalation is required; the two Minors do not hold the gate.

### Management Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

**Gate A — the ask, run once, run complete.** As the state machine required, this lens asked STK-001 (Laura Gómez, project sponsor and sole sanctioning authority) once, after the Review Coordinator found the review satisfactory and with the leaning and every open Major inside the question — no pre-filled sanction, no recommendation attached. The three answers arrived: (1) scope and objectives acceptance — **Yes**; (2) sanction to advance past the LCO into Elaboration, knowing the verdict was Conditional with 0 Critical and 2 Major open — **No**; (3) free-text for the team — none given. The sanction is captured, not flagged; no condition, limit or prohibition was stated with either answer, and none is recorded. What the refusal starts is the process's act: the system holds `requiresIteration = true` while the two open Majors stand, so Inception iterates and the next LCO milestone review re-runs its inspections — this lens answers what it is called to answer then — and asks the sanction question at Gate A once more, fresh.

**Stakeholder confirmation: CONFIRMED**
**Stakeholder sanction: REFUSED**

`record_milestone_auto_iterate` — recorded after these lines, in this state: `requiresIteration = true` (the stakeholder withheld the sanction). On an overridden result carrying blocking findings (the two open SAD Majors), that result's action is obeyed and the tool is not called again this milestone.

**Prior findings of this lens:** none existed — the findings ledgers of Vision, Risk List and Iteration Plan returned empty at review entry, so there was nothing of this lens to close, defer or re-record. Reconciliation of this lens's ledger: 0 closed, 0 deferred, 0 re-recorded; Total: 0 of 0.

**Findings recorded this milestone:** none — and the stakeholder's refusal states no reason, names no defect and imposes no condition, so it mints no finding on any artifact: it is the gate's answer, not a defect report. The four open findings of this milestone (SAD#F1, SAD#F2 Major; Development Case#F1, Use-Case Model#F1 Minor) belong to the Reviewer lens's record with their owners; they are not restated here. The refusal's consequence is process-level, not artifact-level: the next LCO milestone review is held by the same state machine that held this one.

**Actions:** The sanction question is closed by definition — asked once, answered; the ask runs again only as part of the NEXT LCO milestone review, never as an open work item of this one. No action is newly assigned by this lens; the open findings' remediation owners (Software Architect, Process Engineer, System Analyst) are named in the Reviewer lens's record and unchanged by the refusal. The re-inspection the state machine runs after a refused sanction re-answers this lens's checklist on Vision, Risk List and Iteration Plan whenever the records direct it.

### Review Coordinator lens
<!-- review: Inception I1 -->

**Concerns raised by this lens this round (round 1):** none — every recorded verdict of every executed lens was read against its artifact, its checklist and the trace tree, and each held: the three Fail verdicts match the artifact text exactly, the checked Pass and NotApplicable sets match their instruments, and the two lenses' equal treatment of the plan's pre-R011 register line is consistent with the Iteration Assessment's variance A. An inspection that holds raises no concern; a round that raises none leaves the review satisfactory.

**Earlier-round concerns and their answers:** none exist — this milestone has had no earlier moderation round; all `concerns` arrays in the recorded inspections are empty.

**Open-findings follow-up carried into this record** (owner · deadline · what closes it):

| Finding | Owner | Deadline | Closed by |
|---|---|---|---|
| Software Architecture Document#F1 (Major) | Software Architect | Before any role consumes the SAD again | the Reviewer lens, via `resolve_artifact_finding`, in the cycle where the defect is addressed; the Design Model must not be realized from the false sequence until F1 is closed |
| Software Architecture Document#F2 (Major) | Software Architect | Before any role consumes the SAD again | same — register the two Derives edges the document already asserts in the SAD Traceability table |
| Development Case#F1 (Minor) | Process Engineer | Next Process Engineer turn (after Major) | same; holds no milestone but the one that closes its cycle |
| Use-Case Model#F1 (Minor) | System Analyst | Next System Analyst turn (after Major) | same |

No action is assigned by this lens — remediation ownership is the recording lens's statement, copied here untouched. No Critical exists, so this record confirms none as escalated and asks the stakeholder nothing.

## Disposition
### Reviewer lens
<!-- review: Inception I1 -->

**Disposition: APPROVED WITH CHANGES.**

The Inception iteration 1 baseline is approved by this lens with the two Major findings on the Software Architecture Document requiring correction before the LCO gate can close, and two Minor findings recorded for their owners' next turns. The milestone itself is not sanctioned by this record — it is sanctioned by the Review Coordinator's satisfactory review and the Management Reviewer's confirmation gate, which this finding set feeds.

**Basis of the disposition:**
1. **Scope discipline is intact.** The eleven use cases refine declared FR-001..FR-011 exactly; no use case, component or mechanism addresses an undeclared functional area; the declared exclusion list is carried verbatim by the Vision and policed by the boundary; the closed value lists are held as constraints, never as use cases; the Development Case redefines nothing of the IARI baseline.
2. **Feasibility is supported.** The candidate architecture holds eleven components, each mapped to an area of change behind a declared volatile or mechanism-holding use case; the technology baseline contains only declared pins; the CON-017 stand-in strategy keeps no stage waiting on Infrastructure; the build is green at the head of main (run 50516901981 on commit 0c1a5bab) and the repository carries no open issue.
3. **The gate is held only by the two Major findings (SAD#F1, SAD#F2).** Both are concrete, actionable and confined to one artifact; their remediation is stated in Resolutions and Actions. No Critical finding exists — nothing requires stakeholder escalation — and the two Minor findings hold no milestone.
4. **The two currencies and the anti-fabrication discipline held.** The Iteration Plan carries no spend figure, no human unit and no projected date; the Risk List scores every risk on the declared scale and accepts nothing Significant without the pre-granted policy citation.

**Compliance at a glance:** 8 of 8 artifacts of the Work Order inspected; 105 inspection points answered (94 Pass, 3 Fail, 10 NotApplicable — NotApplicable only where Business Modeling is inactive or a point is phase-gated); 4 findings (2 Major, 2 Minor); 0 Critical; 0 Info beyond the recorded criteria; no open pull request; no suspect trace.

**What must be true before the LCO gate is asked:** SAD#F1 and SAD#F2 corrected and their artifacts re-consumable; this lens closes both findings in the review cycle where they are addressed. The Minors ride their owners' next turns but no gate waits on them.

### Business Reviewer lens
<!-- review: Inception I1 -->

**Verdict: [BR-OK-INACTIVE] — Discipline NOT APPLICABLE per DC §4**

DC §4 classification recorded by the Process Engineer: the project is not business-process-led ("business-process-led = false: Cuba Corp does not ask the portal to model, document or redesign a business process. The three declared goals (FR-001, FR-002, FR-007) and their derived companions are system use cases the portal supports by recording clockings, publishing news and reading Active Directory over LDAP (CON-006); there is no business-rule set, no business vocabulary and no to-be process for the Business Process Analyst to assess, so Business Modeling is inactive and the Business Process Analyst does not take a turn." — classification recorded 2026-12-19T16:58Z; criteria triggered: no business process assessed, redesigned or documented; no business-rule set, business vocabulary or to-be process declared, the declared rules CON-001 to CON-005 and CON-021 being constraints carried by the Supplementary Specification).

Conclusion: BPA + BR are correctly INACTIVE for this engagement. No findings, no
recommendations. Downstream reviewers (MR, RC) may treat the BM discipline as
out-of-scope for the LCO milestone.

### Management Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

**Disposition of the Management Reviewer — Recommendation to advance: NO — the sanction was refused.** The stakeholder confirmed the scope ("Yes") and refused the sanction to advance into Elaboration ("No") at Gate A, asked once, with the verdict (Conditional; 0 Critical, 2 Major) and every open Major inside the question. The recommendation to advance was mine, and the recommendation died with the refusal — what survives and governs is the refused sanction: **the phase does not advance; Inception iterates**. The two open Majors on the SAD remain the gate's holding defects; they are re-inspected — and the gate is re-asked — at the next LCO milestone review, after their correction by the Software Architect and closure by the Reviewer lens.

**LCO compliance** (exit criteria × Gate A answer):

```plantuml
@startuml
title LCO milestone — Management Reviewer compliance: exit criteria and Gate A answer

skinparam classAttributeIconSize 0

class "LCO exit criteria" as LCO {
  scope_agreement : stakeholders agree in/out — PASS
  risk_identification : 11 risks IARI-scored and banded — PASS
  approach_feasibility : pinned versions, stand-ins, green declared run — PASS
  initial_plan : 16 items are process stages, no invented unit — PASS
  approval_readiness : no Critical; question asked at Gate A only
  gate_answer : confirmation CONFIRMED / sanction REFUSED
}

class "Vision (11 points)" as VIS {
  Pass : 11
  Fail : 0
  NotApplicable : 0
}
class "Risk List (10 points)" as RSK {
  Pass : 10
  Fail : 0
  NotApplicable : 0
  note : Gate A answer arrived after these inspections
}
class "Iteration Plan (12 points)" as ITP {
  Pass : 12
  Fail : 0
  NotApplicable : 0
  note : refusal consequences belong to this level
}
class "Management-lens findings, open" as MFO {
  Critical : 0
  Major : 0
  Minor : 0
  state : none on the inspected artifacts
}

LCO --> VIS : judged from
LCO --> RSK : judged from
LCO --> ITP : judged from
MFO ..> LCO : does not hold the gate

note bottom of LCO
  The refusal consequence is recorded HERE (this level):
  the phase iterates; declared scope is never cut or
  deferred (CON-016). The next LCO milestone review
  re-inspects and asks again.
end note
@enduml
```

**Project health state machine at this review:**

```plantuml
@startuml
title LCO milestone — project health state machine at Gate A answer (sanction refused)

[*] --> Healthy

state "Healthy — scope agreed, risks answered, plan process-true" as Healthy {
  Healthy : Vision 11/11; Risk List 10/10; Iteration Plan 12/12
  Healthy : no management-lens finding on any inspected artifact
}

state "At-Risk — open Major holds the sanction" as AtRisk {
  AtRisk : any Major open on an artifact a later role consumes
  AtRisk : rework before consumption; milestone not sanctioned
  AtRisk : current holders: SAD#F1, SAD#F2 (Reviewer lens)
}

state "No-Go — open Critical suspends everything" as NoGo {
  NoGo : stakeholder answer required before any advance
  NoGo : record_milestone_auto_iterate(false) is rejected
}

state "Iterate — Gate A answered: sanction REFUSED, Inception continues" as Iterate {
  Iterate : scope confirmation: CONFIRMED (answer Yes)
  Iterate : sanction: REFUSED (answer No)
  Iterate : requiresIteration = true, recorded by this lens
}

Healthy --> AtRisk : Reviewer lens records a Major
AtRisk --> Healthy : that lens resolves its finding
Healthy --> NoGo : a Critical is recorded
AtRisk --> NoGo : a Critical is recorded
NoGo --> Healthy : stakeholder answers REQUIRES_USER_INPUT

Healthy --> Iterate : Gate A — confirmation and sanction asked of STK-001 once
AtRisk --> Iterate : Gate A — the ask ran with the two Majors open, as this gate's rules permit

note bottom of Iterate
  No reason was stated with either answer and none
  is invented; the refusal carries no new condition.
  The next LCO milestone review re-inspects and asks
  again; requiresIteration = true is recorded.
end note

note right of NoGo
  Empty this milestone as before: no Critical finding
  exists on any artifact; the gate was asked with
  zero open Critical.
end note
@enduml
```

**Where the gate stands (gantt):**

```plantuml
@startgantt
title LCO milestone — Gate A answered: sanction REFUSED, Inception continues (unanchored: no calendar date)

[I-1 baseline] lasts 1 days
[LCO milestone review] lasts 1 days
[Reviewer lens - two SAD Majors open] lasts 1 days
[Management lens - 0 findings on inspected set] lasts 1 days
[Review Coordinator moderation - satisfactory] lasts 1 days
[Gate A - STK-001 asked: confirmation CONFIRMED, sanction REFUSED] lasts 1 days
[Next LCO milestone review - re-inspect, ask again] lasts 1 days

[LCO milestone review] starts at [I-1 baseline]'s end
[Reviewer lens - two SAD Majors open] starts at [LCO milestone review]'s end
[Review Coordinator moderation - satisfactory] starts at [Reviewer lens - two SAD Majors open]'s end
[Gate A - STK-001 asked: confirmation CONFIRMED, sanction REFUSED] happens at [Review Coordinator moderation - satisfactory]'s end
[Next LCO milestone review - re-inspect, ask again] starts at [Gate A - STK-001 asked: confirmation CONFIRMED, sanction REFUSED]'s end

@endgantt
```

**Basis of the recommendation, under the refusal:**
1. **What the confirmation means.** Scope, objectives, boundary, eleven use cases, AC-001..AC-005 — confirmed. The LCO exit criteria this lens verified (scope agreement, risk registration with IARI magnitudes and pre-granted policy classes, feasibility, process-true plan) stand verified; my inspection set stands 33/33 Pass. The confirmation is the recorded acceptance.
2. **What the refusal means.** Not a scope objection: the confirmation and the refusal are answers to the two separate questions this gate asked; a refusal states no reason and invents none. Its consequence is recorded HERE (at the milestone-lens level): `requiresIteration = true`, the phase iterates. Declared scope is never cut or deferred (CON-016); the remedy never schedules, approves or requires work the process does not run in Inception.
3. **What advances.** Nothing — the sanctioned advance to Elaboration does not start work: `requiresIteration = true` is the record, and the LCO gate rules hold the phase. The four LCO criteria remain met on this lens's evidence; the refusal states no contradiction of the criteria and no condition, so none is recorded.
4. **The two Majors are the gate's holding defects.** Their correction is the Software Architect's and their closure is the Reviewer lens's act, unchanged by the refusal; nothing in the reviewed set or in the refusal creates a Critical decision for the stakeholder — no reason was given, and none is invented.
5. **This record captures the sanction, it does not flag it** — asked once, answered; the ask runs again only as part of the NEXT LCO milestone review, never as an open work item of this one. What governs is the refused sanction: the phase does not advance; my lens's three inspections stand as recorded.

### Review Coordinator lens
<!-- review: Inception I1 -->

**Verdict on the review (mine, not the phase's): SATISFACTORY — round 1, no concern raised.**

Every executed lens's inspection of this milestone holds: the Reviewer's eight inspections (with the three Fail verdicts carrying findings that the artifacts' own text confirms), the Management Reviewer's three inspections (33/33 Pass), and the Business Reviewer's executed-but-nothing-to-inspect state, which the Development Case's `business-process-led = false` classification justifies. The review is conducted to a satisfactory standard: entry criteria held (artifacts in target state, checklists distributed, participants matched), exit criteria held (every finding carries owner, severity and deadline above; every inspection carries a recorded verdict), and no concern of this moderation stands unanswered.

**What the finding state means for the gate:**
- **Open Critical: 0.** The milestone-gate invariant is recorded, not exercised: nothing blocks asking the stakeholder.
- **Open Major: 2 — `Software Architecture Document#F1`, `#F2`,** both owned by the Software Architect, both requiring rework before any role consumes the SAD again; the LCO gate is not sanctioned while they stand. Their remediation is concrete and confined to one artifact; closure is the Reviewer lens's act in the cycle where they are addressed.
- **Open Minor: 2** — `Development Case#F1`, `Use-Case Model#F1`; they hold no milestone but the one that closes this cycle, and ride their owners' next turns.

**Effectiveness of this review event (current metrics only — first review of the project; no trend is computed because no second review has occurred):** review coverage 100 % of registered project artifacts (9/9 inspected across the two inspecting lenses, 3 in both); 4 findings from 105 recorded points across 11 artifact-inspections (91 Pass, 3 Fail, 11 NotApplicable); defect density 2 Major on its heaviest artifact; rework effort not yet measured — it accrues when the owners' corrections land. Findings without owners: 0. Findings without deadlines: 0. Overdue findings: 0.

**Disposition of the milestone question, as coordinated:** the Management Reviewer asks STK-001 once at Gate A, after the two SAD Majors are corrected and closed by the lens that recorded them — this record holds the satisfactory-review finding the ask requires, and R004 (Significant) bounds the gate's queue time. The phase's `requiresIteration` determination follows the system's rule: with the two Majors open, the gate holds until their closure is recorded; the round that closes them clears it. What is never permitted to answer: cutting or deferring declared scope (CON-016), and a gate asked before the review is satisfactory.
