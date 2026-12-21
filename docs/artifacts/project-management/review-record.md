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
<!-- review: Construction I1 -->

<!-- review: Construction I1 -->

- Phase: Construction
- Status: Draft — IOC milestone review, Construction iteration 1; moderation round 2 of at most 3 closed, both round-1 concerns answered upheld and verified — the moderation is satisfactory
- Milestone Target: Initial Operational Capability (IOC) — NOT achieved; the gate is asked once, by the Management Reviewer, after a satisfactory moderation and the convergence chain's re-run

### Code Reviewer lens
<!-- review: Construction I2 -->

<!-- review: Construction I2 (pass 2) -->

Phase: Construction — iteration 2, cycle 1 (Code Review, the iteration-PR approval loop)
Status: Draft — PR #39 re-read this pass (the Implementer's remediation half-executed: the dead-path file emptied, not deleted); the verdict re-emitted REQUEST CHANGES; the two prior records of this lens resolved with fresh evidence
Milestone Target: Initial Operational Capability (IOC) — not achieved by this pass; the iteration remains open behind PR #39's deletion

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
<!-- review: Construction I1 -->

```plantuml
@startuml
title Portal — IOC milestone review (Construction iteration 1): the moderation protocol, round 1 of at most 3

start

:Round 1 — every executed lens's inspection read
against its artifact, its checklist points and the live owners;
note right
  Reviewer: 12 of 12 artifacts verified.
  Management Reviewer: 3 of 3 verified.
  Business Reviewer: INACTIVE - did not evaluate
  this review (recorded, never a verdict).
end note

if (does every verdict hold against the artifact,
the checklist and the findings ledger?) then (no - 2 do not)
  :Concern raised, quote copied character for character:
  Reviewer - Design Model · IARI-TRACE;
  :Concern raised: Reviewer · Risk List · IARI-COPY;
  note right
    Each concern goes to the lens that inspected;
    the lens answers every concern at its next
    invocation, at most twice.
  end note
else (a round that raises none)
  :the review is satisfactory;
endif

:Round 2 — every answer verified against the live read
and the artifact the concern quotes;

if (every concern answered and no new verdict defeated?) then (yes)
  :the review is satisfactory — the moderation is done,
  record_milestone_auto_iterate recorded;
else (no)
  :Round 3 — the second call;
  if (every concern answered?) then (yes)
    :the review is satisfactory;
  else (no)
    :the review stays unsatisfactory —
    the phase iterates without asking the stakeholder;
    stop;
  endif;
endif;

:Gate C — asked once, by the Management Reviewer:
confirmation of what the milestone reviews and the sanction
to advance, each as its own answer of the stakeholder;
note right
  Open Critical of this milestone: 0.
  Nothing here sanctions the phase in the Coordinator's name.
end note

stop
@enduml
```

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

<!-- review: Construction I1 — concern round of the moderation -->

#### Design Model

IARI-TRACE Major trace-gap — finding **Design Model#F7**, criterion `trace-gap`, recorded this milestone (S2); **concern round, upheld**: the Review Coordinator's concern 1 of this round questions exactly this point, and it is answered upheld with this finding's key.

The edge `TC-057 → CLS-007` stands SUSPECT in the milestone trace tree, and the CLS-007 end changed this cycle: the Construction design amendment added to CLS-007 ClockingReportPage the HR export control and its two inline refusals (UC-009 A7 and A8, UC-010 A6), confirmed by the Design Overview supporting-classes paragraph, the navigation map's Report entry and the SEQ-003 amendment block. The restated edge's steward review at the changed class end is unregistered in the trace repository; this milestone's Work Order facts carry `TC-057 → CLS-007` as awaiting Designer review. The catalog's other Tests rows and every Realizes/Derives/Specifies row of this artifact hang clean.

The initial inspection's IARI-TRACE verdict ("no SUSPECT and no NO TRACE marker across the 1094-node tree") contradicted this lens's own open finding and is withdrawn: the inspection was re-recorded this round with the point Failed on this finding. The artifact stands on **17 Pass, 2 NotApplicable** (the two capsule points — the Development Case records `real-time-system = false`), **1 Fail** (IARI-TRACE on DM#F7).

Remediation: the Designer performs the Formal Trace Registration of its review of the changed CLS-007 against TC-057's restated Tests edge at its next turn, registering the SEQ-001 amendment's UC-001 end together with the System Analyst's act; the tree re-read carries the edge unmarked.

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

#### Risk List

IARI-COPY — the concern-round record, Reviewer lens: finding **Risk List#F5**, criterion `contained-defect` (Minor), recorded this round, **convergent** with the Management Reviewer lens's open Risk List#F5 — one logical defect, two lens records, one owner correction (the same two-lens pattern Risk List#F4's class carried at the prior close).

The Risk Mitigation and Contingency lead paragraph names R001 and R003 stage-avoided — "R015, R016, R001 and R003 are avoided by a stage …" — while the register's own strategy column and the mitigation table's Status column carry both as **accept — pre-granted** (R001 on the declared constraints CON-006 and CON-017; R003 on the mechanism outside the team's control, STK-003 and STK-001), and the paragraph's next sentence lists R001 and R003 again among the accepted. No stage the team runs removes either mechanism — the empty AD attributes are Infrastructure's data and the real Keycloak/AD validation is Infrastructure's with HR per CON-017 — so acceptance with its mitigation and contingency is the correct strategy and the avoided framing is also substantively wrong. The same paragraph's trace-graph block states "one suspect pair" over the three TC-057 links, while this milestone's trace facts carry **seven** links awaiting steward review (SEQ-001 → UC-001; R014 → COMP-001, UC-001, UC-007; TC-057 → CLS-007, UC-009, UC-010) — and a three-link set is not a pair. The artifact's other nine points re-verified Pass on this round's re-read (scale, scoring, strategy table, owners, pre-grant citations, retirement records, actor rule, Document Control, trace rows).

Remediation: the Project Manager's one register re-read pass — the same act the Management Reviewer lens's Risk List#F5 already orders — restates the avoided set to R015 and R016 only and the trace-graph paragraph to the seven awaiting links, each with its steward. No magnitude, no acceptance posture, no trace row and no exit criterion moves; the disposition stands.

`Design Model#F7`, `Use-Case Model#F7`, `Software Architecture Document#F7`, `Test Case#F3`, `Test Evaluation Summary#F10`, `Implementation Model#F1`, `Implementation Model#F2`, `Risk List#F5` (concern round, convergent record).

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
<!-- review: Construction I1 -->

- Phase: Construction
- Status: Draft — IOC milestone review, Construction iteration 1, consolidated at moderation round 2
- Milestone Target: Initial Operational Capability (IOC) — NOT achieved; no entry here marks it achieved

**[FINDINGS] read=Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Iteration Assessment, Review Record, Design Model, Test Case, Change Request, User Documentation, Implementation Model; unread=none; open Critical=0, open Major=6 [Design Model#F7 · Reviewer; Use-Case Model#F7 · Reviewer; Software Architecture Document#F7 · Reviewer; Test Case#F3 · Reviewer; Implementation Model#F1 · Reviewer; Implementation Model#F2 · Reviewer], open Minor=4 record-class [Risk List#F5 (two lens records — Management Reviewer, Reviewer); Iteration Assessment#F7 · Management Reviewer; Test Evaluation Summary#F10 · Reviewer; Implementation Model#F10 (occurrence 2) · Code Reviewer], open Info=1 [Implementation Model#F11 · Code Reviewer]**

The counts are copied from the omnibus findings ledger read this round plus the Implementation Model read by name; no artifact unread. The open surface AT THIS MILESTONE is 6 Major + 5 ledger records of Minor (4 logical defects, Risk List#F5 carried by two lens records) + 1 Info — nothing is closed by prose.

#### The concern table of this moderation — round 1

| # | Kind | Lens · artifact · point | The quote the concern rests on | Why the verdict does not hold |
|---|---|---|---|---|
| 1 | VerdictsHold | Reviewer · Design Model · IARI-TRACE | "S1 get_trace_chain rootLevel=Business maxNodes=2000 this milestone: no SUSPECT and no NO TRACE marker across the 1094-node tree" — copied from the inspection record (the artifact-side anchor is the artifact's own section map row "Use-Case Realizations \| SEQ-001..SEQ-008 … SEQ-001 resolved over API-001 and the UC-009 month-refusal amendment", read this round) | The same lens's own finding Design Model#F7 stands open on the same trace surface this milestone: the live trace reads return TC-057 → CLS-007 [SUSPECT → Designer], TC-057 → UC-009/UC-010 [SUSPECT → System Analyst], SEQ-001 → UC-001 and R014 → COMP-001/UC-001/UC-007 [SUSPECT] — a SUSPECT marker does exist in this milestone's tree; a verdict Pass on the point cannot coexist with the Fail on the same point the lens's own finding carries |
| 2 | VerdictsHold | Reviewer · Risk List · IARI-COPY | "R015, R016, R001 and R003 are **avoided by a stage**: R015 and R016 are new or re-scored at this close with their avoid stages named, while R001 and R003's avoid stages are the Test Execution and the stand-in configuration the phase runs" | The point's Pass cannot hold: the two prose sites that sentence and its acceptance remainder carry contradict their own register rows (R001/R003 carry accept — pre-granted in the strategy column), the exact IARI-COPY defect the Management Reviewer lens's Risk List#F5 records against the same artifact; the IARI-COPY point exists to catch this and cannot Pass on it while the finding stands |

Both concerns were raised via `raise_inspection_concern` this round and route to the Reviewer, which answers at its next invocation (at most twice); round 2 of this moderation verifies the answers. The other 13 inspection passes hold — no concern raised on them; the Business lens is INACTIVE and records no inspection this milestone.

#### The open findings the ledger carries, each with its closer

| Finding | Level · criterion | Owner | What closes it |
|---|---|---|---|
| Design Model#F7 (trace-gap) | Major | Designer | The Formal Trace Registration of its review of the changed CLS-007 against TC-057's restated Tests edge; the S1 tree re-read carries the edge unmarked |
| Use-Case Model#F7 (trace-gap) | Major | System Analyst | The same steward act over the five changed UC ends (SEQ-001 → UC-001; R014 → UC-001, UC-007; TC-057 → UC-009/UC-010) |
| Software Architecture Document#F7 (trace-gap) | Major | Software Architect | The Formal Trace Registration of its review of the changed COMP-001 against the R014 edge; the tree re-read carries R014 → COMP-001 clean |
| Test Case#F3 (trace-gap) | Major | System Analyst + Designer | One registration per steward; no change to the catalog's rows |
| Implementation Model#F1 (exit-criterion-unmet) | Major | Implementer + Integrator | Delete `github/workflows/ci.yml` and its directory (the one remediation the Iteration Baseline Review named on PR #39), push, re-run the Iteration Baseline Review, merge PR #39, tag the C-1 baseline, run the declared build at the then-head (R015's avoid stage) |
| Implementation Model#F2 (exit-criterion-unmet) | Major | Branch owners | Close the six stale feature-vehicle PRs (#1, #2, #3, #10, #12, #13) without merging; the open-PR surface then reads as the truth and Issues #5, #6, #7 unblock |
| Risk List#F5 (contained-defect) | Minor | Project Manager | One register re-read pass restates the Mitigation lead's avoided set (R015 and R016 only) and the trace-graph paragraph to the seven awaiting links (dropping the "pair" wording) |
| Iteration Assessment#F7 (contained-defect) | Minor | Project Manager | Restate O5's exception list, EC-67's cleanliness claim and the Rework Required paragraph to the seven awaiting links; EC-67 stays Met on its own six-edge test |
| Test Evaluation Summary#F10 (occurrence 2, contained-defect) | Minor | Test Manager | One fresh tracker read and one upsert of Defects and Incidents: 25 issues, 24 open, 4 closed; Issue #34 moves to the closed table; Issues #40/#41 carry their live cr:approved state, priority and executor |
| Implementation Model#F10 (occurrence 2, contained-defect) | Minor | Implementer | The 401 translation verified on the integration line at this lens's next reconcile pass, citing the integration line's file state |
| Implementation Model#F11 (Info, observation) | Info | Implementer | Optional strip of the "SS-01: " prefix from the employee notice; no rework gate depends on it, no gate moved |

#### The findings the ledger carries RESOLVED (read live this round with their verification evidence, not restated in prose)

The ledger's resolution objects read live this round: **10 closed at Construction I1** — Vision#F2, Use-Case Model#F6, Design Model#F6, Test Case#F2, Risk List#F4 (two lens records), Iteration Plan#F3 (two lens records), Iteration Assessment#F5, Iteration Assessment#F6 — and **5 of the E-3/E-4 generation read with their verification evidence** — Design Model#F3, #F4, #F5, Software Architecture Document#F6, Review Record#F2 (Gate B progression, closed at the E-4 grant). The Implementation Model#F10 record is NOT among them: its occurrence 2 stands open on the ledger (the re-record the Code Reviewer lens took in place), and the open set above carries it. Nothing is closed by prose.

#### The 0 Critical findings of this milestone

None. No Critical stands on any artifact; no Critical-escalation ask is exercised this round and the phase-iteration record is not overridden.

#### The 6 Major records, each with its owner and what closes it

```plantuml
@startuml
title Portal — IOC milestone review: the 6 open Major records, each with its closer (0 Critical)
skinparam classAttributeIconSize 0
package "Trace stewardship — 4 records, one act per steward" as TRC {
  class "Design Model#F7" as FDM {
    trace-gap — TC-057 to CLS-007
    closer: Designer (also the SEQ-001
    half for its declaration)
  }
  class "Use-Case Model#F7" as FUCM {
    trace-gap — 5 UC ends: SEQ-001 -> UC-001;
    R014 -> UC-001, UC-007; TC-057 -> UC-009, UC-010
    closer: System Analyst
  }
  class "Software Architecture Document#F7" as FSAD {
    trace-gap — R014 -> COMP-001
    closer: Software Architect
  }
  class "Test Case#F3" as FTC {
    trace-gap — the same 3 TC-057 edges
    closers: System Analyst + Designer;
    no change to the catalog rows
  }
}
package "The unmerged iteration — 2 records" as INT {
  class "Implementation Model#F1" as FIM1 {
    exit-criterion-unmet — PR #39 open
    CHANGES_REQUESTED on build structure
    (the duplicate github/workflows/ci.yml)
    closer: Implementer deletes the duplicate;
    Integrator re-gates, merges, tags, runs the build
  }
  class "Implementation Model#F2" as FIM2 {
    exit-criterion-unmet — 6 stale Elaboration
    vehicle PRs (#1 #2 #3 #10 #12 #13) still open,
    holding CCM closures #5 #6 #7
    closer: the six branch owners, closing
    without merging
  }
}
FUCM ..> FDM : R014's two ends, two stewards
FTC ..> FUCM : TC-057 to UC-009 / UC-010
FTC ..> FDM : TC-057 to CLS-007
note bottom of INT
  F1 and F2 close behind the iteration-close merge
  chain (R015's avoid stage): EC-62, EC-63 close there;
  EC-65's head re-read follows the merge.
end note
note bottom of TRC
  The four trace-gap records are one steward-act class —
  the E-3/E-4 precedent — cleared at the owners' next turns;
  the tree re-read carries the edges unmarked.
end note
@enduml
```

| Finding | Level · criterion | Lens | Owner | What closes it |
|---|---|---|---|---|
| Design Model#F7 | Major · trace-gap | Reviewer | Designer | Formal Trace Registration of its review of the changed CLS-007 against TC-057's restated Tests edge (and of the amended SEQ-001 declaration against its UC-001 end, with the System Analyst's act); the tree re-read carries TC-057 → CLS-007 unmarked |
| Use-Case Model#F7 | Major · trace-gap | Reviewer | System Analyst | One steward act over the five changed UC ends (SEQ-001 → UC-001; R014 → UC-001, UC-007 — against the R014 retirement the Risk List records; TC-057 → UC-009, UC-010 — against the Issue #34 restatement) |
| Software Architecture Document#F7 | Major · trace-gap | Reviewer | Software Architect | Formal Trace Registration of its review of the changed COMP-001 against the re-registered R014 edge; the tree re-read carries R014 → COMP-001 unmarked |
| Test Case#F3 | Major · trace-gap | Reviewer | System Analyst + Designer | One registration per steward on TC-057's three suspect edges; no change to the catalog's rows |
| Implementation Model#F1 | Major · exit-criterion-unmet | Reviewer | Implementer (+ Integrator) | Delete `github/workflows/ci.yml` and the `github/` directory from `iteration/C1`; the Software Architect re-verdicts PR #39 on build structure; the Integrator merges when APPROVED, tags the C-1 baseline and runs the declared build at the then-head (R015's avoid stage — EC-62, EC-63) |
| Implementation Model#F2 | Major · exit-criterion-unmet | Reviewer | Six branch owners | Close the six stale feature-vehicle PRs (#1, #2, #3, #10, #12, #13) without merging; Issues #5, #6, #7 then close on their satisfied evidence clauses and the open-PR surface reads as the truth |

#### The open Minor records, each with its owner and what closes it

| Finding | Level · criterion | Lens | Owner | What closes it |
|---|---|---|---|---|
| Risk List#F5 | Minor · contained-defect | Management Reviewer | Project Manager | One register re-read pass: the Mitigation lead's avoided set restated to R015 and R016 only (R001, R003 kept in the accepted remainder); the trace-graph paragraph restated to the seven awaiting links with each link's steward, the "pair" wording dropped |
| Risk List#F5 | Minor · contained-defect | Reviewer | Project Manager | The convergent record of the same logical defect — the same single correction act clears both lens records at once |
| Iteration Assessment#F7 | Minor · contained-defect | Management Reviewer | Project Manager | O5's exception list, EC-67's cleanliness claim and the Rework Required paragraph restated to the seven awaiting-review links with each link's steward; EC-67 stays Met on its own six-edge test |
| Test Evaluation Summary#F10 (occurrence 2) | Minor · contained-defect | Reviewer | Test Manager | One fresh tracker read and one section write: 28 issues — 24 open, 4 closed, dated to the read; Issue #34 moves to the closed table with its verification citation (TC-057 restated to the UC-009 A8 refusal, Pass at run 50816295162); Issues #40 and #41 carry their live cr:approved state, priority and executor |
| Implementation Model#F10 (occurrence 2) | Minor · contained-defect | Code Reviewer | Implementer | The remediation is delivered on approved PR #36; the Code Reviewer lens verifies the 401 translation on the integration line at its next reconcile pass and closes citing the file state |

#### The open Info record

| Finding | Level | Lens | Owner | What closes it |
|---|---|---|---|---|
| Implementation Model#F11 | Info · observation | Code Reviewer | Implementer | Optional polish: strip the "SS-01: " prefix from the employee notice, keep the id in test assertions; no rework gate depends on it |

#### The findings the ledger carries RESOLVED (read live this round with their verification evidence, not restated)

Ten closed at Construction I1 — Vision#F2, Use-Case Model#F6, Design Model#F6, Test Case#F2, Risk List#F4 (two lens records), Iteration Plan#F3 (two lens records), Iteration Assessment#F5, Iteration Assessment#F6 — and five of the E-3/E-4 generation verified with their closures: Design Model#F3, #F4, #F5 (resolved at the E-4 close), Software Architecture Document#F6 (resolved at the E-4 close), Review Record#F2 (Gate B progression, closed at the E-4 grant), Implementation Model#F1–#F9 of the prior E-1/E-2/E-3 generations resolved by their lenses. The Implementation Model#F10 record is NOT among them: its occurrence 2 stands open on the ledger, and the open set above carries it. Nothing is closed by prose.

### Code Reviewer lens
<!-- review: Construction I2 -->

#### PR approval loop (Construction iteration 2) — the disposition on PR #39

<!-- review: Construction I2 — Code Review (iteration PRs) -->

**Queue (S1):** the six stale Elaboration vehicles (#1, #2, #3 → iteration/E1; #10, #12, #13 → iteration/E2) — Implementation Model#F2 orders them closed without merging; no verdict on them. PR #39 (`iteration/C1` → `main`) is the iteration-close vehicle the stakeholder gate named ("EC-62 and EC-63 Not met behind the open iteration-close pull request PR #39") — it joins the queue on that order. CI green at the head (run 50843845889, `.github/workflows/ci.yml`, success, 766a61b2) — the blocker is the standing CHANGES_REQUESTED.

**S_RECONCILE — 2 prior records, both Resolved:**
- Implementation Model#F10 (occ 2): `AnswerAsync` catches `UnauthenticatedCallerException` → 401 with the session-ended notice; `ClockingModule.MapClockingEndpoints` delegates to `AnswerAsync` — shas f9509e4c / bbf7d0fb on `iteration/C1`, CI green (run 50843845889).
- Implementation Model#F11: `SessionEndedMessage` carries no "SS-01:" prefix; the white-box assertion is `DoesNotContain("SS-01")` — sha f9509e4c.

**[EXIT] S_RECONCILE complete: closed=2 (F10, F11), deferred=0, rejected=0, left-open=0. TOTAL: 2 of 2.**

**S2 per-module inspection, PR #39 — 10 of 10 modules:**

[PROGRESS] PR #39 module `github/workflows/ci.yml` (1/10): findings=1 — FAIL (build structure): a second pipeline copy at the dead path, already diverged; the Architect gate's one-remediation never executed; convergent with open Implementation Model#F1 (Reviewer lens, Major); this lens restates the verdict.

[PROGRESS] modules 2..10 (`src/Portal.Api/Clocking`, `src/Portal.Domain/Clocking`, `src/Portal.Web/Composition`, `Pages/Clocking`, `Pages/Directory`, `Pages/HrClocking/Report`, `Pages/Index`, `tests/Portal.Tests/Unit`, `tests/Portal.Web.Tests`): findings=0 each — PASS.

**Conformance evidence per module:**
- M2: `AnswerAsync` answers the API-001 table verbatim (400/401/409/200); refusals translated in COMP-002's own area.
- M3: `ClockingDay.IsCalendarMonth` (UC-009 A8, UC-010 A6) is the shared domain guard; the page-local `IsMonthInRange` gone.
- M4: `MapClockingEndpoints` carries the route and the two Results answers only; `Program.cs` untouched — composition-root rule holds.
- M5: CLS-002's export entry per the boundary table (INT-001, INT-004, INT-003) with both inline refusals (UC-009 A7/A8); the SS-01 state reads and writes nothing.
- M6: CLS-004's SS-01 state reads and caches nothing.
- M7: CLS-007 separates SS-01 from the SS-02 HR-only refusal, one message per answer.
- M8: the landing redirect to `/Clocking` (AC-004).
- M9: dual coverage with store evidence on every refusal branch; the 401 white-box tests present.
- M10: the landing route asserted.
- Build tree: every changed file inside `src/` + `tests/`; trailer `Implements: UC-001, UC-007, UC-009`.

**The single failing module:** `github/workflows/ci.yml` — a second copy at the dead path, diverged; convergent with open Implementation Model#F1 (Reviewer lens, Major). This lens restates the blocker instead of approving over the open verdict.

**Defect distribution:** 0 Critical, 0 new records from this lens; 0 prior records left open (2 resolved at entry); 1 standing Major restated through its ledger row.

**Terminal disposition:** REQUEST CHANGES (review 6444229946) — the one build-structure blocker restated; everything else re-read and conformant; the gate re-runs as soon as the dead-path copy is deleted.

```plantuml
@startuml
title Compliance: PR #39 (iteration C1 close) — code-review checklist x Pass/Fail

object "PR #39 - iteration/C1 -> main\nUC-001, UC-007, UC-009" as P39 {
  CI = green (run 50843845889, head 766a61b2)
  trailer = Implements: UC-001, UC-007, UC-009
  base = iteration close to main - correct
  disposition = REQUEST CHANGES
}
object "M1 github/workflows/ci.yml (dead path)\nbuild definition" as M1 {
  state = FAIL - second copy at the dead path
  criterion = design-divergence (Major)
}
object "M2 src/Portal.Api/Clocking\nAPI-001 answer table" as M2 {
  state = PASS
  note = refusals translated in the component area
}
object "M3 src/Portal.Domain/Clocking\nIsCalendarMonth" as M3 {
  state = PASS
}
object "M4 Composition/ClockingModule\ncomposition-root rule" as M4 {
  state = PASS
}
object "M5 Pages/Clocking\nCLS-002 + UC-009 export" as M5 {
  state = PASS
  note = two inline refusals + SS-01 state
}
object "M6 Pages/Directory\nCLS-004" as M6 {
  state = PASS
  note = SS-01 state reads nothing
}
object "M7 Pages/HrClocking/Report\nCLS-007" as M7 {
  state = PASS
  note = SS-01 split from the HR-only refusal
}
object "M8 Pages/Index\nlanding redirect" as M8 {
  state = PASS
}
object "M9 tests/Portal.Tests/Unit\ndual coverage" as M9 {
  state = PASS
  note = store evidence on every refusal branch
}
object "M10 tests/Portal.Web.Tests\nlanding route" as M10 {
  state = PASS
}
object "Implementation Model#F1\nReviewer lens, open Major\nowner: Implementer + Integrator" as F1 {
  defect = the same build-structure defect
  remediation = delete github/ and its ci.yml; keep .github/workflows/ci.yml sole
}

P39 --> M1 : the one failing module
M1 --> F1 : convergent record
note bottom of F1
  One logical defect, one ledger row - this lens restates
  the blocker instead of approving over an open verdict.
  The gate re-runs after the dead-path copy is deleted.
end note

@enduml
```

#### PR approval loop (Construction iteration 2, pass 2) — the re-read on PR #39

<!-- review: Construction I2 — Code Review (iteration PRs), pass 2 -->

**S2 entry:** the queue is PR #39 alone (the six stale Elaboration vehicles stand closed-without-merging by Implementation Model#F2's order, no verdict emitted on them). The prior ledger entries of this lens are now state-consistent.

**S_RECONCILE — [PLAN] prior findings of this lens with resolution==null: [idx 9 Implementation Model#F10 (occ 2), idx 10 Implementation Model#F11] TOTAL: 2.** The previous stage's resolve calls had fired as idempotent no-ops on the wrong indices — markdown said Resolved while the per-artifact ledger still carried both open. This pass's calls at the correct indices applied:

[PROGRESS] finding index=9 (1/2), Implementation Model#F10 (occ 2, Minor, contained-defect), decision=**Resolved** — verified fresh: `src/Portal.Api/Clocking/ClockingPressHandler.cs` on `iteration/C1` (sha f9509e4c) carries `AnswerAsync` catching `UnauthenticatedCallerException` → 401 with `SessionEndedMessage`; `src/Portal.Web/Composition/ClockingModule.cs` (sha bbf7d0fb) maps POST /api/clocking/press delegating to `handler.AnswerAsync` — the module carries the route and the two Results answers only; CI green (run 50843845889, success, 766a61b2). The endpoint no longer answers 5xx for a claimless authenticated session; nothing retriable exists to retry.

[PROGRESS] finding index=10 (2/2), Implementation Model#F11 (Info, observation), decision=**Resolved** — `SessionEndedMessage` at sha f9509e4c reads "Your session ended. Sign in again — the clocking was not recorded." with no "SS-01:" prefix; the white-box assertion asserts `DoesNotContain("SS-01")`.

**[EXIT] S_RECONCILE complete: closed=2 (F10 occ 2, F11), deferred=0, rejected=0, left-open=0. Total: 2 of 2 — both resolutions now applied in state.**

**S2 — the PR #39 re-read (work-order item (1); the diff re-read after the remediation):**

[PLAN] PR #39 — modules of the SAD's Implementation View it touches: M1 `github/workflows/ci.yml` (build definition), M2 `src/Portal.Api/Clocking`, M3 `src/Portal.Domain/Clocking`, M4 `src/Portal.Web/Composition`, M5 `Pages/Clocking`, M6 `Pages/Directory`, M7 `Pages/HrClocking/Report`, M8 `Pages/Index`, M9 `tests/Portal.Tests/Unit`, M10 `tests/Portal.Web.Tests`. TOTAL: 10.

[PROGRESS] PR #39 module M1 (1/10): findings=1 — **UPDATED evidence, same defect class.** The dead-path `github/workflows/ci.yml` is now an **empty file (0 bytes, sha e69de29b)**: the diverged content is gone, but the file itself and the `github/` directory still sit on the iteration branch at a path the CI provider does not read — still a second pipeline definition in the tree; the defect is not cleared by an emptying. Major — criterion `design-divergence` (a second build manifest), carried by the open Reviewer-lens record Implementation Model#F1; this lens restates the verdict instead of duplicating the ledger row.

[PROGRESS] PR #39 modules M2..M10 (2/10..10/10): findings=0 each — re-verified conformant: the API-001 answer table (400/401/409/200) translated inside COMP-002's own area; `ClockingDay.IsCalendarMonth` the shared domain guard; `MapClockingEndpoints` carrying the route and the two Results answers only, `Program.cs` untouched (composition-root rule); CLS-002/CLS-004/CLS-007 SS-01 inline states read and write nothing; the landing redirect per the navigation map; dual coverage with store evidence (`RowCount == 0` / `spy.Calls == 0`) on every refusal branch and the 401 white-box tests present; every changed file inside the build tree `src/` + `tests/`; trailer `Implements: UC-001, UC-007, UC-009`; CI green at the head.

[EXIT] PR #39 inspected=10 of 10. New findings=0 (the one failing module converges with open Implementation Model#F1 on Implementer + Integrator). **Verdict re-emitted: REQUEST CHANGES (review 6444334914) — the evidence updated (emptied, not deleted), the single remediation stands: delete `github/workflows/ci.yml` and the `github/` directory; keep `.github/workflows/ci.yml` as the one pipeline definition. The gate re-runs on the true deletion.**

```plantuml
@startuml
title Compliance: PR #39 re-read (iteration C1 close) — the half-remediation and the standing verdict

object "PR #39 - iteration/C1 -> main\nUC-001, UC-007, UC-009" as P39 {
  CI = green (run 50843845889, head 766a61b2)
  trailer = Implements: UC-001, UC-007, UC-009
  disposition = REQUEST CHANGES (review 6444334914)
}
object "M1 github/workflows/ci.yml (dead path)" as M1 {
  state = EMPTY FILE (0 bytes, sha e69de29b)
  evidence = emptied, not deleted
  defect = second definition still in the tree
  criterion = design-divergence (Major)
}
object "M2 src/Portal.Api/Clocking\nAPI-001 answer table" as M2 {
  state = PASS
}
object "M3 src/Portal.Domain/Clocking\nIsCalendarMonth" as M3 {
  state = PASS
}
object "M4 Composition/ClockingModule" as M4 {
  state = PASS
}
object "M5 Pages/Clocking\nCLS-002" as M5 {
  state = PASS
}
object "M6 Pages/Directory\nCLS-004" as M6 {
  state = PASS
}
object "M7 Pages/HrClocking/Report\nCLS-007" as M7 {
  state = PASS
}
object "M8 Pages/Index\nlanding redirect" as M8 {
  state = PASS
}
object "M9 tests/Portal.Tests/Unit" as M9 {
  state = PASS
}
object "M10 tests/Portal.Web.Tests" as M10 {
  state = PASS
}
object "Implementation Model#F1\nReviewer lens, open Major\nowner: Implementer + Integrator" as F1 {
  defect = the same build-structure defect
  remediation = DELETE the file and the github/'
  directory; keep .github/workflows/ci.yml sole
}

P39 --> M1 : the one failing module
M1 --> F1 : convergent, one ledger row
note right of M1
  The emptying removed the diverged content but not the
  dead-path file: a zero-byte pipeline definition at a
  path the CI provider never reads is still a second
  definition in the tree.
end note
note bottom of F1
  This lens restates the verdict; it never approves over
  an open remediation. One true deletion moves the gate.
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
<!-- review: Construction I1 -->

<!-- review: Construction I1 -->

#### Actions on the open findings — owners and the closer for each

Every open record of this milestone's ledger is the next-turn work of its named owner inside this phase. The remedy is another iteration of Construction if the gap needs one (CON-016), never a scope cut and never an added role:

| Finding | Owner | What closes it |
|---|---|---|
| Design Model#F7 | Designer | The Formal Trace Registration of its review of the changed CLS-007 against TC-057's restated edge; the S1 tree re-read carries TC-057 → CLS-007 unmarked |
| Use-Case Model#F7 | System Analyst | One steward act over the five changed UC ends (SEQ-001 → UC-001; R014 → UC-001, UC-007; TC-057 → UC-009, UC-010) |
| Software Architecture Document#F7 | Software Architect | The Formal Trace Registration of its review of the changed COMP-001 against the re-registered R014 edge (the retirement's avoid statement is the changed context); the tree re-read carries it unmarked |
| Test Case#F3 | System Analyst + Designer | One registration per steward on TC-057's three suspect edges; no change to the catalog's rows |
| Implementation Model#F1 | Implementer (+ Integrator) | Delete `github/workflows/ci.yml` and the `github/` directory from `iteration/C1`, push; the Software Architect's Iteration Baseline Review re-verdicts PR #39 on build structure; the Integrator merges when APPROVED, tags the C-1 baseline and runs the declared build at the then-head (R015's avoid stage — EC-62, EC-63) |
| Implementation Model#F2 | Branch owners | Close the six stale feature-vehicle PRs (#1, #2, #3, #10, #12, #13) without merging; Issues #5, #6, #7 then close on their satisfied evidence clauses and the open-PR surface reads as the truth |
| Risk List#F5 | Project Manager | One register re-read pass: the Mitigation lead's avoided restated to R015 and R016 only, R001 and R003 back in the accepted remainder; the trace-graph paragraph restated to the seven awaiting links with each link's steward, the "pair" wording dropped |
| Iteration Assessment#F7 | Project Manager | O5's exception list, EC-67's cleanliness claim and the Rework Required paragraph restated to the seven awaiting links with each link's steward; EC-67 stays Met on its own six-edge test |
| Test Evaluation Summary#F10 (occurrence 2) | Test Manager | One fresh tracker read and one section write: the lead 28 issues, 24 open, 4 closed, dated to the read; Issue #34 to the closed table with its verification citation (TC-057 restated to the UC-009 A8 refusal, Pass at run 50816295162); Issues #40 and #41 carrying their live cr:approved state, priority and executor |
| Implementation Model#F10 (occurrence 2) | Implementer | The remediation is delivered on PR #36 (approved this milestone); the Code Reviewer lens verifies the 401 translation on the integration line at its next reconcile pass and closes citing the file state |
| Implementation Model#F11 | Implementer | Optional polish: strip the "SS-01: " prefix from the employee notice, keep the id in test assertions and comments; no rework gate |

#### The IOC entry-criteria chain this review ran, and what each gate reads next

```plantuml
@startuml
title Portal — IOC milestone review: entry criteria verified from the artifacts read this round, and what each gate reads next

start

:Focal entry criterion 1 — all planned UCs implemented;
note right
  Met on the plan's declared 11 UCs: the
  3 selected UCs (UC-001, UC-007, UC-009)
  implemented and integrated on iteration/C1;
  the other 8 are scheduled to C-2 and C-3.
  A criterion is met on what the plan declares,
  never on the schedule's speed.
end note

:Focal entry criterion 2 — beta-test evidence available;
note right
  Available: the Test Evaluation Summary's
  executed verdicts at CI run 50816295162
  (25 Pass, 0 Fail, 19 Partial, 23 Blocked,
  3 Not run, 24 Designed), its mission verdict
  MISSION NOT YET MET, and the regression set
  with no regressing case.
end note

:Focal entry criterion 3 — the review package complete;
note right
  The inspection coverage is complete:
  Reviewer 12 of 12; Management Reviewer 3 of 3;
  Business Reviewer INACTIVE - nothing of its list
  is due this milestone.
end note

:Focal entry criterion 4 — open findings resolved or formally deferred;
note right
  NOT met of the entry criteria: 11 open records, including
  the 6 Majors (4 trace-gaps + Implementation Model F1/F2
  the unmerged iteration) and the 2 Minors. No Critical stands,
  so no escalation is exercised; deferred records: 0.
  The gate verdict is never mine — the Management Reviewer's
  entry-criteria verdict is.
end note

:Reviewer and Management Reviewer verdicts verified this round
(2 concerns raised on the failed verdicts of two inspected artifacts);

:record_milestone_auto_iterate — requiresIteration: false;
note right
  The system records true while a Critical stands open;
  0 Critical open means it stands as recorded.
end note

:Gate C — the Management Reviewer's ask once, after
a satisfactory moderation: confirmation and sanction,
each as its own answer;

stop
legend right
  No verdict is invented and none is dropped: every open record
  rides into the next turn with its owner, never into the gate.
endlegend
@enduml
```

### Code Reviewer lens
<!-- review: Construction I2 -->

#### PR approval loop (Construction iteration 2) — resolutions, actions and next-pass work

**Resolutions this pass (S_RECONCILE, tool-verified, nothing closed on prose):**

| Finding | Key (occurrence) | Level · criterion | Evidence the closure cites | Status |
|---|---|---|---|---|
| The clocking POST answers 5xx on the SS-01 refusal | Implementation Model#F10 (occ 2) | Minor · contained-defect | `ClockingPressHandler.AnswerAsync` catching `UnauthenticatedCallerException` → 401 with the session-ended notice, and `ClockingModule.MapClockingEndpoints` delegating to `AnswerAsync`, at shas f9509e4c / bbf7d0fb on `iteration/C1`, CI green (run 50843845889) | **Resolved** |
| The "SS-01: " prefix in the employee notice | Implementation Model#F11 | Info · observation | `SessionEndedMessage` at sha f9509e4c carries no prefix; the white-box assertion asserts `DoesNotContain("SS-01")` | **Resolved** |

**Open surface after this pass:** 0 records of this lens open. The one blocking defect on the queue's PR is **Implementation Model#F1** (Reviewer lens, Major — the dead-path pipeline copy), carried by that record with its owner (Implementer + Integrator), restated by this lens in the PR #39 verdict.

**Owners and the closer for each open item this pass touches:**

| Finding | Owner | What closes it |
|---|---|---|
| Implementation Model#F1 (the dead-path pipeline copy) — the one blocker on PR #39 | Implementer + Integrator | Delete `github/workflows/ci.yml` and the `github/` directory from `iteration/C1`; the Software Architect's Iteration Baseline Review re-verdicts PR #39 on build structure; the Integrator merges when APPROVED, tags the C-1 baseline and runs the declared build at the then-head (R015's avoid stage) |
| Implementation Model#F2 (the six stale vehicles) | The six branch owners | Close PRs #1, #2, #3, #10, #12, #13 without merging; the open-PR surface then reads the truth and Issues #5, #6, #7 unblock |
| Implementation Model#F10 / #F11 | closed this pass | — |

**Next-pass work of this lens, in order:** (1) re-read PR #39's diff after the dead-path copy is deleted — if the remediation executed, the terminal disposition may become APPROVED on the re-gate; (2) at the next reconcile pass, keep the ledger consistent: both of this lens's records closed, nothing re-opened by new code on the integration line; (3) review any further ready-for-review branches the Implementer hands off in the cycle, with terminal dispositions in the same turn the diffs are read. No scope cut, no added role, no token cap (CON-016).

#### PR approval loop (Construction iteration 2, pass 2) — resolutions, actions and next-pass work

**Resolutions this pass (correct per-artifact indices, applied in state):**

| Finding | Index | Level · criterion | Evidence the closure cites | Status |
|---|---|---|---|---|
| The clocking POST answers 5xx on the SS-01 refusal | Implementation Model#F10 (occ 2) | Minor · contained-defect | `AnswerAsync` catching `UnauthenticatedCallerException` → 401 with the session-ended notice at sha f9509e4c, and `MapClockingEndpoints` delegating to `AnswerAsync` at sha bbf7d0fb on `iteration/C1`; CI green (run 50843845889) | **Resolved** (applied: "Resolution applied.") |
| The "SS-01: " prefix in the employee notice | Implementation Model#F11 | Info · observation | `SessionEndedMessage` at sha f9509e4c carries no prefix; the white-box assertion asserts `DoesNotContain("SS-01")` | **Resolved** (applied) |

Ledger-consistency note (next-pass work order item (2) discharged): the pass-1 resolve calls had fired as idempotent no-ops on already-closed indices — markdown claimed Resolved while the two per-artifact entries still carried `resolution: null`. This pass's calls at indices 9 and 10 landed; state and record now agree, nothing re-recorded as new, no duplicate row.

**Open surface after this pass:** 0 records of this lens open on the Implementation Model. The one blocking defect on the queue's PR is **Implementation Model#F1** (Reviewer lens, Major — the dead-path pipeline copy, now an emptied-but-present file), restated by this lens in the PR #39 verdict re-emitted this pass.

**Owners and the closer for each open item:**

| Finding | Owner | What closes it |
|---|---|---|
| Implementation Model#F1 (the dead-path pipeline copy) — the one blocker on PR #39 | Implementer + Integrator | Delete `github/workflows/ci.yml` (and the `github/` directory) from `iteration/C1` — a true file deletion, not an emptying; the Software Architect's Iteration Baseline Review re-verdicts PR #39 on build structure; the Integrator merges when APPROVED, tags the C-1 baseline and runs the declared build at the then-head (R015's avoid stage) |
| Implementation Model#F2 (the six stale vehicles) | The six branch owners | Close PRs #1, #2, #3, #10, #12, #13 without merging; Issues #5, #6, #7 unblock and the open-PR surface reads the truth |

**Next-pass work of this lens, in order:** (1) re-read PR #39 after the true deletion — if the dead-path file is gone from the tree, this lens's disposition can become APPROVED on the re-gate; (2) review any further ready-for-review branches the Implementer hands off, one terminal verdict per diff in the same turn it is read; (3) keep the ledger consistent: 0 records of this lens open. No scope cut, no added role, no token cap (CON-016).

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
<!-- review: Construction I1 -->

**Gate C — asked once, after the satisfactory moderation (moderation round 2 closed: both round-1 concerns answered upheld and verified, no new concern raised).**

**Outcome — the sanction is refused, the phase iterates:**

- Stakeholder confirmation: CONFIRMED
- Stakeholder sanction: REFUSED

**Stakeholder acceptance:** "Do you confirm what this Initial Operational Capability (IOC) milestone review reviews — the project scope and objectives you confirmed at the LCO and LCA gates, which stand without reopening, plus the Construction iteration 1 review as assessed this round: entry criteria read 3 met ... and 1 not met (11 open defect records, each with its named owner), and the ten assessed exit criteria EC-62..EC-71 read 5 Met, 3 Partly met, 2 Not met (EC-62 and EC-63 Not met behind the open iteration-close pull request PR #39), with EC-72 ... exercised this round?" — Answer: **Yes**. "IOC review — my verdict: No-Go (Not Accepted) — the Initial Operational Capability milestone is not reached at the Construction iteration 1 close. Open defects at this milestone: 0 Critical, 6 Major. Knowing this, do you sanction advancing past the Initial Operational Capability milestone? A refusal keeps Construction iterating on the recorded convergence chain and this gate is re-asked once when the review re-runs; a grant advances past the milestone with the same chain as the first work of the next phase — every finding closed by their owner's act, no declared scope cut (CON-016), no token cap set." — Answer: **No**.

```plantuml
@startuml
title Portal - Gate C at the IOC milestone review (Construction iteration 1: Construction I1): the ask and the stakeholder's answers

[*] --> Asked

state "Gate C asked once" as Asked
Asked : confirmation and sanction, each its own
Asked : answer, asked by the Management Reviewer
Asked : after the satisfactory moderation, with
Asked : the verdict No-Go and 0 Critical + 6 Major
Asked : inside the questions

Asked --> Confirmed : answer 1 - Yes
Asked --> Refused : answer 2 - No

state "Stakeholder confirmation: CONFIRMED" as Confirmed
Confirmed : what this milestone reviews stands -
Confirmed : scope and objectives from the LCO and
Confirmed : LCA gates, not reopened

state "Stakeholder sanction: REFUSED" as Refused
Refused : advancing past the IOC milestone is not
Refused : sanctioned at the C-1 close
Refused : no free-text answer received

Confirmed --> Iterate
Refused --> Iterate

state "Construction iterates - C-2 on the convergence chain" as Iterate
Iterate : requiresIteration true recorded
Iterate : PR 39 merge chain (R015's avoid stage)
Iterate : six stale vehicle PRs closed
Iterate : four steward registrations
Iterate : EC-62 and EC-63 close on the merged head
Iterate : the gate re-asked once at the re-run

note bottom of Refused
  No free-text answer accompanied the answers; no
  condition, limit or prohibition beyond the refusal
  itself was stated. The refusal alone is what sets
  requiresIteration true; the confirmation stands recorded.
end note

note bottom of Iterate
  No scope cut, no added role, no token cap (CON-016);
  R003 validation stays a boundary condition (CON-017).
end note
@enduml
```

### Review Coordinator lens
<!-- review: Construction I1 -->

- Phase: Construction
- Status: Draft — IOC milestone review, Construction iteration 1, moderation round 2 of 3 closed
- Milestone Target: Initial Operational Capability (IOC) — NOT achieved; the gate is asked once, by the Management Reviewer, after a satisfactory moderation

#### The moderation outcome of round 1

Two concerns stand with the lenses at this round's close; the review is NOT yet satisfactory and the Gate C ask does not follow yet:

| Concern | Lens · artifact · point | Status at this round's close |
|---|---|---|
| 1 | Reviewer · Design Model · IARI-TRACE | Raised (concernId 1) — routed to the Reviewer, to answer at its next invocation (upheld or dismissed with its reason, at most twice) |
| 2 | Reviewer · Risk List · IARI-COPY | Raised (concernId 1) — routed to the Reviewer, same rule |

One refused raise (the Iteration Assessment#F7 finding was corrected in moderation before it became a concern): the artifact's O5 row names three awaiting links while the live trace facts count seven — the finding Iteration Assessment#F7 already carries the corrected seven-link set in its text, its recommendation is verified against the live awaiting-review list, and no further concern of mine stands on it.

No lens answered anything this round — this is round 1's close, every concern routes to the lens that inspected. Round 2 verifies the answers; when the answers hold and no new verdict is defeated, the moderation of this review is satisfactory and the Management Reviewer asks Gate C — the stakeholder's confirmation and sanction, each as its own answer. Nothing here records a Gate verdict, a confirmation or a sanction in any lens's name.

#### The phase-iteration decision this review carries

`record_milestone_auto_iterate` was executed this round with `requiresIteration: false`: 0 Critical open, no lens inspection fails to hold on Critical grounds, not overridden. The verdict on whether the phase actually iterates is the stakeholder's sanction at Gate C — asked once by the Management Reviewer after the convergence chain lands and the review is re-run on the corrected record; nothing in this block sanctions the phase in any lens's name, and nothing here marks the milestone achieved.

#### Review effectiveness of this review, at the round-1 state

```plantuml
@startuml
title Portal — IOC milestone review: review effectiveness at the round-1 state, Construction I1

skinparam classAttributeIconSize 0

object "Review coverage" as COV {
  Reviewer : 12 of 12 artifacts inspected
  Management Reviewer : 3 of 3 inspected
  Business Reviewer : INACTIVE - 0 due, 0 inspected
  coverage : 100 percent of the inspection universe
}

object "Open findings (ledger, this round)" as FND {
  0 Critical
  6 Major : the four trace-gap records + F1 F2 of the Implementation Model
  4 Minor : Risk List F5, Iteration Assessment F7, TES F10 occ 2, IM F10 occ 2
  1 Info : IM F11
  0 deferred, 0 rejected without a reason
}

object "Resolutions read live this round" as RES {
  10 closed at Construction I1 : Vision F2, UCM F6, DM F6, TC F2,
  Risk List F4 x2, Iteration Plan F3 x2, Iteration Assessment F5 F6
  5 earlier-generation records verified : DM F3 F4 F5, SAD F6, Review Record F2
  IM F10 NOT closed - its occurrence 2 stands open
}

object "Moderation" as MOD {
  round 1 of 3
  2 concerns raised : Design Model IARI-TRACE, Risk List IARI-COPY
  0 answered yet, 0 dismissed
  0 count unresolved : every count in this block is the ledger's own line
}

object "Effectiveness" as EFF {
  review coverage 100 percent
  defect removal efficiency - pending - the execution of the next
  iteration closes F1 F2 behind the merge
  rework - each finding's owner names one act, none invents one
  trend - the second sighting of the TES tracker lag
  (F10 occurrence 2) is tracked, the first was F10 occurrence 1
}

COV --> FND : the universe the coverage measures
FND --> RES : the records the prior milestones left open
FND --> MOD : the verdicts the lens inspection reads against
MOD --> EFF : the metrics this review reports

note bottom of MOD
  A concern the lens dismisses still needs its round-2 verification;
  a concern upheld by the lens re-records and the owner closes it
  - the same act the ledger already carries on the finding it rides.
end note
note bottom of EFF
  Deteriorating-trend watch: the TES tracker lag is on its second
  occurence in two milestones - the Test Manager's next close carries it,
  and a third occurrence is the escalation the Project Manager reads.
end note
@enduml
```

#### The moderation outcome of round 2

Both round-1 concerns of this moderation were answered by the Reviewer lens, both **upheld**; round 2 verified each answer against the live inspection record and the finding the answer cites:

| # | Lens · artifact · point | Answer | Verification |
|---|---|---|---|
| 1 | Reviewer · Design Model · IARI-TRACE (concernId 1) | **Upheld** — the inspection was re-recorded with the point Failed, the initial Pass withdrawn as contradicted by the lens's own finding | The re-recorded inspection carries the point Fail with Design Model#F7, the artifact standing at 17 Pass, 2 NotApplicable, 1 Fail; the verdict now matches the finding it rides; verified against the artifact's own text (the section map row the concern quoted) |
| 2 | Reviewer · Risk List · IARI-COPY (concernId 1) | **Upheld** — the inspection was re-recorded with the point Failed, finding Risk List#F5 (Reviewer lens), convergent with the Management Reviewer lens's open Risk List#F5 | The re-recorded inspection carries the point Fail with Risk List#F5; the convergent records converge on one logical defect and one owner correction (the Project Manager's one register re-read pass); verified against the register rows and the mitigation table's Status column the concern quoted |

The review is satisfactory at the close of round 2: every verdict the executed lenses gave is verified to hold against the artifacts they inspected, the checklists `get_inspection_checklist` returned, the findings ledger and the live owners; both raised concerns are answered and verified; no new verdict is defeated by any artifact text this round; no further concern is raised. The Business Reviewer is INACTIVE — did not evaluate this review (nothing of its list was due at this milestone).

Coverage: Reviewer 12 of 12 artifacts inspected and verified; Management Reviewer 3 of 3 inspected and verified; Business Reviewer 0 of 0 (inactive). 2 concerns raised in round 1, 2 upheld, 0 dismissed, 0 without an answer; 0 concerns raised in round 2.

#### Review effectiveness of this review, at the round-2 state

```plantuml
@startuml
title Portal — IOC milestone review: review effectiveness at the round-2 state, Construction I1
skinparam classAttributeIconSize 0
object "Review coverage" as COV {
  Reviewer : 12 of 12 artifacts inspected, verified this round
  Management Reviewer : 3 of 3 inspected, verified this round
  Business Reviewer : INACTIVE - 0 due
  coverage : 100 percent of the inspection universe
}
object "Open findings (ledger, by name)" as FND {
  0 Critical
  6 Major : DM F7, UCM F7, SAD F7, TC F3 (trace stewardship) + IM F1 F2 (the unmerged iteration)
  5 Minor records : Risk List F5 x2 lens records, Iteration Assessment F7, TES F10 occ 2, IM F10 occ 2
  1 Info : IM F11
  0 deferred, 0 rejected without a reason
}
object "Resolutions verified live" as RES {
  10 closed at Construction I1 : Vision F2, UCM F6, DM F6, TC F2, Risk List F4 x2, Iteration Plan F3 x2, Iteration Assessment F5 F6
  5 earlier-generation records verified : DM F3 F4 F5, SAD F6, Review Record F2
}
object "Moderation" as MOD {
  round 1 : 2 concerns raised
  round 2 : both answered upheld, verified; 0 new concerns
  verdict : the review is satisfactory
}
object "Metrics" as EFF {
  defect density this milestone : 13 findings over 12+3 inspected artifacts + the SCM surface
  removal efficiency : 11 of 21 records closed, 10 of them this milestone - the trend rides the convergence chain
  rework : each open record names one owner act, none invented
  watch : TES tracker lag on its second occurrence - a third is escalation to the Project Manager
}
COV --> FND : the universe the coverage measures
FND --> RES : the records the prior milestones left open
FND --> MOD : the verdicts the lens inspection is read against
MOD --> EFF : the metrics this review reports
@enduml
```

### Code Reviewer lens
<!-- review: Construction I2 -->

**Summary judgment of this pass: REQUEST CHANGES re-emitted on PR #39 (review 6444334914) — the remediation half-executed (the dead-path file emptied, not deleted); no new defect from this lens; both prior records of this lens resolved in state (the pass-1 no-op closures repaired at the correct indices).**

The pass in one view: the queue holds PR #39 alone. Its re-read found one change since review 6444229946: `github/workflows/ci.yml` on `iteration/C1` is now an **empty file (0 bytes, sha e69de29b)** — the diverged pipeline content is gone, but the file and its `github/` directory remain at the path the CI provider does not read: still a second pipeline definition in the tree, still the build-structure defect Implementation Model#F1 carries. The true remediation (delete the file and the directory, keep `.github/workflows/ci.yml` as the one pipeline definition) is unchanged, and the verdict stays REQUEST CHANGES — an empty file is not a deletion. The other nine modules re-verified conformant; CI green at the head (run 50843845889, success, 766a61b2).

Ledger integrity this pass: the two prior records of this lens (Implementation Model#F10 occurrence 2, Implementation Model#F11) now carry verified Resolutions in the per-artifact ledger — the pass-1 resolve calls had missed (idempotent no-ops on already-closed indices) and were repaired here with fresh evidence at shas f9509e4c / bbf7d0fb.

What closes the iteration: the Implementer deletes the dead-path file and its directory (true deletion), the Software Architect's Iteration Baseline Review re-verdicts, the Integrator merges when APPROVED, tags the C-1 baseline and runs the declared build at the then-head; the six stale vehicles close without merging. No Critical finding stands; no stakeholder question blocks this pass; no declared scope is cut (CON-016).

**Defect distribution of this pass:** 0 Critical, 0 Major, 0 Minor, 0 Info recorded as new (the standing blocker converges with the open Reviewer-lens record, one ledger row); 2 prior records resolved with applied resolutions (F10 occ 2, F11); 1 standing Major restated through its ledger row.

```plantuml
@startuml
title Disposition — Construction iteration 2 pass 2: from half-remediation to the approval path

object "PR #39 - iteration C1 close\n(UC-001, UC-007, UC-009)" as P {
  productive code = 10 of 10 modules conformant
  CI = green (run 50843845889)
  verdict = REQUEST CHANGES (review 6444334914)
}
object "The half-remediation\nM1 dead-path file" as M1 {
  as found this pass = empty file, 0 bytes,
  sha e69de29b - content gone, file present
}
object "The one remediation\nImplementation Model#F1" as F1 {
  owner = Implementer + Integrator
  act = DELETE the file and the github/
  directory; keep .github/workflows/ci.yml
}
object "Ledger repairs this pass" as L {
  F10 occ 2 = Resolved, applied
  F11 = Resolved, applied
  verified at shas f9509e4c / bbf7d0fb
}
object "Gate re-run" as G {
  after the true deletion = Architect re-verdicts,
  Integrator merges, tags C-1, runs green
  then = this lens APPROVES on the re-read
}

P --> M1 : re-read this pass
M1 --> F1 : still a second definition
F1 --> G : one true deletion
L ..> P : closed in state, record agrees
note bottom of G
  An empty file is not a deletion: the verdict cannot
  move while the dead-path file exists. Every other
  check Pass. One act moves the verdict.
end note

@enduml
```

**Entry criteria of this pass, recorded:** the review package read before the verdict (the S1 surface reads, the ledger, the PR diff file-by-file and the dead-path file read from the branch); the checklist applied module by module (10 of 10, each recorded Pass/Fail); every prior record of this lens reconciled before the verdict (the two pass-1 no-ops repaired at the correct indices); the terminal disposition emitted in the same turn the diff was read.
