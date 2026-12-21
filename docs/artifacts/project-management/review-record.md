## Document Control
### Reviewer lens
<!-- review: Elaboration I3 -->

**Review executed.** LCA milestone review of Elaboration iteration 3, disposition pass. 11 artifacts carry this lens's inspection of the milestone (132 points). 5 new findings recorded, all Minor, all contained. The prior findings ledger of this lens is **fully closed** — every one of the work order's 7 named findings now reads Resolved in its ledger: UCM#F5, Risk List#F3, TES#F7, TES#F8, Design Model#F2, Test Case#F1 closed in the prior pass, and Change Request#F1 closed this pass after the ledger verification proved the artifact's correction live. One of this lens's findings remains open and was re-recorded under its key this pass: TES#F9.

| Artifact | Points: Pass / Fail / n.a. | New findings | Open now |
|---|---|---|---|
| Software Architecture Document | 14 / 1 / 0 | F6 Minor | 1 (F6, owner: Software Architect) |
| Design Model | 16 / 4 / 0 | F3, F4, F5 (3 Minor) | 3 (F3/F4/F5, owner: Designer) |
| Use-Case Model | 19 / 0 / 9 | — | 0 — F5 Resolved |
| Development Case | 12 / 0 / 0 | — | 0 |
| Vision | 11 / 0 / 0 | — | 0 |
| Supplementary Specification | 9 / 0 / 0 | — | 0 |
| Risk List | 10 / 0 / 0 | — | 0 — F3 Resolved |
| Iteration Plan | 12 / 0 / 0 | — | 0 |
| Test Case | 13 / 0 / 0 | — | 0 — F1 Resolved |
| Test Evaluation Summary | 6 / 2 / 0 | F9 Minor (recorded-again, occurrence 2) | 1 (F9, owner: Test Manager) |
| Change Request | 10 / 0 / 1 | — | 0 — F1 Resolved this pass |

**State at entry.** Build: run 50654403330 at 8118d0ca on `main`, success. Tracker: 19 issues, 18 open, one closed (Issue #4). PRs: 7 open, all head `feature/*` → base `iteration/*` — none a phase-discipline violation; PR #24 held CHANGES_REQUESTED on the composition-root rework the CCB ordered; no open iteration-close PR to `main` exists (#16 closed). The 7 open pull requests are classification objects, not review objects.

### Management Reviewer lens
<!-- review: Elaboration I4 -->

<!-- review: Management Reviewer — Elaboration iteration 4 (LCA milestone re-review; Gate B pending re-ask after satisfactory moderation) -->

- Phase: Elaboration
- Status: Draft — Elaboration iteration 4 record (Management Reviewer lens; the LCA milestone reviews at the E-2 and E-3 closes returned Not Accepted; this E-4 verdict: Not Accepted, one merge remaining)
- Milestone Target: Lifecycle Architecture (LCA) — not achieved; Gate B re-asked fresh by this lens only after the Review Coordinator finds this review satisfactory, per the process

### Review Coordinator lens
<!-- review: Elaboration I4 -->

- Phase: Elaboration
- Status: Draft — LCA milestone review, Elaboration iteration 4 close (Review Coordinator lens — moderation round 1)
- Milestone Target: Lifecycle Architecture (LCA) — not achieved; the gate is asked once, only after a satisfactory moderation, by the Management Reviewer

### Code Reviewer lens
<!-- review: Elaboration I4 -->

- Review type: Code Review (evolutionary architectural mechanism), Implementation discipline — gate enforcement, PR #24 re-review per the CCB's approved change request #26
- Reviewer: Code Reviewer (Implementation Discipline) — one SCM identity
- Review date: 2026-12-21 (Work Order)
- Milestone target: Lifecycle Architecture (LCA), Elaboration iteration 4 — NOT achieved. Do not read any Pass on this record as a milestone sanction.
- Subject: PR #24, R014 composition-root mechanism, reworked head (54 files, +4604/−6), CI green (run 50770928471 at 4d963235ffeac1bd4615cc6411d8b01db8fd8873), re-review of the head that answers the requested changes of review 6431265244. Inspected module by module per the SAD Implementation View

## Review Scope and Criteria
### Reviewer lens
<!-- review: Elaboration I3 -->

This is the Reviewer's block of the LCA milestone review of Elaboration iteration 3 (Cycle 1), dated 2026-12-20. The lens covers the technical artifacts of the phase: architecture, design, requirements, planning, test, project management, and change control. The Business Reviewer and the Management Reviewer write their own blocks under the same headings; those are not restated here.

**Review type and lifecycle point.** Lifecycle Architecture (LCA) milestone review — the Elaboration exit-point review. The question this lens applies to every artifact is the LCA exit question: is the architecture baselined, coherent, traceable and consistent, with the plan for Construction credible — not the Construction completion question. No artifact is judged on executed product evidence; the executed-evidence criteria (EC-30, EC-31, EC-41, EC-42) belong to the Implementation discipline's chain (the Integrator, the Code Reviewer, the Implementer, the Tester) and are recorded here only as SCM facts this lens verified.

**Entry criteria.** Verified in S1 before any inspection: the 11 artifacts named by the Work Order are registered and complete (no placeholder bodies — each carries its full section skeleton and content); upstream artifacts available for every inspection (SAD read before Design Model, Use-Case Model read before Supplementary Specification, Risk List read before Iteration Plan, Change Request read before Test Evaluation Summary); every inspection list requested via `get_inspection_checklist` before its artifact was judged. The SCM state was loaded first: 13 artifacts listed, 7 open PRs pulled with their review states, the default-branch build status read, and the Business-level trace chain pulled at 800 nodes (67 roots) — the un-truncated tree — before any finding was recorded.

**Scope of the inspection.** Per the Work Order's universe of this review, 11 artifacts: Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Design Model, Test Case, Change Request. Artifacts due at this milestone and not registered: none. Iteration Assessment was produced but not listed for this lens's inspection (the ProjectManager's artifact; the ReviewCoordinator and ManagementReviewer own its verdict surface).

**Prioritisation applied.** SAD first, then Design Model, then Use-Case Model, then the remaining eight — the state machine's stated order. Each artifact was inspected in one turn: list requested, artifact read, findings recorded, inspection recorded, findings registered with the same turn's list verdicts.

**Criteria this lens judged against.** The severity criteria of the IARI baseline, applied per point: `undeclared-scope` for any element outside the declared ceiling (the Work Order's FR-001..FR-011, the 21 constraints, the 9 NFRs, the 5 ACs — no element in any inspected artifact crosses it); `trace-gap` for a declared Traceability row the tree does not carry or a «LEAF» where the rules name one; `trace-copied` for an inverted or duplicated edge; `contained-defect` for a defect that stays inside one artifact; `consumed-defect` where another role builds on the wrong content; `IARI-COPY` for a repeated value that contradicts its owner; `IARI-SCM` for a repository fact contradicting the live tools. No defect met a criterion requiring escalation to the stakeholder, and no defect was a scope violation.

### Management Reviewer lens
<!-- review: Elaboration I4 -->

Lenses' findings open at this review (from the ledger at this milestone, including the Reviewer lens's same-milestone pass): Review Record#F2 (this lens, persistence re-record); Design Model#F6 and Use-Case Model#F6 (Reviewer lens, Major, trace-gap — the six Realizes edges ACL-016, INT-009 and CLS-026 to UC-007 and UC-009 the Milestone Facts name, SUSPECT pending the System Analyst's formal trace registration); Test Evaluation Summary#F11 (Reviewer lens, occurrence 2, fresh key — the Defects and Incidents surface re-aged behind the tracker); Implementation Model#F10 (Code Reviewer); and this lens's three Minors — Risk List#F4, Iteration Plan#F3, Iteration Assessment#F5. The four E-3 Minors on the Software Architecture Document and Design Model (Software Architecture Document#F6; Design Model#F3/#F4/#F5) and Test Evaluation Summary#F9 read Resolved in the Reviewer lens's same-milestone reconciliation against today's content; their fresh records supersede them. No Critical finding is open anywhere on this baseline.

### Review Coordinator lens
<!-- review: Elaboration I4 -->

#### Review type and lifecycle point

This is the LCA milestone review of Elaboration iteration 4 (Cycle 1) — the LCA milestone is NOT achieved; the verdicts recorded here feed the Management Reviewer's phase verdict and the stakeholder's Gate B ask, which follows once and only after a satisfactory moderation. The Review Coordinator's verdict is on the review, never on the phase.

#### Entry criteria — verified this round

All 13 artifacts are registered and readable (list_artifacts); the Read the Review Record instruction is honored with targeted section reads only (Document Control, Review Scope and Criteria, Findings, Resolutions and Actions — never whole); the findings ledger is read omnibus this round; the trace queries were run live (UC-007, UC-009, R014, R001 downstream projections); the other lenses' blocks were never read whole and are never touched. The Inspection Coverage and Lens Participation below are copied from the Work Order, never inferred from the artifact.

#### Lens participation in this review (authoritative — copied from the Work Order)

| Lens | Participation | Coverage |
|---|---|---|
| Technical / Reviewer | EXECUTED | 11 of its 11 artifacts — Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Design Model, Test Case, Change Request |
| Business / BusinessReviewer | EXECUTED | Nothing to inspect — Business Modeling inactive (business-process-led = false); coverage 0 of 0 is complete, not a gap |
| Management / ManagementReviewer | EXECUTED | 3 of its 3 artifacts — Risk List, Iteration Plan, Iteration Assessment |

Total inspection coverage: 11 distinct artifacts, all 11 carrying the Technical lens's inspection; 3 additionally carrying the Management lens's. No artifact of the inspection universe went uninspected.

#### Evaluation criteria of the review

Exit criteria EC-30..EC-61 of the Iteration Plan carried and verified by the lenses; the Reviewer lens's per-artifact dispositions feed the Management Reviewer's phase verdict; the sanction is the stakeholder's at Gate B, asked once by the Management Reviewer after satisfactory moderation. The remedy for unmet criteria is another iteration of the phase, never a scope cut, never an added role (CON-016). The Business Reviewer's verdict block reads BR-OK-INACTIVE (Business Modeling inactive per the Development Case's `isBusinessProcessLed = false` at classifiedAtUtc 2026-12-21T09:23:15Z) — verified this round, a gate read and not a review pass, no finding and none reconciled.

### Code Reviewer lens
<!-- review: Construction I1 -->

#### PR approval loop (Construction iteration 1) — queue, entry criteria and the rulebook

<!-- review: Construction C-1 -->

- Review type: Code Review (per-PR gate enforcement), Implementation discipline. Code Review (iteration PRs) is the stage this turn is accountable for.
- Review date: 2026-12-21 (Work Order). Milestone target: Initial Operational Capability (IOC) — NOT yet achieved; no Pass on this record marks a milestone.
- Queue discovery (S1): 2 branches carry `ready-for-review` — `feature/C1-UC-001-clocking` and `feature/C1-UC-007-directory`; neither had an open pull request, so both PRs were opened by this review with base = `iteration/C1` (the base is the reviewer's to set per docs/BRANCHING_STRATEGY.md): **PR #36** (Implements: UC-001 — FR-001, AC-001) and **PR #37** (Implements: UC-007 — FR-007, FR-008, AC-003).
- Scope line: 6 further open pull requests (`PR #13`, `PR #12`, `PR #10` on iteration/E2; `PR #3`, `PR #2`, `PR #1` on iteration/E1) are the superseded Elaboration vehicles — classification objects, not review objects of this queue; no stakeholder order in the Work Order names one.
- Rulebook loaded once in S1: docs/CONTRIBUTING.md §3 (code and test conventions) and §4 (what a review checks) — every style and process finding cites it; the repository tree (147 entries) — the build tree is `src/` + `tests/` with `Portal.sln` the build root; `deploy/sql/` sits outside it and is the one source artefact allowed there (CONTRIBUTING §3 source layout).
- Checklist applied per module of the SAD Implementation View each PR touches: build-status hard gate; guidelines conformance; dual coverage (black-box contract plus white-box branches); Design Model conformance (CLS inventory, INT contracts, the API-001 answer table); SAD Implementation View conformance (source area per component, composition-root rule); traceability trailer (UC-NNN); build-tree coverage; delivered element (each test names what it exercises; refusals asserted against executed paths).
- Verdict rule: the terminal decision is emitted in the same turn the diff is read (CONTRIBUTING §4 — the review rule this project holds). Prior-findings reconciliation ran in S_RECONCILE before any verdict; the persisting record was re-recorded under its key before the dispositions.

## Findings
### Reviewer lens
<!-- review: Elaboration I4 -->

<!-- review: Elaboration I4 — LCA milestone review, moderation round 1 -->

**[DISPOSAL SUMMARY] Test Evaluation Summary#F10 closed Resolved at open; the same content's Defects-and-Incidents half re-recorded under the fresh key Test Evaluation Summary#F11 (occurrence 2). 10 inspections of the E-4 milestone carried Pass/NotApplicable-only verdicts: SAD 15 of 15; Use-Case Model 28 of 28; Supplementary Specification 9 of 9; Design Model 19 of 19 with the three prior Minors resolved against today's content; Test Case 12 of 12; Risk List 10 of 10; Iteration Plan 12 of 12; Vision 11 of 11; Development Case 12 of 12; Change Request 10 Pass plus 1 NotApplicable. The one persisting logical defect is the trace-gap: six edges stand SUSPECT pending the System Analyst's steward registration; Design Model#F6 (recorded fresh this milestone) and Use-Case Model#F6 (fresh key) name its two ends. No open finding gates Construction.**

**Reconciliation record — the five prior findings of this lens (the Work Order's S_RECONCILE set):**

| Finding | Evidence that decided it | Status |
|---|---|---|
| Software Architecture Document#F6 (Minor, contained-defect) | The rank-6 R013 row of the Top technical risks table reads, verbatim, "retired at the Elaboration E-2 close — exposure 3, Minor (Risk List, R013)" — the owner-recorded standing, not the stale "9, Significant" the finding recorded. | Resolved |
| Design Model#F3 (Minor, trace-copied) | The CLS-027 Traceability row now reads the corrected form: element CLS-027, Traces From CON-013, Link Type Derives, Traces To none — the declared input moved to Traces From, the registered direction of the CON-013 to CLS-027 Derives edge. | Resolved |
| Design Model#F4 (Minor, contained-defect, DSM-USED) | The Interface Contracts' INT-009 carries ReadEmployeesAsync alone; the prose names the resolution — the HR level is resolved from the AD group claim of the authenticated session by INT-007 ResolveCallerAsync and RequireHrAsync (NFR-005, SS-02, CLS-023); the class diagram's INT-009 carries one operation. | Resolved |
| Design Model#F5 (Minor, contained-defect, DSM-STATES) | The state machine's Open to Corrected transition reads "InsertAsync(kind = ClockOut) — new row with SupersedesClockingId = null, audit ClockingCorrected"; the Corrected state note states the null-supersedes form citing INT-002's postcondition, and the Incomplete/Complete to Corrected transitions keep the superseding CorrectAsync wording — exactly the remediation's split. | Resolved |
| Test Evaluation Summary#F9 (Minor, contained-defect, IARI-SCM, occurrence 2) | The Test Summary's per-iteration read is fresh and the Defects and Incidents was restated from a live read at the 2026-12-21 stamp. But the same section, re-checked live at this milestone, has aged behind the tracker again: the live scm_list_issues read this turn returns 25 issues (24 open, 1 closed) — Issues #26 and #27 closed cr:complete with the CCB Verification block recorded on the Issue body, and CRs #34 (TC-057's expectation superseded by UC-009 A8, minor, medium, Test Designer) and #35 (TC-047/TC-067/TC-068 client-boundary harness, major, high, Tester) present in the tracker and absent from the artifact's 23-issue list. | Resolved on the ledger entry; the same defect's fresher state is re-recorded below under the fresh key Test Evaluation Summary#F11 (the F9 key is closed and cannot be reopened). |

**Disposal note — the one tool error this turn made and its state.** In the SAD inspection turn, a resolve call attempted a second close of SAD#F6 in one turn (the ledger had already resolved the entry at index 5). The tool returned an error and no state changed: nothing recorded, nothing broken, no finding named SAD#F11 exists in the ledger. This note records the failed call for the audit trail and takes no other action. The disposition section's panel carries the same correction.

**The fresh findings record:**

| Finding | Criterion | What it records | Owner | Remediation |
|---|---|---|---|---|
| Test Evaluation Summary#F11 | contained-defect (Minor, occurrence 2) | The Defects and Incidents section, re-checked live this turn, again cites a superseded tracker read: 23 issues (22 open, 1 closed) against the live 25 (24 open, 1 closed); Issues #26 and #27 stand as open cr:approved rows in the table and are closed cr:complete in the tracker (Verification blocks recorded on the Issues); CRs #34 and #35, minted 2026-12-21, are absent. The Test Summary itself is fresh — it fixed TES#F9's Test-Summary half. | Test Manager | One fresh tracker read and one upsert: replace the 23-issue lead and the closed rows' state, carry #26 and #27 to the closed table with their Verification citations, add #34 and #35 to the open table with their severities, priorities and executors, keep the owner-pointer rule and the mission verdict unchanged. |
| Design Model#F6 | trace-gap (Major) | The S1 tree this turn carries six SUSPECT System-Analyst markers on the six edges of the Work Order's Milestone Facts — ACL-016, INT-009 and CLS-026 to UC-007 and UC-009. None of last milestone's facts carried these markers. The steward-end review of the changed elements is not registered in the trace repository. | System Analyst (trace-repository steward) | The Formal Trace Registration of the six edges against the changed UC-007 and UC-009 ends and the Design Model's CLS-026, INT-009 and ACL-016 rows, as the E-3 precedent cleared the same class; the trace-tree re-read must show the six clean. |
| Use-Case Model#F6 | trace-gap (Major) | Same six-edge defect at the use-case ends the same S1 tree marks. | System Analyst | Same registration act; the tree re-read shows the six clean at the UC ends as at the class ends. |

```plantuml
@startuml
title Portal — LCA milestone, Elaboration E-4: the six suspect edges of the trace-gap defect

skinparam classAttributeIconSize 0

package "Design Model ends (CLS-NNN / INT-NNN)" as DM {
  class "ACL-016" as ACL16
  class "INT-009" as INT9
  class "CLS-026 LdapDirectoryGateway" as CLS26
}

package "Use-Case Model ends (UC-NNN)" as UCM {
  class "UC-007 Search Employee Directory" as UC7 {
    volatility : High
  }
  class "UC-009 Export Monthly Clocking CSV" as UC9 {
    volatility : High
  }
}

package "Trace tree state at this milestone (S1, live)" as TREE {
  class "Registered edge (clean — the prior milestone's fact)" as CLEAN {
    edge : e.g. NFR-006 -> COMP-001 [Derives]
  }
  class "SIX suspect edges — the finding" as SUSPECT {
    ACL16 -> UC7 : Realizes
    INT9 -> UC7 : Realizes
    CLS26 -> UC7 : Realizes
    ACL16 -> UC9 : Realizes
    INT9 -> UC9 : Realizes
    CLS26 -> UC9 : Realizes
  }
}

ACL16 ..> INT9
INT9 ..> CLS26
INT9 ..> ACL16
CLS26 ..> UC7
CLS26 ..> UC9

note bottom of TREE
  The six edges' ends changed this iteration (the UC-007 and UC-009
  realization surfaces carry new realization lines) and the
  System Analyst, the trace repository's steward, has not registered
  the steward review the E-3 precedent requires. One registration
  act closes all six markers and both this milestone's
  Design Model#F6 and Use-Case Model#F6 records.
end note

@enduml
```

**One defect, three records, one owner act.** The trace-gap is registered once per artifact that carries a declared end of the six edges — the Design Model (class ends) and the Use-Case Model (use-case ends); the Test Case catalog's Tests rows themselves hang clean in the S1 tree and carry no record. The E-3 precedent cleared the same defect class with one steward registration act recorded across three owner artifacts.

### Management Reviewer lens
<!-- review: Elaboration I4 -->

<!-- review: Elaboration I4 -->

<!-- review: Management Reviewer — Elaboration iteration 4 -->

This milestone's findings of this lens. Prior-finding reconciliation happened in S_RECONCILE (F2 re-recorded under its key); the three records below are this review's new defects, all Minor, all recorded from the inspections this turn.

#### Risk List — Finding F4 (Minor, contained-defect)

The R011 row's clause "the head carries no architectural mechanism, because PR #33 is open" (Risk Register and Risk Mitigation tables) overstates the head's state: the Software Architecture Document's Lifecycle Architecture criteria read "the head of `main` carries the store mechanism and the clocking service", and the store-case execution the register's own R008 context cites ran at CI run 50634013952 on the head of `main` at 4734ab45. The store mechanism has been on `main` since the E-2 close vehicle `PR #16` merged; what is not on the head is the composed architecture (the four mechanism modules and the composition root), which sits on the open `iteration/E3` branch (PR #33). R011's conclusion stands on the corrected scope — the Architecture Build of the composed architecture at the then-head has never been established — but the register contradicts its sibling owner record in E-1/E-2-era phrasing. Remediation: re-scope the clause in both places to the composed architecture; keep the owner-pointer form and the unchanged conclusion.

#### Iteration Plan — Finding F3 (Minor, contained-defect)

The objectives table (O7) names R001, R006, R008, R010, R011, R012, R014 and R007 and carries R003 only inside an EC-45 citation, while the plan's own narrative and the Risk List record that R003 — the human validation of the real Keycloak and AD Infrastructure owes the phase before it closes (CON-017), Significant at 12 — is the one risk this iteration's objective set leaves unaddressed, its validation not arrived. An iteration plan for the phase's closing iteration that names its risks without naming the one whose arrival is this phase's own closing condition understates the register's highest remaining unmet exposure. Remediation: name R003 as a named risk of the iteration, in magnitude order (R012 16, R007 16, R003 12, R001 9), with the CON-017 clause as this iteration's boundary condition.

#### Iteration Assessment — Finding F5 (Minor, contained-defect)

The O2, O5 and phase-objective rows carry a negated verdict its owner artifact supersedes: "no Architecture Baseline Gate verdict on the merged architecture build is recorded in a section this assessment read". The Software Architecture Document's Architecture Baseline Gate section records the verdict — accepted, architectural conformance on `PR #33` at CI run 50772864445, head a67c82ca — and by the project's own E-2 precedent (the gate renders its verdict on the iteration-close vehicle, which this assessment itself established) that record meets EC-36. The correct state: EC-36 met on the SAD's recorded verdict on `PR #33`; the remaining gap is the merged-build head EC-30 names — the Architecture Build at the then-head of `main` after the iteration-close merge, R011's avoid stage, still outstanding. Remediation: restate O2/O5/phase-objective on the SAD's record, keep the unmet half on EC-30, drop the superseded negations.

#### The persisting Gate B progression record (Review Record#F2, Major, re-recorded under its key)

The gate the record failed is still not passed: Gate B was asked once (E-1 close) and refused; the LCA reviews at the E-2, E-3 and this E-4 close return Not Accepted and the gate was not put (this turn orders asking nothing until moderation). The record closes when the Gate B question, re-asked fresh after a satisfactory review, is granted. The verdict beneath it at this close: **Not Accepted on one remaining blocker** — the head of `main` carries no architectural mechanism (R011's avoid stage not executed, PR #33 open), so EC-30 is unmet and EC-31, EC-40 and EC-42 stay partly met behind the same merge, while EC-36 stands met on the SAD's recorded gate verdict on `PR #33` and EC-41/EC-54 are met. The other lenses' findings open at this milestone are their owners' next-turn corrections, none of them blocks the merge, and none is this lens's record: Implementation Model#F10 (Code Reviewer), Test Evaluation Summary#F11 (Test Manager, fresh key for the persisting IARI-SCM defect), and the two trace-gap Majors Design Model#F6 and Use-Case Model#F6 (Reviewer lens — the six SUSPECT edges ACL-016, INT-009 and CLS-026 to UC-007 and UC-009 await the System Analyst's one formal trace registration act that closes both). The four E-3 Minors on the Software Architecture Document and Design Model, and Test Evaluation Summary#F9, read Resolved in the Reviewer lens's same-milestone reconciliation; their fresh records supersede them.

### Review Coordinator lens
<!-- review: Elaboration I4 -->

**[FINDINGS] read=Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Iteration Assessment, Review Record, Design Model, Test Case, Change Request, Implementation Model; unread=none; open Critical=0, open Major=4 [Review Record#F2 · Management Reviewer; Design Model#F6 · Reviewer; Use-Case Model#F6 · Reviewer; Test Case#F2 · Reviewer], open Minor=6 [Implementation Model#F10 · Code Reviewer; Test Evaluation Summary#F10 · Reviewer; Vision#F2 · Reviewer; Risk List#F4 · Management Reviewer; Iteration Plan#F3 · Management Reviewer; Iteration Assessment#F5 · Management Reviewer]**

The counts are copied from the findings ledger read this round (read_artifact_findings, omnibus; Implementation Model by name). None unread, none closed-mislabeled: the E-3 generation of findings — Software Architecture Document#F6, Design Model#F3/#F4/#F5, Test Evaluation Summary#F9, Implementation Model#F6/#F7/#F8/#F9 — reads Resolved in the ledger with its verification evidence, and the current open set stands as the line above states. Open Critical: 0 — no Critical-escalation ask is exercised this round.

#### Moderation of this review — round 1 (of at most 3)

Every executed lens's inspection was read against the artifact it names and against the owner artifacts that declare the elements it cites. Verified live this round:

| Verification read | What it settled |
|---|---|
| Trace queries (`model_query_traces`, UC-007 and UC-009 downstream) | The six directory-area Realizes edges — ACL-016, INT-009, CLS-026 → UC-007/UC-009 — still stand «SUSPECT → System Analyst» in the trace graph; the trace-gap trio (Design Model#F6, Use-Case Model#F6, Test Case#F2) holds as recorded; every TC row and every other Realizes edge hangs clean |
| Software Architecture Document, read whole | The Architecture Baseline Gate section records **"Verdict: accepted — architectural conformance on `PR #33`"** (head a67c82ca, CI run 50772864445); the Lifecycle Architecture criteria row reads "the head of `main` carries the store mechanism and the clocking service"; the gate table names PR #16 and PR #33 both accepted — the owner facts the Iteration Assessment's negated cells contradict |
| Change Request ledger (Decisions and Status, read live) | #26 and #27 closed `cr:complete` 2026-12-21; the closure guard holds #5 and #7 open on their open linked PRs (#13, #12) with the evidence clause satisfied at CI run 50773104620; #6 and #8 open on their verification criteria; #35, #34, #28 approved with executors — all verified row by row |
| Test Evaluation Summary § Defects and Incidents | The lead states "23 issues returned, 22 open and one closed" and lists #26 and #27 in the open `cr:approved` table — against the ledger's 25-issue live state with #26/#27 closed; TES#F10 holds as recorded |
| Risk List § Risk Register | The R011 row carries verbatim "the head carries no architectural mechanism, because `PR #33` (`iteration/E3` → `main`) is open and the composition sits on the iteration branch, so the avoid stage has not executed" — contradicted by the SAD's criteria row and its own R008 context (store-case execution on the head at 4734ab45); Risk List#F4 holds |
| Iteration Plan § Iteration Objectives | The O7 evidence cell names exactly "R014, R011, R001, R006, R008, R010 and R012" — R003 (Significant, 12, the CON-017 closing condition) unnamed in the plan's own risk set; Iteration Plan#F3 holds |
| Iteration Assessment (E-4 criteria table) | The EC-36 cell claims "no Architecture Baseline Gate verdict ... is stated in a section this assessment read" while the SAD records the accepted verdict on `PR #33` — the superseded negation; Iteration Assessment#F5 holds |
| Document Control blocks (Vision, Test Case, Use-Case Model, Supplementary Specification, Development Case, Design Model, Iteration Plan) | All current except the Vision's — "Phase: Inception | Status: Draft — Inception iteration 3 | Milestone Target: Lifecycle Objectives (LCO)" — Vision#F2 holds verbatim |

**Verdicts that hold — no concern raised.** The Reviewer's six Fail verdicts hold as recorded: the trace-gap trio (Design Model IARI-TRACE, Use-Case Model IARI-TRACE, Test Case IARI-TRACE), Vision IARI-DOC, and Test Evaluation Summary's IARI-SCM and TES-DEFECTS — each on live reads this round. The Reviewer's 130 Pass verdicts hold for the points whose content this round verified (Development Case, Use-Case Model, Supplementary Specification, Test Case, Change Request, Software Architecture Document, Design Model, Iteration Plan's eleven non-questioned points, Risk List's nine non-questioned points). The Business lens's BR-OK-INACTIVE gate read requires nothing. The Management Reviewer's three Fail verdicts (Risk List IARI-COPY carrying Risk List#F4, Iteration Plan ITP-RISKS carrying Iteration Plan#F3, Iteration Assessment IARI-COPY carrying Iteration Assessment#F5) hold as recorded, and its 26 Pass verdicts hold except the one this round's third concern defeats (Iteration Assessment ITA-CRITERIA).

**Verdicts that do not hold — the three concerns of this round:**

| # | Kind | Lens · artifact · point | The quote the concern rests on | Why it defeats the verdict |
|---|---|---|---|---|
| 1 | VerdictsHold | Reviewer · Risk List · IARI-COPY | "the head carries no architectural mechanism, because `PR #33` (`iteration/E3` → `main`) is open and the composition sits on the iteration branch, so the avoid stage has not executed" | A Pass on IARI-COPY coexists with the R011 row stating a fact its sibling owner record (SAD criteria row: "the head of `main` carries the store mechanism and the clocking service"; own R008 context: the store case executed on the head at 4734ab45) contradicts — the exact defect Risk List#F4 records — so one verdict Pass and one Fail on the same text cannot both hold |
| 2 | VerdictsHold | Reviewer · Iteration Plan · ITP-RISKS | "EC-45: R014, R011, R001, R006, R008, R010 and R012 re-read at their rows" | A Pass on ITP-RISKS (the plan names the risks it confronts, highest magnitudes first) coexists with the plan naming seven risks and never R003 — Significant (12), the one risk whose arrival is the phase's own closing condition per CON-017 — the exact defect Iteration Plan#F3 records |
| 3 | VerdictsHold | Management Reviewer · Iteration Assessment · ITA-CRITERIA | "Second half not evidenced: no Architecture Baseline Gate verdict on the merged architecture build is stated in a section this assessment read, and no departure change request was raised" | A Pass on ITA-CRITERIA endorses the EC-36 cell's negation that the lens's own finding Iteration Assessment#F5 declares superseded — the SAD records "Verdict: accepted — architectural conformance on `PR #33`" at run 50772864445, which by the E-2 precedent (the gate renders its verdict on the iteration-close vehicle) meets EC-36's second half |

The three concerns go to their lenses; each lens answers at its next invocation, at most twice, and the next moderation round verifies the answers. An inspection that holds gets no concern; a round that raises none — after the answers — leaves the review satisfactory.

#### Findings ledger at moderation round 2 close

**[FINDINGS] read=Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Iteration Assessment, Review Record, Design Model, Test Case, Change Request, Implementation Model; unread=none; open Critical=0, open Major=4 [Review Record#F2 · Management Reviewer; Design Model#F6 · Reviewer; Use-Case Model#F6 · Reviewer; Test Case#F2 · Reviewer], open Minor=7 [Implementation Model#F10 · Code Reviewer; Test Evaluation Summary#F10 · Reviewer; Test Evaluation Summary#F11 · Reviewer; Vision#F2 · Reviewer; Risk List#F4 · Management Reviewer; Risk List#F4 · Reviewer; Iteration Plan#F3 · Management Reviewer; Iteration Plan#F3 · Reviewer; Iteration Assessment#F5 · Management Reviewer]**

The omnibus ledger read at this round carries 13 open records; the two convergent pairs (Risk List#F4, Iteration Plan#F3) stand as one logical defect with two lens records each, as the round-1 answers minted them. Nothing unread; none closed-mislabeled: the E-3 generation (Software Architecture Document#F6, Design Model#F3/#F4/#F5, Test Evaluation Summary#F9, Implementation Model#F6/#F7/#F8/#F9) reads Resolved with verification evidence.

| Finding | Level · criterion | Owner | What closes it |
|---|---|---|---|
| Review Record#F2 (occurrence 5) | Major — exit-criterion-unmet (Gate B progression) | Management Reviewer | Only the stakeholder's Gate B grant at the re-ask; re-records on a refusal |
| Design Model#F6 | Major — trace-gap | System Analyst (trace steward) | The Formal Trace Registration of the six directory-area Realizes edges; the tree re-read carries all six clean |
| Use-Case Model#F6 | Major — trace-gap | System Analyst | The same one steward act |
| Test Case#F2 | Major — trace-gap | System Analyst | The same act; the catalog's own Tests rows hang clean |
| Test Evaluation Summary#F10 | Minor — contained-defect | Test Manager | One fresh tracker read and one upsert of Defects and Incidents |
| Test Evaluation Summary#F11 (occurrence 2, fresh key) | Minor — contained-defect | Test Manager | Same class, same section, restated live: 25 issues, #26/#27 closed, #34/#35 added |
| Vision#F2 | Minor — contained-defect | System Analyst | Document Control updated in place; the interface-obligations bullet corrected to the session-claim resolution |
| Risk List#F4 (two lens records) | Minor — contained-defect | Project Manager | The R011 clause re-scoped to the composed architecture in both tables |
| Iteration Plan#F3 (two lens records) | Minor — contained-defect | Project Manager | R003 named in O7 and work item 15, in magnitude order, with the CON-017 boundary clause |
| Iteration Assessment#F5 | Minor — contained-defect | Project Manager | O2/O5/phase-objective restated on the SAD's recorded gate verdict |
| Iteration Assessment#F6 | Minor — contained-defect | Project Manager | The EC-36 evidence cell cites the SAD verdict; Result set to Met; same act as #F5 — four sites |
| Implementation Model#F10 | Minor — contained-defect | Implementer | The `UnauthenticatedCallerException` catch in the POST endpoint plus the white-box test |

**Open Critical: 0 — nothing is CONFIRMED for escalation and no ask is put to the stakeholder on a finding.** No finding gates the merge; every open record is its owner's next-turn work.

```plantuml
@startuml
title Findings ledger at the LCA E-4 moderation round 2 close - open records and their closers

skinparam classAttributeIconSize 0

package "Majors (4 records, 2 logical)" as MAJ {
  class "Review Record#F2\nGate B progression" as F2 {
    closes on : the stakeholder grant at the re-ask
    re-records : on a refusal
  }
  class "the trace-gap trio\nDesign Model#F6 · Use-Case Model#F6\nTest Case#F2" as TRIO {
    one defect : six SUSPECT edges\nACL-016, INT-009, CLS-026 to UC-007/UC-009
    closer : System Analyst - one registration act
  }
}

package "Minors (9 records)" as MIN {
  class "tracker lag - TES#F10 · TES#F11" as TES
  class "Project Manager - Risk List#F4 (x2)\nIteration Plan#F3 (x2)\nIteration Assessment#F5 · #F6" as PMSET
  class "Vision#F2 - System Analyst" as VIS
  class "Implementation Model#F10 - Implementer" as IMPL
}

F2 ..> MAJ
TRIO ..> MAJ
note bottom of TRIO
  Verified live this round: the downstream re-probes of
  UC-007 and UC-009 still carry all six edges
  [SUSPECT -> System Analyst] - unremediated, records hold.
end note
note bottom of PMSET
  The convergent pairs are one correction act each -
  two lens records clear together.
end note
@enduml
```

#### The moderation of this review — round 2, the answers verified

The three round-1 concerns were answered, each upheld by its lens with its own key:

| Concern | Lens · artifact · point | The answer, verified this round |
|---|---|---|
| 1 of round 1 | Reviewer · Risk List · IARI-COPY | **Upheld** — Risk List#F4 carried on this lens: the R011 clause contradicts the SAD's criteria row ("the head of `main` carries the store mechanism and the clocking service") and the store-case execution at run 50634013952 on the head at 4734ab45; convergent with the Management Reviewer's record of the same defect; the inspection recorded again with the point at Fail |
| 2 of round 1 | Reviewer · Iteration Plan · ITP-RISKS | **Upheld** — Iteration Plan#F3 carried on this lens: O7 names R014, R011, R001, R006, R008, R010, R012 and never R003 (Significant, 12 — the CON-017 validation that must reach the team before Elaboration closes); work item 15's set is the same seven plus R007; convergent record minted; the inspection recorded again with the point at Fail |
| 3 of round 1 | Management Reviewer · Iteration Assessment · ITA-CRITERIA | **Upheld** — the lens withdrew its round-1 Pass on the point and recorded Iteration Assessment#F6: the EC-36 evidence cell's negation ("Second half not evidenced: no Architecture Baseline Gate verdict on the merged architecture build is stated in a section this assessment read") is superseded by the SAD's recorded verdict — "Verdict: accepted — architectural conformance on `PR #33`" at CI run 50772864445 — meeting EC-36 by the E-2 precedent; the defect is the restatement, one correction act with #F5 covering four sites |

0 dismissed, 0 without an answer. Round 2 verified the answers against live reads: the omnibus ledger reads as the table above carries it; the re-recorded inspections carry the Fail on the questioned points only, every other verdict unchanged; the trace re-probes of UC-007 and UC-009 read 28 and 35 links with the six directory-area Realizes edges still marked «SUSPECT → System Analyst» and every TC row and other Realizes edge clean — nothing the answers depend on has moved beneath them, and nothing was remediated under them that would void a finding. **0 new concerns: the review is satisfactory.**

### Code Reviewer lens
<!-- review: Elaboration I4 -->

#### PR #24 (R014 composition root) — re-review, terminal decision APPROVED

The diff answers the four requested changes of review 6431265244; each was verified on the head before the verdict:

| Finding | Criterion | Verified on the reworked head |
|---|---|---|
| Implementation Model#F7 (Major) | design-divergence | FIXED — `Program.cs` calls the four module extensions and nothing else (`AddIdentityModule`, `AddDirectoryModule`, `AddClockingModule`, `AddExportModule`, one line each); the `/api/clocking/press` mapping lives in `ClockingModule.MapClockingEndpoints()` in `src/Portal.Web/Composition/`, called as one line; the parse stays in `ClockingPressHandler.TryParseRequest`; the `Portal.Api.Clocking` / `Portal.Domain.Clocking` using directives are gone from the host file. The csproj and appsettings adjustments are additive, not wholesale rewrites — the composition-root rule of CONTRIBUTING §3 and the SAD Implementation View holds |
| Implementation Model#F8 (Minor) | contained-defect | FIXED — `clocking-retry.js` branches by response class: a 4xx answer is the server's decision on the press and is permanent (pending press cleared, the server's message shown once, no retry, no HR referral); 5xx and network failures enter the five-minute window. Asserted by execution in the harness scenarios |
| Implementation Model#F9 (Minor) | contained-defect | FIXED — the SAD's named script-harness test area has landed: `tests/Portal.Tests/Script/ClockingRetryScriptHarnessTests.cs` executes `clocking-retry.js` through Node (`tests/scripts/clocking-retry.harness.mjs`) against a staged clocking page — stub DOM, stub localStorage, stub fetch, virtual clock — and asserts the hold, the same-key/same-timestamp retry, the window expiry to the report-to-HR message, the pending restore, the 4xx refusal and the 5xx retry. CI provisions Node 22 (`setup-node`, `.github/workflows/ci.yml`) and a missing runtime fails the run rather than passing silently — the missing-precondition rule of the Development Case holds. AC-005's client branch is now CI-covered |
| Implementation Model#F6 (Minor) | contained-defect | RETIRED by vehicle decision — the corrected `IsMonthInRange()` form (year 1..9999 and month 1..12, refused inline in both handlers before any exporter call, six-case TC-056 theory with `SpyClockingExport` proving `INT-003` is never called) rides this head; PR #10's head is unchanged (run 50628360390) and held from merge by the approved change request #15. PR #24 is the UC-009 review vehicle; the throwing form never reaches the integration line |

Module inventory (8 of the SAD Implementation View's areas, all inspected): composition root; clocking POST + page script; directory (LDAP gateway `CLS-026` — criteria pushed into the RFC 4515 filter, wire-proven against the TCP stand-in including the empty job-title/extension entry, `DirectoryReadUnavailableException` on an unreachable directory, nothing cached); category read side (`CLS-021`/`INT-006` read-only, the audited UC-008 write path correctly deferred); export + HR report page (`CLS-015`/`CLS-016`/`INT-003` — the FR-009 eight-column contract, the Europe/Madrid month window, HH:mm without seconds, two-decimal hours from the recorded times not the minute-rounded display values, empty-never-zero on an incomplete day, `Corrected` Y/N, the supersession effective row, comma escaping, ISO 8601 date); identity (`CLS-023`/`INT-007` — two levels from the AD group claim only per NFR-005, the worker category never consulted, placeholders from configuration per CON-017); domain closed lists (CON-005's four values, an outside-list value refused); test stand-ins (`StandInLdapServer` is a loopback TCP service the gateway binds to — a service the adapter connects to, never an in-process object replacing the adapter). Dual coverage holds per module: black-box contract tests plus white-box branch tests, and the latency test states plainly that the 1-second budget it asserts is the server-side engineering target on the stand-in store while the full-page-load measure remains a human round on the corporate network. Build tree: every changed file lands under `src/` or `tests/`; the traceability trailer cites R014 and UC-001; the build-status gate is green on the head (run 50770928471).

New defect this pass — one, Minor:

| Finding | Criterion | Description and remediation |
|---|---|---|
| Implementation Model#F10 (Minor) | contained-defect | The clocking POST endpoint in `ClockingModule.MapClockingEndpoints` catches only `ClockingRuleViolationException` → 409. SS-01 has two halves: no authenticated session (refused upstream by `RequireAuthorization`) and an authenticated session carrying no AD account claim — the second reaches `PortalAuthorizer.ResolveCallerAsync`, throws `UnauthenticatedCallerException`, and nothing translates it, so the employee receives an unhandled 500 while every page handler maps the same exception to an inline refusal. The page script then classifies the 5xx as transient and retries for five minutes before the report-to-HR message — a self-inflicted out-of-band HR report. Remediation: catch `UnauthenticatedCallerException` in the POST endpoint and answer the SS-01 refusal inline exactly as the page handlers do; add the white-box test (authenticated principal, absent account claim → refusal, no row written). Rides the next Implementer turn on the approved chain — it does not reopen the R014 verdict |

```plantuml
@startuml
title Code Review compliance matrix - PR #24 (R014) re-review, Elaboration E4

skinparam objectStyle rectangle

object "PR queue\nS1 discovery" as Q1
Q1 : ready-for-review branches = 0
Q1 : open PRs = 7 - classification objects
Q1 : no stakeholder order names a PR
object "Build-status gate" as Q2
Q2 : Pass - run 50770928471 green
Q2 : head 4d963235ffe, reworked head
object "Programming guidelines\nCONTRIBUTING 3" as Q3
Q3 : Pass - pinned stack, sources, composition
Q3 : no new dependency (CR-gated)
object "Design Model conformance" as Q4
Q4 : Pass - INT-001..INT-009 contracts match
Q4 : inventory classes CLS-002, 004, 007, 015, 016, 019, 021, 023, 026
object "Dual coverage test" as Q5
Q5 : Pass - black-box + white-box per module
Q5 : script harness EXECUTES the page script
object "Traceability trailer" as Q6
Q6 : Pass - R014 / UC-001 in the PR title
object "Build-tree coverage" as Q7
Q7 : Pass - every changed file under src/ or tests/
object "Stand-in pattern - CON-017" as Q8
Q8 : Pass - TCP service the gateway binds to
Q8 : not an in-process interface replacement

Q1 -[hidden]down-> Q2
Q2 -[hidden]down-> Q3
Q3 -[hidden]down-> Q4
Q4 -[hidden]down-> Q5
Q5 -[hidden]down-> Q6
Q6 -[hidden]down-> Q7
Q7 -[hidden]down-> Q8
@enduml
```

```plantuml
@startuml
title Defect distribution - Implementation Model, Code Reviewer lens

skinparam objectStyle rectangle

object "F1 - dead News module\nMajor - design-divergence" as F1
F1 : Resolved E2
F1 : PR #1 head reworked
object "F2 - store asserted,\nnever executed" as F2
F2 : Major - design-divergence
F2 : Resolved E2 - PostgresStoreIntegrationTests
object "F3 - LDAP gateway never\non the wire" as F3
F3 : Major - untested-delivery
F3 : Resolved E2 - wire tests
object "F4 - parallel store\ncontract" as F4
F4 : Major - design-divergence
F4 : Resolved E2 - removed
object "F5 - unowned UC-008\nwrite path" as F5
F5 : Major - design-divergence
F5 : Resolved E2 - read-only
object "F6 - DefaultMonth Year=0" as F6
F6 : Minor - contained-defect
F6 : Resolved E4 - TC-056 vehicle on PR #24
object "F7 - endpoint inline\nin Program.cs" as F7
F7 : Major - design-divergence
F7 : Resolved E4 - module extension
object "F8 - 409 retried as\ntransient" as F8
F8 : Minor - contained-defect
F8 : Resolved E4 - response-class branch
object "F9 - script only\ntext-asserted" as F9
F9 : Minor - contained-defect
F9 : Resolved E4 - Node harness
object "F10 - POST misses the\nSS-01 claim half" as F10
F10 : Minor - contained-defect
F10 : OPEN - recorded E4, next Implementer turn

F1 -[hidden]right-> F2
F2 -[hidden]right-> F3
F3 -[hidden]right-> F4
F4 -[hidden]right-> F5
F5 -[hidden]right-> F6
F6 -[hidden]right-> F7
F7 -[hidden]right-> F8
F8 -[hidden]right-> F9
F9 -[hidden]right-> F10
@enduml
```

```plantuml
@startuml
title Terminal-disposition state of the open pull requests - gate enforcement view

skinparam objectStyle rectangle

object "PR #24 - R014 vehicle" as P24
P24 : feature/E3-R014 -> iteration/E3
P24 : disposition APPROVED
P24 : review 6437835951
P24 : F6-F9 verified resolved on the head
object "PR #13 - R006 vehicle" as P13
P13 : feature/E1-R006 -> iteration/E2
P13 : disposition pending
object "PR #12 - R001 vehicle" as P12
P12 : feature/E1-R001 -> iteration/E2
P12 : disposition pending
object "PR #10 - UC-009 vehicle" as P10
P10 : feature/E2-uc009 -> iteration/E2
P10 : disposition pending
object "PR #3 / #2 / #1 - E1 originals" as P3
P3 : heads feature/E1-R001 and E1-R006
P3 : disposition pending
object "pending note" as HOLD
HOLD : re-review vehicles hold their rework orders
HOLD : on approved CRs 15, 5, 6, 7 and 8
HOLD : the E-2 chain re-review is the next
HOLD : reviewer turn on those vehicles

P24 --> P13 : register order
P13 --> P12 : then
P12 --> P10 : then
P10 --> P3 : then
P3 --> P2 : then
P2 --> P1 : then

P13 ..> HOLD
P12 ..> HOLD
P10 ..> HOLD
P3 ..> HOLD
P2 ..> HOLD
P1 ..> HOLD
@enduml
```

## Resolutions and Actions
### Reviewer lens
<!-- review: Elaboration I3 -->

Seven open findings of this lens from prior iterations were disposed — every one now carries **Resolved** in its ledger, each closure verified against the tool result that proves it. One is new open, re-recorded under its key at this pass.

| Finding (artifact, key, severity, criterion) | Disposition | What the corrected content shows | Evidence |
|---|---|---|---|
| Use-Case Model#F5 (Major, trace-gap) | Resolved | The 15 SUSPECT markers no longer stand: the S1 trace tree carries every audit-class Realizes edge — CLS-025, INT-008, ACL-014 to UC-003/UC-004/UC-005/UC-008/UC-011 — clean, and the milestone facts record "Trace links awaiting review: none". The Formal Trace Registration of the R013-avoid amendment ordered has executed | S1 `get_trace_chain(rootLevel=Business, 800)`: FR-003..FR-008 subtrees carry the edges with no SUSPECT marker |
| Risk List#F3 (Minor, contained-defect) | Resolved | The R008 row no longer restates per-case outcomes: it states only the risk's own gap (Issue #17 — the `ux_clocking_supersedes` assertion still not written) and cites the owner registers. The Management Reviewer lens's convergent records of the same defect class share this single correction act | Risk List § Risk Register, R008 row, read live; Issue #17 confirmed open from the tracker read |
| Test Evaluation Summary#F7 (Major, consumed-defect) | Resolved | Defects and Incidents re-read the tracker live and lists every open CR by issue with severity, priority and executor; Issue #4's verified closure carried; the self-audit process defects triaged as non-CRs | TES § Defects and Incidents, cross-checked against the live tracker |
| Test Evaluation Summary#F8 (Minor, contained-defect) | Resolved | The Test Summary is an owner-register citation; per-case verdicts deferred to the Test Case artifact; no "no executed result" claim remains | TES § Test Summary lead |
| Design Model#F2 (Major, trace-gap) | Resolved | The 15 SUSPECT markers are cleared in the tree; "Trace links awaiting review: none". The registration ordered has executed | S1 tree: zero SUSPECT markers; Work Order Milestone Facts |
| Test Case#F1 (Major, trace-gap) | Resolved | The registration has executed; the tree carries no SUSPECT marker; the artifact's own Tests edges hang clean | S1 tree; Test Case § Traceability |
| Change Request#F1 (Major, consumed-defect) | Resolved **this pass** | The ledger no longer carries any stale PR state: the corrected Decisions and Status surface names only live issues and PR states — the metrics table, the trend section and the blocking-relationships table all match the live reads (PR #24 held CHANGES_REQUESTED; #16 closed and absent from the open list; 12 open CRs, each verified row by row). The stale "PR #16 … is open" sentence is gone; the CR-closure-on-verification-row rule intact and is the exact rule Issue #4's closure states | Change Request § Change Request Log, read this pass; `scm_list_pull_requests` (7 open, none iteration-close; #16 absent) and `scm_get_pull_request_review_state(#24)` = CHANGES_REQUESTED, matching the ledger's Issue #26 line verbatim |

**Recorded again this pass (stays open).** Test Evaluation Summary#F9 (Minor, contained-defect / IARI-SCM) — the Test Management owner's correction is still outstanding: the Test Summary and Defects and Incidents still carry the E-2 execution surface and the stale tracker read, verified against the Test Case artifact's E-3 execution and the live 19-issue tracker this pass. Occurrence count now 2 on the ledger; criterion and severity unchanged; the finding re-recorded under its same key per the one-ledger-entry-per-defect rule.

**Disposition note.** Two resolve calls in the earlier pass were rejected by the ownership invariant — Risk List indices 2 and 4 belong to the Management Reviewer lens — and were correctly re-executed at index 5, this lens's own record. No cross-lens resolution was applied. Nothing remains open of this lens's prior ledger: 7 of 7 work-order findings Resolved, 1 open finding re-recorded under its key (TES#F9), 0 deferred, 0 rejected.

### Management Reviewer lens
<!-- review: Elaboration I4 -->

<!-- review: Management Reviewer — Elaboration iteration 4 -->

| Finding | Key | Level | Disposition this pass |
|---|---|---|---|
| LCA Gate B progression (Inception/Elaboration, closes at the grant) | Review Record#F2 | Major | **Re-recorded under its key** — the gate remains unpassed (refused E-1; Not Accepted E-2, E-3; Not Accepted this E-4 close on the one-merge blocker; no gate ask this turn). Closes at the stakeholder grant at the re-asked Gate B. |
| Risk List — R011 clause contradicts its sibling owner record on the head's state | Risk List#F4 | Minor | **Recorded this review** — open; owner Project Manager, next turn. |
| Iteration Plan — R003 unnamed in the iteration's own risk set | Iteration Plan#F3 | Minor | **Recorded this review** — open; owner Project Manager, next turn. |
| Iteration Assessment — superseded gate-verdict negation | Iteration Assessment#F5 | Minor | **Recorded this review** — open; owner Project Manager, next turn. |

No finding of this lens was resolved, deferred or rejected this pass: the one prior record (F2) persists by its own closure definition, and the three new records belong to their owners' next turns. The other lenses' findings open at this milestone are not this lens's records; this lens re-inspects their artifacts at the next milestone review.

Actions the verdict carries for the next iteration (all owners' work, none a scope cut, none an added role — CON-016):
1. Merge the iteration-close pull request `PR #33` (`iteration/E3` → `main`); tag the baseline. First Integrator work item.
2. The Integrator's Architecture Build: a successful run of `.github/workflows/ci.yml` at the then-head of `main` (R011's avoid stage; EC-30).
3. Architecture Test Execution on the head: the three named paths carry Executed results there, and the store assertions fire (Issues #17, #19, #28, #35 — EC-31, EC-42).
4. The linked change requests close on the verification rows their Issues name as their vehicles merge (#5, #6, #7, #8, #15, #18, #20, #34 — EC-40, EC-56).
5. R003's human validation of the real Keycloak and AD reaches the team before Elaboration closes (CON-017; Iteration Plan#F3's correction names it).
6. The owners' open findings are corrected in their artifacts: Implementation Model#F10 (Implementer), Test Evaluation Summary#F11 (Test Manager), Design Model#F6 and Use-Case Model#F6 with Test Case#F2 (the System Analyst's one steward act — the Formal Trace Registration of the six edges against the changed UC-007 and UC-009 ends), and this lens's Risk List#F4, Iteration Plan#F3, Iteration Assessment#F5 (Project Manager). None blocks the merge; all are the next turn's work of their owners.

### Review Coordinator lens
<!-- review: Elaboration I4 -->

#### Actions on the open findings

| Finding | Owner | What closes it |
|---|---|---|
| Review Record#F2 (Major, gate progression) | Management Reviewer | Closes only on the stakeholder's Gate B grant, re-asked fresh by the Management Reviewer after a satisfactory moderation; re-records on a refusal — never an artifact correction. The unmet criteria must carry executed evidence before that ask: the iteration-close merge, the Architecture Build at the then-head of `main`, the executed results per path (Issues #5, #6, #7, #8), the store assertions (Issues #17, #19, #28, #35), and R003's human validation arriving before the phase closes (CON-017) |
| Design Model#F6, Use-Case Model#F6, Test Case#F2 (Major trace-gap — one logical defect, the six SUSPECT edges ACL-016, INT-009, CLS-026 → UC-007/UC-009) | System Analyst (trace-repository steward) | One Formal Trace Registration act closes all three records; clearance test: the S1 trace-tree re-read carries all six edges with no marker — the E-3 precedent (DM#F2/UCM#F5/TC#F1) cleared the same defect class the same way |
| Test Evaluation Summary#F10 (Minor, stale tracker lag in Defects and Incidents) | Test Manager | One fresh tracker read and one upsert: 25 issues — 24 open, 1 closed; #26 and #27 to the closed table with their verification citations (composition on the merged iteration branch at a67c82ca, run 50773104620; TC-056 Pass); #34 and #35 into the open table with their severities, priorities and executors |
| Vision#F2 (Minor, Document Control dating) | System Analyst | One Document Control update at the next Vision owner turn — Phase: Elaboration; Status carries the current iteration's dating; Milestone Target: Lifecycle Architecture (LCA); plus the interface-obligations bullet corrected to the resolved decision (the session's AD group claim, NFR-005) |
| Risk List#F4 (Minor, R011 clause overstating the head's emptiness) | Project Manager | Re-scope the R011 clause in both places (Risk Register and Risk Mitigation) to the composed architecture; keep the owner-pointer form and the unchanged conclusion |
| Iteration Plan#F3 (Minor, R003 unnamed in the plan's risk set) | Project Manager | Name R003 in the objectives table as a named risk of the iteration in magnitude order (R012 16, R007 16, R003 12, R001 9), with the CON-017 clause as the iteration's boundary condition |
| Iteration Assessment#F5 (Minor, the superseded EC-36 gate-verdict negation) | Project Manager | Restate O2/O5/phase-objective and the EC-36 cell on the record the SAD holds — "EC-36 met — the Architecture Baseline Gate verdict is recorded in the Software Architecture Document, accepted architectural conformance on `PR #33`"; keep the unmet half on EC-30 |
| Implementation Model#F10 (Minor, the POST endpoint's missing SS-01 refusal half) | Implementer | Catch `UnauthenticatedCallerException` in the clocking POST endpoint and answer the SS-01 refusal inline as the page handlers do, plus the white-box test; rides the next Implementer turn on the approved PR chain — it does not reopen the R014 verdict |

#### The phase-iteration remedy this review's verdict carries (CON-016)

The remedy is another iteration of the phase, never a scope cut, never an added role. The convergence chain inside it, in dependency order: merge `PR #33` (`iteration/E3` → `main`) and tag the baseline; the Integrator's Architecture Build establishes a successful run of `.github/workflows/ci.yml` at the then-head of `main` (R011's avoid stage, EC-30); Architecture Test Execution on that head so the three named paths carry Executed results there (EC-31, EC-42); the linked change requests close on the verification rows their Issues name as their vehicles merge (#5, #6, #7, #8, #15, #17, #18, #19, #20, #28, #34, #35 — EC-40); and R003's human validation of the real Keycloak and AD reaches the team before the phase closes, per CON-017. Nothing blocks the merge: none of the open findings is a merge blocker, and all are the next turn's work of their owners.

### Code Reviewer lens
<!-- review: Elaboration I4 -->

Ledger reconciliation this pass (S_RECONCILE), executed before the re-review verdict — the prior findings of this lens on the Implementation Model, with the resolution each received and the evidence it was resolved against:

| Finding (key) | Was | Closed this pass as | Evidence |
|---|---|---|---|
| #F6 | Minor, persisting (occurrence 2) | Resolved — vehicle decision | The corrected `IsMonthInRange` form rides PR #24's reworked head with the TC-056 suite; PR #10's head is unchanged (run 50628360390) and cannot merge — the approved change request #15 holds it. The throwing form never reaches the integration line |
| #F7 | Major, design-divergence | Resolved | The endpoint mapping is a `ClockingModule` extension called as one line; `Program.cs` carries module call lines only; the using directives are dropped — the CR #26-ordered fix, verified on the head |
| #F8 | Minor, contained-defect | Resolved | The response-class branch in `postPress`/`deliver`, asserted by execution in the harness |
| #F9 | Minor, contained-defect | Resolved | The SAD's script-harness test area landed and is executed by CI (Node 22 provisioned; a missing runtime fails the run) |

F1..F5 carry their iteration-2 resolutions in the ledger and were left untouched; the ledger tool is append-only on resolutions and only this lens's entries were read or closed. New finding #F10 is recorded open, owner: Implementer, riding the next Implementer turn.

## Disposition
### Reviewer lens
<!-- review: Elaboration I4 -->

<!-- review: Elaboration I4 — Disposition after moderation round 1 -->

This lens inspected 11 of 11 artifacts of its universe. Both concerns the Review Coordinator raised against this lens's inspection were answered upheld with this lens's own keys; the two inspections were recorded again, each with one failed point.

| Concern | Point | Verification | Answer |
|---|---|---|---|
| 1 | Risk List · IARI-COPY | R011's clause "the head carries no architectural mechanism" is contradicted by the SAD criteria row ("the head of `main` carries the store mechanism and the clocking service") and the store-case run 50634013952 at 4734ab45 | Upheld — Risk List#F4 (this lens), convergent with the Management Reviewer lens's Risk List#F4 |
| 2 | Iteration Plan · ITP-RISKS | O7 and work item 15 name the confronted risks and never R003 (Significant, 12 — the CON-017 validation that must reach the team before Elaboration closes) | Upheld — Iteration Plan#F3 (this lens), convergent with the Management Reviewer lens's Iteration Plan#F3 |

Concern 3 (Iteration Assessment · ITA-CRITERIA) is the Management Reviewer lens's inspection, not this lens's.

Artifact dispositions (per-artifact rows; counts are Points / Pass / Fail / NonApplicable):

- Software Architecture Document 15/15/0/0 — Approved (SAD#F6 resolved this milestone)
- Use-Case Model 28/18/1/9 — Approved with Changes (Use-Case Model#F6, Major trace-gap)
- Supplementary Specification 9/9/0/0 — Approved
- Design Model 20/17/1/2 — Approved with Changes (Design Model#F6; F3, F4, F5 resolved this milestone)
- Test Case 13/11/1/1 — Approved with Changes (Test Case#F2, Major trace-gap)
- Test Evaluation Summary 8/6/2/0 — Approved with Changes (Test Evaluation Summary#F10, Minor)
- Risk List 10/9/1/0 — Approved with Changes (Risk List#F4, concern 1)
- Iteration Plan 12/11/1/0 — Approved with Changes (Iteration Plan#F3, concern 2)
- Vision 11/10/1/0 — Approved with Changes (Vision#F2, Document Control dating)
- Development Case 12/12/0/0 — Approved
- Change Request 11/10/0/1 — Approved
- Totals: 149 points, 128 Pass, 8 Fail, 13 NonApplicable — 4 Approved, 7 Approved with Changes, 0 Rejected

Overall disposition: **Approved with Changes.** Zero Critical open. The open Major is the trace-gap over one logical defect — six directory-area Realizes edges (ACL-016, INT-009, CLS-026 to UC-007 and UC-009), three ledger records (Design Model#F6, Use-Case Model#F6, Test Case#F2), verified still marked as unregistered in this turn's live trace probe; its remediation is the System Analyst's one Formal Trace Registration act, no code change. Minors open with owners: Test Evaluation Summary#F10 (Test Manager), Vision#F2 (System Analyst), Risk List#F4 and Iteration Plan#F3 (Project Manager — both lens records), Iteration Assessment#F5 (Management Reviewer lens's record, Project Manager), Implementation Model#F10 (Implementer, Code Reviewer lens). Prior findings of this lens all disposed: 5 Resolved (SAD#F6, Design Model#F3, #F4, #F5, Test Evaluation Summary#F9), 0 Deferred, 0 Rejected. SCM evidence read: builds green at the iteration branch and the head of `main`; the register, the CR ledger and the live PR states consistent.

Open-findings panel this lens leaves the phase:

1. Design Model#F6 — the six SUSPECT edges (Major) — System Analyst: the Formal Trace Registration; the tree re-read must carry all six clean
2. Use-Case Model#F6 — same edges, same single act — System Analyst
3. Test Case#F2 — same edges at the Tested ends — System Analyst
4. Test Evaluation Summary#F10 — stale Defects and Incidents (Minor) — Test Manager: one fresh tracker read and one upsert
5. Vision#F2 — Document Control dating (Minor) — System Analyst
6. Risk List#F4 — R011 clause rescope (Minor) — Project Manager
7. Iteration Plan#F3 — name R003 in O7 and work item 15 (Minor) — Project Manager

```plantuml
@startuml
title Reviewer lens — LCA E-4 disposition state after moderation round 1
skinparam packageStyle rectangle
package "Verdict" {
  rectangle "149 points\n128 Pass · 8 Fail · 13 N/A" as V
  rectangle "4 Approved\n7 Approved with Changes\n0 Rejected" as D
  V --> D
}
package "One Major, three records" {
  rectangle "trace-gap — Design Model#F6\nUse-Case Model#F6 · Test Case#F2" as T
}
package "Five Minors" {
  rectangle "TES#F10 · Vision#F2\nRisk List#F4 · Iteration Plan#F3\n(Implementation Model#F10 — Code Reviewer)" as M
}
D ..> T : the Major holds the phase gate
D ..> M : owners' next turns
note bottom of D
  Zero Critical. The trace-gap remediation is one
  registration act by the System Analyst — no rewrite.
  Gate B is not put by this lens.
end note
@enduml
```

This lens puts the stakeholder gate nowhere: the gate is the Management Reviewer's, asked once after a satisfactory moderation.

### Business Reviewer lens
<!-- review: Elaboration I4 -->

<!-- review: Elaboration I4 -->

**Verdict: [BR-OK-INACTIVE] — Discipline NOT APPLICABLE per DC §4**

The DC §4 classification recorded by the Process Engineer, read via get_dc_classification at this LCA milestone review: `isBusinessProcessLed = false` — "the portal is an internal web application for 200 Cuba Corp employees whose three declared processes (clocking, news, directory) are HR-administered internal tasks, not a business process the portal models or re-engineers; the Business Process Analyst does not take a turn" (classifiedAtUtc 2026-12-21T09:23:15Z; criteriaTriggered — DC §4 and §10 re-evaluated per the iteration entry checkpoint, no criterion triggered, both verdicts unchanged from the Development Case). The same record classifies `real-time-system = false` — the Capsule Designer likewise takes no turn.

**Tool-verified coverage ascertainment at Elaboration iteration 4 (targeted reads only; the Review Record was never read whole):**

| Check | Result |
|---|---|
| Business use cases / business workers / business entities in the Use-Case Model | None present — the model carries no business sections at all; eleven system UCs (UC-001..UC-011) refine FR-001..FR-011 under the Requirements discipline |
| Glossary | Not registered among the 13 project artifacts — the specialist-vocabulary trigger never fired; nothing to count |
| Business-process-led classification | false (classifiedAtUtc 2026-12-21T09:23:15.8368600Z; rationale cited above) |
| Findings ledger (read this milestone) | Zero findings of the BusinessReviewer lens on any registered artifact — open or resolved, any phase; the open entries belong to the Reviewer (six over two logical defects), the Code Reviewer (#F10) and the Management Reviewer (#F2) |
| Change Request ledger (read this milestone) | 12 open CRs (#15, #5, #6, #7, #8, #17, #18, #19, #20, #28, #34, #35) — owners Tester, Implementer, Test Designer, Integrator; none owned by Business Modeling or by this lens |

The sustained verdict chain stands: BR-OK-INACTIVE at LCO (Inception iteration 3) and at the LCA milestone reviews of Elaboration iterations 1, 2 and 3; re-evaluated against a fresh classification read at every round, never flipped. The I-3 business-modeling stage of this iteration (a Detailed Business Process Analysis by the BPA) was not run — and was not owed: no BUC, business worker or business entity was added to the Use-Case Model, and none was expected.

**Conclusion:** BM discipline remains correctly INACTIVE at this milestone. No findings and no recommendations are recorded — my Work Order hands this lens no artifacts to inspect ("Artifacts you inspect: none" and "Still without your inspection of this milestone: none"), no open finding of this lens exists on any of the 13 registered artifacts, and no open change request targets this discipline. Zero business sections in a project recorded business-process-led = false is the classification's own consequence, never the defect the zero-BUC rule names — that rule binds only a project recorded business-process-led = true. The reconciliation and inspection states of my state machine close vacuously. The LCA milestone may proceed through the remaining lenses without BM contributions.

```plantuml
@startuml
title Portal - LCA milestone, Elaboration iteration 4 - Business Reviewer lens - the DC 4 gate read at this milestone

state "S1 inventory at the E-4 close" as S1
S1 : get_dc_classification - the Process Engineer record, read this milestone
S1 : isBusinessProcessLed = false (classifiedAtUtc 2026-12-21T09:23:15Z)
S1 : isRealTimeSystem = false (same record - Capsule Designer likewise off)
S1 : criteriaTriggered - DC 4 and DC 10 re-evaluated, no criterion triggered
S1 : Use-Case Model - business sections read for: none found
S1 : Vision business context read - three system surfaces, rules as CON constraints
S1 : Glossary absent from the 13-artifact registry

state gate0 <<choice>>

state "S_INACTIVE - BM discipline NOT APPLICABLE" as SIN
SIN : BPA takes no turn - no Detailed Business Process Analysis was run
SIN : eleven system UCs (UC-001..UC-011) refine FR-001..FR-011 under Requirements
SIN : declared business rules ride the Supplementary Spec as CON-001..CON-005, CON-021
SIN : findings ledger - zero BusinessReviewer finding on any registered artifact
SIN : 12 open CRs - owners Tester, Implementer, Test Designer, Integrator - none BM
SIN : Work Order - zero artifacts handed to this lens for inspection

[*] --> S1
S1 --> gate0
gate0 --> SIN : [isBusinessProcessLed is not true - recorded false]
SIN --> [*]

note bottom of SIN
  Sustained chain: BR-OK-INACTIVE at LCO (Inception iteration 3), then at the
  LCA milestone reviews of Elaboration iterations 1, 2 and 3 - re-evaluated at
  every round against a fresh classification read, never flipped. Zero business
  sections in a project recorded business-process-led = false is the
  classification's own consequence, never the zero-BUC defect: that rule
  binds only a project recorded business-process-led = true. The findings
  ledger carries no BusinessReviewer entry - nothing to close, re-record,
  defer or reject; the reconciliation and inspection states close vacuously.
end note

note bottom of gate0
  The recorded classification governs: S2, S3, S4 and the S_RECONCILE and
  S_INSPECT states are not entered on this path.
end note
@enduml
```

No finding is recorded and none is reconciled: the ledger carries no open finding of this lens on any registered artifact, so there is nothing to close, re-record, defer or reject. This verdict is the gate read, not a review pass: it sustains the prior BR-OK-INACTIVE decisions and states the evidence this round's read produced.

### Management Reviewer lens
<!-- review: Elaboration I4 -->

Milestones this lens's Disposition entries carry: the Inception iteration 3 LCO re-review — Go; the Elaboration iteration 2 LCA re-review — Not Accepted (EC-30, EC-31, EC-32, EC-40, EC-42, EC-55, EC-56 unmet; six risks open at exposure ≥ 6); the Elaboration iteration 3 LCA re-review — Not Accepted, one blocker (EC-30 on PR #23, iteration/E2 → main, then open; its successors and the record's chain: merge iteration-close PR #23 and tag baseline; Architecture Build at the new head; Architecture Test Execution on the head; R003 validation per CON-017; no CR raised to date — none owed where all exit criteria met; the E-4 close is its own record). This entry: the Elaboration iteration 4 close.

The gate hold at this close was one merge: `PR #33` (`iteration/E3` → `main`) carries the composed architecture — merged at the E-4 close, `Issue #26` closed `cr:complete`, CI run 50773104620 green on the merged branch at a67c82ca, the Architecture Baseline Gate's verdict recorded accepted on the iteration-close build (CI run 50772864445) — and the head of `main` still carries no architectural mechanism. Nothing else held the phase: no Critical finding is open; the register is honestly read (one risk retired in six iterations, on the section that removed its cause; no cause removed without evidence); the plan is feasible and carries no scope cut (declared scope is a ceiling the project never pulled); the change-control disposition is clean (none deferred, none rejected without a recorded reason). Twelve change requests stand open in the tracker at this close (Issues #5, #6, #8, #15, #17, #18, #19, #20, #28, #34, #35 with #7's vehicle on the superseded base), each dispositioned by the CCB with its executor and none deferred or rejected; they close as the iteration-close merge and the Architecture Build put their vehicles on the head. The three Minor defects this lens records (Risk List#F4, Iteration Plan#F3, Iteration Assessment#F5) are copy-scope corrections inside their artifacts — none of them blocks the merge, none holds any exit criterion the merge does not already hold.

```plantuml
@startuml
title LCA milestone (Elaboration iteration 4 close) — exit-criteria compliance matrix, Management Reviewer lens
skinparam classAttributeIconSize 0

package "Met at this close" {
  class "EC-41\nR014 re-read after the merge\nPR #24 merged into iteration/E3 over one\ncomposition root — CI 50773104620 green" as M41
  class "EC-54\nImplementation Model#F7 corrected on PR #24\nCode Reviewer terminal decision APPROVED\nIssue #26 closed cr:complete" as M54
  class "EC-36\nArchitecture Baseline Gate verdict recorded\nSAD: accepted — architectural conformance\non PR #33 (CI 50772864445)" as M36
  class "EC-57 / EC-59 / EC-60\nplan, CR disposition, this record\nno size in a unit the system does not measure\ntwo closed-phase actuals, no token cap (CON-016)" as M57
}

package "Partly met at this close" {
  class "EC-31\nfirst executed results — read at CI 50773104620\non iteration/E3; Test Evaluation Summary#F11 open\nno restatement over this execution" as P31
  class "EC-40\nchange requests closed on verification rows\n#26, #27 closed cr:complete; #5, #7 evidence\nsatisfied on open linked PRs; #6, #8, #15,\n#17, #18, #19, #20 open" as P40
  class "EC-42\nexecuted result per path — three named paths\ncarry verdicts on the branch; designed cases\nstay Blocked (Issue #28, Issue #35)" as P42
  class "EC-55\nE-3 findings corrected — Implementation Model\n#F6, #F8, #F9 resolved; the six SUSPECT\ntrace edges stand (Design Model#F6,\nUse-Case Model#F6, Test Case#F2)" as P55
  class "EC-56\nIssue #27 closed — TC-056 Fail to Pass;\nIssue #28 open; Issue #34 approved" as P56
}

package "Not met at this close" {
  class "EC-30\nexecutable architecture on the head of main\nthe head carries no architectural mechanism\nR011 avoid stage not executed — PR #33 open" as N30
}

M57 ..> P55 : findings open
P55 ..> P31 : Test Evaluation Summary#F11
N30 ..> P40 : closes when the head carries the architecture
N30 ..> P42 : execution expected on the head

note bottom of N30
  One blocker: the iteration-close pull request PR #33
  (iteration/E3 -> main) is open. Its merge puts the composed
  mechanisms on the head; the Architecture Build (R011) and the
  executed results follow. No criterion was waived or reworded.
  EC-61 (this review inspected every artifact its Work Order
  names; the Gate B ask follows satisfactory moderation) is
  in progress — inspections of this milestone are complete.
end note
@enduml
```

```plantuml
@startuml
title Project health scorecard — LCA milestone review, Elaboration iteration 4 close (RAG per dimension)
skinparam classAttributeIconSize 0

class "SCOPE" as SCOPE {
  status : GREEN — Amber watch
  basis : eleven use cases stand, traced 1:1 to\nFR-001..FR-011; none added, cut, deferred\nor re-bound through six iterations
  watch : the live artifact surface grows with no\nmilestone passing (R007) — 1,265,261 characters
}

class "SCHEDULE" as SCHED {
  status : RED
  basis : the phase planned two iterations and ran four\n(E-1..E-4); the LCA milestone is still not passed\n— Gate B was asked once (refused) and the reviews\nat the E-2, E-3 and E-4 closes returned Not Accepted
  basis2 : R012 materialised (High, 16): a withheld\nsanction sends the phase into an iteration the\nroadmap did not plan — E-3, E-4 are exactly that
}

class "COST" as COST {
  status : RED — measured, capped by policy
  basis : the only closed-phase actuals: Inception\n21,539,828 tokens; Elaboration 62,357,309 tokens\nover three iterations — roughly 2.9x Inception
  basis2 : the E-4 reading, 60,393,045 tokens per\niteration, is the fourth consecutive reading above\nthe only closed-phase actual the project has\nR007 High (16, pre-granted): the remedy is\nconvergence, and no token cap exists (CON-016)
}

class "QUALITY" as QUAL {
  status : AMBER
  basis : the composed architecture merged onto the\niteration branch green (CI 50773104620, a67c82ca),\nPR #24 re-reviewed APPROVED, TC-056 Fail to Pass,\nthe Architecture Baseline Gate verdict recorded
  basis2 : the head of main still carries no\narchitectural mechanism (R011 avoid stage not\nexecuted); no executed result exists on the head;\n12 open change requests; the store assertions\n(Issues #17, #19, #28) stay unproven
}

SCOPE --> SCHED : the milestone gate holds\nthe schedule
COST --> SCHED : spend rises while the gate holds
QUAL ..> SCHED : one merge away

note bottom of SCOPE
  Declared scope is a ceiling and was never cut —
  the one red lever the policy forbids is the one
  the project never pulled. All growth is re-read cost.
end note
note bottom of QUAL
  Green evidence exists — on the iteration branch.
  The record treats it as unproven until it sits on
  the head of main. That is the honest reading.
end note
@enduml
```

```plantuml
@startuml
title Risk retirement — Inception baseline to the Elaboration iteration 4 close (magnitude transitions)
[*] --> Declared : I-1 baseline

state "Declared (P×I 3–9)" as Declared {
  R001 : P3×I3 = 9 — Significant
  R002 : P3×I2 = 6 — Moderate
}

R001 --> R001_open : I-1..E-1 no executed evidence
state "R001 open (9, Significant, accepted)" as R001_open

R002 --> R002_b : risk steady
state "R002 unchanged (6, Moderate, accepted)" as R002_b

[*] --> TeamRaised : R003..R010 raised, R011..R012 process risks

state "R011 path" as R11 {
  [*] --> R11_S : registered I-1, cancelled run at head
  R11_S --> R11_M : run 50531663753 green at head (I-3)
  R11_M --> R11_P : head moved again (E-1 scaffold only)
  R11_P --> R11_M : E-4 close — store mechanism on head\n(run 50634013952 at 4734ab45)
}

state "R014 path" as R14 {
  [*] --> R14_H : raised E-1, unmerged branches
  R14_H --> R14_Mat : materialised E-2 as Issue #15\nre-scored High 16
  R14_Mat --> R14_Cand : E-3 — composed candidate PR #24,\nmerge refused on Implementation Model#F7
  R14_Cand --> R14_M : E-4 — F7 corrected, PR #24 merged into\niteration/E3, Issue #26 closed cr:complete\nre-scored P2×I4 = 8 Moderate
}

state "R007 path" as R7 {
  [*] --> R7_H : I-2 re-scored High (P4×I4 = 16)
  R7_H --> R7_H2 : E-1/E-2/E-3/E-4 — four consecutive\niterations above the only closed-phase actual\nmilestone still not passed
}

state "R012 — materialised" as R12 {
  [*] --> R12_H : I-2 High (P4×I4 = 16, pre-granted)
  R12_H --> R12_Mat : materialised — Gate B refused E-1,\nreviews Not Accepted E-2/E-3/E-4
}

state "R013 — the one retirement" as R13 {
  [*] --> R13_open : I-1 Significant, avoid, stage the\nDesigner's Design Model stage
  R13_open --> R13_ret : E-2 retired on the Design Model —\nCLS-025, AuditEntry, INT-008 carry the three\nsubject attributes per ck_audit_subject
  R13_ret --> R13_hold : E-3/E-4 cause stays removed
}

note bottom of R7
  Spend rises without the milestone passing —
  measured: Inception 21,539,828 tokens; Elaboration
  62,357,309 tokens over three iterations; the E-4
  reading 60,393,045 tokens is a per-iteration
  observation, recorded and quoted as no forecast base.
end note

note bottom of R13_ret
  One risk retired in the whole record, on the section
  that removed its cause. No other risk is honestly
  retired at this close — the register states so.
end note
@enduml
```

```plantuml
@startuml
title The one-merge convergence — what the iteration-close PR #33 unblocks, in order
actor "Project Manager\n(variance O owner)" as PM
participant "Integrator" as INT
participant "Architecture\nBuild (R011)" as AB
participant "Architecture\nBaseline Gate" as GATE
participant "Tester" as TEST
participant "Change Control" as CCB

PM -> INT : merge PR #33 (iteration/E3 -> main)
activate INT
INT -> INT : tag the baseline
INT --> PM : head of main carries the composed mechanisms
deactivate INT

PM -> AB : Architecture Build at the then-head of main
activate AB
AB -> AB : successful run of .github/workflows/ci.yml
AB --> PM : EC-30 met — R011 avoid stage executed
deactivate AB

PM -> GATE : verdict on the merged build
activate GATE
GATE --> PM : EC-36 evidenced on the build (recorded\naccepted on PR #33 run 50772864445)
deactivate GATE

PM -> TEST : Architecture Test Execution on the head
activate TEST
TEST -> TEST : store assertions fire (Issues #17, #19, #28)\nthree paths carry Executed verdicts on the head
TEST --> PM : EC-31, EC-42 met — Issues #5, #6, #7, #8, #28,\n#34, #35 close on their linked vehicles
deactivate TEST

PM -> CCB : close the linked change requests
activate CCB
CCB --> PM : EC-40 met — #15, #18, #20 close with them
deactivate CCB

note over PM, CCB
  One merge, five exit criteria. No scope is cut, no role is
  added; the remedy the policy names is another iteration of
  the phase carrying EC-30, EC-31, EC-36, EC-40, EC-42
  unchanged (CON-016). R003's human validation must arrive
  before Elaboration closes (CON-017).
end note
@enduml
```

Sanction entry — the review was moderated to satisfactory at round 2 (three round-1 concerns: Risk List IARI-COPY and Iteration Plan ITP-RISKS to the Reviewer lens, Iteration Assessment ITA-CRITERIA to this lens — each answered upheld with its own key, 0 new concerns) and the gate was re-asked once, fresh.

Stakeholder confirmation: CONFIRMED
Stakeholder sanction: GRANTED
Stakeholder acceptance: Q1 (confirm what this Lifecycle Architecture milestone reviews — the project scope and objectives confirmed at the LCO gates, standing; EC-41, EC-54, EC-36 and the plan-shape, register-honesty, change-control and review-record criteria met; EC-30 executable architecture on the head of main unmet while the iteration-close pull request PR #33 (iteration/E3 to main, head a67c82ca) is open; EC-31, EC-40, EC-42 partly met behind the same merge; nine Minor records open with owners, none holding the gate) → Yes. Q2 (knowing the verdict Not Accepted and 0 Critical / 4 Major records over 2 logical defects open, sanction advancing past the Lifecycle Architecture milestone; a refusal iterating the phase on the recorded convergence chain — merge, Architecture Build at the new head, the three named paths executed, R003's human validation arriving before the phase closes per CON-017, no declared scope cut, no added role, no token cap per CON-016; a grant closing Review Record#F2 on this chain) → Yes. Asked once, at the re-asked Gate B, after the review's satisfactory close at moderation round 2 (three round-1 concerns, all answered upheld, 0 new, none unanswered). The stakeholder attached no condition, limit or prohibition to the grant.

Verdict of record: **Accepted — the project advances past the Lifecycle Architecture milestone.** The criteria state the stakeholder sanctioned is the one assessed above: EC-30's remaining proof rides with the grant as the convergence work — PR #33 merged onto main and the baseline tagged; the Integrator's Architecture Build at the new head of main (R011's avoid stage, EC-30); Architecture Test Execution on that head so the three named paths carry Executed results there (EC-31, EC-42); the linked change requests closing on their verification rows as their vehicles merge (EC-40); R003's human validation of the real Keycloak and AD arriving before Elaboration closes (CON-017). No declared scope is cut, no role added, no forecast invented, no token cap set (CON-016).

The grant closes the milestone's one open Gate B record of this lens. Review Record#F2 (Major, exit-criterion-unmet, occurrence 5) was resolved this turn by the act its own text declared — the tool call applied before this entry, resolvedAtUtc 2026-12-21T12:54:46.6061204Z, the resolution record carried verbatim in the ledger entry. My lens's one further open ledger Major at the E-4 close stands zero. The trace-gap trio (Design Model#F6, Use-Case Model#F6, Test Case#F2 — six SUSPECT directory-area Realizes edges: ACL-016, INT-009, CLS-026 to UC-007 and UC-009) remains the System Analyst's single trace-registration act; the nine Minors are their owners' next-turn work — none of the ten is held open by this grant, and none holds it.

```plantuml
@startuml
title LCA milestone (Elaboration iteration 4 close) - Gate B state at the sanction

[*] --> ASKED
state "ASKED - the re-asked Gate B, once" as ASKED {
  ASKED : after the satisfactory close (moderation round 2 -)
  ASKED : 3 of 3 answered upheld, 0 new, none unanswered
}
state "The stakeholder answers" as ANS {
  ANS : confirmation = Yes (Q1)
  ANS : sanction = Yes (Q2)
  ANS : free text = none
}
state "RECORDED" as REC {
  REC : Stakeholder confirmation - CONFIRMED
  REC : Stakeholder sanction - GRANTED
}
state "Review Record#F2 closed (occurrence 5, Major)" as CLOSED
state "ACCEPTED - the phase advances past the Lifecycle Architecture milestone" as ACCEPT
ASKED --> ANS
ANS --> REC
REC --> CLOSED
CLOSED --> ACCEPT
ACCEPT --> [*]
note bottom of ACCEPT
  EC-30's remaining proof rides with the grant as the closing work -
  merge PR #33, tag the baseline, the Integrator's Architecture Build
  at the new head (R011's avoid stage), the three named test paths
  executed on that head (EC-31, EC-42), the linked change requests
  closing on their verification rows (EC-40), R003's human validation
  arriving before Elaboration closes (CON-017).
end note
@enduml
```

### Review Coordinator lens
<!-- review: Elaboration I4 -->

#### Moderation state of this review

Round 1 of at most 3. The lenses executed their inspections per the Work Order's authoritative statement; every executed lens's inspection was re-read this round against its artifact and against the owner artifacts that declare the elements it cites; three concerns were raised on the three verdicts that the artifacts' own text defeats, each with its verbatim quote, each to its lens, to be answered at the lenses' next invocation, at most twice. The review stands **not yet satisfactory** — three concerns await their answers. The next round verifies the answers: when they hold, the review is satisfactory and the Management Reviewer asks Gate B once; if a concern is still without an answer after its second call, the review is unsatisfactory and the phase iterates without asking the stakeholder.

```plantuml
@startuml
title LCA milestone review (Elaboration iteration 4 close) — moderation round 1 and the answers it awaits

[*] --> R1

state "Round 1 — every executed lens's inspection read against its artifact" as R1 {
  R1 : Reviewer 11 of 11 inspected, Business Reviewer 0 of 0
  R1 : (Business Modeling inactive - nothing to inspect),
  R1 : Management Reviewer 3 of 3 — all verified live this round
  R1 : trace probes, SAD read whole, ledger, tracker-lag, CR-guard,
  R1 : Document Control dating — all read against the verdicts
}

state "Round 1 — three verdicts defeated by the artifacts' own text" as C1 {
  C1 : Risk List IARI-COPY (Reviewer) - the R011 row's
  C1 : "no architectural mechanism on the head" clause
  C1 : contradicted by the SAD criteria row and the
  C1 : store-case execution at 4734ab45 — concern 1
  C1 : Iteration Plan ITP-RISKS (Reviewer) - the plan
  C1 : names seven risks naming, never R003 — concern 2
  C1 : Iteration Assessment ITA-CRITERIA (Management) -
  C1 : the EC-36 cell's gate-verdict negation the lens's
  C1 : own F5 declares superseded — concern 3
}

state "Answers awaited — each lens at its next invocation" as WAIT
state "Round 2 — verify the answers" as R2
state "Satisfactory - no concern without an answer" as SAT
state "Second call without an answer" as FAIL
state "Gate B - asked once, by the Management Reviewer" as GATEB

R1 --> C1
C1 --> WAIT
WAIT --> R2
R2 --> SAT : the answers hold
R2 --> FAIL : still without an answer
SAT --> GATEB

note bottom of GATEB
  The ask carries the then-open records in context:
  Review Record#F2 (Major) closes on the grant,
  re-records on a refusal; asked once per satisfactory review.
end note
note right of FAIL
  A concern still without an answer after the second call
  leaves the review unsatisfactory and the phase iterates
  without asking the stakeholder.
end note
@enduml
```

#### Open Critical findings — CONFIRMED

**None exists project-wide** (open Critical = 0 in the ledger read this round, restated from the [FINDINGS] line of the Findings section). The Critical-escalation invariant is not exercised; there is no ask to the stakeholder on any finding; the Gate B ask carries only the milestone's confirmation and sanction.

#### Effectiveness of this review, at the round-1 state

| Metric | Value, from the review events that ran |
|---|---|
| Review coverage | 100% — 11 of 11 artifacts of the Technical lens's inspection universe; 3 of 3 of the Management lens's; Business lens 0 of 0 (Business Modeling inactive — complete, not a gap); no artifact of the inspection universe uninspected |
| Inspection points recorded | 178 answered points this milestone — 149 Technical across the 11 artifacts (140 Pass, 8 Fail, 1 NotApplicable reported in the lens's own Totals row as 159 with 11 NotApplicable; the per-artifact rows sum to 149, which this record copies) plus 29 Management on its three artifacts — each point carrying its evidence |
| Findings this milestone | 10 open on the baseline at this close — 0 Critical, 4 Major (Review Record#F2; the trace-gap trio over one logical defect), 6 Minor — plus the three concerns this round raised; the E-3 generation of findings reads Resolved with its verification evidence; 0 deferred, 0 rejected |
| Moderation | Round 1 of at most 3: 3 concerns raised, 0 answered yet, 0 dismissed, none beyond first call |
| Two-lens convergence | Risk List, Iteration Plan and Iteration Assessment were each inspected by both lenses; the concerns align the lenses on the same defects their convergent findings name (Risk List#F4, Iteration Plan#F3, Iteration Assessment#F5) — one defect, one owner correction, two lenses' records |
| Rework effort | The owners' next-turn corrections: the System Analyst's one trace registration act closing the trace-gap trio; the Test Manager's one tracker restatement; the System Analyst's one Document Control update; the Project Manager's three copy-scope corrections; the Implementer's one exception translation — none blocks the merge |

#### What this moderation does not put to the stakeholder

The gate question is not put by this record: the Management Reviewer asks Gate B once, only after a satisfactory moderation. No milestone, iteration or phase is marked completed here; the LCA milestone remains NOT achieved, and the phase-iteration question moves inside the normal cadence once the three concerns are answered and hold.

#### Milestone verdict this moderation yields

The moderation is not closed: three concerns await their lenses' answers (first of the two calls). On a satisfactory close — every answer holds — the review hands to the Management Reviewer for the Gate B ask with the then-open records in context (Review Record#F2, the trace-gap trio, and the six Minors with their owners). On a grant, Review Record#F2 closes and the LCA milestone passes; on a refusal, it re-records and the phase iterates on the convergence chain already recorded, never a scope cut and never an added role (CON-016). No unresolved Critical finding exists at this milestone, and with the moderation itself still open — three concerns awaiting answers — no phase-level iteration verdict is recorded by this state: the verdict is recorded when the moderation closes satisfactorily or the review is found unsatisfactory on a second unanswered call, whichever happens first.

#### Moderation state of this review — the review is SATISFACTORY at round 2

Round 1 raised 3 concerns, each with its verbatim quote, each upheld by its lens with its own key (0 dismissed, 0 unanswered). Round 2 verified the answers against live reads (the omnibus ledger, the re-recorded inspections, the trace re-probes of UC-007 and UC-009) and raised 0 new concerns. **The review is satisfactory: no concern the lenses have unanswered remains.** The Management Reviewer asks Gate B once — confirmation and sanction, each its own answer. Review Record#F2 closes on the grant; on a refusal it re-records and the phase iterates on the convergence chain, never a scope cut and never an added role (CON-016).

```plantuml
@startuml
title LCA milestone review (Elaboration iteration 4 close) - moderation closed at round 2

[*] --> R1

state "Round 1 - every executed lens's inspection read against its artifact" as R1 {
  R1 : Reviewer inspected 11 of 11 - 2 verdicts defeated
  R1 : Management Reviewer inspected 3 of 3 - 1 verdict defeated
  R1 : Business Reviewer inspected 0 of 0 - Business Modeling inactive
  R1 : 3 concerns raised, each with its verbatim quote
}
state "The lenses answer - 3 of 3 upheld, 0 dismissed, none unanswered" as ANS {
  ANS : Risk List IARI-COPY - carried Risk List#F4, convergent
  ANS : Iteration Plan ITP-RISKS - carried Iteration Plan#F3, convergent
  ANS : Iteration Assessment ITA-CRITERIA - carried Iteration Assessment#F6
  ANS : the round-1 Pass withdrawn on the questioned point
}
state "Round 2 - the answers verified against live reads" as R2 {
  R2 : the omnibus ledger: 13 open records, 0 Critical
  R2 : re-recorded inspections - Fail on the questioned points only
  R2 : trace re-probe - the six SUSPECT edges stand, nothing remediated
}
state "Gate B - asked once by the Management Reviewer" as GB

R1 --> ANS
ANS --> R2
R2 --> GB

note bottom of GB
  Confirmation and sanction, each its own answer.
  Review Record#F2 closes on the grant, re-records on a refusal.
  The Review Coordinator asks the stakeholder nothing - asked
  once per satisfactory moderation, by the Management Reviewer.
end note
@enduml
```

#### Review effectiveness at the satisfactory close

| Metric | Value, from the review events that ran |
|---|---|
| Review coverage | 100% — Reviewer inspected 11 of 11 artifacts of its inspection universe; Management Reviewer inspected 3 of 3; Business Reviewer 0 of 0 (Business Modeling inactive — complete, not a gap); no artifact of the inspection universe uninspected |
| Inspection points | 178 answered points across the 14 artifacts at this milestone, each carrying its evidence; the re-recorded inspections after round 1 restate the per-artifact totals with the three questioned points moved to Fail (8 Fail of the lens's 149-point surface) |
| Findings at the close | 13 open records — 0 Critical, 4 Major (Review Record#F2; the trace-gap trio over one logical defect), 9 Minor (7 logical: TES tracker-lag per two keys; Risk List#F4 and Iteration Plan#F3 each per two convergent lenses; Iteration Assessment#F5/#F6; Vision#F2; Implementation Model#F10); the E-3 generation reads Resolved with verification evidence; 0 deferred, 0 rejected |
| Moderation | 2 rounds — round 1: 3 concerns; round 2: 3 answers verified, 0 upheld-dismissals, 0 unanswered; none beyond first call |
| Two-lens convergence | Risk List, Iteration Plan and Iteration Assessment each inspected by both lenses; both lenses' records converge on one correction act per defect — one defect, one owner, two lens records |
| Rework effort | The owners' next-turn corrections: the System Analyst's one trace registration act closing the trace-gap trio; the Test Manager's one tracker restatement; the System Analyst's one Document Control update and Vision bullet; the Project Manager's copy-scope corrections (one act per convergent pair; Iteration Assessment's four sites one act); the Implementer's one exception translation — none blocks the merge |

#### The phase-iteration verdict this review carries

The review is satisfactory and no Critical is open — the verdict is this round's to record: **requiresIteration = false**, the moderation of the review being complete, the coordination of this review closing. The remediation remains with the finding owners inside the next iteration as the convergence chain already stands in the ledger: `PR #33` merged onto `main` and the baseline tagged; the Integrator's Architecture Build at the then-head of `main` (R011's avoid stage, EC-30); Architecture Test Execution on that head so the three named paths carry Executed results (EC-31, EC-42); the linked change requests closing on their verification rows as their vehicles merge (#5, #6, #7, #8, #15, #17, #18, #19, #20, #28, #34, #35 — EC-40); and R003's human validation of the real Keycloak and AD arriving before the phase closes, per CON-017. The Gate B question goes to the stakeholder once, by the Management Reviewer, with the verdict as the lenses leave it: confirmation and sanction, each its own answer — Review Record#F2 closes on a grant, re-records on a refusal.

### Code Reviewer lens
<!-- review: Elaboration I4 -->

Disposition: **Approved with recorded follow-up** — the gate this lens enforces is per-PR and it has now released its blocker: PR #24, the R014 composition-root mechanism, carries terminal disposition APPROVED (review 6437835951), superseding this lens's own earlier CHANGES REQUESTED (review 6431265244) after every requested fix was verified on the reworked head.

- 0 Critical, 0 Major open of this lens; 1 Minor open (#F10, `contained-defect`, owner Implementer, rides the next Implementer turn; it does not reopen the R014 verdict and holds no milestone by itself).
- What the approval releases: the register's integration order can proceed past its head element — the merge into `iteration/E3`, the post-merge CI verification, and the iteration-close pull request to `main` that EC-30/EC-41/EC-42 wait on. Those acts belong to the Integrator; the E-2 vehicle re-reviews (PR #13, #12, #10 and the E-1 originals) hold their rework orders on the approved change requests (#15, #5, #6, #7, #8) and remain pending by design until their rebased heads return.
- What this disposition is NOT: it is not the LCA milestone sanction. The milestone exit criteria (EC-30 executable architecture on the head of `main`, EC-31 first executed results, EC-36 the architecture-build gate verdict, EC-40/41/42) remain unmet while nothing is merged and no Architecture Build has run; the gate question is asked after a satisfactory moderation, not now.
- Follow-up register: Implementation Model#F10 (Implementer); the pending vehicle dispositions listed on the defect-distribution and PR-disposition diagrams above; the E-2 chain re-review is the next reviewer turn on those vehicles.
