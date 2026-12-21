## Document Control
- Phase: Construction
- Status: Draft — Construction iteration 2 is the current plan; the Construction schedule baselined in the Coarse Roadmap
- Milestone Target: Initial Operational Capability (IOC) — not achieved
## Iteration Objectives
**Construction iteration 2 — the convergence iteration and the news family.** Construction C-1 closed without the IOC milestone: the milestone review returned Not Accepted on six open Major records and Gate C was withheld, so the phase takes an iteration it had not planned. This iteration carries the C-1 convergence chain with its criteria' wording intact and delivers its own increment — the five news use cases. Implementation and Test are Critical in this phase.

The measured base behind this plan is **two closed phases**, in the two currencies, never summed. Inception — 3 iterations, 21,539,828 tokens of agent work, 1.2 h of agent elapsed time, 60 min of stakeholder queue time, 20 agent runs, 10 artifacts. Elaboration — 4 iterations at its close, 95,516,963 tokens of agent work, 3.2 h of agent elapsed time, 60 min of stakeholder queue time, 34 agent runs, 13 artifacts (Measured Actuals). The Construction phase has not closed, so it has no phase actual: no per-iteration figure is quoted, and none is derived from these rows.

| # | Objective | Evidence that closes it |
|---|---|---|
| O1 | The one remediation the Iteration Baseline Review named on the iteration-close pull request is executed and the pull request merged — R015's avoid stage | EC-62: the duplicate `github/workflows/ci.yml` and the `github/` directory **deleted** from `PR #39`, the declared build `.github/workflows/ci.yml` the only pipeline, and the Iteration Baseline Review re-verdicting the pull request accepted on build structure. EC-63: `PR #39` merged onto `main`, its baseline tagged, and a successful run of the declared build at the then-head |
| O2 | UC-001, UC-007 and UC-009 are implemented, integrated and tested end to end **on the head of `main`** | EC-64: the clocking press with its current-month history, the directory search with the category filter and the HR monthly CSV export to the eight-column contract — in `src/` on the head, every class named in the Design Model inventory |
| O3 | The three architecturally significant paths carry executed results **on the head** against the CON-017 stand-ins, and the assertions the gap issues name are executed | EC-65: the AC-005 retry and duplicate-rejection path, the empty AD attribute over the wire and the CSV export contract — each an Executed verdict, a Pass or a Fail, never Blocked; the per-case verdicts in the Test Case artifact. R016's avoid stage: the assertions Issues #17, #19, #28, #35, #40 and #41 name executed, and Issue #18's silent return replaced by an explicit failure |
| O4 | The news family — UC-002, UC-003, UC-004, UC-005, UC-006 — is implemented, integrated and tested end to end | The employee news list with the category filter (CON-021) and the featured banner; HR publish, edit, unpublish and feature with the audit row per action (NFR-003); the featured-at-most-one invariant (CON-003) asserted at the store per `trg_news_item_featured_clear`; the audit subject per `ck_audit_subject` |
| O5 | The seven trace links awaiting a steward's review are cleared by their stewards | The System Analyst's Formal Trace Registration of `SEQ-001 → UC-001`, `R014 → UC-001`, `R014 → UC-007`, `TC-057 → UC-009` and `TC-057 → UC-010`; the Designer's of `TC-057 → CLS-007`; the Software Architect's of `R014 → COMP-001` — the tree re-read carrying all seven unmarked. Use-Case Model#F7, Design Model#F7, Software Architecture Document#F7 and Test Case#F3 closed by them |
| O6 | The six stale Elaboration vehicle pull requests are closed without merging, so the open-PR surface reads as the truth | Implementation Model#F2: PRs #1, #2, #3, #10, #12 and #13 closed by their branch owners; Issues #5, #6, #7 then close on the evidence clause their Issues name |
| O7 | The two architecture contract rows the C-1 close left unlanded are landed, and every other open finding is corrected in its artifact | EC-68: the `INT-005` refusal contract and `API-001`'s 401 answer for the SS-01 refusal amended in the Design Model; Test Evaluation Summary#F10 restated from a live tracker read |
| O8 | The risk register is re-read against what C-2 proves and Gate C is re-asked once after a satisfactory review | The register re-read — R015 and R016 carried open at the scoring their rows name, none retired without the artifact, result or observation that removes its cause; the Iteration Assessment written before the review; Gate C re-asked once, by the Management Reviewer |

**The risks this iteration confronts, in magnitude order.** R012 (16, High) — the stakeholder withholds the sanction at a gate, which it has done at the C-1 close; R007 (16, High) — spend rises without the milestone passing; **R015 (16, High, avoid) — the duplicate pipeline file at a path the provider does not read, this iteration's first avoid stage**; R003 (12, Significant) — the human validation of the real Keycloak and AD that Infrastructure owes, which has not arrived; R010 (12, Significant) — the acceptance criteria are conditions on people on the corporate network; **R016 (12, Significant, avoid) — the executed evidence reports green while the assertions never ran**; R001 (9, Significant) — the AD attributes may be empty across the three offices; R004 (9, Significant) — a gate is a queue of days. Then R005 (8), R006 (8), R009 (8), R002 (6), R008 (6, the idempotency half removed by a test result and the day-rule half unproven). R011, R013 and R014 are retired on the record that removes each cause (Risk List).

**Out of these objectives this iteration.** The HR clocking operations and the category write: UC-008, UC-010 and UC-011 are C-3's, and those boundaries, interfaces and mechanisms stand baselined. No acceptance criterion is verified by test against the product where its evidence is a human measurement on the corporate network — those stay bound to Transition T-1 (R010).

**What this iteration does not do.** It does not re-open the declared scope, confirmed at Gate A and unchanged since. It does not cut or defer any declared use case; the eleven stand. It does not add an agent role to shorten the iteration. It does not set a token budget (CON-016). It does not re-open the design baseline: no design change is ordered beyond the findings the ledger carries and the two contract rows the C-1 close left unlanded.

**Why another iteration and not another remedy.** The three variables are scope, schedule and agent parallelism. Declared scope is a ceiling and is never cut to fit a plan; adding agent roles increases coordination overhead — the contention the composition-root blocker already recorded. The lever the policy names is iteration count, and this is the iteration the C-1 close proved necessary. What it fixes is a sequence of single acts: one file deleted, one pull request merged, six stale pull requests closed, seven trace links registered, the news family built and executed.
## Plan and Milestones
### Coarse Roadmap

Twelve iterations across four phases, four milestone markers, four stakeholder confirmation gates. Inception closed in three iterations; Elaboration closed in four, its fourth iteration ordered by the LCA review's Not Accepted verdict at the E-3 close. Construction is **in progress at C-2** and holds four iterations; Transition holds one. The rubber profile's starting point for iteration count is Inception 5 % / Elaboration 20 % / Construction 65 % / Transition 10 %; this roadmap bends it toward Elaboration and expands Construction from three iterations to four, it states why. Twelve iterations sits above the upper edge of the 6 ± 3 rule — carried as R007.

| Phase | Iterations | State | Milestone | Milestone exit question |
|---|---|---|---|---|
| Inception | I-1, I-2, I-3 | Closed — measured actual recorded | LCO | Do the stakeholders agree on the scope, is the project viable, are the initial risks identified and answered? — asked and granted at Gate A |
| Elaboration | E-1, E-2, E-3, E-4 | Closed — measured actual recorded; sanctioned at Gate B | LCA | Is the architecture baselined and proven against the three architecturally significant use cases, and is the plan for Construction credible? — asked and granted at Gate B |
| Construction | C-1, C-2, C-3, C-4 | In progress — C-1 closed without passing the IOC; C-2 is the current iteration | IOC | Is the system usable end to end by the declared actors in the test environment? |
| Transition | T-1 | Planned | PR | Are the acceptance criteria met and is the product ready for Infrastructure to deploy? |

**Why the profile bends.**

- **Inception took three iterations.** I-1 produced the declared baseline; the stakeholder withheld the sanction at Gate A with two Major findings open. I-2 corrected them; the LCO re-review withheld the sanction again with one Major finding open. I-3 corrected every finding the review left open, and the LCO was granted at the third ask.
- **Elaboration holds four iterations.** Three planned plus one ordered by the E-3 close's Not Accepted verdict. The phase closed at E-4 on the architecture composed over one composition root, merged and sanctioned at Gate B.
- **Construction holds four iterations.** Three planned — C-1 the three mechanisms built into declared behaviour, C-2 the news family, C-3 the HR clocking operations and the category write. The fourth is the iteration the Construction C-1 close proved necessary: the IOC milestone review returned Not Accepted with six open Major records and Gate C was withheld, so EC-62, EC-63, EC-64, EC-65 and EC-68 carry into C-2 with their wording intact and the phase needs an iteration it had not planned — R015 materialised at High.
- **Transition holds one iteration** with no user-training cycle — the portal is declared to need none (AC-004, NFR-009) and its deployment is Infrastructure's (CON-015).

**The Construction schedule, carried into this phase.** Four iterations, each ending in its own Test Execution and its own iteration close; the IOC milestone review follows the last. The schedule is use-case driven, as the process is: each iteration selects its use cases by identifier and delivers working, integrated, tested behaviour — not a phase of a waterfall.

| Construction iteration | Use cases selected | The increment it delivers | Its own exit condition |
|---|---|---|---|
| C-1 (closed — IOC not passed) | UC-001, UC-007, UC-009 | A clocking press that records, shows own current-month history and survives a 5-minute outage (AC-005); the directory search over the read-only LDAP read with the category filter; the HR monthly CSV export to the eight-column contract | Implemented, integrated and tested end to end at the iteration ref; the iteration-close pull request `PR #39` open on one build-structure remediation and not merged — the increment is not on the head of `main` |
| C-2 (CURRENT) | UC-002, UC-003, UC-004, UC-005, UC-006 | The news family — employees read and filter; HR publishes, edits, unpublishes and features; the featured-at-most-one invariant (CON-003) verified at the store; the audit row per publish, edit and unpublish (NFR-003) — **carrying the C-1 convergence chain**: the duplicate workflow deleted, `PR #39` merged, the baseline tagged, the declared build run at the then-head, the executed results read there | The five use cases implemented, integrated and tested on the head; the C-1 exit criteria EC-62, EC-63, EC-64, EC-65 and EC-68 closed with their wording intact; the six stale vehicle pull requests closed; the seven suspect trace links cleared |
| C-3 | UC-008, UC-010, UC-011 | Category assignment from the directory screen; the HR oversight view; HR correction and insertion of clockings with the audit trail; User Documentation written by the Technical Writer | The three use cases implemented, integrated and tested; User Documentation; the IOC milestone review |
| C-4 | Carried scope, re-selected at the C-3 close | The iteration the Construction C-1 close proved necessary — the declared scope not yet executable on the head of `main` | Set at the close of the iteration that precedes it; no work item carries a size |

**Two currencies, never added.** Agent work is measured in tokens and in elapsed time; human gates are measured in days of queue time — waiting, not working. The two are reported side by side and never summed. **Two phases have closed, so their measured actuals replace every assumed share:**

| Phase | Iterations | Agent time | Stakeholder queue | Tokens | Agent runs | Artifacts |
|---|---|---|---|---|---|---|
| Inception | 3 | 1.2 h | 60 min | 21,539,828 | 20 | 10 |
| Elaboration | 4 | 3.2 h | 60 min | 95,516,963 | 34 | 13 |

No per-iteration figure is quoted — the phase actual is the only measured figure this system records, and the Construction phase has not closed. No token budget exists and none is set (CON-016): an iteration ends when its exit criteria pass, and declared scope is never cut or deferred to fit an estimate.

**What the measured actuals say to this plan.** Four Elaboration iterations spent 95,516,963 tokens of agent work and 3.2 h of agent elapsed time — 4.4 times the tokens of the whole Inception phase against 0.6 h more of agent time — with 60 min of stakeholder queue time, and the phase took a fourth iteration it had not planned before its gate was granted. Construction C-1 took an iteration and closed without the milestone it was planned to reach; its measurement is recorded in the Iteration Assessment and in the R007 row of the Risk List. That is R007 at High, and it is the one measurement that changes a decision here: the merge chain goes first, the iteration is scoped to what it can actually close, and every work item that only re-reads a held baseline is cut to the finding it corrects.

**The forecast basis, stated plainly.** Every figure in this plan is one of the two closed-phase actuals above, in the currency it was measured in, never summed. An Elaboration actual covers four iterations and is not divided by four: this system records no per-iteration figure, so **no figure is projected for C-2 and none is derived from the phase actual by arithmetic.** No calendar span is derived from any figure in this plan.

**A human gate is a risk, not an estimate.** Each of the four gates above is bounded in the Risk List (R004): ceiling 14 days of queue time, after which the process suspends and nothing is auto-filled. Gate A was asked three times and granted at the third; Gate B was asked at the E-1 close, refused, and granted at the Elaboration E-4 close; Gate C was asked at the Construction C-1 close and withheld — the IOC review returned Not Accepted with six open Major records. Gate C is re-asked once at the close of this iteration, by the Management Reviewer, after a satisfactory milestone review. The measured stakeholder queue time of the closed phases is 60 min in Inception and 60 min in Elaboration. No gate is given a forecast, and no calendar date is projected from any figure in this plan — the diagrams below are unanchored.

**What the register looks like entering C-2.** R012 and R007 stand at High (16) — the gate withheld at the C-1 close, and the spend that has not passed a milestone since the phase opened. R015 stands at High (16), **avoid**, materialised on the Iteration Baseline Review's verdict on `PR #39` and on the merge that did not happen; R016 stands at Significant (12), **avoid**, raised on the executed-evidence state the C-1 close recorded. R003 and R010 stand at Significant (12) — the human validation of the real Keycloak and AD not arrived, and acceptance criteria that are conditions on people; R001 and R004 at 9. R011, R013 and R014 are retired on the records their rows name.

```plantuml
@startgantt
title Portal — iteration sequence, milestones and human gates (unanchored, no dates)

[I-1 Inception] lasts 1 days
[I-2 Inception] lasts 1 days
[I-3 Inception] lasts 1 days
[E-1 Elaboration] lasts 1 days
[E-2 Elaboration] lasts 1 days
[E-3 Elaboration] lasts 1 days
[E-4 Elaboration] lasts 1 days
[C-1 Construction] lasts 1 days
[C-2 Construction] lasts 1 days
[C-3 Construction] lasts 1 days
[C-4 Construction] lasts 1 days
[T-1 Transition] lasts 1 days

[I-2 Inception] starts at [I-1 Inception]'s end
[I-3 Inception] starts at [I-2 Inception]'s end
[E-1 Elaboration] starts at [I-3 Inception]'s end
[E-2 Elaboration] starts at [E-1 Elaboration]'s end
[E-3 Elaboration] starts at [E-2 Elaboration]'s end
[E-4 Elaboration] starts at [E-3 Elaboration]'s end
[C-1 Construction] starts at [E-4 Elaboration]'s end
[C-2 Construction] starts at [C-1 Construction]'s end
[C-3 Construction] starts at [C-2 Construction]'s end
[C-4 Construction] starts at [C-3 Construction]'s end
[T-1 Transition] starts at [C-4 Construction]'s end

[LCO] happens at [I-3 Inception]'s end
[LCA] happens at [E-4 Elaboration]'s end
[IOC] happens at [C-4 Construction]'s end
[PR] happens at [T-1 Transition]'s end

[Gate A - LCO - granted] happens at [LCO]'s end
[Gate B - LCA - granted] happens at [LCA]'s end
[Gate C - IOC confirmation] happens at [IOC]'s end
[Gate D - PR confirmation] happens at [PR]'s end
@endgantt
```

Each bar is a sequencing token, not a duration. An iteration ends when its exit criteria pass, not when a span elapses. The four gates are the only places the roadmap waits on a human, and each is bounded by R004. Gates A and B are granted; Gate C was withheld at the C-1 close and is re-asked at the close of this iteration.

```plantuml
@startuml
title Portal — the coarse roadmap: milestone sequence, iteration boundaries, and where the roadmap stands

start

:Inception — I-1, I-2, I-3 — closed
Environment, Requirements, Project Management, Analysis & Design,
Implementation, Test, Deployment, Configuration & Change Management;
note right
  Measured at the phase close — 21,539,828 tokens of agent work,
  1.2 h of agent elapsed time, 60 min of stakeholder queue time,
  the two clocks reported apart and never added.
end note

:LCO — Lifecycle Objectives — granted at Gate A;

:Elaboration — E-1 to E-4 — closed, sanctioned at Gate B
the architecture baselined on UC-001, UC-007, UC-009 and proved on the head of main;
note right
  Measured at the phase close — 4 iterations, 95,516,963 tokens of agent work,
  3.2 h of agent elapsed time, 60 min of stakeholder queue time, 34 agent runs,
  13 artifacts. E-4 closed the phase on the composition over one composition root
  merged and sanctioned at Gate B.
end note

:LCA — Lifecycle Architecture — granted;

:Construction — C-1 closed without the milestone, C-2 CURRENT, C-3 and C-4 planned
C-1 — UC-001, UC-007, UC-009 built and tested at the iteration ref, not on the head
C-2 — UC-002 to UC-006, the news family, carrying the C-1 convergence chain
C-3 — UC-008, UC-010, UC-011 and User Documentation
C-4 — the iteration the C-1 close proved necessary;
note right
  Implementation and Test are Critical here. The IOC review at the C-1 close
  returned Not Accepted on six open Major records and Gate C was withheld.
  The blocker goes first: delete the duplicate workflow file on PR 39,
  merge PR 39, tag its baseline, run the declared build at the then-head.
end note

:IOC — Initial Operational Capability;

if (Gate C — does the stakeholder confirm the IOC?) then (yes)
  :Transition — T-1
acceptance tests over the whole declared scope, Release Notes, User Documentation finalization;
  :PR — Product Release;
else (no — withheld)
  :another iteration of the phase the policy names — never a scope cut;
  stop
endif

if (Gate D — does the stakeholder confirm the PR?) then (yes)
  :close the cycle — deployment is Infrastructure's (CON-015);
else (no)
  :another iteration;
endif

stop

legend right
  Twelve iterations across four phases; Inception closed in three, Elaboration in four,
  Construction holds four — C-1 closed without the milestone.
  The remedy for a phase that does not close is another iteration.
  Declared scope is never cut, and adding agent roles is never the remedy.
  Business Modeling is inactive (business-process-led = false);
  Capsule Designer — real-time-system = false.
endlegend
@enduml
```

### Current Iteration Plan

Construction iteration 2, work items in the order the IARI DEVELOPMENT PROCESS runs them in this phase. Every work item is a stage the process runs in Construction, owned by its role. No work item carries a size in hours, days, weeks or person-anything: this system measures tokens and elapsed time, and the only measured figures are the two closed-phase actuals in the Coarse Roadmap. **The plan states no build observation of its own** — the R011 row of the Risk List owns it and is cited by id wherever a work item depends on it.

**The iteration carries the convergence chain and the news family.** Two open Major records hold the milestone: Implementation Model#F1 — `PR #39` open with the duplicate `github/workflows/ci.yml` emptied and not deleted, the Iteration Baseline Review's one remediation unexecuted — and Implementation Model#F2 — six stale Elaboration vehicle pull requests still open on content already on the mainline. Four open Major trace-gap records name seven links awaiting a steward's review. The news family — UC-002, UC-003, UC-004, UC-005, UC-006 — is this iteration's own increment. **The blocker goes first**: nothing merges before the duplicate is deleted.

| # | Work item (process stage) | Owner role | Discipline / intensity | Produces | Exit condition |
|---|---|---|---|---|---|
| 1 | Development Case | Process Engineer | Environment — Low | Development Case, `docs/CONTRIBUTING.md` | The Development Case re-read for Construction iteration 2: classification recorded (`business-process-led = false`, `real-time-system = false`), the six OPTIONAL triggers re-read through the oracle, the version policy re-stated; Environment is Low, so `PRESERVED` is the normal outcome where no finding, CR or suspect trace names it |
| 2 | Use-Case Refinement | System Analyst | Requirements — Medium | Use-Case Model, Supplementary Specification, Vision | **Use-Case Model#F7** and **Test Case#F3** — the System Analyst's Formal Trace Registration of its review of the five changed UC ends: `SEQ-001 → UC-001`, `R014 → UC-001`, `R014 → UC-007`, `TC-057 → UC-009`, `TC-057 → UC-010`; the tree re-read carries all five unmarked. The requirements baseline stands — eleven use cases, none added or dropped |
| 3 | Requirements Update | Requirements Specifier | Requirements — Medium | Supplementary Specification, Use-Case Model | The news family's thresholds stand as baselined (CON-021 the closed category list, CON-003 the featured invariant, NFR-003 the audit); no mechanism restated as a use case |
| 4 | Design Model | Designer | Analysis & Design — High | Design Model | **Design Model#F7** — the Designer's Formal Trace Registration of its review of the changed CLS-007 against TC-057's restated `Tests` edge, the tree re-read carrying `TC-057 → CLS-007` unmarked; the two contract rows the C-1 close left unlanded — the `INT-005` refusal contract and `API-001`'s 401 answer for the SS-01 refusal (EC-68); COMP-005 News Service, COMP-009 Audit Trail and CLS-025's three subject attributes admitted to the inventory the news family builds against |
| 5 | Data Model | Database Designer | Analysis & Design — High | Design Model | TBL-001..TBL-004 held; the news-item featured trigger `trg_news_item_featured_clear` and `ck_audit_subject` carried into the C-2 assertions; the Data Model OPTIONAL trigger did not fire — the schema stays a section of the Design Model |
| 6 | Boundary Classes and Navigation Map | User Interface Designer | Analysis & Design — High | Design Model | Boundary classes for the five news screens against the CON-019 design — the employee news list with the category filter and the featured banner, the HR publish/edit/unpublish forms; no screen for an excluded capability, no news archive screen (CON-004) |
| 7 | Capsules, Protocols and Signals | Capsule Designer | — | No turn: `real-time-system = false` | — |
| 8 | Architecture Refinement | Software Architect | Analysis & Design — High | Software Architecture Document | **Software Architecture Document#F7** — the Software Architect's Formal Trace Registration of its review of the changed COMP-001 against the re-registered `R014` edge, the tree re-read carrying `R014 → COMP-001` unmarked; no design change ordered beyond the findings |
| 9 | Component Implementation | Implementer | Implementation — Critical | Implementation Model (in the SCM) | **R015's avoid stage, first among the work that changes content** — the duplicate `github/workflows/ci.yml` and the `github/` directory **deleted** from `PR #39` (emptied is not deleted), the declared build `.github/workflows/ci.yml` the only pipeline; UC-002, UC-003, UC-004, UC-005, UC-006 implemented in `src/` — COMP-005 News Service and COMP-009 Audit Trail, one class per the Design Model inventory |
| 10 | Code Review (iteration PRs) | Code Reviewer | Implementation — Critical | Review Record | A terminal decision — approve or request changes — in the turn its diff is read, on every pull request read in scope; the `PR #39` re-read after the deletion; **Implementation Model#F2** — the six stale vehicle pull requests (#1, #2, #3, #10, #12, #13) closed without merging by their branch owners, the open-PR surface then reading only the real integration vehicle |
| 11 | Iteration Build | Integrator | Implementation — Critical | Implementation Model (in the SCM) | `PR #39` merged onto `main` and its baseline tagged; a successful run of the declared build `.github/workflows/ci.yml` at the then-head of `main` — the observation the Risk List's R011 row owns, its mechanism returning for any later commit |
| 12 | Iteration Baseline Review | Software Architect | Implementation — Critical | Verdict on the iteration-close pull request | **EC-62** — the gate re-verdicts `PR #39` on the corrected build structure and records its verdict in the Software Architecture Document's Architecture Baseline Gate: accepted, or a departure raised as a Change Request |
| 13 | Construction Iteration Planning | Project Manager | Project Management — High | Iteration Plan, Risk List | This plan; the register re-read — R015 and R016 carried open at the scoring their rows name, R011, R013 and R014 retired on the record that removes each cause, R003 named in magnitude order beside R012, R007, R010, R001 and R004; the forecast base is the two closed-phase actuals in both currencies, apart |
| 14 | Test Cases & Automated Coverage | Test Designer | Test — Critical | Test Case | One case per scenario of UC-002..UC-006 with the assertion that decides its verdict; the featured-at-most-one invariant (CON-003) asserted wherever the change comes from; **Issue #18** — the suite's silent return replaced by an explicit failure |
| 15 | Test Execution | Tester | Test — Critical | Test Case | **R016's avoid stage** — the assertions Issues #17, #19, #28, #35, #40 and #41 name executed on a live PostgreSQL 18 and against the stand-ins; **EC-65** — the three named paths re-read on the then-head of `main`; the news family executed end to end; a Pass or a Fail, never a Blocked verdict standing in for execution |
| 16 | Test Results Analysis | Test Analyst | Test — Critical | Test Case | Coverage over UC-002..UC-006 and the carried UC-001, UC-007, UC-009 analysed on the executed results — a gap is a finding, not a waiver |
| 17 | Test Evaluation Summary | Test Manager | Test — Critical | Test Evaluation Summary | **Test Evaluation Summary#F10** — the Defects and Incidents table restated from a live tracker read; the Test Summary cites the Test Case artifact for every per-case verdict and restates no count; the mission verdict unchanged by this record |
| 18 | Business Model Validation | Business Process Analyst | — | No turn: `business-process-led = false` | — |
| 19 | User Documentation | Technical Writer | Deployment — Medium | User Documentation | The news screens added to the C-1 set, in the English UI and for the two declared actors (NFR-009); no screen the declared exclusions forbid |
| 20 | Configuration Status | Configuration Manager | Configuration & Change Management — High | `docs/BRANCHING_STRATEGY.md` | Configuration status of the C-2 baseline; the baseline identification for the tagged baseline |
| 21 | Change Request Management | Change Control Manager | Configuration & Change Management — High | Change Request | Every CR the iteration carries dispositioned, none deferred and none rejected without a reason; **Issues #5, #6 and #7 closed on the evidence clause their Issues name once their vehicles merge**; the ledger states the live pull-request state only |
| 22 | Iteration close — merge and tag | Integrator | Implementation — Critical | Implementation Model (in the SCM) | The approved iteration-close pull request is merged where one exists, and its baseline tagged |
| 23 | Iteration close — Iteration Assessment | Project Manager | Project Management — High | Iteration Assessment | Objectives met or missed against the Evaluation Criteria, recorded before the milestone review reads it |
| 24 | IOC milestone review | Reviewer → Management Reviewer → Review Coordinator | — | Review Record | Every lens has inspected the artifacts its work order names; every concern answered; the open findings ledger is the review's input |
| 25 | IOC confirmation gate | stakeholder (STK-001) | — | — | Gate C re-asked once, by the Management Reviewer, after a satisfactory review; days of queue time, bounded by R004 |

Work items 2, 4, 5, 6, 8, 9, 10, 11, 12, 14, 15, 16, 17, 19 and 21 are where this iteration's content lands. Items 7 and 18 record the two roles the process does not run on this project rather than an omission; items 1, 3, 13, 20 hold the baseline the review did not fault.

**The two Major records the milestone left open, and where each lands.** Implementation Model#F1 is work items 9, 11 and 12 — the deletion, the merge with its baseline tag and the declared build at the then-head, the re-verdict. Implementation Model#F2 is work item 10 — the six stale vehicle pull requests closed without merging, which is what releases the CCB closures of Issues #5, #6 and #7. The four trace-gap records are work items 2, 4 and 8 — one steward registration per steward, no change to any catalog row.

**Two avoid stages, and both execute here.** R015's avoid stage is the Implementer's deletion of the duplicate pipeline file with the Integrator's merge and the Software Architect's re-verdict behind it — work items 9, 11 and 12. R016's avoid stage is the Tester's Test Execution with the Test Designer's suite correction in front of it — work items 14 and 15. Every other open risk is accepted and carries its mitigation and a contingency in the Risk List; R011, R013 and R014 are retired at their recorded planning.

**No declared scope is cut or deferred, and no agent role is added.** Eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011. The remedy for an iteration that does not close is another iteration of the phase; parallelism buys clock and pays in coordination overhead.

```plantuml
@startgantt
title Portal — Construction C-2 work items in process order and the milestone gate (unanchored, no dates)

[Process Engineer - Development Case] lasts 1 days
[System Analyst - Use-Case Refinement] lasts 1 days
[Requirements Specifier - Requirements Update] lasts 1 days
[Designer - Design Model] lasts 1 days
[Database Designer - Data Model inside the Design Model] lasts 1 days
[UI Designer - Boundary Classes and Navigation Map] lasts 1 days
[Software Architect - Architecture Refinement] lasts 1 days
[Implementer - Component Implementation] lasts 1 days
[Code Reviewer - Code Review iteration PRs] lasts 1 days
[Integrator - Iteration Build] lasts 1 days
[Software Architect - Iteration Baseline Review] lasts 1 days
[Project Manager - Construction Iteration Planning] lasts 1 days
[Test Designer - Test Cases and Automated Coverage] lasts 1 days
[Tester - Test Execution] lasts 1 days
[Test Analyst - Test Results Analysis] lasts 1 days
[Test Manager - Test Evaluation Summary] lasts 1 days
[Technical Writer - User Documentation] lasts 1 days
[Configuration Manager - Configuration Status] lasts 1 days
[Change Control Manager - Change Request Management] lasts 1 days
[Integrator - iteration close merge and baseline tag] lasts 1 days
[Project Manager - Iteration Assessment] lasts 1 days
[Milestone review and Gate C] lasts 1 days

[System Analyst - Use-Case Refinement] starts at [Process Engineer - Development Case]'s end
[Requirements Specifier - Requirements Update] starts at [System Analyst - Use-Case Refinement]'s end
[Designer - Design Model] starts at [Requirements Specifier - Requirements Update]'s end
[Database Designer - Data Model inside the Design Model] starts at [Designer - Design Model]'s end
[UI Designer - Boundary Classes and Navigation Map] starts at [Database Designer - Data Model inside the Design Model]'s end
[Software Architect - Architecture Refinement] starts at [UI Designer - Boundary Classes and Navigation Map]'s end
[Implementer - Component Implementation] starts at [Software Architect - Architecture Refinement]'s end
[Code Reviewer - Code Review iteration PRs] starts at [Implementer - Component Implementation]'s end
[Integrator - Iteration Build] starts at [Code Reviewer - Code Review iteration PRs]'s end
[Software Architect - Iteration Baseline Review] starts at [Integrator - Iteration Build]'s end
[Project Manager - Construction Iteration Planning] starts at [Software Architect - Iteration Baseline Review]'s end
[Test Designer - Test Cases and Automated Coverage] starts at [Project Manager - Construction Iteration Planning]'s end
[Tester - Test Execution] starts at [Test Designer - Test Cases and Automated Coverage]'s end
[Test Analyst - Test Results Analysis] starts at [Tester - Test Execution]'s end
[Test Manager - Test Evaluation Summary] starts at [Test Analyst - Test Results Analysis]'s end
[Technical Writer - User Documentation] starts at [Test Manager - Test Evaluation Summary]'s end
[Configuration Manager - Configuration Status] starts at [Technical Writer - User Documentation]'s end
[Change Control Manager - Change Request Management] starts at [Configuration Manager - Configuration Status]'s end
[Integrator - iteration close merge and baseline tag] starts at [Change Control Manager - Change Request Management]'s end
[Project Manager - Iteration Assessment] starts at [Integrator - iteration close merge and baseline tag]'s end
[Milestone review and Gate C] starts at [Project Manager - Iteration Assessment]'s end
@endgantt
```

```plantuml
@startuml
title Portal — Construction iteration C-2 critical chain: sequential agent stretches from iteration start to the IOC gate

start

:Process Engineer — Development Case
Environment — Low
the Development Case re-read for Construction iteration 2, the six OPTIONAL
triggers re-read through the oracle, the environment at Low intensity;

:Requirements — Use-Case Refinement · Requirements Update
System Analyst, Requirements Specifier — Medium
the requirements baseline stands — UC-001 to UC-011 trace 1:1 to FR-001 to FR-011
the System Analyst registers its steward review of the five changed UC ends —
SEQ-001 to UC-001, R014 to UC-001 and UC-007, TC-057 to UC-009 and UC-010;

:Analysis and Design — Design Model, physical schema, boundary classes, architecture refinement
Designer, Database Designer, User Interface Designer, Software Architect — High
the Designer lands INT-005 refusal contract and API-001 401 answer, and registers
its review of the changed CLS-007 against the TC-057 edge
the Software Architect registers its review of the changed COMP-001 against R014;

:Implementation — the blocker first, then the news family
Implementer — Critical
DELETE github/workflows/ci.yml and the github/ directory from PR 39 — R015 avoid stage
UC-002, UC-003, UC-004, UC-005, UC-006 implemented in src/ — COMP-005 News Service,
COMP-009 Audit Trail — no class the Design Model does not name;

:Implementation — Code Review
Code Reviewer — Critical
a terminal decision on every pull request read in scope in the turn its diff is read;

:Implementation — Iteration Build and Iteration Baseline Review
Integrator, Software Architect — Critical
PR 39 merged onto main with its baseline tagged and the declared build run at the
then-head — the observation the Risk List R011 row owns
the six stale vehicle PRs closed without merging
the gate re-verdicts PR 39 on build structure and records its verdict in the
Software Architecture Document;

:Project Management — Construction Iteration Planning
Iteration Plan, Risk List — High
the register re-read — R015 and R016 confront this iteration, none retired on a guess;

:Test — the executed results on the head of main
Test Designer, Tester, Test Analyst, Test Manager — Critical
Test Designer replaces the suite silent return with an explicit failure (Issue 18)
Tester executes the assertions Issues 17, 19, 28, 35, 40 and 41 name — R016 avoid stage
the news family per-case verdicts, a Pass or a Fail, never Blocked
the Test Summary cites the Test Case artifact for every verdict;

:Deployment — User Documentation
Technical Writer — Medium
the news screens in the English UI for the two declared actors (NFR-009);

:Configuration and Change Management
Configuration Manager — Configuration Status
Change Control Manager — Change Request Management, every CR dispositioned,
Issues 5, 6 and 7 closed on the evidence clause their Issues name;

if (an approved iteration-close pull request exists?) then (yes)
  :Integrator — merge the approved iteration-close PR and tag the baseline;
else (no)
  :no iteration-close pull request this iteration;
endif

:Project Manager — Iteration Assessment
records the objectives met or missed against the exit criteria;

:IOC milestone review
Reviewer to Management Reviewer to Review Coordinator;

:Stakeholder IOC confirmation gate — Gate C
human queue time — days of waiting, no estimate, bounded by R004;

stop

legend right
  Forecast base: the measured actuals the system records, in the two currencies,
  apart and never summed — Inception, 3 iterations, 21,539,828 tokens of agent work,
  1.2 h of agent elapsed time, 60 min of stakeholder queue time; Elaboration,
  4 iterations, 95,516,963 tokens of agent work, 3.2 h of agent elapsed time,
  60 min of stakeholder queue time, 34 agent runs, 13 artifacts.
  No per-iteration figure is quoted and none is derived from these actuals.
  No token cap exists (CON-016) and none is set.
  The human gate is risk R004 — ceiling 14 days of queue time, after which the
  process suspends and nothing is auto-filled.
  Business Modeling is inactive (business-process-led = false);
  Capsule Designer takes no turn (real-time-system = false).
endlegend
@enduml
```

### Next Iteration Plan

Construction iteration 3 — the HR clocking operations, the category write and User Documentation. Built now as a stage sequence only: its fine plan, exit criteria and critical chain are written when C-2 closes and it becomes the current plan, from the measured actuals the system records. No work item carries a size.

| # | Work item (process stage) | Owner role | Discipline / intensity | Produces |
|---|---|---|---|---|
| 1 | Development Case | Process Engineer | Environment — Low | Development Case, `docs/CONTRIBUTING.md` |
| 2 | Use-Case Refinement | System Analyst | Requirements — Medium | Use-Case Model, Supplementary Specification, Vision |
| 3 | Requirements Update | Requirements Specifier | Requirements — Medium | Supplementary Specification, Use-Case Model |
| 4 | Design Model | Designer | Analysis & Design — High | Design Model |
| 5 | Data Model | Database Designer | Analysis & Design — High | Design Model (data model inline — the OPTIONAL trigger did not fire) |
| 6 | Boundary Classes and Navigation Map | User Interface Designer | Analysis & Design — High | Design Model |
| 7 | Capsules, Protocols and Signals | Capsule Designer | — | No turn: `real-time-system = false` |
| 8 | Architecture Refinement | Software Architect | Analysis & Design — High | Software Architecture Document |
| 9 | Component Implementation | Implementer | Implementation — Critical | Implementation Model (in the SCM) — UC-008, UC-010, UC-011 implemented; the audited correction and insertion path (CON-002) |
| 10 | Code Review (iteration PRs) | Code Reviewer | Implementation — Critical | Review Record |
| 11 | Iteration Build | Integrator | Implementation — Critical | Implementation Model (in the SCM) |
| 12 | Iteration Baseline Review | Software Architect | Implementation — Critical | Verdict on the iteration-close pull request |
| 13 | Construction Iteration Planning | Project Manager | Project Management — High | Iteration Plan, Risk List |
| 14 | Test Cases & Automated Coverage | Test Designer | Test — Critical | Test Case — one case per scenario of the three use cases; the audit subject per `ck_audit_subject` and the correction's previous-value and reason (NFR-003) |
| 15 | Test Execution | Tester | Test — Critical | Test Case — executed results on the head against the CON-017 stand-ins |
| 16 | Test Results Analysis | Test Analyst | Test — Critical | Test Case |
| 17 | Test Evaluation Summary | Test Manager | Test — Critical | Test Evaluation Summary |
| 18 | Business Model Validation | Business Process Analyst | — | No turn: `business-process-led = false` |
| 19 | User Documentation | Technical Writer | Deployment — Medium | User Documentation — the HR clocking screens and the category assignment |
| 20 | Configuration Status | Configuration Manager | Configuration & Change Management — High | `docs/BRANCHING_STRATEGY.md` |
| 21 | Change Request Management | Change Control Manager | Configuration & Change Management — High | Change Request ledger |

**What C-3 is not yet.** It is not fine-grained: its use cases are selected (UC-008, UC-010, UC-011 — Use Cases and Scenarios Addressed), the stages the Construction discipline order runs are named, and nothing is sized. One thing is fixed: no declared scope is cut or deferred, and no agent role is added. Its entry condition is the close of C-2; until then it is the plan behind that close, not a commitment to advance.

```plantuml
@startuml
title Portal — Construction C-3 stage sequence, owned by the roles the process runs there

start

:Process Engineer — Development Case
Environment — Low;

:System Analyst — Use-Case Refinement
:Requirements Specifier — Requirements Update
Requirements — Medium;

:Designer — Design Model
:Database Designer — Data Model inside the Design Model
:User Interface Designer — Boundary Classes and Navigation Map
:Software Architect — Architecture Refinement
Analysis & Design — High;

:Implementer — Component Implementation
:Code Reviewer — Code Review (iteration PRs)
:Integrator — Iteration Build
:Software Architect — Iteration Baseline Review
Implementation — Critical
UC-008, UC-010, UC-011 implemented, integrated and tested end to end;

:Project Manager — Construction Iteration Planning
Iteration Plan, Risk List;

:Test Designer — Test Cases and Automated Coverage
:Tester — Test Execution
:Test Analyst — Test Results Analysis
:Test Manager — Test Evaluation Summary
Test — Critical;

:Technical Writer — User Documentation
Deployment — Medium;

:Configuration Manager — Configuration Status
:Change Control Manager — Change Request Management
Configuration & Change Management — High;

:Iteration close — merge, tag, Iteration Assessment;

stop

legend right
  C-3 builds the HR clocking operations and the category write: HR views every
  employee's clockings, corrects or inserts one with its audit trail (CON-002),
  assigns or clears a worker's category from the directory screen (CON-005, FR-008);
  the IOC milestone review follows it.
  No work item is sized: the forecast base is the measured actuals the system
  records — Inception 21,539,828 tokens, Elaboration 95,516,963 tokens over its
  four closed iterations. No token cap exists (CON-016).
endlegend
@enduml
```

## Resources
The agent role profile of the project: which role works in the iterations of which phase, and which role does not work at all. The IARI DEVELOPMENT PROCESS is the plan the engine runs, tailored by this project's Development Case. The profile below is the same roster that carried Inception and Elaboration; Construction activates no role beyond them and adds none in parallel.

| Role | Inception | Elaboration | Construction (C-1 to C-4) | Transition |
|---|---|---|---|---|
| Process Engineer | at work — Environment, High | at work — Environment, Medium | at work — Environment, Low | at work — Environment, Low |
| System Analyst | at work — Requirements, Critical | at work — Requirements, High | at work — Requirements, Medium | at work — Requirements, Low |
| Requirements Specifier | — | at work — Requirements, High | at work — Requirements, Medium | — |
| Software Architect | at work — Analysis & Design, Medium | at work — Analysis & Design, Critical; Implementation, Medium | at work — Analysis & Design, High; Implementation, Critical | at work — Analysis & Design, Low |
| Designer | — | at work — Analysis & Design, Critical | at work — Analysis & Design, High | at work — Analysis & Design, Low |
| Database Designer | — | at work — Analysis & Design, Critical | at work — Analysis & Design, High | at work — Analysis & Design, Low |
| User Interface Designer | — | at work — Requirements, High; Analysis & Design, Critical | at work — Analysis & Design, High | — |
| Capsule Designer | no turn — `real-time-system = false` | no turn | no turn | no turn |
| Business Process Analyst | no turn — `business-process-led = false` | no turn | no turn | no turn |
| SoftwareArchaeologist | no turn — Discovery inactive | no turn | no turn | no turn |
| Implementer | — | at work — Implementation, Medium | at work — Implementation, Critical | at work — Implementation, Medium |
| Integrator | at work — Implementation, Medium | at work — Implementation, Medium | at work — Implementation, Critical | at work — Implementation, Medium |
| Code Reviewer | — | at work — Implementation, Medium | at work — Implementation, Critical | at work — Implementation, Medium |
| Test Manager | at work — Test, Low | at work — Test, Medium | at work — Test, Critical | at work — Test, High |
| Test Designer | — | at work — Test, Medium | at work — Test, Critical | at work — Test, High |
| Tester | — | at work — Test, Medium | at work — Test, Critical | at work — Test, High |
| Test Analyst | — | at work — Test, Medium | at work — Test, Critical | at work — Test, High |
| Deployment Manager | at work — Deployment, Low | at work — Deployment, Low | no stage in this phase's discipline order | at work — Deployment, Critical |
| Technical Writer | — | — | at work — Deployment, Medium | at work — Deployment, Critical |
| Configuration Manager | at work — Cfg & Change Mgmt, Medium | at work — Cfg & Change Mgmt, Medium | at work — Cfg & Change Mgmt, High | at work — Cfg & Change Mgmt, Medium |
| Change Control Manager | at work — Cfg & Change Mgmt, Medium | at work — Cfg & Change Mgmt, Medium | at work — Cfg & Change Mgmt, High | at work — Cfg & Change Mgmt, Medium |
| Project Manager | at work — Project Management, High | at work — Project Management, Medium | at work — Project Management, High | at work — Project Management, Medium |
| Reviewer, Business Reviewer, Management Reviewer, Review Coordinator | milestone review — LCO | milestone review — LCA | milestone review — IOC | milestone review — PR |

**No role is added to shorten an iteration.** The roster of C-2 is the roster of Elaboration unchanged — the Technical Writer has taken its first turn in this phase at C-1 work item 19, and every other role at work here is the one that carried the earlier iterations. The remedy the policy names for an iteration that does not close is another iteration.

**Human gates — the only human-facing stretches.** Gate C (IOC confirmation) is the one gate Construction asks; it was asked at the Construction C-1 close and withheld, and is re-asked once at this iteration's close, by the Management Reviewer, after a satisfactory milestone review. It is quoted in days of queue time — never as agent work, never added to it, and never forecast. It is bounded by R004 at a ceiling of 14 days, after which the process suspends and nothing is auto-filled. The measured stakeholder queue time of the closed phases is 60 min in Inception and 60 min in Elaboration (Measured Actuals).

**Where the register's avoid stages sit in this iteration.** Two risks are avoided by a stage, and both stages execute here. **R015** — the duplicate pipeline file at a path the SCM provider does not read, emptied on `PR #39` and not deleted — its avoid stage is the Implementer's Component Implementation stage deleting the file and its directory, behind which the Integrator's Iteration Build merges the pull request and runs the declared build at the then-head, and the Software Architect re-verdicts the pull request on build structure (work items 9, 11, 12). **R016** — the executed evidence reports green while the assertions never ran — its avoid stage is the Tester's Test Execution stage executing the assertions the seven issues name, with the Test Designer's Test Cases stage replacing the suite's silent return with an explicit failure (work items 14, 15). Every other open risk is accepted and carries a mitigation and a contingency in the Risk List; R011, R013 and R014 are retired.

```plantuml
@startuml
title Portal — agent role profile across the phase roadmap, Construction iteration 2

start

:Inception — I-1, I-2, I-3 — the measured actual is recorded;
note right
  at work: Process Engineer, System Analyst, Project Manager,
  Software Architect, Integrator, Test Manager, Deployment Manager,
  Configuration Manager, Change Control Manager
  plus the milestone lenses
end note

:Elaboration — E-1 to E-4 — the measured actual is recorded;
note right
  at work: joined by Requirements Specifier, User Interface Designer,
  Designer, Database Designer, Implementer, Code Reviewer,
  Test Designer, Tester, Test Analyst
end note

:Construction — C-1 closed without the milestone, C-2 current, C-3 and C-4 planned;
note right
  Implementation and Test are Critical here.
  Technical Writer took its first turn in this phase at C-1.
  no role is added, merged or reassigned
  Business Modeling is inactive (business-process-led = false)
  Capsule Designer — real-time-system = false
end note

:Transition — T-1 planned;
note right
  Deployment Manager — Production Deployment
  Technical Writer — User Documentation Finalization
  Test Designer, Tester, Test Analyst, Test Manager — acceptance tests
end note

:milestone review, each phase — Reviewer, Management Reviewer,
Review Coordinator, and the Business Reviewer at the LCO
the Management Reviewer asks the stakeholder once, after a satisfactory review;

stop

legend right
  The roster is the baseline's 26 roles; this project adds none and merges none.
  Human gates are days of queue time, reported apart from agent work and never summed.
  No token cap exists (CON-016).
endlegend
@enduml
```
## Use Cases and Scenarios Addressed
The scope of an iteration is a selected set of use cases, by identifier. Construction C-2 selects the five news use cases — UC-002, UC-003, UC-004, UC-005, UC-006 — and carries the three C-1 use cases forward to the head of `main`: UC-001, UC-007 and UC-009 are built and tested at the iteration ref and reach the head only through the merge chain this iteration holds. It drops none: eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011.

| UC | Traces to | Volatility | Construction C-2 | Scenarios the iteration carries |
|---|---|---|---|---|
| UC-002 | FR-002 | Low | Implemented, integrated, tested end to end — this iteration's increment | Main flow; A1..A4. The news list sorted by date, the category filter over the four closed values (CON-021), the featured banner where HR has set the flag; one-way reading for employees — no comments, no reactions; no news archive screen (CON-004) |
| UC-003 | FR-003 | Low | Implemented, integrated, tested end to end | Main flow; A1..A4. HR publishes title, body, date and category; the publication audited with author and timestamp (NFR-003) on CLS-025 AuditRecord with its subject per `ck_audit_subject` |
| UC-004 | FR-004 | Low | Implemented, integrated, tested end to end | Main flow; A1..A4. HR edits a published item — a typo never forces a republish — and the edit is audited exactly like the publication |
| UC-005 | FR-005 | Low | Implemented, integrated, tested end to end | Main flow; A1..A3. Unpublishing hides and never deletes (CON-004); an unpublished featured item is un-featured and no other item is promoted (CON-003) |
| UC-006 | FR-006 | Medium | Implemented, integrated, tested end to end | Main flow; A1..A4. HR sets or clears the featured flag manually; featuring one un-features the previous (`trg_news_item_featured_clear`); HR may leave none and the banner does not appear; no rule features an item by itself (CON-003) |
| UC-001 | FR-001 | High | Carried — implemented and tested at the iteration ref; reaches the head through the merge chain | Main flow; A1 completed pair today; A2 network down at press time (AC-005 — the localStorage hold, the client timestamp and the idempotency key); A3 clock-out never made (CON-001, CON-002); A4 double submit |
| UC-007 | FR-007 | High | Carried — implemented and tested at the iteration ref; reaches the head through the merge chain | Main flow; A1 empty AD job title or extension (R001); A2 LDAP unreachable and the no-connection state; A3 no category / category filter |
| UC-009 | FR-009 | High | Carried — implemented and tested at the iteration ref; reaches the head through the merge chain | Main flow; A1 clock-in without clock-out (empty ClockOut and HoursWorked, the row still exported); A2 day with no clocking (no row); A3 no worker category (empty); A4 corrected or inserted clocking (Corrected = Y); A7 directory unreachable; A8 the malformed month reference refused inline (TC-056, TC-057) |
| UC-008 | FR-008 | Low | Not this iteration — C-3 | Main flow, alternatives A1..A4; the audited category write |
| UC-010 | FR-010 | Medium | Not this iteration — C-3 | Main flow, alternatives A1..A4 |
| UC-011 | FR-011 | Medium | Not this iteration — C-3 | Main flow, alternatives A1..A6; the audited correction path |

**Use-case allocation across the roadmap.** Each iteration selects its use cases by identifier. No use case is dropped: declared scope is a ceiling and is never cut to fit a plan.

| Iteration | Use cases selected | What the iteration adds to them |
|---|---|---|
| Inception I-1 to I-3 (closed) | UC-001..UC-011 baselined; UC-001, UC-007, UC-009 specified | The boundary, the actors, the mechanisms each UC includes, the risks scored against them |
| Elaboration E-1 to E-4 (closed) | UC-001, UC-007, UC-009 | The architecture baselined and proved on the head of `main`; the other eight detailed against the baseline |
| Construction C-1 (closed — IOC not passed) | UC-001, UC-007, UC-009 | Implemented, integrated and tested at the iteration ref; the iteration-close pull request `PR #39` open on one build-structure remediation, so the increment is not on the head of `main` |
| Construction C-2 (CURRENT) | UC-002, UC-003, UC-004, UC-005, UC-006 (increment); UC-001, UC-007, UC-009 carried | News implemented, integrated and tested; the featured-at-most-one invariant (CON-003) verified at the store; the audit row per publish, edit and unpublish (NFR-003); the C-1 increment landed on the head by the merge chain |
| Construction C-3 | UC-008, UC-010, UC-011 | Category assignment and HR clocking operations implemented; User Documentation written; the IOC milestone review |
| Construction C-4 | Carried scope, re-selected at the C-3 close | The iteration the Construction C-1 close proved necessary — scope not yet executable on the head of `main` |
| Transition T-1 | UC-001..UC-011 | Acceptance tests over the whole declared scope; Release Notes |
## Evaluation Criteria
Two layers kept apart: **(a)** every acceptance criterion the stakeholder declared, cited by identifier — each addressed this iteration or deferred to a named iteration, none absent; and **(b)** this iteration's own exit criteria.

### (a) Declared acceptance criteria — AC-001..AC-005

| AC | The condition a reviewer verifies | Addressed in Construction C-2? | Bound to |
|---|---|---|---|
| AC-001 | An employee can clock in and out without help from HR or the development team | Yes — its use case (UC-001) reaches the head of `main` this iteration and is executed there; the condition itself is measured on the corporate network | Verified in Transition T-1 (R010 — a human measurement, not CI evidence) |
| AC-002 | An HR Administrator can publish a news item without technical assistance | Yes — the news family is this iteration's increment: UC-003 implemented and tested end to end on the head | Executed in Construction C-2; verified in Transition T-1 |
| AC-003 | Any employee finds a colleague's phone or email in under 10 seconds | Yes — its use case (UC-007) reaches the head of `main` and is executed there; the timed task is measured on the corporate network | Verified in Transition T-1 (R010) |
| AC-004 | 80 % of employees complete at least one clocking with no prior training | No — a condition on 200 employees using the live portal on the corporate network | Transition T-1 (R010) |
| AC-005 | A clocking made while the corporate network is down for up to 5 minutes is not lost | Yes — its mechanism is re-read on the head of `main` this iteration once the increment lands there: the retry, the client timestamp and the idempotency key exercised against the CON-017 stand-ins (EC-65) | Executed in Construction C-2 (work items 14, 15); verified in Transition T-1 |

AC-002 becomes verifiable in this iteration because the news family is its increment. AC-001 and AC-003 have their use cases delivered here on the head of `main`; the acceptance condition each names is a human measurement on the corporate network and closes in Transition T-1 with its human round named (R010). AC-005 is the one whose mechanism is executed against the stand-ins, and that execution is EC-65.

### (b) Iteration exit criteria

**Carried from Construction C-1 with their wording intact** — no criterion was reworded, waived or deferred out of the iteration (Iteration Assessment, Construction iteration 1 — Results Relative to Evaluation Criteria).

| # | Exit criterion | Met by | Objective |
|---|---|---|---|
| EC-62 | The one remediation the Iteration Baseline Review named on `PR #39` is executed — the duplicate workflow file and its directory deleted, the declared build `.github/workflows/ci.yml` the only pipeline — and the Iteration Baseline Review re-verdicts the pull request accepted on build structure (R015's avoid stage) | Implementation Model (in the SCM); Software Architecture Document — Architecture Baseline Gate | O1 |
| EC-63 | `PR #39` is merged onto `main` and its baseline tagged, and a successful run of the declared build `.github/workflows/ci.yml` is established at the then-head of `main` — the observation the Risk List's R011 row owns | Implementation Model (in the SCM); Risk List R011 row | O1 |
| EC-64 | UC-001, UC-007 and UC-009 are implemented, integrated and tested end to end on the head of `main` — the clocking press with its current-month history, the directory search with the category filter, the HR monthly CSV export to the eight-column contract — every class named in the Design Model inventory | Implementation Model (in the SCM); Design Model | O2 |
| EC-65 | Architecture Test Execution produces executed results on the head against the CON-017 stand-ins for the three named paths — the AC-005 retry and duplicate-rejection path, the empty AD attribute over the wire, the CSV export contract — each an Executed verdict, a Pass or a Fail, never a Blocked verdict standing in for execution; the per-case verdicts are the Test Case artifact's | Test Case; Test Evaluation Summary | O3 |
| EC-68 | Every other finding the ledger carries open on the baseline is corrected in its artifact, and the two open architecture items are landed by the Designer: the `INT-005` refusal contract and `API-001`'s 401 answer for the SS-01 refusal | Design Model; Software Architecture Document; Test Evaluation Summary | O7 |

**This iteration's own.**

| # | Exit criterion | Met by | Objective |
|---|---|---|---|
| EC-73 | The seven trace links awaiting a steward's review are cleared by their stewards' Formal Trace Registration — the System Analyst's over `SEQ-001 → UC-001`, `R014 → UC-001`, `R014 → UC-007`, `TC-057 → UC-009` and `TC-057 → UC-010`; the Designer's over `TC-057 → CLS-007`; the Software Architect's over `R014 → COMP-001` — so the trace tree carries them with no SUSPECT marker; Use-Case Model#F7, Design Model#F7, Software Architecture Document#F7 and Test Case#F3 closed together | Use-Case Model; Design Model; Software Architecture Document; Test Case | O5 |
| EC-74 | The six stale Elaboration vehicle pull requests (#1, #2, #3, #10, #12, #13) are closed without merging by their branch owners, so the open-PR surface reads only the real integration vehicle; Issues #5, #6 and #7 then close on the evidence clause their Issues name | Implementation Model (in the SCM); Change Request ledger | O6 |
| EC-75 | UC-002, UC-003, UC-004, UC-005 and UC-006 are implemented, integrated and tested end to end on the head of `main` — the employee news list with the category filter over the four closed values (CON-021) and the featured banner; HR publish, edit, unpublish and feature, each audited with author and timestamp (NFR-003); the featured-at-most-one invariant (CON-003) asserted at the store so it holds wherever the change comes from; the audit subject per `ck_audit_subject` | Implementation Model (in the SCM); Test Case; Design Model | O4 |
| EC-76 | R016's avoid stage is executed — the assertions Issues #17, #19, #28, #35, #40 and #41 name run on a live PostgreSQL 18 and against the CON-017 stand-ins, and Issue #18's silent return is replaced by an explicit failure so a run without the store cannot report green; every assertion the catalog carries reaches a verdict — a Pass or a Fail, never a designed boundary with no assertion | Test Case; Test Evaluation Summary | O3 |
| EC-77 | Every change request the iteration raises or carries is dispositioned by the Change Control Manager: closed on the verification row each names, or left open with the reason recorded; none deferred and none rejected without a reason; the ledger states the live pull-request state only | Change Request ledger; Implementation Model (in the SCM) | O1 |
| EC-78 | The risk register is re-read against what C-2 proved: R015 and R016 re-read on the record the iteration produced — retired only on the artifact, test result or observation that removes each cause, otherwise open at the scoring their rows name; no row restates a verdict, a pass, a fail or a count its owner artifact holds | Risk List — Risk Classification, Risk Register, Risk Mitigation and Contingency | O8 |
| EC-79 | No work item carries a size in a unit this system does not measure; the forecast base is the measured actuals of the closed phases — Inception and Elaboration — in both currencies, apart, with no per-iteration figure quoted and none derived by arithmetic; no token cap is set (CON-016); no declared scope is cut or deferred and no agent role is added | this plan — Plan and Milestones, Resources; Risk List | O8 |
| EC-80 | The Iteration Assessment records the objectives met or missed against these exit criteria before the milestone review reads it | Iteration Assessment | O8 |
| EC-81 | The IOC milestone review has inspected every artifact its work order names, and the stakeholder is asked at Gate C once, by the Management Reviewer, after a satisfactory review | Review Record | O8 |

**IOC milestone readiness — assessed at this planning stage: NOT YET READY, and what stands between this phase and the milestone is one file, one merge, and the news family.** The IOC exit question is whether the system is usable end to end by the declared actors in the test environment. At the C-1 close the IOC review returned Not Accepted: the increment built there is on the iteration branch and not on the head, and two of the eleven use cases' families were still unbuilt. This iteration closes the merge chain and builds the news family; the HR clocking operations and the category write remain C-3's.

**What this iteration does not repeat.** The design baseline is not re-opened beyond the findings the ledger carries and the two contract rows EC-68 names; the audit chain is not re-designed; the version policy is re-read and unchanged; the news architecture (COMP-005, COMP-009, TBL-002, TBL-004) stands as baselined and is not re-designed here.

**The milestone is the milestone review's and the stakeholder's to declare, not this plan's.** Neither this iteration nor this plan marks it achieved; the IOC milestone review and Gate C decide afterwards.

