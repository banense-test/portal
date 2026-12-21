## Document Control
- Phase: Construction
- Status: Draft — Construction iteration 2 assessed; the record ends at the Construction iteration 2 close
- Milestone Target: Initial Operational Capability (IOC) — not achieved
## Iteration Objectives Reached
**Inception iteration 1 — the four phase objectives this iteration was planned against.** Judged against the exit criteria of the Iteration Plan (EC-1..EC-11) and the Test Evaluation Summary; the evidence for each is the artifact or test result named beside it.

| Phase objective | Outcome | Basis |
|---|---|---|
| Define Project Scope | Met | UC-001..UC-011 baselined 1:1 to FR-001..FR-011 (Use-Case Model, Traceability); SS-01..SS-11 state the cross-cutting mechanisms (Supplementary Specification) — EC-1, EC-2 |
| Identify Critical Risks | Met | R001..R010 scored on the IARI scale with magnitude, strategy, mitigation and contingency, each tracing to the elements its mechanism threatens; R011 registered from the build state this iteration leaves, R012 from the withheld sanction (Risk List) — EC-3, EC-4 |
| Tailor Development Process | Met | Development Case records `business-process-led = false`, `real-time-system = false`, all six OPTIONAL triggers evaluated `fired = false`, the version policy and the tool references — EC-9, EC-11 |
| Establish Feasibility | Met | The candidate architecture is named inside the pinned version policy — COMP-001..COMP-011, ADR-001..ADR-008 (Software Architecture Document); the build environment ran green at the commit the Integrator declared — EC-7, EC-8. EC-8 carried variance A at the time of writing (a later run at the head ended cancelled); the SCM now observes run 50516901981 on commit `0c1a5bab` at the head of `main` as success, and R011 is re-scored on that observation |

**Not this iteration's to declare.** The LCO milestone is answered by the milestone review that reads this assessment and then by the stakeholder's confirmation at Gate A. The phase is open; this record states the facts the review weighs.

**How the gate answered.** The stakeholder confirmed the declared scope and objectives and withheld the sanction to advance past the LCO, with two Major findings open on the Software Architecture Document. The phase therefore takes a second Inception iteration — the correction iteration — whose exit criteria are EC-12..EC-19 (Iteration Plan, Evaluation Criteria); its obligations are recorded in Rework Required below.

```plantuml
@startuml
title Portal — Inception I-1 as executed: the critical chain, the variances, and where each adjustment lands

start

:Process Engineer - Development Case, contribution rules
Environment - High;

:System Analyst - Vision, Use-Case Model, Supplementary Specification
Requirements - Critical
UC-001..UC-011 traced 1:1 to FR-001..FR-011; SS-01..SS-11;

:Project Manager - Risk List, Iteration Plan
R001..R010 scored and traced; roadmap and fine plan baselined;

:Software Architect - candidate architecture
COMP-001..COMP-011, ADR-001..ADR-008 inside the pinned technology baseline;

:Integrator - Build Environment Setup
run 50516470407, success, commit 7737fb2f, main;

if (build state at the head of main) then (a later run was cancelled)
  :VARIANCE A - run 50516869811 at commit d72c5431 was cancelled;
  note right
    Adjustment: R011 registered; the Integrator
    re-establishes a successful run at the head of
    main before any component work of E-1.
    Superseded by observation: run 50516901981
    on commit 0c1a5bab at the head, success.
  end note
else (green)
  :no variance on the build;
endif

:Test Manager - Test Evaluation Summary
evaluation mission and testability basis, no result claimed;
note right
  VARIANCE B - the plan's work item 9 expected nothing
  written. Adjustment: E-1 states the summary is evolved
  from this mission, its Test Summary section recording
  the first executed results.
end note

:Change Control Manager - no change request existed
the ledger is not opened;

:Project Manager - Iteration Assessment
this artifact, written before the milestone review reads it;

:LCO milestone review - four findings, 0 Critical, 2 Major, 2 Minor;
:Stakeholder LCO confirmation gate - asked once;
note right
  Scope and objectives confirmed; sanction to advance
  past the LCO withheld. Consequence: Inception I-2,
  the correction iteration (R012).
  Measured stakeholder queue time this iteration: 0:00:00,
  which excludes the end-of-iteration approval gate.
end note

stop

legend right
  No spend figure was quoted when this iteration's plan was written,
  because no phase had closed. The measured actual now exists and is
  the base of the Elaboration forecast.
  No token cap exists (CON-016) and none is set.
  No declared scope was cut or deferred.
endlegend
@enduml
```

### Inception iteration 2 — the four phase objectives

Judged against the exit criteria the Iteration Plan carried for this iteration (EC-12..EC-19) and the Test Evaluation Summary. A criterion is judged on its own evidence — the artifact section or observation named beside it. The four findings the LCO review recorded are open in the findings ledger at this assessment: Software Architecture Document#F1, Software Architecture Document#F2 (Major), Development Case#F1, Use-Case Model#F1 (Minor). Their closure is the Reviewer lens's act in the milestone review that follows this record; the corrections they order are in the artifacts.

| Phase objective | Outcome | Basis |
|---|---|---|
| Define Project Scope | Met | This iteration added no use case and dropped none: UC-001..UC-011 still trace 1:1 to FR-001..FR-011 (Iteration Plan, Use Cases and Scenarios Addressed); the scope question was settled at the I-1 gate and no change request exists |
| Identify Critical Risks | Met | R011 re-scored upward on the observation the SCM makes at this close — run 50524126436 on commit 33b0ec20 at the head of `main`, cancelled, while the declared build of record, run 50516901981, stands at commit 0c1a5bab — P=4, I=3, exposure 12, Significant, strategy avoid, remedy stage the Integrator's Architecture Build in Elaboration E-1; R001–R010 and R012 re-read with no change and none retired (Risk List) |
| Tailor Development Process | Met | Development Case#F1 corrected — the trigger-activation diagram is embedded once under Optional Artifact Triggers and referenced from Disciplines and Intensity; no tailoring decision changed and all six OPTIONAL triggers re-evaluate `fired = false` |
| Establish Feasibility | Met — variance C on the build state | The corrected candidate architecture holds inside the pinned version policy: no audit row on the ordinary clocking press path, NFR-002 registered on COMP-011 and NFR-007 on COMP-012 in the trace (Software Architecture Document — Process View, Use-Case View, Logical View, Traceability) |

**The iteration's own objectives, against EC-12..EC-19.**

| # | Objective | Outcome | Evidence |
|---|---|---|---|
| O1 | Every finding open on the Inception baseline is corrected | Met — four corrections in the artifacts; the findings stay open in the ledger until the Reviewer lens resolves them at the review that follows | Software Architecture Document#F1, #F2 corrected (SAD); Development Case#F1 corrected; Use-Case Model#F1 corrected |
| O2 | The register is re-scored against what the SCM observes now | Met in the re-scoring; the green-at-head premise did not survive the iteration — variance C | Risk List — R011 re-scored P=4, I=3, Significant; the head-of-main run 50524126436 recorded as cancelled |
| O3 | The roadmap carries the second Inception iteration and the gate that ordered it; current and next plans rebaselined on the measured actual of a closed iteration | Met | Iteration Plan — Plan and Milestones (Coarse Roadmap, Current Iteration Plan, Next Iteration Plan), Resources |
| O4 | The corrected baseline is in a state the stakeholder can confirm at the LCO gate | Not this iteration's to declare — the milestone review runs after this assessment | Evaluation Criteria; the LCO milestone review that follows |

**Variance C — the run at the head of `main` is cancelled.** Root cause: a commit landed at the head of `main` after this iteration's plan was written (33b0ec20), and its CI run, 50524126436, ended cancelled, while the declared build of record stands at the earlier commit 0c1a5bab. Adjustment: R011 is re-scored to Significant (P=4, I=3, exposure 12) and stays `avoid`; the Integrator's Architecture Build stage of Elaboration E-1 re-establishes a successful run at the head of `main` before any component build or architecture build rests on it (Iteration Plan, Next Iteration Plan work item 14; R011's mitigation row). No declared requirement or constraint is touched and no scope is cut.

```plantuml
@startuml
title Portal — Inception I-2 as executed: the critical chain, the variance, and where the adjustment lands

start

:Process Engineer — Development Case correction
Environment — High
one copy of the trigger-activation diagram; Disciplines and Intensity references it;

:System Analyst — Use-Case Model correction
Requirements — Critical
the UC-001 activity diagram carries alternative A1;

:Project Manager — Risk List and Iteration Plan
Project Management — High
the roadmap carries I-2 and the gate that ordered it;

:Software Architect — candidate architecture correction
Analysis & Design — Medium
Software Architecture Document F1 and F2 corrected: no audit append on the
ordinary clocking press path; NFR-002 and NFR-007 registered in the trace;

:Integrator — build state at the head of main
Implementation — Medium
run 50516901981 on 0c1a5bab, success — the run the plan was written against;

if (a later commit at the head of main?) then (yes)
  :VARIANCE C — run 50524126436 on commit 33b0ec20 at the head, cancelled;
  note right
    Adjustment: R011 re-scored P=4, I=3, exposure 12, Significant, avoid.
    Remedy stage: Integrator, Architecture Build, Elaboration E-1 —
    a successful run at the head of main before any component build rests on it.
  end note
else (no)
  :no further variance on the build state;
endif

:Test Manager, Deployment Manager, Configuration Manager,
Change Control Manager — no test executed, no change requested,
no change request exists;

:Project Manager — Iteration Assessment
this artifact, written before the milestone review reads it;

:LCO milestone review — follows this assessment;
:Stakeholder LCO confirmation gate — asked once, human queue time;

stop

legend right
  No declared scope was cut or deferred, and no agent role was added.
  Tokens and elapsed time are agent work; the gate is days of queue time —
  reported apart, never summed. No token cap exists (CON-016).
  Business Modeling is inactive (business-process-led = false);
  Capsule Designer — real-time-system = false.
endlegend
@enduml
```

### Inception iteration 3 — the four phase objectives

Judged against the exit criteria this iteration's plan carried (EC-20..EC-28) and the Test Evaluation Summary. A criterion is judged on its own evidence — the artifact section or observation named beside it. The findings of the LCO re-review stand open in the findings ledger at this assessment; their closure is the Reviewer lens's act in the review that follows this record.

| Phase objective | Outcome | Basis |
|---|---|---|
| Define Project Scope | Met | This iteration added no use case and dropped none: UC-001..UC-011 still trace 1:1 to FR-001..FR-011 (Iteration Plan, Use Cases and Scenarios Addressed); no change request exists — EC-27 |
| Identify Critical Risks | Met | R011 re-read on the observation the SCM reports now — run 50531663753 at commit 47818c55, success, against the declared build of record run 50516901981 at 0c1a5bab: Moderate (P2 × I3 = 6), strategy avoid, avoid stage the Integrator's Architecture Build in Elaboration E-1; R012 stands at High on the withheld sanction; no risk retired (Risk List) — EC-25 |
| Tailor Development Process | Met | Development Case preserved as baselined — no finding open on it; all six OPTIONAL triggers re-read this iteration through the oracle, `fired = false` for all six |
| Establish Feasibility | Met — variance D on the build state | The candidate architecture stands inside the pinned version policy and its diagram titles carry no superseded stamp (Software Architecture Document). The head of `main` is green at commit 47818c55 while the declared build of record names commit 0c1a5bab — R011 |

**The iteration's own objectives, against EC-20..EC-28.**

| # | Objective | Outcome | Evidence |
|---|---|---|---|
| O1 | The one open Major finding is resolved: the suspect edge COMP-002 → UC-001 is reviewed against the corrected UC-001 and cleared or re-registered by formal trace registration | Met | Trace tree, UC-001: the COMP-002 → UC-001 Realizes edge reads OK with no SUSPECT marker. Use-Case Model#F2 cited |
| O2 | Every open Minor finding on the Inception baseline is corrected | Met — six corrections verified in the artifacts; the findings stay open in the ledger until the Reviewer lens resolves them at the review that follows | Vision#F1, Use-Case Model#F3, Software Architecture Document#F4, Risk List#F1, Test Evaluation Summary#F1 and #F2 corrected in their artifacts |
| O3 | The register is re-read against what the SCM observes now and against what the withheld sanction proved | Met | Risk List — Risk Classification, Risk Register (R011 Moderate on run 50531663753 at 47818c55; R012 High on the withheld sanction), Risk Mitigation and Contingency; no risk retired |
| O4 | The roadmap carries the third Inception iteration and the gate that ordered it; current and next plans stand on the measured actuals of the closed iterations | Met | Iteration Plan — Plan and Milestones (Coarse Roadmap, Current Iteration Plan, Next Iteration Plan), Resources |
| O5 | The corrected baseline is in a state the stakeholder can confirm at the LCO gate | Not this iteration's to declare — the milestone review runs after this assessment | Evaluation Criteria; the LCO milestone review that follows |

**Exit criteria results.**

| # | Exit criterion | Result | Evidence |
|---|---|---|---|
| EC-20 | Use-Case Model#F2 resolved — the edge COMP-002 → UC-001 is reviewed against the corrected UC-001 and reads OK in the trace tree | Met | Trace tree under UC-001: `COMP-002 (Logical/Component) [Realizes]` with no SUSPECT marker. Use-Case Model#F2 cited; closure is the Reviewer lens's act |
| EC-21 | Vision#F1 and Use-Case Model#F3 corrected — the Product Overview and use-case diagram titles drop the iteration stamp | Met | Vision — Product Overview, diagram title "Portal — system boundary, actors and use cases"; Use-Case Model — Use-Case Diagram, title "Portal — Use-Case Model (system boundary, actors, use cases)". Vision#F1, Use-Case Model#F3 cited |
| EC-22 | Software Architecture Document#F4 corrected — the UC-007 sequence, UC-009 sequence and Data view titles drop the iteration stamp | Met | Software Architecture Document — Use-Case View, titles "UC-007 Search Employee Directory — candidate architecture exercised (Use-Case view)" and "UC-009 Export Monthly Clocking CSV — candidate architecture exercised (Use-Case view)"; Data View, title "Portal — Data view: the record families the portal owns". Software Architecture Document#F4 cited |
| EC-23 | Risk List#F1 corrected — the Risk Classification cites the risk-magnitude scale of the IARI baseline and carries no pointer to a section the Development Case does not have | Met | Risk List — Risk Classification, first line: "scored on the risk-magnitude scale of the IARI baseline — probability 1–5 and impact 1–5, with the magnitude being the band the exposure falls in"; no pointer to a Development Case section. Risk List#F1 cited |
| EC-24 | Test Evaluation Summary#F1 and #F2 corrected — the per-iteration surface refreshed from the SCM and the enumeration reading the twelve components | Met | Test Evaluation Summary — Document Control "Draft — Inception iteration 3"; Test Summary build rows read from the SCM this iteration; Test Scope: "the twelve components COMP-001..COMP-012" with COMP-012's PortalEndpoint carried as inspection of the record. The observation of record has since moved again — variance D. Test Evaluation Summary#F1, #F2 cited |
| EC-25 | R011 re-read against the build state the SCM observes now; no risk retired without the artifact, result or observation that removes its cause | Met | `scm_get_build_status`: declared build of record run 50516901981 at 0c1a5bab, success; latest main-branch run 50531663753 at 47818c55, success, completed 2026-12-19 19:47:26Z. Risk List — R011 Moderate (P2 × I3 = 6), strategy avoid, avoid stage unchanged; no risk retired |
| EC-26 | The roadmap carries the third Inception iteration and the gate that ordered it; the current plan is this iteration's and the next plan is Elaboration E-1's; no work item carries a size in a unit this system does not measure; the measured actuals are recorded in both currencies, apart | Met | Iteration Plan — Plan and Milestones (Coarse Roadmap names I-3 and the withheld gate; Current Iteration Plan is I-3's 16 items with no size; Next Iteration Plan is E-1's); the I-1 and I-2 actuals are carried apart from queue time and never summed |
| EC-27 | No declared scope is cut or deferred, and no agent role is added to recover the withheld sanction | Met | Iteration Plan — Use Cases and Scenarios Addressed (eleven use cases, none dropped); Resources ("no role is added to recover the withheld sanction"; the same role profile as I-1 and I-2) |
| EC-28 | The Iteration Assessment records the objectives met or missed against these exit criteria before the milestone review reads it | Met | this artifact, written before the LCO milestone review |

**No objective was missed and none slipped.** O5 is not this iteration's to declare: the milestone review runs after this record.

**Variance D — the head of `main` moved again after the plan was written.** Root cause: a commit, 47818c55, landed at the head of `main` with run 50531663753, success (completed 2026-12-19 19:47:26Z), while the declared build of record remains run 50516901981 at commit 0c1a5bab and the plan's work item 8 named run 50524225789 at ab5379b. Adjustment: R011 is re-read on the observation the SCM makes now — it stays Moderate (P2 × I3 = 6), strategy `avoid`, its avoid stage unchanged: the Integrator's Architecture Build in Elaboration E-1 re-establishes a successful run at the then-head before any component build rests on it (Iteration Plan, Next Iteration Plan work item 14; R011's mitigation row). No declared requirement or constraint is touched and no scope is cut.

```plantuml
@startuml
title Portal — Inception I-3 as executed: the critical chain, the variance, and where the adjustment lands

start

:Process Engineer — Development Case stage
Environment — High
no finding open on the Development Case — preserved as baselined;

:System Analyst — Vision and Use-Case Model corrections
Requirements — Critical
Vision#F1 and Use-Case Model#F3 — the iteration stamps come off both diagram titles
Use-Case Model#F2 Major — the COMP-002 to UC-001 Realizes edge is cleared in the trace tree
and reads OK, no SUSPECT marker;

:Project Manager — Risk List and Iteration Plan
Project Management — High
Risk List#F1 — the scoring scale cites the risk-magnitude scale of the IARI baseline
R011 re-read on the observation the SCM reports now; R012 re-scored High on the withheld sanction;

:Software Architect — Candidate Architecture
Analysis & Design — Medium
Software Architecture Document#F4 — the UC-007 sequence, UC-009 sequence and Data view
titles drop the iteration stamp;

:Integrator — build state at the head of main
Implementation — Medium
run 50531663753 at commit 47818c55 on main, success, completed 2026-12-19 19:47:26Z
the declared build of record is run 50516901981 at 0c1a5bab;

if (did the head of main move after the plan was written?) then (yes)
  :VARIANCE D — a commit 47818c55 landed at the head with run 50531663753, success;
  note right
    Adjustment: R011 re-read on the observation now —
    Moderate (P2 x I3 = 6), strategy avoid, avoid stage unchanged:
    the Integrator's Architecture Build in Elaboration E-1.
  end note
else (no)
  :the observation of record held;
endif

:Test Manager — Test Plan stage
Test — Low
Test Evaluation Summary#F1 and #F2 — Document Control, the Test Summary build row from the SCM
and the twelve components COMP-001..COMP-012 restated from the SAD;

:Deployment Manager, Configuration Manager, Change Control Manager
no change requested — no change request exists, the ledger is not opened;

:Project Manager — Iteration Assessment
this artifact, written before the milestone review reads it;

:LCO milestone review — follows this assessment;
:Stakeholder LCO confirmation gate — asked once, human queue time;

stop

legend right
  No declared scope was cut or deferred, and no agent role was added.
  Tokens and elapsed time are agent work; the gate is days of queue time —
  reported apart, never summed. No token cap exists (CON-016).
  Business Modeling is inactive (business-process-led = false);
  Capsule Designer — real-time-system = false.
endlegend
@enduml
```

### Elaboration iteration 1 — the four phase objectives

Judged against the exit criteria the Iteration Plan carried for this iteration (EC-29..EC-38) and the Test Evaluation Summary. A criterion is judged on its own evidence — the artifact section or test result named beside it. The findings open at this assessment are cited beside the line they bear on; their closure is the recording lens's act in the milestone review that follows this record.

| Phase objective | Outcome | Basis |
|---|---|---|
| Establish Architecture Baseline | Not met — variance F | The baseline is carried in the Software Architecture Document and resolved in the Design Model — SEQ-001, SEQ-002, SEQ-003, the eleven interfaces INT-001..INT-011, the physical schema TBL-001..TBL-004, the navigation map. It is not PROVEN: the three mechanisms sit on three unmerged feature branches under REQUEST CHANGES (Implementation Model#F1..#F5) and the head of `main` carries the web scaffold only — EC-29 met, EC-30 and EC-31 not met |
| Address High-Risk Elements | Partly met — variance E, variance G | R001's empty-attribute path is designed at CLS-020 and INT-009 but never executed (Implementation Model#F3); R008's idempotency key is designed as `ux_clocking_idempotency_key` but has never fired (Implementation Model#F2); R006's script is written and asserted by substring, never run (Issue #5); R013's avoid stage landed its columns in TBL-004 and not in CLS-025 — EC-35 met, EC-31 and EC-33 not met |
| Refine Requirements | Met | The eight outlined use cases are detailed (UC-002, UC-003, UC-004, UC-005, UC-006, UC-008, UC-010, UC-011), the NFR thresholds are fixed in the Supplementary Specification and the screen storyboards are drawn against the CON-019 design — EC-34 |
| Develop Detailed Plan | Met — variance H on the spend | The plan carries E-1 as the current plan and E-2 as the next, no work item sized in a unit this system does not measure, the measured Inception actual as its base in both currencies reported apart, no declared scope cut and no agent role added — EC-37, EC-38 |

**The iteration's own objectives, against EC-29..EC-38.**

| # | Objective | Outcome | Evidence |
|---|---|---|---|
| O1 | The architecture is baselined and PROVEN on UC-001, UC-007, UC-009 | Not met — the baseline holds, the proof does not exist | Software Architecture Document and Design Model carry the three realizations; the executable architecture is on three feature branches and the head build runs green on the scaffold only (Implementation Model#F1..#F5) — EC-29 met, EC-30 and EC-31 not met |
| O2 | The mechanisms the top technical risks name are built, not asserted | Not met — built and not exercised | Implementation Model in the SCM: R006 script, R008 migration, R001 gateway exist on three branches and on none of them was the mechanism run; all 46 Test Cases Blocked |
| O3 | The remaining eight use cases are detailed and the NFR thresholds fixed | Met | Use-Case Model — UC-002..UC-006, UC-008, UC-010, UC-011 with main flow, alternatives and a diagram each; Supplementary Specification thresholds; Use-Case Model Interaction storyboards against `docs/inputs/employee-portal-design.html` |
| O4 | The Design Model carries the analysis classes, design classes, interface contracts, physical schema and navigation map the Architecture Baseline Gate accepts | Not met — the artifacts exist, the gate verdict does not | Design Model complete; Review Record carries the Code Reviewer's five Major findings on the Implementation Model; no acceptance of the architecture build is recorded |
| O5 | The risk register is re-read against what Elaboration proved; R011's avoid stage executed | Partly met | Risk List re-read — R001, R007, R008, R011, R012, R013 re-scored, R014 raised, none retired; R011's avoid stage did not execute (the mechanisms are unmerged) and its stage is the current iteration's work item 14 |

**Variance E — the architecture test execution produced no executed result.** Root cause: the mechanisms exist on three feature branches that no build merges, and the CI pipeline provisions no PostgreSQL 18 and no stand-in directory, so no constraint can fire and no LDAP bind can happen (Issues #4, #6, #7, #8). Adjustment: the five approved change requests are the first Implementation and Test work of Elaboration E-2, and EC-31 carries into Elaboration E-2 with the same wording. No declared requirement or constraint is touched and no scope is cut.

**Variance F — the executable architecture is not on the head of `main`.** Root cause: PR #1, PR #2 and PR #3 each carry a mechanism and each is under REQUEST CHANGES — three design divergences and one untested delivery (Implementation Model#F1..#F5). Adjustment: the five Majors are reworked in Elaboration E-2 before the Architecture Build rests on the head; the first merge of the three branches is registered as R014; EC-30 and EC-36 carry into Elaboration E-2.

**Variance G — R013's avoid stage did not land in the class.** Root cause: the physical schema added `subject_news_item_id`, `subject_ad_user_id`, `subject_calendar_date` and `ck_audit_subject` to TBL-004 and stated that CLS-025 "must carry the matching attributes", but CLS-025 AuditRecord, the AuditEntry command and INT-008 `AppendAsync` carry none of the three. Adjustment: the Designer's Design Model stage of Elaboration E-2 completes the avoid action; R013 stays open at Significant, strategy `avoid`, its stage moved.

**Variance H — the iteration measured far above the base it was planned against.** Root cause: the iteration re-read a live artifact surface that had more than doubled, and closed none of the three exit criteria that require execution. This record holds the per-iteration measurement and R007's row carries it as that risk's re-scoring basis (Reconciliation of the recorded spend and invocation figures, above). Adjustment: R007 is re-scored to High (P4 × I4 = 16). **No Elaboration phase actual exists — the phase has not closed — so the measurement is a per-iteration observation and is quoted nowhere as a forecast base:** the E-2 plan stands on the closed Inception phase actual alone (Iteration Plan; Iteration Plan#F2). No token cap is set and no declared scope is cut or deferred (CON-016).

**No objective was declared met on an assertion.** The three objectives that required execution (O1, O2, O4) are recorded not met and each carries its reason and its adjustment. The LCA milestone is not this record's to declare — the milestone review reads this assessment, and Gate B is the stakeholder's answer.

```plantuml
@startuml
title Portal — Elaboration E-1 as executed: the critical chain, the variances, and where each adjustment lands

start

:Process Engineer — Development Case · Contribution Guide
Environment — Medium
the Development Case for Elaboration, docs/CONTRIBUTING.md carries the code and test conventions;

:Requirements — Use-Case Specification, thresholds, storyboards
System Analyst, Requirements Specifier, User Interface Designer — High
the eight outlined use cases detailed, the NFR thresholds fixed in the Supplementary Specification,
the screen storyboards drawn against the CON-019 design;

:Analysis & Design — Architecture Baseline, Design Model, physical schema, navigation map
Software Architect, Designer, Database Designer, User Interface Designer — Critical
ACL-001..ACL-016, CLS-012..CLS-027, INT-001..INT-011, SEQ-001..SEQ-008,
TBL-001..TBL-004 with their indexes, triggers and privileges;

if (does CLS-025 AuditRecord carry the subject columns?) then (no)
  :VARIANCE G — the avoid stage of R013 did not land;
  note right
    TBL-004 carries subject_news_item_id, subject_ad_user_id,
    subject_calendar_date and ck_audit_subject. CLS-025 and the
    AuditEntry command carry none, and INT-008 requires none.
    Adjustment: R013 stays open, avoid, its stage the Designer's
    Design Model stage in Elaboration E-2.
  end note
else (yes)
  :the audit class carries its subject columns;
endif

:Implementation — Executable Architecture on three feature branches
Implementer, Code Reviewer — Medium
PR #1 (R006), PR #2 (R008), PR #3 (R001) carry the three mechanisms;

if (did the Code Reviewer accept the three PRs?) then (no — five Major findings)
  :VARIANCE F — the mechanisms sit on three unmerged branches;
  note right
    the head of main carries the web scaffold only.
    Code Reviewer: REQUEST CHANGES, Implementation Model F1..F5.
    Adjustment: the five Majors are reworked in Elaboration E-2 before
    the Architecture Build rests on the head, and the avoid stage of
    R011 moves to Elaboration E-2.
  end note
else (yes)
  :the architecture merges and the build rests on the head;
endif

:Test — 46 Test Cases designed, Architecture Test Execution
Test Manager, Test Designer, Tester, Test Analyst — Medium
TC-001..TC-003 the mandatory AC-005 path, TC-014 and TC-015 the empty-attribute read,
TC-020..TC-032 the CSV contract;

if (did any Test Case execute?) then (no — every case Blocked)
  :VARIANCE E — 46 Test Cases, every one Blocked;
  note right
    no Pass, no Fail, no result recorded against any build.
    Five defects raised: Issues 4..8, all approved as Change Requests.
    Adjustment: the five CRs are Elaboration E-2's first Implementation
    and Test work, EC-31 carries into Elaboration E-2.
  end note
else (yes)
  :executed results recorded against the mission;
endif

:Project Manager — Iteration Assessment and Risk List re-read
thirteen risks re-read, none retired, R001, R007, R008, R011 and R013 re-scored on what the iteration proved;
:VARIANCE H — the iteration's measured spend and elapsed time are recorded in this
assessment and carried by R007's row; R007 is re-scored to High. The figure is a
per-iteration observation, not a closed-phase actual, and the plan quotes none;

:LCA milestone review — follows this assessment;
:Stakeholder LCA confirmation gate — asked once, by the Management Reviewer;

stop

legend right
  No declared scope was cut or deferred, and no agent role was added.
  Tokens and elapsed time are agent work, the gate is days of queue time —
  reported apart, never summed. No token cap exists (CON-016).
  The only forecast base is the closed Inception phase actual:
  21,539,828 tokens of agent work, 1.2 h of agent elapsed time, 60 min queue.
  Business Modeling is inactive (business-process-led = false),
  Capsule Designer — real-time-system = false.
endlegend
@enduml
```

### Elaboration iteration 2 — the four phase objectives

Judged against the exit criteria the Iteration Plan carried for this iteration (EC-30, EC-31, EC-33, EC-36, EC-39..EC-47) and the Test Evaluation Summary. A criterion is judged on its own evidence — the artifact section or observation named beside it. Where the fact is the executed evidence state or a per-case verdict, this record cites its owner — the Test Evaluation Summary's Test Summary section and the Test Case artifact — and restates no count of its own. The findings open at this assessment are cited beside the line they bear on; their closure is the recording lens's act in the milestone review that follows this record.

| Phase objective | Outcome | Basis |
|---|---|---|
| Establish Architecture Baseline | Partly met — variance J | The baseline is refined and its one design gap is closed: R013's avoid stage landed and the Design Model carries the three audit subject attributes on CLS-025, the AuditEntry command and INT-008 (EC-33). The Architecture Baseline Gate's verdict is recorded in the Software Architecture Document — accepted, architectural conformance on `PR #16`, the E-2 close vehicle (EC-36). The baseline is still not PROVEN: Issue #15 holds the three architectural mechanism vehicles on one composition root, the build observation at the head is the Risk List's R011 row's, and the three named paths carry no Executed verdict — EC-30, EC-31 and EC-41 not met, EC-31 partly met |
| Address High-Risk Elements | Partly met — variance J | R013 is retired on the Design Model section (the one risk this iteration retired). R001, R006 and R008 stay open on evidence rather than assumption: the migration applies and its unique index fires (Issue #4 closed `cr:complete`), but Issues #5, #7, #17 and #19 are open and the wire, script and export paths carry no Executed verdict — EC-40 partly met, EC-42 not met |
| Refine Requirements | Met | The requirements baseline stands with no scope added and none dropped: UC-001..UC-011 trace 1:1 to FR-001..FR-011, no change request names a scope change, and no screen was added for an excluded capability — EC-43, EC-44 |
| Develop Detailed Plan | Met — variance K on the spend | The plan carries E-2 as the current plan and Construction C-1 as the next, the Construction schedule baselined, no work item sized in a unit this system does not measure, the closed Inception actual as its only forecast base in both currencies reported apart, no declared scope cut and no agent role added — EC-44 |

**The iteration's own objectives, against EC-30..EC-47.**

| # | Objective | Outcome | Evidence |
|---|---|---|---|
| O1 | The architecture is PROVEN by execution on UC-001, UC-007, UC-009 | **Not met** | Issue #15 holds the three architectural mechanism vehicles on the shared composition root `src/Portal.Web/Program.cs`. The build observation at the head of `main` is the Risk List's R011 row — the observation's owner. The executed evidence state and the per-case verdicts are the Test Evaluation Summary's Test Summary section and the Test Case artifact's record: the store half of the suite is executed and the wire, script and export paths carry no Executed verdict — EC-30 and EC-31 not met, EC-31 partly met |
| O2 | Every finding the LCA review left open on the Implementation Model is corrected and re-reviewed, and the five approved change requests are closed | **Partly met** | The five Code Reviewer Majors (Implementation Model#F1..#F5) are no longer open in the findings ledger; the Code Reviewer's iteration 2 record is Implementation Model#F6, a Minor. Of the five change requests, Issue #4 is closed `cr:complete`; Issues #5, #6, #7 and #8 are left open by the CCB on their verification criterion because the three approved vehicles are held by Issue #15 — EC-39 met, EC-40 partly met |
| O3 | R013 is avoided — the audit row can name its subject in the class, not only in the table | **Met** | Design Model — Design Packages and Classes: CLS-025 AuditRecord and the AuditEntry command carry `SubjectNewsItemId`, `SubjectAdUserId` and `SubjectCalendarDate`; INT-008 `AppendAsync` requires the subject of the event per `ck_audit_subject`; `AuditTrailWriter.ValidateSubject` holds the same rule. Risk List — R013 retired on that section — EC-33 met, EC-45 met |
| O4 | The Architecture Baseline Gate records its verdict on the architecture build | **Met** | The Software Architecture Document — the artifact that declares the Architecture Baseline Gate's verdict — records it accepted, architectural conformance on `PR #16`: the E-2 close vehicle whose CI-green head is the architecture build the gate rendered on. No departure was raised as a Change Request on it — the Change Request ledger's closure table closes every CR on its own verification row, none on PR #16, and records PR #16 closed with review state APPROVED — EC-36 met |
| O5 | The risk register is re-read against what execution proved | **Met** | Risk List re-read at this assessment: R013 retired on the Design Model section; R014 re-scored High (P4 × I4 = 16) on its materialisation as Issue #15; R011, R001, R006, R008, R010 and R012 re-read; no further risk retired — EC-45 |
| O6 | The LCA milestone is put to the stakeholder on a proven baseline | **Not this iteration's to declare** — the milestone review runs after this assessment | Evaluation Criteria; the LCA milestone review that follows |

**Two of six objectives missed, and the miss is the same gap in each.** O1 and O2 both turn on one thing: the three architectural mechanism vehicles are not merged, so no architectural mechanism sits on the head and no case executes on the three named paths. Issues #5, #6, #7 and #8 do not fail on their own merits — each is held by Issue #15. That is variance J, recorded below with its root cause and its adjustment. O4 is met: the Architecture Baseline Gate's verdict is recorded in the Software Architecture Document on the architecture build the E-2 close vehicle carried, and the artifact verdict does not pass the LCA milestone — the milestone review and Gate B decide that afterwards.

**Variance J — the mechanism branches did not merge, and the architecture is not on the head.** Root cause: the three branches built in parallel against one composition root, and the Integrator's merge attempt recorded Issue #15 — the three approved vehicles held on `src/Portal.Web/Program.cs`, naming the three subsystems they carry, UC-001, UC-007 and UC-009. This is R014 materialising. Adjustment: the CCB approved Issue #15 with the Implementer as executor (`priority:critical`) — rebase the three approved head branches onto the iteration/E2 head over one composition root, the branch PR #10 carries reissued under a conforming name in the same rebase (Issue #20). R014 is re-scored High (P4 × I4 = 16) with that stage as its `avoid` stage; R011's `avoid` stage — the Integrator's Architecture Build — is outstanding behind it. **No declared scope is cut and no agent role is added:** the remedy is another iteration of the phase, carrying the same exit criteria with their wording intact.

**Variance K — the iteration measured above the base its plan was written against.** Root cause: the iteration re-read a live artifact surface of 1,073,258 characters across 13 artifacts and closed one of its six objectives that required execution. The measured spend of this iteration is recorded here as the Iteration Assessment's own observation — a per-iteration reading, not a phase actual: **no Elaboration phase actual exists, because the phase has not closed**, so it is quoted nowhere as a forecast base (this record, Reconciliation of the recorded spend and invocation figures; Iteration Plan#F2). Adjustment: R007 stays High, and the adjustment it forces is convergence on the exit criteria the iteration did not close — the merge (Issue #15), the architecture build, and the executed results. No token cap is set and no declared scope is cut or deferred (CON-016).

**No objective was declared met on an assertion.** O1 and O2 are recorded not met or partly met, each with the artifact or observation that decides it and the adjustment it forces. O4 is met on the verdict the Software Architecture Document records; that verdict does not pass the LCA milestone. The LCA milestone is not this record's to declare — the milestone review reads this assessment and Gate B is the stakeholder's answer.

```plantuml
@startuml
title Portal — Elaboration E-2 as executed: the critical chain, the variances, and where each adjustment lands

start

:Process Engineer — Development Case · Contribution Guide
Environment — Medium
the Development Case re-recorded for this iteration, business-process-led false,
real-time-system false, all six OPTIONAL triggers not fired;

:Requirements — Use-Case Specification, thresholds, storyboard
System Analyst, Requirements Specifier, User Interface Designer — High
the requirements baseline stands, no scope added, none dropped;

:Analysis and Design — the baseline refined
Software Architect, Designer, Database Designer, User Interface Designer — Critical
the avoid stage of R013 LANDED — CLS-025 AuditRecord, the AuditEntry command and INT-008
carry SubjectNewsItemId, SubjectAdUserId and SubjectCalendarDate per ck_audit_subject;

:Implementation — the five Code Reviewer Majors reworked
Implementer — Medium
Implementation Model F1 through F5 are no longer open in the findings ledger,
and the Code Reviewer iteration 2 record is Implementation Model F6, a Minor;

:Implementation — the merge of the three mechanism branches
Integrator — Medium
Issue #15 — the three approved vehicles held on src/Portal.Web/Program.cs,
the three branches rewriting one composition root;

if (did the three branches merge onto one line?) then (no)
  :VARIANCE J — R014 materialised, the architecture is not on the head;
  note right
    Adjustment: the CCB approved Issue #15 with the Implementer as executor —
    rebase the three head branches onto iteration/E2 over one composition root.
    R014 re-scored High, P4 x I4 = 16, strategy avoid, that stage named.
    The Architecture Build, the avoid stage of R011, did not execute.
  end note
else (yes)
  :the merged head builds at the then-head;
endif

:Architecture Baseline Gate
Software Architect — the verdict recorded in the Software Architecture Document:
accepted, architectural conformance on PR #16, the E-2 close vehicle;
no departure raised as a Change Request;

:Test — Architecture Test Execution
Test Manager, Test Designer, Tester, Test Analyst — Medium
the store half of the suite executed; the wire, script and export paths carry
no Executed verdict — Issues #17, #18, #19 and #20 raised,
Issue #4 closed complete, Issues #5, #6, #7 and #8 left open by the CCB;

:Change Control — the CCB dispositions
Change Control Manager — Medium
Issues 15, 17, 18, 19 and 20 approved with an executor named,
Issue 4 closed, Issues 5 through 8 left open with a reason recorded;

:Project Manager — Iteration Assessment and Risk List re-read
R013 retired on the Design Model section, R014 re-scored High,
R011, R001, R006, R008, R010 and R012 re-read, no further risk retired;

:LCA milestone review — follows this assessment;
:Stakeholder LCA confirmation gate — asked once, by the Management Reviewer;

stop

legend right
  No declared scope was cut or deferred, and no agent role was added.
  Tokens and elapsed time are agent work, the gate is days of queue time —
  reported apart, never summed. No token cap exists, CON-016.
  No Elaboration phase actual exists — the phase has not closed.
  Business Modeling is inactive and the Capsule Designer does not work here.
endlegend
@enduml
```

### Elaboration iteration 3 — the four phase objectives

Judged against the exit criteria the Iteration Plan carried for this iteration (EC-30, EC-31, EC-36, EC-40, EC-41, EC-42, EC-48..EC-53) and the Test Evaluation Summary. A criterion is judged on its own evidence — the artifact section or observation named beside it. Where the criterion turns on a per-case verdict or the executed evidence state, this record cites its owner — the Test Case artifact's Test Scope and Architecture Test Execution Findings and the Test Evaluation Summary's Test Summary section — and restates no count of its own. The findings the ledger carries at this assessment are listed in Rework Required below; their closure is the recording lens's act in the milestone review that follows this record.

| Phase objective | Outcome | Basis |
|---|---|---|
| Establish Architecture Baseline | **Not met — variance M** | The three approved mechanism vehicles are composed over one composition root on the candidate ref `feature/E3-R014-composition-root` (PR #24, CI run 50650173709 green on its head) and the Code Reviewer's review is CHANGES REQUESTED on Implementation Model#F7 — the clocking POST mapped inline in `Program.cs`. The merge did not happen: Issue #26 records that `iteration/E3` carries no commit, and the head of `main` therefore carries no architectural mechanism. No Architecture Baseline Gate verdict on a merged build exists — the E-2 verdict on `PR #16` stands as its own record (EC-36 not met, EC-41 not met, EC-30 not met) |
| Address High-Risk Elements | **Partly met** | No risk was retired this iteration: R001, R006, R007, R008, R010, R011, R012 and R014 are re-read on what E-3 proved (Risk List). The E-3 execution ran against the composed candidate ref and the store cases against the head — the per-case verdicts are the Test Case artifact's record — while the wire, script and export paths still carry Blocked verdicts, and Issues #5, #6, #7, #17, #18, #19, #26, #27 and #28 stand open (EC-31 partly met, EC-42 not met, EC-40 not met) |
| Refine Requirements | **Met** | The requirements baseline stands with no scope added and none dropped: UC-001..UC-011 trace 1:1 to FR-001..FR-011, no change request names a scope change, and the System Analyst's Formal Trace Registration landed — the fifteen audit-class Realizes edges read in the trace graph with no SUSPECT marker (EC-48 met) |
| Develop Detailed Plan | **Met — variance N on the spend** | The plan carries E-3 as the current plan and Construction C-1 as the next, the Construction schedule baselined, no work item sized in a unit this system does not measure, the closed Inception actual as its only forecast base in both currencies reported apart, no declared scope cut and no agent role added (EC-50 met, EC-44 met) |

**The iteration's own objectives, against the exit criteria it carried.**

| # | Objective | Outcome | Evidence |
|---|---|---|---|
| O1 | The three approved mechanism vehicles are composed over one composition root and merged onto the head — R014's avoid stage | **Not met — variance M** | The composition exists on PR #24 (CI run 50650173709 green on its head) and the merge did not happen: Issue #26, approved `priority:critical` with the Implementer as executor, holds PR #24 CHANGES REQUESTED on Implementation Model#F7 and records that `iteration/E3` carries no commit — EC-41 not met |
| O2 | The executable architecture is on the head of `main` and the Architecture Build establishes a successful run there — R011's avoid stage | **Not met — variance M** | The head of `main` carries no architectural mechanism, because the composition is held by Issue #26; the build there is not a build of the mechanisms and R011's avoid stage did not execute — EC-30 not met |
| O3 | The three architecturally significant paths carry their first executed results against the CON-017 stand-ins | **Partly met** | The Test Case artifact records the Elaboration iteration 3 Architecture Test Execution — read at CI run 50650173709 on the composed candidate ref at e94517a2 and, for the store cases, at run 50634013952 on the head of `main` at 4734ab45. Its verdicts are its own record: the per-case verdict, the assertion that decides it and the change request behind every Partial and Blocked case stay there. The wire, script and export paths still carry Blocked verdicts, Issue #28 names twelve designed boundaries with no executed assertion at the composed candidate ref, and Issue #27 carries the one failing case — EC-31 partly met, EC-42 not met |
| O4 | The five approved change requests held by Issue #15 are closed on the evidence their Verification rows name | **Not met** | Change Request § Decisions and Status and its closure table: #4 was closed `cr:complete` in the previous iteration; #5, #6, #7 and #8 are left open on their verification criterion, #17, #19 and #20 left open, and #26, #27 and #28 approved this turn with an executor named and left open — EC-40 not met |
| O5 | The Architecture Baseline Gate records its verdict on the architecture build of the merged head | **Not met** | No merged architecture build exists for the gate to accept, and no verdict on one is recorded; the E-2 verdict on `PR #16` stands as its own record. A departure is not raised either — there is no build to depart from — EC-36 not met |
| O6 | The risk register is re-read against what the iteration proved, and the milestone is put to the stakeholder | **Met on the re-read** | Risk List re-read at this assessment: no risk retired, R001, R006, R007, R008, R010, R011, R012 and R014 re-read on the evidence the iteration produced (EC-51 met). The LCA milestone review and Gate B follow this record — EC-53 |

**Four of six objectives missed or partly met, and they are one gap.** O1, O2, O4 and O5 all turn on the same fact: the composed candidate ref did not merge, so no architectural mechanism sits on the head of `main`, the Architecture Build has nothing to establish there, and no change request can close on a merged PR. That is variance M, recorded below with its root cause and its adjustment. The scope was not touched, no design change was ordered, and the execution this iteration did produce is real — it ran on the composed candidate ref, not on the head.

**Variance M — the composition exists and the merge did not happen.** Root cause: the Implementer's rebase produced the composed candidate ref PR #24 over one composition root and the Code Reviewer's review is CHANGES REQUESTED on Implementation Model#F7 (the `/api/clocking/press` mapping written inline in `Program.cs`, the shared-file rewrite `docs/CONTRIBUTING.md` §3 forbids), with Implementation Model#F8 and #F9 recorded as Minors on the same head and Implementation Model#F6 persisting on the UC-009 vehicle. Issue #26 was raised and approved `priority:critical` with the Implementer as executor and records that `iteration/E3` carries no commit. Adjustment: the Implementer corrects F7 on PR #24 (the mapping moved to a `ClockingModule` extension called as one line beside the other module calls; the `using` directives dropped), the Code Reviewer re-reviews, PR #24 merges into `iteration/E3`, the post-merge CI run is verified, and the iteration-close pull request `iteration/E3` → `main` is opened — then the Integrator's Architecture Build establishes a successful run at the then-head (R011's avoid stage) and the Architecture Baseline Gate renders its verdict on that build. **No declared scope is cut and no agent role is added:** the remedy is another iteration of the phase carrying EC-30, EC-31, EC-40, EC-41 and EC-42 with their wording intact.

**Variance N — the iteration measured above the base it was planned against.** Root cause: the iteration re-read a live artifact surface of 1,116,417 characters across 13 artifacts and closed none of the exit criteria that require the merge, because the merge was refused on a Major finding. The measured spend of this iteration is recorded here as this assessment's own observation — a per-iteration reading, not a phase actual: **no Elaboration phase actual exists, because the phase has not closed**, so it is quoted nowhere as a forecast base (this record, Reconciliation of the recorded spend and invocation figures; Iteration Plan#F2). Adjustment: R007 stays High, and the adjustment it forces is convergence on the one blocker — F7 corrected and PR #24 merged onto `iteration/E3`, then the merge onto the head and the Architecture Build. No token cap is set and no declared scope is cut or deferred (CON-016).

**No objective was declared met on an assertion.** O1, O2, O4 and O5 are recorded not met, O3 partly met, each with the artifact or observation that decides it and the adjustment it forces. The LCA milestone is not this record's to declare — the milestone review reads this assessment and Gate B is the stakeholder's answer.

```plantuml
@startuml
title Portal — Elaboration E-3 as executed: the critical chain, the variances, and where each adjustment lands

start

:Process Engineer — Development Case · Contribution Guide
Environment — Medium
the Development Case re-recorded for E-3, docs/CONTRIBUTING.md conventions held;

:Requirements — Use-Case Specification
System Analyst — High
the amended audit classes are registered against the 15 Realizes edges —
the trace read of CLS-025, INT-008 and ACL-014 returns them with no SUSPECT marker;

:Analysis and Design — the baseline held
Software Architect, Designer, Database Designer, User Interface Designer — Critical
no design change is ordered: the baseline E-2 refined stands;

:Implementation — the Issue #15 rebase as the composed candidate ref PR #24
Implementer — Medium
feature/E3-R014-composition-root composes the identity, directory, clocking and export
modules over one composition root, CI run 50650173709 green on the head,
Implementation Model F6 corrected in the rebase;

:Code Review — PR #24
Code Reviewer — Medium
CHANGES REQUESTED — Implementation Model F7, Major, design-divergence:
Program.cs maps the clocking POST inline, F8 and F9 Minor, F6 persists;

:Change Control — Issue #26 raised and approved
Change Control Manager — critical, executor Implementer;

if (did the composed candidate ref merge onto the head?) then (no)
  :VARIANCE M — the merge did not happen;
  note right
    Issue #26 holds PR #24 CHANGES_REQUESTED on Implementation Model F7,
    iteration/E3 carries no commit.
    Adjustment: F7 corrected on PR #24, re-reviewed and merged into iteration/E3,
    then the iteration-close pull request opened.
    R014's avoid stage and R011's avoid stage did not execute.
  end note
else (yes)
  :the merged head builds at the then-head;
endif

:Architecture Baseline Gate
Software Architect — no verdict on a merged architecture build, because the build does not exist,
the E-2 verdict on PR #16 stands as its own record;

:Test — Architecture Test Execution on the composed candidate ref
Test Manager, Test Designer, Tester, Test Analyst — Medium
the Test Case artifact records the Elaboration iteration 3 verdicts — read at CI run
50650173709 on the composed candidate ref at e94517a2 and, for the store cases, at
run 50634013952 on the head of main at 4734ab45, TC-056 fails on Issue #27,
Issue #28 raised for twelve unasserted boundaries;

:Project Manager — Iteration Assessment and Risk List re-read
no risk retired this iteration, R001, R006, R007, R008, R010, R011, R012 and R014
re-read on what E-3 proved, R007 stays High;

:LCA milestone review — follows this assessment;
:Stakeholder LCA confirmation gate — asked once, by the Management Reviewer, after a satisfactory review;

stop

legend right
  No declared scope was cut or deferred, and no agent role was added.
  Tokens and elapsed time are agent work, the gate is days of queue time —
  reported apart, never summed. No token cap exists (CON-016).
  No Elaboration phase actual exists — the phase has not closed.
  Business Modeling is inactive (business-process-led = false);
  Capsule Designer — real-time-system = false.
endlegend
@enduml
```

### Elaboration iteration 4 — the four phase objectives

Judged against the exit criteria the Iteration Plan carried for this iteration (EC-30, EC-31, EC-36, EC-40, EC-41, EC-42, EC-54..EC-61) and the Test Evaluation Summary. A criterion is judged on its own evidence — the artifact section or observation named beside it. Where the criterion turns on a per-case verdict, this record cites its owner — the Test Case artifact's Test Scope and Architecture Test Execution Findings, and the Test Evaluation Summary's Test Summary section — and restates no count of its own. The findings the ledger carries at this assessment are listed in Rework Required below; their closure is the recording lens's act in the milestone review that follows this record.

This iteration is the convergence iteration the E-3 close ordered, and it moved the blocker: **Implementation Model#F7 is corrected on PR #24, the Code Reviewer's terminal decision is APPROVED, and PR #24 is merged into `iteration/E3` over one composition root — Issue #26 is closed `cr:complete`, CI run 50773104620 green on the merged branch at a67c82ca.** It did not land the merge on the head of `main`: the iteration-close pull request PR #33 (`iteration/E3` → `main`) is open at this close and no baseline is tagged. EC-30, EC-31, EC-40 and EC-42 read on the head, and on the head the architecture still does not sit.

| Phase objective | Outcome | Basis |
|---|---|---|
| Establish Architecture Baseline | **Partly met — variance O** | The baseline is composed and merged onto the iteration branch: PR #24 merged into `iteration/E3` over one composition root, CI run 50773104620 green on the merged branch, and **EC-41 met** — R014 re-read after the merge, the regression set re-run with no case that had passed before regressing (EC-41, EC-54). **EC-36 met** — the Architecture Baseline Gate verdict is recorded in the Software Architecture Document, accepted architectural conformance on `PR #33`, the E-4 close vehicle. The unmet half is EC-30: PR #33 (`iteration/E3` → `main`) is open, so no run at the then-head of `main` carries the composed architecture and R011's avoid stage did not execute — EC-30 partly met |
| Address High-Risk Elements | **Partly met** | No risk was retired this iteration: R001, R006, R007, R008, R010, R011, R012 and R014 are re-read on what E-4 proved (Risk List). R014 is re-scored Moderate (P2 × I4 = 8): the composition merged onto the iteration branch and the merge to the head is the stage left. An Architecture Test Execution ran at the merged iteration branch and its verdicts are the Test Case artifact's record; the Test Evaluation Summary's Test Summary section is the subject of the open finding Test Evaluation Summary#F9 and has not been restated over this execution — EC-31 partly met, EC-42 partly met |
| Refine Requirements | **Met** | The requirements baseline stands with no scope added and none dropped: UC-001..UC-011 trace 1:1 to FR-001..FR-011, no change request names a scope change, and the audit-class trace registration E-3 ordered still reads clean in the trace graph |
| Develop Detailed Plan | **Met — variance P on the spend** | The plan carries E-4 as the current plan and Construction C-1 as the next, the Construction schedule baselined, no work item sized in a unit this system does not measure, the two closed-phase actuals as its only forecast base in both currencies reported apart, no declared scope cut and no agent role added (EC-57 met) |

**The iteration's own objectives, against the exit criteria it carried.**

| # | Objective | Outcome | Evidence |
|---|---|---|---|
| O1 | The composition merges onto `iteration/E3` and the merge reaches the head — R014's avoid stage | **Partly met — variance O** | Implementation Model#F7 corrected on PR #24 (the `/api/clocking/press` mapping moved to a `ClockingModule` extension called as one line beside the other module calls, the parse, authorise and translate logic staying in `ClockingPressHandler`, the using directives dropped); the Code Reviewer's terminal decision APPROVED; PR #24 merged into `iteration/E3` over one composition root; Issue #26 closed `cr:complete`; CI run 50773104620 green on the merged branch at a67c82ca — EC-41 met, EC-54 met. The iteration-close pull request PR #33 (`iteration/E3` → `main`) is open: the merge did not reach the head and no baseline is tagged |
| O2 | The executable architecture is on the head of `main` and the Architecture Build establishes a successful run there — R011's avoid stage | **Not met — variance O** | The composed architecture is on the merged iteration branch and PR #33 is open, so no run at the then-head of `main` carries it; the build observation that decides this is the Risk List's R011 row, the observation's owner, cited here and not restated. R011's avoid stage did not execute — EC-30 partly met. The Architecture Baseline Gate verdict is recorded on the E-4 close vehicle and EC-36 is met on it; the unmet half is the run at the then-head of `main` |
| O3 | The three architecturally significant paths carry their first executed results **on the head** against the CON-017 stand-ins | **Partly met** | An Architecture Test Execution ran this iteration and the Test Case artifact records its verdicts, read at CI run 50773104620 on `iteration/E3` at a67c82ca — the per-case verdict, the assertion that decides it and the change request behind every Partial and Blocked case stay there. Issue #27 is closed on its verification row and its failing case moved to Pass; Issue #34 carries the one remaining Fail; Issue #35 was raised for three AC-005 client boundaries the script harness still does not drive, and Issue #28 remains open — EC-31 partly met, EC-42 partly met |
| O4 | The change requests held by the merge are closed on the evidence their Verification rows name | **Partly met** | Change Request § Decisions and Status and its closure table: **#26 and #27 closed `cr:complete`**; **#35, #34 and #28 approved with an executor named**; **#5 and #7 left open on their open linked pull requests** — the evidence clause is satisfied at CI run 50773104620 and the closure guard refuses a closure while a linked pull request is open; #6, #8, #15, #17, #18, #19 and #20 stand open on their own criteria — EC-40 partly met, EC-59 met |
| O5 | The Architecture Baseline Gate records its verdict on the architecture build of the merged head | **Met** | EC-36: the Software Architecture Document — the artifact that declares the Architecture Baseline Gate's verdict — records it **accepted, architectural conformance on `PR #33`, the E-4 close vehicle** (head a67c82ca on `iteration/E3`, CI run 50772864445), by the E-2 precedent this assessment established on `PR #16`; no departure was raised as a Change Request, and the Code Reviewer's findings on the same pass are recorded (PR #24 re-reviewed APPROVED, Implementation Model#F10 a new Minor). The verdict is on the pull request's own run: the run at the then-head of `main` after the iteration-close merge is EC-30's and stands outstanding |
| O6 | Every finding the E-3 milestone review left open on the baseline is corrected | **Partly met** | Implementation Model#F6, #F8 and #F9 read resolved in the Code Reviewer's lens reconciliation — F6 by vehicle decision on PR #24, F8 by the response-class branch, F9 by the Node script harness. Software Architecture Document#F6, Design Model#F3, Design Model#F4, Design Model#F5 and Test Evaluation Summary#F9 (occurrence 2) stand open in the findings ledger at this assessment, each against its owner — EC-55 partly met |
| O7 | The risk register is re-read against what the iteration proved, and the milestone is put to the stakeholder | **Met on the re-read** | Risk List re-read at this assessment: no risk retired; R014 re-scored Moderate on the composition merge; R001, R006, R007, R008, R010, R011, R012 re-read on the evidence the iteration produced (EC-58 met). The LCA milestone review and Gate B follow this record — EC-61 |

**Four of seven objectives are partly met and one is not met, and the gap is one merge.** O1, O2, O3 and O4 all turn on the same fact: the composition is merged onto the iteration branch and the iteration-close pull request PR #33 (`iteration/E3` → `main`) is open, so no architectural mechanism sits on the head of `main`, no Architecture Build has anything yet to establish there, and no change request can close on a merged pull request to `main`. O6 is the owners' second gap: five of the eight findings the E-3 review left open are still open in the ledger. O5 is met on the verdict the Software Architecture Document records for the E-4 close vehicle. The scope was not touched and no role was added.

**Variance O — the composition merged onto the iteration branch and the merge to the head is open.** Root cause: the E-3 review's blocker was Implementation Model#F7, and that is corrected — PR #24 was reworked, re-reviewed to APPROVED and merged into `iteration/E3`, closing Issue #26 on its verification row. What did not happen inside the iteration is the iteration-close pull request's own merge: PR #33 (`iteration/E3` → `main`) is open, so the head of `main` carries no architectural mechanism and no baseline is tagged. Adjustment: PR #33 is merged, its baseline tagged, and the Integrator's Architecture Build establishes a successful run of `.github/workflows/ci.yml` at the then-head of `main` (R011's avoid stage, work item 13); the Architecture Baseline Gate renders its verdict on that build (work item 14); and Issues #5, #6, #7, #17, #18, #19, #20, #28, #34 and #35 close when their vehicles reach `main`. R014 is re-scored from High (16) to Moderate (P2 × I4 = 8) on the merged composition, its avoid stage stated as PR #33 merged and the Architecture Build behind it. **No declared scope is cut and no agent role is added:** the remedy is another iteration of the phase carrying EC-30, EC-31, EC-40 and EC-42 with their wording intact.

**Variance P — the iteration measured above the base it was planned against.** Root cause: the iteration re-read a live artifact surface of 1,265,261 characters across 13 artifacts and closed none of the exit criteria that require the head to carry the architecture, because the iteration-close pull request did not merge. The measured spend of this iteration is recorded here as this assessment's own observation — a per-iteration reading, not a phase actual: **no Elaboration phase actual exists beyond the three closed iterations the system records**, so it is quoted nowhere as a forecast base (this record, Reconciliation of the recorded spend and invocation figures; Iteration Plan#F2). Adjustment: R007 stays High, and the adjustment it forces is convergence on the one merge — PR #33 merged so the head carries the architecture, and the Architecture Build behind it. No token cap is set and no declared scope is cut or deferred (CON-016).

**No objective was declared met on an assertion.** O1, O3, O4 and O6 are recorded partly met, O2 not met, each with the artifact or observation that decides it and the adjustment it forces. O5 is met on the verdict the Software Architecture Document records for the E-4 close vehicle. The LCA milestone is not this record's to declare — the milestone review reads this assessment and Gate B is the stakeholder's answer.

### Construction iteration 1 — the four phase objectives

Judged against the exit criteria this iteration's plan carried (EC-62..EC-72) and the Test Evaluation Summary. A criterion is judged on its own evidence — the artifact section or observation named beside it. Where a criterion turns on a per-case verdict or on the executed evidence state, this record cites its owner — the Test Case artifact and the Test Evaluation Summary's Test Summary section — and restates no count of its own. The findings the ledger carries open at this assessment are listed in Rework Required; their closure is the recording lens's act in the milestone review that follows this record.

| Phase objective | Outcome | Basis |
|---|---|---|
| Complete Component Development | **Partly met — variance Q** | UC-001, UC-007 and UC-009 are implemented, integrated and tested at CI run 50816295162 on `iteration/C1` at e546217c: the clocking press with its current-month history, the directory search with the category filter, the HR monthly CSV export to the eight-column contract. The head of `main`, read live, carries the E-4 composition only — run 50782130326 at 9dd742cb, success. The iteration-close pull request PR #39 is open and the Iteration Baseline Review returned **changes requested on build structure** on it — EC-62, EC-63 and EC-64 |
| Perform Testing | **Partly met — variance Q** | A test execution ran and its per-case verdicts are the Test Case artifact's record; the mission verdict is the Test Evaluation Summary's — MISSION NOT YET MET. The three named paths carry executed verdicts at the iteration ref and none on the head — EC-65. Every change request the iteration raised or carried is dispositioned by the Change Control Manager, Issues #40 and #41 included — EC-66 |
| Prepare Documentation | **Met** | User Documentation covers the C-1 screens for the two declared actors (NFR-009) — the clocking page with current-month history, the directory search, the HR monthly export; no screen the declared exclusions forbid. The requirements baseline stands: UC-001..UC-011 trace 1:1 to FR-001..FR-011 |
| Ready for Deployment | **Not met — variance Q** | EC-62 and EC-63: the one remediation the Iteration Baseline Review named on PR #39 is not executed, PR #39 is not merged onto `main` and no baseline is tagged; the build observation at the head is the Risk List's R011 row's |

**The iteration's own objectives, against the exit criteria it carried.**

| # | Objective | Outcome | Evidence |
|---|---|---|---|
| O1 | The blocker the Iteration Baseline Review named on the iteration-close pull request is corrected — R015's avoid stage | **Not met — variance Q** | The Iteration Baseline Review's verdict on `PR #39` is recorded in the Software Architecture Document's Architecture Baseline Gate — **changes requested on build structure**: the pull request adds `github/workflows/ci.yml`, a second copy of the declared `.github/workflows/ci.yml` at a path GitHub Actions does not read, already diverged from it. One remediation named: delete the duplicate workflow and its directory. The remediation is not executed — EC-62 not met |
| O2 | UC-001, UC-007 and UC-009 are implemented, integrated and tested end to end on the head of `main` | **Not met — variance Q** | `PR #39` (`iteration/C1` → `main`) is open, so no baseline is tagged and no run at the then-head of `main` carries the increment. The build observation at the head of `main` is the Risk List's R011 row — the observation's owner. `iteration/C1` read live is run 50816295162 at e546217c, success — EC-63, EC-64 |
| O3 | The three architecturally significant paths carry executed results on the head against the CON-017 stand-ins | **Partly met — variance Q** | The execution read at CI run 50816295162 on `iteration/C1` produced executed verdicts for the AC-005 retry and duplicate-rejection path, the empty AD attribute over the wire and the CSV export contract — the per-case verdicts are the Test Case artifact's record, which owns them, and the mission verdict is the Test Evaluation Summary's — MISSION NOT YET MET. No verdict is read on the head, and cases remain Partial behind Issues #6, #15, #17, #18, #19, #28, #35, #40 and #41 — EC-65 partly met |
| O4 | Every change request the iteration carries is dispositioned by the Change Control Manager | **Met** | Change Request § Decisions and Status and its closure table: #40 and #41 approved on their CCB decisions; #35, #34, #28, #15, #18, #17, #19 and #20 approved with an executor named; #34, #26, #27 and #4 closed `cr:complete` on the verification rows their Issues name; #5 and #7 left open on their open linked pull requests with the evidence clause satisfied; #6, #8, #15, #17, #18, #19 and #20 left open on their own criteria. None deferred, none rejected — EC-66 met |
| O5 | The six suspect directory-area edges are cleared — the trace repository's suspect set for this milestone named in full | **Met on the criterion's own six edges; seven further links stand awaiting a steward's review** | The trace tree read at this assessment returns ACL-016, CLS-026 and INT-009 against UC-007 and UC-009 with no SUSPECT marker (EC-67, met on its six-edge test). Seven links are awaiting a steward's review at this milestone and are named in full: `SEQ-001 → UC-001`, `R014 → UC-001`, `R014 → UC-007`, `TC-057 → UC-009` and `TC-057 → UC-010` (System Analyst); `TC-057 → CLS-007` (Designer); `R014 → COMP-001` (Software Architect). Use-Case Model#F7, Design Model#F7, Software Architecture Document#F7 and Test Case#F3 carry them; Rework Required lists each with its steward |
| O6 | Every finding the ledger carries open on the baseline is corrected in its artifact | **Partly met** | Design Model#F3, #F4, #F5 and Software Architecture Document#F6 no longer appear among the findings the ledger carries open — corrected; Vision#F2 corrected in the Vision (Document Control reads Construction iteration 1; the interface bullet reads no LDAP group-membership read, NFR-005); Test Evaluation Summary#F10 corrected — the Defects and Incidents table now reads the live tracker; Implementation Model#F10 delivered on PR #36, which the Change Request ledger records closed, and its record stands open in the ledger pending the Code Reviewer lens's reconcile pass. **Not landed**: the two open architecture items — the Software Architecture Document's Architecture standing carries the INT-005 refusal contract and API-001's 401 answer as the Designer's refinement — EC-68 partly met |
| O7 | The risk register is re-read against what C-1 proved and the milestone is put to the stakeholder | **Met on the re-read; the gate follows this record** | Risk List re-read at this assessment: R008 re-scored on the test result the Test Evaluation Summary's Test Summary section records; R015 re-scored upward on its materialisation at the gate; R016 raised; R011, R013 and R014 stay retired; the register names the iteration's measured spend as its R007 re-scoring basis — EC-69, EC-70 met. EC-71 is this record; EC-72 follows it |

**Five of the seven objectives missed or partly met, and the gap is one open pull request.** O1, O2, O3 and O6 turn on the same fact: the iteration-close pull request PR #39 is open because the Iteration Baseline Review returned changes requested on build structure — a duplicate workflow file — and the two open architecture items are the Designer's outstanding refinement. O4 is met; O5 is met on its own six-edge test and carries seven further links awaiting their stewards' review.

**Variance Q — the iteration-close pull request is open on one build-structure remediation.** Root cause: the pull request adds `github/workflows/ci.yml`, a second copy of the declared `.github/workflows/ci.yml` at a path GitHub Actions does not read and already diverged from it. The Iteration Baseline Review returned **changes requested on build structure** on `PR #39`, naming one remediation: delete the duplicate workflow file and its directory. The pull request is not merged, so the head of `main` carries the E-4 composition and no executed result is read there. Adjustment: the duplicate is deleted, the Iteration Baseline Review re-verdicts the pull request on build structure (EC-62), `PR #39` is merged onto `main` and its baseline tagged, the declared build `.github/workflows/ci.yml` is run at the then-head (EC-63, R015's avoid stage), and the executed results are re-read there (EC-65). **No declared scope is cut and no agent role is added:** the remedy is another iteration of the phase carrying EC-62, EC-63, EC-64, EC-65 and EC-68 with their wording intact.

**Variance R — the iteration measured above the base its plan was written against.** Root cause: the iteration re-read a live artifact surface of 14 artifacts and 1,470,541 characters and closed none of the exit criteria that require the head to carry the increment. Its measured spend is recorded here as this assessment's own observation — a per-iteration reading, not a phase actual: **the closed-phase actuals the system records are Inception (21,539,828 tokens, 1.2 h agent time, 60 min queue, 3 iterations) and Elaboration (95,516,963 tokens, 3.2 h agent time, 60 min queue, 4 iterations)**, and this iteration's reading is 71,406,311 tokens of agent work and 1:41:28 of agent elapsed time against 0:00:00 of stakeholder queue time — the two clocks apart and never summed. It is quoted nowhere as a forecast base (this record, Adherence to Plan; Risk List R007 row). Adjustment: R007 stays High, and what it forces is convergence on the one merge — the duplicate deleted, PR #39 merged, the build and the re-read behind it. No token cap is set (CON-016) and no declared scope is cut or deferred.

**No objective was declared met on an assertion.** O1 and O2 are recorded not met, O3 and O6 partly met, each with the artifact or observation that decides it and the adjustment it forces. The IOC milestone is not this record's to declare — the milestone review reads this assessment and Gate C is the stakeholder's answer.

```plantuml
@startuml
title Portal — Construction iteration C-1 as executed: the critical chain, the variances, and where each adjustment lands

start

:Process Engineer — Development Case and Contribution Guide
Environment — Low
the Development Case re-recorded for Construction iteration 1,
the six OPTIONAL triggers re-read through the oracle;

:Requirements — Use-Case Refinement and Requirements Update
System Analyst, Requirements Specifier — Medium
the requirements baseline stands — UC-001 to UC-011 trace 1:1 to FR-001 to FR-011
the six directory-area Realizes edges read clean in the trace graph
Vision F2 cleared in the findings ledger;

:Analysis and Design — Design Model, physical schema, boundary classes, architecture refinement
Designer, Database Designer, User Interface Designer, Software Architect — High
the Design Model inventory admits every class the increment delivers
Design Model F3, F4, F5 and Software Architecture Document F6 cleared in the ledger;

:Implementation — the increment and its correction
Implementer — Critical
the C-1 slice — UC-001, UC-007, UC-009 — composed over one composition root on iteration/C1
Implementation Model F10 — the SS-01 refusal at the clocking POST, delivered on PR 36;

:Implementation — Code Review and Iteration Build
Code Reviewer, Integrator — Critical
PR 36 closed and PR 39 is the iteration-close pull request at head e546217c,
CI run 50816295162 green on that ref;

:Implementation — Iteration Baseline Review
Software Architect — Critical
verdict on PR 39: changes requested on build structure, one remediation —
the duplicate github/workflows/ci.yml and its directory;

if (did the iteration-close pull request reach the head of main?) then (no)
  :VARIANCE Q — PR 39 is open, the head carries the E-4 composition only;
  note right
    The build observation at the head of main is the Risk List R011 row's.
    Adjustment: the duplicate workflow deleted, the gate re-verdicts the
    pull request, PR 39 merges onto main and its baseline is tagged, the
    declared build runs at the then-head, and the executed results are
    re-read there. No declared scope cut, no agent role added.
  end note
else (yes)
  :the increment is on the head and the executed results are read there;
endif

:Project Management — Construction Iteration Planning
Iteration Plan, Risk List — High
the register re-read at the planning, and again at this close;

:Test — the executed results
Test Designer, Tester, Test Analyst, Test Manager — Critical
the execution is read at CI run 50816295162 on iteration/C1 at e546217c
the per-case verdicts belong to the Test Case artifact
the mission verdict belongs to the Test Evaluation Summary — MISSION NOT YET MET;

:Deployment — User Documentation
Technical Writer — Medium
the C-1 screens in the English UI, for the two declared actors (NFR-009);

:Configuration and Change Management
Configuration Manager — Configuration Status
Change Control Manager — every change request dispositioned, Issues 40 and 41 among them;

:Project Manager — Iteration Assessment
this record, written before the IOC milestone review reads it;

:IOC milestone review — returns Not Accepted on six open Major records;
:Stakeholder IOC confirmation gate — Gate C asked and withheld;

stop

legend right
  Measured actuals the system records: Inception — 3 iterations, 21,539,828 tokens,
  1.2 h agent time, 60 min queue; Elaboration — 4 iterations, 95,516,963 tokens,
  3.2 h agent time, 60 min queue. The two clocks are reported apart and never summed.
  This iteration reading is recorded in Adherence to Plan and in the R007 row
  of the Risk List, and is quoted nowhere as a forecast base.
  No token cap exists (CON-016). Business Modeling is inactive;
  Capsule Designer — real-time-system = false.
endlegend
@enduml
```

### Construction iteration 2 — the four phase objectives

Judged against the exit criteria this iteration's plan carried (EC-62..EC-65, EC-68, EC-73..EC-81) and the Test Evaluation Summary. A criterion is judged on its own evidence — the artifact section or observation named beside it. Where a criterion turns on a per-case verdict or on the executed evidence state, this record cites its owner — the Test Case artifact and the Test Evaluation Summary's Test Summary section — and restates no count of its own. The findings the ledger carries open at this assessment are listed in Rework Required; their closure is the recording lens's act in the milestone review that follows this record.

| Phase objective | Outcome | Basis |
|---|---|---|
| Complete Component Development | **Not met** | The C-1 increment is not on the head of `main`: `PR #39` (`iteration/C1` → `main`) is open, its one remediation the deletion of the duplicate `github/workflows/ci.yml` standing emptied and not deleted (Issue #44). The C-2 increment did not exist: the news family UC-002..UC-006 is on no ref — no news component, no news page, no news suite, no audit writer (Issue #45, approved `priority:critical`, executor Implementer) — EC-64, EC-75 |
| Perform Testing | **Not met** | No executed verdict is read on the head of `main`, and the Test Evaluation Summary records **MISSION NOT MET for Construction iteration 2**. The assertions Issues #17, #19, #28, #35, #40 and #41 name still carry no executed verdict and Issue #18's silent return stands — EC-65, EC-76. Every change request the iteration raised or carried is dispositioned by the Change Control Manager — EC-77 met |
| Prepare Documentation | **Met** | User Documentation covers the screens the portal delivers for the two declared actors (NFR-009) — the clocking page with current-month history, the directory search, the HR monthly export; no screen the declared exclusions forbid. The requirements baseline stands: UC-001..UC-011 trace 1:1 to FR-001..FR-011 |
| Ready for Deployment | **Not met** | EC-62 and EC-63: the one remediation the Iteration Baseline Review named on `PR #39` is not executed, the pull request is not merged onto `main` and no baseline is tagged. The build observation at the head of `main` is this register's R011 row's — read live this close at run 50854079421 on commit f119910b, success |

**The iteration's own objectives, against the exit criteria it carried.**

| # | Objective | Outcome | Evidence |
|---|---|---|---|
| O1 | The one remediation the Iteration Baseline Review named on the iteration-close pull request is executed and the pull request merged — R015's avoid stage | **Not met — variance T** | The Iteration Baseline Review's verdict on `PR #39` stands at **changes requested on build structure**: the duplicate `github/workflows/ci.yml` is now an **empty file at the dead path — emptied, not deleted**, so a second pipeline definition is still in the tree; the Code Reviewer re-read the pull request and re-emitted REQUEST CHANGES on it. The pull request is not merged and no baseline is tagged — EC-62, EC-63 |
| O2 | UC-001, UC-007 and UC-009 are implemented, integrated and tested end to end **on the head of `main`** | **Not met — variance T** | `PR #39` is open, so the increment stays on `iteration/C1`; the head of `main` carries the E-4 composition only. `iteration/C1` read live this iteration is run 50843845889 at 766a61b2, success — a later head than the run first read, with nothing having regressed on that movement — EC-64 |
| O3 | The three architecturally significant paths carry executed results **on the head** against the CON-017 stand-ins, and the assertions the gap issues name are executed | **Not met — variance T** | No verdict is read on the head of `main`. R016's avoid stage did not execute: Issue #18's silent return stands, and the assertions Issues #17, #19, #28, #35, #40 and #41 name reach no executed verdict — EC-65, EC-76. The per-case verdicts and the evidence state are the Test Case artifact's and the Test Evaluation Summary's record, which own them and are not restated here |
| O4 | The news family — UC-002, UC-003, UC-004, UC-005, UC-006 — is implemented, integrated and tested end to end | **Not met — variance T** | The news family is on no ref: the Test Evaluation Summary's live read records no run and no commit on the C-2 branch, and Issue #45 — approved by the CCB, `priority:critical`, executor Implementer — names the absent COMP-005 News Service, the absent `news_item` and `audit_record` repositories, the absent employee news view and HR news pages, and the absent news suite — EC-75 |
| O5 | The seven trace links awaiting a steward's review are cleared by their stewards | **Met** | The trace tree read at this assessment returns all seven with no SUSPECT marker: `SEQ-001 → UC-001`, `R014 → UC-001`, `R014 → UC-007`, `TC-057 → UC-009` and `TC-057 → UC-010` (System Analyst), `TC-057 → CLS-007` (Designer) and `R014 → COMP-001` (Software Architect) — EC-73. Use-Case Model#F7, Design Model#F7, Software Architecture Document#F7 and Test Case#F3 carry the records; their closure is the Reviewer lens's act |
| O6 | The six stale Elaboration vehicle pull requests are closed without merging, so the open-PR surface reads as the truth | **Not met — variance T** | The Change Request ledger's closure guard read live this iteration returns 13 pull requests: `PR #39` open, `PR #37`, `PR #36`, `PR #33`, `PR #24`, `PR #16` and `PR #11` closed; `PR #13`, `PR #12` and `PR #10` still open on `iteration/E2` and `PR #3`, `PR #2` and `PR #1` still open on `iteration/E1` — EC-74. Issues #5 and #7 stay open on those linked pull requests |
| O7 | The two architecture contract rows the C-1 close left unlanded are landed, and every other open finding is corrected in its artifact | **Met** | The Design Model's Interface Contracts carries the **INT-005 refusal table** and **API-001's answer handling with the 401 SS-01 translation**; Implementation Model#F10 and #F11 are resolved at the Code Reviewer's reconcile pass, verified on the file state at `iteration/C1` (run 50843845889) — EC-68 met. Test Evaluation Summary#F10 stands with the Test Manager for its restatement |
| O8 | The risk register is re-read against what C-2 proves and Gate C is re-asked once after a satisfactory review | **Met on the re-read; the gate follows this record** | Risk List re-read at this close: **no risk is retired** and none upgraded on a guess; R015 stands at High with its avoid stage unexecuted, R016 at Significant likewise, R011 re-read live on the run that describes the head, R008 keeping the half no result has reached — EC-78, EC-79. The IOC milestone review and Gate C follow this record — EC-81 |

**Three of the four phase objectives missed, and five of the eight iteration objectives with them; the gap is two things, not eight.** O1, O2, O3 and O6 turn on the iteration-close pull request `PR #39` not merging: its one remediation — the deletion of the duplicate workflow file — did not execute, so the increment stays off the head, no executed result can be read there, and Issues #5 and #7 stay held by the stale vehicles the closure guard reads. O4 turns on the news family existing on no ref at all. O5, O7 and the register re-read in O8 are met on what the iteration did land: the seven trace links cleared by their stewards, the two Design Model architecture contract rows, and the Code Reviewer's two Implementation Model records resolved.

**Variance T — the duplicate workflow file was emptied, not deleted, and the iteration's own increment was never built.** Root cause, two halves. First: the Iteration Baseline Review on `PR #39` returned changes requested on build structure for a second pipeline copy at a dead path, and the remediation executed as an emptying of the file to zero bytes — the SCM tool surface expresses no deletion — so the second definition is still in the tree and the pull request still cannot merge (R015's avoid stage unexecuted). Second: the iteration's declared increment, the news family UC-002..UC-006, was not started on any branch; Issue #45 names the absent component, repositories, pages and suite. The Test Evaluation Summary's live read states it plainly — the C-2 branch carries no commit. Adjustment: **Issue #44** (approved `priority:critical`, executor Implementer) deletes `github/workflows/ci.yml` and the `github/` directory, the Software Architect re-verdicts the pull request on build structure, the Integrator merges, tags the C-1 baseline and runs the declared build at the then-head; **Issue #45** (approved `priority:critical`, executor Implementer) builds the news family to the declared contract on a branch of its own; the assertions the six issues name are the Tester's next turn. **No declared scope is cut or deferred and no agent role is added:** the remedy is another iteration of the phase carrying EC-62, EC-63, EC-64, EC-65, EC-74, EC-75 and EC-76 with their wording intact.

**Variance U — the iteration measured below the base its plan was written against, and closed none of its exit criteria.** Root cause: the iteration spent its turns on the trace registrations, the contract rows and the reconcile passes, and neither blocker moved. Its measured spend is recorded here as this assessment's own observation — a per-iteration reading, not a phase actual: the closed-phase actuals the system records are **Inception (21,539,828 tokens, 1.2 h agent time, 60 min queue, 3 iterations)** and **Elaboration (95,516,963 tokens, 3.2 h agent time, 60 min queue, 4 iterations)**, and this iteration's reading is **47,589,676 tokens of agent work and 1:22:23.0881654 of agent elapsed time against 0:00:00 of stakeholder queue time** — the two clocks apart and never summed. It is quoted nowhere as a forecast base (this record, Adherence to Plan; Risk List R007 row). Adjustment: R007 stays High, and what it forces is convergence on the two blockers — one file deleted and one increment built — not another parallel track. No token cap is set (CON-016) and no declared scope is cut or deferred.

**No objective was declared met on an assertion.** O1, O2, O3, O4 and O6 are recorded not met, each with the artifact or observation that decides it and the adjustment it forces. The IOC milestone is not this record's to declare — the milestone review reads this assessment and Gate C is the stakeholder's answer.

```plantuml
@startuml
title Portal — Construction C-2 phase objectives against the plan and against the close

skinparam classAttributeIconSize 0

package "Iteration Plan C-2 - the four phase objectives" as PLAN {
  class "Complete Component Development" as PO1 {
    plan : the C-1 increment on the head and the news
    family UC-002 to UC-006 implemented, integrated
  }
  class "Perform Testing" as PO2 {
    plan : executed results on the head; the assertions
    Issues 17, 19, 28, 35, 40 and 41 name executed
  }
  class "Prepare Documentation" as PO3 {
    plan : the user documentation for what is delivered,
    no screen the declared exclusions forbid
  }
  class "Ready for Deployment" as PO4 {
    plan : the iteration-close pull request merged, its
    baseline tagged, the declared build run at the head
  }
}

package "Iteration Assessment C-2 - what the close records" as ASSESS {
  class "A-O1" as AO1 {
    recorded : Not met - Issue 44 holds PR 39 on the dead-path
    file, Issue 45 holds the news family on no ref
  }
  class "A-O2" as AO2 {
    recorded : Not met - no verdict on the head, mission verdict
    MISSION NOT MET, the six assertions unexecuted
  }
  class "A-O3" as AO3 {
    recorded : Met - the documentation stands for the
    screens the portal delivers
  }
  class "A-O4" as AO4 {
    recorded : Not met - PR 39 open, no baseline tagged
  }
}

PO1 --> AO1 : judged against
PO2 --> AO2 : judged against
PO3 --> AO3 : judged against
PO4 --> AO4 : judged against

note bottom of AO1
  Three of the four phase objectives miss, and the two the plan put first are
  among them. The gap is not scope: eleven use cases stand, the requirements
  baseline is untouched and no agent role was added. It is one file to delete
  and one increment to build.
end note
@enduml
```

## Adherence to Plan
Fourteen of the sixteen planned work items had run when this assessment was written; items 15 and 16 — the LCO milestone review and the stakeholder confirmation gate — follow it. Twelve of the fourteen ran as the plan carried them. Two showed variance: one produced more than the plan expected for it (variance B), one exit condition held only at an earlier commit than the head of the branch (variance A).

| Planned work item | Owner | As executed | Variance |
|---|---|---|---|
| 1 Prepare Environment for an Iteration | Process Engineer | Development Case written — classification recorded, all six OPTIONAL triggers evaluated `fired = false`, version policy anchored, tool references named | None |
| 2 Vision & Glossary | System Analyst | Vision written | None |
| 3 Use-Case Model | System Analyst | UC-001..UC-011 traced 1:1 to FR-001..FR-011; UC-001, UC-007, UC-009 specified; eight outlined | None |
| 4 Supplementary Specification | System Analyst | SS-01..SS-11 state the cross-cutting mechanisms; no mechanism is a use case | None |
| 5 Project Initiation — Risk List | Project Manager | R001..R010 scored, strategied, traced; R011 added at iteration close | Variance A, carried in the Risk List |
| 6 Project Initiation — Iteration Plan | Project Manager | Coarse roadmap, current plan and next plan baselined; no work item sized in a unit this system does not measure | None |
| 7 Candidate Architecture | Software Architect | Software Architecture Document — eleven components, ten interfaces, ADR-001..ADR-008 inside the pinned technology baseline | None |
| 8 Build Environment Setup | Integrator | `.github/workflows/ci.yml` declared as the project build; run 50516470407 green at commit 7737fb2f on `main` | Variance A — run 50516869811 at commit d72c5431 on `main` cancelled |
| 9 Test Plan stage | Test Manager | Test Evaluation Summary written — evaluation mission, testability basis, testing risks, no result claimed | Variance B — the plan expected nothing written under this item |
| 10 Deployment Strategy | Deployment Manager | `docs/DEPLOYMENT_STRATEGY.md` | None |
| 11 CM Strategy Setup | Configuration Manager | `docs/BRANCHING_STRATEGY.md` | None |
| 12 Change Request Management | Change Control Manager | No change request exists; the ledger is not opened | None |
| 13 Iteration close — merge and tag | Integrator | Iteration-close handling ran before this assessment | None |
| 14 Iteration close — Iteration Assessment | Project Manager | this artifact | None |
| 15 LCO milestone review | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Ran after this assessment; recorded four findings (2 Major, 2 Minor) and no Critical | Not an open item |
| 16 LCO confirmation gate | stakeholder (STK-001) | Asked once by the Management Reviewer: scope and objectives confirmed, sanction to advance past the LCO withheld | Not an open item — bounded by R004 |

**Two variances, each with its root cause and the adjustment it forces.**

- **Variance A — the build's green state described an earlier commit than the head of `main`.** Root cause: the declared run, 50516470407, succeeded at commit 7737fb2f, while a later run at commit d72c5431 ended cancelled. Adjustment at this assessment: **R011 registered** (P=3, I=3, exposure 9, Significant, strategy `avoid`), its cause assigned to the Integrator's Architecture Build stage in Elaboration. The SCM then observed run 50516901981 on commit `0c1a5bab` at the head of `main`, success; the Risk List carries R011 re-scored on that observation (Moderate), the avoid stage unchanged — the mechanism returns for any later commit. No declared scope is touched by this adjustment.
- **Variance B — the Test Evaluation Summary exists where the plan expected nothing written.** Root cause: the plan's work item 9 assumed the Test discipline's Inception stage would produce no document; the Test Manager judged that the evaluation mission, the evidence source of every declared item and the testing risks had to be fixed before any behaviour exists, and wrote them. The judgment is sound and the artifact does not exceed the process — the Test Evaluation Summary is a CORE artifact whose section set carries the mission. Adjustment: **Elaboration E-1's Test Manager work item states that the summary is evolved from this mission, not re-created**, its mission and testability basis preserved and its Test Summary section recording the first executed results. The one consequence to watch is that the summary now carries a body of Inception content into every later iteration's re-read (R007).

**Spend, in the two currencies, never summed.** No figure was quoted at planning because no phase had closed. The measured actual now exists and is the basis of the Elaboration forecast; no assumed share survives it.

```plantuml
@startsalt
{
  {+ <b>Metric goal - the decision the measurement enables</b> | <b>Metric</b> | <b>Primitive measure, Inception iteration 1</b>
   What forecast base the Elaboration plan has | Token spend of agent work | 8,301,832 tokens
   Whether the iteration's clock was held by agent work or by a human queue | Elapsed time, the two clocks apart | agent 0:27:53; stakeholder queue 0:00:00 - never summed; the queue figure excludes the end-of-iteration approval gate, whose queue time is not measured here
   Whether the live artifact surface grows without a milestone passing (R007) | Artifact count and surface | 8 artifacts, 195,747 characters
   Whether a stage had to be re-invoked inside the iteration | Agent invocations | 13
   Whether a human answered inside the iteration | User interactions | 13
  }
}
@endsalt
```

| Artifact | Characters | Owner discipline |
|---|---|---|
| Software Architecture Document | 49,286 | Analysis & Design |
| Iteration Plan | 35,292 | Project Management |
| Supplementary Specification | 28,789 | Requirements |
| Vision | 19,331 | Requirements |
| Use-Case Model | 17,081 | Requirements |
| Development Case | 16,213 | Environment |
| Test Evaluation Summary | 15,188 | Test |
| Risk List | 14,567 | Project Management |

**What the two clocks say.** Agent time 0:27:53, stakeholder queue time 0:00:00 — reported apart and never added. The queue figure covers the questions answered inside the iteration; the end-of-iteration confirmation gate was asked after this assessment and its queue time is not measured here — it is the queue R004 bounds at a ceiling of 14 days. No token cap exists and none is set (CON-016): the token figure is a measured spend, not a budget, and no declared scope was cut or deferred to fit it. No calendar date is projected from either figure.

### Inception iteration 2 — adherence to the plan

Fourteen of the sixteen planned work items had run when this assessment was written; items 15 and 16 — the LCO milestone review and the stakeholder confirmation gate — follow it. Thirteen of the fourteen ran as the plan carried them. One showed variance: the build state at the head of `main` did not stay green (variance C, recorded above).

| Planned work item | Owner | As executed | Variance |
|---|---|---|---|
| 1 Prepare Environment for an Iteration | Process Engineer | Development Case corrected — the trigger-activation diagram is embedded once under Optional Artifact Triggers and referenced from Disciplines and Intensity; all six triggers re-evaluated `fired = false` | None |
| 2 Vision & Glossary | System Analyst | Vision stands as baselined — no finding, no change | None |
| 3 Use-Case Model | System Analyst | UC-001 activity diagram corrected — the A1 branch is shown and agrees with its flow text; no other use case touched | None |
| 4 Supplementary Specification | System Analyst | SS-03 stands as the audited-event authority the SAD correction cites; no finding, no change requested | None |
| 5 Project Initiation — Risk List | Project Manager | R011 re-scored upward on the cancelled run at the head of `main`; R001–R010 and R012 re-read, none retired | Variance C |
| 6 Project Initiation — Iteration Plan | Project Manager | Roadmap carries I-2 and the gate that ordered it; current plan is I-2's, next plan is E-1's | None |
| 7 Candidate Architecture | Software Architect | SAD corrected for both Major findings — no audit append on the ordinary clocking press path, SS-03 cited as the audited-event authority; NFR-002 registered on COMP-011 and NFR-007 on COMP-012 | None |
| 8 Build Environment Setup | Integrator | The build is declared from run 50516901981 (success, commit 0c1a5bab on `main`); a later run at the head, 50524126436 on commit 33b0ec20, ended cancelled | Variance C |
| 9 Test Plan stage | Test Manager | No test executed; the Test Evaluation Summary stands as baselined and claims no result for behaviour that does not exist | None |
| 10 Deployment Strategy | Deployment Manager | `docs/DEPLOYMENT_STRATEGY.md` stands — no change requested | None |
| 11 CM Strategy Setup | Configuration Manager | `docs/BRANCHING_STRATEGY.md` stands — no change requested | None |
| 12 Change Request Management | Change Control Manager | No change request exists; the ledger is not opened | None |
| 13 Iteration close — merge and tag | Integrator | Iteration-close handling ran before this assessment | None |
| 14 Iteration close — Iteration Assessment | Project Manager | this artifact | None |
| 15 LCO milestone review | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Runs after this assessment; re-inspects the four findings open at this assessment | Follows this record |
| 16 LCO confirmation gate | stakeholder (STK-001) | Asked once by the Management Reviewer after a satisfactory review; days of queue time, bounded by R004 | Follows the review |

**Spend, in the two currencies, never summed.** Agent work is tokens and elapsed time; the stakeholder gate is days of queue time. The two are reported side by side and never added.

```plantuml
@startsalt
{
  {+ <b>Metric goal - the decision the measurement enables</b> | <b>Metric</b> | <b>Primitive measure, Inception iteration 2</b>
   What forecast base the phase close gives Elaboration | Token spend of agent work | 13,030,511 tokens
   Whether the iteration's clock was held by agent work or by a human queue | Elapsed time, the two clocks apart | agent 0:29:42; stakeholder queue 0:00:00 - never summed; the queue figure excludes the end-of-iteration approval gate, whose queue time is not measured here
   Whether the live artifact surface grows without a milestone passing (R007) | Artifact count and surface | 10 artifacts, 284,020 characters
   Whether a stage had to be re-invoked inside the iteration | Agent invocations | 13
   Whether a human answered inside the iteration | User interactions | 13
   Whether an Elaboration build can rest on the head of main (R011) | Build of the project at the head of main | run 50524126436, cancelled, commit 33b0ec20, branch main - the declared build is run 50516901981, success, commit 0c1a5bab
  }
}
@endsalt
```

| Artifact | Characters | Owner discipline |
|---|---|---|
| Software Architecture Document | 55,660 | Analysis & Design |
| Review Record | 49,996 | Review |
| Iteration Plan | 37,656 | Project Management |
| Supplementary Specification | 29,137 | Requirements |
| Iteration Assessment | 25,911 | Project Management |
| Vision | 19,331 | Requirements |
| Risk List | 18,464 | Project Management |
| Use-Case Model | 17,692 | Requirements |
| Test Evaluation Summary | 15,188 | Test |
| Development Case | 14,985 | Environment |

**What the two clocks say.** Agent time 0:29:42 across the iteration; measured stakeholder queue time 0:00:00, reported apart and never added — the figure covers the questions answered inside the iteration, and the end-of-iteration confirmation gate was asked after this assessment, its queue time not measured here. That gate is the queue R004 bounds at a ceiling of 14 days. No token cap exists and none is set (CON-016): the token figure is a measured spend, not a budget, and no declared scope was cut or deferred to fit it. No calendar date is projected from either figure.

**What the surface says.** Ten artifacts and 284,020 characters against the 8 artifacts and 195,747 characters of iteration 1: this iteration added no artifact and no scope — it corrected four artifacts and registered one observation. The rise is the content the corrections and the re-scoring carried, not a growth of the declared boundary (R007 is the risk this measures).

### Inception iteration 3 — adherence to the plan

Fourteen of the sixteen planned work items had run when this assessment was written; items 15 and 16 — the LCO milestone review and the stakeholder confirmation gate — follow it. Thirteen of the fourteen ran as the plan carried them. One showed variance: the head of `main` moved again after the plan was written (variance D, recorded above).

| Planned work item | Owner | As executed | Variance |
|---|---|---|---|
| 1 Prepare Environment for an Iteration | Process Engineer | Development Case preserved as baselined — no finding open on it; all six OPTIONAL triggers re-read through the oracle, `fired = false` | None |
| 2 Vision & Glossary | System Analyst | Vision#F1 corrected — the Product Overview diagram title drops the iteration stamp | None |
| 3 Use-Case Model | System Analyst | Use-Case Model#F2 cleared — the COMP-002 → UC-001 Realizes edge reads OK in the trace tree; Use-Case Model#F3 corrected — the diagram title drops the iteration stamp | None |
| 4 Supplementary Specification | System Analyst | Stands as baselined — no finding, no change | None |
| 5 Project Initiation — Risk List | Project Manager | Risk List#F1 corrected — the scoring scale cites the risk-magnitude scale of the IARI baseline; R011 re-read on the observation the SCM reports now; R012 re-scored High on the withheld sanction; no risk retired | Variance D |
| 6 Project Initiation — Iteration Plan | Project Manager | Roadmap carries I-3 and the gate that ordered it; current plan is I-3's, next plan is E-1's | None |
| 7 Candidate Architecture | Software Architect | Software Architecture Document#F4 corrected — the UC-007 sequence, UC-009 sequence and Data view titles drop the iteration stamp | None |
| 8 Build Environment Setup | Integrator | No new build required; the observation of record has moved — run 50531663753 at commit 47818c55 on `main`, success, against the declared build of record run 50516901981 at 0c1a5bab | Variance D |
| 9 Test Plan stage | Test Manager | Test Evaluation Summary#F1 and #F2 corrected — Document Control and the Test Summary build rows refreshed from the SCM, the twelve components COMP-001..COMP-012 restated from the SAD; no test executed | None |
| 10 Deployment Strategy | Deployment Manager | `docs/DEPLOYMENT_STRATEGY.md` stands — no change requested | None |
| 11 CM Strategy Setup | Configuration Manager | `docs/BRANCHING_STRATEGY.md` stands — no change requested | None |
| 12 Change Request Management | Change Control Manager | No change request exists; the ledger is not opened | None |
| 13 Iteration close — merge and tag | Integrator | Iteration-close handling ran before this assessment | None |
| 14 Iteration close — Iteration Assessment | Project Manager | this artifact | None |
| 15 LCO milestone review | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Runs after this assessment; re-inspects every finding the findings ledger carries open | Follows this record |
| 16 LCO confirmation gate | stakeholder (STK-001) | Asked once by the Management Reviewer after a satisfactory review; days of queue time, bounded by R004 | Follows the review |

**Spend, in the two currencies, never summed.** Agent work is tokens and elapsed time; the stakeholder gate is days of queue time. The two are reported side by side and never added.

```plantuml
@startsalt
{
  {+ <b>Metric goal - the decision the measurement enables</b> | <b>Metric</b> | <b>Primitive measure, Inception iteration 3</b>
   What forecast base the phase close gives Elaboration | Token spend of agent work | 9,982,217 tokens
   Whether the iteration's clock was held by agent work or by a human queue | Elapsed time, the two clocks apart | agent 0:23:23; stakeholder queue 0:00:00 - never summed; the queue figure excludes the end-of-iteration approval gate, whose queue time is not measured here
   Whether the live artifact surface grows without a milestone passing (R007) | Artifact count and surface | 10 artifacts, 331,018 characters
   Whether a stage had to be re-invoked inside the iteration | Agent invocations | 13
   Whether a human answered inside the iteration | User interactions | 12
   Whether an Elaboration build can rest on the head of main (R011) | Build of the project at the head of main | run 50531663753 at commit 47818c55, success, branch main - the declared build of record is run 50516901981 at 0c1a5bab
  }
}
@endsalt
```

| Artifact | Characters | Owner discipline |
|---|---|---|
| Review Record | 65,389 | Review |
| Software Architecture Document | 55,590 | Analysis & Design |
| Iteration Assessment | 48,386 | Project Management |
| Iteration Plan | 40,618 | Project Management |
| Supplementary Specification | 30,177 | Requirements |
| Risk List | 20,023 | Project Management |
| Vision | 19,307 | Requirements |
| Test Evaluation Summary | 18,874 | Test |
| Use-Case Model | 17,669 | Requirements |
| Development Case | 14,985 | Environment |

**What the two clocks say.** Agent time 0:23:23 across the iteration; measured stakeholder queue time 0:00:00, reported apart and never added — the figure covers the questions answered inside the iteration, and the end-of-iteration confirmation gate was asked after this assessment, its queue time not measured here. That gate is the queue R004 bounds at a ceiling of 14 days. No token cap exists and none is set (CON-016): the token figure is a measured spend, not a budget, and no declared scope was cut or deferred to fit it. No calendar date is projected from either figure.

**What the surface says.** Ten artifacts and 331,018 characters against the 10 artifacts and 284,020 characters of iteration 2 and the 8 artifacts and 195,747 characters of iteration 1: this iteration added no artifact and no scope — it corrected six findings, cleared one trace edge and re-read three risks. The rise is re-read surface, not a growth of the declared boundary — the risk R007 measures. Its remedy in the plan is the gate this iteration returns to: a phase that closes stops adding to the live surface.

### Elaboration iteration 1 — adherence to the plan

Twenty-two of the twenty-six planned work items had run when this assessment was written; items 24, 25 and 26 are this record, the LCA milestone review and the stakeholder gate. Of the twenty-two, thirteen ran as the plan carried them and nine showed variance: five exit conditions were not reached (variance E, F, G), one produced on a branch instead of on the head (variance F), one carried its stage into the next iteration (R011's avoid stage), and one measured far above what the iteration planned it against (variance H).

| Planned work item | Owner | As executed | Variance |
|---|---|---|---|
| 1 Development Case · Contribution Guide | Process Engineer | Development Case re-recorded for Elaboration; `docs/CONTRIBUTING.md` carries the design-class inventory and test-area conventions the Architecture Baseline fixes | None |
| 2 Use-Case Specification | System Analyst | The eight outlined use cases detailed — UC-002..UC-006, UC-008, UC-010, UC-011, each with main flow, alternatives and a diagram; UC-001, UC-007, UC-009 unchanged | None |
| 3 Use-Case Detail & NFR Thresholds | Requirements Specifier | NFR-001's two thresholds, NFR-002's window and the SS-07 export contract stated once in the Supplementary Specification; no mechanism restated as a use case | None |
| 4 Use-Case Storyboard | User Interface Designer | The screen-level storyboards and Salt wireframes drawn against `docs/inputs/employee-portal-design.html`; no screen for an excluded capability | None |
| 5 Architecture Baseline | Software Architect | Software Architecture Document re-baselined on UC-001, UC-007, UC-009; the `COMP-001 → NFR-006 Derives` edge registered (Software Architecture Document#F5 closed in the trace graph) | None |
| 6 Analysis Classes · Design Model | Designer | ACL-001..ACL-016 resolved to CLS-012..CLS-027 behind INT-001..INT-011; SEQ-001..SEQ-008 — **R013's avoid stage did not land**: CLS-025 AuditRecord and AuditEntry carry no subject columns | Variance G |
| 7 Capsules, Protocols and Signals | Capsule Designer | No turn — `real-time-system = false` | Not an omission |
| 8 Data Model | Database Designer | TBL-001..TBL-004 with indexes, triggers, privileges and the baseline migration stated inside the Design Model (the Data Model OPTIONAL trigger did not fire); TBL-004 carries the three subject columns under `ck_audit_subject` | None |
| 9 Boundary Classes and Navigation Map | User Interface Designer | CLS-001..CLS-011 per screen and the navigation map binding every state to its class, operation and guard | None |
| 10 Detailed Business Process Analysis | Business Process Analyst | No turn — `business-process-led = false` | Not an omission |
| 11 Executable Architecture | Implementer | PR #1 (R006), PR #2 (R008), PR #3 (R001) carry the three mechanisms — on three feature branches, none merged | Variance F |
| 12 Code Review | Code Reviewer | Five Major findings recorded against the Implementation Model (Implementation Model#F1..#F5); all three PRs under REQUEST CHANGES | Variance F |
| 13 PoC Winner Selection · Architecture Baseline Gate | Software Architect | No gate verdict on an architecture build is recorded: the build under it does not exist on the head | Variance F |
| 14 Architecture Build | Integrator | **R011's avoid stage did not execute** — the head of `main` carries the web scaffold only, the mechanisms are unmerged, so no successful run at the then-head covers the architecture | Variance F |
| 15 Elaboration Planning | Project Manager | Iteration Plan and Risk List evolved: the plan carries E-2 as the next plan; the register re-read, two risks re-scored upward, one raised | Variance H |
| 16 Test Plan | Test Manager | Test Evaluation Summary evolved from the Inception mission — mission, testability basis and testing risks preserved; Test Summary records the observed evidence state | None |
| 17 Test Cases | Test Designer | TC-001..TC-046 designed with the AC-005 retry and duplicate-rejection path as the mandatory case; each carries its `Tests` edge | None |
| 18 Architecture Test Execution | Tester | Executed against the three feature branches: **46 of 46 Blocked**, no Pass, no Fail, no result recorded against any build; five defects raised as Issues #4..#8 | Variance E |
| 19 Test Ideas & Coverage Analysis | Test Analyst | Coverage over the three architecturally significant use cases analysed; 25 ranked gap rows recorded as gaps, not waivers | None |
| 20 Deployment Topology | Deployment Manager | Topology stays a section of the Software Architecture Document — one internal estate, Keycloak internal to the corporate network (CON-014, NFR-007); the OPTIONAL trigger did not fire | None |
| 21 Baseline Identification Scheme | Configuration Manager | `docs/BRANCHING_STRATEGY.md` carries the baseline identification scheme for the architecture baseline | None |
| 22 Change Control | Change Control Manager | Five change requests exist (Issues #4..#8), all approved by the CCB on 2026-12-20 with an executor named each; none closed | None |
| 23 Iteration close — merge and tag | Integrator | The iteration line `iteration/E1` carries the web scaffold only; the three mechanism branches are unmerged | Variance F |
| 24 Iteration close — Iteration Assessment | Project Manager | this artifact | Follows |
| 25 LCA milestone review | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Runs after this assessment; re-inspects every finding the ledger carries open | Follows |
| 26 LCA confirmation gate | stakeholder (STK-001) | Asked once by the Management Reviewer after a satisfactory review; days of queue time, bounded by R004 | Follows |

**Spend, in the two currencies, never summed.** Agent work is tokens and elapsed time; the stakeholder gate is days of queue time. The two are reported side by side and never added.

```plantuml
@startsalt
{
  {+ <b>Metric goal - the decision the measurement enables</b> | <b>Metric</b> | <b>Primitive measure, Elaboration iteration 1</b>
   The re-scoring basis for R007 | Token spend of agent work | 59,110,372 tokens for this iteration - a per-iteration observation, not a phase actual; the closed Inception phase actual of record stays 21,539,828 tokens and it is the only comparison base
   Whether the iteration's clock was held by agent work or by a human queue | Elapsed time, the two clocks apart | agent 1:55:33.6178182; stakeholder queue 0:00:00 - never summed; the queue figure excludes the end-of-iteration approval gate, whose queue time is not measured here
   Whether the live artifact surface grows without a milestone passing (R007) | Artifact count and surface | 13 artifacts, 773,296 characters - against 10 artifacts and 331,018 characters at the Inception close
   Whether a stage had to be re-invoked inside the iteration | Agent invocations | 26 - a per-iteration reading, not the closed Inception phase total of 20 agent runs
   Whether a human answered inside the iteration | User interactions | 23
  }
}
@endsalt
```

| Artifact | Characters | Owner discipline |
|---|---|---|
| Design Model | 140,181 | Analysis & Design |
| Test Case | 93,208 | Test |
| Review Record | 87,002 | Project Management |
| Iteration Assessment | 82,843 | Project Management |
| Software Architecture Document | 80,843 | Analysis & Design |
| Use-Case Model | 79,092 | Requirements |
| Iteration Plan | 48,480 | Project Management |
| Test Evaluation Summary | 36,676 | Test |
| Supplementary Specification | 35,713 | Requirements |
| Development Case | 29,614 | Environment |
| Risk List | 22,758 | Project Management |
| Vision | 19,307 | Requirements |
| Change Request | 17,579 | Configuration & Change Management |

**What the two clocks say.** Agent time 1:55:33.6178182 across the iteration; measured stakeholder queue time 0:00:00, reported apart and never added — the figure covers the questions answered inside the iteration, and the end-of-iteration confirmation gate was asked after this assessment, its queue time not measured here. That gate is the queue R004 bounds at a ceiling of 14 days. No token cap exists and none is set (CON-016): the token figure is a measured spend, not a budget, and no declared scope was cut or deferred to fit it. No calendar date is projected from either figure.

**What the surface says — and what it forces on the forecast.** Thirteen artifacts and 773,296 characters against ten artifacts and 331,018 characters at the Inception close: this iteration added three artifacts (Design Model, Test Case, Change Request), none of them out of declared scope, and more than doubled the live surface the next iteration must re-read. Its token spend — 59,110,372 for one iteration — is the single largest measured reading this project has recorded, and it closed none of the three exit criteria that require execution. That is R007, and it is the one number in this record that changes a decision: R007 is re-scored to High, and the remedy for the phase is convergence on the three unmet exit criteria rather than another parallel track. The figure is a per-iteration observation, not a phase actual: no Elaboration phase actual exists while the phase is open, so it is recorded here and in the Risk List's R007 row and is quoted nowhere as a forecast base (this record, Reconciliation of the recorded spend and invocation figures).

### Reconciliation of the recorded spend and invocation figures

Two sets of figures exist for the Inception phase and this record names which is which, so no consumer compares one against the other (Iteration Assessment#F1).

| Figure | What it is | Status |
|---|---|---|
| 21,539,828 tokens of agent work; 1.2 h of agent elapsed time; 60 min of stakeholder queue time; 20 agent runs; 10 artifacts; 3 iterations | The closed-phase actual the system keeps — the measured actual of record for the closed Inception phase | **Authoritative.** The only comparison base and the only forecast base. Every forecast in the Iteration Plan stands on this figure, and on nothing else |
| The per-iteration rows of the three tables below (I-1 8,301,832 tokens / 13 invocations; I-2 13,030,511 / 13; I-3 9,982,217 / 13 — summing to 31,314,560 tokens and 39 invocations) | The per-iteration readings each iteration's own assessment recorded when it was written, before the phase closed | **Per-iteration observations only.** Not a ledger the system keeps, not additive to the phase actual, and never a velocity: this system records no per-iteration figure and quotes none |

The two do not sum to one another and no reconciling arithmetic exists between them: the per-iteration readings are what each iteration's turn observed on the live surface it read, and the phase actual is the closed-phase total the system records once the phase closes. **Where they differ, the phase actual of record governs** — it supersedes the per-iteration rows for every comparison, every forecast, and every statement about what Inception cost. This record asserts one fact about the cost of Inception: 21,539,828 tokens of agent work and 1.2 h of agent elapsed time over three iterations, with 60 min of stakeholder queue time reported apart and never summed.

**The same rule for the live Elaboration spell.** The Elaboration E-1 measurement recorded below (59,110,372 tokens of agent work, 1:55:33 of agent elapsed time, surface 331,018 to 773,296 characters) is the same kind of per-iteration observation. It is recorded here, and the Risk List's R007 row carries it as that risk's re-scoring basis. **No Elaboration phase actual exists — the phase has not closed** — so no Elaboration figure is a forecast base anywhere: the Iteration Plan quotes none, cites this record and R007 by id, and stands on the closed Inception actual alone (Iteration Plan#F2).

### Elaboration iteration 2 — adherence to the plan

Twenty-three of the twenty-six planned work items had run when this assessment was written; items 24, 25 and 26 are this record, the LCA milestone review and the stakeholder gate. Of the twenty-three, nineteen ran as the plan carried them and four showed variance: one stage produced less than the plan expected of it because the merge before it failed (variance J), one produced its verdict nowhere because the build under it does not exist (variance J), one measured above the base its plan was written against (variance K), and one stage ran outside the plan's own list of work that lands content (variance L).

| Planned work item | Owner | As executed | Variance |
|---|---|---|---|
| 1 Development Case · Contribution Guide | Process Engineer | Development Case re-recorded for E-2: classification re-recorded (`business-process-led = false`, `real-time-system = false`), all six OPTIONAL triggers re-read through the oracle and reported not fired, version policy re-stated | None |
| 2 Use-Case Specification | System Analyst | Requirements baseline stands — UC-001..UC-011 trace 1:1 to FR-001..FR-011; no scope added and none dropped | None |
| 3 Use-Case Detail & NFR Thresholds | Requirements Specifier | Thresholds stand as baselined; no mechanism restated as a use case | None |
| 4 Use-Case Storyboard | User Interface Designer | Storyboards held against the CON-019 design; no screen for an excluded capability | None |
| 5 Architecture Baseline | Software Architect | Software Architecture Document re-read at the architecture baseline; the Architecture Baseline Gate verdict recorded — accepted, architectural conformance on `PR #16`; no change request names a scope change | None |
| 6 Analysis Classes · Design Model | Designer | **R013's avoid stage landed** — CLS-025 AuditRecord, the AuditEntry command and INT-008 carry `SubjectNewsItemId`, `SubjectAdUserId` and `SubjectCalendarDate` per `ck_audit_subject`; `AuditTrailWriter.ValidateSubject` holds the same rule | None |
| 7 Capsules, Protocols and Signals | Capsule Designer | No turn — `real-time-system = false` | Not an omission |
| 8 Data Model | Database Designer | Physical schema held: TBL-001..TBL-004, the three unique indexes, the two triggers, the privilege table; the Design Model's Design Overview map corrected (Design Model#F1) | None |
| 9 Boundary Classes and Navigation Map | User Interface Designer | Boundary classes CLS-001..CLS-011 and the navigation map held | None |
| 10 Detailed Business Process Analysis | Business Process Analyst | No turn — `business-process-led = false` | Not an omission |
| 11 Executable Architecture | Implementer | Implementation Model#F1..#F5 reworked — no longer open in the findings ledger; **Issue #6 (COMP-004 CSV export) not delivered to the contract** — its approved vehicle is held by Issue #15; **Issue #5**'s harness not delivered — its vehicle held by the same issue | Variance J |
| 12 Code Review | Code Reviewer | The reworked mechanisms re-reviewed; the iteration's record is Implementation Model#F6 (Minor, contained) and the two self-audit process defects #9 and #14 | None |
| 13 PoC Winner Selection · Architecture Baseline Gate | Software Architect | **The gate's verdict is recorded in the Software Architecture Document** — accepted on `PR #16`, the E-2 close vehicle whose CI-green head is the architecture build the gate rendered on; no departure raised as a Change Request | None |
| 14 Architecture Build | Integrator | **R014 materialised**: Issue #15 holds the three approved mechanism vehicles on `src/Portal.Web/Program.cs`. **R011's avoid stage did not execute** — the build observation at the head is the Risk List's R011 row. **Issue #8** — the CI provisions what the Test configurations need for the store half; the directory half remains | Variance J |
| 15 Elaboration Planning | Project Manager | Iteration Plan and Risk List evolved: the plan carries E-2 as the current plan and C-1 as the next; the register re-read, R013 retired, R014 re-scored High | Variance K |
| 16 Test Plan | Test Manager | Test Evaluation Summary evolved: Defects and Incidents restated from a live tracker read (Test Evaluation Summary#F6), the Test Case row corrected (Test Evaluation Summary#F5) | None |
| 17 Test Cases | Test Designer | The Test Case artifact holds the designed suite and the per-case verdicts; **Issues #5, #6 and #7 not closed** — the executed evidence each names is held by Issue #15 | Variance J |
| 18 Architecture Test Execution | Tester | Executed against the unmerged branches: the store half carries executed verdicts and the wire, script and export paths do not — the verdicts are the Test Case artifact's record. Issues #17, #18, #19 and #20 raised; Issue #4 closed `cr:complete` | Variance J |
| 19 Test Ideas & Coverage Analysis | Test Analyst | Coverage over UC-001, UC-007, UC-009 re-analysed on the evidence state the Test Case artifact records — gaps recorded as gaps, not waivers | None |
| 20 Deployment Topology | Deployment Manager | Topology stays a section of the Software Architecture Document; the OPTIONAL trigger did not fire | None |
| 21 Baseline Identification Scheme | Configuration Manager | `docs/BRANCHING_STRATEGY.md` carries the baseline identification scheme; Issue #20 records a branch that matches no published pattern | None |
| 22 Change Control | Change Control Manager | CCB dispositioned every issue the iteration raised: **#15, #17, #18, #19, #20 approved with an executor named; #4 closed `cr:complete`; #5, #6, #7, #8 left open** on a recorded verification criterion — none deferred, none rejected | None |
| 23 Iteration close — merge and tag | Integrator | PR #16 (iteration/E2 → main) is closed, review state APPROVED; the three mechanism vehicles are unmerged, held by Issue #15 | Variance J |
| 24 Iteration close — Iteration Assessment | Project Manager | this record | Follows |
| 25 LCA milestone review | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Ran after this assessment and returned Not Accepted on EC-30, EC-41 and EC-42; it re-inspects every finding the ledger carries open | Follows |
| 26 LCA confirmation gate | stakeholder (STK-001) | Not put — the Management Reviewer asks only after a satisfactory review; days of queue time, bounded by R004 | Follows |

**Variance L — a stage ran that the plan's own list did not name as landing content.** The plan's work item 20 said the Deployment Topology stage would change nothing this iteration. The Deployment Manager took no turn; the topology is unchanged. The variance is in the plan's list, not in the execution: the list named fifteen items as where this iteration's content lands and item 20 was not among them. No consequence follows and no adjustment is forced beyond the plan's own statement standing — recorded here so the record and the plan agree (Iteration Plan, Current Iteration Plan).

**Spend, in the two currencies, never summed.** Agent work is tokens and elapsed time; the stakeholder gate is days of queue time. The two are reported side by side and never added.

```plantuml
@startsalt
{
  {+ <b>Metric goal - the decision the measurement enables</b> | <b>Metric</b> | <b>Primitive measure, Elaboration iteration 2</b>
   The re-scoring basis for R007 | Token spend of agent work | 56,800,968 tokens for this iteration - a per-iteration observation, not a phase actual; the closed Inception phase actual of record stays 21,539,828 tokens and it is the only forecast base
   Whether the iteration clock was held by agent work or by a human queue | Elapsed time, the two clocks apart | agent 2:00:06.5402471; stakeholder queue 0:00:00 - never summed; the queue figure excludes the end-of-iteration approval gate, whose queue time is not measured here
   Whether the live artifact surface grows without a milestone passing (R007) | Artifact count and surface | 13 artifacts, 1,073,258 characters - against 13 artifacts and 773,296 characters at the E-1 close
   Whether a stage had to be re-invoked inside the iteration | Agent invocations | 26 - a per-iteration reading, not the closed Inception phase total of 20 agent runs
   Whether a human answered inside the iteration | User interactions | 23
  }
}
@endsalt
```

| Artifact | Characters | Owner discipline |
|---|---|---|
| Design Model | 173,550 | Analysis & Design |
| Iteration Assessment | 134,117 | Project Management |
| Test Case | 118,572 | Test |
| Use-Case Model | 110,096 | Requirements |
| Review Record | 96,865 | Project Management |
| Software Architecture Document | 96,215 | Analysis & Design |
| Iteration Plan | 55,383 | Project Management |
| Test Evaluation Summary | 41,509 | Test |
| Development Case | 38,950 | Environment |
| Supplementary Specification | 36,348 | Requirements |
| Risk List | 34,189 | Project Management |
| Change Request | 25,745 | Configuration & Change Management |
| Vision | 19,307 | Requirements |

**What the two clocks say.** Agent time 2:00:06.5402471 across the iteration; measured stakeholder queue time 0:00:00, reported apart and never added — the figure covers the questions answered inside the iteration, and the end-of-iteration confirmation gate was asked after this assessment, its queue time not measured here. That gate is the queue R004 bounds at a ceiling of 14 days. No token cap exists and none is set (CON-016): the token figure is a measured spend, not a budget, and no declared scope was cut or deferred to fit it. No calendar date is projected from either figure.

**What the surface says — and what it forces on the forecast.** Thirteen artifacts and 1,073,258 characters against thirteen artifacts and 773,296 characters at the E-1 close: this iteration added no artifact and no scope, and it grew the live surface by 300,000 characters while closing one of its six objectives that required execution. Its token spend — 56,800,968 for one iteration — is again the largest reading this project has recorded and it bought the merge it could not complete. That is R007, standing at High: the phase has now run both Elaboration iterations its roadmap planned, its milestone returned Not Accepted, and an iteration the roadmap did not plan follows. The figure is a per-iteration observation, not a phase actual: no Elaboration phase actual exists while the phase is open, so it is recorded here and in the Risk List's R007 row and is quoted nowhere as a forecast base (this record, Reconciliation of the recorded spend and invocation figures; Iteration Plan#F2). The adjustment it forces is convergence on the unmet exit criteria — the rebase Issue #15 orders, the architecture build on the head, the executed results — not another parallel track.

### Elaboration iteration 3 — adherence to the plan

Twenty-two of the twenty-six planned work items had run when this assessment was written; item 23 — the iteration-close merge — did not run, because no approved iteration-close pull request exists to merge, and items 24 to 26 are this record, the LCA milestone review and the stakeholder gate. Of the twenty-two that ran, fifteen ran as the plan carried them and seven showed variance: six of them (items 11, 12, 13, 14, 17 and 18) on variance M — the merge the plan put first among the work that changes content did not happen — and one (item 15) on variance N, the iteration measured above the base its plan was written against.

| Planned work item | Owner | As executed | Variance |
|---|---|---|---|
| 1 Development Case · Contribution Guide | Process Engineer | Development Case re-recorded for E-3 — classification re-recorded, the six OPTIONAL triggers re-read, the version policy re-stated; `docs/CONTRIBUTING.md` conventions held | None |
| 2 Use-Case Specification | System Analyst | **Use-Case Model#F5 cleared** — the amended audit classes CLS-025, INT-008 and ACL-014 are registered against the fifteen Realizes edges; the trace graph read at this assessment returns them with no SUSPECT marker. The requirements baseline otherwise stands | None |
| 3 Use-Case Detail & NFR Thresholds | Requirements Specifier | Thresholds stand as baselined; no mechanism restated as a use case | None |
| 4 Use-Case Storyboard | User Interface Designer | Storyboards held against the CON-019 design; no screen for an excluded capability | None |
| 5 Architecture Baseline | Software Architect | The baseline stands as E-2 refined it; no design change ordered by the review | None |
| 6 Analysis Classes · Design Model | Designer | R013's cause stays removed — the three subject attributes on CLS-025, the AuditEntry command and INT-008 per `ck_audit_subject`; no design change this iteration | None |
| 7 Capsules, Protocols and Signals | Capsule Designer | No turn — `real-time-system = false` | Not an omission |
| 8 Data Model | Database Designer | TBL-001..TBL-004 held; the Data Model OPTIONAL trigger did not fire | None |
| 9 Boundary Classes and Navigation Map | User Interface Designer | Boundary classes and the navigation map held | None |
| 10 Detailed Business Process Analysis | Business Process Analyst | No turn — `business-process-led = false` | Not an omission |
| 11 Executable Architecture | Implementer | Issue #15's rebase produced the composed candidate ref **PR #24** (`feature/E3-R014-composition-root`) — the identity, directory, clocking and export modules over one composition root, CI run 50650173709 green on its head; **Issue #20** and **Implementation Model#F6** rode the same rebase. The merge did not happen: **Issue #26** holds PR #24 CHANGES REQUESTED on Implementation Model#F7 | **Variance M** |
| 12 Code Review (evolutionary architectural mechanism) | Code Reviewer | PR #24 reviewed — **CHANGES REQUESTED**: Implementation Model#F7 (Major, design-divergence — `/api/clocking/press` mapped inline in `Program.cs`), #F8 and #F9 (Minor), #F6 (Minor, persisting on the UC-009 vehicle) | **Variance M** |
| 13 PoC Winner Selection · Architecture Baseline Gate | Software Architect | **No verdict on a merged architecture build**: no merged build exists for the gate to accept. The E-2 verdict on `PR #16` stands as its own record | **Variance M** |
| 14 Architecture Build | Integrator | **R014's avoid stage did not execute** — the composed candidate ref did not merge; **R011's avoid stage did not execute** — the head of `main` carries no architectural mechanism; **Issue #8** remains open — the directory half of the CI verification is unmet | **Variance M** |
| 15 Elaboration Planning | Project Manager | Iteration Plan and Risk List evolved at the E-3 planning: E-3 as the current plan, C-1 as the next; the register re-read and the eight named risks carried | Variance N |
| 16 Test Plan | Test Manager | Test Evaluation Summary evolved: the Test Summary section records the executed evidence state the iteration produced, read from its owners; the Evaluation Mission preserved | None |
| 17 Test Cases | Test Designer | **Issue #18** — a run without the test store fails explicitly; **Issue #17** and **Issue #19** — assertions that fire the supersession index, the featured trigger and the audit CHECK, the clocking guard's three branches, the CHECKs, the foreign keys and the privilege half. New cases minted from the coverage gaps: TC-056..TC-065. **Issue #28** records twelve designed boundaries with no executed assertion at the composed candidate ref | **Variance M** |
| 18 Architecture Test Execution | Tester | An Architecture Test Execution ran and its verdicts are the Test Case artifact's record — read at CI run 50650173709 on the composed candidate ref at e94517a2 and, for the store cases, at run 50634013952 on the head of `main` at 4734ab45. **TC-056 fails — Issue #27** (the HR report page produces a month nobody asked for). The AC-005 retry, the LDAP wire and the CSV export paths do not carry an Executed verdict — Issues #5, #6 and #7 open | **Variance M** |
| 19 Test Ideas & Coverage Analysis | Test Analyst | Coverage over UC-001, UC-007, UC-009 re-analysed on the executed results; the open gap rows recorded as gaps, not waivers | None |
| 20 Deployment Topology | Deployment Manager | Topology stays a section of the Software Architecture Document: one internal estate, one PostgreSQL instance, Keycloak internal to the corporate network (CON-014, NFR-007). The OPTIONAL trigger did not fire | None |
| 21 Baseline Identification Scheme | Configuration Manager | `docs/BRANCHING_STRATEGY.md` carries the baseline identification scheme; the branch Issue #20 names is reissued in the rebase | None |
| 22 Change Control | Change Control Manager | CCB dispositioned every issue the iteration raised: **#26 approved, `priority:critical`, executor Implementer** (PR #24 held on Implementation Model#F7); **#27 approved, executor Implementer** (`DefaultMonth()` defaults a malformed month pair instead of refusing it — TC-056 fails); **#28 approved, executor Tester** (twelve designed boundaries carry no executed assertion at the composed candidate ref). #15, #20, #17, #19, #18, #8 and #5, #6, #7 left open on a recorded reason; the Closure paragraph states PR #16 closed, review state APPROVED, as a live read. None deferred, none rejected | None |
| 23 Iteration close — merge and tag | Integrator | **Not executed**: no approved iteration-close pull request exists to merge. `iteration/E3` carries no commit (Issue #26) | **Variance M** |
| 24 Iteration close — Iteration Assessment | Project Manager | this record | Follows |
| 25 LCA milestone review | Reviewer → Management Reviewer → Review Coordinator | Runs after this assessment; re-inspects every finding the ledger carries open | Follows this record |
| 26 LCA confirmation gate | stakeholder (STK-001) | Asked once by the Management Reviewer after a satisfactory review; days of queue time, bounded by R004 | Follows the review |

**Spend, in the two currencies, never summed.** Agent work is tokens and elapsed time; the stakeholder gate is days of queue time. The two are reported side by side and never added.

```plantuml
@startsalt
{
  {+ <b>Metric goal - the decision the measurement enables</b> | <b>Metric</b> | <b>Primitive measure, Elaboration iteration 3</b>
   The re-scoring basis for R007 | Token spend of agent work | 47,039,754 tokens for this iteration - a per-iteration observation, not a phase actual; the closed Inception phase actual of record stays 21,539,828 tokens and it is the only forecast base
   Whether the iteration clock was held by agent work or by a human queue | Elapsed time, the two clocks apart | agent 1:47:54.3477578; stakeholder queue 0:00:00 - never summed; the queue figure excludes the end-of-iteration approval gate, whose queue time is not measured here
   Whether the live artifact surface grows without a milestone passing (R007) | Artifact count and surface | 13 artifacts, 1,116,417 characters - against 13 artifacts and 1,073,258 characters at the E-2 close
   Whether a stage had to be re-invoked inside the iteration | Agent invocations | 26 - a per-iteration reading, not the closed Inception phase total of 20 agent runs
   Whether a human answered inside the iteration | User interactions | 23
  }
}
@endsalt
```

| Artifact | Characters | Owner discipline |
|---|---|---|
| Iteration Assessment | 189,413 | Project Management |
| Design Model | 176,578 | Analysis & Design |
| Test Case | 150,018 | Test |
| Use-Case Model | 117,400 | Requirements |
| Review Record | 101,618 | Project Management |
| Software Architecture Document | 99,275 | Analysis & Design |
| Iteration Plan | 60,764 | Project Management |
| Development Case | 48,811 | Environment |
| Test Evaluation Summary | 47,658 | Test |
| Risk List | 36,592 | Project Management |
| Supplementary Specification | 36,348 | Requirements |
| Change Request | 32,635 | Configuration & Change Management |
| Vision | 19,307 | Requirements |

**What the two clocks say.** Agent time 1:47:54.3477578 across the iteration; measured stakeholder queue time 0:00:00, reported apart and never added — the figure covers the questions answered inside the iteration, and the end-of-iteration confirmation gate is asked after this assessment, its queue time not measured here. That gate is the queue R004 bounds at a ceiling of 14 days. No token cap exists and none is set (CON-016): the token figure is a measured spend, not a budget, and no declared scope was cut or deferred to fit it. No calendar date is projected from either figure.

**What the surface says — and what it forces on the forecast.** Thirteen artifacts and 1,116,417 characters against thirteen artifacts and 1,073,258 characters at the E-2 close: the iteration added no artifact and no scope, and grew the live surface again while closing none of the exit criteria that require the merge. Its token spend — 47,039,754 — is a third consecutive reading above the only closed-phase actual this project has, and the milestone has still not passed. That is R007, standing High: the phase has now run three iterations, its milestone returned Not Accepted once and its five criteria remain unmet behind one blocker. The figure is a per-iteration observation, not a phase actual: no Elaboration phase actual exists while the phase is open, so it is recorded here and in the Risk List's R007 row and is quoted nowhere as a forecast base (this record, Reconciliation of the recorded spend and invocation figures; Iteration Plan#F2). The adjustment it forces is convergence on the one blocker — Implementation Model#F7 corrected so PR #24 merges — not another parallel track and not a scope cut.

### Elaboration iteration 4 — adherence to the plan

Twenty-four of the twenty-six planned work items had run when this assessment was written; item 23 — the iteration-close merge — ran and did not complete, because PR #33 (`iteration/E3` → `main`) is open, and items 24 to 26 are this record, the LCA milestone review and the stakeholder gate. Of the twenty-four that ran, twenty ran as the plan carried them and four showed variance: three (items 11, 12 and 13) on variance O — the merge reached the iteration branch and not the head — one (item 14) on the same variance, because the Architecture Baseline Gate verdict is rendered on the iteration-close vehicle's own run and the run at the then-head of `main` behind the merge is EC-30's, and one (item 15) on variance P, the iteration measured above the base its plan was written against.

| Planned work item | Owner | As executed | Variance |
|---|---|---|---|
| 1 Development Case · Contribution Guide | Process Engineer | Development Case re-recorded for E-4 — classification re-recorded, the six OPTIONAL triggers re-read, the version policy re-stated; `docs/CONTRIBUTING.md` §3 composition-root rule held | None |
| 2 Use-Case Specification | System Analyst | The requirements baseline stands — UC-001..UC-011 trace 1:1 to FR-001..FR-011; the fifteen audit-class Realizes edges read clean in the trace graph | None |
| 3 Use-Case Detail & NFR Thresholds | Requirements Specifier | Thresholds stand as baselined; no mechanism restated as a use case | None |
| 4 Use-Case Storyboard | User Interface Designer | Storyboards held against the CON-019 design; no screen for an excluded capability | None |
| 5 Architecture Baseline | Software Architect | Software Architecture Document re-read at the baseline; **Software Architecture Document#F6 stands open** in the findings ledger at this assessment — the Top technical risks rank-6 row | None |
| 6 Analysis Classes · Design Model | Designer | **Design Model#F3, #F4 and #5 stand open** in the findings ledger at this assessment; R013's cause stays removed — CLS-025, the AuditEntry command and INT-008 carry the three subject attributes per `ck_audit_subject` | None |
| 7 Capsules, Protocols and Signals | Capsule Designer | No turn — `real-time-system = false` | Not an omission |
| 8 Data Model | Database Designer | TBL-001..TBL-004 held; the Data Model OPTIONAL trigger did not fire | None |
| 9 Boundary Classes and Navigation Map | User Interface Designer | Boundary classes and the navigation map held | None |
| 10 Detailed Business Process Analysis | Business Process Analyst | No turn — `business-process-led = false` | Not an omission |
| 11 Executable Architecture | Implementer | **Implementation Model#F7 corrected on PR #24** — the `/api/clocking/press` mapping moved to `ClockingModule.MapClockingEndpoints()`, `Program.cs` calling the four module extensions, the using directives dropped; **#F8** the response-class branch in `clocking-retry.js`; **#F9** the Node script harness with CI provisioning Node 22; **#F6** the corrected `IsMonthInRange()` form riding the same head. Issue #27's correction landed with it | **Variance O** on the merge it feeds |
| 12 Code Review (evolutionary architectural mechanism) | Code Reviewer | PR #24 re-reviewed — **terminal decision APPROVED** on the reworked head, F6 to F9 verified fixed; **one new Minor recorded: Implementation Model#F10**, the clocking POST endpoint missing the claim-absent half of SS-01 | None |
| 13 Architecture Build | Integrator | **PR #24 merged into `iteration/E3` over one composition root — Issue #26 closed `cr:complete`, CI run 50773104620 green on the merged branch at a67c82ca**; the iteration-close pull request **PR #33 (`iteration/E3` → `main`) is open**. **R011's avoid stage did not execute** — no run at the then-head of `main` carries the composed architecture; **Issue #8** remains open | **Variance O** |
| 14 PoC Winner Selection · Architecture Baseline Gate | Software Architect | **The Architecture Baseline Gate verdict is recorded in the Software Architecture Document — accepted, architectural conformance on `PR #33`**, the E-4 close vehicle, its head a67c82ca on `iteration/E3` at CI run 50772864445; no departure was raised as a Change Request. The verdict is on the pull request's own run: the Architecture Build at the then-head of `main` after the iteration-close merge is EC-30's and stands outstanding | **Variance O** |
| 15 Elaboration Planning | Project Manager | Iteration Plan and Risk List evolved at the E-4 planning; the register re-read at this close: no risk retired, R014 re-scored Moderate on the composition merge | **Variance P** |
| 16 Test Plan | Test Manager | Test Evaluation Summary evolved; the Defects and Incidents table and the Test Summary are the subject of the open finding **Test Evaluation Summary#F9** (occurrence 2) at this assessment | None |
| 17 Test Cases | Test Designer | **TC-066, TC-067 and TC-068 designed** from three gap rows (rows 11, 18 and 19 — the inverted corrected pair, the held press under the next employee's session, the accepted client timestamp); **Issue #35 raised** for three further AC-005 client boundaries; **Issue #34** approved for TC-057's restatement; **Issue #28 remains open**; two new gap rows (20, 21) recorded from the E-4 execution | None |
| 18 Architecture Test Execution | Tester | An execution ran at CI run 50773104620 on `iteration/E3` at a67c82ca and the Test Case artifact records its verdicts; **TC-056 moved Fail → Pass** on the Issue #27 correction; **TC-057 fails — Issue #34**; the regression set re-ran with no case that had passed before regressing | **Variance O** on the ref it ran at |
| 19 Test Ideas & Coverage Analysis | Test Analyst | Coverage re-analysed on the E-4 execution; two new gap rows recorded as findings, not waivers; three earlier rows converted into TC-066..TC-068 | None |
| 20 Deployment Topology | Deployment Manager | Topology stays a section of the Software Architecture Document; the OPTIONAL trigger did not fire | None |
| 21 Baseline Identification Scheme | Configuration Manager | `docs/BRANCHING_STRATEGY.md` carries the baseline identification scheme; no baseline tagged yet because PR #33 is open | None |
| 22 Change Control | Change Control Manager | CCB dispositioned every issue: **#26 and #27 closed `cr:complete`**; **#35, #34 and #28 approved with an executor named**; #5 and #7 left open on their open linked pull requests with the evidence clause satisfied; #6, #8, #15, #17, #18, #19, #20 open on their own criteria — none deferred, none rejected | None |
| 23 Iteration close — merge and tag | Integrator | **Ran and did not complete**: PR #33 (`iteration/E3` → `main`) is open, so no baseline is tagged | **Variance O** |
| 24 Iteration close — Iteration Assessment | Project Manager | this record | Follows |
| 25 LCA milestone review | Reviewer → Management Reviewer → Review Coordinator | Runs after this assessment; re-inspects every finding the ledger carries open | Follows this record |
| 26 LCA confirmation gate | stakeholder (STK-001) | Asked once by the Management Reviewer after a satisfactory review; days of queue time, bounded by R004 | Follows the review |

**Spend, in the two currencies, never summed.** Agent work is tokens and elapsed time; the stakeholder gate is days of queue time. The two are reported side by side and never added.

```plantuml
@startsalt
{
  {+ <b>Metric goal - the decision the measurement enables</b> | <b>Metric</b> | <b>Primitive measure, Elaboration iteration 4</b>
   The re-scoring basis for R007 | Token spend of agent work | 60,393,045 tokens for this iteration - a per-iteration observation, not a phase actual; the Elaboration actual the system records for its three closed iterations is 62,357,309 tokens and it is the only comparison base
   Whether the iteration clock was held by agent work or by a human queue | Elapsed time, the two clocks apart | agent 1:49:27; stakeholder queue 0:00:00 - never summed; the queue figure excludes the end-of-iteration approval gate, whose queue time is not measured here
   Whether the live artifact surface grows without a milestone passing (R007) | Artifact count and surface | 13 artifacts, 1,265,261 characters - against 13 artifacts and 1,116,417 characters at the E-3 close
   Whether a stage had to be re-invoked inside the iteration | Agent invocations | 26 - a per-iteration reading, not the closed-phase total of 33 agent runs
   Whether a human answered inside the iteration | User interactions | 24
  }
}
@endsalt
```

| Artifact | Characters | Owner discipline |
|---|---|---|
| Iteration Assessment | 248,877 | Project Management |
| Design Model | 180,829 | Analysis & Design |
| Test Case | 170,153 | Test |
| Review Record | 133,773 | Project Management |
| Use-Case Model | 121,162 | Requirements |
| Software Architecture Document | 104,291 | Analysis & Design |
| Iteration Plan | 66,242 | Project Management |
| Development Case | 59,453 | Environment |
| Test Evaluation Summary | 49,639 | Test |
| Risk List | 38,512 | Project Management |
| Supplementary Specification | 36,702 | Requirements |
| Change Request | 36,321 | Configuration & Change Management |
| Vision | 19,307 | Requirements |

**What the two clocks say.** Agent time 1:49:27 across the iteration; measured stakeholder queue time 0:00:00, reported apart and never added — the figure covers the questions answered inside the iteration, and the end-of-iteration confirmation gate is asked after this assessment, its queue time not measured here. That gate is the queue R004 bounds at a ceiling of 14 days. No token cap exists and none is set (CON-016): the token figure is a measured spend, not a budget, and no declared scope was cut or deferred to fit it. No calendar date is projected from either figure.

**What the surface says — and what it forces on the forecast.** Thirteen artifacts and 1,265,261 characters against thirteen artifacts and 1,116,417 characters at the E-3 close: the iteration added no artifact and no scope, and grew the live surface again while the architecture reached the iteration branch and not the head. That is R007, standing High at the fourth consecutive Elaboration iteration. The figure is a per-iteration observation, not a phase actual: the only Elaboration actual the system records covers its three closed iterations (62,357,309 tokens, 2.7 h, 0 s queue), so this figure is recorded here and in the Risk List's R007 row and is quoted nowhere as a forecast base (this record, Reconciliation of the recorded spend and invocation figures; Iteration Plan#F2). The adjustment it forces is convergence on the merge PR #33 opens and the Architecture Build behind it — not another parallel track and not a scope cut.

### Construction iteration 1 — adherence to the plan

Twenty-two of the twenty-five planned work items had run when this assessment was written; item 23 is this record and items 24 and 25 — the IOC milestone review and the stakeholder confirmation gate — follow it. Of the twenty-two, fifteen ran as the plan carried them and seven showed variance: six (items 9, 11, 12, 15 and 22, with the two architecture items of items 4 and 8) on variance Q, and one (item 13) on variance R, the iteration measured above the base its plan was written against.

| Planned work item | Owner | As executed | Variance |
|---|---|---|---|
| 1 Development Case · Contribution Guide | Process Engineer | Development Case re-recorded for Construction iteration 1 — classification re-recorded, the six OPTIONAL triggers re-read through the oracle and reported not fired, the version policy re-stated; Environment is Low and the artifact is preserved where no finding names it | None |
| 2 Use-Case Refinement | System Analyst | **Design Model#F6, Use-Case Model#F6 and Test Case#F2 cleared** — the six directory-area Realizes edges (ACL-016, CLS-026, INT-009 → UC-007, UC-009) read clean in the trace tree; **Vision#F2 corrected** — Document Control dated to this phase and the interface bullet reads no LDAP group-membership read (NFR-005). The requirements baseline stands | None |
| 3 Requirements Update | Requirements Specifier | Thresholds stand as baselined; no mechanism restated as a use case | None |
| 4 Design Model | Designer | **Design Model#F3, #F4 and #F5 cleared** in the findings ledger. **The two open architecture items did not land**: the INT-005 refusal contract and API-001's 401 answer are carried by the Software Architecture Document's Architecture standing as the Designer's refinement | **Variance S** |
| 5 Data Model | Database Designer | TBL-001..TBL-004 held; the Data Model OPTIONAL trigger did not fire | None |
| 6 Boundary Classes and Navigation Map | User Interface Designer | Boundary classes CLS-001..CLS-011 and the navigation map held against the CON-019 design; no screen for an excluded capability | None |
| 7 Capsules, Protocols and Signals | Capsule Designer | No turn — `real-time-system = false` | Not an omission |
| 8 Architecture Refinement | Software Architect | **Software Architecture Document#F6 cleared**; the Architecture standing section records the head of `main` and the open architecture items; the **Iteration Baseline Gate returned changes requested on build structure** on `PR #39` | **Variance Q** on the gate verdict |
| 9 Component Implementation | Implementer | The C-1 slice delivered on `iteration/C1` — the clocking press with current-month history, the directory search with the category filter, the HR monthly export to the eight-column contract; **Implementation Model#F10 delivered on PR #36** (the 401 translation at the clocking POST with its white-box test), PR #36 closed. **R015's avoid stage did not execute** — the duplicate `github/workflows/ci.yml` and its directory are still on `PR #39` | **Variance Q** |
| 10 Code Review (iteration PRs) | Code Reviewer | Terminal decisions recorded on the PRs read in scope; PR #36 closed; **Implementation Model#F11** recorded as Info (the mechanism id in the employee notice) | None |
| 11 Iteration Build | Integrator | `PR #39` (`iteration/C1` → `main`) is **open**; no baseline is tagged; the head of `main` read live is run 50782130326 at 9dd742cb, success — the E-4 composition; `iteration/C1` read live is run 50816295162 at e546217c, success | **Variance Q** |
| 12 Iteration Baseline Review | Software Architect | The gate re-verdicts nothing yet: its verdict on `PR #39` is **changes requested on build structure**, one remediation named — delete the duplicate workflow file and its directory | **Variance Q** |
| 13 Construction Iteration Planning | Project Manager | Iteration Plan and Risk List evolved at the planning; the register re-read again at this close — R015 re-scored upward on its materialisation, R016 raised, R008's two halves recorded, R011, R013 and R014 stand retired | **Variance R** |
| 14 Test Cases & Automated Coverage | Test Designer | **Issue #34 closed** — TC-057 restated to the UC-009 A8 refusal; the catalog carries 94 designed cases; the three client boundaries of Issue #35 and the Madrid month boundary of Issue #40 recorded as gaps against their cases | None |
| 15 Test Execution | Tester | An execution ran and its verdicts were read at CI run 50816295162 on `iteration/C1` at e546217c — the per-case verdicts are the Test Case artifact's record. **No verdict is read on the head**, because the increment is not there; the execution raised **Issues #40 and #41** | **Variance Q** |
| 16 Test Results Analysis | Test Analyst | Coverage over UC-001, UC-007, UC-009 analysed on the executed results; every gap recorded as a gap, not a waiver | None |
| 17 Test Evaluation Summary | Test Manager | **Test Evaluation Summary#F10 corrected** — the Defects and Incidents table restated from a live tracker read; the Test Summary cites the Test Case artifact for every per-case verdict and states the mission verdict — MISSION NOT YET MET | None |
| 18 Business Model Validation | Business Process Analyst | No turn — `business-process-led = false` | Not an omission |
| 19 User Documentation | Technical Writer | User Documentation written for the C-1 screens — the clocking page with current-month history, the directory search, the HR monthly export — for the two declared actors (NFR-009); no screen the declared exclusions forbid | None |
| 20 Configuration Status | Configuration Manager | Configuration status of the C-1 baseline recorded; no baseline tagged because `PR #39` is open | None |
| 21 Change Request Management | Change Control Manager | **EC-66 met** — every CR the iteration raised or carried dispositioned: #40 and #41 approved, #34, #26, #27 and #4 closed `cr:complete` on their verification rows, #5 and #7 left open on their linked pull requests, the rest left open on their own criteria; none deferred and none rejected | None |
| 22 Iteration close — merge and tag | Integrator | **Ran and did not complete**: no approved iteration-close pull request exists to merge — the gate returned changes requested on `PR #39` | **Variance Q** |
| 23 Iteration close — Iteration Assessment | Project Manager | this record | Follows |
| 24 IOC milestone review | Reviewer → Management Reviewer → Review Coordinator | Runs after this assessment; re-inspects every finding the ledger carries open | Follows this record |
| 25 IOC confirmation gate | stakeholder (STK-001) | Asked once by the Management Reviewer after a satisfactory review; days of queue time, bounded by R004 | Follows the review |

**Variance S — the Design Model's two open architecture items did not land.** Root cause: the two items are the Designer's refinement of two contract rows — `INT-005`'s refusal contract (`DirectoryReadUnavailableException`, which `CLS-004` and `CLS-007` already catch) and `API-001`'s missing 401 answer for the SS-01 refusal. Both behaviours are implemented and gated on `PR #39`; the Design Model's rows were not amended. Adjustment: the Designer lands both rows in the next iteration's Design Model stage, before the milestone review re-inspects EC-68. Neither is a merge blocker — the Software Architecture Document's Architecture standing carries both as observations, not blocking, and no SAD view is violated.

**Spend, in the two currencies, never summed.** Agent work is tokens and elapsed time; the stakeholder gate is days of queue time. The two are reported side by side and never added.

```plantuml
@startsalt
{
  {+ <b>Metric goal - the decision the measurement enables</b> | <b>Metric</b> | <b>Primitive measure, Construction iteration 1</b>
   The re-scoring basis for R007 | Token spend of agent work | 71,406,311 tokens for this iteration - a per-iteration observation, not a phase actual; the closed-phase actuals the system records are Inception 21,539,828 tokens and Elaboration 95,516,963 tokens, and they are the only comparison base
   Whether the iteration clock was held by agent work or by a human queue | Elapsed time, the two clocks apart | agent 1:41:28.1785171; stakeholder queue 0:00:00 - never summed; the queue figure excludes the end-of-iteration approval gate, whose queue time is not measured here
   Whether the live artifact surface grows without a milestone passing (R007) | Artifact count and surface | 14 artifacts, 1,470,541 characters - against 13 artifacts and 1,265,261 characters at the Elaboration close
   Whether a stage had to be re-invoked inside the iteration | Agent invocations | 22 - a per-iteration reading, not the closed-phase total of 34 agent runs
   Whether a human answered inside the iteration | User interactions | 19
  }
}
@endsalt
```

| Artifact | Characters | Owner discipline |
|---|---|---|
| Iteration Assessment | 308,202 | Project Management |
| Test Case | 252,120 | Test |
| Design Model | 217,196 | Analysis & Design |
| Use-Case Model | 123,113 | Requirements |
| Software Architecture Document | 115,491 | Analysis & Design |
| Review Record | 97,104 | Project Management |
| Development Case | 62,915 | Environment |
| Iteration Plan | 58,358 | Project Management |
| User Documentation | 51,698 | Deployment |
| Test Evaluation Summary | 49,106 | Test |
| Change Request | 41,445 | Configuration & Change Management |
| Supplementary Specification | 36,715 | Requirements |
| Risk List | 36,285 | Project Management |
| Vision | 20,793 | Requirements |

**What the two clocks say.** Agent time 1:41:28.1785171 across the iteration; measured stakeholder queue time 0:00:00, reported apart and never added — the figure covers the questions answered inside the iteration, and the end-of-iteration confirmation gate is asked after this assessment, its queue time not measured here. That gate is the queue R004 bounds at a ceiling of 14 days. No token cap exists and none is set (CON-016): the token figure is a measured spend, not a budget, and no declared scope was cut or deferred to fit it. No calendar date is projected from either figure.

**What the surface says — and what it forces on the forecast.** Fourteen artifacts and 1,470,541 characters against thirteen artifacts and 1,265,261 characters at the Elaboration close: the iteration added one artifact (User Documentation, a CORE artifact of this phase) and grew the live surface by a fifth while closing two of its eleven exit criteria. Its token spend — 71,406,311 for one iteration — sits above the whole Elaboration phase actual (95,516,963 over four iterations is only a third larger, for four iterations' work) and bought a green run on the iteration branch that did not reach the head. That is R007, standing High: the Construction phase is open, its milestone has not passed, and the exit criteria that require the head are untouched. The figure is a per-iteration observation, not a phase actual, so it is recorded here and in the Risk List's R007 row and is quoted nowhere as a forecast base (this record, Reconciliation of the recorded spend and invocation figures). The adjustment it forces is convergence on the one merge the pull request carries, not another parallel track and not a scope cut.

### Construction iteration 2 — adherence to the plan

Twenty-two of the twenty-five planned work items had run when this assessment was written; item 23 is this record and items 24 and 25 — the IOC milestone review and the stakeholder confirmation gate — follow it. Of the twenty-two, thirteen ran as the plan carried them and nine showed variance: eight on variance T — the two blockers the iteration did not move — and one (item 13) on variance U, the iteration measured below the base its plan was written against and closing none of its exit criteria.

| Planned work item | Owner | As executed | Variance |
|---|---|---|---|
| 1 Development Case · Contribution Guide | Process Engineer | Development Case preserved as baselined; the six OPTIONAL triggers re-read through the oracle and reported not fired | None |
| 2 Use-Case Refinement | System Analyst | **EC-73 met** — the System Analyst's Formal Trace Registration cleared its five awaiting links: `SEQ-001 → UC-001`, `R014 → UC-001`, `R014 → UC-007`, `TC-057 → UC-009` and `TC-057 → UC-010` read with no SUSPECT marker in the trace tree. The requirements baseline stands — UC-001..UC-011 trace 1:1 to FR-001..FR-011 | None |
| 3 Requirements Update | Requirements Specifier | Thresholds stand as baselined; no mechanism restated as a use case | None |
| 4 Design Model | Designer | **EC-68 met on its two contract rows** — the Design Model's Interface Contracts carries `INT-005`'s refusal table and `API-001`'s answer handling with the 401 SS-01 translation; the Designer's `TC-057 → CLS-007` registration landed — **Design Model#F7 cleared in the trace tree**. No other design change ordered | None |
| 5 Data Model | Database Designer | TBL-001..TBL-004 held; the Data Model OPTIONAL trigger did not fire | None |
| 6 Boundary Classes and Navigation Map | User Interface Designer | Boundary classes CLS-001..CLS-011 and the navigation map held against the CON-019 design; no screen for an excluded capability | None |
| 7 Capsules, Protocols and Signals | Capsule Designer | No turn — `real-time-system = false` | Not an omission |
| 8 Architecture Refinement | Software Architect | **Software Architecture Document#F7 cleared** — the Software Architect's registration of the changed COMP-001 against the re-registered `R014` edge landed, the trace tree returning it with no SUSPECT marker. The Architecture standing and the gate verdict on `PR #39` — changes requested on build structure — stand as recorded | None |
| 9 Component Implementation | Implementer | **The duplicate `github/workflows/ci.yml` stands emptied to zero bytes on `PR #39` and not deleted** — the second pipeline definition is still in the tree at a path the provider does not read (R015's avoid stage unexecuted). **The news family was not built**: UC-002..UC-006 exist on no ref — no COMP-005 News Service, no `news_item` or `audit_record` repository, no news page, no news suite (Issue #45, `priority:critical`, executor Implementer) | **Variance T** |
| 10 Code Review (iteration PRs) | Code Reviewer | `PR #39` re-read at the reworked head — **REQUEST CHANGES re-emitted** on the emptied dead-path file (convergent with Implementation Model#F1); the nine other modules conformant. **Implementation Model#F10 and #F11 resolved** at the reconcile pass, verified on the file state — `AnswerAsync` answers 401 for a claim-absent session, `SessionEndedMessage` carries no prefix | **Variance T** on the PR verdict |
| 11 Iteration Build | Integrator | `PR #39` (`iteration/C1` → `main`) is **open**; no baseline is tagged. `iteration/C1` read live is run 50843845889 at 766a61b2, success; the head of `main` read live is run 50854079421 at f119910b, success — the E-4 composition | **Variance T** |
| 12 Iteration Baseline Review | Software Architect | No re-verdict to acceptance: the gate's changes-requested verdict on `PR #39` stands, its one remediation the deletion of the dead-path file and its directory | **Variance T** |
| 13 Construction Iteration Planning | Project Manager | Iteration Plan and Risk List evolved at the planning and the register re-read at this close: no risk retired, R015 and R016 at the scoring their rows carry, R011 re-read live at the head | **Variance U** |
| 14 Test Cases & Automated Coverage | Test Designer | The news-family and gap-converted cases TC-095..TC-103 registered in the catalog; the assertions Issues #28, #35, #40 and #41 name stand approved with the Tester and unexecuted | None |
| 15 Test Execution | Tester | No execution on the head: the C-2 increment is on no ref and the C-1 increment is not merged. Issues #35, #40 and #41 stand open against their assertions | **Variance T** |
| 16 Test Results Analysis | Test Analyst | The gap rows analysed and recorded as gaps against their cases, not as waivers; no new coverage evidence exists to analyse | **Variance T** |
| 17 Test Evaluation Summary | Test Manager | Test Evaluation Summary restated over a live tracker read — the C-2 increment's absence recorded on Issue #45, `iteration/C1` re-read at its later head, the mission verdict **MISSION NOT MET for Construction iteration 2**. The Defects and Incidents lead is the subject of the open finding Test Evaluation Summary#F10 (occurrence 2) | None |
| 18 Business Model Validation | Business Process Analyst | No turn — `business-process-led = false` | Not an omission |
| 19 User Documentation | Technical Writer | User Documentation stands for the screens the portal delivers — the clocking page with current-month history, the directory search, the HR monthly export — for the two declared actors (NFR-009); no screen the declared exclusions forbid. No new screen was delivered to document | None |
| 20 Configuration Status | Configuration Manager | Configuration status read live: 13 pull requests — `PR #39` open, `PR #37`, #36, #33, #24, #16 and #11 closed, #13, #12, #10, #3, #2 and #1 still open on the superseded `iteration/E1` and `iteration/E2` bases. No baseline tagged | **Variance T** |
| 21 Change Request Management | Change Control Manager | **EC-77 met** — the CCB approved **Issue #44** (`priority:critical`, executor Implementer — remove the dead-path workflow and its directory) and **Issue #45** (`priority:critical`, executor Implementer — build the news family), and dispositioned #40, #41, #35, #28, #15, #18, #17, #19 and #20; #34 closed `cr:complete`; none deferred and none rejected. The closure guard closed none: PR #39 and the six stale vehicles are open | None |
| 22 Iteration close — merge and tag | Integrator | **Ran and did not complete**: no approved iteration-close pull request exists to merge — the gate returned changes requested on `PR #39` | **Variance T** |
| 23 Iteration close — Iteration Assessment | Project Manager | this record | Follows |
| 24 IOC milestone review | Reviewer → Management Reviewer → Review Coordinator | Runs after this assessment; re-inspects every finding the ledger carries open | Follows this record |
| 25 IOC confirmation gate | stakeholder (STK-001) | Asked once by the Management Reviewer after a satisfactory review; days of queue time, bounded by R004 | Follows the review |

**Two blockers, neither a scope cut, and what each forces on the next iteration.** **Issue #44** — the duplicate `github/workflows/ci.yml` and its `github/` directory deleted from `iteration/C1` (a true deletion; the SCM tool surface expresses no deletion, which is why the file was emptied), the Software Architect's Iteration Baseline Review re-verdicting `PR #39` on build structure, the Integrator merging, tagging the C-1 baseline and running the declared build at the then-head — R015's avoid stage, EC-62 and EC-63. **Issue #45** — the Construction C-2 increment built on a branch of its own: UC-002..UC-006 to the declared contract, the closed news-category list of CON-021, the at-most-one-featured invariant of CON-003 asserted at the store, the audit row per publish, edit and unpublish of NFR-003, the HR-only authorization of NFR-005 — EC-75. Neither is a scope change and neither adds an agent role.

**Spend, in the two currencies, never summed.** Agent work is tokens and elapsed time; the stakeholder gate is days of queue time. The two are reported side by side and never added.

```plantuml
@startsalt
{
  {+ <b>Metric goal - the decision the measurement enables</b> | <b>Metric</b> | <b>Primitive measure, Construction iteration 2</b>
   The re-scoring basis for R007 | Token spend of agent work | 47,589,676 tokens for this iteration - a per-iteration observation, not a phase actual; the closed-phase actuals the system records are Inception 21,539,828 tokens and Elaboration 95,516,963 tokens, and they are the only comparison base
   Whether the iteration clock was held by agent work or by a human queue | Elapsed time, the two clocks apart | agent 1:22:23.0881654; stakeholder queue 0:00:00 - never summed; the queue figure excludes the end-of-iteration approval gate, whose queue time is not measured here
   Whether the live artifact surface grows without a milestone passing (R007) | Artifact count and surface | 14 artifacts, 1,654,535 characters - against 14 artifacts and 1,470,541 characters at the Construction C-1 close
   Whether a stage had to be re-invoked inside the iteration | Agent invocations | 22 - a per-iteration reading, not the closed-phase total of 34 agent runs
   Whether a human answered inside the iteration | User interactions | 19
  }
}
@endsalt
```

| Artifact | Characters | Owner discipline |
|---|---|---|
| Iteration Assessment | 376,963 | Project Management |
| Test Case | 299,648 | Test |
| Design Model | 223,796 | Analysis & Design |
| Use-Case Model | 126,072 | Requirements |
| Software Architecture Document | 121,770 | Analysis & Design |
| Review Record | 100,732 | Review |
| Development Case | 69,812 | Environment |
| User Documentation | 69,050 | Deployment |
| Iteration Plan | 65,607 | Project Management |
| Test Evaluation Summary | 52,368 | Test |
| Change Request | 47,900 | Configuration & Change Management |
| Risk List | 43,309 | Project Management |
| Supplementary Specification | 36,715 | Requirements |
| Vision | 20,793 | Requirements |

**What the two clocks say.** Agent time 1:22:23.0881654 across the iteration; measured stakeholder queue time 0:00:00, reported apart and never added — the figure covers the questions answered inside the iteration, and the end-of-iteration confirmation gate is asked after this assessment, its queue time not measured here. That gate is the queue R004 bounds at a ceiling of 14 days. No token cap exists and none is set (CON-016): the token figure is a measured spend, not a budget, and no declared scope was cut or deferred to fit it. No calendar date is projected from either figure.

**What the surface says — and what it forces on the forecast.** Fourteen artifacts and 1,654,535 characters against fourteen artifacts and 1,470,541 characters at the Construction C-1 close: the iteration added no artifact and no scope, and grew the live surface by a ninth while closing none of the exit criteria that require the head to carry an increment. Its token spend — 47,589,676 — is below the C-1 iteration's reading and below the closed Elaboration phase actual per iteration, and it bought two trace registrations, two contract rows and two reconcile closures. That is R007, standing High: the Construction phase is open, its milestone has not passed, and the two blockers did not move. The figure is a per-iteration observation, not a phase actual, so it is recorded here and in the Risk List's R007 row and is quoted nowhere as a forecast base (this record, Reconciliation of the recorded spend and invocation figures). The adjustment it forces is convergence on two items only — one file deleted and one increment built — not another parallel track and not a scope cut.

## Use Cases and Scenarios Implemented
No functional behaviour is implemented in Inception; the Implementation discipline runs here for Build Environment Setup only. What the iteration delivers is the use-case baseline, three use cases carried far enough to drive the candidate architecture and the risks scored against them, and the scenarios named there — none implemented, none executed.

| UC | Traces to | Volatility | This iteration | Scenarios carried as specified or outlined |
|---|---|---|---|---|
| UC-001 | FR-001 | High | Specified | Main flow; A1 completed pair today; A2 network down at press time (AC-005); A3 clock-out never made (CON-001, CON-002) |
| UC-007 | FR-007 | High | Specified | Main flow; A1 empty AD job title or extension (R001); A2 LDAP unreachable; A3 no category / category filter |
| UC-009 | FR-009 | High | Specified | Main flow; A1 clock-in without clock-out; A2 day with no clocking; A3 no worker category; A4 corrected or inserted clocking |
| UC-002, UC-003, UC-004, UC-005, UC-006, UC-008, UC-010, UC-011 | FR-002..FR-006, FR-008, FR-010, FR-011 | Low / Medium | Outlined — detailed in Elaboration E-1 | — |

Bound to later iterations, not to this one: AC-001, AC-002, AC-003 to Construction C-1 / C-2 and verified in Transition T-1; AC-004 to Transition T-1; AC-005 partly stated here as SS-08 and specified in UC-001, executed from Elaboration E-1 (Iteration Plan, Evaluation Criteria).

### Inception iteration 2 — use cases and scenarios

No functional behaviour is implemented in Inception, in either iteration. This iteration added no use case and dropped none: it corrected the diagram and the sequence of UC-001 that the two findings named.

| UC | Traces to | Volatility | This iteration | What was corrected |
|---|---|---|---|---|
| UC-001 | FR-001 | High | Specified — diagram and sequence corrected | Main flow; A1 completed pair today now shown in the activity diagram (Use-Case Model#F1); A2 network down at press time (AC-005); A3 clock-out never made (CON-001, CON-002). Candidate sequence carries no audit append on the ordinary press (Software Architecture Document#F1) |
| UC-007 | FR-007 | High | Specified — unchanged | Main flow; A1 empty AD job title or extension (R001); A2 LDAP unreachable; A3 no category / category filter |
| UC-009 | FR-009 | High | Specified — unchanged | Main flow; A1 clock-in without clock-out; A2 day with no clocking; A3 no worker category; A4 corrected or inserted clocking |
| UC-002, UC-003, UC-004, UC-005, UC-006, UC-008, UC-010, UC-011 | FR-002..FR-006, FR-008, FR-010, FR-011 | Low / Medium | Outlined — detailed in Elaboration E-1 | — |

Bound to later iterations, not to this one: AC-001, AC-002, AC-003 to Construction C-1 / C-2 and verified in Transition T-1; AC-004 to Transition T-1; AC-005 partly stated as SS-08 and specified in UC-001, its retry and duplicate-rejection path executed from Elaboration E-1 (Iteration Plan, Evaluation Criteria).

### Inception iteration 3 — use cases and scenarios

No functional behaviour is implemented in Inception, in any of its three iterations. This iteration added no use case and dropped none: every correction it made is inside the baseline iteration 1 established.

| UC | Traces to | Volatility | Inception I-3 | What this iteration changed for it |
|---|---|---|---|---|
| UC-001 | FR-001 | High | Specified — trace edge re-verified | Main flow; A1 completed pair today; A2 network down at press time (AC-005); A3 clock-out never made (CON-001, CON-002). The Realizes edge COMP-002 → UC-001 is reviewed against the corrected UC-001 and reads OK in the trace tree (Use-Case Model#F2). The use-case diagram title naming it drops the iteration stamp (Use-Case Model#F3) |
| UC-007 | FR-007 | High | Specified — unchanged | Main flow; A1 empty AD job title or extension (R001); A2 LDAP unreachable; A3 no category / category filter. Its sequence diagram title on the SAD drops the iteration stamp (Software Architecture Document#F4) |
| UC-009 | FR-009 | High | Specified — unchanged | Main flow; A1 clock-in without clock-out; A2 day with no clocking; A3 no worker category; A4 corrected or inserted clocking. Its sequence diagram title on the SAD drops the iteration stamp (Software Architecture Document#F4) |
| UC-002, UC-003, UC-004, UC-005, UC-006, UC-008, UC-010, UC-011 | FR-002..FR-006, FR-008, FR-010, FR-011 | Low / Medium | Outlined — detailed in Elaboration E-1 | — |

Bound to later iterations, not to this one: AC-001, AC-002, AC-003 to Construction C-1 / C-2 and verified in Transition T-1; AC-004 to Transition T-1; AC-005 partly stated as SS-08 and specified in UC-001, its retry and duplicate-rejection path executed from Elaboration E-1 (Iteration Plan, Evaluation Criteria). No acceptance criterion is verified by test in Inception, in any of its three iterations.

### Elaboration iteration 1 — use cases and scenarios

E-1 selected the three High-volatility use cases to prove the architecture on and detailed the other eight. It dropped none: eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011. **No use case is implemented or verified end to end by test this iteration** — the architecture was the object of the iteration, and its execution produced no result.

| UC | Traces to | Volatility | Elaboration E-1 | What the iteration delivered for it |
|---|---|---|---|---|
| UC-001 | FR-001 | High | Architecture baseline — designed, not executed | SEQ-001 and the design-level realization: the press, `RecordPressAsync`, the idempotency key, the AC-005 retry path, own current-month history. TC-001..TC-011 designed; **all Blocked** (Issues #4, #5, #8) |
| UC-007 | FR-007 | High | Architecture baseline — designed, not executed | SEQ-002: the read-through LDAP read over INT-009 and the category join. TC-012..TC-019 designed; **all Blocked** — the gateway is never bound over the wire (Issue #7) |
| UC-009 | FR-009 | High | Architecture baseline — designed, not executed | SEQ-003: the Madrid month window, the eight-column contract, the empty-vs-zero rule. TC-020..TC-032 designed; **all Blocked** — COMP-004 exists on no ref (Issue #6) |
| UC-002 | FR-002 | Low | Detailed | Main flow, alternatives A1..A4, activity diagram, SEQ-006. No Test Case this iteration |
| UC-003 | FR-003 | Low | Detailed | Main flow, alternatives A1..A4, activity diagram, SEQ-005. No Test Case this iteration |
| UC-004 | FR-004 | Low | Detailed | Main flow, alternatives A1..A4, activity diagram, SEQ-005. No Test Case this iteration |
| UC-005 | FR-005 | Low | Detailed | Main flow, alternatives A1..A3, activity diagram, SEQ-005. No Test Case this iteration |
| UC-006 | FR-006 | Medium | Detailed | Main flow, alternatives A1..A4, activity diagram, SEQ-005. No Test Case this iteration |
| UC-008 | FR-008 | Low | Detailed | Main flow, alternatives A1..A4, activity diagram, SEQ-007. No Test Case this iteration |
| UC-010 | FR-010 | Medium | Detailed | Main flow, alternatives A1..A4, activity diagram, SEQ-008. No Test Case this iteration |
| UC-011 | FR-011 | Medium | Detailed | Main flow, alternatives A1..A6, activity diagram, SEQ-004. No Test Case this iteration |

**Acceptance criteria — none verified, one partly specified.** AC-001, AC-002, AC-003 and AC-004 stay bound to Construction and Transition as the plan carried them. AC-005's mechanism is specified in SS-08 and UC-001 and resolved in the Design Model at CLS-011 and INT-001, and the iteration built the script and the store constraint that carry it — but the retry path and the duplicate rejection were never executed, so AC-005 is no closer to verification than its specification. That is variance E, not a plan change: no acceptance criterion was re-bound and none was waived.

### Elaboration iteration 2 — use cases and scenarios

E-2 selected the same three High-volatility use cases to prove the architecture on and designed the other eight against the refined baseline. It dropped none: eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011. **No use case is implemented or verified end to end by test this iteration** — the object of the iteration was the proof of the architecture, and that proof did not arrive.

The per-case verdicts and the evidence state each mechanism carries are the **Test Case artifact's** and the **Test Evaluation Summary's Test Summary section's** record; this table cites them and restates no verdict of its own.

| UC | Traces to | Volatility | Elaboration E-2 | What the iteration delivered for it |
|---|---|---|---|---|
| UC-001 | FR-001 | High | Architecture baseline — the mechanism is designed and the store half executed; the retry path has no Executed verdict | INT-001 `RecordPressAsync`, the idempotency key and the AC-005 retry path stand in the Design Model. The vehicle is held by Issue #15 and Issue #5 is open — the per-case verdict is the Test Case artifact's row for this use case |
| UC-007 | FR-007 | High | Architecture baseline — the mechanism is designed; the LDAP read has no Executed verdict | The read-through LDAP read over INT-009 and the category join. Issue #7 is open — the gateway is never bound over the wire; the per-case verdicts are the Test Case artifact's |
| UC-009 | FR-009 | High | Architecture baseline — the contract is designed; the export has no Executed verdict | The Madrid month window, the eight-column contract, the empty-vs-zero rule. Issue #6 is open and its vehicle is held by Issue #15; the per-case verdicts are the Test Case artifact's |
| UC-002 | FR-002 | Low | Designed against the baseline | Main flow, alternatives A1..A4. No Test Case this iteration |
| UC-003 | FR-003 | Low | Designed against the baseline — the audited publish path | R013's avoid stage landed: the audit row of a publish carries its subject (UC-003 traces from R013) |
| UC-004 | FR-004 | Low | Designed against the baseline | Main flow, alternatives A1..A4 |
| UC-005 | FR-005 | Low | Designed against the baseline | Main flow, alternatives A1..A3 |
| UC-006 | FR-006 | Medium | Designed against the baseline — the featured-at-most-one invariant (CON-003) | Main flow, alternatives A1..A4 |
| UC-008 | FR-008 | Low | Designed against the baseline — the audited category write | R013's avoid stage landed: the audit row of a category change carries `SubjectAdUserId` |
| UC-010 | FR-010 | Medium | Designed against the baseline | Main flow, alternatives A1..A4 |
| UC-011 | FR-011 | Medium | Designed against the baseline — the audited correction path | R013's avoid stage landed: the audit row of a correction carries `SubjectAdUserId` and `SubjectCalendarDate`, with previous value and reason |

**Acceptance criteria — none verified, one mechanism still unexecuted.** AC-001, AC-002, AC-003 and AC-004 stay bound to Construction and Transition as the plan carried them. AC-005's mechanism is designed and its store half is applied (Issue #4 closed `cr:complete`), but the retry path, the client timestamp and the duplicate rejection carry no Executed verdict — the evidence state is the Test Evaluation Summary's Test Summary section. No acceptance criterion was re-bound and none was waived.

**The three use cases the iteration exists to prove were the ones Issue #15 named.** The integration blocker records that its merge conflict holds exactly UC-001, UC-007 and UC-009 — the three architecturally significant use cases — which is why no executed result exists for any of them.

### Elaboration iteration 3 — use cases and scenarios

E-3 selected the same three High-volatility use cases to prove the architecture on and designed the other eight against the baseline. It dropped none: eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011. **No use case is implemented or verified end to end by test this iteration** — the object of the iteration was the proof of the architecture on the head of `main`, and the composed candidate ref that carries it did not merge (Issue #26).

The per-case verdicts and the evidence state each mechanism carries are the **Test Case artifact's** and the **Test Evaluation Summary's Test Summary section's** record; this table cites them and restates no verdict of its own.

| UC | Traces to | Volatility | Elaboration E-3 | What the iteration delivered for it |
|---|---|---|---|---|
| UC-001 | FR-001 | High | Architecture baseline — the mechanism is composed on the candidate ref and the store half executed; the retry path has no Executed verdict on the head | INT-001 `RecordPressAsync`, the idempotency key and the AC-005 retry path stand in the Design Model and are composed on PR #24. Issue #26 holds the merge, Issue #5 is open — the per-case verdict is the Test Case artifact's row for this use case |
| UC-007 | FR-007 | High | Architecture baseline — the mechanism is composed on the candidate ref; the LDAP read has no Executed verdict on the head | The read-through LDAP read over INT-009 and the category join, composed on PR #24. Issue #7 is open and Issue #26 holds the merge; the per-case verdicts are the Test Case artifact's |
| UC-009 | FR-009 | High | Architecture baseline — the contract is composed on the candidate ref; the export has no Executed verdict on the head | The Madrid month window, the eight-column contract, the empty-vs-zero rule, composed on PR #24. Issue #6 is open, Issue #27 carries the one failing case at the HR report page, Issue #26 holds the merge; the per-case verdicts are the Test Case artifact's |
| UC-002 | FR-002 | Low | Designed against the baseline — no change | Main flow, alternatives A1..A4. No Test Case this iteration |
| UC-003 | FR-003 | Low | Designed against the baseline — the audited publish path, no change | The audit row of a publish carries its subject (UC-003 traces from R013) |
| UC-004 | FR-004 | Low | Designed against the baseline — no change | Main flow, alternatives A1..A4 |
| UC-005 | FR-005 | Low | Designed against the baseline — no change | Main flow, alternatives A1..A3 |
| UC-006 | FR-006 | Medium | Designed against the baseline — the featured-at-most-one invariant (CON-003) | Main flow, alternatives A1..A4; Issue #17's assertions make the featured trigger fire |
| UC-008 | FR-008 | Low | Designed against the baseline — the audited category write, no change | The audit row of a category change carries `SubjectAdUserId`; the category CHECK is covered at the store |
| UC-010 | FR-010 | Medium | Designed against the baseline — no change | Main flow, alternatives A1..A4 |
| UC-011 | FR-011 | Medium | Designed against the baseline — the audited correction path | The audit row of a correction carries `SubjectAdUserId` and `SubjectCalendarDate`, with previous value and reason; the correction-path cases are in the Test Case artifact |

**Acceptance criteria — none verified, one mechanism composed and not exercised on the head.** AC-001, AC-002, AC-003 and AC-004 stay bound to Construction and Transition as the plan carried them. AC-005's mechanism is composed on the candidate ref PR #24 and the store half executed; the retry path, the client timestamp and the duplicate rejection carry no Executed verdict on the head — the evidence state is the Test Evaluation Summary's Test Summary section. No acceptance criterion was re-bound and none was waived.

**The three use cases the iteration exists to prove are the three the blocker holds.** The composition root blocker records that its merge holds exactly UC-001, UC-007 and UC-009 — the three architecturally significant use cases — which is why no executed result exists for any of them on the head of `main`.

```plantuml
@startuml
title Portal — Elaboration E-3: the three selected use cases, what ran, and what each awaits

skinparam classAttributeIconSize 0

class "UC-001 Clock In and Clock Out — FR-001" as UC1 {
  selected : yes — the architecture proof
  proved : the store half executed on the composed candidate ref
  awaits : the AC-005 client half — the harness Issue 5 names
  verdicts : owned by the Test Case artifact, not restated here
}

class "UC-007 Search Employee Directory — FR-007" as UC7 {
  selected : yes
  proved : the directory read is on the composed candidate ref
  awaits : the gateway bound to a stand-in over TCP — Issue 7
  verdicts : owned by the Test Case artifact, not restated here
}

class "UC-009 Export Monthly Clocking CSV — FR-009" as UC9 {
  selected : yes
  proved : the export contract is on the composed candidate ref
  awaits : Issue 6 on its verification row; Issue 27 — the one failing case
  verdicts : owned by the Test Case artifact, not restated here
}

class "UC-002 to UC-006, UC-008, UC-010, UC-011" as OTHERS {
  selected : no — designed against the baseline
  delivered : nothing built; the store invariants and audit rows
  that decide them are exercised where the mechanism is shared
  awaits : Construction C-2 and C-3
}

class "The one blocker" as BLOCK {
  issue : Issue 26 — critical, executor Implementer
  fact : PR 24 CHANGES REQUESTED on Implementation Model F7
  consequence : iteration/E3 carries no commit, so the three use cases
  have no executed result on the head of main
}

UC1 --> BLOCK
UC7 --> BLOCK
UC9 --> BLOCK

note bottom of BLOCK
  Eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011.
  No use case was added, cut, deferred or re-bound.
end note
@enduml
```

### Elaboration iteration 4 — use cases and scenarios

E-4 selected the same three High-volatility use cases to prove the architecture on and designed the other eight against the baseline. It dropped none: eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011. **No use case is implemented or verified end to end by test this iteration** — the object of the iteration was to compose the three mechanisms over one composition root and land them on the head, and the composition merged onto the iteration branch while the iteration-close pull request PR #33 (`iteration/E3` → `main`) is open.

The per-case verdicts and the evidence state each mechanism carries are the **Test Case artifact's** and the **Test Evaluation Summary's Test Summary section's** record; this table cites them and restates no verdict of its own.

| UC | Traces to | Volatility | Elaboration E-4 | What the iteration delivered for it |
|---|---|---|---|---|
| UC-001 | FR-001 | High | Architecture baseline — the mechanism is composed over one composition root and merged into `iteration/E3`; the AC-005 retry, the client timestamp and the duplicate rejection carry executed verdicts on that branch; no result on the head | INT-001 `RecordPressAsync`, the idempotency key and the AC-005 retry path stand in the Design Model and are composed over the composition root; the Node script harness executes `clocking-retry.js`; issues #5 and #35 carry what the harness still does not drive; the per-case verdicts are the Test Case artifact's |
| UC-007 | FR-007 | High | Architecture baseline — the mechanism is composed over one composition root and merged into `iteration/E3`; the LDAP read carries executed verdicts on that branch; no result on the head | The read-through LDAP read over INT-009 and the category join, composed over the composition root; Issue #7 is open on its linked pull request; the per-case verdicts are the Test Case artifact's |
| UC-009 | FR-009 | High | Architecture baseline — the mechanism is composed over one composition root and merged into `iteration/E3`; the CSV export carries executed verdicts on that branch; no result on the head | The Madrid month window, the eight-column contract, the empty-vs-zero rule, composed over the composition root; Issue #27 closed and TC-056 moved to Pass; Issue #34 carries TC-057's restatement; Issue #6 stands open on the store-side month read; the per-case verdicts are the Test Case artifact's |
| UC-002 | FR-002 | Low | Designed against the baseline — no change | Main flow, alternatives A1..A4. No Test Case this iteration |
| UC-003 | FR-003 | Low | Designed against the baseline — the audited publish path, no change | The audit row of a publish carries its subject (UC-003 traces from R013) |
| UC-004 | FR-004 | Low | Designed against the baseline — no change | Main flow, alternatives A1..A4 |
| UC-005 | FR-005 | Low | Designed against the baseline — no change | Main flow, alternatives A1..A3 |
| UC-006 | FR-006 | Medium | Designed against the baseline — the featured-at-most-one invariant (CON-003) | Main flow, alternatives A1..A4; Issue #17's assertions make the featured trigger fire |
| UC-008 | FR-008 | Low | Designed against the baseline — the audited category write, no change | The audit row of a category change carries `SubjectAdUserId`; the category CHECK is covered at the store |
| UC-010 | FR-010 | Medium | Designed against the baseline — no change | Main flow, alternatives A1..A4 |
| UC-011 | FR-011 | Medium | Designed against the baseline — the audited correction path | The audit row of a correction carries `SubjectAdUserId` and `SubjectCalendarDate`, with previous value and reason; the correction-path cases are in the Test Case artifact |

**Acceptance criteria — none verified, one mechanism executed on the iteration branch only.** AC-001, AC-002, AC-003 and AC-004 stay bound to Construction and Transition as the plan carried them. AC-005's mechanism is composed over one composition root and its client half is executed by the Node script harness at the merged iteration branch; its human-measured boundary and the three boundaries Issue #35 names are not, and no verdict exists on the head of `main` — the evidence state is the Test Evaluation Summary's Test Summary section. No acceptance criterion was re-bound and none was waived.

**The three use cases the iteration exists to prove are the three the merge holds.** The composition carries exactly UC-001, UC-007 and UC-009 — the three architecturally significant use cases — and the iteration-close pull request PR #33 that would put them on the head is open.

```plantuml
@startuml
title Portal — Elaboration E-4: the three selected use cases, what ran, and what each awaits

skinparam classAttributeIconSize 0

class "UC-001 Clock In and Clock Out — FR-001" as UC1 {
  selected : yes — the architecture proof
  proved : composed over one composition root and merged into iteration/E3
  awaits : the merge of PR 33 onto the head; Issues 5 and 35
  verdicts : owned by the Test Case artifact, not restated here
}

class "UC-007 Search Employee Directory — FR-007" as UC7 {
  selected : yes
  proved : the directory read is on the merged iteration branch
  awaits : the merge of PR 33; Issue 7 on its linked pull request
  verdicts : owned by the Test Case artifact, not restated here
}

class "UC-009 Export Monthly Clocking CSV — FR-009" as UC9 {
  selected : yes
  proved : the export contract is on the merged iteration branch, TC-056 to Pass
  awaits : the merge of PR 33; Issue 6 on the store-side month read; Issue 34
  verdicts : owned by the Test Case artifact, not restated here
}

class "UC-002 to UC-006, UC-008, UC-010, UC-011" as OTHERS {
  selected : no — designed against the baseline
  delivered : nothing built; the store invariants and audit rows
  that decide them are exercised where the mechanism is shared
  awaits : Construction C-2 and C-3
}

class "The one blocker" as BLOCK {
  issue : PR 33 — iteration/E3 to main — is open
  fact : the composition merged into iteration/E3 and not onto the head
  consequence : the head of main carries no architectural mechanism,
  so no executed result exists there
}

UC1 --> BLOCK
UC7 --> BLOCK
UC9 --> BLOCK

note bottom of BLOCK
  Eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011.
  No use case was added, cut, deferred or re-bound.
end note
@enduml
```

### Construction iteration 1 — use cases and scenarios

C-1 selected the three High-volatility use cases — UC-001, UC-007 and UC-009 — and built, integrated and tested them at the iteration ref. It dropped none: eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011. **The three selected use cases are implemented, integrated and tested end to end at `iteration/C1` (CI run 50816295162, e546217c) and are not on the head of `main`** — the iteration-close pull request `PR #39` is open on one build-structure remediation (variance Q).

The per-case verdicts and the evidence state each mechanism carries are the **Test Case artifact's** and the **Test Evaluation Summary's Test Summary section's** record; this table cites them and restates no verdict of its own.

| UC | Traces to | Volatility | Construction C-1 | What the iteration delivered for it |
|---|---|---|---|---|
| UC-001 Clock In and Clock Out | FR-001 | High | Implemented, integrated and tested at the iteration ref; not on the head | The clocking page with its Clock In / Clock Out button and current-month history, the page-level script (`clocking-retry.js`) executed by a Node 22 harness, the clocking POST answering 400 malformed, 401 SS-01, 409 CON-001 and 200 recorded, `ux_clocking_idempotency_key` and `ux_clocking_root` fired on the ephemeral PostgreSQL 18. Issue #19 keeps `trg_clocking_record_guard` unfired; Issues #35, #40 and #41 carry the AC-005 client boundaries and the Madrid month boundary |
| UC-007 Search Employee Directory | FR-007 | High | Implemented, integrated and tested at the iteration ref; not on the head | The directory page and its session-expired state, the LDAP gateway bound to the stand-in directory over TCP, the empty-attribute entry returning empty with no default invented, the category column and the category filter. Issues #15 and #28 carry the remaining unasserted boundaries |
| UC-009 Export Monthly Clocking CSV | FR-009 | High | Implemented, integrated and tested at the iteration ref; not on the head | The HR monthly export to the eight-column contract — Madrid `HH:mm`, two decimals from the recorded times, empty rather than zero, `Corrected` Y/N — the HR guard server-side on the export action, the report page refusing a malformed month reference inline. Issue #6 keeps the store-side month read unasserted; Issue #28 the DST transition day |
| UC-002, UC-003, UC-004, UC-005, UC-006 | FR-002..FR-006 | Low / Medium | Not this increment — Construction C-2 | Designed against the baseline; the news family and the featured-at-most-one invariant (CON-003) are C-2's |
| UC-008, UC-010, UC-011 | FR-008, FR-010, FR-011 | Low / Medium | Not this increment — Construction C-3 | Designed against the baseline — the audited category write, the HR oversight view and the audited correction path are C-3's |

**Acceptance criteria — none verified this iteration, and none re-bound.** AC-001, AC-002 and AC-003 have their use cases delivered and executed at the iteration ref and their acceptance condition is a human measurement on the corporate network (R010); AC-004 is a condition on 200 employees; AC-005's mechanism carries executed verdicts at the iteration ref and its 5-minute human-measured boundary stays bound to Transition T-1. No acceptance criterion was waived.

**The three use cases the iteration exists to deliver are the three the open pull request holds.** `PR #39` (`iteration/C1` → `main`) carries exactly UC-001, UC-007 and UC-009, and every other gate check on it is conformant — component boundaries, design mechanisms, no layer bypass, deployment view unchanged, productive code integrated. What holds the pull request is one file: the duplicate `github/workflows/ci.yml` (R015).

```plantuml
@startuml
title Portal — Construction C-1: the three selected use cases, what ran, and what each awaits

skinparam classAttributeIconSize 0

class "UC-001 Clock In and Clock Out — FR-001" as UC1 {
  delivered : the clocking page, the script, the press handler — at iteration/C1
  executed : the AC-005 retry path and the duplicate rejection, at the iteration ref
  awaits : the merge of PR 39 onto the head; Issues 19, 35, 40 and 41
  verdicts : owned by the Test Case artifact, not restated here
}

class "UC-007 Search Employee Directory — FR-007" as UC7 {
  delivered : the directory page, the gateway, the category join — at iteration/C1
  executed : the empty-attribute entry over the wire, at the iteration ref
  awaits : the merge of PR 39; Issues 15 and 28
  verdicts : owned by the Test Case artifact, not restated here
}

class "UC-009 Export Monthly Clocking CSV — FR-009" as UC9 {
  delivered : the eight-column export and the HR report page — at iteration/C1
  executed : the contract, the Madrid month window, empty-not-zero, Corrected Y/N
  awaits : the merge of PR 39; Issues 6 and 28
  verdicts : owned by the Test Case artifact, not restated here
}

class "UC-002 to UC-006, UC-008, UC-010, UC-011" as OTHERS {
  selected : no — designed against the baseline
  delivered : nothing built this iteration
  awaits : Construction C-2 and C-3
}

class "The one blocker" as BLOCK {
  pull request : PR 39 — iteration/C1 to main — is open
  gate verdict : changes requested on build structure, one remediation
  consequence : the head of main carries the E-4 composition only
}

UC1 --> BLOCK
UC7 --> BLOCK
UC9 --> BLOCK

note bottom of BLOCK
  Eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011.
  No use case was added, cut, deferred or re-bound.
end note
@enduml
```

### Construction iteration 2 — use cases and scenarios

C-2 was planned to build the news family — UC-002, UC-003, UC-004, UC-005 and UC-006 — on the head of `main`, carrying the C-1 convergence chain behind it. **It built none of the five, and it landed neither the merge nor the executed results the C-1 chain ordered** (variance T). The iteration dropped no use case and added none: eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011.

The per-case verdicts and the evidence state each mechanism carries are the **Test Case artifact's** and the **Test Evaluation Summary's Test Summary section's** record; this table cites them and restates no verdict of its own.

| UC | Traces to | Volatility | Construction C-2 | What the iteration delivered for it |
|---|---|---|---|---|
| UC-002 Read Internal News | FR-002 | Low | **Not built** — on no ref | No news component, no employee news view, no category filter over the four closed values (CON-021), no featured banner (CON-003). Issue #45, `priority:critical`, executor Implementer |
| UC-003 Publish News Item | FR-003 | Low | **Not built** — on no ref | COMP-005 News Service and the `news_item` repository are absent from `src/`; the audited publish path of NFR-003 has no implementation to audit. Issue #45 |
| UC-004 Edit Published News Item | FR-004 | Low | **Not built** — on no ref | The edit path and its audit row are on no ref. Issue #45 |
| UC-005 Unpublish News Item | FR-005 | Low | **Not built** — on no ref | The unpublish path, its hiding-never-deleting rule (CON-004) and its un-featuring of the featured item are on no ref. Issue #45 |
| UC-006 Feature News Item | FR-006 | Medium | **Not built** — on no ref | The manual featured flag and the at-most-one-featured invariant (CON-003) asserted at the store per `trg_news_item_featured_clear` are on no ref. Issue #45 |
| UC-001 Clock In and Clock Out | FR-001 | High | Carried from C-1; **not on the head** | Implemented, integrated and tested at `iteration/C1` (CI run 50843845889 at 766a61b2, success — a later head than the run first read, nothing having regressed on that movement); the increment is on the iteration branch and not on the head of `main`, because `PR #39` is open. Issue #44 holds the one remediation |
| UC-007 Search Employee Directory | FR-007 | High | Carried from C-1; **not on the head** | As UC-001 — the directory page, the gateway bound over TCP and the category join stand on `iteration/C1` and await the merge |
| UC-009 Export Monthly Clocking CSV | FR-009 | High | Carried from C-1; **not on the head** | As UC-001 — the eight-column export, the Madrid month window and the empty-never-zero rule stand on `iteration/C1` and await the merge |
| UC-008, UC-010, UC-011 | FR-008, FR-010, FR-011 | Low / Medium | Not this increment — Construction C-3 | Designed against the baseline; the category write, the HR oversight view and the audited correction path are C-3's |

**Acceptance criteria — none verified this iteration, and none re-bound.** AC-001, AC-002 and AC-003 have their use cases on the iteration branch and their acceptance condition is a human measurement on the corporate network (R010); AC-004 is a condition on 200 employees; AC-005's mechanism carries executed verdicts at the iteration ref and its human-measured boundary stays bound to Transition T-1. AC-002's increment — the news family — was not built, so the criterion is no closer to verification than its design. No acceptance criterion was waived and none was re-bound.

**The increment the iteration was planned to deliver is on no ref, and that is a fact of the SCM, not a judgement.** The Test Evaluation Summary's live read records `iteration/C2` carrying no CI run and no commit, and Issue #45 — approved by the CCB, `priority:critical`, executor Implementer — names what is absent: COMP-005 News Service (INT-004), COMP-009 Audit Trail (INT-008), the `news_item` and `audit_record` repositories, the employee news view and the HR news pages, and the news suite.

```plantuml
@startuml
title Portal — Construction C-2: the five news use cases, what ran, and what each awaits

skinparam classAttributeIconSize 0

package "The increment this iteration was planned to deliver — on no ref" as NEWS {
  class "UC-002 Read Internal News — FR-002" as UC2 {
    planned : employee news list, category filter over the
    four closed values (CON-021), featured banner (CON-003)
    delivered : nothing — on no ref
    awaits : Issue 45, critical, executor Implementer
  }
  class "UC-003 Publish News Item — FR-003" as UC3 {
    planned : HR publish with the audit row per NFR-003
    delivered : nothing — COMP-005 and the news_item
    repository are absent from src/
    awaits : Issue 45
  }
  class "UC-004 Edit Published News Item — FR-004" as UC4 {
    planned : the edit path audited exactly like publication
    delivered : nothing — on no ref
    awaits : Issue 45
  }
  class "UC-005 Unpublish News Item — FR-005" as UC5 {
    planned : hides and never deletes (CON-004); un-features
    the featured item and promotes no other
    delivered : nothing — on no ref
    awaits : Issue 45
  }
  class "UC-006 Feature News Item — FR-006" as UC6 {
    planned : the manual flag only; at-most-one-featured
    asserted at the store per trg_news_item_featured_clear
    delivered : nothing — on no ref
    awaits : Issue 45
  }
}

package "Carried from C-1 — on the iteration branch, not on the head" as CARRIED {
  class "UC-001, UC-007, UC-009 — FR-001, FR-007, FR-009" as OLD {
    delivered : implemented, integrated and tested at
    iteration/C1, CI run 50843845889 at 766a61b2, success
    awaits : PR 39 merged onto main — Issue 44 holds the one
    remediation, the deletion of the duplicate workflow file
    verdicts : owned by the Test Case artifact, not restated here
  }
}

class "UC-008, UC-010, UC-011 — Construction C-3" as NEXT {
  planned : the category write, the HR oversight view
  and the audited correction path
  delivered : designed against the baseline
}

NEWS --> OLD : the same PR chain
OLD --> NEXT : the next increment

note bottom of NEWS
  Eleven use cases stand, all eleven traced 1:1 to FR-001 to FR-011.
  No use case was added, cut, deferred or re-bound this iteration.
end note
@enduml
```

## Results Relative to Evaluation Criteria
One line per exit criterion the Iteration Plan carried for this iteration (EC-12..EC-19). A criterion is judged on its own evidence — the artifact section or observation named beside it. The four findings the LCO review recorded (Software Architecture Document#F1, #F2 — Major; Development Case#F1, Use-Case Model#F1 — Minor) are open in the findings ledger at this assessment; each is cited beside the line it bears on. Their closure is the Reviewer lens's act in the milestone review that follows, and the corrections they order are already in the artifacts.

| # | Exit criterion | Result | Evidence |
|---|---|---|---|
| EC-12 | Software Architecture Document#F1 corrected — no audit append on the ordinary clocking press path, the corrected path citing SS-03 as the audited-event authority; the append-only insert stays on the correction/insertion and news/category paths | Met | Software Architecture Document — Process View ("clocking press: one insert, no audit row", and the audited-event note); Use-Case View UC-001 sequence (note over CLK: no audit row on this path, SS-03 named as authority); Logical View dependency rules and the COMP-009 note ("its consumers are COMP-003, COMP-005 and COMP-007 only"). Software Architecture Document#F1 cited |
| EC-13 | Software Architecture Document#F2 corrected — NFR-002 and NFR-007 registered in the Traceability table, each on the row carrying its realization | Met | Software Architecture Document — Traceability: `COMP-011 \| NFR-002 \| Derives` and `COMP-012 \| NFR-007 \| Derives`; the trace tree now returns NFR-002 → COMP-011 and NFR-007 → COMP-012, neither requirement a NO TRACE entry. Software Architecture Document#F2 cited |
| EC-14 | Development Case#F1 corrected — the trigger-activation diagram embedded once and referenced from Disciplines and Intensity | Met | Development Case — Optional Artifact Triggers carries the one copy of the diagram; Disciplines and Intensity references it ("drawn once, in the diagram of § Optional Artifact Triggers") and embeds nothing. Development Case#F1 cited |
| EC-15 | Use-Case Model#F1 corrected — the UC-001 activity diagram shows alternative A1 and agrees with its flow text | Met | Use-Case Model — Use-Case Specifications, UC-001 activity diagram: the branch "Has a complete pair for today? (yes — A1)" refuses a new press under CON-001 and stores no clocking, matching the A1 text. Use-Case Model#F1 cited |
| EC-16 | R011 re-scored against what the SCM observes at the head of `main`; no risk recorded as retired without the artifact, result or observation that removes its cause | Met | `scm_get_build_status`: run 50524126436 on commit 33b0ec20 at the head of `main` — cancelled; the declared build of record is run 50516901981 on commit 0c1a5bab, success. Risk List — Risk Register R011 re-scored P=4, I=3, exposure 12, Significant, strategy avoid; Risk Classification states no risk is retired and none is |
| EC-17 | The roadmap carries the second Inception iteration and the gate that ordered it; the current plan is the current iteration's and the next plan is Elaboration E-1's; no work item carries a size in a unit this system does not measure; the one measured actual is recorded in both currencies, apart | Met | Iteration Plan — Plan and Milestones (Coarse Roadmap names I-2 and the withheld gate; Current Iteration Plan is I-2's 16 items with no size; Next Iteration Plan is E-1's). The I-1 actual — 8,301,832 tokens, agent 0:27:53, queue 0:00:00 — is carried apart and never summed; this assessment records the I-2 actual |
| EC-18 | No declared scope is cut or deferred, and no agent role is added to recover the withheld sanction | Met | Iteration Plan — Use Cases and Scenarios Addressed (eleven use cases, none dropped); Resources ("no role is added to recover the withheld sanction"; the same role profile as I-1). Risk List R004 and R012 mitigation rows state the same |
| EC-19 | The Iteration Assessment records the objectives met or missed against these exit criteria before the milestone review reads it | Met | this artifact, written before the LCO milestone review |

**One criterion carries a result that moved against the plan.** EC-16 was written when the head-of-main run was observed green (run 50516901981 on commit 0c1a5bab). The SCM now reports a cancelled run at the head (run 50524126436 on commit 33b0ec20): the criterion is met — R011 was re-scored against what the SCM observes — and the observation it records is a cancelled run, not a green one. The consequence is variance C (above), carried as R011 at Significant with the Integrator's Architecture Build stage of Elaboration E-1 as its avoid stage.

**No objective was missed and none slipped.** O4 — the corrected baseline in a state the stakeholder can confirm at the LCO gate — is not this iteration's to declare; the milestone review runs after this record.

### Inception iteration 1 exit criteria — results as recorded

| # | Exit criterion | Result | Evidence |
|---|---|---|---|
| EC-1 | Eleven use cases baselined, each tracing 1:1 to a declared requirement FR-001..FR-011 | Met | Use-Case Model — Use-Case Survey and Traceability table, rows UC-001..UC-011 |
| EC-2 | Every cross-cutting mechanism the use cases depend on is stated once, outside the use-case boundary | Met | Supplementary Specification — SS-01..SS-11; its include diagram shows every use case including the mechanism it depends on |
| EC-3 | Every risk carries probability, impact, the magnitude band of its exposure, a strategy, and a mitigation and contingency where accepted | Met | Risk List — Risk Register R001..R011; Risk Mitigation and Contingency R001..R011 |
| EC-4 | No High or Significant risk is accepted without the stakeholder's grant; each names the class of the recorded pre-granted policy it falls in | Met | Risk List — Risk Classification, grant instrument of STK-001; R001, R003, R004, R007, R010 name their class; R011 is Significant and avoided, not accepted |
| EC-5 | The coarse roadmap carries the milestone sequence, iteration boundaries and the agent role profile; the current and next plans are fine-grained and carry no size in a unit this system does not measure | Met | Iteration Plan — Plan and Milestones (Coarse Roadmap, Current Iteration Plan, Next Iteration Plan), Resources |
| EC-6 | No spend figure appears before a phase has closed; the two currencies are reported apart and never summed; no calendar date is projected | Met | Iteration Plan — both gantt diagrams are unanchored and state no duration; Risk List R004, R007. This assessment is the first place a measured figure appears |
| EC-7 | The candidate architecture is named inside the recorded version policy | Met | Software Architecture Document — Technology baseline (pinned), Logical View, COMP-001..COMP-011, ADR-001..ADR-008 |
| EC-8 | The build environment runs and produces the executable build; the CI holds no credential and never deploys | Met — variance A carried; the observation at the head has since moved | `scm_get_build_status`: the declared run 50516901981 on commit 0c1a5bab is success; the head-of-main run 50524126436 on commit 33b0ec20 is cancelled, carried as R011 (variance C above). CI holds no credential and never deploys (CON-015) |
| EC-9 | The process, contribution, deployment and branching rules are recorded | Met | Development Case (classification, optional triggers, version policy, tool references); `docs/CONTRIBUTING.md`, `docs/DEPLOYMENT_STRATEGY.md`, `docs/BRANCHING_STRATEGY.md` |
| EC-10 | The Iteration Assessment records objectives met or missed against EC-1..EC-9 before the milestone review reads it | Met | this artifact, written before the review |
| EC-11 | Every OPTIONAL artifact whose trigger did not fire is omitted, and none is produced | Met | `get_optional_artifact_triggers` — six catalog entries, all `fired = false`, re-read this iteration; the artifact list carries none of the six |

**Phase objectives, summarised, iteration 1.** Four planned, four addressed; three met outright, one (Establish Feasibility) met with EC-8 carrying variance A. No objective was missed and none slipped.

**EC-8's variance was closed by observation, not waived — and the observation has changed.** The cancelled run at the head was recorded as partial rather than met and registered as R011; the SCM then observed run 50516901981 green at the head of `main` and R011 was re-scored on it. At this iteration's close the head carries commit 33b0ec20 and its run 50524126436 is cancelled — R011 is re-scored upward on that observation (Risk List) and the avoid stage is unchanged.

### Inception iteration 3 — results relative to evaluation criteria

One line per exit criterion the Iteration Plan carried for this iteration (EC-20..EC-28). A criterion is judged on its own evidence — the artifact section or observation named beside it. The findings the LCO re-review recorded stand open in the findings ledger at this assessment; each is cited beside the line it bears on, and its closure is the Reviewer lens's act in the review that follows.

| # | Exit criterion | Result | Evidence |
|---|---|---|---|
| EC-20 | Use-Case Model#F2 resolved — the edge COMP-002 → UC-001 is reviewed against the corrected UC-001 and reads OK in the trace tree | Met | Trace tree under UC-001: `COMP-002 (Logical/Component) [Realizes]` with no SUSPECT marker. Use-Case Model#F2 cited |
| EC-21 | Vision#F1 and Use-Case Model#F3 corrected — the Product Overview and use-case diagram titles drop the iteration stamp | Met | Vision — Product Overview, diagram title "Portal — system boundary, actors and use cases"; Use-Case Model — Use-Case Diagram, title "Portal — Use-Case Model (system boundary, actors, use cases)". Vision#F1, Use-Case Model#F3 cited |
| EC-22 | Software Architecture Document#F4 corrected — the UC-007 sequence, UC-009 sequence and Data view titles drop the iteration stamp | Met | Software Architecture Document — Use-Case View titles "UC-007 Search Employee Directory — candidate architecture exercised (Use-Case view)" and "UC-009 Export Monthly Clocking CSV — candidate architecture exercised (Use-Case view)"; Data View title "Portal — Data view: the record families the portal owns". Software Architecture Document#F4 cited |
| EC-23 | Risk List#F1 corrected — the Risk Classification cites the risk-magnitude scale of the IARI baseline and carries no pointer to a section the Development Case does not have | Met | Risk List — Risk Classification, opening line: scored on the risk-magnitude scale of the IARI baseline, probability 1–5 and impact 1–5, magnitude the band the exposure falls in; no Development Case section pointer. Risk List#F1 cited |
| EC-24 | Test Evaluation Summary#F1 and #F2 corrected — Document Control and the Test Summary build rows refreshed from the SCM, and the enumeration reads the twelve components COMP-001..COMP-012 | Met | Test Evaluation Summary — Document Control "Draft — Inception iteration 3"; Test Summary build rows read from the SCM this iteration (declared run 50516901981 at 0c1a5bab; latest main run 50524225789 at ab5379b); Test Scope: "the twelve components COMP-001..COMP-012", COMP-012 carried as inspection of the record. The observation of record has since moved again — variance D. Test Evaluation Summary#F1, #F2 cited |
| EC-25 | R011 re-read against the build state the SCM observes now; no risk retired without the artifact, result or observation that removes its cause | Met | `scm_get_build_status`: declared build of record run 50516901981 at 0c1a5bab, success; latest main-branch run 50531663753 at commit 47818c55, success, completed 2026-12-19 19:47:26Z. Risk List — R011 Moderate (P2 × I3 = 6), strategy avoid, avoid stage unchanged; no risk retired |
| EC-26 | The roadmap carries the third Inception iteration and the gate that ordered it; the current plan is this iteration's and the next plan is Elaboration E-1's; no work item carries a size in a unit this system does not measure; the measured actuals are recorded in both currencies, apart | Met | Iteration Plan — Plan and Milestones (Coarse Roadmap names I-3 and the withheld gate; Current Iteration Plan is I-3's 16 items with no size; Next Iteration Plan is E-1's); the I-1 and I-2 actuals are carried apart from queue time and never summed |
| EC-27 | No declared scope is cut or deferred, and no agent role is added to recover the withheld sanction | Met | Iteration Plan — Use Cases and Scenarios Addressed (eleven use cases, none dropped); Resources ("no role is added to recover the withheld sanction"; the same role profile as I-1 and I-2) |
| EC-28 | The Iteration Assessment records the objectives met or missed against these exit criteria before the milestone review reads it | Met | this artifact, written before the LCO milestone review |

**One criterion's evidence moved after it was recorded.** EC-24 was written against the build observation the Test Evaluation Summary carries (latest main run 50524225789 at ab5379b); the SCM now reports run 50531663753 at commit 47818c55, success. The criterion is met — the surface was refreshed from the SCM — and the consequence is variance D, carried as R011 at Moderate with the Integrator's Architecture Build stage of Elaboration E-1 as its avoid stage.

**No objective was missed and none slipped.** O5 — the corrected baseline in a state the stakeholder can confirm at the LCO gate — is not this iteration's to declare; the milestone review runs after this record.

### Elaboration iteration 1 — results relative to evaluation criteria

One line per exit criterion the Iteration Plan carried for this iteration (EC-29..EC-38). A criterion is judged on its own evidence — the artifact section or observation named beside it. The findings open at this assessment are cited beside the line they bear on; their closure is the recording lens's act in the milestone review that follows this record.

| # | Exit criterion | Result | Evidence |
|---|---|---|---|
| EC-29 | The architecture is baselined and proven on UC-001, UC-007, UC-009 — the three realizations hold in the Design Model and the SAD carries the baseline, with the `COMP-001 → NFR-006 Derives` edge registered | Met | Design Model — Use-Case Realizations SEQ-001, SEQ-002, SEQ-003 and the resolution table to design-class operations; Software Architecture Document — Logical View, Use-Case View, Traceability; the trace graph returns `NFR-006 --[Derives]--> COMP-001`. `COMP-001`'s Derives row now reads `NFR-001, NFR-006, NFR-008, NFR-009, CON-012, CON-019, R006`. Software Architecture Document#F5 cited |
| EC-30 | The executable architecture is in `src/` and the Integrator's Architecture Build establishes a successful run of `.github/workflows/ci.yml` at the then-head of `main` — R011's avoid stage executed | **Not met — variance F** | `scm_get_build_status(main)`: run 50531663753 at commit 47818c55, success — carrying the web scaffold only. The three mechanisms exist on `feature/E1-R006`, `feature/E1-R008`, `feature/E1-R001`, each in REQUEST CHANGES (Implementation Model#F1..#F5). R011's avoid stage did not execute; the Risk List's R011 row moves it to Elaboration E-2 |
| EC-31 | Architecture Test Execution produces the first executed results against the CON-017 stand-ins — the AC-005 retry and duplicate-rejection path, the empty AD attribute path, the CSV export contract — and the Test Evaluation Summary records them | **Not met — variance E** | Test Case § Architecture Test Execution Findings: 46 of 46 Blocked, no Pass, no Fail, no result recorded against any build. Issues #4, #5, #6, #7, #8, all approved as Change Requests. Test Evaluation Summary records the observed evidence state |
| EC-32 | The physical schema TBL-001..TBL-004 is stated inside the Design Model (design classes, interfaces, invariants, column-level design, indexes, triggers, privileges) and the navigation map binds every state to its boundary class, interface operation and guard | Met | Design Model — Physical schema (TBL-001..TBL-004, indexes, `trg_clocking_record_guard`, `trg_news_item_featured_clear`, the privileges table, the baseline migration); Index strategy; Boundary Classes and Navigation Map plus the state-to-boundary-class verification table |
| EC-33 | R013 is avoided — CLS-025 AuditRecord, the AuditEntry command and INT-008 carry the subject columns so an audit row attributes a change to its news item, worker or day; R013 is re-read against the Design Model | **Not met — variance G** | TBL-004 carries `subject_news_item_id`, `subject_ad_user_id`, `subject_calendar_date` under `ck_audit_subject`, but CLS-025 and the AuditEntry command carry none of the three and INT-008 `AppendAsync(entry, tx)` requires none. R013 stays open at Significant, strategy `avoid`, its stage moved to Elaboration E-2 (Risk List) |
| EC-34 | The eight outlined use cases are detailed, the NFR thresholds fixed in the Supplementary Specification, and the screen storyboards drawn against the CON-019 design — no screen for an excluded capability | Met | Use-Case Model — Use-Case Specifications: UC-002..UC-006, UC-008, UC-010, UC-011 each carry main flow, alternatives, a diagram; Interaction storyboards (screen inventory, navigation topology, wireframes) and the acceptance-criteria table. Supplementary Specification — Usability, Reliability, Performance, Supportability thresholds. The `Absence of screens` UI pattern names the seven screens that do not exist |
| EC-35 | The risk register is re-read against what Elaboration E-1 proved — no risk retired without the artifact, test result or observation that removes its cause; R001, R006, R008, R009 re-read against the executable architecture and the first executed results | Met | Risk List — Risk Classification, Risk Register, Risk Mitigation and Contingency: thirteen re-read, none retired; R001, R006, R008 re-read against the branches and their five Major findings; R009 re-read unchanged. The first executed results the criterion names do not exist, which is why those risks stay open |
| EC-36 | The Code Reviewer's findings are recorded against the mechanisms the Implementer built, and the Software Architect's Architecture Baseline Gate accepts the architecture build or raises a departure as a Change Request | Partly met | First half met: Review Record § Code Reviewer lens carries Implementation Model#F1..#F5, three design-divergence Majors, one untested-delivery Major, each with remediation, PR #1..#3 in REQUEST CHANGES. Second half not evidenced: no verdict of the Architecture Baseline Gate on an architecture build is recorded, and no architecture build exists on the head for it to accept. The five Change Requests in the ledger are the defects the Tester raised, not a departure the Software Architect raised |
| EC-37 | The roadmap carries Elaboration E-1 as the current plan and E-2 as the next; no work item carries a size in a unit this system does not measure; the measured Inception actual is the forecast base in both currencies, apart; no declared scope is cut or deferred and no agent role is added | Met | Iteration Plan — Plan and Milestones (Coarse Roadmap, Current Iteration Plan E-1, Next Iteration Plan E-2), Resources. No work item carries hours, days, weeks or person-anything. The measured Inception actual — 21,539,828 tokens, 1.2 h agent time, 60 min queue — is carried apart and never summed. Use Cases and Scenarios Addressed: eleven use cases, none dropped; Resources: no role added |
| EC-38 | The Iteration Assessment records the objectives met or missed against these exit criteria before the milestone review reads it | Met | this record, written before the LCA milestone review |

**Six met, one partly met, three not met.** No criterion was waived, reworded or deferred out of the iteration without a recorded variance: EC-30, EC-31 and EC-33 carry into Elaboration E-2 with their wording intact, and each has the adjustment recorded against it above.

**On EC-35 — a criterion judged on the evidence that exists.** EC-35 asks that the register be re-read against the executable architecture and the first executed results. The register was re-read against everything the iteration produced, and it names, per risk, what is missing rather than treating the absence as a pass. The criterion is met in what it asks of the Project Manager; the evidence it assumes does not exist, and that gap is variance E.

### Elaboration iteration 1 — exit criteria verdict

```plantuml
@startuml
title Portal — Elaboration E-1 exit criteria: verdict per criterion and the evidence that decides it

skinparam classAttributeIconSize 0

package "Met — 6" {
  class "EC-29 — the baseline carried\nSEQ-001, SEQ-002, SEQ-003 hold in the Design Model;\nCOMP-001 to NFR-006 Derives registered in the trace graph" as E29
  class "EC-32 — physical schema and navigation map\nTBL-001..TBL-004 with indexes, triggers, privileges;\nevery state bound to its class, operation and guard" as E32
  class "EC-34 — requirements detailed\nUC-002..UC-006, UC-008, UC-010, UC-011 with flows and alternatives;\nNFR thresholds fixed; storyboards against the CON-019 design" as E34
  class "EC-35 — register re-read\nall thirteen re-read against the branches and the five Majors;\nnone retired" as E35
  class "EC-37 — the plan\nE-1 current, E-2 next; no work item sized; the Inception actual\nas base in both currencies, apart; no scope cut; no role added" as E37
  class "EC-38 — this record\nwritten before the LCA milestone review reads it" as E38
}

package "Partly met — 1" {
  class "EC-36 — findings recorded, no gate verdict\nthe Code Reviewer's five Majors are recorded against\nImplementation Model F1..F5; no acceptance of the\narchitecture build is recorded" as E36
}

package "Not met — 3" {
  class "EC-30 — executable architecture\nThe three mechanisms sit on three unmerged branches\nin REQUEST CHANGES; the head of main carries the scaffold only;\nthe avoid stage of R011 did not execute" as E30
  class "EC-31 — first executed results\n46 Test Cases, every one Blocked; Issues 4..8" as E31
  class "EC-33 — R013 avoided\nTBL-004 carries the three subject columns and ck_audit_subject;\nCLS-025 and AuditEntry carry none, INT-008 requires none" as E33
}

note bottom of E31
  No Pass and no Fail is recorded: no mechanism under test was exercised.
  A green run on a feature branch is not a test result.
end note
note bottom of E30
  The LCA milestone is the milestone review's and the stakeholder's to declare.
  This record states the verdict on each criterion the plan carried.
end note
note bottom of E36
  EC-36 asks for two things: the findings recorded, and a gate verdict.
  The first is evidenced; the second is not recorded anywhere read.
end note
@enduml
```

### Elaboration iteration 2 — results relative to evaluation criteria

One line per exit criterion the Iteration Plan carried for this iteration (EC-30, EC-31, EC-33, EC-36, EC-39..EC-47). A criterion is judged on its own evidence — the artifact section or observation named beside it. Where a criterion turns on the executed evidence state or on a per-case verdict, this record cites the owner of that fact — the Test Evaluation Summary's Test Summary section and the Test Case artifact — and restates no count of its own. The findings open at this assessment are cited beside the line they bear on; their closure is the recording lens's act in the milestone review that follows this record.

| # | Exit criterion | Result | Evidence |
|---|---|---|---|
| EC-30 | The executable architecture is in `src/` and the Integrator's Architecture Build establishes a successful run of `.github/workflows/ci.yml` at the then-head of `main` — R011's avoid stage executed | **Not met — variance J** | Issue #15 holds the three architectural mechanism vehicles on the shared composition root `src/Portal.Web/Program.cs`, naming the three subsystems they carry — UC-001, UC-007 and UC-009 — so the three sit on unmerged branches. The build observation this criterion turns on is the Risk List's R011 row, the observation's owner, and it is cited there, not restated here. R011's avoid stage did not execute |
| EC-31 | Architecture Test Execution produces the first executed results against the CON-017 stand-ins — the AC-005 retry and duplicate-rejection path, the empty AD attribute path, the CSV export contract — and the Test Evaluation Summary records them in its Test Summary section | **Partly met** | The store half of the suite is executed and the three named paths are not: the per-case verdicts are the Test Case artifact's record and the executed evidence state is the Test Evaluation Summary's Test Summary section, both owners of the fact and neither restated here. The AC-005 retry, the LDAP read over the wire and the CSV export contract each carry no Executed verdict; Issues #5, #6 and #7 are open, all held by Issue #15 |
| EC-33 | R013 is avoided — CLS-025 AuditRecord, the AuditEntry command and INT-008 carry the subject columns so an audit row attributes a change to its news item, worker or day; R013 is re-read against the Design Model | **Met** | Design Model — Design Packages and Classes: CLS-025 AuditRecord and the AuditEntry command carry `SubjectNewsItemId : long?`, `SubjectAdUserId : string?` and `SubjectCalendarDate : DateOnly?`; INT-008 `AppendAsync` requires the subject of the event per `ck_audit_subject`; `AuditTrailWriter.ValidateSubject` holds the same rule. Risk List — R013 retired on that section |
| EC-36 | The Code Reviewer's findings are recorded against the mechanisms the Implementer built, and the Software Architect's Architecture Baseline Gate accepts the architecture build or raises a departure as a Change Request | **Met** | Both halves are evidenced. First: the Code Reviewer's iteration 2 record on the Implementation Model is Implementation Model#F6, a contained Minor, and the five Majors Implementation Model#F1..#F5 carry no open record. Second: the Software Architecture Document — the artifact that declares the Architecture Baseline Gate's verdict — records the verdict accepted, architectural conformance on `PR #16`, the Elaboration E-2 close vehicle whose CI-green head is the architecture build the gate rendered on; no departure was raised as a Change Request on it (Change Request ledger, closure table — every CR closes on its own verification row, none on PR #16) |
| EC-39 | The five Code Reviewer Major findings on the Implementation Model are reworked — no dead code, no parallel store contract, no unowned write path — and re-reviewed to acceptance | **Met** | `read_artifact_findings`: Implementation Model#F1..#F5 carry no open record; the Code Reviewer's iteration 2 record on the Implementation Model is F6 (Minor, `ReportModel.DefaultMonth` does not validate `Year`) |
| EC-40 | The five approved change requests are closed on the evidence their Verification rows name: #4 the migration applies in one transaction on a fresh PostgreSQL 18; #8 the CI provisions the PostgreSQL 18 container, the stand-in directory and the page-script runtime; #5 `clocking-retry.js` executed by a harness; #7 the gateway binds to the stand-in directory over TCP; #6 COMP-004 built to the FR-009 contract | **Partly met** | Change Request § Decisions and Status, with its closure table: **#4 closed `cr:complete`** on its verification row; **#5, #6, #7 and #8 left open** on theirs — the three approved vehicles are held by Issue #15, with no merged PR linking any of them. The executed evidence state each criterion turns on is the Test Evaluation Summary's Test Summary section, cited and not restated here |
| EC-41 | R014 is re-read after the merge — the three architectural mechanism branches merged in the order the register names, the merged head compiling and behaving as each branch did alone | **Not met — variance J** | R014 **materialised**: Issue #15 holds the three approved vehicles on one composition root. The merge did not happen, so no re-read after it is possible; R014 re-scored High (P4 × I4 = 16) |
| EC-42 | No Test Case is Blocked for want of a CI service or a stand-in; every one of the three architecturally significant paths carries an Executed result — a Pass or a Fail, never a Blocked verdict standing in for execution | **Not met — variance J** | The wire, script and export paths carry no Executed verdict — the per-case verdicts are the Test Case artifact's record, which owns them and is not restated here. The store half of the suite is executed; the CI now provisions what that half needs (Issue #4 closed) and Issues #7, #17 and #19 are open, so no case reaches Executed on the three named paths |
| EC-43 | Every change request the iteration raised is dispositioned by the Change Control Manager; none is deferred and none rejected without a recorded reason | **Met** | Change Request § Decisions and Status: **#15, #17, #18, #19, #20 approved** with an executor named (Implementer ×3, Tester ×4, Integrator); **#4 closed `cr:complete`**; **#5, #6, #7, #8 left open** with the reason recorded. None deferred, none rejected |
| EC-44 | The roadmaps carry Elaboration E-2 as the current plan and Construction C-1 as the next; the Construction schedule is baselined in the Coarse Roadmap; no work item carries a size in a unit this system does not measure; no Elaboration phase actual is quoted because the phase has not closed, and the forecast base is the closed Inception actual in both currencies, apart; no declared scope is cut or deferred and no agent role is added | **Met** | Iteration Plan — Plan and Milestones (Coarse Roadmap carries the Construction schedule; Current Iteration Plan is E-2's 26 items with no size; Next Iteration Plan is C-1's), Resources (role profile; "no role is added to shorten a phase"). No work item carries hours, days, weeks or person-anything. The measured Inception actual — 21,539,828 tokens, 1.2 h agent time, 60 min queue — is the only base, carried apart and never summed. The quoted per-iteration figure finding is corrected (Iteration Plan#F2) |
| EC-45 | The risk register is re-read against what E-2 proved — no risk retired without the artifact, test result or observation that removes its cause; R001, R006, R007, R008, R009, R011, R012, R013 and R014 re-read on the evidence the iteration produced | **Met** | Risk List re-read at this assessment: **R013 retired** on the Design Model's Design Packages and Classes section; **R014 re-scored High** on its materialisation as Issue #15; R011, R001, R006, R008, R009, R010 and R012 re-read with their evidence state recorded; no further risk retired |
| EC-46 | The Iteration Assessment records the objectives met or missed against these exit criteria before the milestone review reads it | **Met** | this record, written before the LCA milestone review |
| EC-47 | The LCA milestone review has inspected every artifact its work order names, and the stakeholder is asked at Gate B once, by the Management Reviewer, after a satisfactory review | **Follows this record** | The LCA milestone review and Gate B follow this assessment; the findings open now are recorded in Rework Required below |

**Seven met, two partly met, three not met, one follows this record.** No criterion was waived, reworded or deferred: EC-30, EC-31, EC-40, EC-41 and EC-42 carry into the next Elaboration iteration with their wording intact, and each has the adjustment recorded against it (variance J).

**The three unmet criteria and the two partly met share one cause and it is not five defects.** EC-30, EC-31, EC-40, EC-41 and EC-42 all turn on the three architectural mechanism branches being merged onto one line. The Integrator's merge attempt recorded Issue #15 — three branches rewriting `src/Portal.Web/Program.cs`; the CCB approved it with the Implementer as executor and `priority:critical`. Nothing in the unmet list is a scope gap, a design gap in the audit chain, or a role left idle: the audit subject stage that was E-1's variance G has landed (EC-33), the five Code Reviewer Majors are closed (EC-39), and the Architecture Baseline Gate's verdict is recorded on the architecture build the E-2 close vehicle carried (EC-36).

**On EC-45 — one risk retired, on the section that removes its cause.** R013 named a class and a contract carrying no subject attribute. The Design Model's Design Packages and Classes section now carries the three attributes on CLS-025 and `AuditEntry`, and makes INT-008 require them per event. A failure of TC-040 against the implementation would be a defect raised in the SCM issue tracker, not a reopening of the risk.

```plantuml
@startuml
title Portal — Elaboration iteration 2 exit criteria: verdict per criterion and the evidence that decides it

skinparam classAttributeIconSize 0

package "Met — 7" {
  class "EC-33 — R013 avoided\nCLS-025 AuditRecord, the AuditEntry command and INT-008\ncarry SubjectNewsItemId, SubjectAdUserId, SubjectCalendarDate\nper ck_audit_subject" as E33
  class "EC-36 — the Architecture Baseline Gate verdict\nrecorded in the Software Architecture Document: accepted —\narchitectural conformance on PR #16, the E-2 close vehicle;\nno departure raised as a Change Request" as E36
  class "EC-39 — the five Code Reviewer Majors closed\nImplementation Model F1..F5 no longer open\nthe Code Reviewer iteration 2 record is Implementation Model F6" as E39
  class "EC-43 — every change request dispositioned\nCCB: 15, 17, 18, 19, 20 approved with an executor\n4 closed complete, 5, 6, 7, 8 left open with a reason" as E43
  class "EC-44 — the plan\nE-2 current, C-1 next, Construction schedule baselined\nno work item sized, the Inception actual the only base" as E44
  class "EC-45 — the register re-read\nR013 retired on the Design Model section\nR014 re-scored High, no further risk retired" as E45
  class "EC-46 — this record\nwritten before the LCA milestone review reads it" as E46
}

package "Partly met — 2" {
  class "EC-31 — first executed results\nthe store half executed; the three named paths —\nAC-005 retry, LDAP wire, CSV export — carry no Executed verdict,\nheld by Issue #15; verdicts owned by the Test Case artifact" as E31
  class "EC-40 — the five change requests closed\n4 closed on its verification row; 5, 6, 7 and 8 open on theirs —\nthe three approved vehicles held by Issue #15" as E40
}

package "Not met — 3" {
  class "EC-30 — executable architecture on the head\nIssue 15 holds PRs 10, 12 and 13 on the shared composition root\nsrc/Portal.Web/Program.cs; the build observation is the\nRisk List R011 row's" as E30
  class "EC-41 — R014 re-read after the merge\nR014 materialised, the branches have not merged" as E41
  class "EC-42 — an executed result per path\nthe wire, script and export paths carry no Executed verdict —\nthe per-case verdicts are the Test Case artifact's" as E42
}

note bottom of E30
  Each bar is one criterion, judged on the evidence named beside it.
  EC-47, the LCA milestone review and Gate B, follows this record.
end note
@enduml
```

### Elaboration iteration 3 — results relative to evaluation criteria

One line per exit criterion the Iteration Plan carried for this iteration (EC-30, EC-31, EC-36, EC-40, EC-41, EC-42, EC-48..EC-53). A criterion is judged on its own evidence — the artifact section or observation named beside it. Where a criterion turns on a per-case verdict or on the executed evidence state, this record cites its owner — the Test Case artifact's Test Scope and Architecture Test Execution Findings, and the Test Evaluation Summary's Test Summary section — and restates no count of its own. The findings the ledger carries at this assessment are cited beside the line they bear on; their closure is the recording lens's act in the milestone review that follows this record.

| # | Exit criterion | Result | Evidence |
|---|---|---|---|
| EC-30 | The executable architecture is in `src/` and the Integrator's Architecture Build establishes a successful run of `.github/workflows/ci.yml` at the then-head of `main` — R011's avoid stage executed | **Not met — variance M** | Issue #26 records that `iteration/E3` carries no commit and holds PR #24 CHANGES REQUESTED on Implementation Model#F7, so the composed mechanisms are not on the head of `main`. The build observation this criterion turns on is the Risk List's R011 row, which owns it and is not restated here. R011's avoid stage did not execute |
| EC-31 | Architecture Test Execution produces the first executed results against the CON-017 stand-ins — the AC-005 retry and duplicate-rejection path, the empty AD attribute path, the CSV export contract — and the Test Evaluation Summary records them in its Test Summary section | **Partly met** | An Architecture Test Execution ran this iteration and its verdicts are the Test Case artifact's record — read at CI run 50650173709 on the composed candidate ref at e94517a2 and, for the store cases, at run 50634013952 on the head of `main` at 4734ab45. The three named paths do not all carry an Executed verdict: the client half of the AC-005 retry awaits the harness Issue #5 names, the empty AD attribute path turns on Issue #7, the CSV export contract on Issue #6, and Issue #28 records twelve designed boundaries with no executed assertion at the composed candidate ref |
| EC-36 | The Code Reviewer's findings are recorded against the mechanisms the Implementer built, and the Software Architect's Architecture Baseline Gate accepts the architecture build or raises a departure as a Change Request | **Not met** | First half met: the Code Reviewer's record on PR #24 is Implementation Model#F7 (Major, design-divergence — the clocking POST mapped inline in `Program.cs`), #F8 and #9 (Minor) and #F6 (Minor, persisting on the UC-009 vehicle). Second half not met: no merged architecture build exists for the gate to accept, and no verdict on one is recorded — the E-2 verdict on `PR #16` stands as its own record of another build |
| EC-40 | The five approved change requests are closed on the evidence their Verification rows name: #4 the migration applies in one transaction on a fresh PostgreSQL 18; #8 the CI provisions the PostgreSQL 18 container, the stand-in directory and the page-script runtime; #5 `clocking-retry.js` executed by a harness; #7 the gateway binds to the stand-in directory over TCP; #6 COMP-004 built to the FR-009 contract | **Not met** | Change Request § Decisions and Status and its closure table: **#4 closed `cr:complete`** in the previous iteration; **#5, #6, #7 and #8 left open** on their verification criterion, and #17, #19 and #20 left open, with none merged PR to close them. #26, #27 and #28 are approved this turn with an executor named and are left open as the executor's next work |
| EC-41 | R014 is re-read after the merge — the three architectural mechanism branches merged in the order the register names, the merged head compiling and behaving as each branch did alone | **Not met — variance M** | R014 did not resolve: the three approved vehicles are composed on the candidate ref PR #24, which is held CHANGES REQUESTED by Issue #26 and is not merged. No merge happened, so no re-read after it is possible — R014 is re-scored on that observation in the Risk List |
| EC-42 | No Test Case is Blocked for want of a CI service or a stand-in; every one of the three architecturally significant paths carries an Executed result — a Pass or a Fail, never a Blocked verdict standing in for execution | **Not met — variance M** | The wire, script and export paths carry no Executed verdict — the per-case verdicts are the Test Case artifact's record, which owns them. Issues #5, #6 and #7 remain open, Issue #28 records twelve designed boundaries with no executed assertion at the composed candidate ref, and Issue #27 carries the one failing case the execution produced |
| EC-48 | Use-Case Model#F5 is cleared — the amended audit classes (CLS-025, INT-008, ACL-014) are registered against the fifteen Realizes edges of the milestone trace tree, so no SUSPECT marker stands on UC-003, UC-004, UC-005, UC-008 or UC-011 before the Gate B ask | **Met** | Trace graph read at this assessment: CLS-025, INT-008 and ACL-014 each return their five Realizes edges — to UC-003, UC-004, UC-005, UC-008 and UC-011 — with no SUSPECT marker. Use-Case Model#F5 cited; its closure is the Reviewer lens's act |
| EC-49 | Every change request the iteration raised or carried is dispositioned by the Change Control Manager; none is deferred and none rejected without a recorded reason, and the ledger's PR #16 line states the live state of that pull request | **Met** | Change Request § Decisions and Status: **#26, #27 and #28 approved** with an executor named (Implementer, Implementer, Tester), #15 and #20 stand approved, #5, #6, #7 and #8 left open on a recorded verification criterion; none deferred and none rejected. The Closure paragraph states PR #16 closed, review state APPROVED, as a live read |
| EC-50 | The roadmaps carry Elaboration E-3 as the current plan and Construction C-1 as the next; the Construction schedule is baselined in the Coarse Roadmap; no work item carries a size in a unit this system does not measure; no Elaboration phase actual is quoted because the phase has not closed, and the forecast base is the closed Inception actual in both currencies, apart; no declared scope is cut or deferred and no agent role is added | **Met** | Iteration Plan — Plan and Milestones (Coarse Roadmap carries the Construction schedule; Current Iteration Plan is E-3's 26 items with no size; Next Iteration Plan is C-1's), Resources. No work item carries hours, days, weeks or person-anything. The measured Inception actual — 21,539,828 tokens, 1.2 h agent time, 60 min queue — is the only base, carried apart and never summed. Use Cases and Scenarios Addressed: eleven use cases, none dropped; Resources: no role added |
| EC-51 | The risk register is re-read against what E-3 proved — no risk retired without the artifact, test result or observation that removes its cause; R001, R006, R007, R008, R010, R011, R012 and R014 re-read on the evidence the iteration produced, and no row restates a verdict, a pass, a fail or a count its owner artifact holds | **Met** | Risk List re-read at this assessment: **no risk retired** this iteration; R001, R006, R007, R008, R010, R011, R012 and R014 re-read on the evidence the iteration produced, each row citing its owner artifact and restating no count — the executed evidence state is the Test Evaluation Summary's Test Summary section's and the per-case verdicts the Test Case artifact's |
| EC-52 | The Iteration Assessment records the objectives met or missed against these exit criteria before the milestone review reads it | **Met** | this record, written before the LCA milestone review |
| EC-53 | The LCA milestone review has inspected every artifact its work order names, and the stakeholder is asked at Gate B once, by the Management Reviewer, after a satisfactory review | **Follows this record** | The LCA milestone review and Gate B follow this assessment; the findings open now are recorded in Rework Required below |

**Five met, one partly met, five not met, one follows this record.** No criterion was waived, reworded or deferred: EC-30, EC-31, EC-40, EC-41 and EC-42 carry into the next Elaboration iteration with their wording intact, and each has the adjustment recorded against it (variance M).

**The five unmet criteria share one cause and it is not five defects.** EC-30, EC-31, EC-40, EC-41 and EC-42 all turn on the composed candidate ref merging: Issue #26 holds PR #24 CHANGES REQUESTED on Implementation Model#F7 — the clocking POST mapped inline in `Program.cs`, the shared-file rewrite `docs/CONTRIBUTING.md` §3 forbids. The composition over one composition root exists and its CI run is green on its head; what is missing is the merge. Nothing in the unmet list is a scope gap, a design gap, or a role left idle: the trace registration landed (EC-48), the register was re-read (EC-51), every change request is dispositioned (EC-49), and the requirements baseline stands untouched.

```plantuml
@startuml
title Portal — Elaboration iteration 3 exit criteria: verdict per criterion and the evidence that decides it

skinparam classAttributeIconSize 0

package "Met — 5" {
  class "EC-48 — Use-Case Model F5 cleared\nCLS-025, INT-008 and ACL-014 realize\nUC-003, UC-004, UC-005, UC-008 and UC-011\nwith no SUSPECT marker in the trace graph" as E48
  class "EC-49 — every change request dispositioned\n26, 27 and 28 approved with an executor\nnone deferred, none rejected without a reason" as E49
  class "EC-50 — the plan\nE-3 current, C-1 next, Construction baselined\nno work item sized, the Inception actual the only base" as E50
  class "EC-51 — the register re-read\nno risk retired, R001, R006, R007, R008, R010,\nR011, R012 and R014 re-read on the evidence" as E51
  class "EC-52 — this record\nwritten before the LCA milestone review reads it" as E52
}

package "Partly met — 1" {
  class "EC-31 — first executed results\nan execution ran on the composed candidate ref;\nthe wire, script and export paths still Blocked,\nissues 5, 6, 7, 27 and 28 open" as E31
}

package "Not met — 5" {
  class "EC-30 — executable architecture on the head\nIssue 26 holds PR 24 CHANGES_REQUESTED on\nImplementation Model F7, iteration/E3 carries\nno commit, the head carries no mechanism" as E30
  class "EC-36 — the gate verdict on the merged build\nno merged architecture build exists for the gate\nto accept; the E-2 verdict on PR 16 stands\nas its own record of another build" as E36
  class "EC-40 — the change requests closed\nissues 5, 6, 7 and 8 left open on their\nverification criterion, no merged PR" as E40
  class "EC-41 — R014 re-read after the merge\nR014 did not resolve, the composed candidate ref\nis not merged and the avoid stage did not execute" as E41
  class "EC-42 — an executed result per path\nthe wire, script and export paths carry no\nExecuted verdict; the per-case verdicts are\nthe Test Case artifact's record" as E42
}

package "Follows this record — 1" {
  class "EC-53 — the review and Gate B\ninspected, moderated, and the gate asked once\nby the Management Reviewer" as E53
}

note bottom of E30
  One blocker explains the five misses: the composed candidate
  ref PR 24 is held on Implementation Model F7 by Issue 26.
  No criterion was waived, reworded or deferred out of the iteration.
end note
@enduml
```

### Elaboration iteration 4 — results relative to evaluation criteria

One line per exit criterion the Iteration Plan carried for this iteration (EC-30, EC-31, EC-36, EC-40, EC-41, EC-42, EC-54..EC-61). A criterion is judged on its own evidence — the artifact section or observation named beside it. Where the criterion turns on a per-case verdict or on the executed evidence state, this record cites its owner — the Test Case artifact and the Test Evaluation Summary's Test Summary section — and restates no count of its own. The findings the ledger carries at this assessment are cited beside the line they bear on; their closure is the recording lens's act in the milestone review that follows this record.

| # | Exit criterion | Result | Evidence |
|---|---|---|---|
| EC-30 | The executable architecture is in `src/` and the Integrator's Architecture Build establishes a successful run of `.github/workflows/ci.yml` at the then-head of `main` — R011's avoid stage executed | **Partly met — variance O** | The architecture is on the merged iteration branch only: Issue #26 is closed `cr:complete` and PR #24 is merged into `iteration/E3` over one composition root, CI run 50773104620 green on the merged branch at a67c82ca. The iteration-close pull request PR #33 (`iteration/E3` → `main`) is open, so no run at the then-head of `main` carries the mechanisms. The build observation is the Risk List's R011 row's, cited and not restated. R011's avoid stage did not execute |
| EC-31 | Architecture Test Execution produces the first executed results against the CON-017 stand-ins — the AC-005 retry and duplicate-rejection path, the empty AD attribute path, the CSV export contract — and the Test Evaluation Summary records them in its Test Summary section | **Partly met** | An Architecture Test Execution ran this iteration and its verdicts are the Test Case artifact's record, read at CI run 50773104620 on `iteration/E3` at a67c82ca. First half met. Second half not evidenced: the Test Evaluation Summary's Test Summary section states the E-3 execution surface and is the subject of the open finding Test Evaluation Summary#F9 — it has not been restated over this execution |
| EC-36 | The Code Reviewer's findings are recorded against the mechanisms the Implementer built, and the Software Architect's Architecture Baseline Gate accepts the architecture build or raises a departure as a Change Request | **Met** | Both halves are evidenced. First: the Code Reviewer's lens records the terminal decision APPROVED on PR #24 — Implementation Model#F6, #F7, #8 and #9 verified fixed on the head, one new Minor recorded (Implementation Model#F10). Second: the Software Architecture Document — the artifact that declares the Architecture Baseline Gate's verdict — records it **accepted, architectural conformance on `PR #33`**, the E-4 close vehicle whose head is `a67c82ca` on `iteration/E3` (CI run 50772864445); no departure from the baseline is raised as a Change Request. By the E-2 precedent this assessment recorded on `PR #16`, a gate verdict on the iteration-close vehicle meets this criterion. What the verdict is not is a run at the then-head of `main`: that is EC-30's and stands unmet |
| EC-40 | The five approved change requests are closed on the evidence their Verification rows name | **Partly met** | Change Request § Decisions and Status, with its closure table: **#26 and #27 closed `cr:complete`** on their verification rows; **#5 and #7 left open — the evidence clause is satisfied at CI run 50773104620 and the closure guard refuses closure while a linked pull request is open**; **#6 and #8 left open — verification criterion not met**; **#15, #17, #18, #19 and #20 stand open**; **#35, #34 and #28 approved with an executor named**. None deferred, none rejected |
| EC-41 | R014 is re-read after the merge — the three architectural mechanism branches merged in the order the register names, the merged head compiling and behaving as each branch did alone | **Met** | PR #24 merged into `iteration/E3` over one composition root — Issue #26 closed `cr:complete`, CI run 50773104620 green on the merged branch at a67c82ca; the Test Case artifact records the regression set re-run on that ref with no case that had passed at the E-3 execution having regressed. R014 re-read on that merge: P2 × I4 = 8, Moderate, its stage now PR #33 merged and the Architecture Build behind it (Risk List) |
| EC-42 | No Test Case is Blocked for want of a CI service or a stand-in; every one of the three architecturally significant paths carries an Executed result — a Pass or a Fail, never a Blocked verdict standing in for execution | **Partly met** | The three named paths carry executed verdicts at the merged iteration branch — the per-case verdicts are the Test Case artifact's record, which owns them. Not met in full: designed cases remain Blocked, Issue #28 records designed boundaries still without an executed assertion, and Issue #35 records three AC-005 client boundaries the script harness does not drive |
| EC-54 | Implementation Model#F7 is corrected on PR #24, the Code Reviewer re-reviews to acceptance, and PR #24 merges into `iteration/E3` with the post-merge CI run verified (Issue #26) | **Met** | Code Reviewer lens, PR #24 re-review: Implementation Model#F7 FIXED — `Program.cs` calls the four module extensions and nothing else, the `/api/clocking/press` mapping lives in `ClockingModule.MapClockingEndpoints()`, the using directives dropped; terminal decision APPROVED; PR #24 merged into `iteration/E3`; Issue #26 closed `cr:complete`; CI run 50773104620 green on the merged branch |
| EC-55 | Every other finding the E-3 milestone review left open is corrected in its artifact | **Partly met** | Resolved: Implementation Model#F6 (vehicle decision on PR #24), #F8 (response-class branch), #F9 (Node script harness) — the Code Reviewer's reconciliation. Open in the findings ledger at this assessment: Software Architecture Document#F6, Design Model#F3, Design Model#F4, Design Model#F5 (Reviewer lens) and Test Evaluation Summary#F9, occurrence 2 (Reviewer lens) |
| EC-56 | Issue #27 is closed on its verification row and Issue #28 is closed with the assertion each of the twelve named boundaries needs to reach its verdict | **Partly met** | Issue #27 closed `cr:complete` — TC-056 reaches Pass at CI run 50773104620; its failing case moved from Fail to Pass in the regression set the Test Case artifact records. Issue #28 remains open — the assertions are the Tester's next turn — and Issue #34 was approved for TC-057's restatement |
| EC-57 | No work item carries a size in a unit this system does not measure; the forecast base is the two closed-phase actuals in both currencies, apart, with no per-iteration figure quoted and none derived by arithmetic; no token cap is set (CON-016); no declared scope is cut or deferred and no agent role is added | **Met** | Iteration Plan — Plan and Milestones (Current Iteration Plan is E-4's 26 items with no size; Next Iteration Plan is C-1's), Resources (the roster of E-4 is E-3's unchanged; no role added). The measured Inception and Elaboration phase actuals are the only base, carried apart and never summed. No token cap exists (CON-016). Use Cases and Scenarios Addressed: eleven use cases, none dropped |
| EC-58 | The risk register is re-read against what E-4 proved — no risk retired without the artifact, test result or observation that removes its cause; R001, R006, R007, R008, R010, R011, R012 and R014 re-read on the evidence the iteration produced, and no row restates a verdict, a pass, a fail or a count its owner artifact holds | **Met** | Risk List re-read at this assessment: **no risk retired**; R014 re-scored Moderate (P2 × I4 = 8) on the composition merge; R001, R006, R007, R008, R010, R011 and R012 re-read on the evidence the iteration produced, each row citing its owner artifact and restating no count |
| EC-59 | Every change request the iteration raised or carried is dispositioned by the Change Control Manager; none is deferred and none rejected without a recorded reason, and the ledger states the live pull-request state only | **Met** | Change Request § Decisions and Status: #26, #27 closed `cr:complete`; #35, #34, #28 approved with an executor named; #5, #7 left open on their open linked pull requests with the reason recorded; #6, #8, #15, #17, #18, #19, #20 open on their own criteria. The ledger's Closure table states PR #24 merged, PR #33 open, PR #16 closed and PRs #10, #12 and #13 open on the superseded `iteration/E2` base — live reads. None deferred, none rejected |
| EC-60 | The Iteration Assessment records the objectives met or missed against these exit criteria before the milestone review reads it | **Met** | this record, written before the LCA milestone review |
| EC-61 | The LCA milestone review has inspected every artifact its work order names, and the stakeholder is asked at Gate B once, by the Management Reviewer, after a satisfactory review | **Follows this record** | The LCA milestone review and Gate B follow this assessment; the findings open now are recorded in Rework Required below |

**Seven met, six partly met, one follows this record.** No criterion was waived, reworded or deferred: EC-30, EC-31, EC-40 and EC-42 carry into the next Elaboration iteration with their wording intact, and each has the adjustment recorded against it (variance O).

**The partial results share one cause and it is one merge, not six defects.** EC-30, EC-31, EC-40 and EC-42 all turn on the composition reaching the head of `main`. The blocker the E-3 review named is corrected — Implementation Model#F7 on PR #24, Issue #26 — and the composition merged onto the iteration branch with a green run there; the iteration-close pull request PR #33 is open, so no mechanism sits on the head, the Architecture Build has nothing to establish there, and no change request can close on a merged pull request to `main`. What the iteration did close it closed on verification: #26 and #27 on their own rows, the failing case TC-056 moved to Pass, and the Architecture Baseline Gate's verdict is recorded on the E-4 close vehicle (EC-36 met).

```plantuml
@startuml
title Portal — Elaboration iteration 4 exit criteria: verdict per criterion and the evidence that decides it

skinparam classAttributeIconSize 0

package "Met — 7" {
  class "EC-36 — the gate verdict recorded\naccepted, architectural conformance on PR #33,\nthe E-4 close vehicle (CI run 50772864445);\nthe Code Reviewer findings recorded on the same pass" as E36
  class "EC-41 — R014 re-read after the merge\nPR 24 merged into iteration/E3 over one composition root,\nCI run 50773104620 green on the merged branch, the regression set\nre-run with no case that had passed before regressing" as E41
  class "EC-54 — Implementation Model F7 corrected\nPR 24 re-reviewed APPROVED with F6, F7, F8 and F9 fixed on the head,\nmerged into iteration/E3, Issue 26 closed complete" as E54
  class "EC-57 — the plan\nno work item sized in a unit this system does not measure,\nthe two closed-phase actuals as base apart, no token cap,\nno scope cut, no role added" as E57
  class "EC-58 — the register re-read\nno risk retired, R001, R006, R007, R008, R010, R011, R012 and R014\nre-read on the evidence, no row restating a count its owner holds" as E58
  class "EC-59 — every change request dispositioned\n26 and 27 closed complete, 35, 34 and 28 approved with an executor,\nnone deferred, none rejected without a reason" as E59
  class "EC-60 — this record\nwritten before the LCA milestone review reads it" as E60
}

package "Partly met — 6" {
  class "EC-30 — executable architecture on the head of main\nthe composed architecture is on the merged iteration branch only,\nPR 33 is open, so no run at the then-head of main carries it,\nR011 avoid stage did not execute" as E30
  class "EC-31 — first executed results\nan execution ran at CI run 50773104620 and the Test Case artifact\nrecords the verdicts, while the Test Evaluation Summary Test Summary\nis the subject of the open finding F9 and is not restated" as E31
  class "EC-40 — the change requests closed\n26 and 27 closed complete, 5 and 7 evidence satisfied but open\non their linked pull requests, 6 and 8 verification criterion not met" as E40
  class "EC-42 — an executed result per path\nthe three named paths carry executed verdicts, designed cases remain\nBlocked, Issue 28 open, Issues 17, 19 and 35 stand open" as E42
  class "EC-55 — the review findings corrected\nImplementation Model F6, F8 and F9 read resolved, while Software\nArchitecture Document F6, Design Model F3, F4, F5 and Test Evaluation\nSummary F9 stand open in the findings ledger" as E55
  class "EC-56 — Issues 27 and 28 closed\nIssue 27 closed complete and TC-056 to Pass, Issue 28 still open,\nIssue 34 approved for TC-057 restatement" as E56
}

package "Follows this record — 1" {
  class "EC-61 — the review and Gate B\ninspected, moderated, and the gate asked once\nby the Management Reviewer" as E61
}

note bottom of E30
  One blocker explains every partial: the composition merged onto the
  iteration branch and the iteration-close pull request PR 33 is open,
  so the composed architecture is not on the head of main yet.
  EC-36 is met on the verdict the Software Architecture Document records;
  its remaining half is the merged-build head EC-30 names.
  No criterion was waived, reworded or deferred out of the iteration.
end note
@enduml
```

### Construction iteration 1 — results relative to evaluation criteria

One line per exit criterion the Iteration Plan carried for this iteration (EC-62..EC-72). A criterion is judged on its own evidence — the artifact section or observation named beside it. Where a criterion turns on a per-case verdict or on the executed evidence state, this record cites its owner — the Test Case artifact and the Test Evaluation Summary's Test Summary section — and restates no count of its own. The findings the ledger carries open at this assessment are listed in Rework Required below; their closure is the recording lens's act in the milestone review that follows this record.

| # | Exit criterion | Result | Evidence |
|---|---|---|---|
| EC-62 | The one remediation the Iteration Baseline Review named on `PR #39` is executed — the duplicate workflow file and its directory deleted, the declared build `.github/workflows/ci.yml` the only pipeline — and the Iteration Baseline Review re-verdicts the pull request accepted on build structure (R015's avoid stage) | **Not met — variance Q** | The Software Architecture Document's Architecture Baseline Gate records the verdict on `PR #39` — **changes requested — build structure**, one remediation named: delete `github/workflows/ci.yml` and the `github/` directory, the declared build staying `.github/workflows/ci.yml`. Every other gate check on the pull request is conformant. The remediation is not executed — the duplicate file is still on the pull request, and the gate has not re-verdict the pull request |
| EC-63 | `PR #39` is merged onto `main` and its baseline tagged, and a successful run of the declared build `.github/workflows/ci.yml` is established at the then-head of `main` — the observation the Risk List's R011 row owns | **Not met — variance Q** | Change Request § Decisions and Status, closure table: `PR #39` (`iteration/C1` → `main`) is **open**; `PR #36` and `PR #37` closed. No baseline is tagged. The build observation at the head of `main`, read live this assessment, is the Risk List's R011 row's and is cited there; the increment is not on it |
| EC-64 | UC-001, UC-007 and UC-009 are implemented, integrated and tested end to end on the head of `main` — the clocking press with its current-month history, the directory search with the category filter, the HR monthly CSV export to the eight-column contract — every class named in the Design Model inventory | **Partly met — variance Q** | The three use cases are implemented, integrated and tested at CI run 50816295162 on `iteration/C1` at e546217c: the clocking page with current-month history and the HR export control, the directory page with its session-expired state, the export to the eight-column contract, the API-001 answer translation. The head of `main` read live carries the E-4 composition: `ClockingModule.cs` there translates `ClockingRuleViolationException` only, `ClockingPressHandler.cs` carries no claim-absent translation, the script harness carries six scenarios. The increment is on the iteration branch and not on the head |
| EC-65 | Architecture Test Execution produces executed results on the head against the CON-017 stand-ins for the three named paths — the AC-005 retry and duplicate-rejection path, the empty AD attribute over the wire, the CSV export contract — each an Executed verdict, a Pass or a Fail, never a Blocked verdict standing in for execution; the per-case verdicts are the Test Case artifact's | **Partly met — variance Q** | The execution ran and its per-case verdicts are the Test Case artifact's record, read at CI run 50816295162 on `iteration/C1` at e546217c: the AC-005 retry path, the empty AD attribute over the wire and the CSV export contract each carry executed verdicts, and the regression set was re-read at that ref with no case that had passed having regressed. Not met in full on two counts: no verdict is read on the head of `main`, and cases remain Partial behind Issues #6, #15, #17, #18, #19, #28, #35, #40 and #41 — the store-side month read, the store constraints that have never fired, the designed boundaries with no assertion, the three AC-005 client boundaries and the Madrid month boundary. The Test Evaluation Summary's mission verdict reads **MISSION NOT YET MET** |
| EC-66 | Every change request the iteration raises or carries is dispositioned by the Change Control Manager: Issues #5, #6, #7, #8, #15, #17, #18, #19, #20, #28, #34 and #35 closed on the verification row each names, or left open with the reason recorded; none deferred and none rejected without a reason; the ledger states the live pull-request state only | **Met** | Change Request § Decisions and Status and its closure table: **#34 closed `cr:complete`** — TC-057 restated to the UC-009 A8 refusal and reaching Pass at CI run 50816295162; #40 and #41 approved with the Tester as executor, raised by this iteration's execution; #35, #28, #15, #17, #18, #19, #20 approved and left open — the work it names has not landed; #5 and #7 left open with their evidence clause satisfied at run 50816295162 and their linked pull requests open; #6, #8, #15, #20 left open on their verification criterion. The closure table states the live pull-request state — 13 pull requests, `PR #39` open, `PR #36` and `PR #37` closed. None deferred, none rejected |
| EC-67 | The six directory-area Realizes edges (ACL-016, CLS-026, INT-009 → UC-007, UC-009) are cleared by the System Analyst's Formal Trace Registration, so the trace tree carries them with no SUSPECT marker — Design Model#F6, Use-Case Model#F6 and Test Case#F2 closed together | **Met — on its own six-edge test** | The trace tree read at this assessment returns `ACL-016`, `CLS-026` and `INT-009` under both `UC-007` and `UC-009` with no SUSPECT marker — the registration has executed. Design Model#F6, Use-Case Model#F6 and Test Case#F2 stand open in the findings ledger and their evidence is clean; their closure is the Reviewer lens's act in the milestone review that follows. **This criterion is the six directory-area edges and nothing wider; the trace repository is not clean.** Seven links stand awaiting a steward's review at this milestone — `SEQ-001 → UC-001` (System Analyst), `R014 → COMP-001` (Software Architect), `R014 → UC-001` and `R014 → UC-007` (System Analyst), `TC-057 → CLS-007` (Designer), `TC-057 → UC-009` and `TC-057 → UC-010` (System Analyst). They are not this criterion's: Use-Case Model#F7, Design Model#F7, Software Architecture Document#F7 and Test Case#F3 carry them, and Rework Required below lists each with its steward |
| EC-68 | Every other finding the ledger carries open on the baseline is corrected in its artifact — Design Model#F3, #F4, #5, Software Architecture Document#F6, Implementation Model#F10, Test Evaluation Summary#F10 and Vision#F2 — and the two open architecture items are landed by the Designer: the INT-005 refusal contract and API-001's 401 answer for the SS-01 refusal | **Partly met — variance S** | **Corrected, and closed in the ledger by the Reviewer lens:** Design Model#F3, #F4, #F5 and Software Architecture Document#F6 no longer appear among the findings the ledger carries open. **Corrected in the artifact, the record awaiting the Reviewer lens's closure:** Test Evaluation Summary#F10 — the Defects and Incidents table reads the live tracker; Vision#F2 — Document Control reads Construction iteration 1 and the interface bullet reads no LDAP group-membership read (NFR-005). **Delivered on PR #36**, which the Change Request ledger records closed: Implementation Model#F10's remediation (the 401 translation at the clocking POST with its white-box test); its record stands open pending the Code Reviewer lens's next reconcile pass, the reviewer's own stated condition. **Not landed — variance S:** the two open architecture items. The Software Architecture Document's Architecture standing still carries `INT-005`'s refusal contract and `API-001`'s 401 answer as the Designer's refinement, unamended in the Design Model |
| EC-69 | The risk register is re-read against what C-1 proved: R011 and R014 retired on the record that removes each cause, R015 raised with its avoid stage, R003 named in this plan; no risk retired without the artifact, test result or observation that removes its cause; no row restates a verdict, a pass, a fail or a count its owner artifact holds | **Met** | Risk List re-read at this close: R011, R013 and R014 stand retired on the records their rows name; **R015 re-scored P4 × I4 = 16, High** on the gate verdict and the merge that did not happen, with its avoid stage named; **R016 raised, P3 × I4 = 12, Significant, avoid**; R008 kept open, the idempotency half of its cause removed by the test result the Test Evaluation Summary's Test Summary section records and the day-rule half unproven (Issue #19); R001, R002, R003, R004, R005, R006, R007, R009, R010 and R012 re-read, none retired. No row restates a per-case verdict or a count its owner holds |
| EC-70 | No work item carries a size in a unit this system does not measure; the forecast base is the measured actuals of the closed phases — Inception and Elaboration — in both currencies, apart, with no per-iteration figure quoted and none derived by arithmetic; no token cap is set (CON-016); no declared scope is cut or deferred and no agent role is added | **Met** | Iteration Plan — Plan and Milestones (Current Iteration Plan is C-1's 25 items with no size; Next Iteration Plan is C-2's stage sequence), Evaluation Criteria. The measured Inception and Elaboration phase actuals are the only forecast base, carried apart and never summed. No token cap exists (CON-016); this iteration's reading is recorded here and in the R007 row and quoted nowhere as a base. Use Cases and Scenarios Addressed: eleven use cases, none dropped. Resources: the roster is unchanged, no role added |
| EC-71 | The Iteration Assessment records the objectives met or missed against these exit criteria before the milestone review reads it | **Met** | this record, written before the IOC milestone review |
| EC-72 | The IOC milestone review has inspected every artifact its work order names, and the stakeholder is asked at Gate C once, by the Management Reviewer, after a satisfactory review | **Follows this record** | The IOC milestone review and Gate C follow this assessment; the findings open now are recorded in Rework Required below |

**Four met, three partly met, two not met, one follows this record.** No criterion was waived, reworded or deferred: EC-62, EC-63, EC-64, EC-65 and EC-68 carry into the next Construction iteration with their wording intact, and each has the adjustment recorded against it (variance Q; variance S for the two Design Model rows).

**The two misses and the three partials share one cause and it is not five defects.** EC-62, EC-63, EC-64 and EC-65 all turn on the iteration-close pull request reaching the head of `main`. The Iteration Baseline Review returned **changes requested on build structure** on `PR #39` for a duplicate workflow file — one remediation, one file to delete — and the remediation did not execute inside the iteration. Everything the pull request carries is conformant against every other gate check: component boundaries, design mechanisms, layer bypass, deployment view and productive code all read conformant in the Software Architecture Document's gate table. EC-68's remaining gap is separate and smaller: the two Design Model contract rows are not amended though both behaviours are implemented and gated.

**No acceptance criterion was verified this iteration, and none was re-bound.** AC-001, AC-002 and AC-003 have their use cases delivered and executed at the iteration ref; AC-004 is a condition on 200 employees; AC-005's mechanism carries executed verdicts at the iteration ref and its human-measured boundary stays bound to Transition T-1 (R010). The declared scope is unchanged: eleven use cases stand, traced 1:1 to FR-001..FR-011.

```plantuml
@startuml
title Portal — Construction iteration 1 exit criteria: verdict per criterion and the evidence that decides it

skinparam classAttributeIconSize 0

package "Met — 4" {
  class "EC-66 — every change request dispositioned\nCCB approved Issues 35, 40, 41, 28, 15, 17, 18, 19 and 20,\nclosed 34, 26, 27 and 4 on their verification rows;\n5 and 7 left open on their linked pull requests" as E66
  class "EC-67 — the six directory-area Realizes edges cleared\nthe trace tree returns ACL-016, CLS-026 and INT-009 to\nUC-007 and UC-009 with no SUSPECT marker" as E67
  class "EC-69 — the register re-read\nR015 re-scored P4 x I4 = 16 on the gate verdict, R016 raised,\nR008 half its cause removed by a test result and kept open,\nR011, R013 and R014 stand retired" as E69
  class "EC-70 — the plan shape\nno work item sized in a unit this system does not measure,\nthe two closed-phase actuals as base apart, no token cap,\nno declared scope cut, no agent role added" as E70
}

package "Partly met — 3" {
  class "EC-64 — the three use cases on the head of main\nUC-001, UC-007 and UC-009 are implemented, integrated and\ntested at iteration/C1, CI run 50816295162 at e546217c;\nthe head carries the E-4 composition only" as E64
  class "EC-65 — executed results on the head for the three paths\nthe AC-005 retry, the empty AD attribute and the CSV export\ncontract carry executed verdicts at the iteration ref;\nno verdict is read on the head and cases remain Partial" as E65
  class "EC-68 — every other open finding and the two architecture items\nDesign Model F3, F4, F5 and SAD F6 corrected and closed;\nTest Evaluation Summary F10 and Vision F2 corrected;\nImplementation Model F10 delivered on PR 36;\nthe INT-005 refusal contract and API-001 401 answer unlanded" as E68
}

package "Not met — 2" {
  class "EC-62 — the one remediation on PR 39 executed\nthe Iteration Baseline Review on PR 39 returns changes\nrequested on build structure: the duplicate github/workflows/ci.yml\nand its directory are still on the pull request" as E62
  class "EC-63 — PR 39 merged and its baseline tagged\nPR 39 iteration/C1 to main is open; no baseline is tagged;\nthe build observation at the head is the Risk List R011 row's" as E63
}

package "This record and what follows — 2" {
  class "EC-71 — this record\nwritten before the IOC milestone review reads it" as E71
  class "EC-72 — the review and Gate C\ninspected, moderated, and the gate asked once\nby the Management Reviewer" as E72
}

note bottom of E67
  EC-67 is judged on its own six-edge test and passes. It is not a claim
  about the whole repository: seven trace links stand awaiting a steward's
  review at this milestone and four Major findings carry them — Use-Case
  Model F7, Design Model F7, Software Architecture Document F7, Test Case F3.
end note
note bottom of E63
  One blocker explains the two misses and the three partials: PR 39 is
  open because the gate returned changes requested on build structure.
  No criterion was waived, reworded or deferred out of the iteration.
end note

E62 ..> E63
E63 ..> E64
E63 ..> E65
@enduml
```

### Construction iteration 2 — results relative to evaluation criteria

One line per exit criterion the Iteration Plan carried for this iteration (EC-62..EC-65, EC-68, EC-73..EC-81). A criterion is judged on its own evidence — the artifact section or observation named beside it. Where a criterion turns on a per-case verdict or on the executed evidence state, this record cites its owner — the Test Case artifact and the Test Evaluation Summary's Test Summary section — and restates no count of its own. The findings the ledger carries open at this assessment are listed in Rework Required below; their closure is the recording lens's act in the milestone review that follows this record.

| # | Exit criterion | Result | Evidence |
|---|---|---|---|
| EC-62 | The one remediation the Iteration Baseline Review named on `PR #39` is executed — the duplicate workflow file and its directory deleted, the declared build `.github/workflows/ci.yml` the only pipeline — and the Iteration Baseline Review re-verdicts the pull request accepted on build structure (R015's avoid stage) | **Not met — variance T** | Change Request § Decisions and Status: **Issue #44** approved `priority:critical`, executor Implementer — remove the dead-path `github/workflows/ci.yml` and its `github/` directory from `iteration/C1`; the file reads an **emptied file (0 bytes)**, the SCM tool surface expressing no deletion, so a second pipeline definition is still in the tree. The Code Reviewer re-read the pull request and **re-emitted REQUEST CHANGES** on that module; the other nine modules read conformant; the gate has not re-verdicted the pull request on build structure |
| EC-63 | `PR #39` is merged onto `main` and its baseline tagged, and a successful run of the declared build `.github/workflows/ci.yml` is established at the then-head of `main` — the observation the Risk List's R011 row owns | **Not met — variance T** | Change Request § Decisions and Status, closure table: `PR #39` (`iteration/C1` → `main`) is **open**; 13 pull requests read live — #37, #36, #33, #24, #16 and #11 closed, #13, #12, #10, #3, #2 and #1 open on the superseded iteration branches. No baseline is tagged. The build observation at the head of `main` is the Risk List's R011 row's — read live this close at run 50854079421 on commit f119910b, success, which describes the head it is read against |
| EC-64 | UC-001, UC-007 and UC-009 are implemented, integrated and tested end to end on the head of `main` | **Not met — variance T** | The three use cases are implemented, integrated and tested at CI run 50843845889 on `iteration/C1` at 766a61b2 — a later head than the run first read, with nothing having regressed on that movement. The head of `main` carries the E-4 composition only. The increment stays on the iteration branch because `PR #39` is open on the dead-path file |
| EC-65 | Architecture Test Execution produces executed results on the head against the CON-017 stand-ins for the three named paths — the AC-005 retry and duplicate-rejection path, the empty AD attribute over the wire, the CSV export contract — each an Executed verdict, a Pass or a Fail, never a Blocked verdict standing in for execution | **Not met — variance T** | No executed verdict is read on the head of `main`, because no increment is there. The per-case verdicts of record remain the Test Case artifact's Test Execution Findings for Construction iteration 1, read at the iteration ref; the mission verdict is the Test Evaluation Summary's — **MISSION NOT MET for Construction iteration 2**. The execution this iteration planned did not run: the news family's cases are Blocked on absence of the component, not on an unasserted boundary |
| EC-68 | Every other finding the ledger carries open on the baseline is corrected in its artifact, and the two open architecture items are landed by the Designer: the `INT-005` refusal contract and `API-001`'s 401 answer for the SS-01 refusal | **Met** | The Design Model's Interface Contracts section carries the **INT-005 refusal table** and **API-001's answer handling** — the pending-press state machine of CLS-011 and the **401 SS-01 translation** — and the Design Overview declares API-001 as the one contract beside INT-001..INT-011. Implementation Model#F10 and #F11 read **resolved** at the Code Reviewer's reconcile pass, verified fresh on the file state — `AnswerAsync` catching `UnauthenticatedCallerException` → 401 with the session-ended notice, `MapClockingEndpoints` delegating to it, `SessionEndedMessage` carrying no prefix |
| EC-73 | The seven trace links awaiting a steward's review are cleared by their stewards' Formal Trace Registration — the System Analyst's over `SEQ-001 → UC-001`, `R014 → UC-001`, `R014 → UC-007`, `TC-057 → UC-009` and `TC-057 → UC-010`; the Designer's over `TC-057 → CLS-007`; the Software Architect's over `R014 → COMP-001` — so the trace tree carries them with no SUSPECT marker | **Met** | The trace tree read at this assessment returns all seven with no SUSPECT marker: `SEQ-001 → UC-001`, `R014 → COMP-001`, `R014 → UC-001`, `R014 → UC-007`, `TC-057 → CLS-007`, `TC-057 → UC-009`, `TC-057 → UC-010` — each carrying its Realizes/Derives/Tests link to the end its steward reviewed. The tree also holds no NO TRACE entry and no unknown label. Use-Case Model#F7, Design Model#F7, Software Architecture Document#F7 and Test Case#F3 carry the records; their closure is the Reviewer lens's act |
| EC-74 | The six stale Elaboration vehicle pull requests (#1, #2, #3, #10, #12, #13) are closed without merging by their branch owners, so the open-PR surface reads only the real integration vehicle; Issues #5, #6 and #7 then close on the evidence clause their Issues name | **Not met — variance T** | Change Request § Decisions and Status, closure guard read live this turn: **13 pull requests** — `PR #39` open; #37, #36, #33, #24, #16 and #11 closed; **#13, #12 and #10 still open on `iteration/E2`** and **#3, #2 and #1 still open on `iteration/E1`**. The guard's own line: Issues #5 and #7's evidence clause is satisfied and is not re-opened, and what stands between each and `cr:complete` is the closure guard reading their open linked pull requests (#13, #12) |
| EC-75 | UC-002, UC-003, UC-004, UC-005 and UC-006 are implemented, integrated and tested end to end on the head of `main` — the employee news list with the category filter over the four closed values (CON-021) and the featured banner; HR publish, edit, unpublish and feature, each audited with author and timestamp (NFR-003); the featured-at-most-one invariant (CON-003) asserted at the store; the audit subject per `ck_audit_subject` | **Not met — variance T** | The news family is on no ref. The Test Evaluation Summary's Test Summary records `iteration/C2` carrying no CI run and no commit — no news component, no news page, no news test suite, no audit writer. **Issue #45** approved `priority:critical`, executor Implementer, names the absent COMP-005 News Service (INT-004), COMP-009 Audit Trail (INT-008), the `news_item` and `audit_record` repositories, the employee news view and the HR news pages, and the news suite under `tests/Portal.Tests` |
| EC-76 | R016's avoid stage is executed — the assertions Issues #17, #19, #28, #35, #40 and #41 name run on a live PostgreSQL 18 and against the CON-017 stand-ins, and Issue #18's silent return is replaced by an explicit failure so a run without the store cannot report green | **Not met — variance T** | No assertion those six issues name reached an executed verdict this iteration: there was no execution on any ref that carries new work. The Test Evaluation Summary's Test Summary states the evidence state per mechanism; Issue #18's silent return stands, and Issues #17, #19, #28, #35, #40 and #41 are all open with the Tester as executor |
| EC-77 | Every change request the iteration raises or carries is dispositioned by the Change Control Manager: closed on the verification row each names, or left open with the reason recorded; none deferred and none rejected without a reason; the ledger states the live pull-request state only | **Met** | Change Request § Decisions and Status and its closure table: **Issue #44** approved (`priority:critical`, executor Implementer — the dead-path workflow removal), **Issue #45** approved (`priority:critical`, executor Implementer — the news family), #40, #41, #35, #28, #15, #18, #17, #19 and #20 approved with their executors carried forward; **#34 closed `cr:complete`** on its verification row; **no CR closed, deferred or rejected this iteration** — the closure guard requires every linked pull request closed and merged, and the ledger says so in its own words |
| EC-78 | The risk register is re-read against what C-2 proved: R015 and R016 re-read on the record the iteration produced — retired only on the artifact, test result or observation that removes each cause, otherwise open at the scoring their rows name; no row restates a verdict, a pass, a fail or a count its owner artifact holds | **Met** | Risk List re-read at this close: **no risk is retired** and none is upgraded on a guess. R015 stands at P4 × I4 = 16, High, avoid, its avoid stage unexecuted (the file emptied, not deleted); R016 at P3 × I4 = 12, Significant, avoid, its avoid stage unexecuted; **R011 re-read live** on run 50854079421 at commit f119910b at the head of `main`, success — the run describes the head it is read against, and the mechanism returns for any later commit; R008 keeps the day-rule half no result has reached; R001, R002, R003, R004, R005, R006, R007, R009, R010 and R012 stand at the scoring their rows carry. No row restates a per-case verdict or a count its owner holds |
| EC-79 | No work item carries a size in a unit this system does not measure; the forecast base is the measured actuals of the closed phases — Inception and Elaboration — in both currencies, apart, with no per-iteration figure quoted and none derived by arithmetic; no token cap is set (CON-016); no declared scope is cut or deferred and no agent role is added | **Met** | Iteration Plan — Plan and Milestones (Current Iteration Plan is C-2's 25 items with no size; Next Iteration Plan is C-3's stage sequence), Evaluation Criteria. The measured Inception and Elaboration phase actuals are the only forecast base, carried apart and never summed. No token cap exists (CON-016); this iteration's reading is recorded in this record and in the R007 row and is quoted nowhere as a base. Use Cases and Scenarios Addressed: eleven use cases, none dropped or added. Resources: the roster is unchanged, no role added |
| EC-80 | The Iteration Assessment records the objectives met or missed against these exit criteria before the milestone review reads it | **Met** | this record, written before the IOC milestone review |
| EC-81 | The IOC milestone review has inspected every artifact its work order names, and the stakeholder is asked at Gate C once, by the Management Reviewer, after a satisfactory review | **Follows this record** | The IOC milestone review and Gate C follow this assessment; the findings open now are recorded in Rework Required below |

**Six met, seven not met, one follows this record.** No criterion was waived, reworded or deferred: EC-62, EC-63, EC-64, EC-65, EC-74, EC-75 and EC-76 carry into the next Construction iteration with their wording intact, and each has the adjustment recorded against it (variance T).

**The seven misses share two causes and neither is a defect of design.** EC-62, EC-63, EC-64, EC-65 and EC-74 all turn on the iteration-close pull request reaching the head of `main`: the Iteration Baseline Review's one remediation — the deletion of the duplicate workflow file — executed as an emptying, so the second pipeline definition is still in the tree and the pull request still cannot merge. EC-75 and EC-76 turn on the news family and its assertions: the increment was not started on any branch. What the iteration did land it landed on verification: the seven trace links cleared (EC-73), the two Design Model contract rows (EC-68), and every change request dispositioned (EC-77).

**This iteration verified no acceptance criterion and re-bound none.** The declared scope is unchanged: eleven use cases stand, traced 1:1 to FR-001..FR-011, and no change request names a scope change.

```plantuml
@startuml
title Portal — Construction iteration 2 exit criteria: verdict per criterion and the evidence that decides it

skinparam classAttributeIconSize 0

package "Met — 6" {
  class "EC-68 — the two architecture items landed\nInterface Contracts carries the INT-005 refusal table and\nAPI-001's answer handling with the 401 SS-01 translation;\nImplementation Model F10 and F11 resolved by the Code Reviewer" as E68
  class "EC-73 — the seven awaiting trace links cleared\nthe trace tree read at this assessment returns SEQ-001 to UC-001,\nR014 to UC-001 and UC-007, TC-057 to UC-009 and UC-010,\nTC-057 to CLS-007 and R014 to COMP-001 with no SUSPECT marker" as E73
  class "EC-77 — every change request dispositioned\nIssues 44 and 45 approved critical with the Implementer as executor,\n40, 41, 35, 28, 15, 18, 17, 19 and 20 approved, 34 closed complete;\nnone deferred, none rejected without a reason" as E77
  class "EC-78 — the register re-read\nno risk retired, R015 and R016 carried open at the scoring their rows name,\nR011 re-read live on run 50854079421 at f119910b" as E78
  class "EC-79 — the plan shape\nno work item sized in a unit this system does not measure,\nthe closed-phase actuals as base apart, no token cap,\nno declared scope cut, no agent role added" as E79
  class "EC-80 — this record\nwritten before the IOC milestone review reads it" as E80
}

package "Not met — 7" {
  class "EC-62 — the one remediation on PR 39 executed\nthe duplicate github/workflows/ci.yml stands emptied to zero bytes\non PR 39 and not deleted; the Code Reviewer re-emits\nREQUEST CHANGES on it" as E62
  class "EC-63 — PR 39 merged and its baseline tagged\nPR 39 iteration/C1 to main is open; no baseline is tagged;\nthe head of main carries the E-4 composition" as E63
  class "EC-64 — the three use cases on the head of main\nUC-001, UC-007 and UC-009 are implemented and tested at\niteration/C1, CI run 50843845889 at 766a61b2; the increment\nis not on the head" as E64
  class "EC-65 — executed results on the head for the three paths\nno verdict is read on the head; the Test Evaluation Summary\nrecords MISSION NOT MET for this iteration" as E65
  class "EC-74 — the six stale vehicle PRs closed without merging\nthe Change Request ledger read live this turn: PRs 1, 2, 3\nopen on iteration/E1 and 10, 12, 13 open on iteration/E2" as E74
  class "EC-75 — the news family on the head\nUC-002 to UC-006 are on no ref: no news component,\nno news page, no news suite, no audit writer — Issue 45" as E75
  class "EC-76 — the assertions executed\nIssues 17, 19, 28, 35, 40 and 41 name assertions that\nstill carry no executed verdict; Issue 18's silent return stands" as E76
}

package "Follows this record — 1" {
  class "EC-81 — the review and Gate C\ninspected, moderated, and the gate asked once\nby the Management Reviewer" as E81
}

note bottom of E63
  Two blockers explain the whole unmet set and neither is a defect of design:
  Issue 44 holds PR 39 on one file to delete, and Issue 45 holds the whole
  news increment, which is on no ref. No criterion was waived or reworded.
end note
note bottom of E73
  The seven links were the Construction C-1 close's Major trace-gap records:
  Use-Case Model F7, Design Model F7, Software Architecture Document F7,
  Test Case F3. Their ends are registered; closure is each lens act.
end note
@enduml
```

## Test Results
No test has been executed, in this iteration or in Inception at all, and none was planned for it. Nothing in the declared scope is implemented in Inception, so no Test Case exists to run. The Test Evaluation Summary stands as baselined and claims no result for behaviour that does not exist.

| Signal | Observation | What it says |
|---|---|---|
| Build of `.github/workflows/ci.yml`, declared from run 50516901981 at 0c1a5bab on `main` | success | The build environment stands up and produces the executable build. Nothing about behaviour |
| Build of `.github/workflows/ci.yml`, run 50524126436 at 33b0ec20 at the head of `main` | cancelled | The head of the branch carries no successful run: R011 is re-scored to Significant (variance C) and its avoid stage — the Integrator's Architecture Build in Elaboration E-1 — stands |
| SCM issue tracker, all states | no issue recorded | No defect and no change request has been raised |
| Test Evaluation Summary — Test Summary | evidence state of every declared item at *planned* | Every item has an evidence source assigned; none executed |

**What this iteration established about testability.** Nothing new: the Testability assessment of the Test Evaluation Summary stands unchanged. The one thing that changed is the build state the Elaboration architecture tests would run on — and that is R011, not a test result.

### Inception iteration 1 — test results as recorded

| Signal | Observation | What it says |
|---|---|---|
| Build of `.github/workflows/ci.yml`, run 50516470407 at 7737fb2f on `main` | success | The build environment stands up and produces the executable build. Nothing about behaviour — no use case is exercised by it |
| Build of `.github/workflows/ci.yml`, run 50516901981 at `0c1a5bab` at the head of `main` | success | The premise registered as R011 at that assessment — no run observed at the head — was superseded; R011 was re-scored on that observation |
| SCM issue tracker, all states | no issue recorded | No defect and no change request has been raised |
| Test Evaluation Summary — Test Summary | evidence state of every declared item at *planned* | Every item has an evidence source assigned; none executed |

**What iteration 1 did establish about testability.** Every declared requirement, acceptance criterion and constraint has an assigned evidence source (Test Evaluation Summary — Testability): the portal's own behaviour closes on Test Cases against the CON-017 stand-ins and the hosted CI; NFR-001's two thresholds, NFR-002, NFR-007 and AC-001..AC-005 close only on human measurement on the corporate network and are bound to Transition T-1 (R010); the operational constraints close by inspection of the record. No declared item was found untestable for a reason the team could fix.

### Inception iteration 3 — test results

No test has been executed, in this iteration or in Inception at all, and none was planned for it. Nothing in the declared scope is implemented in Inception, so no Test Case exists to run. The Test Evaluation Summary stands with its mission, testability basis and testing risks, and claims no result for behaviour that does not exist.

| Signal | Observation | What it says |
|---|---|---|
| Build of `.github/workflows/ci.yml`, declared build of record from the Integrator: run 50516901981 at 0c1a5bab on `main` | success | The build environment stands up and produces the project's executable build. Nothing about behaviour |
| Build of `.github/workflows/ci.yml`, latest `main`-branch run: run 50531663753 at commit 47818c55 | success, started 2026-12-19 19:46:11Z, completed 2026-12-19 19:47:26Z | The head of `main` compiles and passes its pipeline; still no use case is exercised, so the run adds no behavioural evidence. The build-state question is carried by R011 (variance D) |
| SCM issue tracker, all states | no issue recorded | No defect and no change request has been raised |
| Test Evaluation Summary — Test Summary | every declared item at *planned*; its surface refreshed from the SCM this iteration | Every item has an evidence source assigned; none executed |

**What this iteration established about testability.** Nothing new: the Testability assessment of the Test Evaluation Summary stands. What changed is its observation surface — Document Control and the Test Summary build rows read from the SCM, and the Test Scope enumeration restated as the twelve components COMP-001..COMP-012 the Software Architecture Document declares. The build observation it records is superseded by the run the SCM reports now — R011, not a test result.

### Elaboration iteration 1 — test results

No Test Case reached Executed. Forty-six were designed and attempted; every one is Blocked, so there is no Pass and no Fail to record and no regression set — this is the first execution the catalog has had. The Test Evaluation Summary's mission verdict for this iteration is MISSION NOT YET MET, on the same evidence.

| Signal | Observation | What it says about the iteration |
|---|---|---|
| Build of `.github/workflows/ci.yml` at the head of `main` — `scm_get_build_status` | run 50531663753, commit 47818c55, success, completed 2026-12-19 19:47:26Z | The pipeline compiles the solution and passes its unit tests. The head build of record is run 50516901981 at commit 0c1a5bab; the condition that a run must describe the then-head is the Risk List's R011 row. A green run is not a test result for any Test Case |
| The three mechanism branches | `feature/E1-R006` (run 50611871635), `feature/E1-R008` (run 50611874414), `feature/E1-R001` (run 50611875992) — each success | Each branch builds; none is merged and none carries a mechanism that was exercised |
| Test Case § Architecture Test Execution Findings | 46 of 46 Blocked | No mechanism under test was exercised: the gateway never bound, the migration never applied, the script never run, the export never built |
| SCM issue tracker | five issues — #4, #5, #6, #7, #8 — all approved as Change Requests | The defect ledger is no longer empty; all five block EC-31 |
| Test Evaluation Summary — Test Summary | every declared item at *planned*; the Build of record row reads `run 50516901981, commit 0c1a5bab, success` | The evidence state of the iteration's mission is unchanged from planned |

**What the iteration established about testability.** Nothing new; the Inception Testability basis stands. What it established is the cost side of the gap: the CON-017 stand-ins the plan relied on were not enough — a stand-in that impersonates the adapter exercises nothing (Implementation Model#F3), a migration read as text fires no constraint (Implementation Model#F2), and a pipeline that provisions neither PostgreSQL 18 nor a directory cannot execute either mechanism (Issue #8). That is the substance of the five change requests the next iteration carries.

**Bound to later iterations, not verified here.** AC-001, AC-002 and AC-003 stay bound to Construction C-1 and C-2 and verified in Transition T-1; AC-004 to Transition T-1; AC-005's mechanism is specified and designed, was not exercised at E-1, and its execution carries into Elaboration E-2.

### Elaboration iteration 2 — test results

The executed evidence state and the per-case verdicts are the **Test Evaluation Summary's Test Summary section's** and the **Test Case artifact's** record; this block cites them and restates no count, no pass and no fail of its own. What this block states is what the evidence state means for the iteration.

| Signal | Observation | What it says about the iteration |
|---|---|---|
| Build of `.github/workflows/ci.yml` at the head of `main` | Cited from the Risk List's R011 row, the observation's owner — not restated here | A green run that carries no architectural mechanism is not a result for any Test Case. The condition that a run must describe the then-head is R011's |
| Issue #15 — the integration blocker | The three approved vehicles for UC-009, UC-007 and UC-001 are held on `src/Portal.Web/Program.cs` | The three subsystems the blocker names are exactly the three architecturally significant use cases. No mechanism reached the head, so none could be executed on the wire, script or export path |
| Test Case — Architecture Test Execution | The per-case verdicts are the Test Case artifact's record; its store half is executed and its wire, script and export paths are not | No Blocked verdict stands in for execution on the three named paths; the store half carries executed verdicts |
| SCM issue tracker, all states | The change requests #4..#8, the integration blocker #15, the assertions #17, #18, #19, the naming defect #20, and the self-audit process defects #9 and #14. **Issue #4 closed `cr:complete`** on PR #11 merged into iteration/E2 | The store half moved: the migration applies on a fresh PostgreSQL 18 and its unique indexes fire. The directory half and the page-script harness did not |
| Test Evaluation Summary § Test Summary | The executed evidence state of this mission, restated from its owners | The evidence state of the mission is unchanged for the three named paths; the defect posture is stated from the tracker rather than as an empty ledger |

**What the iteration established about testability.** The five change requests E-1 raised as the cost of the gap have been partly answered and the residual is now named precisely: the CI provisions the ephemeral PostgreSQL 18 and the migration applies (Issue #4 closed), but a run without the store would return silently (Issue #18), the assertions that make the supersession index, the featured trigger and the audit CHECK fire are missing (Issue #17), and the clocking guard's branches are asserted as SQL text only (Issue #19). A constraint read as text is not a constraint that fired — that is the test consequence these issues carry.

**Bound to later iterations, not verified here.** AC-001, AC-002 and AC-003 stay bound to Construction C-1 and C-2 and verified in Transition T-1; AC-004 to Transition T-1; AC-005's mechanism is designed, its store half applied, and its execution carries into the next Elaboration iteration with EC-31's wording intact.

### Elaboration iteration 3 — test results

The executed evidence state and the per-case verdicts are the **Test Evaluation Summary's Test Summary section's** and the **Test Case artifact's** record; this block cites them and restates no count, no pass and no fail of its own. What this block states is what that evidence means for the iteration.

| Signal | Observation | What it says about the iteration |
|---|---|---|
| Architecture Test Execution, this iteration | The per-case verdicts are the Test Case artifact's record — read at CI run 50650173709 on the composed candidate ref at e94517a2 and, for the store cases, at run 50634013952 on the head of `main` at 4734ab45 | An execution ran and produced verdicts, and it ran on a candidate ref that is not merged. A verdict on a candidate ref is not a result on the head of `main` |
| The one failing case | TC-056 fails — **Issue #27** approved by the CCB, `priority:high`, executor Implementer | The HR report page defaults a malformed month pair instead of refusing it. A payroll input CSV is produced for a month nobody asked for |
| **Issue #28** — twelve designed boundaries | approved `priority:high`, executor Tester | Twelve designed boundaries carry no executed assertion at the composed candidate ref: six no verdict, six an unexercised remainder |
| Build of `.github/workflows/ci.yml` at the head of `main` | Cited from the Risk List's R011 row, the observation's owner — not restated here | A green run that carries no architectural mechanism is not a result for any Test Case. The condition that a run must describe the then-head is R011's |
| Issue #26 — the E-3 integration blocker | PR #24 `CHANGES_REQUESTED` on Implementation Model#F7; `iteration/E3` carries no commit | The three subsystems the blocker holds are UC-001, UC-007 and UC-009. No mechanism reached the head, so no result exists there |
| SCM issue tracker, all states | The registry the Change Request artifact publishes: the change requests #5, #6, #7, #8, #15, #17, #18, #19, #20, #26, #27, #28 and the closed #4; the self-audit process defects | Priority is the Change Control Manager's; the live state machine is the tracker |
| Test Evaluation Summary — mission verdict | **MISSION NOT YET MET** | R008 is partially proven at the store; R001 and R006 are unproven; the CSV export contract has no executed evidence |

**What the iteration established about testability.** Nothing new — the Testability basis stands. What it established is where the residual sits: the composed candidate ref exists, its CI run is green on its head, and an execution produced verdicts against it. What it did not establish is a result on the head of `main`, because the merge was refused on a Major finding about how the composition root is written. The twelve unasserted boundaries Issue #28 names and the failing report-page case Issue #27 names are the two test-side findings the iteration leaves.

**Bound to later iterations, not verified here.** AC-001, AC-002 and AC-003 stay bound to Construction C-1 and C-2 and verified in Transition T-1; AC-004 to Transition T-1; AC-005's mechanism is composed and its client half is not exercised — it carries into the next Elaboration iteration with EC-31's wording intact.

### Elaboration iteration 4 — test results

The executed evidence state and the per-case verdicts are the **Test Evaluation Summary's Test Summary section's** and the **Test Case artifact's** record; this block cites them and restates no count, no pass and no fail of its own. What this block states is what that evidence means for the iteration.

| Signal | Observation | What it says about the iteration |
|---|---|---|
| Architecture Test Execution, this iteration | The per-case verdicts are the Test Case artifact's record, read at CI run 50773104620 on `iteration/E3` at a67c82ca — the merged iteration branch, the first execution on a ref that carries the composition | The execution ran on the merged iteration branch and not on the head of `main`. A verdict on an iteration branch is not a result on the head |
| TC-056 — the failing case E-3 raised | Moved from Fail to Pass — **Issue #27 closed `cr:complete`** on its verification row (the HR report page refuses every malformed month reference inline) | The one fail the E-3 execution produced is closed on its own evidence |
| TC-057 — the one failing case now | **Issue #34** approved `priority:medium`, executor Test Designer — the case's designed expectation presumes a default month the UC-009 A8 refusal forbids | The Fail is recorded against the case design, not the implementation; no production code change is implied and no release is held |
| **Issue #35** — three AC-005 client boundaries | approved `priority:high`, executor Tester — a 401 session expiry inside the hold, a held press under the next employee's session, a client timestamp away from the server's clock | The script harness executes the page script and does not yet drive these three; a defect on any of them would ship green |
| **Issue #28** — designed boundaries | Still open — the assertion each of the named cases needs to reach its verdict | A designed boundary with no assertion cannot fail |
| Build of `.github/workflows/ci.yml` at the head of `main` | Cited from the Risk List's R011 row, the observation's owner — not restated here | A green run that carries no architectural mechanism is not a result for any Test Case. The condition that a run must describe the then-head is R011's |
| Iteration-close pull request | PR #33 (`iteration/E3` → `main`) is open; PR #24 is merged into `iteration/E3` | The composition reached the iteration branch; the head carries no architectural mechanism, so no executed result exists there |
| SCM issue tracker, all states | The registry the Change Request artifact publishes: #26 and #27 closed; #35, #34 and #28 approved and open; #5, #6, #7, #8, #15, #17, #18, #19, #20 open; the self-audit process defects triaged as non-CRs | Priority is the Change Control Manager's; the live state machine is the tracker |
| Test Evaluation Summary — mission verdict | MISSION NOT YET MET | No merged ref carries the mechanisms; the Test Summary is the subject of the open finding Test Evaluation Summary#F9 |

**What the iteration established about testability.** Nothing new — the Testability basis stands. What it established is that the composition can merge over one composition root and run green there, and that the regression set re-runs with no case that had passed at the E-3 execution having regressed: the risk the composition root carried (R014) is now measured by execution on the iteration branch rather than by a code review alone. What it did not establish is a result on the head of `main`, because the iteration-close pull request is open.

**The Test Summary has not been restated over this iteration's execution.** Test Evaluation Summary#F9 (Minor, contained-defect, occurrence 2, owner Test Manager) stands open in the findings ledger at this assessment: the Test Summary and Defects and Incidents still carry the E-3 execution surface and the E-3 tracker read. EC-31's second half turns on this and does not read met until the Test Manager's next turn restates it — the Test Case artifact, the owner of the per-case verdicts, records this iteration's execution.

**Bound to later iterations, not verified here.** AC-001, AC-002 and AC-003 stay bound to Construction C-1 and C-2 and verified in Transition T-1; AC-004 to Transition T-1; AC-005's mechanism is composed over one composition root and its client half executes on the iteration branch — it carries into the next Elaboration iteration with EC-31's wording intact.

### Construction iteration 1 — test results

The executed evidence state and the per-case verdicts are the **Test Evaluation Summary's Test Summary section's** and the **Test Case artifact's** record; this block cites them and restates no count, no pass and no fail of its own. What this block states is what that evidence means for the iteration.

| Signal | Observation | What it says about the iteration |
|---|---|---|
| The C-1 test execution | Read at CI run 50816295162 on `iteration/C1` at e546217c, success — the per-case verdicts are the Test Case artifact's record, its Test Execution Findings — Construction iteration 1; the mission verdict is the Test Evaluation Summary's — **MISSION NOT YET MET** | The execution ran and produced verdicts **at the iteration ref**. A verdict read at an iteration ref is not a verdict on the head of `main`, and EC-65 names the head |
| The three named paths | The AC-005 retry and duplicate-rejection path, the empty AD attribute over the wire and the CSV export contract each carry executed verdicts at that ref — with the AC-005 client boundaries Issue #35 names, the 401 scenario Issue #41 names and the Madrid month boundary Issue #40 names undriven | The three paths are executed; each has a named, recorded remainder rather than a blanket Blocked |
| The store constraints | The unique index on the idempotency key and the root index fired on the ephemeral PostgreSQL 18 — the Test Evaluation Summary's Test Summary section records it. `trg_clocking_record_guard` has never fired (Issue #19); `ck_audit_subject` and the featured trigger have never fired (Issue #17); the suite returns silently when the test store is absent (Issue #18) | R008 lost the idempotency half of its cause to a test result and keeps the day-rule half; the residual is R016 |
| The regression set | Re-read at the iteration ref with no case that had passed at the Elaboration execution having regressed — the Test Case artifact's record | Nothing the architecture baseline carried was broken by the increment |
| Build of `.github/workflows/ci.yml` at the head of `main` | Run 50782130326 at 9dd742cb, success — a run that describes the head, read from the Risk List's R011 row, the observation's owner, not restated | A green run that carries the E-4 composition is not a result for any C-1 Test Case. The head does not carry `ClockingModule.cs`'s 401 translation or the script harness's newer scenarios |
| `iteration/C1` | Run 50816295162 at e546217c, success | The ref the verdicts were read at is green |
| Iteration-close pull request | `PR #39` (`iteration/C1` → `main`) is open at e546217c; its gate verdict is changes requested on build structure | The increment has not reached the head, so no executed result exists there |
| SCM issue tracker, all states | 28 issues — 25 open, 3 closed — the registry the Change Request artifact publishes; #40 and #41 raised by this execution, #34 closed | Priority is the Change Control Manager's; the live state machine is the tracker |
| Test Evaluation Summary | 94 designed cases TC-001..TC-094; the C-1 execution recorded in the Test Case artifact; the mission verdict MISSION NOT YET MET | The cases exist for the three use cases and the mechanism set; the artifact owns each verdict |

**What the iteration established about testability.** Nothing new — the Testability basis stands. What it established is that the increment's own behaviour can be executed end to end against the CON-017 stand-ins on the hosted CI: the script harness drives the page script, the gateway binds to the stand-in directory over TCP, the migration applies to the ephemeral PostgreSQL 18 and its two unique indexes fire, and the export contract executes. What it did not establish is a result on the head of `main`, because the iteration-close pull request is open on one build-structure remediation.

**The residual risk the open defects carry, and the risk it raised.** Three defect classes carry it and none is visible on a screen: the store constraints that have never fired (Issues #17, #19), the suite that returns silently when the store is absent (Issue #18), and the designed boundaries with no assertion (Issue #28, #35, #40, #41). Against these stands the narrower exposure on the AC-005 client boundaries (Issue #35). R016 is raised on that evidence at this close — P3 × I4 = 12, Significant, avoid, its stage the Tester's Test Execution and the Test Designer's Test Cases. The residual-risk statement is the Test Evaluation Summary's Conclusions; this block cites it and does not restate it.

**Bound to later iterations, not verified here.** AC-001, AC-002 and AC-003 stay bound to the human round and to Transition T-1; AC-004 to Transition T-1; AC-005's mechanism carries executed verdicts at the iteration ref and its 5-minute boundary on the corporate network stays bound to Transition T-1 (R010). AC-002's use cases are Construction C-2's. No acceptance criterion was re-bound and none was waived.

```plantuml
@startuml
title Portal — Construction C-1 evidence state: the two refs, what each carries and where the verdicts were read

skinparam classAttributeIconSize 0

package "iteration/C1 — the iteration ref" as BR {
  class "CI run 50816295162 · e546217c · success" as RUN {
    carries : the C-1 slice — the clocking page with current-month history
    and the page-level script, the clocking POST answering 400, 401, 409 and 200,
    the directory page and the gateway binding over TCP, the HR monthly export
    and its month guard; the Node 22 script harness
    verdicts read here : the Test Case artifact — Test Execution Findings
  }
}

package "main — the head of main" as MAIN {
  class "CI run 50782130326 · 9dd742cb · success" as HEAD {
    carries : the E-4 composition — four modules over one composition root
    read live : ClockingModule.cs carries the 409 catch only and no 401
    translation; the script harness carries six scenarios
    therefore : the C-1 increment is not on this ref
  }
}

class "EC-65 — executed results on the head" as EC65 {
  condition : a verdict read at a ref that is not the then-head of main
  does not close the criterion
  verdict : PARTLY MET at this close
}

class "The gate verdict on PR 39" as GATE {
  verdict : changes requested on build structure
  one remediation : delete github/workflows/ci.yml and its directory
}

RUN --> EC65 : verdicts read here
HEAD --> EC65 : no verdict read here
GATE --> RUN : holds the merge to main

note bottom of EC65
  R016 is raised on this evidence state: a designed boundary with no
  assertion cannot fail, so a defect on any of them ships green.
end note
@enduml
```

### Construction iteration 2 — test results

The executed evidence state and the per-case verdicts are the **Test Evaluation Summary's Test Summary section's** and the **Test Case artifact's** record; this block cites them and restates no count, no pass and no fail of its own. What this block states is what that evidence means for the iteration — and this iteration executed nothing new.

| Signal | Observation | What it says about the iteration |
|---|---|---|
| The planned execution | No execution ran on an increment of this iteration: the news family is on no ref (`iteration/C2` carries no commit and no CI run — the Test Evaluation Summary's live read) and the C-1 increment is on `iteration/C1`, not on the head | Nothing was delivered this iteration to execute. The per-case verdicts of record remain the Test Case artifact's Test Execution Findings for Construction iteration 1 |
| `iteration/C1` | Read live: run 50843845889 at 766a61b2, success — a later head than the run first read, with nothing having regressed on that movement | The iteration ref the C-1 verdicts were read at is green at a later head. A green run on an iteration branch is not an executed verdict on the head of `main` |
| `iteration/C2` | Read live: no CI run — the branch carries no commit | The C-2 increment is on no ref: no news component (COMP-005), no audit writer (COMP-009), no `news_item` or `audit_record` repository, no news page, no news suite — **Issue #45**, approved `priority:critical`, executor Implementer |
| Build of `.github/workflows/ci.yml` at the head of `main` | Read live from the Risk List's R011 row, the observation's owner — run 50854079421 at commit f119910b, success, completed 2026-12-21 17:09:07Z, not restated | A green run that carries the E-4 composition is not a result for any Test Case. The head does not carry `ClockingModule.cs`'s 401 translation or the harness's newer scenarios |
| Iteration-close pull request | `PR #39` (`iteration/C1` → `main`) is open; its gate verdict stands at changes requested on build structure; the duplicate file reads an emptied file and not a deletion | The increment has not reached the head, so no executed result exists there. No baseline is tagged |
| The store constraints and the assertions | The evidence state is the Test Evaluation Summary's Test Summary section's record; Issue #18's silent return stands, and the assertions Issues #17, #19, #28, #35, #40 and #41 name carry no executed verdict | R016's avoid stage did not execute. A designed boundary with no assertion cannot fail, so a defect on any of them would still ship green |
| SCM issue tracker, all states | The registry the Change Request artifact publishes: Issues #44 and #45 raised this iteration and approved `priority:critical` with the Implementer as executor; #40, #41, #35, #28, #15, #18, #17, #19 and #20 approved and open; #34 closed `cr:complete` | Priority is the Change Control Manager's; the live state machine is the tracker. The CCB raised the two blockers to critical in the same turn it was told of them |
| Test Evaluation Summary — mission verdict | **MISSION NOT MET for Construction iteration 2** | The evidence that closes the mission is named in the summary's Conclusions: the merge onto the head, the three named paths read there, and the news family built and executed |

**What the iteration established about testability — one thing, and it is negative.** Nothing new can be asserted about the mechanisms that was not already asserted at the C-1 close: the increment did not move. What the iteration established is that its own declared increment has no executable surface at all — the news family is on no ref, so the news cases are Blocked on absence of the component rather than on an unasserted boundary. That distinction matters for the next iteration: the news family's cases need no new assertion to leave Blocked, they need the component built.

**The residual risk the open defects carry, and the risk that carries it.** The evidence state is unchanged from the C-1 close: the store constraints that have never fired (Issues #17, #19), the suite that returns silently when the store is absent (Issue #18), and the designed boundaries with no assertion (Issues #28, #35, #40, #41). R016 is re-read on that state at this close and stands open at Significant (P3 × I4 = 12), `avoid`, its stage unexecuted. The residual-risk statement is the Test Evaluation Summary's Conclusions; this block cites it and does not restate it.

**Bound to later iterations, not verified here.** AC-001, AC-002 and AC-003 stay bound to the human round and to Transition T-1; AC-004 to Transition T-1; AC-005's mechanism carries executed verdicts at the iteration ref and its 5-minute boundary on the corporate network stays bound to Transition T-1 (R010). No acceptance criterion was re-bound and none was waived.

```plantuml
@startuml
title Portal — Construction C-2 evidence state: the three refs, what each carries, and where the verdicts were read

skinparam classAttributeIconSize 0

package "iteration/C1 — the C-1 increment, the ref of record" as BR {
  class "CI run 50843845889 · 766a61b2 · success" as RUN {
    carries : the four modules over one composition root;
    the clocking POST answering 401 for a claim-absent session;
    the directory page; the HR monthly export and its month guard;
    the six-scenario Node 22 script harness
    verified this iteration : the 401 translation on the integration line
    is in the file state (Implementation Model F10)
    verdicts of record : the Test Case artifact —
    Test Execution Findings, Construction iteration 1
  }
}

package "iteration/C2 — the C-2 iteration branch" as C2 {
  class "No branch, no CI run" as NONE {
    state : scm_get_build_status returns no run for iteration/C2
    reads this turn : no News area in src/Portal.Api, no news page,
    no news test suite, no audit writer (Issue 45)
    therefore : the news family's cases are Blocked on absence of the
    component, not on an unasserted boundary
  }
}

package "main — the head of main" as MAIN {
  class "CI run 50854079421 · f119910b · success" as HEAD {
    carries : the E-4 composition — four modules over one composition root
    read live this turn : the C-1 increment is not merged to this ref
  }
}

class "EC-65 — executed results on the head" as EC65 {
  condition : a verdict read at a ref that is not the then-head of main
  does not close the criterion
}

RUN --> EC65 : verdicts read here
HEAD --> EC65 : no verdict read here
C2 --> EC65 : the C-2 increment is on no ref

note bottom of EC65
  The head-of-main build observation is the Risk List's R011 row,
  read live this turn at run 50854079421 on commit f119910b.
end note
@enduml
```

## External Changes
**No change request was raised this iteration.** No Change Request artifact exists in the project; the Change Control Manager's work item records its absence rather than an omission. Every open change request is therefore zero, and there is no N+1 adjustment to schedule from one.

**The one stakeholder order this iteration ran on.** At the LCO re-review of iteration 2 the stakeholder withheld the sanction a second time and ordered the team to fix the current findings. That order is not a change request and changes no declared scope: the iteration added no use case, dropped none and cut none.

**What moved, and it moved outside the baseline.** One fact of observable state: the project build's run at the head of `main` — 50531663753 at commit 47818c55, success — sits ahead of the declared build of record, run 50516901981 at commit 0c1a5bab. Registered as variance D and carried as R011 at Moderate. It changes no declared requirement or constraint and it is not a change request.

**No finding changed the declared scope.** Every finding the LCO re-review left open is a correction inside the baseline — one Major on the Use-Case Model and six Minors across the Vision, the Use-Case Model, the Software Architecture Document, the Risk List and the Test Evaluation Summary. Each correction is in its artifact; each finding's closure is the Reviewer lens's act at the review that follows.

**Upstream declarations that did not move.** `business-process-led = false` and `real-time-system = false` stand; the Business Process Analyst and the Capsule Designer took no turn. All six OPTIONAL triggers were re-read this iteration through the oracle and remain `fired = false`. The version policy (.NET 10, PostgreSQL 18 major pinned, current Chrome and Edge) stands and binds the Elaboration architecture baseline. The declared scope, the eleven use cases and the five acceptance criteria are unchanged.

### Inception iteration 1 — external changes as recorded

**No change request was raised in iteration 1.** The Change Request ledger was not opened — no change request exists.

**No stakeholder answer changed the baseline during the iteration.** Thirteen human interactions were recorded as taken; the measured waiting time for them is 0:00:00 of queue time.

**The end-of-iteration gate was asked once and its sanction was withheld.** The Management Reviewer put the LCO question to STK-001 after the review: the declared scope and objectives were confirmed, and the sanction to advance past the LCO into Elaboration was refused, with two Major findings open on the Software Architecture Document. The refusal states no condition and mints no finding; its consequence was that the phase took a second Inception iteration (R012). The queue time of that gate is not measured in this record.

**What moved outside the baseline in iteration 1.** Two facts of state, both from the SCM: the project build's head-of-branch run was cancelled (R011), and the Test Evaluation Summary existed where the plan did not expect a document yet (variance B). Neither changed a declared requirement or constraint.

**Upstream declarations that did not move.** `business-process-led = false` and `real-time-system = false` stood; the Business Process Analyst and the Capsule Designer took no turn. All six OPTIONAL triggers evaluated `fired = false`. The version policy stood.

### Inception iteration 2 — external changes as recorded

**No change request was raised this iteration.** No Change Request artifact exists in the project; the Change Control Manager's work item records its absence rather than an omission. Every open change request is therefore zero, and there is no N+1 adjustment to schedule from one.

**No stakeholder answer changed the baseline during the iteration.** Thirteen human interactions were recorded as taken; the measured waiting time for them is 0:00:00 of queue time. The one pending stakeholder act is the LCO confirmation gate, which follows this assessment.

**What moved, and it moved outside the baseline.** One fact of observable state: the project build's run at the head of `main` — 50524126436 on commit 33b0ec20 — ended cancelled, while the declared build of record stands at the earlier commit 0c1a5bab. Registered as variance C and carried as R011 at Significant. It changes no declared requirement or constraint and it is not a change request.

**No finding changed the declared scope.** The four findings the LCO review recorded are corrections inside the baseline, not scope changes: two Major on the Software Architecture Document and two Minor on the Development Case and the Use-Case Model. Their corrections are in the artifacts; their closure is the Reviewer lens's act at the review that follows.

**Upstream declarations that did not move.** `business-process-led = false` and `real-time-system = false` stand; the Business Process Analyst and the Capsule Designer took no turn. All six OPTIONAL triggers were re-read this iteration via the oracle and remain `fired = false`. The version policy (.NET 10, PostgreSQL 18 major pinned, current Chrome and Edge) stands and binds the Elaboration architecture baseline. The declared scope, the eleven use cases and the five acceptance criteria are unchanged.

### Elaboration iteration 1 — external changes

**Five change requests were raised, all approved by the Change Control Manager on 2026-12-20, none closed.** Each blocks exit criterion EC-31 and each is an N+1 adjustment for its Owner role.

| Issue | Owner role | Priority | Severity | Change required | N+1 adjustment it forces |
|---|---|---|---|---|---|
| #4 | Implementer | critical | major | Create role `portal_app` from configuration (CON-017) before the GRANTs so `0001_baseline.sql` applies in one transaction on a fresh PostgreSQL 18 | First work item of Implementation in E-2: the migration must apply before any store constraint can fire |
| #8 | Integrator | critical | major | Add the CI services the evaluation mission's Test configurations require: an ephemeral PostgreSQL 18 container with `0001_baseline` applied, a stand-in directory the gateway binds to over TCP, and the runtime a page-script harness needs | First work item of the Integration line in E-2: no executed result is possible until the pipeline provisions them |
| #5 | Tester | high | major | Replace the substring assertion on `clocking-retry.js` with executed evidence — a harness that runs the script for TC-001 and TC-003 | E-2 Test work: the AC-005 retry path cannot leave Blocked without it |
| #7 | Tester | high | major | A stand-in directory the gateway binds to over TCP (CON-017) and the integration Test Cases TC-014, TC-015, TC-019 driving the read over the wire | E-2 Test work: the empty job title and extension entry is the R001 mechanism |
| #6 | Implementer | high | major | Build the CSV export to its baselined contract (FR-009, SS-07) and produce the executed Test Cases TC-020..TC-032 | E-2 Implementation work: COMP-004 exists on no ref and is the UC-009 mechanism |

**Priority is the CCB's, severity the submitter's.** Two items are `critical` because they block the store half of every architectural mechanism and gate the other three (#8 provisions the services, #4 makes the migration apply at all); three are `high` because each blocks one of the three executed results EC-31 names. Severity stayed `major` in all five, as declared. No CR was deferred and none rejected. No approved CR is closed at this point: PRs #1, #2 and #3 are open and reference no issue, so none of the five reaches `cr:complete`.

```plantuml
@startuml
title Portal — the five approved change requests and the exit criterion each unblocks (Elaboration E-1)

skinparam classAttributeIconSize 0

class "EC-31 — first executed results\nfor the AC-005 retry, the empty AD attribute\nand the CSV contract" as EC31

class "#4 Implementer — priority:critical\nrole portal_app created before the GRANTs,\nso 0001_baseline applies in one transaction" as C4
class "#8 Integrator — priority:critical\nCI services: ephemeral PostgreSQL 18,\nstand-in directory, script runtime" as C8
class "#5 Tester — priority:high\nclocking-retry.js exercised by a harness\nfor TC-001 and TC-003" as C5
class "#7 Tester — priority:high\nstand-in directory over TCP;\nTC-014, TC-015, TC-019 over the wire" as C7
class "#6 Implementer — priority:high\nCOMP-004 CSV export to the declared\ncontract; TC-020..TC-032" as C6

C4 --> EC31 : the store half of every mechanism
C8 --> EC31 : the CI services all three rest on
C5 --> EC31 : the AC-005 retry path
C7 --> EC31 : the empty-attribute LDAP read
C6 --> EC31 : the CSV contract

note bottom of EC31
  All five CRs were approved by the Change Control Manager on 2026-12-20,
  each with its executor named. None is closed: PRs #1, #2 and #3 are open
  and reference no issue.
end note
@enduml
```

**What moved outside the baseline, and it is not a change request.** Two facts of observable state, both registered as risks rather than as scope changes: the head of `main` carries the web scaffold only while the three mechanisms sit on unmerged branches (R011's avoid stage did not execute; the first merge is R014); and the audit subject columns reached TBL-004 and not CLS-025 (R013's avoid stage did not land). Neither changes a declared requirement or constraint.

**No stakeholder answer changed the baseline during the iteration.** Twenty-three human interactions were recorded as taken; the measured waiting time for them is 0:00:00 of queue time. The one pending stakeholder act is the LCA confirmation gate, which follows this assessment.

**No finding changed the declared scope.** Every finding open at this close is a correction inside the baseline — five Major findings on the Implementation Model and four Minor/Info records on the Iteration Plan and the Test Evaluation Summary. None names a scope change.

**Upstream declarations that did not move.** `business-process-led = false` and `real-time-system = false` stand; the Business Process Analyst and the Capsule Designer took no turn. The OPTIONAL artifacts whose triggers did not fire stay omitted. The version policy (.NET 10, PostgreSQL 18 major pinned, current Chrome and Edge) stands. The declared scope, the eleven use cases and the five acceptance criteria are unchanged: no use case was cut, deferred or added.

### Elaboration iteration 2 — external changes

**Nine change requests were dispositioned by the CCB this iteration and one was closed.** Every open change request is an N+1 adjustment for its Owner role; the ledger is the Change Request artifact and the live state machine is the SCM issue tracker.

| Issue | Owner role | Priority | Change required | N+1 adjustment it forces |
|---|---|---|---|---|
| #15 | Implementer | critical | Rebase the three head branches (PRs #10, #12, #13) onto the iteration/E2 head so they compose over one composition root: `Program.cs` registering the identity, directory, clocking and export modules, `appsettings.json` keeping Identity, Ldap and Store together; PR #10's branch reissued under a conforming name in the same rebase (Issue #20) | **The first work item of the next iteration's Implementation line.** Nothing else executes until it lands: it holds UC-001, UC-007 and UC-009 |
| #18 | Tester | critical | Replace the silent `return` when the test store is absent with an explicit failure | The store evidence the LCA gate reads is sound only if a run without the store fails |
| #17 | Tester | high | Assertions that make `ux_clocking_supersedes`, `ux_news_item_featured`, `trg_news_item_featured_clear` and `ck_audit_subject` fire on the live PostgreSQL 18 | The store invariants of CON-003 and SS-12 are unproven until these fire |
| #19 | Tester | high | Assertions that fire `trg_clocking_record_guard` in its three branches, the CHECKs, the two foreign keys and the audit privilege half | CON-001's day rule is unproven at the store until these fire |
| #20 | Implementer | low | Reissue `feature/E2-uc009-clocking-report-export` under a name conforming to a published pattern at the Issue #15 rebase — never renamed in place | Non-blocking; rides the same rebase |
| #5 | Tester | high | Executed evidence for the AC-005 retry path — a harness that runs `clocking-retry.js` for TC-001 and TC-003. Vehicle PR #13 (Issue #15) | Still open — EC-31 cannot close without it |
| #6 | Implementer | high | Build COMP-004 Clocking Report Export to its baselined contract (FR-009, SS-07) and produce TC-020..TC-032. Vehicle PR #10 (Issue #15) | Still open — the UC-009 mechanism exists on no ref the head carries |
| #7 | Tester | high | Stand-in directory the gateway binds to over TCP (CON-017) and TC-014, TC-015, TC-019 over the wire. Vehicle PR #12 (Issue #15) | Still open — the R001 mechanism is still never exercised |
| #8 | Integrator | critical | The directory half of the CI verification: a stand-in directory the gateway binds to over TCP on the build | Still open — the store half landed, the directory half did not |

**#4 is closed `cr:complete`** — the migration applies on a fresh PostgreSQL 18 in one transaction and two unique indexes fire (PR #11 merged into iteration/E2). **#5, #6, #7 and #8 are left open on their verification criterion**, not deferred and not rejected: each names the merged PR that would close it and none exists.

**Two self-audit process defects were raised.** Issues #9 (Reviewer, Elaboration iteration 1) and #14 (Code Reviewer, Elaboration iteration 2) are process-defect records; the Change Control Manager triaged them as not change requests and minted no CR from them.

**What moved outside the baseline, and it is not a scope change.** Two facts of observable state, each registered as a risk rather than as a change request: R014 materialised as Issue #15 — the three mechanism branches refused on one composition root — and the head of `main` therefore still carries the web scaffold only (R011's avoid stage outstanding). Neither changes a declared requirement or constraint.

**No stakeholder answer changed the baseline during the iteration.** Twenty-three human interactions were recorded as taken; the measured waiting time for them is 0:00:00 of queue time. The one pending stakeholder act is the LCA confirmation gate, which follows this assessment.

**No finding changed the declared scope.** Every finding open at this close is a correction inside the baseline — six Major and three Minor records listed in Rework Required below. None names a scope change.

**Upstream declarations that did not move.** `business-process-led = false` and `real-time-system = false` were re-recorded this iteration; the Business Process Analyst and the Capsule Designer took no turn. All six OPTIONAL triggers were re-read through the oracle and reported not fired; none of the six optional artifacts is produced. The version policy (.NET 10, PostgreSQL 18 major pinned, current Chrome and Edge) stands. The declared scope, the eleven use cases and the five acceptance criteria are unchanged: no use case was cut, deferred or added, and no agent role was added.

### Elaboration iteration 3 — external changes

**The CCB dispositioned this iteration's change requests and closed none.** Every open change request is an N+1 adjustment for its Owner role; the ledger is the Change Request artifact and the live state machine is the SCM issue tracker.

| Issue | Owner role | Priority | Change required | N+1 adjustment it forces |
|---|---|---|---|---|
| #26 | Implementer | critical | Close Implementation Model#F7 on PR #24 — move the `/api/clocking/press` mapping out of `Program.cs` into a `ClockingModule` extension called as one line beside the other module calls, and drop the `using` directives; then PR #24 merges into `iteration/E3` and the iteration-close pull request is opened | **The first work item of the next iteration's Implementation line.** Nothing merges before it: EC-30, EC-41 and EC-42 cannot close until PR #24 merges |
| #27 | Implementer | high | `DefaultMonth()` refuses every malformed month reference with the inline refusal of UC-009 A8; neither `MonthOverviewAsync` nor `ExportMonthAsync` is called | The HR report page must not produce a CSV for a month nobody asked for — TC-056's failing case is the evidence |
| #28 | Tester | high | The assertion each of the twelve named cases needs to reach its verdict | Twelve designed boundaries have no executed assertion at the composed candidate ref; they close as assertions land |
| #15 | Implementer | critical | Rebase the three approved branches over one composition root | Rides the same merge as #26 — #15's verification row is met by the merge #26 unblocks |
| #18 | Tester | critical | Replace the silent `return` when the test store is absent with an explicit failure | A run without the store must fail, not report green |
| #17 | Tester | high | Assertions that make `ux_clocking_supersedes`, `ux_news_item_featured`, `trg_news_item_featured_clear` and `ck_audit_subject` fire on the live PostgreSQL 18 | The store invariants of CON-003, CON-021 and NFR-003 stay unproven until these fire |
| #19 | Tester | high | Assertions that fire `trg_clocking_record_guard` in its three branches, the CHECKs, the two foreign keys and the audit privilege half | CON-001's day rule is unproven at the store until these fire |
| #20 | Implementer | low | Reissue the branch under a conforming name at the rebase — never renamed in place | Non-blocking; it rides the merge |
| #5, #6, #7, #8 | Tester, Implementer, Tester, Integrator | high | Executed evidence for the AC-005 retry path, the CSV export contract, the stand-in directory over TCP, the directory half of the CI verification | Each stays open on its verification row: no merged PR links any of them, held behind #26 |

**#4 is closed `cr:complete`** — the migration applies on a fresh PostgreSQL 18 and the two unique indexes fire (PR #11 merged into `iteration/E2`). **None was deferred and none rejected**; every open one names the reason it stays open.

**The self-audit process defects the tracker carries are not change requests**, and the CCB minted no CR from them.

**What moved outside the baseline, and it is not a scope change.** Two facts of observable state, each registered as a risk rather than as a change request: the composed candidate ref PR #24 exists with CI run 50650173709 green on its head and is held CHANGES REQUESTED by Issue #26, so `iteration/E3` carries no commit and the head of `main` still carries no architectural mechanism (R014 and R011); and TC-056 fails at the HR report page (Issue #27). Neither changes a declared requirement or constraint.

**No stakeholder answer changed the baseline during the iteration.** Twenty-three human interactions were recorded as taken; the measured waiting time for them is 0:00:00 of queue time. The one pending stakeholder act is the LCA confirmation gate, which follows this assessment.

**No finding changed the declared scope.** Every finding open at this close is a correction inside the baseline or a trace registration — none names a scope change.

**Upstream declarations that did not move.** `business-process-led = false` and `real-time-system = false` stand; the Business Process Analyst and the Capsule Designer took no turn. The OPTIONAL artifacts whose triggers did not fire stay omitted. The version policy (.NET 10, PostgreSQL 18 major pinned, current Chrome and Edge) stands. The declared scope, the eleven use cases and the five acceptance criteria are unchanged: no use case was cut, deferred or added, and no agent role was added.

### Elaboration iteration 4 — external changes

**The CCB dispositioned this iteration's change requests and closed two.** Every open change request is an N+1 adjustment for its Owner role; the ledger is the Change Request artifact and the live state machine is the SCM issue tracker.

| Issue | Owner role | Priority | Change required | N+1 adjustment it forces |
|---|---|---|---|---|
| #35 | Tester | high | Three further harness scenarios and their facts: TC-047 a session expiring at 120 s of the hold; TC-067 a held press delivered under the next employee's session; TC-068 a client timestamp away from the server's clock | The script harness executes the page script and does not drive these three; they close as the Tester's next turn |
| #34 | Test Designer | medium | Restate TC-057 to the declared UC-009 A8 refusal and the inline-refusal state the page renders, or retire it as covered by TC-056 | The one failing case is a case-design defect, not an implementation defect; no release is held |
| #28 | Tester | high | The assertion each of the named cases needs to reach its verdict | A designed boundary with no assertion cannot fail |
| #5, #7 | Tester | high | The executed evidence is satisfied at CI run 50773104620; what remains is the merge of PR #13 and PR #12 | Each closes when its linked pull request merges — the closure guard refuses while one is open |
| #6 | Implementer | high | The store-side half of the month read: `NpgsqlClockingRepository`'s Europe/Madrid month window asserted against PostgreSQL 18 | Verification criterion not met; the export contract executes and the store-side read is unasserted |
| #8 | Integrator | high | The criterion requires a green run at the then-head of `main` in which a store constraint fires and a gateway binds | PR #33 is open; the merged iteration branch is not merged to `main` yet |
| #15, #17, #18, #19, #20 | Implementer, Tester | critical / high / low | The rebase over one composition root; the assertions that fire the store constraints; the explicit failure when the store is absent; the guard branches and CHECKs; the branch name | Each stands open on its own criterion and closes as its executor's next turn lands it |

**#26 and #27 are closed `cr:complete`** — #26 on the composition of the four modules over one composition root on the merged iteration branch (PR #24 merged; PR #33 open), #27 on TC-056 reaching Pass at CI run 50773104620. **None was deferred and none rejected**; every open one names the reason it stays open.

**The self-audit process defects the tracker carries are not change requests**, and the CCB minted no CR from them.

**What moved outside the baseline, and it is not a scope change.** One fact of observable state, registered as a risk rather than as a change request: the composition merged into `iteration/E3` and the iteration-close pull request PR #33 (`iteration/E3` → `main`) is open, so the head of `main` still carries no architectural mechanism (R014 re-scored Moderate on the merge, R011's avoid stage outstanding). It changes no declared requirement or constraint.

**No stakeholder answer changed the baseline during the iteration.** Twenty-four human interactions were recorded as taken; the measured waiting time for them is 0:00:00 of queue time. The one pending stakeholder act is the LCA confirmation gate, which follows this assessment.

**No finding changed the declared scope.** Every finding open at this close is a correction inside the baseline — the Reviewer lens's four contained findings on the Software Architecture Document and the Design Model, the Test Manager's Test Evaluation Summary#F9, and the Code Reviewer's Implementation Model#F10 newly recorded. None names a scope change.

**Upstream declarations that did not move.** `business-process-led = false` and `real-time-system = false` stand; the Business Process Analyst and the Capsule Designer took no turn. The OPTIONAL artifacts whose triggers did not fire stay omitted. The version policy (.NET 10, PostgreSQL 18 major pinned, current Chrome and Edge) stands. The declared scope, the eleven use cases and the five acceptance criteria are unchanged: no use case was cut, deferred or added, and no agent role was added.

### Construction iteration 1 — external changes

**The CCB dispositioned this iteration's change requests and closed one.** Every open change request is an N+1 adjustment for its Owner role; the ledger is the Change Request artifact and the live state machine is the SCM issue tracker.

| Issue | Owner role | Priority | Change required | N+1 adjustment it forces |
|---|---|---|---|---|
| #40 | Tester | high | One assertion at the injected clock 2026-06-30T22:30:00Z reading the `(year, month)` pair the page passes to INT-001 `CurrentMonthHistoryAsync` and the rendered next-month history row | The page's month resolution is exercised at a mid-month instant only; a regression to the UTC month would ship green |
| #41 | Tester | medium | One further harness scenario answering a 401 and one fact reading it — the 4xx class terminal, pending press cleared, zero timers, no retry, no report-to-HR notice | The 401 answer on the clocking POST has no script-harness scenario; it rides the same harness file Issue #35 orders |
| #35 | Tester | high | Three further harness scenarios — TC-047 a session expiring at 120 s of the hold; TC-067 a held press under the next employee's session; TC-068 a client timestamp away from the server's clock | Three AC-005 client boundaries are not driven; a defect on any of them would ship green |
| #28 | Tester | high | The assertion each of the eleven named cases needs to reach its verdict | A designed boundary with no executed assertion cannot fail |
| #15 | Implementer | critical | Rebase the three head branches onto the current iteration head so they compose over the composition root — no branch rewrites `Program.cs`; the correction service, the audit writer, the HR overview and the category assignment path | The branches cannot merge as they stand; they hold the merge of the vehicles of #5 and #7 and gate #6 and #20 |
| #18 | Tester | critical | Replace the silent `return` when `PORTAL_TEST_POSTGRES` is absent with an explicit failure | A green build becomes indistinguishable from a build in which no store assertion executed |
| #17 | Tester | high | Assertions that make `ux_clocking_supersedes`, `ux_news_item_featured`, `trg_news_item_featured_clear` and `ck_audit_subject` fire on the live PostgreSQL 18 | Three store invariants of the news and audit families stay unproven |
| #19 | Tester | high | Assertions that fire `trg_clocking_record_guard` in its branches, the two closed-list CHECKs, the two foreign keys and the audit privilege half | CON-001's day rule stays unproven at the store — the half of R008 that a test result has not reached |
| #20 | Implementer | low | Reissue `feature/E2-uc009-clocking-report-export` under a name conforming to a published pattern at the Issue #15 rebase — never renamed in place | Non-blocking; rides the same rebase |
| #6 | Implementer | high | The store-side half of the month read — `NpgsqlClockingRepository`'s Europe/Madrid month window asserted against PostgreSQL 18 | The CSV contract executes; the store-side month read is unasserted. Vehicle PR #10 (Issue #15) |
| #8 | Integrator | critical | The criterion requires a green run at the then-head of `main` in which a store constraint fires and a gateway binds | `PR #39` is open; the C-1 increment is not on `main` |
| #5, #7 | Tester | high | The executed evidence is satisfied at CI run 50816295162; what remains is the merge of PR #13 and PR #12 | Each closes when its linked pull request merges — the closure guard refuses while one is open |

**#34 is closed `cr:complete`** — TC-057 restated to the declared UC-009 A8 refusal and reaching Pass at CI run 50816295162. **None was deferred and none rejected**; every open one names the reason it stays open.

**The self-audit process defects the tracker carries are not change requests**, and the CCB minted no CR from them.

**What moved outside the baseline, and it is not a scope change.** One fact of observable state, registered as a risk rather than as a change request: the Iteration Baseline Review on the iteration-close pull request `PR #39` returned **changes requested on build structure** for a duplicate `github/workflows/ci.yml`, so the pull request did not merge and the head of `main` carries the E-4 composition only (R015 re-scored High; R016 raised on the residual evidence state). It changes no declared requirement or constraint.

**No stakeholder answer changed the baseline during the iteration.** Nineteen human interactions were recorded as taken; the measured waiting time for them is 0:00:00 of queue time. The one pending stakeholder act is the IOC confirmation gate, which follows this assessment.

**No finding changed the declared scope.** Every finding open at this close is a correction inside the baseline — the Reviewer lens's Minor records on the Iteration Assessment's own Elaboration E-4 block (Iteration Assessment#F5 and #F6), the two lens records on the Iteration Plan (Iteration Plan#F3) and on the Risk List (Risk List#F4), the Code Reviewer's Info record (Implementation Model#F11) and the Implementation Model#F10 record pending the Code Reviewer's reconcile pass. None names a scope change.

**Upstream declarations that did not move.** `business-process-led = false` and `real-time-system = false` stand; the Business Process Analyst and the Capsule Designer took no turn. The OPTIONAL artifacts whose triggers did not fire stay omitted. The version policy (.NET 10, PostgreSQL 18 major pinned, current Chrome and Edge) stands. The declared scope, the eleven use cases and the five acceptance criteria are unchanged: no use case was cut, deferred or added, and no agent role was added.

### Construction iteration 2 — external changes

**The CCB dispositioned this iteration's change requests and raised two to `priority:critical`.** Every open change request is an N+1 adjustment for its Owner role; the ledger is the Change Request artifact and the live state machine is the SCM issue tracker.

| Issue | Owner role | Priority | Change required | N+1 adjustment it forces |
|---|---|---|---|---|
| #44 | Implementer | critical | Remove the dead-path `github/workflows/ci.yml` and its `github/` directory from `iteration/C1` — the one remediation the Iteration Baseline Review names; where the SCM tool surface expresses no deletion, record the refusal on the Issue | **The first work item of the next iteration's Implementation line.** Nothing merges before it: it holds `PR #39`, the C-1 baseline tag and the head-of-`main` build run |
| #45 | Implementer | critical | Build the Construction C-2 increment on a branch of its own — UC-002..UC-006 to the declared contract: the closed news-category list of CON-021, the at-most-one-featured invariant of CON-003, the audit row per publish, edit and unpublish of NFR-003, the HR-only authorization of NFR-005 | **The whole planned increment is absent and no other work this iteration closes the milestone.** It is the next iteration's Implementation work beside #44 |
| #40, #41, #35, #28, #15, #18, #17, #19, #20 | Tester, Implementer | high / medium / low | Carried forward: the Madrid month boundary, the 401 harness scenario, the three AC-005 client boundaries, the designed boundaries with no assertion, the rebase over one composition root, the explicit failure when the store is absent, the store invariants that must fire, the clocking guard's branches, the branch name | Each is the Tester's or Implementer's next turn; none closes until an execution reads it on the head |

**Issue #34 is closed `cr:complete`** — TC-057 restated to the declared UC-009 A8 refusal and reaching Pass at CI run 50816295162. **No CR was deferred and none rejected this iteration**: #44 holds the iteration-close merge and its remediation is a single file removal, and #45 is the iteration's own declared increment — deferring it would cut declared scope (CON-016). The closure guard closed none: `PR #39` is open with review state `CHANGES_REQUESTED`, PRs #12, #13 and #10 stand open on `iteration/E2`, and PRs #1, #2 and #3 stand open on `iteration/E1`.

**The self-audit process defects the tracker carries are not change requests**, and the CCB minted no CR from them. Issue #44 was not a self-audit record but the Integrator's integration-blocker record, promoted to the CR registry in the same series and dispositioned as above.

**What moved outside the baseline, and it is not a scope change.** Two facts of observable state, each carried by the risk it belongs to rather than by a change request: the duplicate pipeline file stands **emptied on `PR #39` and not deleted**, so the second pipeline definition is still in the tree and the pull request did not merge (R015, High, its avoid stage unexecuted); and the C-2 increment is on no ref at all (R007 at High on the spend that has not passed a milestone, and the executed evidence state recorded by the Test Evaluation Summary). Neither changes a declared requirement or constraint.

**No stakeholder answer changed the baseline during the iteration.** Nineteen human interactions were recorded as taken; the measured waiting time for them is 0:00:00 of queue time. The one pending stakeholder act is the IOC confirmation gate at Gate C, which follows this assessment — asked and withheld at the Construction C-1 close, and re-asked once after a satisfactory review.

**No finding changed the declared scope.** Every finding open at this close is a correction inside the baseline or a trace registration — use Case Model#F7, Design Model#F7, Software Architecture Document#F7, Test Case#F3 (the trace-stewardship class), Implementation Model#F1 and Implementation Model#F2 (the unmerged iteration and the six stale vehicles), and the Minor records the ledger names. None names a scope change.

**Upstream declarations that did not move.** `business-process-led = false` and `real-time-system = false` stand; the Business Process Analyst and the Capsule Designer took no turn. The OPTIONAL artifacts whose triggers did not fire stay omitted. The version policy (.NET 10, PostgreSQL 18 major pinned, current Chrome and Edge) stands. The declared scope, the eleven use cases and the five acceptance criteria are unchanged: no use case was cut, deferred or added, and no agent role was added.

## Rework Required
The findings open at each iteration's close, as recorded, listed against their owners. Closure is the recording lens's act in the milestone review that follows each record; a record here states facts, not verdicts.

### Elaboration iteration 1 — rework required

**The findings open at the E-1 close.** Ten finding records stood open in the findings ledger as the E-1 assessment was written; the LCA milestone review that followed re-inspected every one. No Critical was open. Five were Major and held the milestone; one was Info.

| Finding | Severity | Criterion | Owner | Disposition at the E-2 planning stage |
|---|---|---|---|---|
| Implementation Model#F1 (Code Reviewer) — PR #1 adds COMP-005 News Service outside its scheduled stage as dead code, and its catch block catches a Portal.Api exception token, not the Portal.Domain `DuplicateIdempotencyKeyException` PR #2 throws | Major | design-divergence | Implementer | Open. E-2 work item 11 reworks it — remove `src/Portal.Api/News/` or make it live; the catch-block fix rides the same rebase as the store's domain exception. Re-reviewed at work item 12 |
| Implementation Model#F2 (Code Reviewer) — R008 asserted, never executed: `BaselineSchemaTests` greps the SQL text and `ClockingServiceTests` drives the duplicate branch against a stand-in repository that re-implements the store invariant | Major | design-divergence | Implementer | Open. E-2 work items 11, 14 and 18 — an integration test applying the migration to an ephemeral PostgreSQL 18 in CI, asserting the 23505 on `ux_clocking_idempotency_key` and `ux_clocking_root` |
| Implementation Model#F3 (Code Reviewer) — R001: `LdapDirectoryGateway` is never executed at runtime; `StandInDirectory` replaces it in process, so nothing crosses the wire | Major | untested-delivery | Implementer / Tester | Open. E-2 work items 14, 17 and 18, with Issue #7 — a stand-in directory the gateway binds to over TCP; the integration test project registered in `Portal.sln` |
| Implementation Model#F4 (Code Reviewer) — `ITransactionalStore`, `ITransaction`, `DbProviderFactorySelector` and a parallel `PortalStore` duplicate INT-010 / CLS-027 with different semantics; no Design Model amendment was made | Major | design-divergence | Implementer | Open. E-2 work item 11 — eliminate the parallel contract and bind to INT-010 `IPortalStore` / CLS-027, or raise the amendment explicitly in the same PR chain |
| Implementation Model#F5 (Code Reviewer) — an unowned, untraced UC-008 write path: `UpsertAsync` / `RemoveAsync` / `AssignAsync` / `ClearAsync` on the category repository, with no consumer, no audit transaction and no caller | Major | design-divergence | Implementer | Open. E-2 work item 11 — remove the write path from the E-1 PR or hold it as an E-2 deliverable with the Design Model amendment; never dead code |
| Iteration Plan#F1 (Management Reviewer and Reviewer — one defect, two lens records) — IARI-COPY: the plan restated a superseded build observation | Minor | contained-defect | Project Manager | Corrected and closed — the plan states no build observation of its own and cites the Risk List's R011 row by id |
| Test Evaluation Summary#F3 (Reviewer) — Test Scope scoped the effort to SS-01..SS-11 where the Supplementary Specification declares twelve | Minor | contained-defect | Test Manager | Corrected and closed — Test Scope reads "the twelve cross-cutting mechanisms SS-01..SS-12" |
| Test Evaluation Summary#F4 (Reviewer) — IARI-SCM: the per-iteration read named a superseded main-branch run | Minor | contained-defect | Test Manager | Corrected and closed — the Test Summary row cites the Risk List's R011 row, the observation's owner |
| Software Architecture Document#F5 (Reviewer) — the Architectural Goals table asserts the COMP-001 browser-compatibility response for NFR-006 that no Derives row registered | Info | observation | Software Architect | Corrected and closed — `COMP-001`'s Derives row carries NFR-006 and the trace graph returns `NFR-006 --[Derives]--> COMP-001` |
| Iteration Assessment#F1 (Management Reviewer) — the three Inception metric tables contradicted the closed-phase actual of record in both currencies and in invocations | Major | consumed-defect | Project Manager | Corrected — the reconciliation block in Adherence to Plan names which figures are the per-iteration readings and which is the closed-phase actual of record, and the phase actual governs |

**The findings the LCA review recorded at the E-1 close** — Implementation Model#F1..#F5 (Code Reviewer, Major) — are the ones E-2 exists to correct; every other record on this baseline is corrected and closed.

**Three variances are registered as risks, not as findings.** Variance E (no executed result), variance F (the architecture not on the head) and variance G (R013's avoid stage not landed) are each recorded above with root cause and adjustment and each carries its trace into the Risk List; no artifact is defective for any of them.

```plantuml
@startuml
title Portal — the five Code Reviewer Majors E-2 exists to correct, and where each lands in the E-2 plan

skinparam classAttributeIconSize 0

package "Open at the E-1 close — 5 finding records, no Critical" {
  class "Implementation Model F1  Major  design-divergence\nPR 1 adds COMP-005 News Service outside its scheduled stage,\ndead code; the catch block catches a Portal.Api exception token\nnot the Portal.Domain one PR 2 throws" as IM1
  class "Implementation Model F2  Major  design-divergence\nR008 asserted, never executed: the migration is read as text,\nthe duplicate branch proven against a C# stand-in repository" as IM2
  class "Implementation Model F3  Major  untested-delivery\nR001: the LDAP gateway is never executed at runtime;\nthe stand-in replaces it in process" as IM3
  class "Implementation Model F4  Major  design-divergence\nITransactionalStore, ITransaction, DbProviderFactorySelector:\na parallel store contract the Design Model does not name" as IM4
  class "Implementation Model F5  Major  design-divergence\nan unowned, untraced UC-008 write path with no consumer,\nno audit transaction and no caller" as IM5
}

package "Where each lands in the E-2 plan" {
  class "E-2 work item 11 — Implementer, Executable Architecture\nF1, F4, F5 reworked: dead code removed, the parallel store contract\neliminated, the write path removed or held with an amendment" as W11
  class "E-2 work item 12 — Code Reviewer, Code Review\nall three branches re-reviewed to acceptance" as W12
  class "E-2 work item 14 — Integrator, Architecture Build\nF2 and F3 need CI services: ephemeral PostgreSQL 18, stand-in directory (Issue 8)" as W14
  class "E-2 work item 18 — Tester, Architecture Test Execution\nF2 and F3 proven by execution: the constraints fire and the read crosses the wire" as W18
}

IM1 --> W11
IM4 --> W11
IM5 --> W11
W11 --> W12
IM2 --> W14
IM3 --> W14
W14 --> W18

note bottom of W18
  A Major finding is reworked before any role consumes the artifact again,
  and the milestone is not sanctioned while it is open.
  No Critical is open.
end note
@enduml
```

**Scope and plan adjustments for Elaboration E-2 — recorded now, scheduled in the E-2 plan.**

1. **EC-30, EC-31 and EC-33 carry into Elaboration E-2 with their wording intact** — no criterion reworded, none waived (Iteration Plan, Evaluation Criteria).
2. **The five approved change requests are the first Implementation and Test work of E-2** — #4 and #8 are `priority:critical` and gate the other three; #5, #6 and #7 each unblock one of the executed results EC-31 names.
3. **The five Major findings on the Implementation Model are reworked in E-2 before the Architecture Build rests on the head** — one defect per finding, no deferral to Construction.
4. **R011's avoid stage moves to E-2** — the Integrator's Architecture Build re-establishes a successful run at the then-head after the three branches merge; the first merge is registered as R014.
5. **R013's avoid stage moves to E-2** — the Designer adds the three subject attributes to CLS-025 and AuditEntry and makes INT-008 require them per event; the physical schema already holds them.
6. **The E-1 measurement is recorded here and in the Risk List's R007 row and is quoted nowhere else.** It is a per-iteration observation, not a closed-phase actual: no Elaboration phase actual exists while the phase is open. The E-2 forecast base is the closed Inception phase actual alone — 21,539,828 tokens of agent work and 1.2 h of agent elapsed time, with 60 min of stakeholder queue time reported apart and never summed (this record, Reconciliation of the recorded spend and invocation figures; Iteration Plan#F2).
7. **No declared scope is cut or deferred, and no agent role is added.** Eleven use cases stand; the remedy for the phase is convergence on the three unmet exit criteria in a second Elaboration iteration.
8. **Every other risk stands open at its recorded scoring** — R001, R002, R003, R004, R005, R006, R009, R010 unchanged; R007 and R012 re-scored High; R008, R011, R013 unchanged in score with their evidence state recorded.

**Whether the phase advances is not this record's to declare.** The LCA milestone review re-inspects every open finding record on this baseline, and the stakeholder is asked at Gate B, once, by the Management Reviewer after a satisfactory review. Three of ten exit criteria were unmet at the E-1 close and five Major findings are open; this record states the facts the review weighs.

### Inception iteration 1 — rework required as recorded

**The LCO milestone review ran after that assessment was written, and the stakeholder withheld the sanction.** The review recorded four findings and no Critical: two Major on the Software Architecture Document that held the gate, and two Minor that did not.

| Finding | Severity | Owner | Where the remedy lands |
|---|---|---|---|
| Software Architecture Document#F1 | Major | Software Architect | Inception I-2, Candidate Architecture stage |
| Software Architecture Document#F2 | Major | Software Architect | Inception I-2, Candidate Architecture stage |
| Development Case#F1 | Minor | Process Engineer | Inception I-2, Prepare Environment for an Iteration |
| Use-Case Model#F1 | Minor | System Analyst | Inception I-2, Use-Case Model stage |

**Consequence for the plan.** A Major finding is reworked before any role consumes the artifact again and the milestone is not sanctioned while it is open. The next iteration was therefore Inception I-2 — the correction iteration, not Elaboration E-1 — with EC-12..EC-19 as its exit criteria (Iteration Plan).

**Variance A — cancelled run at the head of `main`.** Registered at that assessment as R011 (Significant, avoid), then re-scored on the run the SCM observed green at the head (50516901981 on commit 0c1a5bab). At the close of I-2 the head carries commit 33b0ec20 with run 50524126436 cancelled, and R011 is re-scored upward again — see variance C above.

**Variance B — the Test Evaluation Summary exists where the plan expected nothing.** Accepted; its adjustment lands in the Elaboration E-1 Test Plan work item, which evolves the summary from the Inception mission.

**No declared scope was cut or deferred to answer the withheld sanction, and no agent role was added.** The remedy the policy names for a phase that does not close is another iteration of the phase.

### Inception iteration 2 — rework required as recorded

**The findings open at that assessment.** Four findings stood open in the findings ledger as that assessment was written. The milestone review that followed re-inspected every one. The corrections they ordered were already in the artifacts; whether the defect was gone was the Reviewer lens's verdict, not that record's.

| Finding | Severity | Owner | Where the correction landed |
|---|---|---|---|
| Software Architecture Document#F1 — the UC-001 sequence and the Process View put an audit append (who, when, previous value, reason) on the ordinary clocking press, contradicting NFR-003 / SS-03 | Major | Software Architect | Software Architecture Document — Process View, Use-Case View UC-001 sequence, Logical View dependency rules: the press is one insert with no audit row on its path; SS-03 cited as the audited-event authority; the append-only insert sits on the UC-011 correction path and the news and category paths |
| Software Architecture Document#F2 — NFR-002 and NFR-007 carried no trace in the tree; the SAD's Architectural Goals named the response for each but registered neither in its Traceability table | Major | Software Architect | Software Architecture Document — Traceability: `COMP-011 \| NFR-002 \| Derives` and `COMP-012 \| NFR-007 \| Derives`; the trace tree returns both edges |
| Development Case#F1 — the trigger-activation diagram embedded verbatim twice | Minor | Process Engineer | Development Case — one copy under Optional Artifact Triggers; Disciplines and Intensity references it |
| Use-Case Model#F1 — the UC-001 activity diagram omits alternative A1 | Minor | System Analyst | Use-Case Model — Use-Case Specifications, UC-001 activity diagram: the A1 branch is drawn and agrees with its flow text |

**No Critical finding was open.** No finding was recorded as closed by that iteration: closure belongs to the Reviewer lens, in the review that followed. No finding named a scope change, so none was a work order on scope.

**Variance C — the cancelled run at the head of `main`.** Registered as R011 at Significant (P=4, I=3, exposure 12), strategy `avoid`. Not a finding: no artifact is defective for it. Its avoid stage is the Integrator's Architecture Build in Elaboration E-1, which re-establishes a successful run of the project build at the head of `main` before any component build or architecture build rests on it.

**Scope and plan adjustments for the next iteration.** No declared scope is cut or deferred, and no agent role is added to recover any gate answer.

1. **The Integrator's Architecture Build (Elaboration E-1 work item 14) carries R011 at Significant** — a successful run of `.github/workflows/ci.yml` at the head of `main` established before any component build or architecture build rests on it. This is the first work item of Implementation in E-1 that the build state constrains.
2. **The E-1 forecast is built from the measured actual, not from an assumption.** Inception is not closed until the milestone review and the gate rule; the phase's measured figures are the ones that assessment records for I-2 (13,030,511 tokens, agent 0:29:42) alongside I-1's (8,301,832 tokens, agent 0:27:53). Stakeholder queue time is reported apart, never added. No token cap is set (CON-016).
3. **R001, R003, R004, R006, R007, R008, R009, R010 and R012 stay open at their recorded scoring** — no artifact of that iteration cites the removal of any of their causes. R006 and R008 keep their mitigations: the corrected UC-001 sequence keeps the idempotency key on the store and writes no audit row on the ordinary press.
4. **No change request exists**, so no CCB work is scheduled into E-1. The Change Control Manager's Elaboration work item proceeds on the same terms.
5. **The Test Manager evolves the Test Evaluation Summary** from the Inception mission (variance B, carried from I-1) — its Testability basis preserved and its Test Summary section recording the first executed results.

**Whether the phase advanced was not that record's to declare.** The LCO milestone review re-inspected the four open findings on the corrected baseline and the stakeholder was asked at Gate A, once, by the Management Reviewer — and withheld the sanction, which is the gate this iteration returns to.

```plantuml
@startuml
title Portal — Inception I-2 closing record: what stands open as the milestone review reads this assessment

start

:Four findings open in the findings ledger at this assessment;
:Two Major — Software Architecture Document F1 and F2;
:Two Minor — Development Case F1, Use-Case Model F1;

:Corrections landed in the artifacts;
note right
  SAD: no audit row on the ordinary press path;
  NFR-002 on COMP-011, NFR-007 on COMP-012.
  Development Case: one trigger diagram copy.
  Use-Case Model: the UC-001 A1 branch drawn.
  Closure is the Reviewer lens's verdict.
end note

:Variance C — the head-of-main run 50524126436 is cancelled;
note right
  R011 re-scored Significant, strategy avoid.
  Avoid stage: Integrator, Architecture Build,
  Elaboration E-1 — a green run at the head first.
end note

:No change request exists — no CCB work scheduled;

:LCO milestone review — re-inspects the four findings;
:Stakeholder LCO confirmation gate — asked once, by the Management Reviewer;

stop

legend right
  Declared scope is never cut and no agent role is added.
  The remedy for a phase that does not close is another iteration.
  Tokens and elapsed time are agent work; the gate is days of queue time —
  reported apart, never summed.
endlegend
@enduml
```

### Inception iteration 3 — rework required as recorded

**The findings open at that assessment.** Twelve finding records stood open in the findings ledger as that assessment was written; the milestone review that followed re-inspected every one. No Critical was open. Each finding's correction was in its artifact; whether the defect was gone was the recording lens's verdict.

| Finding | Severity | Criterion | Owner | Where the correction landed |
|---|---|---|---|---|
| Use-Case Model#F2 (Reviewer) — the Realizes edge COMP-002 → UC-001 stood SUSPECT after UC-001 changed | Major | trace-gap | System Analyst | Use-Case Model — the edge is reviewed against the corrected UC-001 and reads OK in the trace tree, no SUSPECT marker |
| Review Record#F1 (Management Reviewer) — the LCO Gate A sanction was withheld at iteration 2 and the gate is not yet passed | Major | exit-criterion-unmet | Management Reviewer (lens record) | Not a correction: the record closes when the Gate A question, re-asked fresh at this LCO review, is granted |
| Vision#F1 (Reviewer) and Vision#F1 (Management Reviewer) — the Product Overview diagram title dated itself to a superseded iteration | Minor | contained-defect | System Analyst | Vision — Product Overview: the diagram title is "Portal — system boundary, actors and use cases"; Document Control carries the dating |
| Use-Case Model#F3 (Reviewer) — the use-case diagram title dated itself to a superseded iteration | Minor | contained-defect | System Analyst | Use-Case Model — Use-Case Diagram: title "Portal — Use-Case Model (system boundary, actors, use cases)" |
| Software Architecture Document#F4 (Reviewer) — three diagram titles dated themselves to a superseded iteration | Minor | contained-defect | Software Architect | Software Architecture Document — Use-Case View (UC-007 and UC-009 sequence titles), Data View (title "Portal — Data view: the record families the portal owns") |
| Risk List#F1 (Reviewer) and Risk List#F1 (Management Reviewer) — the scoring scale cited a Development Case section that does not exist | Minor | contained-defect | Project Manager | Risk List — Risk Classification: the scale cited is the risk-magnitude scale of the IARI baseline; no Development Case section pointer remains |
| Test Evaluation Summary#F1 (Reviewer) — Document Control and the Test Summary build row were stale | Minor | contained-defect | Test Manager | Test Evaluation Summary — Document Control reads "Draft — Inception iteration 3"; Test Summary build rows read from the SCM this iteration. The observation of record has since moved — variance D |
| Test Evaluation Summary#F2 (Reviewer) — the Test Scope counted eleven components against the SAD's twelve | Minor | contained-defect | Test Manager | Test Evaluation Summary — Test Scope: "the twelve components COMP-001..COMP-012", COMP-012 carried as inspection of the record for NFR-007 |
| Risk List#F2 (Reviewer) — an Info observation at a superseded build state | Info | observation | Project Manager | Risk List — R011 re-read on the observation the SCM reports now (run 50531663753 at commit 47818c55, success) |
| Software Architecture Document#F5 (Reviewer) — the asserted COMP-001 → NFR-006 Derives edge | Info | observation | Software Architect | Carried to the Elaboration Architecture Baseline; no Inception rework |

**Variance D — the head of `main` moved again after the plan was written.** Registered as a re-read of R011, not a finding: no artifact is defective for it. The avoid stage is the Integrator's Architecture Build in Elaboration E-1.

**Scope and plan adjustments for the next iteration.** No declared scope is cut or deferred, and no agent role is added to recover any gate answer.

1. **R011's avoid stage executes first in Elaboration E-1** — the Integrator's Architecture Build re-establishes a successful run of `.github/workflows/ci.yml` at the then-head of `main` before any component build or architecture build rests on it (Next Iteration Plan work item 14; Risk List, R011).
2. **Elaboration Planning re-reads R011 before that stage executes** — work item 15, against the build state the SCM reports at that moment.
3. **The Elaboration forecast is built from the three measured actuals of the closed Inception iterations** — I-1: 8,301,832 tokens, agent 0:27:53; I-2: 13,030,511 tokens, agent 0:29:42; I-3: 9,982,217 tokens, agent 0:23:23. Stakeholder queue time is reported apart and never added. No token cap is set (CON-016).
4. **Every other risk stands open at its recorded scoring** — no artifact of this iteration cites the removal of any of their causes (Risk List, R001–R010, R012).
5. **The Test Manager evolves the Test Evaluation Summary** from this baseline into E-1 — its mission and testability basis preserved, its Test Summary section recording the first executed results, and its build observation refreshed from the SCM at that turn.
6. **The Software Architect registers the asserted `COMP-001 → NFR-006 Derives` edge** at the Elaboration Architecture Baseline, with the matching Quality-table row (Software Architecture Document#F5).
7. **No change request exists**, so no CCB work is scheduled into E-1.

**Whether the phase advances is not this record's to declare.** The LCO milestone review re-inspects every open finding record on this baseline, and the stakeholder is asked at Gate A, once, by the Management Reviewer. Until that answer arrives the phase is open.

```plantuml
@startuml
title Portal — Inception iteration 3 close: what stands open as the LCO milestone review reads this assessment

start

:Twelve finding records open in the findings ledger;
note right
  one Major on the Use-Case Model — the suspect edge COMP-002 to UC-001
  one Major on the Review Record — the Gate A sanction withheld at iteration 2
  eight Minor records across Vision, Use-Case Model, SAD, Risk List, Test Evaluation Summary
  two Info observations — SAD#F5, Risk List#F2
  no Critical open
end note

:Every correction the findings order is in its artifact;
note right
  the trace edge reads OK under UC-001;
  the iteration stamps are off the Vision, Use-Case Model and SAD diagram titles;
  the Risk List scale cites the IARI baseline;
  the Test Evaluation Summary surface is refreshed and reads twelve components.
  Closure is each recording lens's act in the review that follows.
end note

:Variance D — the head of main moved after the plan was written;
note right
  run 50531663753 at commit 47818c55, success;
  declared build of record run 50516901981 at 0c1a5bab.
  R011 re-read: Moderate (P2 x I3 = 6), avoid,
  avoid stage the Integrator's Architecture Build in E-1.
end note

:No declared scope cut, no agent role added;

:LCO milestone review — re-inspects every open finding record;
:Stakeholder LCO confirmation gate — asked once, by the Management Reviewer;
note right
  human queue time — days of waiting, bounded by R004 at 14 days;
  reported apart from agent time, never summed, never forecast.
end note

if (stakeholder confirms and sanctions?) then (yes)
  :Elaboration E-1 — the Next Iteration Plan stands ready;
else (no)
  :another iteration of the phase — never a scope cut;
endif

stop

legend right
  Tokens and elapsed time are agent work; the gate is days of queue time.
  No token cap exists (CON-016).
endlegend
@enduml
```

### Elaboration iteration 2 — rework required

**The findings open at this assessment — nine records, no Critical.** They are listed as the findings ledger carries them now; the milestone review that follows re-inspects every one, and closure is the recording lens's act in that review, not this record's.

| Finding | Severity | Criterion | Owner | Disposition at this assessment |
|---|---|---|---|---|
| Iteration Plan#F2 (Reviewer) — the Next Iteration Plan quoted a per-iteration figure as a forecast base rather than deriving from a closed-phase actual | Major | consumed-defect | Project Manager | **Corrected** — the plan quotes no per-iteration figure; the forecast base is the closed Inception phase actual alone (21,539,828 tokens, 1.2 h agent time, 60 min queue, reported apart and never summed), and the measured spend of the open phase is the Iteration Assessment's and the Risk List's R007 row's record, cited by id and never restated in the plan |
| Iteration Plan#F2 (Management Reviewer) — the same defect, second lens record | Major | consumed-defect | Project Manager | **Corrected** — same correction; closure is each lens's act |
| Review Record#F2 (Management Reviewer) — the LCA Gate B sanction was refused at the Elaboration E-1 close and the gate is not yet passed | Major | exit-criterion-unmet | Management Reviewer (lens record) | **Stays open.** Not a correction: it closes when the Gate B question, re-asked fresh at this close after a satisfactory review, is granted. The unmet criteria it named are carried in Results Relative to Evaluation Criteria above |
| Test Evaluation Summary#F6 (Reviewer) — Defects and Incidents claimed the SCM tracker held no issue while the live tracker carried six | Major | consumed-defect | Test Manager | **Corrected** — the section is restated from a live tracker read (Issues #4..#8, #9, #15) with severity, priority and assigned executor per issue, and names the tracker as the live ledger |
| Use-Case Model#F4 (Reviewer) — the COMP-003 → UC-010 and COMP-003 → UC-011 Realizes edges stood SUSPECT against the System Analyst | Major | trace-gap | System Analyst | **Open** — the System Analyst reviews the two edges against the Software Architecture Document's Traceability table and registers the review so both lose the SUSPECT marker. No SUSPECT may remain when Gate B is asked |
| Iteration Assessment#F1 (Management Reviewer) — the three Inception metric tables contradicted the closed-phase actual of record in both currencies and in invocations | Major | consumed-defect | Project Manager | **Corrected** — the reconciliation block in Adherence to Plan names which figures are the per-iteration readings and which is the closed-phase actual of record, and the phase actual governs |
| Test Evaluation Summary#F5 (Reviewer) — the Test Summary row and the Conclusions stated the Test Case artifact did not exist | Minor | contained-defect | Test Manager | **Corrected** — the row reads 46 cases TC-001..TC-046 designed, every one Blocked at Architecture Test Execution, and names the Test Case artifact as the owner of each verdict |
| Implementation Model#F6 (Code Reviewer) — `ReportModel.DefaultMonth()` validates only `Month`, so a request without a `year` query value binds `Year = 0` and throws from `ClockingDay.MonthWindow` | Minor | contained-defect | Implementer | **Open** — default both fields together when either is out of range, before any exporter or repository call. Contained on the page; no exit criterion depends on it |
| Design Model#F1 (Reviewer) — a Feed-back block claimed a `## Persistent Data Classes` section did not exist while the document's own section map states where that content lives | Minor | contained-defect | Database Designer | **Corrected** — the stale claim and the relocation instruction are gone; the block keeps the substantive content (TBL-004's subject columns and `ck_audit_subject`) and the Design Overview map states the correct organisation |

**No Critical finding is open.** The five Major findings named by the Code Reviewer on the Implementation Model at the E-1 close (Implementation Model#F1..#F5) are no longer open in the ledger: they were reworked in the Implementer's Executable Architecture stage and re-reviewed — EC-39 met.

**The three variances are registered as risks, not as findings.** Variance J (the mechanism branches did not merge; the architecture is not on the head; the four unmet exit criteria) and variance K (the spend) are each recorded with root cause and adjustment and each carries its trace into the Risk List — R014 re-scored High, R011's avoid stage outstanding, R007 High. No artifact is defective for either.

```plantuml
@startuml
title Portal — the findings open at the Elaboration E-2 close, by owner, and the phase each closes in

skinparam classAttributeIconSize 0

package "Major — 6 records" as MAJ {
  class "Iteration Plan F2  Reviewer\nconsumed-defect — the Next Iteration Plan quoted a per-iteration\nfigure as a forecast base" as IP1
  class "Iteration Plan F2  Management Reviewer\nthe same defect, second lens record" as IP2
  class "Review Record F2  Management Reviewer\nexit-criterion-unmet — Gate B sanction refused at the E-1 close,\ncloses when the gate re-asked at this close is granted" as RR2
  class "Test Evaluation Summary F6  Reviewer\nconsumed-defect — Defects and Incidents claimed the tracker empty" as TES6
  class "Use-Case Model F4  Reviewer\ntrace-gap — COMP-003 Realizes edges to UC-010 and UC-011 SUSPECT" as UCM4
  class "Iteration Assessment F1  Management Reviewer\nconsumed-defect — the Inception metric tables contradicted\nthe closed-phase actual" as IA1
}

package "Minor — 3 records" as MIN {
  class "Test Evaluation Summary F5  Reviewer\ncontained-defect — the Test Case row stated the artifact absent" as TES5
  class "Implementation Model F6  Code Reviewer\ncontained-defect — DefaultMonth does not validate Year" as IM6
  class "Design Model F1  Reviewer\ncontained-defect — a stale block claimed a section was missing" as DM1
}

class "Iteration Assessment — written before the milestone review" as IA {
  status : the assessment records the findings open at this close,
  never as closed, each closure being its recording lens act
  critical : none open
}

IP1 --> IA
IP2 --> IA
RR2 --> IA
TES6 --> IA
UCM4 --> IA
IA1 --> IA
TES5 --> IA
IM6 --> IA
DM1 --> IA

note bottom of IA
  No Critical finding is open. The milestone review that follows
  re-inspects every record above; this record states facts, not verdicts.
end note
@enduml
```

**Scope and plan adjustments for the next iteration — recorded now, scheduled in the plan.**

1. **EC-30, EC-31, EC-40, EC-41 and EC-42 carry into the next Elaboration iteration with their wording intact** — no criterion reworded, none waived (Iteration Plan, Evaluation Criteria).
2. **The Issue #15 rebase is the first Implementation work item** — `priority:critical`, executor Implementer: the three head branches composed over one composition root, PR #10's branch reissued under a conforming name in the same rebase (Issue #20). Nothing in the Integration or Test line executes before it lands.
3. **R014's avoid stage is that rebase; R011's avoid stage is the Integrator's Architecture Build behind it** — the project build re-established at the then-head before any component build or test result rests on it (Risk List, R011 and R014 rows).
4. **The store evidence items are the first Test work** — Issue #18 (a run without the store must fail, not return silently), Issue #17 (assertions firing the supersession index, the featured trigger and the audit CHECK) and Issue #19 (the clocking guard's branches, the CHECKs, the foreign keys and the privilege half), then Issues #5, #6 and #7 on their own vehicles once the rebase lands.
5. **The Architecture Baseline Gate verdict is recorded on a build that exists** — the Software Architect's verdict on the architecture build, acceptance or a departure raised as a Change Request (EC-36's second half).
6. **R013 is retired and is not re-read as an open risk**; R014 stands High; R007 stays High until the milestone passes (Risk List).
7. **The E-2 measurement is recorded here and in the Risk List's R007 row and is quoted nowhere else** — a per-iteration observation, not a phase actual: no Elaboration phase actual exists while the phase is open. The next plan's forecast base is the closed Inception phase actual alone, or the Elaboration phase actual when the phase closes (this record, Reconciliation of the recorded spend and invocation figures; Iteration Plan#F2).
8. **No declared scope is cut or deferred, and no agent role is added.** Eleven use cases stand; the remedy for a phase that does not close is another iteration of the phase, never a scope cut and never more parallel roles.

**Whether the phase advances is not this record's to declare.** The LCA milestone review re-inspects every open finding record on this baseline, and the stakeholder is asked at Gate B, once, by the Management Reviewer after a satisfactory review. Four of the twelve exit criteria were unmet and two partly met at this close; this record states the facts the review weighs.

### Elaboration iteration 3 — rework required

**The findings open at this assessment — sixteen records, no Critical.** They are listed as the findings ledger carries them now; the milestone review that follows re-inspects every one, and closure is the recording lens's act in that review, not this record's.

| Finding | Severity | Criterion | Owner | Disposition at this assessment |
|---|---|---|---|---|
| Review Record#F2 (Management Reviewer) — the LCA Gate B sanction was refused at the E-1 close and the gate has not been gained | Major | exit-criterion-unmet | Management Reviewer (lens record) | **Open.** Not a correction: it closes when the Gate B question, re-asked fresh at this close after a satisfactory review, is granted |
| Implementation Model#F7 (Code Reviewer) — PR #24 maps `/api/clocking/press` inline in `Program.cs` and imports the Api and Domain namespaces into the host file — the shared-file rewrite `docs/CONTRIBUTING.md` §3 forbids | Major | design-divergence | Implementer | **Open.** Move the mapping to a `ClockingModule` extension called as one line beside the other module calls; the parse, authorise and translate logic stays in `ClockingPressHandler`; drop the `using` directives. This is Issue #26, `priority:critical` — the merge of the composed ref turns on it |
| Use-Case Model#F5 (Reviewer) — fifteen declared Realizes edges (CLS-025, INT-008, ACL-014 → UC-003/UC-004/UC-005/UC-008/UC-011) await the System Analyst's formal trace registration | Major | trace-gap | System Analyst | **Registration landed** — the trace graph read at this assessment returns all fifteen edges with no SUSPECT marker (EC-48). The record's closure is the Reviewer lens's act |
| Design Model#F2 (Reviewer) — the same fifteen edges at the class ends | Major | trace-gap | System Analyst | **Same correction** — the edges read clean in the trace graph; closure is the Reviewer lens's act |
| Test Case#F1 (Reviewer) — the same fifteen edges at the use-case ends the Tests edges target | Major | trace-gap | System Analyst | **Same correction** — closure is the Reviewer lens's act |
| Change Request#F1 (Reviewer) — the Closure paragraph stated PR #16 open against the live read | Major | consumed-defect | Change Control Manager | **Corrected** — the ledger's Closure paragraph states PR #16 closed, review state APPROVED, as a live read, and keeps the CR-closure-on-verification-row rule unchanged. Closure is the Reviewer lens's act |
| Test Evaluation Summary#F7 (Reviewer) — Defects and Incidents claimed no issue closed against the live tracker | Major | consumed-defect | Test Manager | **Owned by the Test Manager** — the section is restated from the live tracker read; whether the defect is gone is the Reviewer lens's verdict at this review |
| Implementation Model#F6 (Code Reviewer) — `ReportModel.DefaultMonth()` validates only `Month`, so a yearless request binds `Year = 0` and throws from `ClockingDay.MonthWindow` | Minor | contained-defect | Implementer | **Open** — the corrected form exists on PR #24 and Issue #27 carries the refused-malformed-month requirement; the fix rides the merge. Contained on the page; no exit criterion depends on it |
| Implementation Model#F8 (Code Reviewer) — `clocking-retry.js` treats every non-OK POST as transient, so a 409 CON-001 refusal enters the 5-minute retry loop | Minor | contained-defect | Implementer | **Open** — branch on the response class: 4xx terminal, network and 5xx retried |
| Implementation Model#F9 (Code Reviewer) — `clocking-retry.js` ships covered by source-text assertions only; no test executes the script | Minor | contained-defect | Implementer | **Open** — land the script-harness test area the SAD's Implementation View schedules; Issue #28 names the unasserted boundaries |
| Risk List#F2 (Management Reviewer) — the R008 row restated per-case outcomes its owner superseded | Minor | contained-defect | Project Manager | **Corrected** — the row now cites the Test Case artifact and the Test Evaluation Summary's Test Summary section and states only the risk's own fact (Issue #17's assertion is unwritten). Closure is the Management Reviewer lens's act |
| Risk List#F3 (Management Reviewer) — the Risk Classification narrative restated a suite-level count its owner superseded | Minor | contained-defect | Project Manager | **Corrected** — the narrative cites the owner registers and restates no count; the R013 retirement citation stands unchanged |
| Risk List#F3 (Reviewer) — the R008 row's restated per-case outcomes, second lens | Minor | contained-defect | Project Manager | **Same correction** as the Management Reviewer lens's Risk List#F2 |
| Iteration Assessment#F3 (Management Reviewer) — the EC-36 evidence cell and the O4 row stated no gate verdict existed against the SAD's recorded verdict | Minor | contained-defect | Project Manager | **Corrected** — the E-2 EC-36 cell cites the Software Architecture Document's recorded verdict (accepted on `PR #16`), its Result reads Met, and the E-2 O4 row and roll-up read Met |
| Iteration Assessment#F4 (Management Reviewer) — the EC-31, EC-40 and EC-42 evidence cells quoted a superseded suite count | Minor | contained-defect | Project Manager | **Corrected** — the three cells cite the owner registers (the Test Evaluation Summary's Test Summary section, the Test Case artifact) and restate no count; the verdicts do not move |
| Test Evaluation Summary#F8 (Reviewer) — the Test Summary figures were a superseded copy of the owner's verdict surface | Minor | contained-defect | Test Manager | **Owned by the Test Manager** — the test results block in this record cites the summary and restates no count |

**No Critical finding is open.** No finding was recorded as closed by this iteration: closure belongs to the recording lens, in the review that follows.

**The variances are registered as risks, not as findings.** Variance M (the composed candidate ref did not merge; the architecture is not on the head; four exit criteria unmet, one partly met) and variance N (the spend) are recorded above with root cause and adjustment and each carries its trace into the Risk List — R014 re-scored, R011's avoid stage outstanding, R007 High. No artifact is defective for either.

```plantuml
@startuml
title Portal — the findings open at the Elaboration E-3 close, by severity, and the act that closes each

skinparam classAttributeIconSize 0

package "Major — 7 records" as MAJ {
  class "Review Record F2  Management Reviewer\nexit-criterion-unmet — the LCA Gate B progression:\ncloses on the stakeholder grant at the re-asked Gate B" as RR2
  class "Implementation Model F7  Code Reviewer\ndesign-divergence — PR 24 maps the clocking POST\ninline in Program.cs" as IM7
  class "Use-Case Model F5  Reviewer\ntrace-gap — the fifteen audit-class Realizes edges" as UCM5
  class "Design Model F2  Reviewer\ntrace-gap — the same edges at the class ends" as DM2
  class "Test Case F1  Reviewer\ntrace-gap — the same edges at the use-case ends" as TC1
  class "Change Request F1  Reviewer\nconsumed-defect — the Closure paragraph\nstated PR 16 open against the live read" as CR1
  class "Test Evaluation Summary F7  Reviewer\nconsumed-defect — Defects and Incidents claimed\nno issue closed against the live tracker" as TES7
}

package "Minor — 9 records" as MIN {
  class "Implementation Model F6  Code Reviewer\nDefaultMonth validates only Month" as IM6
  class "Implementation Model F8  Code Reviewer\nevery non-OK POST is treated as transient" as IM8
  class "Implementation Model F9  Code Reviewer\nclocking-retry.js is asserted by source text only" as IM9
  class "Risk List F2  Management Reviewer\nthe R008 row restated per-case outcomes" as RSK2
  class "Risk List F3  Management Reviewer\nthe classification narrative restated a suite count" as RSK3
  class "Risk List F3  Reviewer\nthe R008 row — the same defect, second lens" as RSK3R
  class "Iteration Assessment F3  Management Reviewer\nthe EC-36 cell and the O4 row" as IA3
  class "Iteration Assessment F4  Management Reviewer\nthe EC-31, EC-40 and EC-42 cells" as IA4
  class "Test Evaluation Summary F8  Reviewer\nthe Test Summary counts the owner superseded" as TES8
}

class "Iteration Assessment — written before the milestone review" as REC {
  status : the sixteen records open at this close are listed,
  never as closed — each closure is its recording lens act
  critical : none open
}

RR2 --> REC
IM7 --> REC
UCM5 --> REC
DM2 --> REC
TC1 --> REC
CR1 --> REC
TES7 --> REC
IM6 --> REC
IM8 --> REC
IM9 --> REC
RSK2 --> REC
RSK3 --> REC
RSK3R --> REC
IA3 --> REC
IA4 --> REC
TES8 --> REC

note bottom of REC
  No Critical finding is open. The milestone review that follows
  re-inspects every record above; this record states facts, not verdicts.
end note
@enduml
```

**Scope and plan adjustments for the next iteration — recorded now, scheduled in the plan.**

1. **EC-30, EC-31, EC-40, EC-41 and EC-42 carry into the next Elaboration iteration with their wording intact** — no criterion reworded, none waived (Iteration Plan, Evaluation Criteria).
2. **Implementation Model#F7 corrected on PR #24 is the first work item of Implementation** — Issue #26, `priority:critical`, executor Implementer: the clocking POST mapped to a `ClockingModule` extension and the `using` directives dropped; then the Code Reviewer re-reviews, PR #24 merges into `iteration/E3`, the post-merge CI run is verified, and the iteration-close pull request `iteration/E3` → `main` is opened.
3. **R014's avoid stage is that merge; R011's avoid stage is the Integrator's Architecture Build behind it** — a successful run of `.github/workflows/ci.yml` at the then-head of `main` established before any component build or test result rests on it (Risk List, R014 and R011 rows).
4. **The Architecture Baseline Gate verdict is recorded on the merged build that will exist** — acceptance, or a departure raised as a Change Request (EC-36).
5. **The test-side work the iteration leaves is named**: Issue #27 (the HR report page refuses a malformed month reference — TC-056's failing case), Issue #28 (the twelve unasserted boundaries), and the open verification rows of Issues #5, #6, #7, #8, #17, #18, #19 and #20 — each unblockable only through the merge.
6. **No risk is retired this iteration and none is upgraded on a guess** — R001, R006, R008, R010, R011, R012, R014 and R007 re-read; R007 stays High; R013 stays retired (Risk List).
7. **The E-3 measurement is recorded here and in the Risk List's R007 row and is quoted nowhere else** — a per-iteration observation, not a phase actual: no Elaboration phase actual exists while the phase is open. The next plan's forecast base is the closed Inception phase actual alone, or the Elaboration phase actual when the phase closes (this record, Reconciliation of the recorded spend and invocation figures; Iteration Plan#F2).
8. **No declared scope is cut or deferred, and no agent role is added.** Eleven use cases stand; the remedy for a phase that does not close is another iteration of the phase, never a scope cut and never more parallel roles.

**Whether the phase advances is not this record's to declare.** The LCA milestone review re-inspects every open finding record on this baseline, and the stakeholder is asked at Gate B, once, by the Management Reviewer after a satisfactory review. Five of the twelve exit criteria were not met and one partly met at this close; this record states the facts the review weighs.

### Elaboration iteration 4 — rework required

**The findings open at this assessment — seven records, no Critical.** They are listed as the findings ledger carries them now; the milestone review that follows re-inspects every one, and closure is the recording lens's act in that review, not this record's.

| Finding | Severity | Criterion | Owner | Disposition at this assessment |
|---|---|---|---|---|
| Review Record#F2 (Management Reviewer) — the LCA Gate B progression record: Gate B was asked once at the E-1 close and refused, and the LCA reviews at the E-2 and E-3 closes returned Not Accepted | Major | exit-criterion-unmet | Management Reviewer (lens record) | **Open.** Not a correction: it closes when the Gate B question, re-asked fresh at this close after a satisfactory review, is granted |
| Implementation Model#F10 (Code Reviewer) — the clocking POST endpoint in `ClockingModule.MapClockingEndpoints` catches only `ClockingRuleViolationException`; an authenticated session carrying no AD account claim reaches `PortalAuthorizer.ResolveCallerAsync`, throws `UnauthenticatedCallerException`, and nothing translates it, so the employee receives an unhandled 500 and the page script retries for five minutes before a self-inflicted report-to-HR | Minor | contained-defect | Implementer | **Open.** Catch `UnauthenticatedCallerException` in the POST endpoint and answer the SS-01 refusal inline as the page handlers do, with its white-box test. The Test Designer's gap row 20 is its case |
| Software Architecture Document#F6 (Reviewer) — the Top technical risks table's rank-6 row restates R013 at a superseded magnitude against the owner's retired standing (exposure 3, Minor) | Minor | contained-defect | Software Architect | **Open.** State the retired standing or cite the Risk List's R013 row |
| Design Model#F3 (Reviewer) — the CLS-027 Traceability row inverts the registered edge CON-013 → CLS-027 | Minor | trace-copied | Designer | **Open.** Rewrite the row as `\| CLS-027 \| CON-013 \| Derives \| — \|` |
| Design Model#F4 (Reviewer) — `INT-009 ReadGroupMembershipAsync` has no consuming realization | Minor | contained-defect | Designer | **Open.** Remove it, or name the realization and carry it through the contracts in the same pass |
| Design Model#F5 (Reviewer) — the Open → Corrected `InsertAsync` annotation contradicts INT-002's null-supersedes postcondition and SEQ-004 | Minor | contained-defect | Designer | **Open.** Change the annotation to the null-supersedes form |
| Test Evaluation Summary#F9 (Reviewer) — the Test Summary and Defects and Incidents still carry the E-3 execution surface and the stale tracker read, at occurrence 2 | Minor | IARI-SCM | Test Manager | **Open.** Re-read the owners and restate over the E-4 execution and the fresh tracker read, keeping the owner-pointer form and the mission verdict unchanged |

**No Critical finding is open.** No finding was recorded as closed by this iteration: closure belongs to the recording lens, in the review that follows.

**Resolved this iteration** — each closure the recording lens's act in the E-4 code review: Implementation Model#F6 (vehicle decision on PR #24 — the corrected `IsMonthInRange()` form rides the reworked head), Implementation Model#F7 (the endpoint mapping is a `ClockingModule` extension called as one line; `Program.cs` carries module call lines only), Implementation Model#F8 (the response-class branch in `postPress`/`deliver`), Implementation Model#F9 (the script-harness test area landed and executed by CI), Change Request#F1, Test Case#F1 and the earlier trace-gap trio.

**The two variances are registered as risks, not as findings.** Variance O (the composition merged onto the iteration branch; PR #33 is open; EC-30, EC-31, EC-36, EC-40 and EC-42 read partly met) and variance P (the spend) are recorded above with root cause and adjustment and each carries its trace into the Risk List — R014 re-scored Moderate, R011's avoid stage outstanding, R007 High. No artifact is defective for either.

```plantuml
@startuml
title Portal — the findings open at the Elaboration E-4 close, by owner, and what closes each

skinparam classAttributeIconSize 0

package "Major — 1 record" as MAJ {
  class "Review Record F2  Management Reviewer\nexit-criterion-unmet — the LCA Gate B progression:\ncloses on the stakeholder grant at the re-asked Gate B" as RR2
}

package "Minor — 6 records" as MIN {
  class "Implementation Model F10  Code Reviewer\ncontained-defect — the clocking POST endpoint misses\nthe claim-absent half of SS-01" as IM10
  class "Software Architecture Document F6  Software Architect\ncontained-defect — the rank-6 risks row restates R013\nat a superseded standing" as SAD6
  class "Design Model F3  Designer\ntrace-copied — the CLS-027 row inverts the registered edge" as DM3
  class "Design Model F4  Designer\ncontained-defect — INT-009 ReadGroupMembershipAsync\nhas no consuming realization" as DM4
  class "Design Model F5  Designer\ncontained-defect — the InsertAsync annotation contradicts\nINT-002 null-supersedes" as DM5
  class "Test Evaluation Summary F9  Test Manager\nIARI-SCM — the Test Summary and Defects and Incidents\ncarry the E-3 surface and tracker read" as TES9
}

class "Iteration Assessment — written before the milestone review" as REC {
  status : the seven records open at this close are listed,
  never as closed — each closure is its recording lens act
  critical : none open
}

RR2 --> REC
IM10 --> REC
SAD6 --> REC
DM3 --> REC
DM4 --> REC
DM5 --> REC
TES9 --> REC

note bottom of REC
  No Critical finding is open. The milestone review that follows
  re-inspects every record above; this record states facts, not verdicts.
end note
@enduml
```

**Scope and plan adjustments for the next iteration — recorded now, scheduled in the plan.**

1. **EC-30, EC-31, EC-36, EC-40 and EC-42 carry into the next Elaboration iteration with their wording intact** — no criterion reworded, none waived (Iteration Plan, Evaluation Criteria).
2. **The merge of PR #33 (`iteration/E3` → `main`) is the first Integrator work item** — its baseline tagged, then the Integrator's Architecture Build establishes a successful run of `.github/workflows/ci.yml` at the then-head of `main` (R011's avoid stage). Nothing in the Test line records a result on the head before it lands.
3. **The Architecture Baseline Gate verdict is recorded on the merged build that will exist** — acceptance, or a departure raised as a Change Request (EC-36).
4. **The Test Manager restates the Test Summary over the E-4 execution and a fresh tracker read** — Test Evaluation Summary#F9, the second half of EC-31 (work item 16).
5. **Issues #5, #6, #7, #8, #15, #17, #18, #19, #20, #28, #34 and #35 are the executor work that follows** — each closes on the verification row its Issue names; the closure guard refuses #5 and #7 while their linked pull requests are open.
6. **The two gap rows the E-4 execution exposed — rows 20 and 21 — are the Test Designer's to convert**, and Implementation Model#F10 is the defect gap row 20 hunts.
7. **No risk is retired this iteration and none is upgraded on a guess** — R001, R006, R007, R008, R010, R011, R012 and R014 re-read; R014 re-scored Moderate (P2 × I4 = 8) on the composition merge; R007 stays High; R013 stays retired (Risk List).
8. **The E-4 measurement is recorded here and in the Risk List's R007 row and is quoted nowhere else** — a per-iteration observation, not a phase actual: the only Elaboration actual the system records covers its three closed iterations (62,357,309 tokens, 2.7 h, 0 s queue). The next plan's forecast base is the measured actuals the system records, in both currencies, apart (this record, Reconciliation of the recorded spend and invocation figures; Iteration Plan#F2).
9. **No declared scope is cut or deferred, and no agent role is added.** Eleven use cases stand; the remedy for a phase that does not close is another iteration of the phase, never a scope cut and never more parallel roles.

**Whether the phase advances is not this record's to declare.** The LCA milestone review re-inspects every open finding record on this baseline, and the stakeholder is asked at Gate B, once, by the Management Reviewer after a satisfactory review. Six of the fourteen exit criteria the plan carried are met, seven partly met, one follows this record; this record states the facts the review weighs.

### Construction iteration 1 — rework required

**The findings the ledger carries open at this assessment — six Major records over two logical defects, and the Minor records the ledger names.** They are listed as the findings ledger carries them now; the milestone review that follows re-inspects every one, and closure is the recording lens's act in that review, not this record's.

| Finding | Severity | Criterion | Owner | Disposition at this assessment |
|---|---|---|---|---|
| Design Model#F7, Use-Case Model#F7, Software Architecture Document#F7, Test Case#F3 (Reviewer, four records, one logical defect) — seven trace links stand SUSPECT at the ends that changed this cycle | Major | trace-gap | Designer (TC-057 → CLS-007); System Analyst (SEQ-001 → UC-001, R014 → UC-001, R014 → UC-007, TC-057 → UC-009, TC-057 → UC-010); Software Architect (R014 → COMP-001) | **Open — the owners' registration is unregistered.** The System Analyst registers its review of the five changed UC ends, the Designer of the changed CLS-007 against TC-057's restated `Tests` edge, the Software Architect of the changed COMP-001 against the re-registered R014 edge. Clearance test: the tree re-read carries all seven unmarked |
| Implementation Model#F1 (Reviewer) — the iteration is not delivered: `PR #39` (`iteration/C1` → `main`) is open with review state CHANGES_REQUESTED on build structure | Major | exit-criterion-unmet | Implementer + Integrator | **Open.** The Implementer deletes `github/workflows/ci.yml` and the `github/` directory from the pull request — the file was emptied and not deleted, and a zero-byte pipeline definition at a path the provider does not read is still a second definition in the tree; the Software Architect re-verdicts the pull request on build structure; the Integrator merges when APPROVED, tags the baseline, and runs the declared build at the then-head |
| Implementation Model#F2 (Reviewer) — six stale Elaboration vehicle pull requests (#1, #2, #3 → `iteration/E1`; #10, #12, #13 → `iteration/E2`) are still open although their content is on the mainline | Major | exit-criterion-unmet | the six branch owners | **Open.** The six are closed without merging — the vehicles were superseded by the rebase-plus-composition route. The open-PR surface then reads only the real integration vehicle, and the CCM closure guard no longer holds Issues #5, #6 and #7 open |
| Risk List#F5 (Management Reviewer and Reviewer, two lens records, one defect) — two prose sites misstated what their owner surfaces carry | Minor | contained-defect | Project Manager | **Corrected.** The Mitigation and Contingency lead's avoided set now reads R015 and R016 only, with R001 and R003 kept in the accepted remainder at the class each names; the trace-graph paragraph is restated to the seven awaiting-review links with each link's steward, the "pair" wording dropped |
| Iteration Assessment#F7 (Management Reviewer) — the Construction C-1 block's trace-cleanliness statements understated the suspect set | Minor | contained-defect | Project Manager | **Corrected.** O5's exception list, EC-67's evidence cell and the scope adjustment below now name the seven awaiting-review links with each steward; EC-67 still reads Met on its own six-edge test. (This finding is itself the second record of that defect; the correction is the one act above.) |
| Test Evaluation Summary#F10 (Reviewer, occurrence 2) — the Defects and Incidents lead cites a superseded tracker read | Minor | contained-defect | Test Manager | **Owned by the Test Manager** — one fresh tracker read and one section write restating the counts, the closed table and the live `cr:approved` state with priority and executor per issue. Whether the defect is gone is the Reviewer lens's verdict at this review |

**One fact the four trace-gap records carry, stated once here.** Seven trace links await a steward's review at this milestone: `SEQ-001 → UC-001`, `R014 → UC-001`, `R014 → UC-007`, `TC-057 → UC-009` and `TC-057 → UC-010` (System Analyst); `TC-057 → CLS-007` (Designer); `R014 → COMP-001` (Software Architect). Each end changed this cycle — the SEQ-001 amendment, the R014 retirement the Risk List records, the TC-057 restatement under Issue #34, and the CLS-007 and COMP-001 construction amendments. Clearing them is one registration per steward; a suspect trace left open at the milestone is a Major trace gap by the precedent of the six directory-area edges, which EC-67 records as clean.

**No Critical finding is open.** No finding was recorded as closed by this iteration: closure belongs to the recording lens, in the review that follows.

**The two variances are registered as risks, not as findings.** Variance Q (the iteration-close pull request is open on one build-structure remediation; EC-62 and EC-63 not met, EC-64, EC-65 and EC-68 partly met) and variance R (the spend) are recorded above with root cause and adjustment and each carries its trace into the Risk List — R015 re-scored High, R016 raised, R007 High. No artifact is defective for either.

```plantuml
@startuml
title Portal — the findings open at the Construction iteration 1 close, by severity, and what closes each

skinparam classAttributeIconSize 0

package "Major — 6 records, two logical defects" as MAJ {
  class "Design Model F7  Reviewer\ntrace-gap — TC-057 to CLS-007\ncloser: Designer" as DM7
  class "Use-Case Model F7  Reviewer\ntrace-gap — SEQ-001 to UC-001, R014 to UC-001 and UC-007,\nTC-057 to UC-009 and UC-010\ncloser: System Analyst" as UCM7
  class "Software Architecture Document F7  Reviewer\ntrace-gap — R014 to COMP-001\ncloser: Software Architect" as SAD7
  class "Test Case F3  Reviewer\ntrace-gap — the same three TC-057 edges\nclosers: System Analyst and Designer,\nno change to the catalog rows" as TC3
  class "Implementation Model F1  Reviewer\nexit-criterion-unmet — PR 39 open, changes requested\non build structure, the duplicate file emptied not deleted\nclosers: Implementer deletes, Integrator merges and runs" as IM1
  class "Implementation Model F2  Reviewer\nexit-criterion-unmet — six stale vehicle PRs open\ncloser: the six branch owners, closing without merging" as IM2
}

package "Minor — 3 records" as MIN {
  class "Risk List F5  Management Reviewer and Reviewer\ntwo lens records, one defect — the Mitigation lead and the\ntrace-graph paragraph\ncorrected in this artifact" as RL5
  class "Iteration Assessment F7  Management Reviewer\nthe trace-cleanliness statements understated the suspect set\ncorrected in this artifact" as IA7
  class "Test Evaluation Summary F10  Reviewer\noccurrence 2 — superseded tracker read\nowner: Test Manager" as TES10
}

class "Iteration Assessment — written before the milestone review" as REC {
  status : the records open at this close are listed,
  never as closed — closure is the recording lens act
  critical : none open
}

DM7 --> REC
UCM7 --> REC
SAD7 --> REC
TC3 --> REC
IM1 --> REC
IM2 --> REC
RL5 --> REC
IA7 --> REC
TES10 --> REC

note bottom of REC
  No Critical finding is open. The seven awaiting-review trace links are
  carried by the four trace-gap records above: SEQ-001 to UC-001,
  R014 to UC-001 and UC-007, TC-057 to UC-009 and UC-010 (System Analyst);
  TC-057 to CLS-007 (Designer); R014 to COMP-001 (Software Architect).
end note
@enduml
```

**Scope and plan adjustments for the next iteration — recorded now, scheduled in the plan.**

1. **EC-62, EC-63, EC-64, EC-65 and EC-68 carry into Construction iteration 2 with their wording intact** — no criterion reworded, none waived (Iteration Plan, Evaluation Criteria).
2. **The deletion of the duplicate workflow file is the first work item among the work that changes content** — the Implementer deletes `github/workflows/ci.yml` and the `github/` directory from `PR #39` (the file stands emptied and not deleted); the Software Architect re-verdicts the pull request on build structure; the Integrator merges `PR #39` onto `main`, tags its baseline, and the declared build `.github/workflows/ci.yml` runs at the then-head (R015's avoid stage).
3. **The six stale vehicle pull requests (#1, #2, #3, #10, #12, #13) are closed without merging** — Implementation Model#F2; the open-PR surface then reads only the real integration vehicle and the CCM closes Issues #5, #6 and #7 on the evidence clause their Issues name.
4. **The seven awaiting-review trace links are cleared by their stewards before the milestone is asked** — the System Analyst (five links), the Designer (`TC-057 → CLS-007`), the Software Architect (`R014 → COMP-001`); one registration per steward, no change to any catalog row.
5. **The news family — UC-002, UC-003, UC-004, UC-005, UC-006 — is this iteration's increment** — implemented, integrated and tested on the head; the featured-at-most-one invariant (CON-003) asserted at the store; the audit subject per `ck_audit_subject`.
6. **R016's avoid stage executes here** — the Test Designer replaces the suite's silent return with an explicit failure (Issue #18) and the Tester executes the assertions Issues #17, #19, #28, #35, #40 and #41 name.
7. **The Designer lands the two Design Model contract rows** — `INT-005`'s refusal contract and `API-001`'s 401 answer for the SS-01 refusal.
8. **No risk is retired at this re-read and none is upgraded on a guess** — R008 kept open with the half a test result removed and the half it did not; R015 stands High on its materialisation; R016 stands Significant; R011, R013 and R014 stand retired (Risk List).
9. **This iteration's measurement is recorded here and in the Risk List's R007 row and is quoted nowhere else** — a per-iteration observation, not a phase actual: the measured actuals the system records cover the two closed phases (Inception 3 iterations, 21,539,828 tokens, 1.2 h agent time, 60 min queue; Elaboration 4 iterations, 95,516,963 tokens, 3.2 h agent time, 60 min queue). The next plan's forecast base is those actuals, in both currencies, apart (this record, Adherence to Plan; Iteration Plan).
10. **No declared scope is cut or deferred, and no agent role is added.** Eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011; the remedy for a phase that does not close is another iteration, never a scope cut and never more parallel roles.

**Whether the phase advances is not this record's to declare.** The IOC milestone review re-inspects every open finding record on this baseline, and the stakeholder is asked at Gate C, once, by the Management Reviewer after a satisfactory review. Four of the eleven exit criteria the plan carried are met, three partly met, two not met, one is this record and one follows it; this record states the facts the review weighs.

### Construction iteration 2 — rework required

**The findings the ledger carries open at this assessment — six Major records over two logical defects, and the Minor records the ledger names.** They are listed as the findings ledger carries them now; the milestone review that follows re-inspects every one, and closure is the recording lens's act in that review, not this record's. No Critical finding is open.

| Finding | Severity | Criterion | Owner | Disposition at this assessment |
|---|---|---|---|---|
| Design Model#F7, Use-Case Model#F7, Software Architecture Document#F7, Test Case#F3 (Reviewer, four records, one logical defect) — seven trace links stand SUSPECT at the ends that changed this cycle | Major | trace-gap | Designer (`TC-057 → CLS-007`); System Analyst (`SEQ-001 → UC-001`, `R014 → UC-001`, `R014 → UC-007`, `TC-057 → UC-009`, `TC-057 → UC-010`); Software Architect (`R014 → COMP-001`) | **Landed — EC-73 met.** The trace tree read at this assessment returns all seven with no SUSPECT marker, each steward's Formal Trace Registration having executed this cycle. The records stay open in the ledger until the Reviewer lens resolves them at the review that follows |
| Implementation Model#F1 (Reviewer) — the iteration is not delivered: `PR #39` (`iteration/C1` → `main`) is open with review state CHANGES_REQUESTED on build structure | Major | exit-criterion-unmet | Implementer + Integrator | **Open.** The duplicate `github/workflows/ci.yml` stands **emptied to zero bytes on the pull request and not deleted**, and the Code Reviewer re-emitted REQUEST CHANGES on that module. The Implementer deletes the file and the `github/` directory (Issue #44, `priority:critical`), the Software Architect re-verdicts the pull request on build structure, the Integrator merges, tags the C-1 baseline and runs the declared build at the then-head |
| Implementation Model#F2 (Reviewer) — six stale Elaboration vehicle pull requests (#1, #2, #3 → `iteration/E1`; #10, #12, #13 → `iteration/E2`) are still open although their content is on the mainline | Major | exit-criterion-unmet | the six branch owners | **Open.** The Change Request ledger's closure guard read live returns all six still open, so Issues #5 and #7 stay held on their linked pull requests. The six are closed without merging; the open-PR surface then reads only the real integration vehicle |
| Risk List#F5 (Management Reviewer and Reviewer, two lens records, one defect) — the Mitigation lead labelled R001 and R003 stage-avoided and the trace-graph paragraph counted a suspect "pair" | Minor | contained-defect | Project Manager | **Corrected.** The Mitigation and Contingency lead now reads the avoided set as R015 and R016 only, with R001 and R003 in the accepted remainder at the class each names; the trace-graph paragraph reads the seven links that awaited a steward at the C-1 close and now read unmarked. The convergent Reviewer-lens record clears on the same act |
| Iteration Assessment#F7 (Management Reviewer) — the C-1 block's trace-cleanliness statements understated the suspect set | Minor | contained-defect | Project Manager | **Corrected.** The C-1 O5 row, EC-67's evidence cell and the C-1 Rework Required paragraph name the seven awaiting-review links with each steward; EC-67 still reads Met on its own six-edge test |
| Test Evaluation Summary#F10 (Reviewer, occurrence 2) — the Defects and Incidents lead cites a superseded tracker read | Minor | contained-defect | Test Manager | **Owned by the Test Manager** — the section was restated over a live tracker read this iteration; whether the defect is gone is the Reviewer lens's verdict at this review |

**The findings resolved this cycle, by their recording lens.** Implementation Model#F10 (occurrence 2) and Implementation Model#F11 closed at the Code Reviewer's reconcile pass, verified on the file state at `iteration/C1`; Implementation Model#F6, #F8 and #F9 had closed at the E-4 reconcile. No finding was closed by this record: closure is the recording lens's act.

**One fact the four trace-gap records carried, stated once here.** The seven links — `SEQ-001 → UC-001`, `R014 → UC-001`, `R014 → UC-007`, `TC-057 → UC-009` and `TC-057 → UC-010` (System Analyst); `TC-057 → CLS-007` (Designer); `R014 → COMP-001` (Software Architect) — read unmarked at this close. Their stewards' registration executed this cycle and EC-73 records it met.

**The two variances are registered as risks, not as findings.** Variance T (the pull request is open on one file that was emptied and not deleted; the news family is on no ref; EC-62, EC-63, EC-64, EC-65, EC-74, EC-75 and EC-76 not met) and variance U (the spend) are recorded above with root cause and adjustment, and each carries its trace into the Risk List — R015 standing High with its avoid stage unexecuted, R016 standing Significant likewise, R007 High. No artifact is defective for either.

```plantuml
@startuml
title Portal — the findings the ledger carries open at the Construction iteration 2 close, by severity, and what closes each

skinparam classAttributeIconSize 0

package "Major — 6 records, two logical defects" as MAJ {
  class "Design Model F7  Reviewer\ntrace-gap — TC-057 to CLS-007\ncloser: Designer — registration landed" as DM7
  class "Use-Case Model F7  Reviewer\ntrace-gap — SEQ-001 to UC-001, R014 to UC-001 and UC-007,\nTC-057 to UC-009 and UC-010\ncloser: System Analyst — registration landed" as UCM7
  class "Software Architecture Document F7  Reviewer\ntrace-gap — R014 to COMP-001\ncloser: Software Architect — registration landed" as SAD7
  class "Test Case F3  Reviewer\ntrace-gap — the same three TC-057 edges\nclosers: System Analyst and Designer" as TC3
  class "Implementation Model F1  Reviewer\nexit-criterion-unmet — PR 39 open, the dead-path file\nemptied and not deleted\nclosers: Implementer deletes, Integrator merges and runs" as IM1
  class "Implementation Model F2  Reviewer\nexit-criterion-unmet — six stale vehicle PRs open\ncloser: the six branch owners, closing without merging" as IM2
}

package "Minor — 4 records" as MIN {
  class "Risk List F5  Management Reviewer and Reviewer\ntwo lens records, one defect — corrected in this artifact" as RL5
  class "Iteration Assessment F7  Management Reviewer\ncorrected in this artifact" as IA7
  class "Test Evaluation Summary F10  Reviewer\noccurrence 2 — superseded tracker read\nowner: Test Manager" as TES10
}

class "Iteration Assessment — written before the milestone review" as REC {
  status : the records open at this close are listed,
  never as closed — closure is the recording lens act
  critical : none open
}

DM7 --> REC
UCM7 --> REC
SAD7 --> REC
TC3 --> REC
IM1 --> REC
IM2 --> REC
RL5 --> REC
IA7 --> REC
TES10 --> REC

note bottom of REC
  No Critical finding is open. The trace-stewardship act landed this cycle: the trace
  tree read at this assessment returns the seven links unmarked — SEQ-001 to UC-001,
  R014 to UC-001 and UC-007, TC-057 to UC-009 and UC-010, TC-057 to CLS-007,
  R014 to COMP-001 — closure being each recording lens act at the review.
end note
@enduml
```

**Scope and plan adjustments for the next iteration — recorded now, scheduled in the plan.**

1. **EC-62, EC-63, EC-64, EC-65, EC-74, EC-75 and EC-76 carry into Construction iteration 3 with their wording intact** — no criterion reworded, none waived (Iteration Plan, Evaluation Criteria).
2. **Issue #44 is the first work item among the work that changes content** — the Implementer deletes `github/workflows/ci.yml` and the `github/` directory from `PR #39` (emptied is not deleted); the Software Architect re-verdicts the pull request on build structure; the Integrator merges, tags the C-1 baseline and runs the declared build at the then-head — R015's avoid stage.
3. **Issue #45 is the increment** — UC-002..UC-006 built on a branch of its own to the declared contract: the closed news-category list of CON-021, the at-most-one-featured invariant of CON-003 asserted at the store, the audit row per publish, edit and unpublish of NFR-003, the HR-only authorization of NFR-005.
4. **The six stale vehicle pull requests (#1, #2, #3, #10, #12, #13) are closed without merging** — Implementation Model#F2; the open-PR surface then reads only the real integration vehicle and the closure guard releases Issues #5 and #7.
5. **R016's avoid stage executes** — the Test Designer replaces the suite's silent return with an explicit failure (Issue #18) and the Tester executes the assertions Issues #17, #19, #28, #35, #40 and #41 name.
6. **No risk is retired at this re-read and none is upgraded on a guess** — R015 and R016 stand open at the scoring their rows carry with their avoid stages unexecuted; R011, R013 and R014 stand retired (Risk List).
7. **This iteration's measurement is recorded here and in the Risk List's R007 row and is quoted nowhere else** — a per-iteration observation, not a phase actual: the measured actuals the system records cover the two closed phases (Inception 3 iterations, 21,539,828 tokens, 1.2 h agent time, 60 min queue; Elaboration 4 iterations, 95,516,963 tokens, 3.2 h agent time, 60 min queue). The next plan's forecast base is those actuals, in both currencies, apart (this record, Adherence to Plan; Iteration Plan).
8. **No declared scope is cut or deferred, and no agent role is added.** Eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011; the remedy for an iteration that does not close is another iteration, never a scope cut and never more parallel roles.

**Whether the phase advances is not this record's to declare.** The IOC milestone review re-inspects every open finding record on this baseline, and the stakeholder is asked at Gate C, once, by the Management Reviewer after a satisfactory review. Six of the fourteen exit criteria the plan carried are met, seven not met, one follows this record; this record states the facts the review weighs.

