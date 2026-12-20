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
<!-- review: Elaboration I1 -->

- Phase: Elaboration
- Status: Draft — LCA milestone review, Elaboration iteration 1 (Management Reviewer lens: inspection complete — Risk List 10/10, Iteration Plan 11 Pass / 1 Fail naming Iteration Plan#F2, Iteration Assessment 6 Pass / 1 Fail naming Iteration Assessment#F1)
- Milestone Target: Lifecycle Architecture (LCA) — not achieved; three exit criteria unmet (EC-30, EC-31, EC-33); 0 Critical / 9 Major-records open project-wide; the sanction ask is this lens's once, after the Review Coordinator finds the review satisfactory
- Lens: Management Reviewer, Project Management discipline — Work Order 2026-12-20
- Inspected set: Risk List, Iteration Plan, Iteration Assessment — each carries this lens's recorded inspection of this milestone; every point answered; every Fail carries its findingKey
- Prior-lens findings reconciled by this lens: 1 of 1 Resolved (Iteration Plan#F1)
- This milestone's findings of this lens: 2 Major open (Iteration Plan#F2 — the E-2 forecast base; Iteration Assessment#F1 — the Inception metric tables contradict the phase actual of record)
- Not this lens's to record: the five Implementation-Model#F1..#F5 Majors (Code Reviewer lens), the suspect COMP-003 edges (Use-Case Model#F4, Reviewer lens), Design Model#F1 (Reviewer lens) — verified by this lens, owned by those lenses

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
<!-- review: Elaboration I1 -->

Technical-lens LCA milestone review of the artifacts as they stand at the close of Elaboration iteration 1. Review type: exit-criteria verification for the LCA architecture gate, plus the per-artifact inspections the Work Order names. Date of work order: 2026-12-20. Entry criteria verified before inspection: all 11 inspected artifacts registered and readable (list_artifacts); the trace tree loaded (get_trace_chain, rootLevel Business); the issue tracker and build state read live before any verdict that states a repository fact.

[PLAN] artifacts still without inspection: Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Design Model, Test Case, Change Request. TOTAL: 11 (order: SAD first, then Design Model, then Use-Case Model, then the rest).

[EXIT] S2 complete: artifacts inspected=11 of 11, findings recorded=3.

**Reconciliation of prior findings of this lens (all closed this milestone):**

[PLAN] artifacts × prior findings of this lens with resolution==null: Iteration Plan: [1], Software Architecture Document: [4], Test Evaluation Summary: [2,3]. TOTAL: 4.
[EXIT] S_RECONCILE complete: closed=4 (Resolved), deferred=0, rejected=0, recorded-again=0. Total disposed: 4 of 4.

| Key | Artifact | Severity | What was fixed, verified in the current artifact |
|---|---|---|---|
| Iteration Plan#F1 | Iteration Plan | Minor | The plan states no build observation of its own any more: work items 14–15 cite the Risk List's R011 row by id; neither run id nor commit sha appears anywhere in it. |
| Software Architecture Document#F5 | Software Architecture Document | Info | The COMP-001 Derives row registered the NFR-006 edge at the baseline as ordered; the trace tree returns NFR-006 → COMP-001 [Derives] and the Quality table carries the browser row. |
| Test Evaluation Summary#F3 | Test Evaluation Summary | Minor | Test Scope scopes "the twelve cross-cutting mechanisms SS-01..SS-12"; M1 and Conclusions carry the same enumeration. |
| Test Evaluation Summary#F4 | Test Evaluation Summary | Minor | The head-of-main row cites the Risk List's R011 row instead of restating a run id; the declared build of record row remains and is current. |

**New findings this milestone (recorded before the inspections that cite them):**

| Key | Artifact | Severity | Criterion | Finding | Owner |
|---|---|---|---|---|---|
| Use-Case Model#F4 | Use-Case Model | Major | trace-gap | The two Realizes edges COMP-003 → UC-010 and COMP-003 → UC-011 stand «SUSPECT → System Analyst» in the milestone trace tree (this milestone's facts name both as awaiting review): the SAD's COMP-003 row changed and the System Analyst, trace steward, has not registered the review. A suspect trace left open at phase close is a Major trace gap. | System Analyst, next turn |
| Iteration Plan#F2 | Iteration Plan | Major | consumed-defect | The "Next Iteration Plan" quotes a per-iteration figure of the iteration still under review — "The E-2 forecast is rebuilt from the Elaboration E-1 measurement — 59,110,372 tokens ... 1:55:33 ... 773,296 characters" — as its forecast base. Measured actuals of closed phases are the only forecast numbers the process records; Elaboration is one phase with its LCA gate still unpassed, so no closed-phase actual exists for it and the plan restates a figure the Iteration Assessment and the Risk List (R007) already record. | Project Manager, at E-2 planning |
| Design Model#F1 | Design Model | Minor | contained-defect | The physical-schema "Feed-back to the Designer" block claims the `## Persistent Data Classes` section "does not exist in the document yet" and orders the persistence blocks moved — while the same document's Design Overview section map states the content lives "under Design Packages and Classes", where it indeed stands. A self-contradiction inside one artifact; no role builds on the instruction (R013's avoid stage is specified independently in the Risk List and the Iteration Plan). | Database Designer, next turn |

**Inspection results, per artifact (3 Fail points across 11 artifacts; every NotApplicable names why):** the complete point-by-point table and both summary diagrams are in the Findings and Disposition entries — the Compliance Matrix and Defect Distribution diagrams below carry the count of record.

#### Per-artifact inspection table (Reviewer lens — LCA milestone review)

| Artifact | Points | Pass | Fail | NotApplicable | Failing point and its finding |
|---|---|---|---|---|---|
| Development Case | 12 | 12 | 0 | 0 | none — deltas-only document, six triggers all verified not-fired, ownership intact |
| Vision | 11 | 11 | 0 | 0 | none — all 21 constraints and 11 FRs carried; boundary verbatim; honest Inception dating (preserved in E-1, no finding targets it) |
| Use-Case Model | 28 | 19 | 1 | 9 | IARI-TRACE — Use-Case Model#F4 (Major): the two COMP-003 edges stand SUSPECT; the 9 N/A are the BIZ-* points (Business Modeling inactive) |
| Supplementary Specification | 9 | 9 | 0 | 0 | none — all nine NFRs with declared sources; all seven categories; no open question |
| Risk List | 10 | 10 | 0 | 0 | none — 14 risks scored on the IARI bands; R013's and R014's trace rows verified in the tree |
| Iteration Plan | 12 | 11 | 1 | 0 | ITP-SPEND — Iteration Plan#F2 (Major): the E-2 forecast quotes per-iteration figures of the open iteration |
| Software Architecture Document | 15 | 15 | 0 | 0 | none — 12 components / 11 interfaces consistent across all views; ADR-001..009 complete; the NFR-006 edge registered |
| Test Evaluation Summary | 8 | 8 | 0 | 0 | none — mission verdict MISSION NOT YET MET stated honestly; five defects listed; build citation matches the live read |
| Design Model | 20 | 19 | 1 | 2 | IARI-COPY — Design Model#F1 (Minor): the stale "section does not exist yet" claim; the 2 N/A are the DSM-CAPSULES points (real-time-system = false) |
| Test Case | 13 | 12 | 0 | 1 | none failing — 46 honest Blocked verdicts with runs cited and issues named (live-verified); TCS-COVERAGE N/A (applies from Construction on) |
| Change Request | 11 | 10 | 0 | 1 | none — registry matches the live issue tracker exactly; CRQ-RELEASE N/A (applies from Transition on) |

#### SCM verification behind this review

- `scm_list_issues(all)`: five issues #4..#8, all open, `cr:approved` with assigned executors, priorities critical×2 / high×3, severities major — matching the Change Request artifact's registry and the Test Evaluation Summary's defect table exactly.
- `scm_get_build_status`: run 50531663753 at commit 47818c55, success, `main` — the declared build of record cited in the Test Evaluation Summary stands, and the head-state condition remains owned by the Risk List's R011 row as the TES records.
- 3 open pull requests (PR #1..#3, feature/E1-* → iteration/E1): in-flight Elaboration mechanism work retiring R006, R008, R001 — in scope, no phase-discipline finding, no verdict from this lens; their REQUEST CHANGES state is the Code Reviewer lens's record (Implementation Model#F1..#F5) and stands open in that lens's ledger.

#### LCA exit criteria, Reviewer lens read

| Exit criterion | Verdict | Basis this lens verified |
|---|---|---|
| The architecture baselined on UC-001, UC-007, UC-009 (EC-29, EC-32, EC-34, EC-36, EC-37, EC-38 family) | Pass on the artifacts | The SAD carries 12 components, 11 interfaces, ADR-001..009, the SS-01..SS-12 resolutions; the Design Model carries the realizations SEQ-001..SEQ-008, the physical schema TBL-001..TBL-004, the boundary classes and the navigation map; the eight outlined use cases are detailed; the register is re-read honestly |
| Executable architecture proven (EC-30, EC-31) | Not met — honestly recorded | The Iteration Assessment, Test Case (46/46 Blocked), Test Evaluation Summary and Risk List all state the same fact: the three mechanisms sit on three unmerged feature branches, the CI provisions no store and no directory, and no test case reached Executed |
| R013 avoided (EC-33) | Not met — honestly recorded | TBL-004 carries the subject columns; CLS-025, AuditEntry and INT-008 do not; the avoid stage moves to E-2 and the Risk List records it |
| Suspect traces cleared (process obligation) | Fail (1 trace gap) | Use-Case Model#F4 — the two COMP-003 edges await the System Analyst's registration before the gate can be asked |

#### Compliance Matrix (count of record)

```plantuml
@startuml
title LCA milestone review - Reviewer lens compliance matrix: artifacts x inspection points (Elaboration E1)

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
  Pass : 19
  Fail : 1
  NotApplicable : 9
  failing : IARI-TRACE -> UCM#F4 (Major)
  note : 9 N/A are BIZ-* - Business Modeling inactive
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
  failing : ITP-SPEND -> ITP#F2 (Major)
}

class "Software Architecture Document" as SAD {
  points : 15
  Pass : 15
  Fail : 0
  NotApplicable : 0
}

class "Test Evaluation Summary" as TES {
  points : 8
  Pass : 8
  Fail : 0
  NotApplicable : 0
}

class "Design Model" as DM {
  points : 20
  Pass : 19
  Fail : 1
  NotApplicable : 2
  failing : IARI-COPY -> DM#F1 (Minor)
  note : 2 N/A are DSM-CAPSULES* - real-time-system = false
}

class "Test Case" as TC {
  points : 13
  Pass : 12
  Fail : 0
  NotApplicable : 1
  note : TCS-COVERAGE N/A - the rule applies from Construction on
}

class "Change Request" as CR {
  points : 11
  Pass : 10
  Fail : 0
  NotApplicable : 1
  note : CRQ-RELEASE N/A - applies from Transition on
}

class "Totals" as TOT {
  artifacts : 11
  points : 149
  Pass : 134
  Fail : 3
  NotApplicable : 14
  fails : 2 Major - 1 Minor, each with its findingKey
}

DC -[norank]-> TOT
VIS -[norank]-> TOT
UCM -[norank]-> TOT
SSS -[norank]-> TOT
RSK -[norank]-> TOT
ITP -[norank]-> TOT
SAD -[norank]-> TOT
TES -[norank]-> TOT
DM -[norank]-> TOT
TC -[norank]-> TOT
CR -[norank]-> TOT

note bottom of TOT
  All 11 artifacts of the inspection universe carry this lens's
  inspection of the LCA milestone; three Fail points, one per
  recorded finding; every NotApplicable names why.
end note
@enduml
```

#### Defect Distribution (count of record)

```plantuml
@startuml
title LCA milestone review - Reviewer lens defect distribution: findings by severity x artifact (Elaboration E1)

skinparam classAttributeIconSize 0

class "Use-Case Model" as UCMf {
  Major : 1
  keys : UCM#F4 trace-gap
  open : the two COMP-003 Realizes edges to UC-010 and UC-011 stand SUSPECT - the System Analyst has not re-registered them since the SAD row changed
  owner : System Analyst
  prior : F1 F2 F3 all Resolved in Inception - no open prior finding of this lens
}

class "Iteration Plan" as ITPf {
  Major : 1
  keys : ITP#F2 consumed-defect
  open : the E-2 forecast quotes per-iteration figures of the iteration still under review - the system records measured actuals of closed phases only
  owner : Project Manager
  prior : ITP#F1 (two lens records) Resolved this milestone - the build-observation copies are gone
}

class "Design Model" as DMf {
  Minor : 1
  keys : DM#F1 contained-defect
  open : the physical schema Feed-back block still says the Persistent Data Classes section does not exist while the same document's section map places the content under Design Packages and Classes
  owner : Database Designer
  prior : no prior finding of this lens
}

class "Software Architecture Document" as SADf {
  open : 0
  prior : F5 (Info observation, the NFR-006 edge) Resolved this milestone - the COMP-001 Derives row carries NFR-006 and the tree returns the edge
}

class "Test Evaluation Summary" as TESf {
  open : 0
  prior : F3 F4 (both Minor) Resolved this milestone - the twelve mechanisms SS-01..SS-12 and the R011 citation
}

class "Live-verified against the SCM" as SCM {
  issues : 5 - all #4..#8 open, cr:approved, assigned
  build : run 50531663753 at 47818c55 success on main
  PRs : 3 open feature PRs to iteration-E1, in-flight Elaboration mechanism work - recorded by the Code Reviewer lens as REQUEST CHANGES (IM#F1..IM#F5), no verdict from this lens
}

UCMf -[norank]-> SCM
ITPf -[norank]-> SCM
DMf -[norank]-> SCM
SADf -[norank]-> SCM
TESf -[norank]-> SCM

note bottom of SCM
  No new finding is recorded against the five Code Reviewer Majors -
  they belong to the Code Reviewer lens and stay in its ledger;
  this lens verified their effect surfaces (Test Case verdicts,
  the TES defect table, the Change Request registry).
end note
@enduml
```

### Management Reviewer lens
<!-- review: Elaboration I1 -->

[PLAN] artifacts still without inspection: none — Risk List (10/10 Pass), Iteration Plan (11 Pass / 1 Fail, findingKey F2), Iteration Assessment (6 Pass / 1 Fail, findingKey F1). TOTAL: 0.

[EXIT] S_RECONCILE complete: closed=1, deferred=0, rejected=0, recorded-again=0. Total disposed: 1 of 1.

[EXIT] S4 complete: records emitted=2, LCA verdict=No-Go.

Technical-lens LCA milestone review of the three artifacts the Work Order names — Risk List, Iteration Plan, Iteration Assessment — each against the inspection list `get_inspection_checklist` returned for it, answered point by point from the artifact, the artifacts it derives from, the declared input and the trace-tree projection (rootLevel Business: all fourteen risks R001..R014 hang in the tree with exactly the edges their Traceability rows declare; no NO TRACE and no SUSPECT on any risk edge). Entry criteria verified before inspection: all three artifacts registered and readable (`list_artifacts`); the ledger of open MR findings read (`read_artifact_findings`) before any closure act; the inspection lists loaded (`get_inspection_checklist`) before any verdict.

**Reconciliation of prior findings of this lens, before inspection** — tool call first (S_RECONCILE act: `resolve_artifact_finding`, Iteration Plan, index 0, Resolved), narrative second:

| Prior finding | Disposition | What was verified |
|---|---|---|
| Iteration Plan#F1 (Minor, contained-defect, Inception I3) | **Resolved** | The plan removed every restated build observation: work items 14–15 and the critical-chain legend cite the Risk List's R011 row by id; neither `50524225789` nor `ab5379b` occurs anywhere in the current Iteration Plan content. One fact, one place. |

**New findings of this lens this milestone** — both recorded via `record_artifact_finding` before the inspections that cite them:

| Key | Artifact | Severity | Criterion | Finding | Owner |
|---|---|---|---|---|---|
| Iteration Plan#F2 | Iteration Plan | Major — needs rework | consumed-defect | The "Next Iteration Plan" quotes a per-iteration figure of the iteration still under review as its forecast base: "The E-2 forecast is rebuilt from the Elaboration E-1 measurement — 59,110,372 tokens / 1:55:33 / 773,296 characters". Elaboration is ONE phase planned in two iterations; E-1's LCA gate is unpassed, so no Elaboration phase actual is closed, and per-iteration figures are not a plan's forecast numbers. The only sanctioned base is the closed Inception phase actual the plan's own Coarse Roadmap uses correctly (21,539,828 tokens, 1.2 h agent elapsed time, 60 min stakeholder queue — two currencies, apart). | Project Manager, at E-2 planning |
| Iteration Assessment#F1 | Iteration Assessment | Major — needs rework | consumed-defect | The three Inception metric tables in "Adherence to Plan" record 8,301,832 + 13,030,511 + 9,982,217 = 31,314,560 tokens and 13+13+13 = 39 agent invocations across the three closed Inception iterations; the closed-phase actual of record is 21,539,828 tokens / 20 agent runs. The record asserts "against 21,539,828 tokens ... for the three closed Inception iterations" while its own tables sum to 31,314,560 — one quantity, two contradictory totals, in both currencies, inside one artifact. | Project Manager, next turn |

**Inspection results per artifact (29 points; every point answered; every NotApplicable names why — none arose):**

| Artifact | Points | Pass | Fail | NotApplicable | Failing point and its findingKey |
|---|---|---|---|---|---|
| Risk List | 10 | 10 | 0 | 0 | none — all fourteen declared risks R001..R014 verified hanging in the trace tree with exactly the edges their Traceability rows declare; magnitudes verified band-for-band; both avoids name stage, role and phase (E-2); the four Significant and two High acceptances cite the recorded STK-001 pre-grant class; none retired |
| Iteration Plan | 12 | 11 | 1 | 0 | ITP-SPEND — findingKey F2 (Major, consumed-defect): the E-2 forecast quotes the per-iteration Elaboration E-1 measurement as its base |
| Iteration Assessment | 7 | 6 | 1 | 0 | ITA-METRICS — findingKey F1 (Major, consumed-defect): the three Inception metric tables carry 31,314,560 tokens / 39 invocations against the 21,539,828 / 20 the record asserts as its comparison base |
| Totals | 29 | 27 | 2 | 0 | 2 Major findings, each with its findingKey |

**Project health, this lens, at the LCA gate** — read from the three artifacts inspected and the Implementation-Model defect load the Code Reviewer lens carries open; the compliance matrix in the Disposition block carries the criterion verdicts.

- **Scope** — untouched: eleven use cases addressed, none added, cut or deferred; ITP-SCOPE Pass.
- **Schedule** — the plan shape is sound (ITP-ROADMAP, ITP-PROCESS, ITP-UNITS, ITP-DIAGRAMS all Pass); one Major on the forecast base (findingKey F2) rides on the defect the Reviewer lens mirrors.
- **Cost** — no token cap exists (CON-016) and none is set; R007 is recorded High on the measured E-1 spend — recorded, not a gate blocker; the defect is the forecast base, not the spend itself.
- **Quality** — this lens's finding is the record's arithmetic; the load that holds the phase is the Implementation Model's five open Major findings plus three unmet exit criteria — verified, not re-recorded: they belong to the Code Reviewer lens and the Iteration Assessment's own tables.

**The LCA criteria, this lens's read** — the architecture: **baselined, not proven.** The SAD carries the baseline (12 components, 11 interfaces, the resolved mechanisms SS-01..SS-12, the constraint-deriving ADRs); the executable architecture that proves it does not exist on the head of `main` (variance F — the three mechanisms sit on three `feature/E1-*` branches, all REQUEST CHANGES, and the head build carries the scaffold only); the first executed result does not exist (variance E — 46 of 46 Test Cases Blocked); and R013's avoid stage landed its columns in TBL-004 and not in CLS-025 (variance G). The Construction plan is credible in shape and its E-2 convergence plan carries the five approved change requests and the two avoid stages — but the forecast base it quotes is a per-iteration figure (findingKey F2), so the credibility carries the same Major on the plan.

**Verdict on the lens: No-Go.** The milestone cannot be sanctioned while the executable architecture does not exist on the head, the first execution result does not exist, and R013's avoid stage is unlanded — three unmet exit criteria (EC-30, EC-31, EC-33) carry into Elaboration E-2 with their wording intact. No Critical is open by this lens. Not this lens's ask: the sanction question is run once the Review Coordinator finds the review satisfactory.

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
<!-- review: Elaboration I1 -->

Closures this lens materialized at this milestone, tool calls first (4 × `resolve_artifact_finding` in the reconciliation state), narrative second:

| Finding | Disposition | Basis |
|---|---|---|
| Iteration Plan#F1 (Minor, contained-defect, this lens's second record of the one defect) | **Resolved** | The defect is fixed: the plan removed every restated build observation — work items 14–15 and the critical-chain legend now cite the Risk List's R011 row; neither "50524225789" nor "ab5379b" occurs anywhere in the current Iteration Plan content. One fact, one place. |
| Software Architecture Document#F5 (Info observation — the asserted COMP-001 → NFR-006 Derives edge) | **Resolved** | The observation's recommendation was executed at the Architecture Baseline exactly as it ordered: the Traceability table's COMP-001 Derives row now reads "NFR-001, NFR-006, NFR-008, NFR-009, CON-012, CON-019, R006", the Quality table carries the browser-compatibility row, and the trace tree returns NFR-006 → COMP-001 [Derives]. |
| Test Evaluation Summary#F3 (Minor, contained-defect) | **Resolved** | Test Scope now scopes "the twelve cross-cutting mechanisms SS-01..SS-12 of the Supplementary Specification" (M1, Scope, and Conclusions all carry it) — the boundary matches the twelve the specification declares. |
| Test Evaluation Summary#F4 (Minor, contained-defect) | **Resolved** | The head-of-main row no longer restates a run id — it cites "the Risk List's R011 row, the observation's owner — not restated here"; the declared build-of-record row remains current. |

Actions this review orders, by owner and deadline:

| Finding | Owner | Deadline | What closes it |
|---|---|---|---|
| Use-Case Model#F4 (Major, trace-gap) | System Analyst | next System Analyst turn — before the LCA gate is asked | Formal Trace Registration of the two COMP-003 Realizes edges against the SAD's current row, so the tree reads them clean |
| Iteration Plan#F2 (Major, consumed-defect) | Project Manager | at the E-2 plan, when it becomes the current plan | Remove the quoted per-iteration figures; the E-2 forecast base is the closed-phase actual (Inception: 21,539,828 tokens) or the Elaboration phase actual recorded at phase close; cite the Iteration Assessment and R007 by id instead |
| Design Model#F1 (Minor, contained-defect) | Database Designer | next Database Designer turn | Delete the stale "section does not exist yet" sentence and the relocation instruction from the Feed-back block; keep the subject-column content and the section map's correct statement |
| The five Code Reviewer Majors (Implementation Model#F1..#F5) | Implementer | first Implementation work of E-2 | Not this lens's findings; recorded in the Code Reviewer lens's ledger and re-reviewed there |

Findings from other lenses on the same artifacts are that lens's to close — none touched here. No finding of this lens was closed as Rejected or Deferred at this milestone.

### Management Reviewer lens
<!-- review: Elaboration I1 -->

Closure acts of this lens at this LCA milestone, tool call first, narrative second:

| Finding | Disposition | What was verified (tool result backing it) |
|---|---|---|
| Iteration Plan#F1 (Minor, contained-defect, Inception I3) | **Resolved** | The plan removed every restated build observation: the plan states no build observation of its own; work items 14–15 and the critical-chain legend cite the Risk List's R011 row by id; neither `50524225789` nor `ab5379b` occurs anywhere in the current Iteration Plan content. Resolution materialized via `resolve_artifact_finding` (index 0, Resolved) before this text. |

Prior MR findings on Risk List and Iteration Assessment: none open (`read_artifact_findings` returned empty for both; Risk List#F1 was closed at the LCO re-review). Nothing carried as Deferred or Rejected. The one defect found persisting was re-recorded under its own key: none.

**Actions this review orders, by owner and deadline:**

| Finding | Owner | Deadline | What closes it |
|---|---|---|---|
| Iteration Plan#F2 (Major, consumed-defect) | Project Manager | at E-2 planning, when E-2 becomes the current plan | Remove the quoted per-iteration figures (59,110,372 tokens / 1:55:33 / 773,296 characters) from the Next Iteration Plan; the E-2 forecast base is the closed Inception phase actual (21,539,828 tokens / 1.2 h / 60 min queue) or the Elaboration phase actual recorded at the phase close; cite the Iteration Assessment and the Risk List's R007 row by id instead of restating the E-1 measurement |
| Iteration Assessment#F1 (Major, consumed-defect) | Project Manager | its next Project Manager turn | Reconcile the three Inception metric tables with the closed-phase actual of record in both currencies: either reconcile by naming which figures are the per-iteration recorded ledger and which is the closed-phase total the system keeps, or restates the comparison base to the figures its own tables carry (31,314,560 tokens / 39 invocations) |
| All other findings open project-wide (5 Code Reviewer Majors IM#F1..#F5; Use-Case Model#F4 trace-gap; Design Model#F1 Minor) | their lenses' owners | per those lenses' blocks | Not this lens's to close or re-order; they belong to the Code Reviewer and Reviewer lenses' ledgers |

No Critical exists and no Critical-escalation ask is raised by this lens. Gate B (the LCA confirmation ask to STK-001) is NOT asked at this gate — three exit criteria are unmet and eleven Major finding-records stand open project-wide; the record states the sanction question is this lens's once, at the next gate-relevant ask, once the Review Coordinator finds the review satisfactory.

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
<!-- review: Elaboration I1 -->

```plantuml
@startmindmap
title LCA milestone review - Reviewer lens disposition, Elaboration E1

* Review Record\nDispositions
** The architecture gate holds on design
*** Software Architecture Document\nApproved - 15/15 points
*** Design Model\nApproved with one Minor fix - 19/20
*** Use-Case Model\nApproved with one Major fix - trace registration
*** Supplementary Specification\nApproved - 9/9
*** Vision\nApproved - 11/11
** Planning and control honest
*** Risk List\nApproved - 10/10, live-trace verified
*** Iteration Plan\nApproved with one Major fix - forecast source
*** Test Evaluation Summary\nApproved - 8/8, prior defects closed
*** Development Case\nApproved - 12/12
*** Test Case\nApproved - 46 honest Blocked verdicts
*** Change Request\nApproved - live registry match
** LCA milestone not sanctioned
*** Three exit criteria unmet\nEC-30 unmerged mechanisms
*** EC-31 no executed result\nEC-33 R013 avoid stage not landed
*** Two Major findings of this lens open\nplus five Code Reviewer Majors
*** No Critical finding exists\nRemedy is Elaboration E2, never a scope cut
@endmindmap
```

### Business Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Verdict: [BR-OK-INACTIVE] — Discipline NOT APPLICABLE per DC §4**

The DC §4 classification recorded by the Process Engineer at LCA (read 2026-12-20T09:48:08Z):
`isBusinessProcessLed = false` — "Re-evaluated against the Elaboration baseline. business-process-led = false: the declared scope models no business process — FR-001, FR-002, FR-007 and their derived companions are system use cases the portal supports by recording clockings, publishing news and reading AD (CON-006); the declared rules (CON-001..CON-005, CON-021) are constraints and NFRs, not a to-be process." `real-time-system = false` on the same record.

The Inception verdict (BR-OK-INACTIVE, LCO iteration 3) is sustained: Elaboration re-evaluated the classification and it did not flip. The BPA takes no turn at LCA — no Detailed Business Process Analysis was run, and the Use-Case Model correctly carries no business use case, business worker or business entity: its eleven UCs refine FR-001..FR-011 under the Requirements discipline.

Conclusion: BM discipline remains correctly INACTIVE. No findings, no recommendations. The LCA milestone may proceed without BM contributions; the Review Coordinator and Management Reviewer treat Business Modeling as out-of-scope at this milestone.

```plantuml
@startuml
title Business Reviewer lens — LCA milestone (Elaboration E1): classification gate, verdict BR-OK-INACTIVE

state "S1 inventory at LCA" as S1
S1 : Process Engineer DC §4 record — get_dc_classification
S1 : isBusinessProcessLed = false (re-evaluated at the Elaboration baseline)

state choice <<choice>>

state "S_INACTIVE: BM discipline NOT APPLICABLE" as SIN
SIN : BPA takes no turn at LCA — Detailed Business Process Analysis not run
SIN : no BUC, no business worker, no business entity in the Use-Case Model
SIN : eleven system-level UCs refining FR-001..FR-011 stand under Requirements
SIN : zero business sections = the classification's consequence, never a defect
SIN : no findings, no recommendations

[*] --> S1
S1 --> choice
choice --> SIN : [isBusinessProcessLed is not true]
SIN --> [*]

note bottom of SIN
  Inception verdict sustained: BR-OK-INACTIVE (LCO, iteration 3).
  MR and RC may treat Business Modeling as out-of-scope at LCA;
  the LCA milestone may proceed without BM contributions.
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
