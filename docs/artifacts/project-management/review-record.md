## Document Control
### Reviewer lens
<!-- review: Construction I1 -->

- Phase: Construction
- Status: Draft — Construction iteration 1
- Milestone Target: Initial Operational Capability (IOC)

### Management Reviewer lens
<!-- review: Construction I1 -->

<!-- review: Construction I1 -->

- Phase: Construction
- Status: Draft — IOC milestone review, Construction iteration 1 (Management Reviewer lens; prior-finding reconciliation executed, the three PM artifacts inspected, two new Minor records recorded)
- Milestone Target: Initial Operational Capability (IOC) — not achieved; the gate is asked once, by this lens, only after the Review Coordinator finds the review satisfactory. Nothing here marks the milestone achieved.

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
<!-- review: Construction I1 -->

This block is the Reviewer (technical) lens of the IOC milestone review — Construction iteration 1, read 2026-12-21.

Reviewed: the twelve artifacts the Work Order lists, at the milestone checklists `get_inspection_checklist` returns for each — Development Case (9), Vision (11), Use-Case Model, Supplementary Specification (11), Risk List (12), Iteration Plan (14), Software Architecture Document (15), Test Evaluation Summary, Design Model (24), Test Case (16), Change Request (12), User Documentation (16) — plus the SCM surface as the Implementation Model's evidence: the build of `main`, all 13 PRs (one open iteration-close), the 13 open change requests, and the test execution at CI run 50816295162 on `iteration/C1` at e546217c (declared pipeline `.github/workflows/ci.yml`, Postgres 18 + Node 22 + the LDAP loopback stand-in).

Verdict per artifact: Pass on Development Case, Vision, Supplementary Specification, Risk List, Iteration Plan, Change Request, User Documentation (7 of 7, 11 of 11, 9 of 9, 10 of 10, 12 of 12, 11 of 11, 14 of 14 — no Fail verdict on any point). Fail verdicts stand on: Test Case (IARI-TRACE → TC#F3), Use-Case Model (IARI-TRACE → UCM#F7), Software Architecture Document (IARI-TRACE → SAD#F7), Design Model (IARI-TRACE → DM#F7), Test Evaluation Summary (IARI-SCM + TES-DEFECTS → TES#F10 occurrence 2). Implementation Model (the SCM surface): two Major exit-criterion defects, Implementation Model#F1 (the iteration-close PR open CHANGES_REQUESTED on build structure) and #F2 (six stale Elaboration vehicle PRs still open, which hold the approved CR closures #5/#7).

Disposition on the lens verdicts: 7 artifacts carry no open finding; 5 carry Fail verdicts whose findings name their owners' next acts; the SCM surface's two Majors name the Integrator's and the owners' next acts. Every finding carries the remediation that closes it: the merge chain of R015's avoid stage, the five steward registrations, the one fresh TES tracker read.

### Management Reviewer lens
<!-- review: Construction I1 -->

<!-- review: Construction I1 -->

**Review scope.** The IOC milestone review of Construction iteration 1, held at the iteration close per the process — after the Integrator's iteration-close stage, before any gate ask. My lens reviews forward (Iteration Plan Review: is the C-1 plan as written applicable to the iteration that ran?) and backward (Iteration Acceptance Review: were the objectives met, per the Iteration Assessment written at the close), assesses the risk-position for the gate question I run after a satisfactory moderation, and inspects the Project Management artifacts the Work Order names: **Risk List, Iteration Plan, Iteration Assessment** — all three had my inspection recorded this milestone, none already inspected before this turn.

**Criteria applied.** (a) The IOC exit question — is the system usable end to end by the declared actors in the test environment? — is read through the plan's eleven C-1 exit criteria (EC-62..EC-72), judged on the evidence each names and never from assertions. (b) The inspection lists `get_inspection_checklist` returned per artifact — no lens-made lists. (c) The backward-looking question uses the assessment's own seven-objective record, checked against the plan's objectives for the same iteration, each verdict traced to its owner artifact: the assessment, the Test Evaluation Summary, the Change Request ledger, the live CI observations the assessment's tables state, the trace facts this review's Work Order carries. (d) Risk retirement: every retirement and re-score verified against the record it cites; spend measured in the two currencies, never summed, never forecast.

**Evidence base (S1 loads, read whole this turn).** Iteration Assessment — the Construction C-1 close record; Iteration Plan — Coarse Roadmap, Current Iteration Plan (25 items), Evaluation Criteria EC-62..EC-72, Resources; Risk List — read whole at the C-1 close re-read with RSK-RETIRED verified against its citations; Test Evaluation Summary — MISSION NOT YET MET with the two-ref evidence state; the findings ledger (read per artifact; the omnibus state from the record sections); the CCM's dispositions (20 in cr:approved, 7 closed cr:complete); the two live CI observations the assessment's tables carry — head of `main` run 50782130326 at 9dd742cb (success, E-4 composition); `iteration/C1` run 50816295162 at e546217c (success, the C-1 slice); the trace facts this Work Order carries (seven links awaiting steward review). Findings on the technical artifacts (Implementation Model, the Design Model and trace classes) are that lens's records — cited where my verdicts rest on their fact, never re-minted under mine.

**Findings policy at this milestone.** My lens records only the defects I can find: prior MR findings reconciled first (four closed as Resolved this turn), then new records from the three inspections (Risk List#F5, Iteration Assessment#F7). Open Critical at this milestone: 0. No ask is put to the stakeholder by this record; the Gate C ask follows a satisfactory moderation, asked once by this lens.

```plantuml
@startuml
title Portal - Construction iteration 1 exit criteria at the IOC review: verdict per criterion (EC-62..EC-71) and the evidence each verdict rests on

skinparam classAttributeIconSize 0

package "Not met - 2" {
  class "EC-62 - the remediation the gate named, R015 avoid stage" as E62 {
    verdict : Not met — changes requested on build structure
    evidence : the duplicate github/workflows/ci.yml is still
    on PR 39; the re-verdict was not rendered
    consequence : R015 High, avoid — chain re-plans it
  }
  class "EC-63 - PR 39 merged onto main, baseline tagged" as E63 {
    verdict : Not met
    evidence : head of main is 9dd742cb (run 50782130326,
    success) and carries the E-4 composition; none tagged
  }
}

package "Partly met - 3" {
  class "EC-64 - the three use cases end to end on the head (O2)" as E64 {
    verdict : Partly met
    evidence : implemented integrated and tested at
    iteration C1 (run 50816295162, e546217c, success);
    the head carries no increment
  }
  class "EC-65 - executed results on the head (O3)" as E65 {
    verdict : Partly met
    evidence : 25 Pass 0 Fail 19 Partial 23 Blocked
    3 Not run at the ref; verdicts owned by the Test
    Case artifact; no verdict read on the head;
    nine issues behind the partial set
  }
  class "EC-68 - the remaining findings and two architecture items (O6)" as E68 {
    verdict : Partly met — variance S
    evidence : Design Model F3 F4 F5 and SAD F6 and
    Vision F2 and TES F10 corrected and closed;
    Implementation Model F10 delivered on PR 36;
    INT-005 refusal contract and API-001 401 unlanded
  }
}

package "Met - 4" {
  class "EC-66 - every change request dispositioned (O4)" as E66 {
    verdict : Met
    evidence : 20 of 27 in cr-approved, 7 closed cr-complete;
    none deferred, none rejected without a reason
  }
  class "EC-67 - the six directory-area Realizes edges (O5)" as E67 {
    verdict : Met on its six-edge test
    evidence : ACL-016 CLS-026 INT-009 to UC-007 and UC-009
    carry no marker; the repo-wide cleanliness claim is
    restated under Iteration Assessment F7
  }
  class "EC-69 - the register re-read (O7)" as E69 {
    verdict : Met — one caveat
    evidence : R011 R013 R014 retired on cited records;
    R015 re-scored High; R016 raised; RSK-RETIRED Pass;
    R014 three edges carry the Reviewer lens trace-gap
    records (SAD F7, UCM F7) - two steward acts
  }
  class "EC-70 and EC-71 - plan shape and this record (O7)" as E70 {
    verdict : both Met
    evidence : no sized item; the two closed-phase actuals
    apart, no cap - CON-016; the assessment written before
    this review reads it
  }
}

class "EC-72 - the review complete and the gate asked once - AHEAD" as E72 {
  ahead : the inspection of the three PM artifacts is
  recorded this milestone; the moderation and the Gate C
  ask follow this record
}

note bottom of E72
  EC-72 closes when every lens has inspected its artifacts, the
  moderator finds the review satisfactory and the gate answer
  arrives. This block is this lens part of it.
end note
@enduml
```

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
<!-- review: Construction I1 -->

#### Design Model

IARI-TRACE Major trace-gap — finding **Design Model#F7**, criterion `trace-gap`, recorded this milestone (S2).

The edge `TC-057 → CLS-007` stands SUSPECT in the S1 trace tree read this milestone, and the CLS-007 end changed this cycle: the Construction design amendment added to CLS-007 ClockingReportPage the HR export control and its two inline refusals (UC-009 A7 and A8, UC-010 A6), confirmed by the Design Overview supporting-classes paragraph, the navigation map's Report entry and the SEQ-003 amendment block. The restated edge's steward review at the changed class end is unregistered in the trace repository; this milestone's Work Order facts carry `TC-057 → CLS-007` as awaiting Designer review. The catalog's 94 other Tests rows and every Realizes/Derives/Specifies row of this artifact hang clean.

Remediation: the Designer performs the Formal Trace Registration of its review of the changed CLS-007 against TC-057's restated Tests edge at its next turn, registering the SEQ-001 amendment's UC-001 end together with the System Analyst's act; the tree re-read carries the edge unmarked. Until then the artifact stands: 23 Pass verdicts, one Fail.

#### Use-Case Model

IARI-TRACE Major trace-gap — finding **Use-Case Model#F7**, criterion `trace-gap`, recorded this milestone (S2).

Five edges whose UC ends this artifact declares stand SUSPECT in the S1 tree: `SEQ-001 → UC-001`, `R014 → UC-001`, `R014 → UC-007`, `TC-057 → UC-009`, `TC-057 → UC-010`. Each UC end changed this cycle — SEQ-001's realization was amended for the API-001 401 refusal, R014 was retired at the C-1 planning, TC-057 was restated under approved Issue #34 — so the System Analyst's steward review of the changed ends is unregistered. The Milestone Facts carry exactly those five links as awaiting System Analyst review. The artifact's eleven UC→FR Refines rows and the other Realizes edges hang clean.

Remediation: the System Analyst performs the Formal Trace Registration of its review of the five changed ends at its next turn, before the milestone is declared; the tree re-read carries them unmarked. One steward act, five edges.

#### Software Architecture Document

IARI-TRACE Major trace-gap — finding **Software Architecture Document#F7**, criterion `trace-gap`, recorded this milestone (S2).

The edge `R014 → COMP-001` stands SUSPECT in the S1 tree, and the COMP-001 end changed this cycle: the Construction Architecture Refinement amendment added COMP-001's page-level script (AC-005, CON-012) and the export control to the component's responsibility, confirmed by the Logical View's COMP-001 component row and the Implementation View's module structure. The Software Architect's steward review of the changed component against the re-registered edge is unregistered; the Work Order facts carry the link as awaiting Software Architect review. Every COMP-to-UC Realizes row and the interfaces hang clean.

Remediation: the Software Architect performs the Formal Trace Registration of its review of the changed COMP-001 against the re-registered edge at its next turn; the tree re-read carries it unmarked.

#### Test Case

IARI-TRACE Major trace-gap — finding **Test Case#F3**, criterion `trace-gap`, recorded this milestone (S2).

The catalog restated TC-057 under approved Issue #34 (the case now asserts the UC-009 A8 inline refusal; Pass at run 50816295162), and one end of its Tests links changed accordingly. The S1 tree marks three of the five edges TC-057 declares SUSPECT: `TC-057 → UC-009`, `TC-057 → UC-010` (System Analyst ends, carried by UCM#F7) and `TC-057 → CLS-007` (Designer end, carried by DM#F7). The catalog's other 94-minus-one rows hang clean; the verdicts themselves are clean — 25 Pass, 0 Fail, 19 Partial, 23 Blocked, 3 Not run, 24 Designed at the C-1 ref, each citing its defect issue.

Remediation: the two steward registrations UCM#F7 and DM#F7 order clear the three edges; no change to this catalog's rows. This artifact's entry stands on 15 Pass verdicts and this one Fail.

#### Test Evaluation Summary

IARI-SCM Minor (contained-defect), occurrence 2 — finding **Test Evaluation Summary#F10**, re-recorded under its key in S_RECONCILE this milestone; both IARI-SCM and TES-DEFECTS Fail on it.

The Defects and Incidents lead cites a superseded tracker read on the day it claims freshness — "28 issues — 25 open, 3 closed" — and lists Issues #40 and #41 as open `cr:logged` with unassigned priority, while the live read this turn returns 13 open change requests and 4 closed, shows #34 closed `cr:complete`, and carries #40 and #41 as `cr:approved` with priority high and medium and executor Tester. The per-case verdicts and the mission verdict are owner-pointer forms and stand.

Remediation: one fresh tracker read and one upsert of the section: the lead counts 13 open change requests and 4 closed; #40 and #41 carry their live `cr:approved` state, priority and executor; the owner-pointer and mission-verdict rules hold.

#### Implementation Model (the SCM surface, not read as a document)

Two Major findings, criterion `exit-criterion-unmet`, recorded this milestone (S1):

- **Implementation Model#F1** — the iteration is NOT delivered: the iteration-close pull request PR #39 (`iteration/C1` → `main`) is open with review state CHANGES_REQUESTED. The requested change, word for word: remove `github/workflows/ci.yml` (no leading dot) and the `github/` directory — a second copy of the declared pipeline at a path GitHub Actions does not read, already diverged (cancel-in-progress false against true). Every other check of the PR's review conforms (boundaries, mechanics, composition root, productive code integrated). The C-1 exit criterion "merged, baseline tagged, green run at the then-head" fails while #39 is open. Remediation: the Implementer deletes the duplicate, the Integrator re-runs the baseline review on PR #39, merges APPROVED and tags the C-1 baseline; EC-30 and EC-63 close on that run.
- **Implementation Model#F2** — six stale Elaboration vehicle PRs still open although their content is on the mainline via the E3/E-2 merges: #1, #2, #3 (→ iteration/E1), #10, #12, #13 (→ iteration/E2). The open-PR list is the surface the open-PR gate and the closure guard read; CCM guards hold Issues #5, #6, #7 open on exactly these stale PRs ("closed when every linked pull request is closed"), so three approved CRs cannot close until they do. Remediation: the branch owners close the six stale PRs without merging; the open-PR list then reads the truth (only #39 open) and the CCM closes #5, #6, #7 on their satisfied evidence clauses.

`Design Model#F7`, `Use-Case Model#F7`, `Software Architecture Document#F7`, `Test Case#F3`, `Test Evaluation Summary#F10`, `Implementation Model#F1`, `Implementation Model#F2`.

### Management Reviewer lens
<!-- review: Construction I1 -->

<!-- review: Construction I1 -->

**The IOC exit criteria, read through the plan's EC-62..EC-72 and the assessment's recorded objectives.**

**EC-62 and EC-63 — the one remediation and the merge. Not met.** The Iteration Baseline Review returned **changes requested on build structure** on `PR #39`: the pull request adds `github/workflows/ci.yml`, a second copy of the declared pipeline at a path the SCM provider does not read, already diverged from it. The remediation named — delete the duplicate file and its directory — did not execute inside the iteration; the re-verdict was never rendered. `PR #39` (iteration/C1 → main) is open, so nothing was merged, no baseline is tagged, and no successful run of the declared build establishes the increment at the then-head of `main`. R015 — this exact mechanism, materialised — stands re-scored High (P4×I4=16), avoid, its stage the same three-act chain (Implementer → Integrator → Architect re-verdict), which C-2's carry-over work owns.

**EC-64, EC-65 — the increment and its executed results. Partly met.** The three use cases (UC-001, UC-007, UC-009) are implemented, integrated and tested end to end — at the iteration ref: run 50816295162 at e546217c on `iteration/C1`, success. The per-case verdicts are the Test Case artifact's record (25 Pass, 0 Fail, 19 Partial, 23 Blocked, 3 Not run, 24 designed and not executed; the Regression set read at this ref with no case that had passed having regressed); the mission verdict is the Test Evaluation Summary's — **MISSION NOT YET MET**. No verdict was read on the head of `main` because no verdict can be read there: the head is 9dd742cb (run 50782130326, success) and carries the E-4 composition, not the increment. A verdict read at an iteration ref is not a verdict on the head; the criterion names the head. Behind the partial set nine issues carry their gaps: #18, #17, #19 (the store constraints never fired, the silent return), #28, #35, #40, #41 (the unasserted boundaries), #6, #15 (the store-side month read; the correction service, audit writer and HR overview). This is R016 — Significant, P3×I4=12, avoid, raised at the close on exactly this mechanism.

**EC-66 — every change request dispositioned. Met.** 20 of 27 in cr:approved each with a CCB disposition and an executor; 7 closed cr:complete on the verification row each's issue names; none deferred, none rejected without a reason; the ledger states the live pull-request state only. The three newly raised (Issues #34, #35, #40, #41) ride the chain as executors' work.

**EC-67 — the six directory-area Realizes edges.** Met on its six-edge test — ACL-016, CLS-026, INT-009 to UC-007 and UC-009 hang with no marker — with the repo-wide cleanliness claim restated under Iteration Assessment#F7 (the awaiting set is seven links, not three: the assessment's O5 exception list and Rework Required paragraph carried the three TC-057 links only; the record cites, never restates, the others through the Reviewer lens's records).

**EC-68 — findings corrected and the two architecture items. Partly met — variance S.** Design Model#F3+#F4+#F5 and Software Architecture Document#F6 corrected and closed in the ledger; Implementation Model#F10 delivered on PR #36 (the 401 translation at the clocking POST with its white-box test), the record riding to its lens's reconcile pass; Test Evaluation Summary#F10 and Vision#F2 corrected in-place. Not landed: the two Design Model contract rows — `INT-005`'s refusal contract and `API-001`'s 401 answer for the SS-01 refusal. The designer's next-pass work; no criterion moves on either until the merge lands and the rows are amended where the review reads them.

**EC-69, EC-70, EC-71 — the register, the plan shape, the record. Met (one caveat on the register).** The register re-read at the close: R011, R013 and R014 retired on the citations their rows name, each verified against its owning artifact; R015 re-scored High on the materialisation; R016 raised on the residual evidence state; RSK-RETIRED pass. The caveat: R014's three trace edges (`R014 → COMP-001, UC-001, UC-007`) stand SUSPECT in the trace tree — the record rides the two steward acts the Reviewer lens's SAD#F7 and UCM#F7 order, not the register's content, which carries the correct retirement citations. EC-70: no sized item, the two closed-phase actuals carried apart, no cap (CON-016). EC-71: the assessment written before this review reads it, never as the milestone's own act.

**EC-72 — the review and the gate. Ahead.** The inspection of the three artifacts is recorded this milestone; the moderation and the Gate C ask follow this record and are not mine to declare.

```plantuml
@startuml
title Portal - Construction C-1: iteration objectives against the plan (forward-looking) and against the close record (backward-looking)

skinparam classAttributeIconSize 0

package "Iteration Plan C-1 - seven objectives, what each planned" as PLAN {
  class "O1 R015 avoidance chain" as PO1 {
    plan : implementer deletes the duplicate, integrator
    merges and tags, architect re-verdicts PR 39
  }
  class "O2 the three use cases on the head" as PO2 {
    plan : EC-63 and EC-64 - merge, green build at the
    then-head, every class named in the inventory
  }
  class "O3 executed results on the head" as PO3 {
    plan : EC-65 - Pass or Fail never Blocked on the
    three named paths
  }
  class "O4 every CR dispositioned" as PO4 {
    plan : EC-66 - closed on verification rows or open
    with a reason; live PR state only
  }
  class "O5 trace repository clean" as PO5 {
    plan : EC-67 - six Realizes edges cleared
  }
  class "O6 remaining findings corrected" as PO6 {
    plan : EC-68 - eight listed plus two architecture
    items as the designer work
  }
  class "O7 register re-read and milestone put" as PO7 {
    plan : EC-69 and EC-70
  }
}

package "Iteration Assessment C-1 - seven rows, what the close recorded" as ASSESS {
  class "A-O1" as AO1 {
    as recorded : Not met - remediation not executed
    chain : EC-62 EC-63 carry into C-2
  }
  class "A-O2" as AO2 {
    as recorded : Not met - PR 39 open
    chain : EC-63 EC-64 carry into C-2
  }
  class "A-O3" as AO3 {
    as recorded : Partly met - executed verdicts at
    the ref, none on the head; TES reads
    MISSION NOT YET MET
  }
  class "A-O4" as AO4 {
    as recorded : Met - EC-66 met; 20 in cr-approved
    none deferred none rejected without a reason
  }
  class "A-O5" as AO5 {
    as recorded : Met with one new suspect pair found -
    repo-wide claim restated at review - MR F7
  }
  class "A-O6" as AO6 {
    as recorded : Partly met - variance S, the two
    designer items not landed
  }
  class "A-O7" as AO7 {
    as recorded : Met on the re-read - R015 High,
    R016 raised, R011 R013 R014 retired
  }
}

PO1 --> AO1 : matches
PO2 --> AO2 : matches
PO3 --> AO3 : matches
PO4 --> AO4 : matches
PO5 --> AO5 : matches
PO6 --> AO6 : matches
PO7 --> AO7 : matches

note bottom of AO1
  Every planned objective lands in the assessed record, and each
  recorded verdict is evidence-anchored to the artifact that owns
  it. No verdict is invented and none is dropped: the assessment
  is complete and internally consistent as a record. Three of the
  seven recorded objectives are Not met, three Partly met, one Met -
  the same one merge holds the chain of variance Q, carried
  verbatim by the close record with wording intact.
end note
@enduml
```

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
<!-- review: Construction I1 -->

#### PR approval loop (Construction iteration 1) — findings, evidence and the verdict carried on each PR

<!-- review: Construction C-1 -->

**S_RECONCILE (prior findings of this lens): one open record at entry.** Implementation Model#F10 (Minor, contained-defect, PR #24 origin): its file read on the integration line `iteration/C1` (ClockingModule.cs, sha eb96b72f) still carries the single-catch translation — the SS-01 half of the refusal contract is still untranslated at the POST endpoint. **Decision: leave open** — the defect persists in the integration line; re-recorded under its key before the verdicts (occurrence 2, updated in place). State update recorded in that entry: the remediation is delivered on PR #36 of this queue and the closure rides its merge, to be verified at the next reconcile pass. Closed=0, deferred=0, rejected=0, left-open=1.

**Re-recording the persisting defect (in place, under key F10):**

| Finding | Key (occurrence) | Criterion | Evidence read this turn | Remediation |
|---|---|---|---|---|
| The clocking POST endpoint's SS-01 half is unanswered on the integration line | Implementation Model#F10 (occurrence 2) | contained-defect (Minor) | `src/Portal.Web/Composition/ClockingModule.cs` on `iteration/C1` (sha eb96b72f): `MapClockingEndpoints` catches `ClockingRuleViolationException` only; the claimless-authenticated session still answers 5xx and the page script retries it for five minutes | Delivered on PR #36 — `ClockingPressHandler.AnswerAsync` catches `UnauthenticatedCallerException` → 401 with the session-ended reason; module delegates; the white-box test asserts a claimless principal is answered 401 and writes no row. Close on the merge; verify the 401 translation on the integration line at the next reconcile pass |

**New record this pass (Info — no action required):**

| Finding | Key | Criterion | Evidence | Recommendation |
|---|---|---|---|---|
| The employee-facing SS-01 notice embeds the internal mechanism id | Implementation Model#F11 | observation (Info) | PR #36 `SessionEndedMessage` reads "SS-01: your session ended. Sign in again — the clocking was not recorded." — content conformant (cause + act, one message per answer); the "SS-01: " prefix leaks the internal identifier into employee copy | Strip the prefix ("Your session ended. Sign in again — the clocking was not recorded."); keep the id in test assertions. Optional polish, no rework gate |

**Per-PR terminal dispositions (both emitted the same turn the diff was read):**

| PR | Modules inspected (SAD Implementation View areas) | CI | Criteria outcome | Verdict |
|---|---|---|---|---|
| **PR #36** — UC-001 clocking (review 6441394007) | 7 of 7: `src/Portal.Api/Clocking` (API-001 handler) · `src/Portal.Domain/Clocking` (day guard) · `src/Portal.Web/Composition` · `Pages/Clocking` (CLS-002) · `Pages/HrClocking` (CLS-007) · `Pages/Index` · `tests/` (unit + web) | run 50814417024 green, head daff9bb0 | 0 Critical, 0 Major; 1 Info (F11) | **APPROVED** |
| **PR #37** — UC-007 directory (review 6441397756) | 2 of 2: `Pages/Directory` (CLS-004) · `tests/Portal.Tests/Unit` | run 50814085785 green, head b0339e36 | 0 Critical, 0 Major | **APPROVED** |

Key conformance evidence per PR: PR #36 — `AnswerAsync` implements the API-001 answer table verbatim (400 malformed / 401 SS-01 / 409 CON-001 / 200 record-duplicate), the SS-01 refusal is translated in the component's own area; CLS-002's export entry matches the boundary table (INT-001, INT-004, INT-003) with both inline export refusals (UC-009 A7/A8, UC-010 A6); the day guard carries no CLS label; `Program.cs` untouched (composition-root rule); `IsCalendarMonth` runs in the page handlers before INT-002/INT-003; press path writes no audit row (SS-03); every refusal branch asserts store.RowCount == 0 or spy.Calls == 0 (dual coverage: black-box on the endpoint statuses, white-box on the branches). PR #37 — the SS-01 inline state on CLS-004 reads/caches nothing; the white-box proof asserts `directory.ReadCount == 0` with the stand-in loaded; R001's empty-empty path and one-message-per-answer rule intact; no composition-root or store change. Both PRs: every changed file inside `src/` + `tests/`; UC trailers present (`Implements: UC-001` / `Implements: UC-007`); builds green at the head.

**Defect distribution of this pass:** 0 Critical · 0 Major · 0 new Minor · 1 Info; 1 prior Minor re-recorded with its remediation delivered in the queue.

```plantuml
@startuml
title Compliance matrix — Construction C-1 PR approval loop

object "PR #36 — UC-001 (review 6441394007)" as P36
P36 : CI run 50814417024 green (daff9bb0)
P36 : base iteration/C1 — correct
P36 : trailer Implements: UC-001
P36 : modules inspected 7 of 7
P36 : API-001 table conformance — Pass
P36 : F10 remediation delivered — Pass
P36 : dual coverage + no-row asserts — Pass
P36 : build tree src/+tests/ — Pass
P36 : disposition APPROVED

object "PR #37 — UC-007 (review 6441397756)" as P37
P37 : CI run 50814085785 green (b0339e36)
P37 : base iteration/C1 — correct
P37 : trailer Implements: UC-007
P37 : modules inspected 2 of 2
P37 : SS-01 inline state reads nothing — Pass
P37 : dual coverage (ReadCount == 0) — Pass
P37 : R001 empty-empty intact — Pass
P37 : build tree src/+tests/ — Pass
P37 : disposition APPROVED

object "Implementation Model#F10 (occ 2)" as F10
F10 : defect persists on iteration/C1
F10 : remediation rides PR #36
F10 : close at the next reconcile pass

F10 ..> P36 : the fix is in

note bottom of F10
  One prior Minor re-recorded in place, not duplicated.
end note
@enduml
```

## Resolutions and Actions
### Reviewer lens
<!-- review: Construction I1 -->

Reconciliation of the seven prior findings of this lens, executed in S_RECONCILE this milestone against the current artifact content and the S1 trace tree:

| Finding | Disposition | What the corrected content shows |
|---|---|---|
| Design Model#F6 (Major, trace-gap, E-4) | Resolved | The six directory-area Realizes edges (ACL-016, CLS-026, INT-009 → UC-007/UC-009) hang with no SUSPECT marker in this milestone's S1 tree — the steward registration executed. Design Model#F7 is the new occurrence, on a different edge and end. |
| Use-Case Model#F6 (Major, trace-gap, E-4) | Resolved | Same six edges unmarked at the UC ends; Use-Case Model#F7 is the new occurrence, on the five changed ends of this cycle. |
| Test Case#F2 (Major, trace-gap, E-4) | Resolved | The catalog's rows hang clean; Test Case#F3 is the new occurrence, on TC-057's three restated edges. |
| Vision#F2 (Minor, contained-defect, E-4) | Resolved | Document Control reads Phase Construction, Status Approved — Construction iteration 1, target IOC; the interface bullet carries the session-claim resolution; the group-membership phrase is gone. |
| Risk List#F4 (Minor, contained-defect, E-4) | Resolved | The stale "head carries no architectural mechanism, because PR #33 is open" clause is gone; R011 is a retirement row on the head-run record, independently confirmed by this lens's S1 CI read. |
| Iteration Plan#F3 (Minor, contained-defect, E-4) | Resolved | R003 named in O7's evidence cell, in the magnitude-order confronted paragraph and in the planning work item's exit cell. |
| Test Evaluation Summary#F10 (Minor, contained-defect, E-4) | Recorded again under its key, occurrence 2 | The tracker lead is stale again on the day it claims freshness (13 open CRs / 4 closed live against "25 open, 3 closed"; #40 and #41 standing as open cr:logged where the tracker carries cr:approved). See Findings. |

Six resolved, one re-recorded. No finding of this lens was closed on prose: every resolve cites the tool result that shows the correction.

### Management Reviewer lens
<!-- review: Construction I1 -->

<!-- review: Construction I1 -->

**Prior-finding reconciliation (S_RECONCILE), executed before inspection — [EXIT] closed=4, deferred=0, rejected=0, recorded-again=0; TOTAL: 4 of 4.**

| Prior finding | Key | Level | Status before | Disposition | Evidence the closure cites |
|---|---|---|---|---|---|
| Risk List — the R011 clause overstated the head's emptiness ("no architectural mechanism, because PR #33 is open", E-1/E-2-era phrasing) | Risk List#F4 | Minor | Open (Elaboration I4) | **Resolved** | The clause appears nowhere in the re-read register: the R011 row is now a retirement row on the record that removes its cause — run 50782130326 at 9dd742cb, success, describing the then-head — and the Mitigation row carries the same retirement with its return-mechanism clause. The Reviewer lens's convergent twin resolved on the same rows. |
| Iteration Plan — R003 unnamed in the plan's own risk set (O7, work item cells) | Iteration Plan#F3 | Minor | Open (Elaboration I4) | **Resolved** | R003 is named in every place risks are named: the risks-confronted paragraph carries it in magnitude order ((R012, R007) 16 → R003 12 → (R010 12) → R001, R004 9), O7's evidence cell carries 'R003 named in this plan', and the planning work item's exit cell names it beside the rest. |
| Iteration Assessment — the E-4 O2, O5 and phase-objective rows carried a negated gate verdict its owner artifact supersedes | Iteration Assessment#F5 | Minor | Open (Elaboration I4) | **Resolved** | The rows now read on the Software Architecture Document's recorded verdict — accepted, architectural conformance on `PR #33`, the E-4 close vehicle, by the E-2 precedent the assessment itself established — with the unmet half stated strictly on EC-30 (the run at the then-head of `main` after the merge). No superseded negation stands. |
| Iteration Assessment — the EC-36 evidence cell restated the same superseded negative ("Second half not evidenced: no Architecture Baseline Gate verdict... is stated") | Iteration Assessment#F6 | Minor | Open (Elaboration I4) | **Resolved** | The cell cites the SAD's recorded verdict and sets EC-36's Result to Met, with the unmet half on EC-30 — the verdict-on-vehicle and outstanding-build-work separation made explicit in one act with #F5. |

**New findings of this lens at this milestone.** Two records, both Minor, both `contained-defect`, both from the S_INSPECT verdicts this turn; owners' next-turn work, none a scope cut:

| Finding | Artifact#Key | Criterion | What it states |
|---|---|---|---|
| The Risk Mitigation lead labels R001 and R003 as stage-avoided against the register's own strategy column (accept, pre-granted), and the trace-graph paragraph names one suspect "pair" where seven links await steward review | Risk List#F5 | contained-defect | Restate the avoided set to R015/R016 only and the awaiting-link paragraph to the seven links with each link's steward; the register's Magnitude, strategy and acceptance postures never moved. |
| The C-1 O5 exception list and Rework Required paragraph name three awaiting links while the carrying trace facts count seven; EC-67's own six-edge test was unaffected | Iteration Assessment#F7 | contained-defect | Restate O5's exception list, EC-67's cleanliness claim and the Rework Required set to the seven links; EC-67 stays Met on its own test. |

**Open MR-lens findings after this turn.** The two records above; no earlier MR record remains open on any artifact my lens owns — Review Record#F2 (the LCA gate progression) closed at the E-4 grant, and the four records this turn closed were its sole prior open state. The records' owners: the Project Manager, at its next PM turn, in front of the merge work the chain orders — the two documents the reviewers read at the next gate re-run will read the corrected rows.

**Next-pass work of this lens.** (1) Re-inspect the two corrected artifacts at the next review — the records' closure test is one read per site, never a count. (2) Re-run the inspection if the Project Manager's rework changes content the inspection covered this milestone. (3) At the next re-run of the milestone, ask Gate C once: confirmation and sanction, each as its own answer, only after a satisfactory moderation — never before, never twice per review.

```plantuml
@startuml
title Portal - the convergence chain C-2 orders, each item its process stage and owner; the R003 boundary named

autonumber

participant "Process Engineer" as PE
participant "System Analyst\nRequirements Specifier" as SA
participant "Designer" as DS
participant "Implementer" as IM
participant "Code Reviewer" as CR
participant "Integrator" as IG
participant "Software Architect" as SWA
participant "Test Designer\nTester\nTest Manager" as TM
participant "Infrastructure with HR (STK-003)" as INFR
participant "Project Manager" as PM

note over PE
  R003 boundary condition - CON-017:
  the human validation of the real Keycloak
  and AD reaches the team before the phase
  closes. No team stage can produce it.
end note

PE -> PE : Development Case re-recorded
SA -> SA : steward registrations completed
DS -> DS : Design Model rows amended
IM -> IM : Component Implementation - R015 avoid
CR -> CR : Code Review - terminal decision per diff
IG -> IG : Iteration Build - merge and tag baseline
SWA -> SWA : Iteration Baseline Review re-verdict
TM -> TM : remaining assertions and executed results
INFR --> TM : R003 validation arrives
PM -> PM : plan and register re-read
IG -> IG : iteration close - merge and tag
PM -> PM : Iteration Assessment before the re-run

@enduml
```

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
<!-- review: Construction I1 -->

#### PR approval loop (Construction iteration 1) — resolutions, actions and the disposition

<!-- review: Construction C-1 -->

**Resolutions and actions this pass.** No finding of this lens was closed this pass: the one prior record (Implementation Model#F10) persists by its own state — its remediation rides PR #36, and the defect resolves at that merge, to be verified and closed at this lens's next reconcile pass citing the integration line's file state. The new Info record (F11) carries optional polish, no rework gate. Owners at this pass's close:

| Finding | Owner | What closes it |
|---|---|---|
| Implementation Model#F10 (occ 2, Minor) | Implementer | Merge PR #36 as approved; this lens verifies the 401 translation on the integration line next pass and closes citing the file state |
| Implementation Model#F11 (Info) | Implementer | Optional strip of the "SS-01: " prefix from the employee notice; no gate |

**Next-pass work of this lens, in order:** (1) reconcile F10 against the merged iteration/C1 (`src/Portal.Web/Composition/ClockingModule.cs` on the integration line carrying the `AnswerAsync` delegation and the 401 branch) and close it with that evidence; (2) review any further ready-for-review branches the Implementer hands off in the cycle; (3) record findings against any PR whose diff introduces a design divergence, an untested path or a build-tree violation, with terminal dispositions in the same turn the diffs are read. No scope cut, no added role, no token cap (CON-016).

## Disposition
### Reviewer lens
<!-- review: Construction I1 -->

Reviewer lens verdict on Construction iteration 1 — **NOT ACCEPTED at the IOC milestone review; objectives PARTIALLY MET**.

Objectives read against the Iteration Plan (O1..O7):
- O1 blocker removed — NO. PR #39 still open CHANGES_REQUESTED (Implementation Model#F1); the duplicate pipeline file stands.
- O2, O3 increment implemented and executed on the head — NO. The C-1 slice code is on `iteration/C1` and conforms on the S3 sample; the head of `main` carries the E-4 composition, not the C-1 increment.
- O4 CRs dispositioned — YES. All 13 open CRs carry a CCB disposition; #34 closed on its verification; none deferred or rejected without reason.
- O5 trace clean — NO. Five suspect ends at four artifacts (UCM#F7, DM#F7, SAD#F7, TC#F3).
- O6 other findings corrected — PARTLY. Six prior findings resolved in S_RECONCILE; TES#F10 occurrence 2 stands.
- O7 register re-read honest — YES. R015 re-scored on the gate verdict, R016 raised, owners named.

Iteration acceptance: the disposition is NOT ACCEPTED while the merge chain stands open — the same shape the LCA reviews took in Elaboration. No Critical finding stands; the Major set is the owners' convergence chain, all inside the phase's declared work, none a scope cut (CON-016), none an added role:

1. The Implementer deletes the duplicate workflow file and closes the six stale Elaboration vehicles (Implementation Model#F1, #F2).
2. The Software Architect re-verdicts PR #39 on the corrected build structure; the Integrator merges APPROVED, tags the C-1 baseline and establishes the declared build at the then-head (R015's avoid stage, EC-30/EC-63).
3. The System Analyst registers the five changed UC ends (UCM#F7); the Designer registers TC-057's CLS-007 end and the SEQ-001 amendment (DM#F7); the Software Architect registers COMP-001 (SAD#F7) — then TC#F3 closes on the tree re-read.
4. The Test Manager refreshes the TES tracker lead (TES#F10 occurrence 2).
5. The C-1 execution re-reads at the head of `main` and EC-65 closes there.

After steps 1–2 the phase needs one test-execution re-read on the merged head. The milestone is then put to the stakeholder at Gate C by the Management Reviewer — asked once, after this lens's verdict is superseded by the corrections.

SCM evidence (read live this milestone): CI on `main` — success, run 50782130326 at 9dd742cb (E-4 composition, not the C-1 increment); `iteration/C1` — success, run 50816295162 at e546217c (the C-1 increment, the C-1 execution ref). Open PRs: 7 of 13 (the 6 stale Elaboration vehicles + #39). Open defect CRs: 13 (1 blocker, 10 major, 2 minor), each with an executor. The declared pipeline (`.github/workflows/ci.yml`) carries the builds on both refs.

Findings open at this disposition, by owner: Implementation Model#F1, #F2 — Implementer and Integrator; UCM#F7 — System Analyst; DM#F7 — Designer; SAD#F7 — Software Architect; TC#F3 — the two stewards of UCM#F7/DM#F7; TES#F10 — Test Manager. None gates the merge; all are the convergence chain above.

```plantuml
@startgantt
title Reviewer disposition at the Construction iteration 1 milestone (IOC) - Reviewer lens, 2026-12-21

printscale weekly

[Reviewer lens S_RECONCILE: seven prior findings disposed] lasts 2 days
[S2: twelve artifacts inspected at the milestone checklists, four Major findings recorded] lasts 3 days
[S3: source conformance sample on iteration/C1] lasts 2 days
[S4: disposition NOT ACCEPTED, objectives partially met] lasts 2 days
@endgantt
```

```plantuml
@startmindmap
title Reviewer lens - Construction iteration 1 disposition: what holds the verdict

* NOT ACCEPTED
** objectives partially met
*** O1 blocker not removed
**** PR 39 open with changes requested
**** the duplicate workflow file stands
*** O2 and O3 behind the merge
*** O5 trace clean not met
**** five suspect edges at four artifacts
*** O6 partly open
**** TES#F10 occurrence 2
** what passes
*** the C-1 slice code conforms on S3 sampling
*** twelve artifacts carry this lens inspection
*** the register re-read honest on R015 and R016
** the convergence chain
*** the Implementer deletes the duplicate workflow and closes the stale vehicles
*** the Architect re-verdicts PR 39 and the Integrator merges and tags
*** the System Analyst, the Designer, the Architect register the five suspect ends
*** the Test Manager refreshes the TES tracker lead
*** the execution re-read at the head of main closes EC-65
@endmindmap
```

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
<!-- review: Construction I1 -->

#### PR approval loop (Construction iteration 1) — overall disposition

<!-- review: Construction C-1 -->

Disposition: **Approved** — both pull requests of this iteration's queue carry terminal decisions in the same turn their diffs were read (review 6441394007 on PR #36; review 6441397756 on PR #37), and the verdicts are persisted in the SCM review state.

- 0 Critical, 0 Major open of this lens. One prior Minor (Implementation Model#F10) re-recorded under its key — persisting on the integration line, its remediation delivered in this queue (PR #36), close on the merge with integration-line evidence. One Info observation (Implementation Model#F11) — optional polish, no gate.
- What the two approvals release: the Integrator may merge both PRs into `iteration/C1` as the Construction iteration's first slice — UC-001 (clocking incl. the API-001 SS-01/409/400 answer set) and UC-007 (directory SS-01 state) — with the composition-root rule intact and the build green on both heads.
- What this disposition is NOT: not the Construction milestone endorsement. The end-of-Construction review assesses the iteration's cumulative objectives later; no Pass here marks a milestone. The iteration-closing vehicle (if the Project Manager and Integrator open one) is a later queue, reviewed on its own diff.
- Gate discipline held: every `ready-for-review` branch received exactly one PR with base = `iteration/C1`; no PR was left without a terminal state; the persisting finding was reconciled under its key, not duplicated; no cross-lens finding was touched.
