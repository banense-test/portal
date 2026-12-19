## Document Control
### Reviewer lens
<!-- review: Inception I2 -->

- Phase: Inception
- Status: Draft — LCO milestone review, Inception iteration 2 (Reviewer lens complete)
- Milestone Target: Lifecycle Objectives (LCO) — iteration 1's refusal ordered this iteration's corrections; the gate is asked again, once, after a satisfactory review
- Lens: Reviewer — Work Order 2026-12-19
- Inspected set: 8 artifacts (Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary)
- Prior-lens findings reconciled: 4 of 4 closed Resolved (Development Case#F1, Use-Case Model#F1, Software Architecture Document#F1, #F2)
- This milestone's findings of this lens: 1 Major open (Use-Case Model#F2, suspect trace COMP-002 → UC-001), 6 Minor (Vision#F1, UCM#F3, SAD#F4, Risk List#F1, TES#F1, TES#F2), 2 Info (SAD#F5, Risk List#F2), 1 withdrawn (SAD#F3, Rejected against the phase leaf rule)

### Management Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

- Phase: Inception
- Status: LCO milestone review, Inception iteration 2 — Management Reviewer lens complete; sanction not asked this turn
- Milestone Target: Lifecycle Objectives (LCO) — working toward; Gate A is asked once, by this lens, after the Review Coordinator moderates the review satisfactory
- Lens: Management Reviewer, Project Management discipline — Work Order 2026-12-19
- Inspected set at this milestone: Vision, Risk List, Iteration Plan — all three carry this lens's inspection of this milestone, 33 of 33 points answered (31 Pass, 2 Fail, each Fail carrying its findingKey)

### Review Coordinator lens
<!-- review: Inception I1 -->

- Phase: Inception
- Status: Draft — LCO milestone review, Inception iteration 1, round-1 moderation complete
- Milestone Target: Lifecycle Objectives (LCO) — not achieved; the sanction question is not yet asked
- Lens: Review Coordinator, Project Management discipline — Work Order 2026-12-19
- Moderation round: 1 of at most 3 — this block holds only this milestone's coordination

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
<!-- review: Inception I2 -->

#### In this milestone, iteration 2 (Reviewer lens — LCO re-review, work order 2026-12-19)

Inspected: all 8 artifacts the Work Order names. Prior findings of this lens reconciled first: 4 of 4 Resolved (Development Case#F1, Use-Case Model#F1, Software Architecture Document#F1, Software Architecture Document#F2) — iteration 1's holding Majors are corrected in the artifacts and closed by this lens; no Critical exists. Every point of each artifact's inspection list carries a verdict via record_artifact_inspection; the verbatim finding text of this milestone sits in each artifact's finding ledger — this table is the index.

| Key | Artifact | Criterion | Severity | Disposition |
|---|---|---|---|---|
| UCM#F2 | Use-Case Model | trace-gap | Major | Open — the System Analyst clears or re-registers the COMP-002 to UC-001 Realizes edge before phase close: UC-001 changed this iteration and the edge stands SUSPECT in the trace tree (Milestone Fact). |

#### Minor and Info findings, iteration 2 (Reviewer lens, index into the ledgers)

| Key | Artifact | Criterion | Minor/Info summary | Where it is indexed |
|---|---|---|---|---|
| VIS#F1 | Vision | contained-defect | Product Overview use-case diagram self-dates "(Inception iteration 1)" on an iteration-2 document — correct the title. | Vision ledger, Vision#F1 (Minor, contained-defect) |
| UCM#F3 | Use-Case Model | contained-defect | Use-Case Diagram title self-dates "(Inception iteration 1)" while the artifact was corrected this iteration — correct the title. | UCM ledger, UCM#F3 (Minor, contained-defect) |
| SAD#F4 | Software Architecture Document | contained-defect | Three diagram titles self-date "(Inception iteration 1)" (UC-007 seq, UC-009 seq, Data view) on a document corrected this iteration — correct the titles. | SAD ledger, SAD#F4 (Minor, contained-defect) |
| RSK#F1 | Risk List | contained-defect | The scoring-scale citation names "Development Case §9.10", a section that does not exist — cite the IARI baseline's risk-magnitude scale instead. | Risk List ledger, Risk List#F1 (Minor, contained-defect) |
| TES#F1 | Test Evaluation Summary | contained-defect | Document Control and Test Summary self-date iteration 1 with the build observation run 50516470407 at 7737fb2f; the SCM shows declared run 50516901981 at 0c1a5bab and latest run 50524225789 at ab5379b success — refresh at the next Test Manager turn. | TES ledger, TES#F1 (Minor, contained-defect) |
| TES#F2 | Test Evaluation Summary | contained-defect | Test Scope counts "eleven components COMP-001..COMP-011" but the SAD declares twelve (COMP-012 derives from NFR-007) — restate from the owner artifact. | TES ledger, TES#F2 (Minor, contained-defect) |
| SAD#F5 | Software Architecture Document | observation (Info) | The Architectural Goals table asserts a COMP-001 response for NFR-006 that no Derives row registers — legal as a leaf under the phase rule (single registered edge is R009's DependsOn); noted for the Elaboration baseline. | SAD ledger, SAD#F5 (Info) |
| RSK#F2 | Risk List | observation (Info) | A newer main-branch run 50524225789 at ab5379b (success, completed 18:34:53Z) was observed at review time; R011's avoid stage stands as registered. | Risk List ledger, Risk List#F2 (Info) |

Also recorded this milestone: SAD#F3 (trace-gap on NFR-006) was withdrawn as Rejected after re-assessment — NFR-006's single registered edge is R009's DependsOn, and a declared input only a risk points at is a leaf by nature, which the leaf rule does not judge.

#### Per-artifact inspection entry, iteration 2 (Reviewer lens — LCO re-review, work order 2026-12-19)

| Artifact | Points | Pass | Fail | NotApplicable | Failing points and their findings |
|---|---|---|---|---|---|
| Development Case | 12 | 12 | 0 | 0 | none — the DC baseline checks all hold and the prior DC#F1 duplicate-diagram defect is corrected; 12/12 Pass |
| Vision | 11 | 10 | 1 | 0 | IARI-DOC — Vision#F1 (Minor, contained-defect): diagram self-dates iteration 1 |
| Use-Case Model | 28 | 24 | 2 | 2 | IARI-DOC — UCM#F3 (Minor): diagram title self-dates iteration 1; IARI-TRACE — UCM#F2 (Major, trace-gap): the COMP-002 → UC-001 Realizes edge stands «SUSPECT → System Analyst» (UC-001 changed this iteration; the steward has not reviewed the edge). The 2 NotApplicable are BIZ-* points — Business Modeling inactive per Development Case |
| Supplementary Specification | 9 | 8 | 0 | 1 | none — SSP-VERIFIABLE phase-gated to Elaboration (NotApplicable); 8/8 Pass on applicable points |
| Risk List | 10 | 10 | 0 | 0 | none — the dangling §9.10 pointer is recorded as Risk List#F1 (Minor) outside the failing-point set; RSK-* and IARI-* all pass |
| Iteration Plan | 12 | 12 | 0 | 0 | none — 12/12 Pass |
| Software Architecture Document | 15 | 13 | 1 | 1 | IARI-DOC — SAD#F4 (Minor): three diagram titles self-date iteration 1. SAD-PROCESS phase-gated to Elaboration (NotApplicable) |
| Test Evaluation Summary | 8 | 5 | 3 | 0 | IARI-DOC and IARI-SCM — TES#F1 (Minor): iteration-1 dating and superseded build row; IARI-COPY — TES#F2 (Minor): eleven-vs-twelve component enumeration |

Compliance at a glance: 105 points answered across the 8 artifacts of the Work Order — 94 Pass, 7 Fail, 4 NotApplicable (Business Modeling inactive, phase-gated points only); every Fail carries its findingKey. Findings of this lens at this milestone: 10 recorded (2 Major, 6 Minor, 2 Info) — 5 closed this gate (4 Resolved, 1 Rejected), 9 stand open (1 Major, 6 Minor, 2 Info). The Compliance Matrix and Defect Distribution diagrams above are the count of record.

#### Compliance Matrix

Reviewer lens, LCO re-review iteration 2 — points × verdicts, from the inspections recorded at this milestone:

```plantuml
@startuml
title LCO re-review iteration 2 - Reviewer lens compliance matrix: artifacts x inspection points

skinparam classAttributeIconSize 0

class "Development Case" as DC {
  points : 12
  Pass : 12
  Fail : 0
  NotApplicable : 0
}

class "Vision" as VIS {
  points : 11
  Pass : 10
  Fail : 1
  NotApplicable : 0
  failing : IARI-DOC -> VIS#F1 (Minor)
}

class "Use-Case Model" as UCM {
  points : 28
  Pass : 24
  Fail : 2
  NotApplicable : 2
  failing1 : IARI-DOC -> UCM#F3 (Minor)
  failing2 : IARI-TRACE -> UCM#F2 (Major)
  note : 2 N/A are BIZ-* - Business Modeling inactive
}

class "Supplementary Specification" as SSS {
  points : 9
  Pass : 8
  Fail : 0
  NotApplicable : 1
  na : SSP-VERIFIABLE - phase-gated to Elaboration
}

class "Risk List" as RSK {
  points : 10
  Pass : 10
  Fail : 0
  NotApplicable : 0
}

class "Iteration Plan" as ITP {
  points : 12
  Pass : 12
  Fail : 0
  NotApplicable : 0
}

class "Software Architecture Document" as SAD {
  points : 15
  Pass : 13
  Fail : 1
  NotApplicable : 1
  failing : IARI-DOC -> SAD#F4 (Minor)
  na : SAD-PROCESS - phase-gated to Elaboration
}

class "Test Evaluation Summary" as TES {
  points : 8
  Pass : 5
  Fail : 3
  NotApplicable : 0
  failing1 : IARI-COPY -> TES#F2 (Minor)
  failing2 : IARI-DOC -> TES#F1 (Minor)
  failing3 : IARI-SCM -> TES#F1 (Minor)
}

class "Totals" as TOT {
  artifacts : 8
  points : 105
  Pass : 94
  Fail : 7
  NotApplicable : 4
  note : every Fail carries its findingKey
}

DC -[norank]-> TOT
VIS -[norank]-> TOT
UCM -[norank]-> TOT
SSS -[norank]-> TOT
RSK -[norank]-> TOT
ITP -[norank]-> TOT
SAD -[norank]-> TOT
TES -[norank]-> TOT
@enduml
```

This diagram is the corrected count of record: 105 points = 94 Pass, 7 Fail, 4 NotApplicable. Where an earlier line of this section's prose said 90/6/9, this matrix and the recorded inspections are the truth and replace it.

#### Defect Distribution

Reviewer lens, LCO re-review iteration 2 — findings of this lens by severity × artifact:

```plantuml
@startuml
title LCO re-review iteration 2 - defect distribution: findings of this lens by severity x artifact

skinparam classAttributeIconSize 0

class "Development Case" as DCf {
  findings : 0
  note : DC#F1 (Minor) closed Resolved this gate
}

class "Vision" as VISf {
  Minor : 1
  keys : VIS#F1 contained-defect
}

class "Use-Case Model" as UCMf {
  Major : 1
  Minor : 1
  keys : UCM#F2 trace-gap + UCM#F3 contained-defect
  note : UCM#F1 (Minor) closed Resolved this gate
}

class "Supplementary Specification" as SSSf {
  findings : 0
}

class "Risk List" as RSKf {
  Minor : 1
  Info : 1
  keys : RSK#F1 contained-defect + RSK#F2 observation
}

class "Iteration Plan" as ITPf {
  findings : 0
}

class "Software Architecture Document" as SADf {
  Minor : 1
  Info : 1
  withdrawn : 1 (SAD#F3 Major, Rejected)
  keys : SAD#F4 contained-defect + SAD#F5 observation
  note : SAD#F1 and SAD#F2 (both Major) closed Resolved this gate
}

class "Test Evaluation Summary" as TESf {
  Minor : 2
  keys : TES#F1 + TES#F2 contained-defect
}

class "Totals of this lens" as TOT {
  recorded : 10 (2 Major, 6 Minor, 2 Info)
  withdrawn : 1 (SAD#F3 Rejected)
  standing : 9 (1 Major, 6 Minor, 2 Info)
  open Critical : 0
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

Nine findings stand: one Major (UCM#F2 — the System Analyst's trace-registration work), six Minor, two Info. Four closures and one withdrawal were recorded this gate: Development Case#F1, Use-Case Model#F1, Software Architecture Document#F1 and #F2 Resolved; Software Architecture Document#F3 Rejected. The Review Record is complete on my lens; the gate question is asked once, by the Management Reviewer, with this record.

### Management Reviewer lens
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Findings of this lens, LCO milestone review, iteration 2.**

Work-universe anchors: [PLAN] management artifacts with NEW defects: Vision: [dated diagram title in Product Overview], Risk List: [dangling "Development Case §9.10" scale citation], Iteration Plan: [] — TOTAL defects: 2.

| Key | Artifact | Criterion | Severity | Finding | Owner, and when |
|---|---|---|---|---|---|
| Vision#F1 | Vision | contained-defect | Minor | The system-boundary diagram in Product Overview self-dates "(Inception iteration 1)" on an artifact whose Document Control reads "Draft — Inception iteration 2" — a line of the artifact dates itself to a superseded iteration | System Analyst, next SA turn (after the open Major) |
| Risk List#F1 | Risk List | contained-defect | Minor | Risk Classification cites the scoring scale as "the IARI risk scale (Development Case §9.10)" — the Development Case carries no §9.10; the scale's authority is the IARI baseline's risk-magnitude scales, which the register correctly restates | Project Manager, next PM turn (after the open Major) |

[EXIT] S3 complete: records emitted=2, LCO verdict=Conditional (Approved with Changes at the lens level). Both defects are Minor: each stays inside its artifact, no role builds on the wrong part of either, no exit criterion depends on them — both artifacts stand approved by default pending their owners' routine fixes. The failing points Vision IARI-DOC and Risk List IARI-DOC carry these keys on the recorded inspections. The defect on the Vision is the same defect the Reviewer lens records as its Vision#F1 and the defect on the Risk List its Risk List#F1; one fix by the owner closes both lenses' copies.

Also recorded this milestone by this lens: no new defect on the Iteration Plan — 12 of 12 points Pass. My lens's prior findings: none (iteration 1 recorded none on these three artifacts; iteration 2's ledgers at entry carried only the Reviewer lens's findings, none of which is mine to close — reconciliation state completed with 0 of 0).

#### Compliance Matrix

```plantuml
@startuml
title LCO milestone review, iteration 2 - Management Reviewer compliance matrix: artifacts x inspection points

skinparam classAttributeIconSize 0

class "Vision" as VIS {
  points : 11
  Pass : 10
  Fail : 1
  NotApplicable : 0
  failing : IARI-DOC -> F1 Minor, contained-defect
  note : dated diagram title in Product Overview
}

class "Risk List" as RSK {
  points : 10
  Pass : 9
  Fail : 1
  NotApplicable : 0
  failing : IARI-DOC -> F1 Minor, contained-defect
  note : scale citation names a Development Case section that does not exist
  note : trace rows verified against the tree - all carried
}

class "Iteration Plan" as ITP {
  points : 12
  Pass : 12
  Fail : 0
  NotApplicable : 0
  note : process-true; units, spend, risks, AC binding all pass
}

class "Totals, this lens" as TOT {
  artifacts : 3
  points : 33
  Pass : 31
  Fail : 2
  findings : 2 Minor, both recorded by this lens
  previous milestone : 33 of 33 Pass, 0 findings
}

VIS -[norank]-> TOT
RSK -[norank]-> TOT
ITP -[norank]-> TOT
@enduml
```

#### Defect Distribution

```plantuml
@startuml
title LCO milestone review, iteration 2 - Management Reviewer defect distribution: findings of this lens by severity x artifact

skinparam classAttributeIconSize 0

class "Vision" as VISf {
  Critical : 0
  Major : 0
  Minor : 1
  key : Vision#F1 this lens - contained-defect - dated diagram title
  sameDefectOpenAlsoAs : Reviewer lens Vision#F1 - one fix closes both
  owner : System Analyst, next SA turn
}

class "Risk List" as RSKf {
  Critical : 0
  Major : 0
  Minor : 1
  key : Risk List#F1 this lens - contained-defect - dangling section citation
  sameDefectOpenAlsoAs : Reviewer lens Risk List#F1 - one fix closes both
  owner : Project Manager, next PM turn
}

class "Iteration Plan" as ITPf {
  Critical : 0
  Major : 0
  Minor : 0
  verdict : 12 of 12 points Pass
}

class "This lens totals" as TOT {
  thisMilestone : 2 Minor, 0 Major, 0 Critical
  previousMilestone : 0 findings, 33 of 33 points Pass
  needsRework : no - both Minors hold no milestone, artifacts approved by default
}

class "Project-wide open at this milestone, referenced not restated" as REF {
  Major : 1 - UCM#F2, suspect edge COMP-002 to UC-001, Reviewer lens record, System Analyst to re-register
  Minor : 6 Reviewer lens + 2 this lens
  Info : 2
  Critical : 0
}

VISf -[norank]-> TOT
RSKf -[norank]-> TOT
ITPf -[norank]-> TOT
REF ..[norank].. TOT
@enduml
```

#### Risk register state read by this lens

```plantuml
@startmindmap
title Risk register state at the LCO re-review (iteration 2) - this lens's read of the Risk List

* Portal risk register (R001..R012, all open, none retired)
** Declared input
*** R001 AD integration - P3 x I3 = 9, Significant - accepted, pre-granted (STK-001)
*** R002 clocking adoption - P3 x I2 = 6, Moderate - accepted (PM)
** Team-identified, iterated register
*** R003 human validation of real Keycloak/AD (CON-017) - Significant - accepted, pre-granted
*** R004 human gate queue - Significant - accepted, pre-granted - ceiling 14 days
*** R005 credential leak - Moderate - accepted (PM)
*** R006 retry script vs NFR-001 thresholds - Moderate - accepted, pre-granted
*** R007 rising spend without milestone - Significant - accepted, pre-granted
*** R008 duplicate clocking day - Moderate - accepted (PM)
*** R009 pinned versions vs registry - Moderate - accepted (PM)
*** R010 ACs close on humans, not CI - Significant - accepted, pre-granted
*** R011 build state stale vs head of main - RE-SCORED UPWARD (Moderate to Significant, P4 x I3 = 12)
**** avoid, stage named: Integrator, Architecture Build, Elaboration E-1
**** watch item - an honest upward re-score is working scoring, not failed retirement
*** R012 stakeholder withholds sanction (materialised at the I-1 gate) - Moderate - accepted, pre-granted
** Evidence quality this lens verified
*** every Significant acceptance cites the pre-granted policy and its class - no self-grant
*** no risk retired without the artifact or observation that removes its cause
*** R011 is the only magnitude that moved in I-2, and it moved on an SCM observation
@endmindmap
```

#### Gate progression

```plantuml
@startuml
title LCO gate progression, iteration 2 - where the review stands and what each next step requires

[*] --> S_INSP : LCO re-review opens on the corrected baseline

state "Inspections recorded by the executing lenses" as S_INSP
S_INSP : Reviewer lens - complete, 8 of 8 artifacts recorded
S_INSP : Management Reviewer - complete, Vision, Risk List, Iteration Plan - 33 of 33 points
S_INSP : Business Reviewer - nothing to inspect, Business Modeling inactive

S_INSP --> CRIT2 : all work-order artifacts carry this milestone's inspection

state "LCO exit criteria assessed by this lens" as CRIT2 {
  [*] --> ScopeAgreement
  ScopeAgreement : Vision boundary verbatim; CON-001..CON-021 carried; UC-001..UC-011 trace 1:1 to FR-001..FR-011; CON-021 settled; scope confirmed by the stakeholder at Gate A iteration 1
  [*] --> RiskIdentification
  RiskIdentification : R001..R012 scored on the IARI scale with magnitude bands; acceptances cite the STK-001 pre-grant; R011 avoid names its stage
  [*] --> Feasibility
  Feasibility : corrected candidate architecture inside pinned versions; build gap carried as R011 with the Elaboration E-1 remedy; roadmap carries I-2; no scope cut
  [*] --> PlanProcessTrue
  PlanProcessTrue : 12 of 12 plan points Pass - stages, roles, units, spend, AC binding all process-true
}

CRIT2 --> MOD : criteria assessed, lens block written

state "Review Coordinator moderation" as MOD {
  MOD : raises concerns on verdicts; answers owed by the questioned lens
  MOD : one open Major stands - UCM#F2, suspect edge COMP-002 to UC-001, System Analyst to re-register
}

MOD --> GATE : [moderation satisfactory and no unresolved Critical]
MOD --> ITER2 : [concerns unresolved after two calls]

state "Gate A - sanction ask, held by this lens" as GATE {
  GATE : asked once, after a satisfactory review, by the Management Reviewer
  GATE : NOT asked in iteration 2 yet - this turn makes no ask
}

GATE --> ADVANCE : [stakeholder confirms and sanctions]
GATE --> HOLD : [stakeholder withholds]

state "Advance to Elaboration" as ADVANCE
ADVANCE : condition carried - the open Major UCM#F2 is cleared and re-verified first

state "Hold - Inception iterates, gate re-asked next review" as HOLD

state "Phase iterates without asking the stakeholder" as ITER2

HOLD --> [*]
ITER2 --> [*]
ADVANCE --> [*]

note bottom of GATE
  Lens disposition at this milestone: Approved with Changes -
  no Critical and no Major of this lens on the planning
  artifacts; recommendation on advancing: Conditional Go -
  proceed once the open Major is cleared and re-verified.
end note
@enduml
```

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
<!-- review: Inception I2 -->

#### Reviewer lens disposition — LCO re-review, iteration 2

**Verdict: APPROVED WITH CHANGES.**

The iteration-1 holding Majors (Software Architecture Document#F1, #F2) are corrected in the artifacts and closed Resolved by this lens; no Critical exists. Findings remaining open of this lens: one Major (UCM#F2 — the System Analyst's Formal Trace Registration of the COMP-002 → UC-001 edge, process work, not an artifact-content defect), six Minors riding owners' next turns, two Info observations carried into the Elaboration baseline, and one withdrawn (SAD#F3, Rejected: NFR-006 leaf rule).

**Basis of the disposition:**
1. **Iteration 1's gate-holding defects are corrected and verified.** The audit append is off the ordinary clocking press path everywhere the SAD shows it (sequence note, Process View line, mechanisms table, Implementation view — SS-03 cited as the audited-event authority); NFR-002 and NFR-007 are registered on their carriers in the Traceability table and hang in the tree. Both closures were recorded via resolve_artifact_finding before this record.
2. **Scope discipline unchanged.** The eleven use cases still refine declared FR-001..FR-011 exactly; no use case, component or mechanism serves an undeclared area; the two closed value lists remain constraints in the Supplementary Specification.
3. **The repository is clean and green.** scm_list_issues(all): no issue in any state. Build: declared run 50516901981 at 0c1a5bab success; latest main run 50524225789 at ab5379b success (completed 2026-12-19 18:34:53Z). No open pull request — the open-PR disposition of S1B is vacuously complete.
4. **Compliance:** 105 points answered across the 8 artifacts of the Work Order — 94 Pass, 7 Fail (each carrying its findingKey), 4 NotApplicable (Business Modeling inactive, phase-gated points only). 10 findings of this lens recorded (2 Major, 6 Minor, 2 Info), of which 5 closed this gate (4 Resolved, 1 Rejected) and 9 stand (1 Major, 6 Minor, 2 Info); the Compliance Matrix and Defect Distribution diagrams in Findings are the count of record.
5. **The phase's questions to the stakeholder.** No Critical finding exists, so the gate question can be asked: the Management Reviewer asks STK-001 once, whether they confirm what the LCO reviews and sanction advancing, after the Review Coordinator is satisfied. R004 bounds the queue time; the ask is not mine to run and is not pre-filled by this disposition.

```plantuml
@startgantt
title LCO re-review, iteration 2 - Reviewer lens: reconcile, inspect, record, dispose (unanchored)

[S_RECONCILE - 4 prior findings of this lens closed Resolved] lasts 1 days
[S2 - 8 artifacts inspected, 105 points answered (94 Pass, 7 Fail, 4 N/A)] lasts 1 days
[S2 - findings: 2 Major (UCM#F2 stands; SAD#F3 withdrawn), 6 Minor, 2 Info recorded] lasts 1 days
[S3 - Review Record: Findings, Resolutions and Actions, Disposition] lasts 1 days
[LCO gate question to STK-001 - asked once, by the Management Reviewer] lasts 1 days

[S2 - 8 artifacts inspected, 105 points answered (94 Pass, 7 Fail, 4 N/A)] starts at [S_RECONCILE - 4 prior findings of this lens closed Resolved]'s end
[S2 - findings: 2 Major (UCM#F2 stands; SAD#F3 withdrawn), 6 Minor, 2 Info recorded] starts at [S2 - 8 artifacts inspected, 105 points answered (94 Pass, 7 Fail, 4 N/A)]'s end
[S3 - Review Record: Findings, Resolutions and Actions, Disposition] starts at [S2 - findings: 2 Major (UCM#F2 stands; SAD#F3 withdrawn), 6 Minor, 2 Info recorded]'s end
[LCO gate question to STK-001 - asked once, by the Management Reviewer] starts at [S3 - Review Record: Findings, Resolutions and Actions, Disposition]'s end
@endgantt
```

What holds the gate at this review: the two iteration-1 Majors no longer do — they are closed. The one open Major of this lens (UCM#F2) is registration work the System Analyst owes before phase close; the six Minors hold no milestone but the one that closes this cycle.

### Business Reviewer lens
<!-- review: Inception I2 -->

**Verdict: [BR-OK-INACTIVE] — Discipline NOT APPLICABLE per DC §4**

DC §4 classification recorded by the Process Engineer: the project is not business-process-led (business-process-led = false: Cuba Corp does not ask the portal to model, document or redesign a business process. The declared goals (FR-001, FR-002, FR-007 and their derived companions) are system use cases the portal supports by recording clockings, publishing news and reading Active Directory (CON-006); the declared rules (CON-001 to CON-005, CON-021) are constraints carried by the Supplementary Specification. The Business Modeling discipline is inactive and the Business Process Analyst takes no turn. Classification recorded 2026-12-19T18:06:28Z).

Conclusion: BPA + BR are correctly INACTIVE for this engagement. No findings, no recommendations. Downstream reviewers (MR, RC) may treat the BM discipline as out-of-scope for the LCO milestone.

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
