## Document Control
### Reviewer lens
<!-- review: Construction I1 -->

- Phase: Construction
- Status: Draft — Construction iteration 1
- Milestone Target: Initial Operational Capability (IOC)

### Management Reviewer lens
<!-- review: Construction I2 -->

- Phase: Construction
- Status: Draft — the Management Reviewer lens records the Construction iteration 2 IOC review; the other lenses' blocks are not this lens's
- Milestone Target: initial Operational Capability (IOC) — not achieved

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
<!-- review: Construction I2 -->

#### Technical (Reviewer) lens — findings, Construction iteration 2

**New findings of this lens at this milestone.**

| Finding | Severity & criterion | Statement | Remediation |
|---|---|---|---|
| Implementation Model#F3 | Major — `exit-criterion-unmet` | The Construction C-2 increment is on no ref: no branch `iteration/C2` exists, no pull request open or closed has that head, `src/Portal.Api` carries five areas (Category, Clocking, Directory, Export, Identity) with no `News` area — COMP-005 News Service (INT-004) and COMP-009 Audit Trail (INT-008) do not exist in code, the TBL-002 news_item and TBL-004 audit_record repositories are absent, `src/Portal.Web/Pages` carries no employee news view and no HR publish/edit/unpublish/feature pages, and `tests/` carries no news suite or audit test. The trace chain confirms CLS-017/CLS-018/CLS-025 carry no `[Implements]` child. 23 news-family Test Cases plus mechanism cases TC-035, TC-040, TC-058, TC-072 are Blocked. Approved CR Issue #45 (owner Implementer, priority critical) records the same defect; the C-1 carried set stands evidenced at iteration/C1 766a61b2 (run 50843845889, success). | Execute Issue #45: build COMP-005/COMP-009, the two repositories, the employee news view and the HR news pages, and the news/audit suites, on a branch of its own through iteration/C2; then the Integrator merges and the iteration-close PR carries it to main with a green run so TC-071..TC-103 reach an executed verdict. No scope change (CON-016). |
| Implementation Model#F4 | Major — `trace-gap` | Source files under `src/` carry no [Tests] child (S1 tree marks): `src/Portal.Api/Category/WorkerCategoryService.cs`, `src/Portal.Infrastructure/Persistence/NpgsqlCategoryRepository.cs`, `src/Portal.Domain/Clocking/ClockingRecord.cs`, `src/Portal.Api/Directory/DirectoryEntry.cs`, and the interface files `src/Portal.Api/Clocking/IClocking.cs`, `src/Portal.Api/Identity/IAuthorisation.cs`, `src/Portal.Api/Directory/IDirectorySearch.cs`, `src/Portal.Infrastructure/AdDirectory/IADDirectoryRead.cs`, `src/Portal.Api/Category/ICategoryRegistry.cs` — code nothing tests (or, for pure interface files, coverage hanging on consumer suites with no edge registered on the file). The category write path untested is the substantive half: a wrong closed-list value or an unaudited category change would ship green. | The Tester registers the missing [Tests] edges: unit assertions on WorkerCategoryService (CON-005 list, NFR-005 HR-only) and an integration test on NpgsqlCategoryRepository against the PostgreSQL 18 the CI already provisions; consumer suites register the edge on the interface files they exercise. |
| Design Model#F8 | Minor — `contained-defect` | Two renderings of the same classes disagree in one artifact: the Construction API-001 block declares CLS-012's store field as `IClockingRepository` while the baseline block declares `IPortalStore`, and carries only 200/400/409 in its API-001 rows while the Interface Contracts section (and the implemented code on iteration/C1) declare 401 (SS-01) and 403 as terminal answers. | Align both renderings: the store field per the composition seam (IClockingRepository), and all four terminal answers (200/400/409/401/403) in the API-001 interface block — or merge the two renderings into one. |

**Reconciliations of this lens's prior findings at this milestone — 8 of 8 disposed.**

| Prior finding | Disposition | Evidence |
|---|---|---|
| Use-Case Model#F7 (Major, trace-gap, iter 1) | **Closed Resolved** | The five ends (SEQ-001→UC-001, R014→UC-001, R014→UC-007, TC-057→UC-009, TC-057→UC-010) hang unmarked this milestone: S1 tree zero SUSPECT across 500 nodes; Work Order facts 'Trace links awaiting review: none'; the artifact's own steward-registration block documents the five reviews |
| Risk List#F5 (Minor, contained-defect, iter 1) | **Closed Resolved** | The Mitigation and Contingency lead now names R015 and R016 as the only two avoided risks, with R001/R003 in the accepted remainder; the trace-graph paragraph restated to the seven links, each with its steward, no 'pair' wording |
| Software Architecture Document#F7 (Major, trace-gap, iter 1) | **Closed Resolved** | The gate verdict on PR #39 reads 'The suspect edge R014 → COMP-001 was reviewed against the changed COMP-001 this pass... no SUSPECT marker'; the tree reads clean |
| Test Evaluation Summary#F10 (Minor, contained-defect, iter 4) | **Closed Resolved** | The Defects and Incidents lead reads '32 issues — 28 open, 4 closed'; Issue #34 sits in the closed table with its verification citation; #40/#41 carry their live cr:approved state |
| Design Model#F7 (Major, trace-gap, iter 1) | **Closed Resolved** | The changed ends TC-057→CLS-007 and SEQ-001→UC-001 hang unmarked; the artifact's own steward block covers the Designer's registration |
| Test Case#F3 (Major, trace-gap, iter 1) | **Closed Resolved** | The three TC-057 ends read clean in the S1 tree; no change to the catalog's rows needed, as the finding itself ordered |
| Implementation Model#F1 (Major, iter 1) | **Re-recorded under its key — defect stands** | PR #39 still CHANGES_REQUESTED (read this milestone); the remediation is unchanged (the dead-path deletion the Software Architect's gate names); Issue #44 (blocker/critical, Implementer) stands with the two SCM refusals recorded |
| Implementation Model#F2 (Major, iter 1) | **Re-recorded under its key — defect stands** | All six vehicle PRs (#1, #2, #3, #10, #12, #13) still open in the S1 pull-request read; the CCM's closure guards on Issues #5/#6/#7 hold solely on them |

**SCM evidence at this milestone** — CI on `main` green at run 50854079421 (f119910b, 2026-12-21 17:09:07Z); iteration/C1 green at run 50843845889 (766a61b2); iteration/C2 carries no commit and no run; 15 open change-request/defect issues, Issues #44 (blocker/critical) and #45 (major/critical) this iteration's own; PR #39 open CHANGES_REQUESTED and six stale vehicle PRs open.

### Management Reviewer lens
<!-- review: Construction I2 -->

- Phase: Construction
- Status: Draft — the Management Reviewer lens records the Construction iteration 2 IOC review; the other lenses' blocks are not this lens's
- Milestone Target: Initial Operational Capability (IOC) — not achieved

#### Iteration Plan

Reviewed at the Construction iteration 2 IOC milestone; content of record read in the S1 load (Draft, Construction iteration 2 plan of record).

| Inspection point | Verdict | Evidence |
|---|---|---|
| IARI-COPY | Pass | Measured base matches the Work Order's Measured Actuals to the digit (Inception 21,539,828 tokens / 1.2 h / 60 min / 20 runs / 10 artifacts; Elaboration 95,516,963 / 3.2 h / 60 min / 34 runs / 13 artifacts); R015 (16, High, avoid), R016 (12, Significant, avoid), R003/R010 (12), R001/R004 (9), R005/R006/R009 (8), R002/R008 (6) match the Risk List's Risk Register; the build observation is cited to the Risk List's R011 row by id. |
| IARI-DOC | Pass | 'Phase: Construction / Status: Draft — Construction iteration 2 is the current plan / Milestone Target: IOC — not achieved'; the Coarse Roadmap reads 'In progress at C-2'. |
| ITP-OBJECTIVES | Pass | The four phase objectives and O1..O8, each with the evidence that closes it; the eleven use cases stand as the scope's ceiling. |
| ITP-ROADMAP | Pass | Coarse Roadmap (LCO/LCA/IOC/PR, four gates) and the current plan's 25 work items, each with owner role and exit condition. |
| ITP-PROCESS | Pass | Every work item is a stage the IARI DEVELOPMENT PROCESS runs in Construction; Capsule Designer and Business Process Analyst recorded 'not an omission' by their DC triggers; no exit criterion names later-phase work. |
| ITP-SCOPE | Pass | UC-002..UC-006 the increment, UC-001/UC-007/UC-009 carried to the head through the merge chain, UC-008/UC-010/UC-011 C-3's; eleven stand, none dropped. |
| ITP-RISKS | Pass | All thirteen open risks named by identifier in band order; R011/R013/R014 retired on their records. |
| ITP-ACCEPTANCE | Pass | Evaluation Criteria part (a) cites AC-001..AC-005 by identifier, each addressed or deferred to a named iteration. |
| ITP-EXIT | Pass | Two layers kept apart: (a) the five declared criteria, (b) EC-62..EC-81; none mislabelled. |
| ITP-SPEND | Pass | Every figure is a closed-phase actual; 'no per-iteration figure is quoted and none derived by arithmetic'; no token cap (CON-016). |
| ITP-UNITS | Pass | No work item sized in a unit this system does not measure; both gantts 'unanchored, no dates'. |
| ITP-DIAGRAMS | Pass | The iteration-sequence gantt with Gates A–D and the critical-chain activity diagram, plus a work-item gantt and role-profile diagram. |

**Finding of this review on the Iteration Plan: none.** Its inspection is recorded with every point Pass.

#### Risk List

Reviewed at the Construction iteration 2 IOC milestone; content of record read in the S1 load (Draft, re-read at the Construction iteration 2 close).

| Inspection point | Verdict | Evidence |
|---|---|---|
| IARI-COPY | Fail — Risk List#F6 | The ledger-summary sentence names six open Major records (Design Model#F7, Use-Case Model#F7, Software Architecture Document#F7, Test Case#F3, Implementation Model#F1, #F2) while the live ledger at this review carries Implementation Model#F3 and #F4 open and that trace-stewardship class resolved. Same IARI-COPY class this register has five resolved records of. |
| IARI-DOC | Pass | 'Phase: Construction / Status: Draft — re-read at the Construction iteration 2 close / Milestone Target: IOC — not achieved'. |
| IARI-TRACE | Pass | R001..R016 hang in the tree; the seven awaiting links read unmarked (the register's own trace paragraph); the Traceability table carries one DependsOn row per risk. |
| RSK-SCALE | Pass | 'Every risk is scored on the risk-magnitude scale of the IARI baseline — ... This register defines no scale of its own'. |
| RSK-SCORED | Pass | All sixteen rows carry P, I, exposure and the band of the product (R001 9 Sig, R002 6, R003 12 Sig, R004 9, R005 8, R006 8, R007 16 High, R008 6, R009 8, R010 12 Sig, R011 6 Ret, R012 16 High, R013 3 Ret, R014 8 Ret, R015 16 High, R016 12 Sig). |
| RSK-STRATEGY | Pass | R015 avoid names the deletion, the merge, the tag, the declared build at the then-head and the re-verdict (Issue #44); R016 avoid names the Tester's assertions and the Test Designer's explicit-failure fix (Issue #18); every accepted risk carries mitigation and contingency. |
| RSK-OWNER | Pass | Thirteen open rows name their owner in the mitigation table. |
| RSK-ACCEPTED | Pass | R007 and R012 at High cite the recorded pre-grant of STK-001 with the class each falls in; R001/R003/R004/R010 at Significant likewise. |
| RSK-RETIRED | Pass | R013 on the Design Model's subject attributes; R011 on run 50854079421 at f119910b (success, the head it reads against); R014 on the SAD's Architecture standing. |
| RSK-ACTOR | Pass | Every open mechanism names an actor this project has; none needs staffing, skills or morale. |

```plantuml
@startuml
title Review Record — Management Reviewer lens: the Risk List's inspection, one Failing point

skinparam classAttributeIconSize 0

class "IARI-COPY" as COPY {
  verdict : Fail — Risk List#F6
  defect : the ledger-summary sentence enumerates
  an open-Major set the live ledger no longer carries
  the citation form this register has five
  resolved records converging on it
  recommendation : one fact, one place —
  the register states its own claim only and
  reads the ledger live at every close
}
class "The nine passing points" as PASS {
  IARI-DOC, IARI-TRACE, RSK-SCALE, RSK-SCORED,
  RSK-STRATEGY, RSK-OWNER, RSK-ACCEPTED,
  RSK-RETIRED, RSK-ACTOR — all Pass,
  each with its evidence cited in the inspection record
}
COPY --> PASS : the F6 defect changes no verdict of the nine

note bottom of COPY
  Severity: Minor (contained-defect). The register's risk facts,
  magnitudes, strategies and acceptance postures are its own
  and correct; the defect is one sentence carrying enumerated
  state where the citation form was owed. No magnitude, no
  acceptance posture and no exit criterion moves.
end note
@enduml
```

#### Iteration Assessment

Reviewed at the Construction iteration 2 IOC milestone; content of record read in the S1 load (Draft, Construction iteration 2 assessed).

| Inspection point | Verdict | Evidence |
|---|---|---|
| IARI-COPY | Pass | Per-case verdicts and evidence state handed to their owners by citation ('the Test Case artifact's and the Test Evaluation Summary's record ... restates no verdict of its own'); the mission verdict cited from the TES; the gate-verdict half of EC-36 cites the Software Architecture Document by the E-2 precedent; the spend reconciliation block names which figure set governs. |
| IARI-DOC | Pass | 'Phase: Construction / Status: Draft — Construction iteration 2 assessed / Milestone Target: IOC — not achieved'. |
| ITA-OBJECTIVES | Pass | The C-2 block judges each objective Not met or Met with the artifact or observation that decides it; O1, O2, O3, O4, O6 Not met; O5, O7 and the O8 re-read Met. |
| ITA-CRITERIA | Pass | One row per criterion the C-2 plan carried (EC-62..EC-65, EC-68, EC-73..EC-81), 6 Met, 7 Not met, EC-81 'follows this record'; the exit-criteria class diagram carries the same verdicts. |
| ITA-VARIANCE | Pass | Variance T carries both halves of its root cause (the file emptied, not deleted; the news family not started) and its adjustment (Issues #44 and #45, priority:critical, the re-verdict/merge/tag/build chain); variance U carries its cause and adjustment. Both record 'no declared scope cut, no agent role added'. |
| ITA-METRICS | Pass | The measuresalt table opens with 'Metric goal — the decision the measurement enables'; the spend is recorded as a per-iteration observation under the reconciliation rule, quoted nowhere as a forecast base. |
| ITA-VERDICT | Pass | 'The IOC milestone is not this record's to declare — the milestone review reads this assessment and Gate C is the stakeholder's answer'; no verdict of its own anywhere. |

**Finding of this review on the Iteration Assessment: one — Iteration Assessment#F8 (Minor, contained-defect).** The C-2 close's live-reads are stale against the owner surfaces: (a) the C-2 table's head-of-main read records run 50854079421 at f119910b while the Test Evaluation Summary observed the head at 9dd742cb (run 50782130326) — the two artifacts disagree on the head's identity; (b) the External Changes closure paragraph restates the pull-request states as a carried list while the Change Request ledger's closure section owns that state and this review is resolving records while it runs. Both are citation-form corrections, one reading pass, no owner artifact touched.

```plantuml
@startuml
title Review Record — Management Reviewer lens: the Iteration Assessment's inspection and its one finding

skinparam classAttributeIconSize 0

class "The seven passing points" as PASS {
  IARI-COPY, IARI-DOC, ITA-OBJECTIVES, ITA-CRITERIA,
  ITA-VARIANCE, ITA-METRICS, ITA-VERDICT — all Pass,
  each with its evidence cited in the inspection record
}
class "IARI-COPY second read" as FIND {
  verdict : Fail — Iteration Assessment#F8
  defect (a) : the head-of-main read records run
  50854079421 at f119910b while the Test
  Evaluation Summary records run 50782130326
  at 9dd742cb - the two artifacts disagree on
  the head's identity
  defect (b) : the closure paragraph restates
  the PR states as a carried list its ledger owns
  recommendation : one fresh live-read pass,
  both sites taking the citation form
}
PASS --> FIND : the F8 defect is the same class
note bottom of FIND
  Severity: Minor (contained-defect). No exit criterion of the
  assessment moves on either stale read; the verdicts EC-62..EC-80
  rest on the owner surfaces, cited.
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
<!-- review: Construction I2 -->

<!-- review: Construction I2 -->

**Two prior records of this lens close Resolved at this review; two new Minors recorded this milestone; no Critical and no new Major of this lens.**

| Prior finding | Disposition | Evidence the closure cites |
|---|---|---|
| Risk List#F5 (Minor, contained-defect, iter 1) | **Resolved** | The register's Risk Mitigation and Contingency lead now names R015 and R016 as the only two risks the strategy column carries as avoid, with R001 and R003 in the accepted remainder naming the pre-grant classes they fall in; the trace-graph paragraph reads the seven previously-awaiting links, each with its steward, no "pair" wording. Cited evidence read in the S1 load this milestone. |
| Iteration Assessment#F7 (Minor, contained-defect, iter 1) | **Resolved** | The C-1 block's O5 row, EC-67's evidence cell and Rework Required all name the seven awaiting-review links with each steward; the "clean before the milestone" claim is gone; EC-67 stands Met on its own six-edge test. Cited evidence read in the S1 load this milestone; the convergent Reviewer-lens record of the Risk List trace paragraph closed on the same corrections. |

**New records of this lens at this milestone — two, both Minor, both `contained-defect`, both converging on the one-fact-one-place citation rule the two artifacts' own resolved IARI-COPY records converge on.**

| Finding | Artifact#Key | Criterion | What it states |
|---|---|---|---|
| The register's ledger-summary sentence enumerates an open-Major set the ledger it cites no longer carries at the review the register feeds (four resolved trace-stewardship records named open; the open Implementation Model#F3/#F4 records unnamed) | Risk List#F6 | contained-defect | One register re-read pass: the sentence restated as the register's own claim only, the ledger read live at every close, never a named set repeated. Owner: Project Manager, its next PM turn. |
| The C-2 close's live-reads stale against the owner surfaces — the head-commit read (run 50854079421 at f119910b) diverging from the Test Evaluation Summary's head observation (run 50782130326 at 9dd742cb), and the External Changes closure paragraph restating the pull-request states the Change Request ledger's closure section owns | Iteration Assessment#F8 | contained-defect | One fresh live-read pass taking the citation form at both sites. Owner: Project Manager, its next PM turn. |

**Open MR-lens findings after this turn: none.** Both new Minors carry `needsRework = false` and hold no milestone (Minor records hold only the milestone that closes the cycle); the six open Major records at this IOC are the Reviewer lens's (Implementation Model#F1, #F2 re-recorded under their keys; #F3, #F4 new), closed by that lens's act.

```plantuml
@startuml
title Review Record — Management Reviewer lens: Resolutions and Actions at the Construction iteration 2 IOC review

skinparam classAttributeIconSize 0

class "Closed Resolved — 2 prior records" as CLOSED {
  Risk List#F5 — the Mitigation lead names R015
  and R016 as the only two avoid rows; R001 and
  R003 in the accepted remainder with their
  pre-grant classes; the trace paragraph names
  the seven links with each steward
  Iteration Assessment#F7 — the C-1 block names
  the seven awaiting links at O5, EC-67 and
  Rework Required; EC-67 stays Met on its own test
}
class "Recorded this review — 2 (both Minor)" as NEW {
  Risk List#F6 — the ledger-summary sentence
  enumerates an open set the live ledger no
  longer carries; one sentence to the citation form
  Iteration Assessment#F8 — the C-2 live-reads
  stale against the owner surfaces; one
  reading pass to the citation form
}
NEW --> CLOSED : the same one-fact-one-place rule\nboth artifacts already converged on

note bottom of NEW
  No Critical and no new Major of this lens stands.
  The six open Major records are the Reviewer lens's
  (Implementation Model#F1..#F4); closures are that
  lens's act. Both new Minors carry needsRework = false
  and hold no milestone.
end note
@enduml
```

## Disposition
**Verdict for my lens at this IOC gate.** No-Go (Disposition) — the initial Operational Capability milestone is not reached. 0 Critical, 6 Major open records stand (Implementation Model#F1..#F4, the Reviewer lens's records); the mission verdict MISSION NOT MET, its owner the Test Evaluation Summary. Gate C is not asked this turn.

### Management Reviewer lens
<!-- review: Construction I2 -->

**Verdict: No-Go (Not Accepted)** — the Initial Operational Capability milestone is not reached at the Construction iteration 2 close. **0 Critical, 6 Major open records** (Implementation Model#F1..#F4 — the merge line, the six stale vehicles, the news family on no ref, code nothing tests — the Reviewer lens's records, carried by that lens's act at this same review). The mission verdict is MISSION NOT MET, its owner the Test Evaluation Summary; the mission's evidence state at this close is the TES's record, cited and not restated here.

**The four-axis health scorecard.** Scope GREEN — eleven use cases stand, all traced 1:1 to FR-001..FR-011, none dropped, none added, none waived; the requirements baseline untouched; UC-001/UC-007/UC-009 built and tested at iteration/C1; the Design Model's two contract rows landed. Quality RED — MISSION NOT MET (its owner the TES); 15 open CRs with two blockers (#44 holding the merge line, #45 the whole planned C-2 increment on no ref); the store constraints that never fired (Issues #17, #19), the silent return (Issue #18) and the unasserted designed boundaries (Issue #28) stand. Schedule RED — the phase takes a third unplanned iteration; PR #39 is not merged; no baseline is tagged; the head of `main` carries no increment. Cost AMBER — R007 (High, 16): spend rises without the milestone passing; the C-2 reading is 47,589,676 tokens + 1:22:23 agent time, a per-iteration observation quoted nowhere as a forecast base; CON-016 sets no token cap and no declared scope is cut to fit an estimate.

```plantuml
@startuml
title Review Record — Management Reviewer lens: the four-axis health scorecard at the Construction C-2 close

skinparam classAttributeIconSize 0

class "SCOPE — GREEN" as SCOPE {
  eleven use cases stand, traced 1:1 to FR-001..FR-011,
  none dropped, none added, none waived
  the requirements baseline untouched
  UC-001 UC-007 UC-009 built and tested at iteration/C1
  the Design Model's two contract rows landed this close
}
class "QUALITY — RED" as QUALITY {
  the mission verdict MISSION NOT MET (TES owns it)
  15 open CRs, two blockers:
  Issue 44 holding the merge line,
  Issue 45 the whole planned C-2 increment
  the store constraints Issues 17 and 19,
  the silent return Issue 18,
  the unasserted boundaries Issue 28 stand
  no verdict on the head of main
}
class "SCHEDULE — RED" as SCHEDULE {
  the phase takes a third unplanned iteration
  PR 39 is not merged; no baseline is tagged
  the head of main carries no increment
}
class "COST — AMBER" as COST {
  R007 High 16 - spend rises without the milestone passing
  C-2 reading 47,589,676 tokens + 1:22:23 agent time,
  a per-iteration observation quoted nowhere
  as a forecast base
  CON-016 sets no token cap; no declared scope cut
}

SCOPE --> QUALITY
SCOPE --> SCHEDULE
QUALITY --> COST : the two blockers cost\nthe phase its iteration

note bottom of SCOPE
  One green axis does not make a green project: the red axis requires
  explicit attention and mitigation commitment before the review concludes.
end note
@enduml
```

**The IOC compliance table** (validated diagram, the class-diagram form of the 6 Met / 7 Not met / 1 follows):
- **Met — 6:** EC-73 (the seven trace links cleared — the stewards' registrations landed, one recording lens's act outstanding), EC-68 (the two contract rows landed), EC-77 (every CR dispositioned), EC-78 (the register re-read, no risk retired and none upgraded on a guess), EC-79 (the plan shape held), EC-80 (this record written before the review).
- **Not met — 7:** EC-62, EC-63, EC-64, EC-65, EC-74, EC-75, EC-76 — the merge line and the increment, explained by the two blockers (#44, #45) and the six stale vehicles.
- **Follows this record — 1:** EC-81 — the review and Gate C, exercised at this review and asked once after the Coordinator's satisfactory confirmation.

**What would close the gate.** The convergence chain, exactly as the two blockers' verifications name it: Issue #44's true file deletion (the remediation `emptied is not deleted` the Reviewer lens's Implementation Model#F1 carries), the Software Architect's re-verdict, the Integrator's merge + tag + declared build at the then-head (EC-62, EC-63); the six stale vehicles closed without merging (Implementation Model#F2 — Implementation Model#F3, #F4); the news family built to the declared contract (Issue #45; EC-75) and its cases executed; R016's avoid stage — the assertions Issues #17, #19, #28, #35, #40, #41 name executed and Issue #18's silent return replaced by an explicit failure (EC-76). No declared scope is cut (CON-016), no agent role added, no token cap set.

**Entry-criteria verification, recorded per artifact (this lens's inspection at this milestone):** the Iteration Plan (12/12 points Pass), the Iteration Assessment (7/7 points Pass — the F8 minor finding recorded separately), the Risk List (9/10 points Pass, the F6 minor finding on IARI-COPY) — **no open Critical or Major finding of MY lens stands**; the six open Major records are the Reviewer lens's. My inspection is recorded on all three artifacts the Work Order names.

**What the gate rests on — the verdict's evidence trail.** The mission verdict from the TES § Conclusions (its owner); the merge line from the Change Request ledger's closure section (its owner); the six-open-Major count from the findings ledger read at this review; the scorecard from the register and the record cited; Gate C's ask discipline from the Work Order's instruction: the stakeholder question is asked at the re-run for the sanction, not now.

**I ask the stakeholder nothing at this turn.** Gate C re-asks once, after a satisfactory review — this turn records the review and its verdict; once the Review Coordinator finds the review satisfactory, I run again for the milestone's sanction ask at Gate C.
