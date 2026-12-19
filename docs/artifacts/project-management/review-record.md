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
<!-- review: Inception I2 -->

#### Document Control
- Phase: Inception
- Status: Draft — LCO milestone review, Inception iteration 2, round-1 moderation complete
- Milestone Target: Lifecycle Objectives (LCO) — not achieved; the sanction question is asked by the Management Reviewer once, after this moderation closes satisfactory
- Lens: Review Coordinator, Project Management discipline — Work Order 2026-12-19
- Moderation round: 1 of at most 3 — this block holds this milestone's current-round coordination in every section; the iteration-1 moderation blocks it supersedes live in the repository history and the finding ledgers, not here.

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
<!-- review: Inception I2 -->

#### Review Scope and Criteria — LCO re-review, iteration 2 (moderation round 1 of 3)

**Lens participation in this review** (authoritative, from the Work Order of 2026-12-19 — not inferred from any artifact): Technical/Reviewer **EXECUTED**; Business/BusinessReviewer **EXECUTED** (nothing to inspect — Business Modeling inactive per Development Case, `business-process-led = false`); Management/ManagementReviewer **EXECUTED**. No lens is INACTIVE.

**Inspection coverage in this review** (authoritative, from the Work Order):

| Lens | Coverage | Artifacts |
|---|---|---|
| Technical/Reviewer | 8 of its 8 artifacts | Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary |
| Business/BusinessReviewer | Nothing to inspect | — (Business Modeling inactive per Development Case: business-process-led = false) |
| Management/ManagementReviewer | 3 of its 3 artifacts | Vision, Risk List, Iteration Plan |
| Review Coordinator (this lens) | Reviews the lenses | Records no inspection, records no finding, asks the stakeholder nothing |

**Review criteria applied.** Each executed lens answered its artifact's inspection list point by point as `get_inspection_checklist` returned it; this moderation read every recorded verdict against the artifact itself, against the checklist that names the point, and against the trace tree (69 Business roots, 199 nodes) — the source that confirms or refutes every trace claim a verdict rests on. The Project Approval Review (scope feasibility against the Vision and Risk List) and the Project Planning Review (Development Case tailoring and Iteration Plan feasibility) are held inside this LCO milestone review — never as separate events.

**How this review ran, and what follows it:**

```plantuml
@startuml
title LCO review, iteration 2 — moderation outcome and the gate that follows

|#LightBlue|Reviewer|
:8 of 8 work-order artifacts inspected —
105 points answered (94 Pass, 7 Fail, 4 NotApplicable),
every Fail carrying its findingKey;

|#LightGreen|Business Reviewer|
:executed, nothing to inspect —
Business Modeling inactive
(business-process-led = false);

|#LightYellow|Management Reviewer|
:3 of 3 artifacts inspected — Vision, Risk List,
Iteration Plan — 33 points answered
(31 Pass, 2 Fail, both carrying their findingKey);

|Review Coordinator|
partition "Moderation — round 1 of 3" {
  :read all 11 lens-artifact inspections against
  the artifacts, their checklists and the trace tree;
  if (a verdict defeated by the artifact's own text?) then (yes)
    :concern raised to the lens that inspected —
    it answers, called at most twice;
  else (no)
    #PaleGreen:review SATISFACTORY — 0 open Critical;
    :consolidated ledger from the ten finding ledgers:
    9 records stand — 1 Major (UCM#F2)
    + 8 Minors (7 defects) + 2 Info;
  endif
}
|Management Reviewer|
if (an open Critical finding?) then (yes)
  :the gate holds without asking anyone;
else (no)
  :ask STK-001 once at Gate A — confirm the LCO
  and sanction advancing, with the open Major
  inside the question (lean: Conditional Go);
  if (sanction given?) then (yes)
    :LCO closes — Elaboration opens once
    UCM#F2 is re-registered and re-verified;
  else (no)
    :Inception iterates again (R012) —
    declared scope is never cut;
  endif
endif
stop

legend right
  Forward review calendar — one milestone review at each
  phase-exiting iteration boundary, never a fixed date:
  LCA review at the E-2 boundary; IOC review at C-3;
  PR review at T-1. Each lens sequence recorded in the
  Review Record in lens order.
endlegend
@enduml
```

**Effectiveness metrics of this review event** (the second review event of the project; the first, iteration 1's LCO review, actually occurred, so the delta compares two real events only):

| Metric | Iteration 2 value | Iteration 1 value | Basis |
|---|---|---|---|
| Coverage of assigned inspection sets | 100 % (Reviewer 8/8, Management Reviewer 3/3) | 100 % (Reviewer 8/8, Management Reviewer 3/3) | `read_artifact_inspections` — every assigned artifact carries this milestone's recorded inspection |
| Points answered | 138 (105 Reviewer + 33 Management Reviewer): 125 Pass, 9 Fail, 4 NotApplicable | 138: 129 Pass, 3 Fail, 11 NotApplicable | recorded inspections; every Fail carries its findingKey |
| Findings standing open at round-1 close | 9 records — 1 Major, 7 Minor defects (8 records), 2 Info | 4 — 2 Major, 2 Minor | ten finding ledgers read; resolutions as ledgers carry them |
| Findings closed this gate | 5 (4 Resolved, 1 Rejected) | 0 (first review) | resolution objects in the ledgers |
| Concerns raised on lens inspections | 0 | 0 | this moderation — every verdict read held |
| Open Critical | 0 | 0 | the ledgers |
| Defect density | 9 findings standing over 10 registered artifacts | 4 over 9 | Major count fell 2 to 1 across the two events; the defect class shifted from Major (consumed-defect, trace-gap) to Minor (contained-defect, stale observation surface) — the correction iteration worked on exactly what iteration 1's gate named |
| Rework effort | not yet measured; it accrues as the owners' corrections land | not yet measured | tokens and elapsed time only — never units other than measured |
| Findings without owner / without deadline / overdue | 0 / 0 / 0 | 0 / 0 / 0 | the ledger tables above and the Resolutions section |

**Review schedule alignment.** This LCO milestone review ran at the I-2 iteration boundary, work item 15 of the Iteration Plan; Gate A (work item 16) is held by the Management Reviewer until this moderation closes satisfactory. The forward calendar follows the iteration cadence on the recorded roadmap, never a fixed date: the LCA milestone review at the Elaboration E-2 boundary, the IOC review at the Construction C-3 boundary, the PR review at the Transition T-1 boundary — each opens when the phase's iteration closes.

## Findings
### Reviewer lens
<!-- review: Inception I3 -->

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

**New findings this milestone (record_artifact_finding, 1 Minor):**

| Key | Artifact | Severity | Criterion | Finding | Owner |
|---|---|---|---|---|---|
| Test Evaluation Summary#F3 | Test Evaluation Summary | Minor | contained-defect | The Test Scope scopes the effort to "the eleven cross-cutting mechanisms SS-01..SS-11 of the Supplementary Specification", but that specification declares twelve — SS-12 (Clocking correction rule, from CON-002; the mechanism the TES's own Testability paths and R008/R010 rows exercise). The mission's surface is under-counted while the mission claims whole-boundary coverage (objectives M1/M2). Its IARI-SCM point passes: the build and issue-tracker facts are read live this milestone (run 50531663753 at 47818c55 success; issue tracker empty in all states). | Test Manager, next Test Manager turn |

#### Per-artifact inspection entry, iteration 3 (Reviewer lens — LCO milestone review)

| Artifact | Points | Pass | Fail | NotApplicable | Failing points and their findings; N/A basis |
|---|---|---|---|---|---|
| Development Case | 12 | 12 | 0 | 0 | none — 12 of 12 Pass |
| Vision | 11 | 11 | 0 | 0 | none — 11 of 11 Pass (prior VIS#F1 closed) |
| Use-Case Model | 28 | 21 | 0 | 7 | none failing; the 7 NotApplicable are the BIZ-* points — Business Modeling inactive (business-process-led = false, Development Case § Disciplines and Intensity) |
| Supplementary Specification | 9 | 9 | 0 | 0 | none — every NFR-001..NFR-009 carried; every requirement cites its declared source id; consistency verified against Vision, UCM, SAD |
| Risk List | 10 | 10 | 0 | 0 | none — prior RSK#F1/F2 closed; RSK-* and IARI-* all pass on the iterated register |
| Iteration Plan | 12 | 12 | 0 | 0 | none — 12 of 12 Pass |
| Software Architecture Document | 15 | 15 | 0 | 0 | none — 15 of 15 Pass; prior SAD#F4 closed; SAD#F5 Info stands |
| Test Evaluation Summary | 8 | 7 | 1 | 0 | TES-UNCOVERED — TES#F3 (Minor, contained-defect): SS-01..SS-11 stated, twelve declared. Prior TES#F1/F2 closed this milestone |

#### LCO exit criteria, iteration 3 (Reviewer lens read)

| Exit criterion | Verdict | Basis this lens verified |
|---|---|---|
| Stakeholders agree on scope | Pass | The Vision carries the declared boundary verbatim (13 exclusions under Not in scope); CON-001..CON-021 all present; UC-001..UC-011 refine FR-001..FR-011 in the tree — no undeclared scope; the stakeholder confirmed scope at Gate A iteration 1 and that confirmation stands; the sanction refusal ordered only finding fixes, not scope changes |
| Key risks identified with magnitude ratings | Pass | R001..R012 on the IARI scale with magnitude bands, re-read this iteration (R011 on the live SCM observation; R012 re-scored High on the materialised refusal); every Significant/High acceptance cites the STK-001 pre-granted policy and its class |
| Feasibility of approach and plan | Pass | The candidate architecture inside the pinned versions with a clean trace tree; the build-head gap carried as R011 with its avoid stage the Integrator's Architecture Build in Elaboration E-1; measured actuals recorded in two currencies, never summed; scope never cut (CON-016) |
| Plan aligned to the process | Pass | 12 of 12 plan points Pass: every work item, Resources role at work and exit criterion process-true for Inception I-3; objectives map to the exact findings this milestone closes |

#### Compliance Matrix (count of record)

```plantuml
@startuml
title LCO milestone review iteration 3 - Reviewer lens compliance matrix: artifacts x inspection points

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
  Pass : 12
  Fail : 0
  NotApplicable : 0
}

class "Software Architecture Document" as SAD {
  points : 15
  Pass : 15
  Fail : 0
  NotApplicable : 0
}

class "Test Evaluation Summary" as TES {
  points : 8
  Pass : 7
  Fail : 1
  NotApplicable : 0
  failing : TES-UNCOVERED -> TES#F3 (Minor)
}

class "Totals" as TOT {
  artifacts : 8
  points : 105
  Pass : 97
  Fail : 1 (Minor, findingKey on record)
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
@enduml
```

#### Defect Distribution (count of record)

```plantuml
@startuml
title LCO milestone review iteration 3 - Reviewer lens defect distribution: records by severity x artifact

skinparam classAttributeIconSize 0

class "Development Case" as DCf {
  findings : 0
  note : prior DC#F1 closed Resolved iter 2
}

class "Vision" as VISf {
  findings : 0
  note : VIS#F1 closed Resolved iter 3
}

class "Use-Case Model" as UCMf {
  findings : 0
  note : UCM#F1 Resolved iter 2; UCM#F2 (Major) Resolved iter 3; UCM#F3 Resolved iter 3
}

class "Supplementary Specification" as SSSf {
  findings : 0
  note : no finding ever recorded on it
}

class "Risk List" as RSKf {
  findings : 0
  note : RSK#F1 and RSK#F2 both Resolved iter 3
}

class "Iteration Plan" as ITPf {
  findings : 0
}

class "Software Architecture Document" as SADf {
  Info : 1
  keys : SAD#F5 observation
  note : SAD#F4 closed Resolved iter 3; SAD#F5 re-recorded standing, for the Elaboration baseline
}

class "Test Evaluation Summary" as TESf {
  Minor : 1
  keys : TES#F3 contained-defect (SS-01..SS-11 vs twelve)
  note : owner Test Manager, next Test Manager turn
}

class "Totals of this lens" as TOT {
  open : 2 (1 Minor, 1 Info)
  newly recorded this milestone : 2 (1 Minor, 1 Info)
  closed this milestone : 8 (8 Resolved)
  re-recorded standing : 1 (SAD#F5)
  open Critical : 0
  open Major : 0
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
<!-- review: Inception I2 -->

#### Findings — consolidated ledger of the LCO milestone review, iteration 2 (moderation round 1)

**Ledger reads.** All ten artifacts' finding ledgers were read in one pass (`read_artifact_findings` per artifact): Development Case, Vision, Use-Case Model, Supplementary Specification (empty), Risk List, Iteration Plan (empty), Software Architecture Document, Test Evaluation Summary, Iteration Assessment (empty), Review Record (empty). A finding is open unless its record carries a resolution object; a resolution is the recording lens's act, verified by me, never performed by me.

**Consolidated ledger of the open findings — copied from the ledgers.**

| Artifact | Key | Lens | Severity | Criterion | Finding, copied from the ledger | Owner to correct | Resolution |
|---|---|---|---|---|---|---|---:|
| Use-Case Model | F2 | Reviewer | Major | trace-gap | The Realizes edge COMP-002 → UC-001 stands «SUSPECT → System Analyst» in the trace tree, and the milestone facts name it: UC-001 changed this iteration (Use-Case Model#F1's A1 correction), and the System Analyst, steward of the trace, has not reviewed the edge since the change. A suspect trace left open at phase close is a Major trace gap. | System Analyst | **OPEN — the milestone's one open Major** |
| Vision | F1 | Reviewer | Minor | contained-defect | The system-boundary diagram title reads "Portal — system boundary, actors and use cases (Inception iteration 1)" although the Vision is an iteration-2 artifact (Document Control: "Draft — Inception iteration 2"). The diagram content is current, but a line of the artifact dates itself to a superseded iteration. | System Analyst | — open — |
| Vision | F1 (same defect) | Management Reviewer | Minor | contained-defect | The system-boundary use-case diagram in Product Overview is titled "Portal — system boundary, actors and use cases (Inception iteration 1)" while Document Control reads "Draft — Inception iteration 2": a line of the artifact dates itself to a superseded iteration. The defect is open at this milestone as the Reviewer lens's Vision#F1 and is confirmed by this lens's inspection. | System Analyst | — open — one fix by the owner closes both lenses' copies |
| Use-Case Model | F3 | Reviewer | Minor | contained-defect | The use-case diagram title reads "Portal — Use-Case Model, Inception iteration 1 (system boundary, actors, use cases)" although the document is at "Draft — Inception iteration 2" (its UC-001 content was corrected this iteration). The diagram line dates itself to a superseded iteration. | System Analyst | — open — |
| Software Architecture Document | F4 | Reviewer | Minor | contained-defect | Three additional diagrams date themselves to a superseded iteration while the SAD is at "Draft — Inception iteration 2": the UC-007 sequence title ("Use-Case view, Inception iteration 1"), the UC-009 sequence title ("Use-Case view, Inception iteration 1") and the Data view title ("the record families the portal owns (Inception iteration 1)") — each carrying "(Inception iteration 1)". | Software Architect | — open — |
| Risk List | F1 | Reviewer | Minor | contained-defect | The Risk Classification section cites the scoring scale as "the IARI risk scale (Development Case §9.10)", but the Development Case carries no §9.10 and no risk-scale section. The scale's actual authority is the IARI baseline's risk-magnitude scales (probability 1–5, impact 1–5, magnitude as the band of the product). A citation to a section that does not exist looks verified and is not. | Project Manager | — open — |
| Risk List | F1 (same defect) | Management Reviewer | Minor | contained-defect | Risk Classification cites the scoring scale as "the IARI risk scale (Development Case §9.10)", but the Development Case carries no §9.10… A citation to a section that does not exist looks verified and is not. The defect is open at this milestone as the Reviewer lens's Risk List#F1 and is confirmed by this lens's inspection. | Project Manager | — open — one fix by the owner closes both lenses' copies |
| Test Evaluation Summary | F1 | Reviewer | Minor | contained-defect | The Test Evaluation Summary's observation surface is stale for this milestone: Document Control names "Inception iteration 1" while the milestone reviewed is the LCO at iteration 2, and the Test Summary's build observation names run 50516470407 at commit 7737fb2f — while the SCM now shows the declared build of record as run 50516901981 at commit 0c1a5bab and the latest main-branch run as 50524225789 at commit ab5379b (success, completed 2026-12-19 18:34:53Z). | Test Manager | — open — |
| Test Evaluation Summary | F2 | Reviewer | Minor | contained-defect | The Test Scope section enumerates "the eleven components COMP-001..COMP-011" as the units under test at the boundary, but the Software Architecture Document declares twelve: COMP-012 (Portal Host and Publication Boundary, deriving from NFR-007) is omitted. | Test Manager | — open — |

**Closed and withdrawn records this gate, verified in the artifacts and the trace tree.**

| Finding | Severity | Lens | Resolution | Verification evidence in the artifact or the trace tree |
|---|---|---|---|---|
| Software Architecture Document#F1 | Major | Reviewer | Resolved | The UC-001 sequence carries the note "No audit row is written on this path. SS-03 is the audited-event authority…"; the Process View states "clocking press: one insert, no audit row"; the Logical view note over COMP-009 names its consumers as COMP-003, COMP-005 and COMP-007 only |
| Software Architecture Document#F2 | Major | Reviewer | Resolved | Traceability rows "COMP-011 \| NFR-002 \| Derives" and "COMP-012 \| NFR-007 \| Derives" registered; the trace tree carries both edges — neither requirement NO TRACE |
| Development Case#F1 | Minor | Reviewer | Resolved | One copy of the diagram under Optional Artifact Triggers; "Disciplines and Intensity" states "drawn once, in the diagram of § Optional Artifact Triggers" and embeds nothing |
| Use-Case Model#F1 | Minor | Reviewer | Resolved | The UC-001 activity diagram carries the branch "Has a complete pair for today? (yes — A1)" refusing a new press under CON-001, matching the A1 text verbatim |
| Software Architecture Document#F3 | Major | Reviewer | Rejected (withdrawn) | NFR-006's single registered edge is R009's DependsOn, and a declared input only a risk points at is a leaf by nature, which the leaf rule does not judge; the substance carried as SAD#F5 (Info) |

**Info observations standing (no action required of them this milestone).**

| Finding | Lens | Observation |
|---|---|---|
| Risk List#F2 | Reviewer | A newer main-branch run 50524225789 at ab5379b (success, completed 2026-12-19 18:34:53Z) was observed at review time; R011's avoid stage stands as registered |
| Software Architecture Document#F5 | Reviewer | The Architectural Goals table asserts a COMP-001 response for NFR-006 that no Derives row registers — legal as a leaf under the phase rule; the Elaboration Architecture Baseline registers the asserted edge |

**Counts line of this round** — from this moderation's ledger reads, authoritative:

`[FINDINGS] read=Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Iteration Assessment, Review Record, unread=none, open Critical=0, open Major=1 [Use-Case Model#F2 — trace-gap, suspect edge COMP-002 → UC-001, open in the trace tree], open Minor=8 records [Vision#F1 Reviewer; Vision#F1 Management Reviewer; Use-Case Model#F3; Software Architecture Document#F4; Risk List#F1 Reviewer; Risk List#F1 Management Reviewer; Test Evaluation Summary#F1; Test Evaluation Summary#F2] — 7 distinct defects, 2 shared by both lenses, open Info=2 [Risk List#F2, Software Architecture Document#F5]`

**Critical findings.** None is open. Nothing is listed as CONFIRMED because nothing Critical exists; the Critical-escalation invariant is not exercised at this milestone.

**Premise verification performed this round, at the source.** The trace-tree projection (69 Business roots, 199 nodes) was read against every trace claim the findings and verdicts rest on: the suspected edge COMP-002 → UC-001 carries «SUSPECT → System Analyst» exactly as Use-Case Model#F2 states; NFR-002 → COMP-011 and NFR-007 → COMP-012 are registered Derives edges, closing Software Architecture Document#F2; NFR-006 hangs «LEAF» with only R009's DependsOn, the basis of the withdrawn SAD#F3; and no NO-TRACE entry stands anywhere in the tree. The stale-build premise of Test Evaluation Summary#F1 is corroborated independently by Risk List#F2's SCM observation — two artifacts disagree with the stale row, the finding's evidence is real.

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
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Reconciliation of prior findings of this lens (S_RECONCILE):** none open. The finding ledgers of Vision, Risk List and Iteration Plan carried no Management-Reviewer finding at entry; iteration 1 recorded none on these artifacts; 0 closed, 0 deferred, 0 rejected, 0 re-recorded — Total: 0 of 0. Nothing of this lens's history carried into the gate question this iteration.

**Actions riding the findings of this lens:**

| Finding | Owner | Action, and when it is due |
|---|---|---|
| Vision#F1 (this lens; Reviewer lens's same defect) | System Analyst | Retitle the Product Overview diagram to drop the iteration stamp — Document Control carries the dating. Due the SA's next turn, after the open Major |
| Risk List#F1 (this lens; Reviewer lens's same defect) | Project Manager | Replace the "Development Case §9.10" pointer with the IARI baseline's risk-magnitude scales as the cited authority. Due the PM's next turn, after the open Major |

**Project-wide condition carried into the gate (owned by the Reviewer lens's record, not re-recorded here):** Use-Case Model#F2 (Major, trace-gap) — the System Analyst reviews the corrected UC-001 and clears or re-registers the COMP-002 → UC-001 edge by formal trace registration before any downstream role consumes the Use-Case Model; it is the LCO recommendation's single condition. The review of the Use-Case Model in my inspected set is not owed by this lens — my work order inspects Vision, Risk List and Iteration Plan.

**My next act on this milestone:** after the Review Coordinator moderates this review satisfactory, ask STK-001 the Gate A question once — confirm what the LCO milestone reviews, and sanction advancing into Elaboration — with the leaning (Conditional Go) and every open finding inside the question; no pre-filled sanction, and no ask was made this turn.

### Review Coordinator lens
<!-- review: Inception I2 -->

#### Resolutions and Actions — LCO milestone review, iteration 2 (moderation round 1)

**Concerns raised by this moderation this round: none.** Every recorded verdict of every executed lens was read against its artifact, its inspection checklist and the trace tree, and each held: every Fail verdict matches its artifact text verbatim (the Vision and Use-Case Model dating stamps, the SAD's three dated titles, the TES's stale iteration-1 surface and eleven-component enumeration, the Risk List's dangling §9.10 citation), every Pass verdict checked held, and the trace-tree basis of the Rejected SAD#F3 is real in the tree. An inspection that holds raises no concern; a round that raises none leaves the review satisfactory.

**Earlier-round concerns and their answers: none exist.** All `concerns` arrays in the recorded inspections are empty; this is round 1 of this milestone's moderation.

**The follow-up of this review — every open record, its owner, its deadline and what closes it.**

| Finding | Owner | Deadline | What closes it |
|---|---|---|---|
| **Use-Case Model#F2 (Major, trace-gap)** — suspect edge COMP-002 → UC-001 | System Analyst | Before the phase closes, in the System Analyst's next turn | Formal Trace Registration: the System Analyst reviews the corrected UC-001 and its diagrams against the registered edge, then clears or re-registers COMP-002 → UC-001. Until it stands verified, the Use-Case Model is not consumed by any downstream role; with it cleared and re-verified, the LCO recommendation's single condition falls. |
| Vision#F1 (both lenses' copies) | System Analyst | The System Analyst's next turn, after the Major | Retitle the Product Overview diagram — drop the iteration stamp; Document Control carries the dating. One edit re-titles the diagram and closes both lenses' records. |
| Use-Case Model#F3 | System Analyst | The System Analyst's next turn, after the Major | Retitle the Use-Case Diagram — drop the iteration stamp. |
| Software Architecture Document#F4 | Software Architect | The Software Architect's next turn, after the Major | Drop the "(Inception iteration 1)" stamp from the UC-007 sequence, UC-009 sequence and Data view titles. |
| Risk List#F1 (both lenses' copies) | Project Manager | The Project Manager's next turn, after the Major | Replace the "Development Case §9.10" pointer with the IARI baseline's risk-magnitude scales as the cited authority. One edit closes both lenses' records. |
| Test Evaluation Summary#F1, #F2 | Test Manager | The Test Manager's next turn, after the Major | Refresh the Document Control, the Test Summary build row from the SCM, and the Test Scope enumeration — "the twelve components COMP-001..COMP-012". |
| Risk List#F2 (Info) | Project Manager | Elaboration planning | At Elaboration planning, re-read R011 against the then-current build state before the Architecture Build executes. No Inception rework. |
| SAD#F5 (Info) | Software Architect | Elaboration Architecture Baseline | At the Architecture Baseline, register the asserted `COMP-001 → NFR-006 Derives` edge with its matching Quality-table row. No Inception rework. |

**Closure mechanics.** Closure is the recording lens's act (`resolve_artifact_finding`), in the cycle where the defect is addressed — the Reviewer lens closes the records it recorded. The milestone-gate invariant stands as recorded: the system records `requiresIteration=false` only once every open record's closure is registered, and an open Major holds the gate. What is never permitted to answer a gate: cutting or deferring declared scope (CON-016).

## Disposition
### Reviewer lens
<!-- review: Inception I3 -->

#### Reviewer lens disposition — LCO milestone review, iteration 3

**Verdict: APPROVED.**

All nine findings of my lens left open by the previous gate are disposed in this iteration: eight Resolved (Vision#F1; Use-Case Model#F2 — the milestone's one open Major; Use-Case Model#F3; Software Architecture Document#F4; Risk List#F1; Risk List#F2; Test Evaluation Summary#F1; Test Evaluation Summary#F2) and one re-recorded standing under its key (Software Architecture Document#F5, Info). Every artifact the Work Order names carries this milestone's inspection from this lens: 105 points — 97 Pass, 1 Fail (TES-UNCOVERED with its findingKey), 7 NotApplicable (the BIZ-* points, Business Modeling inactive).

**Basis of the disposition:**

1. **The corrections the stakeholder's "fix current findings" answer ordered are in the artifacts and verified.** The suspect edge COMP-002 → UC-001 reads clean in the trace tree and the milestone facts record "Trace links awaiting review: none" — the Major that held the last two gate rounds is gone. The Minors the answer ordered are fixed in place and closed: the diagram titles carry no iteration stamp; the scale citation names its real authority; the Test Evaluation Summary reads its build facts live and enumerates twelve components as the SAD declares.
2. **This milestone's one new defect is Minor and holds no milestone.** Test Evaluation Summary#F3 (SS-01..SS-11 stated, twelve declared) stays inside its artifact: no role builds on the wrong part, no exit criterion depends on it, the artifact is approved by default. Owner: Test Manager, next Test Manager turn.
3. **The trace structure is sound.** All eight inspected artifacts' declared elements hang in the tree against the exact edges their tables declare; no NO TRACE, no SUSPECT, no invented identifier. The only declared-input leaf (NFR-006) is leaf by rule and stands as SAD#F5's recorded observation for the Elaboration baseline.
4. **The repository is clean and green.** scm_list_issues(all): no issue in any state. Build: declared run 50516901981 at 0c1a5bab success; latest main-branch run 50531663753 at 47818c55 success (completed 2026-12-19 19:47:26Z). No open pull request — the S1B disposition is vacuously complete.
5. **Scope discipline unchanged.** Eleven use cases refine declared FR-001..FR-011 exactly; no component or mechanism serves an undeclared area; the two closed lists remain constraints in the Supplementary Specification; the sanction refusal ordered no scope change.
6. **The exit criteria hold.** All four LCO exit criteria are assessed Pass on this milestone's read (Findings block, table of record).

```plantuml
@startgantt
title LCO milestone review, iteration 3 - Reviewer lens: reconcile, inspect, record, dispose (unanchored)

[S_RECONCILE - 9 prior findings disposed: 8 Resolved, 1 re-recorded] lasts 1 days
[S2 - 8 artifacts inspected, 105 points answered (97 Pass, 1 Fail, 7 N/A)] lasts 1 days
[S2 - 1 new Minor (TES#F3) and 1 Info re-recorded (SAD#F5)] lasts 1 days
[S3 - Review Record Findings and Disposition persisted] lasts 1 days

[S2 - 8 artifacts inspected, 105 points answered (97 Pass, 1 Fail, 7 N/A)] starts at [S_RECONCILE - 9 prior findings disposed: 8 Resolved, 1 re-recorded]'s end
[S2 - 1 new Minor (TES#F3) and 1 Info re-recorded (SAD#F5)] starts at [S2 - 8 artifacts inspected, 105 points answered (97 Pass, 1 Fail, 7 N/A)]'s end
[S3 - Review Record Findings and Disposition persisted] starts at [S2 - 1 new Minor (TES#F3) and 1 Info re-recorded (SAD#F5)]'s end
@endgantt
```

What this review hands forward: no Critical and no Major stands of this lens; the single Minor (TES#F3) rides its owner's next turn and the gate question proceeds. The Review Record is complete on my lens; the ask is the Management Reviewer's, after the Review Coordinator is satisfied.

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
<!-- review: Inception I2 -->

<!-- review: Inception I2 -->

**Lenses' verdict on this milestone (Project Approval and Project Planning reviews held inside the LCO review): Approved with Changes.** No Critical finding and no Major finding of this lens stands on the three planning artifacts this lens inspects; the two lens Minors are contained, with named owners and a routine path — both artifacts are approved by default. **Recommendation on advancing past the LCO into Elaboration: Conditional Go.** The single condition is project-wide and already tracked: the open Major — Use-Case Model#F2, the suspect trace edge COMP-002 → UC-001, held in the Reviewer lens's record — is cleared by its System Analyst (re-registered or withdrawn after review of the corrected UC-001) and re-verified before the Use-Case Model is consumed by any downstream role. A gate the stakeholder declines again on open findings costs another correction iteration (R012), not a scope cut.

| # | LCO exit criterion | Verdict | Basis this lens verified |
|---|---|---|---|
| 1 | Stakeholders agree on what is in and out of scope | Pass | Vision boundary verbatim, CON-001..CON-021 carried one-for-one; UC-001..UC-011 refine FR-001..FR-011 in the tree — no undeclared scope, no [DERIVED] left unconfirmed (CON-021 settled in the artifact); the stakeholder confirmed scope and objectives at Gate A in iteration 1 and that confirmation stands — never re-asked |
| 2 | Key risks identified with magnitude ratings | Pass | R001..R012 on the IARI scale, magnitude the band of each exposure's product; every Significant accepted risk cites the STK-001 pre-granted policy and its class; none retired without evidence; R011 honestly re-scored upward on an SCM observation |
| 3 | Feasibility of the proposed approach and initial plan | Pass | Corrected candidate architecture inside the pinned version policy; the build gap at the head of main carried as R011 (Significant, avoid) with its remedy stage the Integrator's Architecture Build in Elaboration E-1, ahead of any dependent work; measured actuals recorded in two currencies, never summed; scope never cut or deferred (CON-016) and no role added to recover a gate answer |
| 4 | Plan aligned to the IARI development process | Pass | 12 of 12 Iteration Plan inspection points Pass: every work item, every role at work and every exit criterion is process-true in Inception; ACs cited by identifier and bound to a later iteration, none claimed verified here |

The gate protocol, unchanged by this record: once the Review Coordinator moderates this review satisfactory, this lens asks STK-001 at Gate A once — whether they confirm what the LCO milestone reviews and whether they sanction advancing into Elaboration — with the leaning above and every open finding inside the question; no pre-filled sanction. Confirmation and sanction are recorded as the two independent answers they are; a withheld sanction iterates the phase (R012), and the ask is re-asked fresh at the next LCO review. This turn makes no ask: the work order names the sanction question, not this lens's turn to put it.

#### Gate A round 2 — sanction ask, iteration 2 (Management Reviewer)

The ask was made once, after the Review Coordinator moderated this review satisfactory, with the Conditional Go leaning and every open Critical/Major defect inside the question. The stakeholder answered every item.

**Stakeholder confirmation: CONFIRMED** — the stakeholder confirmed what this LCO milestone reviews: the project scope and objectives confirmed at the previous gate, standing without reopening, and the four exit criteria assessed this round (scope agreement, risks identified with magnitude ratings, feasibility of approach and plan, plan aligned to the process), each assessed Pass.

**Stakeholder sanction: REFUSED** — on the sanction question, whose context carried the verdict (Conditional), the defect counts (0 Critical, 1 Major) and the open Major verbatim, the stakeholder declined to sanction advancing past the LCO into Elaboration.

**Stakeholder acceptance: CONFIRMED what the milestone reviews — Yes; sanction advancing into Elaboration — No.**

**The reason the stakeholder gave, verbatim: lets try to fix current findings.** Recorded as the gate-failure record of this ask — Review Record#F1 (Major, exit-criterion-unmet), open until the failed gate is passed. The reason repeats as its order the open findings the review already tracks: Use-Case Model#F2 (Major, trace-gap, suspect edge COMP-002 → UC-001, System Analyst, Formal Trace Registration before phase close) first, then the open Minors on Vision, Use-Case Model, Software Architecture Document, Risk List and Test Evaluation Summary, whose fixes are due their owners' next turns. The mark orders no rework beyond them; their owners proceed without waiting on a change request.

```plantuml
@startuml
title Gate A round 2 - the stakeholder's answers and the gate they leave

state "Confirmation received" as C1
C1 : answer: Yes
state "Stakeholder confirmation - CONFIRMED" as C2

state "Sanction received" as S1
S1 : answer: No
state "Stakeholder sanction - REFUSED" as S2

state "Reason given" as R1
R1 : lets try to fix current findings

state "Gate outcome" as OUT {
  OUT : Review Record#F1 - Major - exit-criterion-unmet
  OUT : milestone verdict requiresIteration=true
  OUT : Inception iterates - recorded fixes proceed
  OUT : no change request from the sanction answer
  OUT : declared scope never cut or deferred (CON-016)
}

[*] --> C1 : Gate A asked once, after a satisfactory moderation
C1 --> C2
C2 --> S1
S1 --> S2
S2 --> R1
R1 --> OUT

OUT --> [*] : next LCO review - Gate A re-asked fresh, then-open findings inside the question

note bottom of OUT
  R012 (stakeholder withholds sanction) materialised a second
  time - acceptance record, verbatim: confirmation Yes,
  sanction No, reason lets try to fix current findings
end note
@enduml
```

**Milestone verdict (this lens), recorded via record_milestone_auto_iterate: requiresIteration = true.** Confirmation was given and sanction was refused: the two answers are recorded independently, and the sanction's refusal holds the phase in Inception for another iteration. The gate was passed at neither round of this milestone — iteration 1's sanction was refused on 2 open Majors, iteration 2's on the 1 Major the recorded fixes close; the ask is re-asked fresh at the next LCO review, with confirmation and sanction each carried as its own answer and the then-open findings inside the question.

### Review Coordinator lens
<!-- review: Inception I2 -->

#### Disposition — LCO milestone review, iteration 2 (moderation round 1)

**Verdict on the review (mine, not the phase's): SATISFACTORY — round 1, no concern raised.**

Every executed lens's inspection of this milestone holds: the Reviewer's eight inspections (105 points — 94 Pass, 7 Fail, each Fail's findingKey verified verbatim against its artifact), the Management Reviewer's three inspections (33 points — 31 Pass, 2 Fail, each Fail's findingKey verified verbatim), and the Business Reviewer's executed-but-nothing-to-inspect state, justified by the Development Case's `business-process-led = false` classification. The review is conducted to a satisfactory standard: entry criteria held (artifacts in target state, checklists distributed, participants matched to artifact domain), exit criteria held (every open record carries owner, severity and deadline in Resolutions and Actions; every inspection carries a recorded verdict), and no concern of this moderation stands unanswered.

**The governance state this moderation hands the gate:**

```plantuml
@startuml
title LCO review, iteration 2 — moderation outcome and the gate that follows

|#LightBlue|Reviewer|
:8 of 8 work-order artifacts inspected —
105 points answered (94 Pass, 7 Fail, 4 NotApplicable),
every Fail carrying its findingKey;

|#LightGreen|Business Reviewer|
:executed, nothing to inspect —
Business Modeling inactive
(business-process-led = false);

|#LightYellow|Management Reviewer|
:3 of 3 artifacts inspected — Vision, Risk List,
Iteration Plan — 33 points answered
(31 Pass, 2 Fail, both carrying their findingKey);

|Review Coordinator|
partition "Moderation — round 1 of 3" {
  :read all 11 lens-artifact inspections against
  the artifacts, their checklists and the trace tree;
  if (a verdict defeated by the artifact's own text?) then (yes)
    :concern raised to the lens that inspected —
    it answers, called at most twice;
  else (no)
    #PaleGreen:review SATISFACTORY — 0 open Critical;
    :consolidated ledger: 9 records — 1 Major (UCM#F2),
    8 Minors (7 defects), 2 Info;
  endif
}
|Management Reviewer|
if (an open Critical finding?) then (yes)
  :the gate holds without asking anyone;
else (no)
  :ask STK-001 once at Gate A — confirm the LCO
  and sanction advancing, with the open Major
  inside the question (lean: Conditional Go);
  if (sanction given?) then (yes)
    :LCO closes — Elaboration opens once
    UCM#F2 is re-registered and re-verified;
  else (no)
    :Inception iterates again (R012) —
    declared scope is never cut;
  endif
endif
stop

legend right
  Forward review calendar — one milestone review at each
  phase-exiting iteration boundary, never a fixed date:
  LCA review at the E-2 boundary; IOC review at C-3;
  PR review at T-1. Each lens sequence recorded in the
  Review Record in lens order.
endlegend
@enduml
```

**What the finding state means for the gate:**

- **Open Critical: 0.** The Critical-escalation invariant is not exercised; nothing blocks asking the stakeholder. No finding is confirmed as escalated because none exists.
- **Open Major: 1 — Use-Case Model#F2** (trace-gap, suspect edge COMP-002 → UC-001), owned by the System Analyst, deadline before phase close; its remedy is Formal Trace Registration, and it is the LCO recommendation's single condition (Management Reviewer, Conditional Go).
- **Open Minor: 8 records / 7 defects** — Vision#F1, Use-Case Model#F3, SAD#F4, Risk List#F1, TES#F1, TES#F2 (Reviewer) plus the same two shared defects' Management Reviewer copies; owners and deadlines in Resolutions and Actions. They hold no milestone but the one that closes this cycle.
- **Open Info: 2** (Risk List#F2, SAD#F5) — carried into the Elaboration baseline; no Inception rework.
- **Closed this gate: 5** (4 Resolved, 1 Rejected), each verified in the artifact and the trace tree before this record was written.

**Effectiveness of this review event** (second review event of the project; the trend compares two real events only):

| Metric | Iteration 2 | Iteration 1 | Basis |
|---|---:|---:|---|
| Coverage of assigned inspection sets | 100 % (8/8, 3/3) | 100 % (8/8, 3/3) | the recorded inspections |
| Points answered | 138 (125 Pass, 9 Fail, 4 NotApplicable) | 138 (129 Pass, 3 Fail, 11 NotApplicable) | recorded inspections |
| Findings standing open at round-1 close | 9 records — 1 Major, 8 Minor records (7 defects), 2 Info | 4 — 2 Major, 2 Minor | the finding ledgers |
| Findings closed this gate | 5 (4 Resolved, 1 Rejected) | 0 (first review) | resolution objects in the ledgers |
| Concerns raised | 0 | 0 | this moderation |
| Findings without owner / without deadline / overdue | 0 / 0 / 0 | 0 / 0 / 0 | the ledger tables |
| Rework effort | not yet measured — accrues as the owners' corrections land | not yet measured | tokens and elapsed time only |

**Disposition of the milestone question, as coordinated.** This moderation is round 1 of at most 3. It raised no concern, so the review holds; the Management Reviewer now asks STK-001 once at Gate A — whether they confirm what the LCO milestone reviews and whether they sanction advancing into Elaboration — with the Conditional Go leaning and the open Major (Use-Case Model#F2, trace-gap, suspect edge COMP-002 → UC-001) inside the question. The ask is never mine; no sanction is pre-filled. If the sanction is withheld again (R012), the phase takes another iteration and the question is re-asked fresh at the next LCO review; the open Major's registration work (Formal Trace Registration, the System Analyst's turn) proceeds regardless — no gate answer is required for a trace edge to be reviewed by its steward.
