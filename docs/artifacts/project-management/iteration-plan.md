## Document Control
- Phase: Elaboration
- Status: Draft — Elaboration iteration 4 current plan; Construction schedule baselined in the Coarse Roadmap
- Milestone Target: Lifecycle Architecture (LCA)
## Iteration Objectives
**Elaboration, iteration 4 — the convergence iteration the E-3 close ordered.** The LCA milestone review at the E-3 close returned **Not Accepted** on EC-30, EC-36, EC-40, EC-41 and EC-42, with EC-31 partly met. The composition over one composition root exists on the candidate ref `feature/E3-R014-composition-root` (PR #24, CI run 50650173709 green on its head) and the merge did not happen: the Code Reviewer's review is CHANGES REQUESTED on Implementation Model#F7, and Issue #26 — approved `priority:critical`, executor Implementer — records that `iteration/E3` carries no commit. E-4 exists to close that gap by execution: it opens no scope and cuts none, and it is a fourth iteration the roadmap did not plan.

The measured base behind this plan is **two closed phases**, in the two currencies, never summed. Inception — 3 iterations, 21,539,828 tokens of agent work, 1.2 h of agent elapsed time, 60 min of stakeholder queue time, 20 agent runs, 10 artifacts. Elaboration — 3 iterations, 62,357,309 tokens of agent work, 2.7 h of agent elapsed time, 0 s of stakeholder queue time, 33 agent runs, 13 artifacts (Measured Actuals). No per-iteration figure is quoted, and none is derived from these two rows.

| # | Objective | Evidence that closes it |
|---|---|---|
| O1 | The composition merges onto `iteration/E3` and the merge reaches the head — R014's avoid stage | EC-41: Implementation Model#F7 corrected on PR #24 (the clocking POST moved to a `ClockingModule` extension called as one line beside the other module calls, the `using` directives dropped), the Code Reviewer's re-review to acceptance, PR #24 merged into `iteration/E3`, the post-merge CI run verified, and the iteration-close pull request opened and merged with its baseline tagged; the merged head compiles and behaves as each branch did alone |
| O2 | The executable architecture is on the head of `main` and the Architecture Build establishes a successful run there — R011's avoid stage | EC-30: `src/` carries the mechanisms and the Integrator's Architecture Build establishes a successful run of `.github/workflows/ci.yml` at the then-head of `main`, its observation read from the Risk List's R011 row |
| O3 | The three architecturally significant paths carry their first executed results **on the head** against the CON-017 stand-ins | EC-31 and EC-42: the AC-005 retry (Issue #5), the empty AD attribute over the wire (Issue #7), the CSV export contract (Issue #6) — each with an Executed verdict on the head, its per-case verdict in the Test Case artifact and its evidence state in the Test Evaluation Summary's Test Summary section; Issue #28's twelve unasserted boundaries asserted and Issue #27's failing case corrected |
| O4 | The change requests held by the merge are closed on the evidence their Verification rows name | EC-40: Issues #5, #6, #7 and #8 closed on their verification rows, #17, #18, #19 and #20 closed with the assertions firing, #26, #27 and #28 closed on theirs |
| O5 | The Architecture Baseline Gate records its verdict on the architecture build of the merged head | EC-36: the Software Architect's verdict recorded in the Software Architecture Document — acceptance of the merged architecture build, or a departure raised as a Change Request |
| O6 | Every finding the E-3 milestone review left open on the baseline is corrected | The Reviewer lens's four contained findings — Software Architecture Document#F6, Design Model#F3, Design Model#F4, Design Model#F5 — and the Code Reviewer's Implementation Model#F6, #F8, #F9 and the Test Manager's Test Evaluation Summary#F9 corrected in their artifacts before the milestone review reads them |
| O7 | The risk register is re-read against what the iteration proved, and the milestone is put to the stakeholder | EC-45: R014, R011, R001, R006, R008, R010 and R012 re-read at their rows; no risk retired without the artifact, test result or observation that removes its cause. EC-47: the LCA milestone review; Gate B asked once by the Management Reviewer after a satisfactory review |

**Out of these objectives this iteration.** No product behaviour beyond the architectural mechanisms: the eleven use cases are implemented, integrated and tested in Construction. No use case is verified end to end by test here — the architecture is proved, not the product. No acceptance criterion is verified by test here; each stays bound to the iteration its exit criteria name.

**What this iteration does not do.** It does not re-open the declared scope, confirmed at Gate A. It does not cut or defer any declared use case; the eleven stand. It does not add an agent role to shorten the iteration. It does not set a token budget (CON-016). It does not re-open the design baseline: no design change is ordered beyond the four contained findings the E-3 review recorded.

**What the milestone review ordered, and what this iteration does with it.** The LCA milestone review at the E-3 close returned Not Accepted and named the remedy: convergence in one more iteration of the phase carrying EC-30, EC-31, EC-36, EC-40, EC-41 and EC-42 with their wording intact — never a scope cut (CON-016). Every finding the review left open belongs to its owner's next turn and sits inside the work items below: the Code Reviewer's Implementation Model#F7 (Major, the merge blocker) with #F6, #F8 and #F9 riding the same head, the Reviewer's Software Architecture Document#F6 and Design Model#F3, #F4, #F5, and the Test Manager's Test Evaluation Summary#F9.

**Why a fourth Elaboration iteration and not another remedy.** The three variables are scope, schedule and agent parallelism. Declared scope is a ceiling and is never cut to fit a plan; adding agent roles increases coordination overhead and is exactly the contention the composition-root blocker records. The lever the policy names is iteration count: another iteration of the phase protects the declared scope at the cost of schedule. The review's verdict is carried verbatim: convergence in one more iteration of the phase, carrying EC-30, EC-31, EC-36, EC-40, EC-41 and EC-42 with their wording intact — never a scope cut (CON-016).
## Plan and Milestones
### Coarse Roadmap

Eleven iterations across four phases, seven milestone markers, four stakeholder confirmation gates. Inception closed in three iterations; Elaboration has run E-1, E-2 and E-3 and now enters **E-4 — a fourth iteration this roadmap did not plan**, ordered by the LCA milestone review's Not Accepted verdict at the E-3 close. Construction holds three iterations and Transition one. The rubber profile's starting point for iteration count is Inception 5 % / Elaboration 20 % / Construction 65 % / Transition 10 %; this roadmap bends it toward Elaboration and keeps Construction at three iterations; it states why. Eleven iterations sits above the upper edge of the 6 ± 3 rule, and each added Elaboration iteration is a cost the profile warns of — carried as R007.

| Phase | Iterations | State | Milestone | Milestone exit question |
|---|---|---|---|---|
| Inception | I-1, I-2, I-3 | Closed — measured actual recorded | LCO | Do the stakeholders agree on the scope, is the project viable, are the initial risks identified and answered? — asked and granted at Gate A |
| Elaboration | E-1, E-2, E-3, E-4 | In progress — E-4 is the current iteration | LCA | Is the architecture baselined and proven against the three architecturally significant use cases, and is the plan for Construction credible? |
| Construction | C-1, C-2, C-3 | Planned — schedule baselined in this section | IOC | Is the system usable end to end by the declared actors in the test environment? |
| Transition | T-1 | Planned | PR | Are the acceptance criteria met and is the product ready for Infrastructure to deploy? |

**Why the profile bends.**

- **Inception took three iterations.** I-1 produced the declared baseline; the stakeholder withheld the sanction at Gate A with two Major findings open on the Software Architecture Document. I-2 corrected those; the LCO re-review withheld the sanction again with one Major finding open on the Use-Case Model and six Minors recorded. I-3 corrected every finding the review left open, and the LCO was granted at the third ask.
- **Elaboration holds four iterations, two planned and two ordered.** E-1 designed the baseline; E-2 closed the design gap (R013's avoid stage, EC-33), recorded the Architecture Baseline Gate's verdict on the E-2 close vehicle `PR #16` (EC-36) and closed the five Code Reviewer Majors (EC-39); E-3 produced the composition over one composition root on the candidate ref PR #24, corrected the audit-class trace registration (EC-48) and ran an Architecture Test Execution against that candidate ref — and did not merge it, because Implementation Model#F7 held PR #24 CHANGES REQUESTED (Issue #26). E-4 is the convergence iteration the E-3 review's Not Accepted verdict ordered: EC-30, EC-31, EC-36, EC-40, EC-41 and EC-42 with their wording intact.
- **Construction holds three iterations** rather than the profile's default share because the declared scope is eleven use cases over a fixed visual layer and a pinned stack: less behaviour to build, more integration to verify.
- **Transition holds one iteration** with no user-training cycle — the portal is declared to need none (AC-004, NFR-009) and its deployment is Infrastructure's (CON-015).

**Why a fourth Elaboration iteration and not another remedy.** The three variables are scope, schedule and agent parallelism. Declared scope is a ceiling and is never cut to fit a plan; adding agent roles increases coordination overhead and is the very contention the composition-root blocker records. The lever the policy names is iteration count: another iteration of the phase protects the declared scope at the cost of schedule. The milestone review's verdict is carried verbatim: convergence in one more iteration of the phase, carrying EC-30, EC-31, EC-36, EC-40, EC-41 and EC-42 with their wording intact — never a scope cut (CON-016).

**The Construction schedule, baselined here.** Three iterations, each ending in its own Test Execution and its own iteration close; the IOC milestone review follows C-3. The schedule is use-case driven, as the process is: each iteration selects its use cases by identifier and delivers working, integrated, tested behaviour — not a phase of a waterfall.

| Construction iteration | Use cases selected | The increment it delivers | Its own exit condition |
|---|---|---|---|
| C-1 | UC-001, UC-007, UC-009 | The three mechanisms E-4 proved become the declared behaviour: a clocking press that records, shows own current-month history and survives a 5-minute outage (AC-005); the directory search over the read-only LDAP read with the category filter; the HR monthly CSV export to the eight-column contract | The three use cases implemented, integrated and tested end to end; a Test Case per scenario, executed against the CON-017 stand-ins; the build green at the then-head |
| C-2 | UC-002, UC-003, UC-004, UC-005, UC-006 | The news family: employees read and filter; HR publishes, edits, unpublishes and features; the featured-at-most-one invariant (CON-003) verified wherever the change comes from | The five use cases implemented, integrated and tested; the audit row written for each publish, edit and unpublish (NFR-003); the invariant verified at the store |
| C-3 | UC-008, UC-010, UC-011 | Category assignment from the directory screen; the HR oversight view; HR correction and insertion of clockings with the audit trail; User Documentation written by the Technical Writer | The three use cases implemented, integrated and tested; User Documentation; the IOC milestone review |

**Construction is baselined as a schedule, not as a plan.** C-1's own work items are the Next Iteration Plan below. C-2 and C-3 stay at the coarse level they are written at — their fine plans are built when each becomes the next iteration, from the measured actual of the phases that closed (the rule that governs this plan at every iteration).

**Two currencies, never added.** Agent work is measured in tokens and in elapsed time; human gates are measured in days of queue time — waiting, not working. The two are reported side by side and never summed. **Two phases have closed, so two measured actuals exist and they replace every assumed share:**

| Phase | Iterations | Agent time | Stakeholder queue | Tokens | Agent runs | Artifacts |
|---|---|---|---|---|---|---|
| Inception | 3 | 1.2 h | 60 min | 21,539,828 | 20 | 10 |
| Elaboration | 3 | 2.7 h | 0 s | 62,357,309 | 33 | 13 |

No per-iteration figure is quoted — the phase actual is the only measured figure this system records. No token budget exists and none is set (CON-016): an iteration ends when its exit criteria pass, and declared scope is never cut or deferred to fit an estimate.

**What the measured Elaboration actual says to this plan.** Three Elaboration iterations spent 62,357,309 tokens of agent work and 2.7 h of agent elapsed time — roughly 2.9 times the tokens and 2.3 times the elapsed time of the whole Inception phase — against a stakeholder queue of 0 s, and the milestone is still not passed. That is R007 at High, and it is the one measurement that changes a decision here: the iteration is scoped to the one blocker and nothing else, and the work that changes content is put in the order that unblocks it.

**The forecast basis, stated plainly.** Every figure in this plan is one of the two closed-phase actuals above, in the currency it was measured in, never summed. An Elaboration actual covers three iterations only and is not divided by three: this system records no per-iteration figure, so **no figure is projected for E-4 and none is derived from the phase actual by arithmetic.** The Elaboration actual's use is a comparison: what three iterations cost against what one phase of Inception cost, and what that says about the cost of another iteration on a live artifact surface that grew to 1,116,417 characters across 13 artifacts at the E-3 close (Iteration Assessment). No calendar span is derived from any figure in this plan.

**A human gate is a risk, not an estimate.** Each of the four gates above is bounded in the Risk List (R004): ceiling 14 days of queue time, after which the process suspends and nothing is auto-filled. Gate A took three asks; its measured queue time is the Inception phase figure of 60 min. Gate B has been put once — at the E-1 close, refused — and was not put at the E-2 or E-3 closes, where the reviews ended Not Accepted. The measured stakeholder queue time of the Elaboration phase is 0 s, which excludes the end-of-iteration gate. No gate is given a forecast, and no calendar date is projected from any figure in this plan — the diagrams below are unanchored.

**What the register looks like entering E-4.** R012 stands at High (P4 × I4 = 16) on a mechanism withheld at the LCO gate twice and refused at the LCA gate once, sitting ahead of this close. R014 stands at High after its materialisation as Issue #15 — the composition exists on PR #24 and the merge did not happen — and R011 at Moderate, both avoided by stages that did not execute: the merge, then the Integrator's Architecture Build. R007 stands High on two measured phase actuals and a milestone still not passed. R013 is retired. The register states the per-risk evidence; the per-case verdicts belong to the Test Case artifact and the evidence state to the Test Evaluation Summary's Test Summary section.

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
[T-1 Transition] starts at [C-3 Construction]'s end

[LCO] happens at [I-3 Inception]'s end
[LCA] happens at [E-4 Elaboration]'s end
[IOC] happens at [C-3 Construction]'s end
[PR] happens at [T-1 Transition]'s end

[Gate A - LCO - granted] happens at [LCO]'s end
[Gate B - LCA confirmation] happens at [LCA]'s end
[Gate C - IOC confirmation] happens at [IOC]'s end
[Gate D - PR confirmation] happens at [PR]'s end
@endgantt
```

Each bar is a sequencing token, not a duration. An iteration ends when its exit criteria pass, not when a span elapses. The four gates are the only places the roadmap waits on a human, and each is bounded by R004. Gate B was put to the stakeholder at the E-1 close and refused; the LCA milestone reviews at the E-2 and E-3 closes returned Not Accepted and the gate was not put again. E-4 is the iteration that refusal and those verdicts order, and the gate is asked once at the close of E-4, after a satisfactory review.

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

:LCO — Lifecycle Objectives — granted at Gate A
the stakeholder confirmed the declared scope and sanctioned advancing into Elaboration;

:Elaboration — E-1, E-2, E-3 closed, E-4 current
Architecture Baseline on UC-001, UC-007, UC-009; the other eight use cases detailed;
note right
  E-1 — the architecture designed. The LCA sanction was withheld at Gate B.
  E-2 — R013 retired, the Architecture Baseline Gate verdict accepted on PR #16,
  the five Code Reviewer Majors closed. NOT ACCEPTED on EC-30, EC-41 and EC-42.
  E-3 — the composition over one composition root on PR #24, the audit-class trace
  registration, an execution against that candidate ref. NOT ACCEPTED on EC-30,
  EC-36, EC-40, EC-41 and EC-42 — the merge was refused on Implementation Model#F7.
  E-4 — THIS ITERATION: the convergence iteration. F7 corrected on PR #24, the merge,
  the Architecture Build, the gate verdict on the merged build, the executed results
  on the head. Measured at the phase close so far — 62,357,309 tokens over 3 iterations.
end note

:LCA — Lifecycle Architecture;

if (Gate B — does the stakeholder confirm the LCA?) then (yes)
  :Construction — C-1, C-2, C-3
C-1 — UC-001, UC-007, UC-009 implemented, integrated and tested
C-2 — UC-002..UC-006 implemented, the featured invariant verified
C-3 — UC-008, UC-010, UC-011 implemented, User Documentation written;
  :IOC — Initial Operational Capability;
else (no — withheld)
  :another iteration of the phase the policy names — never a scope cut;
  stop
endif

if (Gate C — does the stakeholder confirm the IOC?) then (yes)
  :Transition — T-1
acceptance tests over the whole declared scope, Release Notes;
  :PR — Product Release;
else (no)
  :another iteration in the phase the policy names — never a scope cut;
  stop
endif

if (Gate D — does the stakeholder confirm the PR?) then (yes)
  :close the cycle — deployment is Infrastructure's (CON-015);
else (no)
  :another iteration;
endif

stop

legend right
  Eleven iterations across four phases; Inception closed in three.
  The remedy for a phase that does not close is another iteration.
  Declared scope is never cut, and adding agent roles is never the remedy.
  Business Modeling is inactive (business-process-led = false);
  Capsule Designer — real-time-system = false.
endlegend
@enduml
```

### Current Iteration Plan

Elaboration iteration 4, work items in the order the IARI DEVELOPMENT PROCESS runs them in this phase. Every work item is a stage the process runs in Elaboration, owned by its role. No work item carries a size in hours, days, weeks or person-anything: this system measures tokens and elapsed time, and the only measured figures are the two closed-phase actuals in the Coarse Roadmap. **The plan states no build observation of its own** — the R011 row of the Risk List owns it and is cited by id wherever a work item depends on it.

**The iteration is one convergence act.** Six exit criteria carried from the E-3 close with their wording intact — EC-30, EC-31, EC-36, EC-40, EC-41 and EC-42 (Evaluation Criteria) — each held by one blocker: Implementation Model#F7 on PR #24, Issue #26. Nothing else in the plan is the constraint; the order below puts that correction first among the work that changes content and everything the milestone review named behind it.

| # | Work item (process stage) | Owner role | Discipline / intensity | Produces | Exit condition |
|---|---|---|---|---|---|
| 1 | Development Case · Contribution Guide | Process Engineer | Environment — Medium | Development Case, `docs/CONTRIBUTING.md` | The Development Case re-recorded for E-4: classification re-recorded, the six OPTIONAL triggers re-read through the oracle, the version policy re-stated; the composition-root rule `docs/CONTRIBUTING.md` §3 is the rule Implementation Model#F7 is held on |
| 2 | Use-Case Specification | System Analyst | Requirements — High | Use-Case Model, Supplementary Specification, Vision | The requirements baseline stands — eleven use cases, none added or dropped; the fifteen audit-class Realizes edges read clean in the trace graph with no SUSPECT marker |
| 3 | Use-Case Detail & NFR Thresholds | Requirements Specifier | Requirements — High | Supplementary Specification, Use-Case Model | Thresholds stand as baselined; no mechanism restated as a use case |
| 4 | Use-Case Storyboard | User Interface Designer | Requirements — High | Supplementary Specification, Use-Case Model | Storyboards held against the CON-019 design; no screen for an excluded capability |
| 5 | Architecture Baseline | Software Architect | Analysis & Design — Critical | Software Architecture Document | **Software Architecture Document#F6** — the Top technical risks rank-6 row states R013 at its retired standing or cites the Risk List's R013 row; the baseline otherwise stands as E-2 refined it, with no design change ordered beyond the review's findings |
| 6 | Analysis Classes · Design Model | Designer | Analysis & Design — Critical | Design Model | **Design Model#F3** — the CLS-027 Traceability row reads `\| CLS-027 \| CON-013 \| Derives \| — \|`; **Design Model#F4** — INT-009 `ReadGroupMembershipAsync` has no consuming realization: removed, or its realization named and carried through the contracts in the same pass; **Design Model#F5** — the Open → Corrected `InsertAsync` annotation states the null-supersedes form of INT-002; R013's cause stays removed — CLS-025, the AuditEntry command and INT-008 carry the three subject attributes per `ck_audit_subject` |
| 7 | Capsules, Protocols and Signals | Capsule Designer | — | No turn: `real-time-system = false` | — |
| 8 | Data Model | Database Designer | Analysis & Design — Critical | Design Model | TBL-001..TBL-004 held; the Data Model OPTIONAL trigger did not fire |
| 9 | Boundary Classes and Navigation Map | User Interface Designer | Analysis & Design — Critical | Design Model | Boundary classes and the navigation map held |
| 10 | Detailed Business Process Analysis | Business Process Analyst | — | No turn: `business-process-led = false` | — |
| 11 | Executable Architecture | Implementer | Implementation — Medium | Implementation Model (in the SCM) | **Implementation Model#F7 corrected on PR #24 — the first content work item of the iteration.** Issue #26 (`priority:critical`, executor Implementer): the `/api/clocking/press` mapping moved out of `Program.cs` into a `ClockingModule` extension called as one line beside the other module calls, the parse, authorise and translate logic staying in `ClockingPressHandler`, the `Portal.Api.Clocking` and `Portal.Domain.Clocking` using directives dropped. **Implementation Model#F8** — `clocking-retry.js` branches on the response class: 4xx terminal, network and 5xx retried. **Implementation Model#F9** — the script-harness test area executes `clocking-retry.js`. **Implementation Model#F6** — `DefaultMonth()` defaults `Year` and `Month` together before any exporter or repository call, with its four regression tests (Issue #27) |
| 12 | Code Review (evolutionary architectural mechanism) | Code Reviewer | Implementation — Medium | Review Record | PR #24 re-reviewed to acceptance on the corrected head; the merge order the store contract first, then the LDAP read, then the page script (R014's order); any behavioural divergence between the branches reconciled against INT-001..INT-011 |
| 13 | Architecture Build | Integrator | Implementation — Medium | Implementation Model (in the SCM) | **R014's avoid stage** — PR #24 merged into `iteration/E3`, the post-merge CI run verified, and the iteration-close pull request `iteration/E3` → `main` opened and merged with its baseline tagged; **R011's avoid stage** — a successful run of `.github/workflows/ci.yml` at the then-head of `main`, its observation read from the Risk List's R011 row; **Issue #8** — the directory half of the CI verification: a stand-in directory the gateway binds to over TCP on the build (EC-30, EC-41) |
| 14 | PoC Winner Selection · Architecture Baseline Gate | Software Architect | Implementation — Medium | Software Architecture Document | **EC-36** — the Architecture Baseline Gate verdict recorded on the merged architecture build of the head: accepted, or a departure raised as a Change Request; the E-2 verdict on `PR #16` stands as its own record |
| 15 | Elaboration Planning | Project Manager | Project Management — Medium | Iteration Plan, Risk List | R014, R011, R001, R006, R007, R008, R010 and R012 re-read on what the iteration proved; the register carries no restated count of an owner's record; the forecast base is the closed Elaboration phase actual and the closed Inception phase actual, in both currencies, apart (EC-44, EC-45) |
| 16 | Test Plan | Test Manager | Test — Medium | Test Evaluation Summary | **Test Evaluation Summary#F9** — the Test Summary restated over the E-3 execution and the Defects and Incidents from a fresh tracker read, keeping the owner-pointer form and the mission verdict; the Evaluation Mission preserved |
| 17 | Test Cases | Test Designer | Test — Medium | Test Case | **Issue #18** — a run without the test store fails explicitly, never returns silently; **Issue #17** — assertions that make `ux_clocking_supersedes`, `ux_news_item_featured`, `trg_news_item_featured_clear` and `ck_audit_subject` fire on the live PostgreSQL 18; **Issue #19** — assertions that fire `trg_clocking_record_guard` in its three branches, the CHECKs, the two foreign keys and the audit privilege half; **Issue #28** — the assertion each of the twelve named boundaries needs to reach its verdict |
| 18 | Architecture Test Execution | Tester | Test — Medium | Test Case | **EC-31 and EC-42** — the first executed results **on the head** against the CON-017 stand-ins for the three named paths: the AC-005 retry and duplicate-rejection path (Issue #5), the empty AD attribute path over the wire (Issue #7), the CSV export contract (Issue #6); each carries an Executed verdict — Pass or Fail, never a Blocked verdict standing in for execution; **Issue #27**'s failing case closed on its correction |
| 19 | Test Ideas & Coverage Analysis | Test Analyst | Test — Medium | Test Case | Coverage over UC-001, UC-007, UC-009 re-analysed on the executed results — a gap is a finding, not a waiver |
| 20 | Deployment Topology | Deployment Manager | Deployment — Low | — (no standalone Deployment Model: the OPTIONAL trigger did not fire) | The topology stays a section of the Software Architecture Document: one internal estate, one PostgreSQL instance, Keycloak internal to the corporate network (CON-014, NFR-007) |
| 21 | Baseline Identification Scheme | Configuration Manager | Configuration & Change Management — Medium | `docs/BRANCHING_STRATEGY.md` | The baseline identification for the merged architecture baseline; the pattern Issue #20's reissued branch conforms to is the published one |
| 22 | Change Control | Change Control Manager | Configuration & Change Management — Medium | Change Request | **EC-40** — Issues #5, #6, #7 and #8 closed on the verification row each Issue names; #17, #18, #19, #20, #26, #27 and #28 closed on theirs; the ledger states the live pull-request state only |
| 23 | Iteration close — merge and tag | Integrator | Implementation — Medium | Implementation Model (in the SCM) | The approved iteration-close pull request is merged where one exists, and its baseline tagged |
| 24 | Iteration close — Iteration Assessment | Project Manager | Project Management — Medium | Iteration Assessment | Objectives met or missed against the Evaluation Criteria, recorded before the milestone review reads it (EC-46) |
| 25 | LCA milestone review | Reviewer → Management Reviewer → Review Coordinator | — | Review Record | Every lens has inspected the artifacts its work order names; every concern answered; the open findings ledger is the review's input (EC-47) |
| 26 | LCA confirmation gate | stakeholder (STK-001) | — | — | Asked once, by the Management Reviewer, after a satisfactory review; days of queue time, bounded by R004 (EC-47) |

Work items 5, 6, 11, 12, 13, 14, 16, 17, 18, 19 and 22 are where this iteration's content lands. Items 7 and 10 record the two roles the process does not run on this project rather than an omission; items 1, 2, 3, 4, 8, 9, 15, 20, 21 hold the baseline the review did not fault.

**What the milestone review named, and where each lands.** The LCA milestone review at the E-3 close returned Not Accepted on EC-30, EC-36, EC-40, EC-41 and EC-42, with EC-31 partly met, and named the remedy in three parts: Implementation Model#F7 corrected on PR #24 so the composed candidate ref merges (work item 11); the Integrator merges and then the Architecture Build establishes the successful run at the then-head of `main` (work item 13); the wire, script and export paths execute their first cases on the head (work items 17 and 18). The Architecture Baseline Gate's verdict on the merged build is work item 14.

**Two avoid stages, both outstanding, in dependency order.** R014's is work item 11 and work item 13 — the Implementer's F7 correction and the merge Issue #26 orders, executor named by the CCB — and it comes first because nothing merges before it. R011's is work item 13's second half — the Integrator's Architecture Build re-establishes a successful run of the project build at the then-head of `main` once the merge lands. The register holds both rows; the plan cites them and restates neither observation.

**No declared scope is cut or deferred, and no agent role is added.** Eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011. The remedy for a phase that does not close is another iteration of the phase; parallelism buys clock and pays in coordination overhead, which is exactly the contention Issue #15 records.

```plantuml
@startgantt
title Portal — Elaboration E-4 work items in process order and the LCA gate (unanchored, no dates)

[Process Engineer - Development Case and Contribution Guide] lasts 1 days
[System Analyst - Use-Case Specification] lasts 1 days
[Requirements Specifier - Use-Case Detail and NFR Thresholds] lasts 1 days
[UI Designer - Use-Case Storyboard] lasts 1 days
[Software Architect - Architecture Baseline] lasts 1 days
[Designer - Analysis Classes and Design Model] lasts 1 days
[Database Designer - Data Model] lasts 1 days
[UI Designer - Boundary Classes and Navigation Map] lasts 1 days
[Implementer - Executable Architecture] lasts 1 days
[Code Reviewer - Code Review] lasts 1 days
[Integrator - iteration close merge and baseline tag] lasts 1 days
[Integrator - Architecture Build] lasts 1 days
[Software Architect - Architecture Baseline Gate] lasts 1 days
[Project Manager - Elaboration Planning] lasts 1 days
[Test Manager - Test Plan stage] lasts 1 days
[Test Designer - Test Cases] lasts 1 days
[Tester - Architecture Test Execution] lasts 1 days
[Test Analyst - Test Ideas and Coverage Analysis] lasts 1 days
[Deployment Manager - Deployment Topology] lasts 1 days
[Configuration Manager - Baseline Identification Scheme] lasts 1 days
[Change Control Manager - Change Control] lasts 1 days
[Project Manager - Iteration Assessment] lasts 1 days
[LCA milestone review] lasts 1 days
[Stakeholder LCA confirmation gate] lasts 1 days

[System Analyst - Use-Case Specification] starts at [Process Engineer - Development Case and Contribution Guide]'s end
[Requirements Specifier - Use-Case Detail and NFR Thresholds] starts at [System Analyst - Use-Case Specification]'s end
[UI Designer - Use-Case Storyboard] starts at [Requirements Specifier - Use-Case Detail and NFR Thresholds]'s end
[Software Architect - Architecture Baseline] starts at [UI Designer - Use-Case Storyboard]'s end
[Designer - Analysis Classes and Design Model] starts at [Software Architect - Architecture Baseline]'s end
[Database Designer - Data Model] starts at [Designer - Analysis Classes and Design Model]'s end
[UI Designer - Boundary Classes and Navigation Map] starts at [Database Designer - Data Model]'s end
[Implementer - Executable Architecture] starts at [UI Designer - Boundary Classes and Navigation Map]'s end
[Code Reviewer - Code Review] starts at [Implementer - Executable Architecture]'s end
[Integrator - iteration close merge and baseline tag] starts at [Code Reviewer - Code Review]'s end
[Integrator - Architecture Build] starts at [Integrator - iteration close merge and baseline tag]'s end
[Software Architect - Architecture Baseline Gate] starts at [Integrator - Architecture Build]'s end
[Project Manager - Elaboration Planning] starts at [Software Architect - Architecture Baseline Gate]'s end
[Test Manager - Test Plan stage] starts at [Project Manager - Elaboration Planning]'s end
[Test Designer - Test Cases] starts at [Test Manager - Test Plan stage]'s end
[Tester - Architecture Test Execution] starts at [Test Designer - Test Cases]'s end
[Test Analyst - Test Ideas and Coverage Analysis] starts at [Tester - Architecture Test Execution]'s end
[Deployment Manager - Deployment Topology] starts at [Test Analyst - Test Ideas and Coverage Analysis]'s end
[Configuration Manager - Baseline Identification Scheme] starts at [Deployment Manager - Deployment Topology]'s end
[Change Control Manager - Change Control] starts at [Configuration Manager - Baseline Identification Scheme]'s end
[Project Manager - Iteration Assessment] starts at [Change Control Manager - Change Control]'s end
[LCA milestone review] starts at [Project Manager - Iteration Assessment]'s end
[Stakeholder LCA confirmation gate] starts at [LCA milestone review]'s end
@endgantt
```

```plantuml
@startuml
title Portal — Elaboration E-4 critical chain: sequential agent stretches from iteration start to the LCA gate

start

:Process Engineer — Development Case · Contribution Guide
Environment — Medium
the Development Case re-recorded for E-4, docs/CONTRIBUTING.md §3 composition-root
rule is the rule Implementation Model F7 is held on;

:Requirements — Use-Case Specification
System Analyst — High
the requirements baseline stands — UC-001..UC-011 trace 1:1 to FR-001..FR-011
and the fifteen audit-class Realizes edges read clean in the trace graph;

:Analysis & Design — the four open design findings of the review
Software Architect, Designer — Critical
Software Architecture Document F6 — the Top technical risks rank-6 row states R013
at its retired standing or cites the Risk List row
Design Model F3 — the CLS-027 Traceability row reads CLS-027, CON-013, Derives, em dash
Design Model F4 — INT-009 ReadGroupMembershipAsync removed or its consuming realization named
Design Model F5 — the Open to Corrected InsertAsync annotation states the null-supersedes form;

:Implementation — the one blocker, first among the work that changes content
Implementer — Medium
Issue 26 — Implementation Model F7 corrected on PR 24: the clocking POST mapped to a
ClockingModule extension called as one line beside the other module calls, the parse,
authorise and translate logic staying in ClockingPressHandler, the using directives dropped
the F8 response-class branch and the F9 script-harness test area ride the same head;

:Implementation — Code Review
Code Reviewer — Medium
PR 24 re-reviewed to acceptance, the merge order the store contract first,
then the LDAP read, then the page script;

:Implementation — the merge and the iteration close
Integrator — Medium
PR 24 merged into iteration/E3, the post-merge CI run verified, the iteration-close
pull request iteration/E3 to main opened and merged with its baseline tagged;

:Implementation — the Architecture Build
Integrator — Medium
R014 avoid stage, then R011: a successful run of .github/workflows/ci.yml at the
then-head of main — the observation read from the Risk List R011 row;

:Implementation — the Architecture Baseline Gate
Software Architect — the verdict on the merged architecture build: accepted,
or a departure raised as a Change Request;

:Project Management — Elaboration Planning
Iteration Plan, Risk List — Medium;

:Test — the assertions and the first executed results on the head
Test Manager, Test Designer, Tester, Test Analyst — Medium
Issues 18, 17 and 19 — a run without the store fails, and the assertions that fire
ux_clocking_supersedes, ux_news_item_featured, trg_news_item_featured_clear,
ck_audit_subject, trg_clocking_record_guard, the CHECKs, the foreign keys and the privilege half
Issues 5, 6 and 7 — the AC-005 retry, the LDAP wire, the CSV export
Issue 27 — the HR report page refuses a malformed month reference
Issue 28 — the twelve unasserted boundaries;

:Deployment — Deployment Topology
Deployment Manager — Low
a section of the Software Architecture Document — no standalone Deployment Model;

:Configuration & Change Management — two stages
Configuration Manager — Baseline Identification Scheme
Change Control Manager — Change Control, every open CR closed on the verification row
its Issue names or left open with the reason recorded;

if (an approved iteration-close pull request exists?) then (yes)
  :Integrator — merge the approved iteration-close PR and tag the baseline;
else (no)
  :no iteration-close pull request this iteration;
endif

:Project Manager — Iteration Assessment
records the objectives met or missed against the exit criteria;

:LCA milestone review
Reviewer to Management Reviewer to Review Coordinator;

:Stakeholder LCA confirmation gate
human queue time — days of waiting, no estimate;

stop

legend right
  Forecast base: the measured actuals the system records — Inception,
  3 iterations, 21,539,828 tokens of agent work, 1.2 h of agent elapsed time,
  60 min of stakeholder queue time; Elaboration, 3 iterations, 62,357,309 tokens,
  2.7 h of agent elapsed time, 0 s of stakeholder queue time.
  The two clocks are reported apart and never summed.
  No per-iteration figure is quoted and none is derived from these actuals.
  No token cap exists (CON-016) and none is set.
  The human gate is risk R004 — ceiling 14 days of queue time, after which
  the process suspends and nothing is auto-filled.
  Business Modeling is inactive (business-process-led = false),
  Capsule Designer — real-time-system = false.
endlegend
@enduml
```

### Next Iteration Plan

Construction iteration 1 — the first Construction iteration, built now as a stage sequence only. Its fine plan, exit criteria and critical chain are written when E-4 closes and it becomes the current plan, from the measured actuals the system records. No work item carries a size.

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
| 9 | Component Implementation | Implementer | Implementation — Critical | Implementation Model (in the SCM) — UC-001, UC-007, UC-009 implemented |
| 10 | Code Review (iteration PRs) | Code Reviewer | Implementation — Critical | Review Record |
| 11 | Iteration Build | Integrator | Implementation — Critical | Implementation Model (in the SCM) |
| 12 | Iteration Baseline Review | Software Architect | Implementation — Critical | Verdict on the iteration-close pull request |
| 13 | Construction Iteration Planning | Project Manager | Project Management — High | Iteration Plan, Risk List |
| 14 | Test Cases & Automated Coverage | Test Designer | Test — Critical | Test Case — one case per scenario of the three use cases |
| 15 | Test Execution | Tester | Test — Critical | Test Case — executed results against the CON-017 stand-ins |
| 16 | Test Results Analysis | Test Analyst | Test — Critical | Test Case |
| 17 | Test Evaluation Summary | Test Manager | Test — Critical | Test Evaluation Summary |
| 18 | Business Model Validation | Business Process Analyst | — | No turn: `business-process-led = false` |
| 19 | User Documentation | Technical Writer | Deployment — Medium | User Documentation |
| 20 | Configuration Status | Configuration Manager | Configuration & Change Management — High | `docs/BRANCHING_STRATEGY.md` |
| 21 | Change Request Management | Change Control Manager | Configuration & Change Management — High | Change Request ledger |

**What C-1 is not yet.** It is not fine-grained: its use cases are selected (UC-001, UC-007, UC-009 — Use Cases and Scenarios Addressed), the stages the Construction discipline order runs are named, and nothing is sized. One thing is fixed: no declared scope is cut or deferred, and no agent role is added. Its entry condition is the LCA milestone granted at Gate B; until then it is the plan behind that gate, not a commitment to advance.

```plantuml
@startuml
title Portal — Construction C-1 stage sequence, owned by the roles the process runs there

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
UC-001, UC-007, UC-009 implemented, integrated and tested end to end;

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
:Iteration Baseline Review verdict on the iteration-close PR;

stop

legend right
  C-1 builds the three mechanisms E-4 proved into the declared behaviour.
  No work item is sized: the forecast base is the measured actuals the
  system records — Inception 21,539,828 tokens, and Elaboration 62,357,309
  tokens over its three closed iterations, with 2.7 h of agent elapsed time
  and 0 s of stakeholder queue time. No token cap exists (CON-016).
endlegend
@enduml
```

## Resources
The agent role profile of the project: which role works in the iterations of which phase, and which role does not work at all. The IARI DEVELOPMENT PROCESS is the plan the engine runs, tailored by this project's Development Case. The profile below is the same roster that carried Inception and E-1, E-2, E-3 — Elaboration E-4 activates no role beyond them; a fourth iteration of the phase does not widen the roster, and no role is added to shorten it.

| Role | I-1, I-2, I-3 Inception | E-1 to E-4 Elaboration | C-1 to C-3 Construction | T-1 Transition |
|---|---|---|---|---|
| Process Engineer | at work — Environment, High | at work — Environment, Medium | at work — Environment, Low | at work — Environment, Low |
| System Analyst | at work — Requirements, Critical | at work — Requirements, High | at work — Requirements, Medium | at work — Requirements, Low |
| Requirements Specifier | — | at work — Requirements, High | at work — Requirements, Medium | — |
| Software Architect | at work — Analysis & Design, Medium | at work — Analysis & Design, Critical; Implementation, Medium | at work — Analysis & Design, High; Implementation, High | at work — Analysis & Design, Low |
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

**No role is added to shorten a phase — and this phase is where that rule was tested twice.** Elaboration E-3 was the consequence of a composition-root collision between three branches built in parallel against one file; E-4 is the consequence of the merge that collision still blocks (Issue #26). Adding roles in parallel buys clock and pays in spend and coordination overhead — the Coordination contention Issue #15 records is the evidence. The remedy the policy names for a phase that does not close is another iteration, and that is what E-4 is. The roster of E-4 is E-3's roster unchanged.

**Human gates — the only human-facing stretches.** Gate B (LCA confirmation) is the one gate Elaboration asks; it is asked once, by the Management Reviewer, after a satisfactory milestone review. It is quoted in days of queue time — never as agent work, never added to it, and never forecast. It is bounded by R004 at a ceiling of 14 days, after which the process suspends and nothing is auto-filled. Gate A was asked three times and granted at the third: the measured stakeholder queue time for the Inception phase is 60 min (Measured Actuals). Gate B was asked once at the E-1 close and the sanction was withheld; the LCA milestone reviews at the E-2 and E-3 closes returned Not Accepted and the gate was not put. The measured stakeholder queue time of the Elaboration phase is 0 s. E-4 is the iteration those verdicts order, and the gate is asked once at the close of E-4, after a satisfactory review.

**Where the register's avoid stages sit in this iteration.** Two risks are avoided by a stage, in dependency order: R014's avoid stage is the Implementer's Implementation Model#F7 correction on PR #24 followed by the merge (work items 11 and 13), which composes the three approved mechanism vehicles over one composition root and lands them on `iteration/E3`; and R011's avoid stage is the Integrator's Architecture Build (work item 13, second half), which re-establishes a successful run of the project build at the then-head of `main` once the merge lands. Every other risk is accepted and carries a mitigation and a contingency in the Risk List; R013 is retired.

```plantuml
@startuml
title Portal — agent role profile across the phase roadmap

start

:Inception — I-1, I-2 and I-3 — closed;
note right
  at work: Process Engineer, System Analyst, Project Manager,
  Software Architect, Integrator, Test Manager, Deployment Manager,
  Configuration Manager, Change Control Manager
  plus the milestone lenses: Reviewer, Business Reviewer,
  Management Reviewer, Review Coordinator
end note

:Elaboration — E-1, E-2 and E-3 closed; E-4 is the current iteration;
note right
  joined by: Requirements Specifier, User Interface Designer,
  Designer, Database Designer, Implementer, Code Reviewer,
  Test Designer, Tester, Test Analyst
  E-4 activates no role beyond E-3 and adds none in parallel
end note

:Construction — C-1 to C-3 — schedule baselined;
note right
  joined by: Technical Writer (User Documentation);
  Test Manager writes the Test Evaluation Summary
end note

:Transition — T-1;
note right
  Deployment Manager — Production Deployment;
  Technical Writer — User Documentation Finalization;
  Test Designer, Tester, Test Analyst, Test Manager — acceptance tests
end note

:No turn in any phase;
note right
  Business Process Analyst — business-process-led = false
  Capsule Designer — real-time-system = false
  SoftwareArchaeologist — Discovery inactive
end note

stop
@enduml
```
## Use Cases and Scenarios Addressed
The scope of an iteration is a selected set of use cases, by identifier. Elaboration E-4 selects the three High-volatility use cases it must PROVE by execution **on the head of `main`** — UC-001, UC-007, UC-009 — the same selection E-1, E-2 and E-3 carried, and designs the other eight against the baseline. It drops none: eleven use cases stand, all eleven traced 1:1 to FR-001..FR-011.

| UC | Traces to | Volatility | Elaboration E-4 | Scenarios the iteration carries |
|---|---|---|---|---|
| UC-001 | FR-001 | High | Architecture baseline — PROVED by execution on the head | Main flow; A1 completed pair today; A2 network down at press time (AC-005); A3 clock-out never made (CON-001, CON-002); A4 double submit. The clocking page's page-level script (R006), the idempotency key (R008) and the supersession chain (CON-002) are exercised once the merge lands: Issue #5 — the harness that runs the script (Implementation Model#F9) — and Issues #17 and #19 — the assertions that fire `ux_clocking_supersedes` and `trg_clocking_record_guard` |
| UC-007 | FR-007 | High | Architecture baseline — PROVED by execution on the head | Main flow; A1 empty AD job title or extension (R001); A2 LDAP unreachable; A3 no category / category filter. The LDAP read is exercised over the wire against the stand-in directory: Issue #7 — the stand-in the gateway binds to over TCP — and Issue #8 — its directory half in the CI |
| UC-009 | FR-009 | High | Architecture baseline — PROVED by execution on the head | Main flow; A1 clock-in without clock-out; A2 day with no clocking; A3 no worker category; A4 corrected or inserted clocking. COMP-004's contract (Issue #6), its HR report page refusal of a malformed month (Issue #27) and the twelve unasserted boundaries (Issue #28) |
| UC-002 | FR-002 | Low | Designed against the baseline | Main flow, alternatives A1..A4 |
| UC-003 | FR-003 | Low | Designed against the baseline — the audited publish path | Main flow, alternatives A1..A4. The audit-class Realizes edges read clean in the trace graph |
| UC-004 | FR-004 | Low | Designed against the baseline | Main flow, alternatives A1..A4 |
| UC-005 | FR-005 | Low | Designed against the baseline | Main flow, alternatives A1..A3 |
| UC-006 | FR-006 | Medium | Designed against the baseline — the featured-at-most-one invariant (CON-003) | Main flow, alternatives A1..A4; Issue #17's assertions make the featured trigger fire |
| UC-008 | FR-008 | Low | Designed against the baseline — the audited category write | Main flow, alternatives A1..A4 |
| UC-010 | FR-010 | Medium | Designed against the baseline | Main flow, alternatives A1..A4 |
| UC-011 | FR-011 | Medium | Designed against the baseline — the audited correction path | Main flow, alternatives A1..A6; Issue #17's `ck_audit_subject` assertion |

**Use-case allocation across the roadmap.** Each iteration selects its use cases by identifier. No use case is dropped: declared scope is a ceiling and is never cut to fit a plan.

| Iteration | Use cases selected | What the iteration adds to them |
|---|---|---|
| Inception I-1 | UC-001..UC-011 baselined; UC-001, UC-007, UC-009 specified | The boundary, the actors, the mechanisms each UC includes, the risks scored against them |
| Inception I-2, I-3 | UC-001, UC-007, UC-009 | The corrections the LCO review ordered — finding by finding, none on scope |
| Elaboration E-1 (closed) | UC-001, UC-007, UC-009 | Architecture baseline, design model, physical schema; the executable architecture on three unmerged branches; no executed result |
| Elaboration E-2 (closed) | UC-001, UC-007, UC-009 | The baseline refined, R013's avoid stage landed, the Architecture Baseline Gate verdict recorded on `PR #16`, the five Code Reviewer Majors closed; the three approved vehicles held on one composition root |
| Elaboration E-3 (closed) | UC-001, UC-007, UC-009 | The composition over one composition root on the candidate ref PR #24; the audit-class trace registration; an Architecture Test Execution against that candidate ref; the merge refused on Implementation Model#F7 |
| Elaboration E-4 (CURRENT) | UC-001, UC-007, UC-009 | **The architecture proved by execution on the head**: F7 corrected on PR #24, the merge into `iteration/E3` and onto `main`, the Architecture Build at the then-head, the Architecture Baseline Gate verdict on the merged build, and the first executed results on the three named paths; the other eight designed against the baseline |
| Construction C-1 | UC-001, UC-007, UC-009 | **Implemented, integrated and tested end to end** — the mechanisms become the declared behaviour |
| Construction C-2 | UC-002, UC-003, UC-004, UC-005, UC-006 | News implemented, integrated and tested; the featured-at-most-one invariant (CON-003) verified |
| Construction C-3 | UC-008, UC-010, UC-011 | Category assignment and HR oversight implemented; User Documentation written |
| Transition T-1 | UC-001..UC-011 | Acceptance tests over the whole declared scope; Release Notes |
## Evaluation Criteria
Two layers kept apart: **(a)** every acceptance criterion the stakeholder declared, cited by identifier — each addressed this iteration or deferred to a named iteration, none absent; and **(b)** this iteration's own exit criteria.

### (a) Declared acceptance criteria — AC-001..AC-005

| AC | The condition a reviewer verifies | Addressed in Elaboration E-4? | Bound to |
|---|---|---|---|
| AC-001 | An employee can clock in and out without help from HR or the development team | No — the architecture is proved, not the product | Construction C-1 (UC-001 implemented, the AC-005 path tested), verified in Transition T-1 |
| AC-002 | An HR Administrator can publish a news item without technical assistance | No | Construction C-2 (UC-003 implemented and tested), verified in Transition T-1 |
| AC-003 | Any employee finds a colleague's phone or email in under 10 seconds | No — the directory read is proved as a mechanism, not as a timed task | Construction C-1 (UC-007 implemented), verified in Transition T-1 |
| AC-004 | 80 % of employees complete at least one clocking with no prior training | No — a condition on 200 employees using the live portal on the corporate network | Transition T-1; its mechanism is risk R010 — it cannot close on CI evidence alone |
| AC-005 | A clocking made while the corporate network is down for up to 5 minutes is not lost | Yes — its mechanism is EXECUTED on the head this iteration: the retry, the client timestamp and the idempotency key exercised against the CON-017 stand-ins (EC-31) | Executed in Elaboration E-4 (work items 11, 17, 18); verified in Transition T-1 |

No acceptance criterion is verified by test against the product in Elaboration E-4: the iteration proves architectural mechanisms, not product behaviour. AC-005 is the one whose mechanism is exercised here, and its execution is EC-31.

### (b) Iteration exit criteria

Six criteria carried from the E-3 close with their wording intact — EC-30, EC-31, EC-36, EC-40, EC-41 and EC-42 — kept at their numbers; the rest are this iteration's own.

| # | Exit criterion | Met by | Objective |
|---|---|---|---|
| EC-30 | The executable architecture is in `src/` and the Integrator's Architecture Build establishes a successful run of `.github/workflows/ci.yml` at the then-head of `main` — R011's avoid stage executed, its observation read from the Risk List's R011 row | Implementation Model (in the SCM); Risk List R011 row | O2 |
| EC-31 | Architecture Test Execution produces the first executed results against the CON-017 stand-ins — the AC-005 retry and duplicate-rejection path, the empty AD attribute path, the CSV export contract — and the Test Evaluation Summary records them in its Test Summary section, evolved from the Inception mission | Test Case; Test Evaluation Summary | O3 |
| EC-36 | The Code Reviewer's findings are recorded against the mechanisms the Implementer built, and the Software Architect's Architecture Baseline Gate accepts the architecture build or raises a departure as a Change Request | Review Record; Software Architecture Document | O5 |
| EC-40 | The five approved change requests are closed on the evidence their Verification rows name: #4 the migration applies in one transaction on a fresh PostgreSQL 18; #8 the CI provisions the PostgreSQL 18 container, the stand-in directory and the page-script runtime; #5 `clocking-retry.js` executed by a harness; #7 the gateway binds to the stand-in directory over TCP; #6 COMP-004 built to the FR-009 contract | Change Request ledger; Implementation Model (in the SCM); Test Case | O4 |
| EC-41 | R014 is re-read after the merge — the three architectural mechanism branches merged in the order the register names, the merged head compiling and behaving as each branch did alone | Implementation Model (in the SCM); Risk List R014 row | O1 |
| EC-42 | No Test Case is Blocked for want of a CI service or a stand-in; every one of the three architecturally significant paths carries an Executed result — a Pass or a Fail, never a Blocked verdict standing in for execution | Test Case | O3 |
| EC-54 | Implementation Model#F7 is corrected on PR #24 — the `/api/clocking/press` mapping moved to a `ClockingModule` extension called as one line beside the other module calls, the parse, authorise and translate logic staying in `ClockingPressHandler`, the `using` directives dropped — the Code Reviewer re-reviews to acceptance, and PR #24 merges into `iteration/E3` with the post-merge CI run verified (Issue #26) | Implementation Model (in the SCM); Review Record | O1 |
| EC-55 | Every other finding the E-3 milestone review left open is corrected in its artifact: Software Architecture Document#F6, Design Model#F3, Design Model#F4, Design Model#F5, Implementation Model#F6, #F8 and #9, and Test Evaluation Summary#F9 | Software Architecture Document; Design Model; Implementation Model (in the SCM); Test Evaluation Summary | O6 |
| EC-56 | Issue #27 is closed on its verification row — `DefaultMonth()` refuses every malformed month reference with the inline refusal of UC-009 A8 and neither `MonthOverviewAsync` nor `ExportMonthAsync` is called — and Issue #28 is closed with the assertion each of the twelve named boundaries needs to reach its verdict | Implementation Model (in the SCM); Test Case | O4 |
| EC-57 | No work item carries a size in a unit this system does not measure; the forecast base is the two closed-phase actuals — Inception and Elaboration — in both currencies, apart, with no per-iteration figure quoted and none derived by arithmetic; no token cap is set (CON-016); no declared scope is cut or deferred and no agent role is added | this plan — Plan and Milestones, Resources; Risk List | O7 |
| EC-58 | The risk register is re-read against what E-4 proved — no risk retired without the artifact, test result or observation that removes its cause; R001, R006, R007, R008, R010, R011, R012 and R014 re-read on the evidence the iteration produced, and no row restates a verdict, a pass, a fail or a count its owner artifact holds | Risk List — Risk Register, Risk Mitigation and Contingency | O7 |
| EC-59 | Every change request the iteration raised or carried is dispositioned by the Change Control Manager; none is deferred and none rejected without a recorded reason, and the ledger states the live pull-request state only | Change Request | O4 |
| EC-60 | The Iteration Assessment records the objectives met or missed against these exit criteria before the milestone review reads it | Iteration Assessment | O7 |
| EC-61 | The LCA milestone review has inspected every artifact its work order names, and the stakeholder is asked at Gate B once, by the Management Reviewer, after a satisfactory review | Review Record | O7 |

**LCA milestone readiness — assessed at this planning stage: NOT YET READY, and the gap is one merge and its proof.** The LCA exit question is whether the architecture is baselined and PROVEN and the plan for Construction credible. The architecture is baselined: the Software Architecture Document and the Design Model carry SEQ-001..SEQ-008, INT-001..INT-011, TBL-001..TBL-004 with their indexes, triggers and privileges, the navigation map, the audit subject attributes on CLS-025, the AuditEntry command and INT-008; the Architecture Baseline Gate's verdict is recorded accepted on the E-2 close vehicle `PR #16`; the Construction schedule is baselined in the Coarse Roadmap. What is missing is the proof **on the head**: the composed candidate ref PR #24 exists with CI run 50650173709 green on its head and is held CHANGES REQUESTED on Implementation Model#F7 by Issue #26, `iteration/E3` carries no commit, the head of `main` carries no architectural mechanism, and the wire, script and export paths carry no Executed verdict on it — the LCA milestone review at the E-3 close returned **Not Accepted** on EC-30, EC-36, EC-40, EC-41 and EC-42 with EC-31 partly met. The Architectural Proof-of-Concept OPTIONAL trigger did not fire; the executable architecture IS the proof, and E-4 is the iteration that lands it. **A proof-of-concept planned for a later iteration would retire nothing at this gate** — so E-4 pulls the execution into itself: the F7 correction, the merge, the Architecture Build, the gate verdict on the merged build and the first executed results on the head are all work items of this iteration.

**What this iteration does not repeat.** The design baseline is not re-opened beyond the four contained findings the E-3 review recorded, and the audit chain is not re-designed: the Design Model holds the three subject attributes and the fifteen audit-class Realizes edges read clean in the trace graph. The iteration works the one blocker.

**The milestone is the milestone review's and the stakeholder's to declare, not this plan's.** Neither this iteration nor this plan marks it achieved; the LCA milestone review and Gate B decide afterwards.

