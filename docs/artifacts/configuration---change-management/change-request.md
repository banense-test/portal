## Document Control
- Phase: Construction
- Status: Draft — Construction iteration 2
- Milestone Target: Initial Operational Capability (IOC)
## Change Request Log
The CR registry **is** the SCM issue tracker: one change request is one Issue from `cr:logged` to `cr:complete`. The Issue's labels are its live state; its body carries the submitter's record and every CCB decision appended to it. No second ledger exists.

**Registry as read from the issue tracker, 2026-12-21.** 32 issues: 15 open change requests, 4 complete, 13 self-audit process-defect records that are not change requests.

| Issue | Title | State label | Severity | Priority | Nature | Impact | Owner role | Raised |
|---|---|---|---|---|---|---|---|---|
| #44 | Integration blocked: PR #39 (`iteration/C1` → `main`) refused on build structure — the only accepted remediation is a file deletion the SCM tools cannot express | cr:approved | blocker | critical | defect | local | Implementer | 2026-12-21 |
| #45 | CR: the Construction C-2 increment (UC-002..UC-006 news family) is on no ref — no branch `iteration/C2`, no news component, no news page, no news test — TC-071..TC-103 news cases Blocked | cr:approved | major | critical | defect | cross-cutting | Implementer | 2026-12-21 |
| #15 | Integration blocked: PRs #12, #13, #10 refused with merge conflicts on the composition root (src/Portal.Web/Program.cs) | cr:approved | blocker | critical | defect | local | Implementer | 2026-12-20 |
| #8 | CI pipeline provisions no PostgreSQL 18 and no stand-in directory | cr:approved | major | critical | defect | cross-cutting | Integrator | 2026-12-20 |
| #18 | PostgresStoreIntegrationTests returns without asserting when PORTAL_TEST_POSTGRES is absent — a run without the store reports green | cr:approved | major | critical | defect | local | Tester | 2026-12-20 |
| #5 | AC-005 retry path — the harness executes the script; the vehicle PR #13 has not merged | cr:approved | major | high | defect | cross-cutting | Tester | 2026-12-20 |
| #6 | CSV export (UC-009, FR-009) — the store-side month read is unasserted on any ref | cr:approved | major | high | defect | local | Implementer | 2026-12-20 |
| #7 | LDAP gateway — the wire read executes; the vehicle PR #12 has not merged | cr:approved | major | high | defect | local | Tester | 2026-12-20 |
| #17 | three baseline constraints never fire — ux_clocking_supersedes, ux_news_item_featured and ck_audit_subject asserted as SQL text only | cr:approved | major | high | defect | local | Tester | 2026-12-20 |
| #19 | trg_clocking_record_guard and the remaining baseline constraints never fire — the day rule is proven in C# only, not at the store | cr:approved | major | high | defect | local | Tester | 2026-12-20 |
| #28 | Eleven designed Test Case boundaries carry no assertion — TC-011, TC-013, TC-019, TC-041, TC-042, TC-045, TC-046, TC-049, TC-051, TC-052, TC-053 | cr:approved | major | high | defect | local | Tester | 2026-12-20 |
| #35 | Three AC-005 client boundaries the script harness does not drive — TC-047, TC-067, TC-068 | cr:approved | major | high | defect | local | Tester | 2026-12-21 |
| #40 | TC-070's Madrid month-boundary assertion is not driven — the employee's own history month resolves untested | cr:approved | major | high | defect | local | Tester | 2026-12-21 |
| #41 | The 401 answer on the clocking POST has no script-harness scenario — TC-069's client half unasserted | cr:approved | minor | medium | defect | local | Tester | 2026-12-21 |
| #20 | Naming violation: branch feature/E2-uc009-clocking-report-export matches no published branch pattern | cr:approved | minor | low | defect | local | Implementer | 2026-12-20 |

**Closed this registry.** Four CRs reached `cr:complete`. Issue #4 (`0001_baseline.sql` aborts on a fresh PostgreSQL 18) closed at the Elaboration E-2 close; Issues #26 and #27 at the Elaboration close on the verification their own criteria name, read at CI run 50773104620 on `iteration/E3` at a67c82ca; Issue #34 at the Construction C-1 close — TC-057 restated to the declared UC-009 A8 refusal and reaching Pass at CI run 50816295162 on `iteration/C1` at e546217c.

**Not change requests.** Issues #9, #14, #21, #22, #23, #25, #29, #30, #31, #32, #38, #42 and #43 are self-audit process-defect records; they stay in their own ledger and carry no CR label. No CR was minted from them.

**None carries `needs-architect-review`.** No open CR is `impact:architectural`: #44 removes a file at a dead path the review has already refused; #45 builds two components the Design Model inventory already declares (COMP-005, COMP-009) to rules the declared contract already fixes (CON-003, CON-021, NFR-003, NFR-005); the rest correct code, test code or a branch name against the design the Software Architecture Document and the Design Model already fix. No component boundary, interface contract or architectural decision is reopened, so the Architect gate is not triggered.

**The two CRs this iteration raised, and how each entered the registry.**

- **#45** came from the Construction C-2 Test Execution read: the news family is on no ref — no `iteration/C2` branch, no `News` area in `src/Portal.Api`, no news page in `src/Portal.Web/Pages`, no news suite under `tests/`. Severity kept as the submitter declared it (major — five declared use cases unperformed, the product and its build usable, so not blocker). Priority assigned **critical**: it is the whole planned C-2 increment and no other work this iteration closes the milestone.
- **#44** came from the Integrator's integration-blocker record and was promoted to the CR registry in the same series as Issue #15 (`change-request`, `cr:logged`), then triaged and approved. Severity kept (blocker — the merge line is held). Priority assigned **critical**. Owner role Implementer: the removal is productive-tree work, the Integrator's lane being scaffold and CI config only.

### Metrics — computed from the issue registry by label filter

Computed on demand via the issue tracker; no metrics document is kept. Read 2026-12-21, Construction iteration 2.

| Measure | Value | Label filter that produces it |
|---|---|---|
| Open CRs | 15 | `change-request` + state open |
| CRs in `cr:logged` | 0 | every open CR carries a disposition |
| CRs in `cr:approved` | 15 | `cr:approved` |
| CRs `cr:deferred-next-iteration` | 0 | none deferred |
| CRs `cr:rejected` | 0 | none rejected |
| CRs completed | 4 (#4, #26, #27, #34) | `cr:complete` |
| Approved without an executor (illegal state) | 0 | `cr:approved` minus `assigned:*` |
| Parked for the Architect | 0 | `needs-architect-review` |
| By severity | blocker 2 (#44, #15); major 11 (#45, #5, #6, #7, #8, #17, #18, #19, #28, #35, #40); minor 2 (#20, #41) | `severity:*` |
| By priority | critical 5 (#44, #45, #8, #15, #18); high 8 (#5, #6, #7, #17, #19, #28, #35, #40); medium 1 (#41); low 1 (#20) | `priority:*` |
| By nature | defect 15 | `nature:defect` |
| By impact | local 12 (#44, #6, #7, #15, #17, #18, #19, #20, #28, #35, #40, #41); cross-cutting 3 (#5, #8, #45); architectural 0 | `impact:*` |
| By owner role | Tester 9 (#5, #7, #17, #18, #19, #28, #35, #40, #41); Implementer 5 (#6, #15, #20, #44, #45); Integrator 1 (#8) | `assigned:*` |
| Aging | none older than two iterations; every open CR was logged, triaged and dispositioned 2026-12-20 or 2026-12-21 | age of open `cr:approved` issues |
| Closure rate vs open rate this iteration | 0 closed, 2 raised (#44, #45), 15 open | `cr:complete` vs `change-request` + open |

```plantuml
@startuml
title Portal — CR portfolio state distribution, Construction iteration 2 (SCM issue tracker read live 2026-12-21)

skinparam classAttributeIconSize 0

package "Open change requests — 15" as OPEN {
  class "cr:approved — 15" as APPROVED {
    15 open, each carrying assigned:<role-kebab>
    cr:approved with no executor : 0
    blocker 2 — #44, #15
    major 11 — #5, #6, #7, #8, #17, #18, #19, #28, #35, #40, #45
    minor 2 — #20, #41
    critical 5 — #8, #15, #18, #44, #45
    high 8 — #5, #6, #7, #17, #19, #28, #35, #40
    medium 1 — #41
    low 1 — #20
    local 12 ; cross-cutting 3 — #5, #8, #45 ; architectural 0
    Tester 9 ; Implementer 5 ; Integrator 1
  }
  class "cr:logged — 0" as LOGGED {
    #45 was logged, triaged and approved in one pass this iteration
  }
  class "cr:deferred-next-iteration — 0" as DEFERRED {
    none deferred
  }
  class "needs-architect-review — 0" as PARKED {
    no open CR carries impact:architectural
  }
}

package "Closed change requests — 4" as CLOSED {
  class "cr:complete — 4" as COMPLETE {
    #4, #26, #27, #34
  }
  class "cr:rejected — 0" as REJECTED {
    none rejected
  }
}

package "Not change requests — 13 self-audit process-defect records" as SA {
  class "process-defect — 13" as SA1 {
    #9, #14, #21, #22, #23, #25, #29, #30
    #31, #32, #38, #42, #43
    no CR label and no CCB disposition
  }
}

class "Raised this iteration — 2" as NEW {
  issue #44 : blocker, critical, Implementer — the dead-path pipeline copy on iteration/C1 holds PR #39
  issue #45 : major, critical, Implementer — the C-2 news increment is on no ref
}

OPEN --> SA : 15 open + 13 process-defect + 4 complete = 32 issues
COMPLETE --> OPEN : #34 closed in Construction iteration 1

note bottom of APPROVED
  No CR was deferred and none rejected this iteration: #44 holds the
  iteration-close merge; #45 is the iteration's own declared increment.
end note
note bottom of NEW
  Both raised in Construction iteration 2 and disposed this turn —
  #44 promoted from the integrator's integration-blocker record to the
  CR registry; #45 from this iteration's Test Execution.
end note
@enduml
```

**Trend.** Entering this iteration the registry held 13 open CRs and 4 complete; this iteration raises two (#44 — the iteration-close merge held on a dead-path pipeline copy; #45 — the C-2 news increment on no ref), closes none, leaving 15 open and 4 complete. Every open CR carries an executor; none waits in `cr:logged` and none is approved without an `assigned:<role-kebab>` label. Blocking relationships among the open CRs: #44 holds the merge of the iteration-close pull request PR #39, the baseline tag and the declared build run at the then-head of `main` (EC-62, EC-63), and #8's criterion is worded on that same head; #45 is the whole planned C-2 increment (UC-002..UC-006); #15 gates #6, #20 and the mechanism residual the merged iteration branch does not carry (the correction service INT-002, the audit writer INT-008, the HR overview and the category assignment path) and holds the merge of the vehicles that carry #5 and #7; #18 is the precondition on the evidence #17 and #19 produce; #28, #35, #40 and #41 are the rework orders for the designed boundaries the C-1 execution could not assert.

**What moved, and what did not.** Nothing closed, two raised. Twelve of the fifteen stand exactly as their last verification checkpoint recorded them: #5 and #7 carry their evidence clause satisfied at the run but each has an open linked pull request (#13, #12); #6, #8, #15 and #20 wait on a merge the iteration-close PR #39 has not yet carried onto the head of `main`; #17, #18, #19, #28, #35, #40 and #41 wait on executor work no iteration of this phase has yet delivered. #44 and #45 are the two this iteration adds, each approved with its executor named before the approval label was applied.

### CR state machine — the label transitions every issue follows

```plantuml
@startuml
title Change request lifecycle — the label state machine every CR Issue follows

[*] --> Logged

state "cr:logged" as Logged {
  Logged : registered once as an SCM Issue
  Logged : carries change-request, cr:logged, and the
  Logged : submitter's severity and nature
}
state "cr:triaged" as Triaged {
  Triaged : carries the four axis labels —
  Triaged : priority, severity, nature, impact
}
state "needs-architect-review" as ArchReview
state "cr:approved" as Approved {
  Approved : carries assigned:<role-kebab>
}
state "cr:deferred-next-iteration" as Deferred
state "cr:rejected" as Rejected
state "cr:complete" as Complete

Logged --> Triaged : impact analysis and the four axis labels applied
Triaged --> ArchReview : impact:architectural and no Architect decision on the Issue
ArchReview --> Triaged : architect:concurs or architect:rejects recorded
Triaged --> Approved : CCB approval — executor named first, then cr:approved + assigned:role, minus cr:logged
Triaged --> Deferred : priority medium or low, or priority high with no capacity this iteration
Triaged --> Rejected : out of scope, duplicate, invalid, or architect:rejects
Deferred --> Triaged : re-decided at the next iteration triage
Approved --> Complete : implementation verified — artifact read corrected, and every linked PR closed and merged
Rejected --> [*]
Complete --> [*]

note right of Approved
  Illegal state: cr:approved without assigned:<role-kebab>.
  The executor filters by that label, so approved work without
  it is invisible to the only role that can implement it.
end note
note bottom of Complete
  The Issue is closed with the verification cited in its body.
  Never closed while a linked pull request is still open.
end note
@enduml
```

**This iteration's transitions.** #44 and #45 went `cr:logged → cr:triaged → cr:approved` in one pass, each with an executor named before the approval label was applied: Implementer for both. No CR entered `cr:deferred-next-iteration`, `cr:rejected`, `needs-architect-review` or `cr:complete`. The other thirteen stayed `cr:approved`.

**No closure this iteration, and why.** The closure guard requires every linked pull request closed and merged. PR #39 (`iteration/C1` → `main`) is open and reads `CHANGES_REQUESTED`; PRs #12, #13 and #10 (on `iteration/E2`) and #1, #2, #3 (on `iteration/E1`) are open. No approved CR's verification criterion was met since its last checkpoint, and no pull request merged since the C-1 close, so nothing moved to `cr:complete`.

### CR data model — one Issue, its mandatory attributes, its labels, its owner

```plantuml
@startuml
title Change request — the data model of one CR Issue: mandatory attributes, labels, owner

skinparam classAttributeIconSize 0

class "Change Request — one SCM Issue" as CR {
  number : int <<the Issue number — the CR identifier>>
  title : string
  state : open | closed <<the Issue state>>
  originator : string <<who raised it>>
  rootCause : string <<the cause, not the symptom>>
  affectedArtifacts : string <<artifact and section, or file path>>
  affectedUseCases : string <<the UC-NNN it touches>>
  costImpact : string <<tokens and elapsed time; tagged when unmeasured>>
  scheduleImpact : string <<the iteration the work runs in; no projection>>
  verification : string <<what the executor produces>>
}

class "Axis labels" as AXIS {
  severity : blocker | major | minor | trivial <<submitter declares>>
  priority : critical | high | medium | low <<CCB alone assigns>>
  nature : defect | enhancement | new-feature | refactoring
  impact : architectural | local | cross-cutting
}

class "State label" as STATE {
  cr:logged
  cr:approved
  cr:deferred-next-iteration
  cr:rejected
  cr:complete
}

class "Assignment label" as ASSIGN {
  assigned:role-kebab <<the executor — one role>>
}

class "Architect decision label" as ARCH {
  needs-architect-review
  architect:concurs
  architect:rejects
}

class "Issue body" as BODY {
  what the submitter wrote <<never replaced>>
  CCB decision appendix : who decided, when, rationale, owner role
  verification appendix : what closed it
}

CR --> AXIS : carries
CR --> STATE : carries exactly one
CR --> ASSIGN : cr:approved carries exactly one
CR --> ARCH : impact:architectural parks on one
CR --> BODY : carries

note right of AXIS
  Severity and priority are two independent axes:
  severity is the consequence, priority is the urgency.
  The submitter declares severity; the CCB alone assigns priority.
end note
note bottom of ASSIGN
  cr:approved without assigned:role is an illegal state:
  the executor filters by that label and the change is
  invisible to the only role that can implement it.
end note
@enduml
```

All fifteen open CRs carry every mandatory attribute and all four axis labels, each with a cost figure tagged because no time or token figure for a correction has been measured, and a schedule statement that names the iteration the work runs in.

## Impact Analysis
Impact of every open CR against the architecture baseline (Software Architecture Document: COMP-001..COMP-012, INT-001..INT-011, ADR-001..ADR-009; Design Model: CLS-012..CLS-027, TBL-001..TBL-004).

```plantuml
@startuml
title Portal — change requests open against the architecture baseline, Construction iteration 2: CR Issue to affected artifact to affected use case

skinparam componentStyle rectangle

package "Change requests — SCM issues, 15 open" {
  rectangle "Issue #44\nPR #39 refused on build structure;\nthe dead-path pipeline copy\ncritical · local" as I44
  rectangle "Issue #45\nC-2 news increment on no ref —\nno News area, no news page,\nno news test\ncritical · cross-cutting" as I45
  rectangle "Issue #5\nAC-005 client half executes;\nvehicle PR #13 not merged\nhigh · cross-cutting" as I5
  rectangle "Issue #6\nCSV export store-side month read\nunasserted\nhigh · local" as I6
  rectangle "Issue #7\nLDAP wire read executes;\nvehicle PR #12 not merged\nhigh · local" as I7
  rectangle "Issue #8\ncriterion asks for the head of main;\niteration-close PR #39 open\ncritical · cross-cutting" as I8
  rectangle "Issue #15\nthree branches conflict on the\ncomposition root; mechanism residual absent\ncritical · local" as I15
  rectangle "Issue #17\nux_clocking_supersedes, ux_news_item_featured,\nck_audit_subject never fire\nhigh · local" as I17
  rectangle "Issue #18\nintegration suite reports green\nwithout asserting\ncritical · local" as I18
  rectangle "Issue #19\ntrg_clocking_record_guard and\nremaining constraints never fire\nhigh · local" as I19
  rectangle "Issue #20\nbranch name matches no\npublished pattern\nlow · local" as I20
  rectangle "Issue #28\neleven designed boundaries\ncarry no assertion\nhigh · local" as I28
  rectangle "Issue #35\nthree AC-005 client boundaries\nundriven by the script harness\nhigh · local" as I35
  rectangle "Issue #40\nTC-070 Madrid month-boundary\nassertion not driven\nhigh · local" as I40
  rectangle "Issue #41\n401 answer has no\nscript-harness scenario\nmedium · local" as I41
}

package "Affected artifacts" {
  rectangle "github/workflows/ci.yml and github/\non iteration/C1" as A44
  rectangle "COMP-005 News Service (INT-004),\nCOMP-009 Audit Trail (INT-008),\nTBL-002, TBL-004, Pages/News\nand the news test suite" as A45
  rectangle "tests/scripts/clocking-retry.harness.mjs\nand its [Fact] suite" as A12
  rectangle "tests/Portal.Tests/Unit/ClockingPageTests.cs" as A40
  rectangle "COMP-004 Clocking Report Export\nCLS-015, CLS-016, INT-003" as A3
  rectangle "COMP-010 AD Directory Gateway\nCLS-026, INT-009; tests/StandIns" as A4
  rectangle ".github/workflows/ci.yml" as A5
  rectangle "src/Portal.Web/Program.cs\nappsettings.json, Portal.Web.csproj" as A6
  rectangle "tests/Portal.Tests/Integration\nPostgresStoreIntegrationTests.cs" as A7
  rectangle "docs/BRANCHING_STRATEGY.md" as A9
  rectangle "tests/Portal.Tests\nunit suites and integration project" as A11
}

package "Affected use cases, requirements and risks" {
  rectangle "UC-001\nFR-001, AC-005, CON-001, CON-008" as U1
  rectangle "UC-007\nFR-007, CON-006, R001" as U2
  rectangle "UC-009\nFR-009, CON-008, CON-009, CON-021" as U3
  rectangle "UC-002..UC-006\nFR-002..FR-006, CON-003, CON-021" as U9
  rectangle "UC-005, UC-006\nCON-003" as U4
  rectangle "UC-011\nCON-002, SS-12" as U5
  rectangle "UC-008\nCON-005" as U6
  rectangle "UC-010\nFR-010, FR-009" as U8
  rectangle "NFR-003\nNFR-005" as U7
}

I44 --> A44
I45 --> A45
I5 --> A12
I35 --> A12
I41 --> A12
I40 --> A40
I6 --> A3
I7 --> A4
I8 --> A5
I15 --> A6
I17 --> A7
I18 --> A7
I19 --> A7
I20 --> A9
I28 --> A11

A44 --> U1
A44 --> U2
A44 --> U3
A45 --> U9
A45 --> U3
A12 --> U1
A40 --> U1
A3 --> U3
A4 --> U2
A5 --> U1
A5 --> U2
A5 --> U3
A6 --> U1
A6 --> U2
A6 --> U3
A7 --> U1
A7 --> U3
A7 --> U4
A7 --> U5
A7 --> U6
A7 --> U7
A9 --> U3
A11 --> U1
A11 --> U2
A11 --> U3

note bottom of I44
  Issue #44 holds the merge of the iteration-close PR #39, the baseline
  tag and the declared build run at the then-head of main (EC-62, EC-63).
end note
note bottom of I45
  Issue #45 is the whole planned C-2 increment: UC-002..UC-006 have no
  executable behaviour on any ref.
end note
note bottom of I15
  Issue #15 gates #6 and #20 and the mechanism residual the merged
  iteration branch does not carry: the correction service (INT-002),
  the audit writer (INT-008), the HR overview and the category
  assignment path. It also holds the merge of the vehicles that
  carry #5 and #7.
end note
note bottom of I18
  Issue #18 is a precondition on the evidence #17 and #19 produce:
  a run without the store reports green.
end note
note bottom of I28
  Issue #28 carries the eleven cases it names: TC-057 left its list
  when Issue #34 restated it.
end note
@enduml
```

| Issue | Affected artifact (section / path) | Affected use cases and Test Cases | Impact | Cost impact | Schedule impact | Verification that closes it |
|---|---|---|---|---|---|---|
| #44 | `github/workflows/ci.yml` and the `github/` directory on `iteration/C1`; the iteration-close pull request PR #39 | UC-001 (FR-001), UC-007 (FR-007), UC-009 (FR-009) — the increment the pull request carries. EC-62, EC-63 | local — one file at a dead path; no source file, no component boundary, no interface contract, no architectural decision reopened | [ASSUMPTION — requires validation] one file removal from the iteration branch plus the gate re-run; basis — the tree already carries the sole declared pipeline at `.github/workflows/ci.yml` and the branch is CI-green at 766a61b2 (run 50843845889) | EC-62 (merged, baseline tagged) and EC-63 (green run at the then-head of `main`) cannot close while PR #39 is `CHANGES_REQUESTED`; the C-1 baseline cannot be tagged | the Iteration Baseline Review re-verdicts PR #39 APPROVED on a tree that carries no `github/` directory; PR #39 merges and the C-1 baseline is tagged; the declared build runs green at the then-head of `main` |
| #45 | `src/Portal.Api/News` (COMP-005, INT-004); `src/Portal.Api/Audit` (COMP-009, INT-008); `src/Portal.Infrastructure` repositories for TBL-002 `news_item` and TBL-004 `audit_record`; `src/Portal.Web/Pages/News` and the HR news pages; `tests/Portal.Tests` | UC-002 (FR-002), UC-003 (FR-003), UC-004 (FR-004), UC-005 (FR-005), UC-006 (FR-006); CON-003, CON-021, NFR-003, NFR-005. TC-071..TC-073, TC-077..TC-079, TC-082..TC-089, TC-095..TC-103, and TC-035, TC-040, TC-058, TC-072 | cross-cutting — two designed components, their store repositories, the employee and HR web pages and the news test suite; the baseline is not amended | [ASSUMPTION — requires validation] the largest work item of Construction C-2 — two components and their interfaces, two store repositories, the employee and HR news pages and the news suite; basis — the Design Model inventory fixes the components and the C-1 execution measured no comparable build | EC-75 (UC-002..UC-006 implemented, integrated and tested on the head of `main`) and EC-76 (the assertions reach a verdict) cannot be met; five of the eleven declared use cases have no executable behaviour on any ref | UC-002..UC-006 are implemented, integrated and tested on the head of `main` with the increment's build green, and TC-071..TC-073, TC-077..TC-079, TC-082..TC-089, TC-095..TC-103 and TC-035, TC-040, TC-058, TC-072 carry an executed verdict at that head |
| #40 | `tests/Portal.Tests/Unit/ClockingPageTests.cs` | UC-001 (FR-001, CON-008). TC-070 | local — one assertion in an existing unit suite; no production code, no component boundary | [ASSUMPTION — requires validation] one assertion at an injected boundary clock; basis — the suite and its injected clock already run on CI at run 50816295162 | TC-070 stays Partial until the boundary assertion lands | TC-070 carries its boundary assertion executing in the CI run at the ref and reaches a verdict its own criterion decides |
| #41 | `tests/scripts/clocking-retry.harness.mjs`; `tests/Portal.Tests/Script/ClockingRetryScriptHarnessTests.cs` | UC-001 (FR-001, NFR-004, NFR-005, AC-005). TC-069 | local — one harness scenario and one `[Fact]`; the harness already provides the stub DOM, localStorage, fetch and virtual clock | [ASSUMPTION — requires validation] one scenario and one `[Fact]`; basis — the harness and its suite execute on CI at run 50816295162 with Node 22 provisioned | TC-069 cannot reach Pass on its own criterion until the scenario exists | TC-069 carries its 401 harness scenario executing in the CI run at the ref and reaches a verdict its own criterion decides |
| #35 | `tests/scripts/clocking-retry.harness.mjs`; `tests/Portal.Tests/Script/ClockingRetryScriptHarnessTests.cs` | UC-001 (FR-001, AC-005, NFR-004, CON-002), UC-009 (FR-009, CON-008). TC-047, TC-067, TC-068 | local — three assertions in the existing script-harness suite | [ASSUMPTION — requires validation] three harness scenarios and their `[Fact]`s; basis — the harness runs on CI at run 50816295162 | TC-047 stays Partial and TC-067 and TC-068 stay Blocked until the scenarios land | each of the three cases carries its assertion executing in the CI run at the ref and reaches a verdict its own criterion decides |
| #28 | `tests/Portal.Tests` — unit suites and the integration project; no production code implied | UC-001 (FR-001, CON-001, AC-005), UC-007 (FR-007, NFR-008, NFR-009), UC-009 (FR-009, CON-008). TC-011, TC-013, TC-019, TC-041, TC-042, TC-045, TC-046, TC-049, TC-051, TC-052, TC-053 | local — assertions in the existing test projects | [ASSUMPTION — requires validation] assertions in the existing unit suites and integration project; basis — the projects and the CI run exist | eleven named cases cannot reach Pass until the assertions land; TC-057 left this criterion — Issue #34 restated it | each of the eleven cases carries its assertion executing in the CI run at the ref and reaches a verdict its criterion decides |
| #15 | `src/Portal.Web/Program.cs`, `appsettings.json`, `Portal.Web.csproj` on the three head branches (PRs #10, #12, #13); the correction service, audit writer, HR overview and category path they carry | UC-001 (FR-001, AC-005), UC-007 (FR-007, R001), UC-009 (FR-009). TC-009, TC-010, TC-026, TC-031, TC-036, TC-038, TC-039, TC-055, TC-064, TC-066 | local — the rebase over one composition root and the mechanism residual the merged iteration branch does not carry | [ASSUMPTION — requires validation] the rebase of three branches plus the module union; basis — three branches, one shared file each | the correction service, the audit writer and the HR overview stay absent from the ref until the three merge; gates #5, #6, #7 and #20 | PRs #10, #12 and #13 merge and the iteration branch is CI-green with the four modules registered together |
| #8 | `.github/workflows/ci.yml` — the Integrator's path (Development Case, Tool references) | UC-001 (AC-005), UC-007 (R001), UC-009 (FR-009). TC-002, TC-014, TC-033 | cross-cutting — the pipeline every mechanism Test Case runs on; CON-015 permits it | [ASSUMPTION — requires validation] the remaining half of one workflow file; basis — the PostgreSQL 18 service, the migration step and Node 22 are on the workflow | the criterion as worded asks for a green run at the then-head of `main`, which the C-1 increment has not reached (PR #39 open) | a green run at the then-head of `main` in which a store constraint fires and a gateway binds to the stand-in directory |
| #18 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` | UC-001 (FR-001, AC-005, CON-001); every Test Case whose evidence depends on the store firing a constraint — TC-002(a), TC-033, TC-037 | local — one test class; no production code, no schema | [ASSUMPTION — requires validation] a precondition assertion in every `[Fact]` of one class; basis — one file, no new infrastructure | the store evidence the gate reads is sound only if a run without the store fails | a run with PORTAL_TEST_POSTGRES unset fails; a run with it set executes the store assertions and reports them as executed |
| #17 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs`; constraints of `deploy/sql/0001_baseline.sql` (TBL-001..TBL-004, audit_record) | UC-001 (CON-001), UC-005 / UC-006 (CON-003), UC-011 (CON-002, SS-12); NFR-003, R013. TC-034, TC-035, TC-040, TC-058 to TC-065 | local — assertions against a store the CI already provisions (#8); ADR-004 holds | [ASSUMPTION — requires validation] assertion methods in one integration test class; basis — the integration project runs on the CI that provisions postgres:18 | CON-003's one-featured rule, SS-12's single-supersession rule and NFR-003's audit subject stay unproven at the store | TC-034, TC-035 and TC-040 reach Pass on a run at the iteration head |
| #19 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs`; `deploy/sql/0001_baseline.sql` (trigger, CHECKs, FKs, audit_record grant) | UC-001 (FR-001, CON-001, CON-008), UC-009 (FR-009, CON-021), UC-008 (CON-005); NFR-003. TC-006, TC-007, TC-008, TC-037 | local — assertions in one integration test class; ADR-004 holds | [ASSUMPTION — requires validation] assertion methods in one integration test class; basis — the integration project runs on the CI that provisions postgres:18 (#8) | the store-side half of the day rule and the closed-list constraints stay unexercised | TC-006, TC-007, TC-008 and TC-037 reach Pass on a run at the iteration head |
| #5 | `src/Portal.Web/wwwroot/js/clocking-retry.js` (CLS-011, COMP-001); `tests/scripts/clocking-retry.harness.mjs`; PR #13 head | UC-001 (FR-001, AC-005, CON-012, R006). TC-001, TC-003, TC-048, TC-050 | cross-cutting — the page script and its harness; ADR-005, SS-08 hold | [ASSUMPTION — requires validation] the merge of an existing branch; basis — the harness and its `[Fact]`s execute at run 50816295162 | the evidence clause is satisfied at the merged iteration branch; what is not met is the merge of its vehicle PR #13 | the script and its harness are on the mainline and every linked pull request is closed and merged |
| #7 | COMP-010 AD Directory Gateway — CLS-026, INT-009; the stand-in directory the gateway binds to; PR #12 head | UC-007 (FR-007, CON-006, CON-017, R001). TC-014, TC-015 | local — the merge of an existing branch; SS-09, ADR-003 hold | [ASSUMPTION — requires validation] the merge of an existing branch; basis — the wire suite executes at run 50816295162 | the read executes over TCP at the merged iteration branch; what is not met is the merge of its vehicle PR #12 | the gateway reads a stand-in directory on the mainline and every linked pull request is closed and merged |
| #6 | `src/Portal.Api` Export area — COMP-004: CLS-015, CLS-016, INT-003; the store-side month read behind `ExportMonthAsync` | UC-009 (FR-009, CON-008, CON-009). TC-028, TC-053, TC-064 | local — one component's store-side read; ADR-008 isolates the contract in COMP-004 as designed | [ASSUMPTION — requires validation] an assertion over `NpgsqlClockingRepository`'s month window; basis — the exporter and its contract tests execute at run 50816295162 | the Madrid month window is asserted over a fixture repository only; TC-028 stays Partial and TC-053 and TC-064 stay Blocked | the CSV contract Test Cases execute on a run at the iteration head — the month window read against PostgreSQL 18, the DST day and the two-deep chain included |
| #20 | `docs/BRANCHING_STRATEGY.md` — Branch naming conventions (Configuration Manager's document) | UC-009 (FR-009) — the branch carries PR #10's change | local — one branch name; no code, no design artifact, no baseline | [ASSUMPTION — requires validation] a branch reissue folded into the rebase #15 already requires; basis — no separate handoff | none — the violation holds no merge, no baseline and no exit criterion | the reissued branch name matches a pattern published in `docs/BRANCHING_STRATEGY.md`, and PR #10 is opened from it onto the iteration branch |

**No architectural CR.** None of the fifteen open CRs is `impact:architectural`; the Software Architecture Document and the Design Model are not amended by any of them. #45 builds COMP-005 and COMP-009 to the inventory the Design Model already declares and to rules the declared contract already fixes (CON-003, CON-021, NFR-003, NFR-005). Cost figures are tagged because no time or token figure for a correction has been measured; the basis named is the artifact count, not an hours estimate.
## Decisions and Status
### CCB decisions taken

| Issue | Disposition | Basis | Priority rationale |
|---|---|---|---|
| #44 | Approved — executor Implementer, 2026-12-21 | PR #39 refused on build structure: the dead-path `github/workflows/ci.yml` reads an emptied file because the SCM tool surface expresses no deletion; the one remediation the review accepts is the removal | critical: holds the release — PR #39, the C-1 baseline tag and the head-of-`main` build run are held behind the merge |
| #45 | Approved — executor Implementer, 2026-12-21 | the Construction C-2 increment is on no ref — no `News` area, no news page, no news suite; five declared use cases have no executable behaviour | critical: the whole planned C-2 increment is absent and no other work this iteration closes the milestone |
| #40 | Approved — executor Tester, 2026-12-21 | TC-070's Madrid month-boundary assertion is not driven — the page's month resolution is exercised at a mid-month instant only and the `(year, month)` pair is never read | high: holds the phase release; a regression to the UTC month would ship green |
| #41 | Approved — executor Tester, 2026-12-21 | the 401 answer on the clocking POST has no script-harness scenario — TC-069's client half asserted only by the 4xx class a 409 exercises | medium: normal; the failure class is retired at both ends and the remedy rides the harness file Issue #35 orders |
| #35 | Approved — executor Tester, 2026-12-21 | three AC-005 client boundaries the script harness does not drive — a 401 session expiry inside the hold, a held press under the next employee's session, a client timestamp away from the server's clock | high: holds the phase release; a defect on any of the three would ship green |
| #34 | Closed `cr:complete`, 2026-12-21 | TC-057 restated to the declared UC-009 A8 refusal and reaching Pass at CI run 50816295162 — the absent month is refused inline, no month preselected | — |
| #28 | Approved — executor Tester, 2026-12-20 | designed boundaries carry no executed assertion at the composed candidate ref — some no verdict, some an unexercised remainder | high: holds the phase release; a designed boundary with no assertion cannot fail |
| #15 | Approved — executor Implementer, 2026-12-20 | three branches rewrite one composition root; productive code, no design change | critical: the branches cannot merge; holds the merge of the vehicles of #5 and #7 and gates #6 and #20 |
| #18 | Approved — executor Tester, 2026-12-20 | a silent return turns a green build into evidence-free success | critical: the store evidence the gate reads is sound only if a run without the store fails |
| #17 | Approved — executor Tester, 2026-12-20 | constraints of 0001_baseline.sql read as SQL text only; no insert fires them | high: three store invariants unproven |
| #19 | Approved — executor Tester, 2026-12-20 | only two unique indexes and the privilege trio asserted; trigger, CHECKs, FKs never fire | high: CON-001's day rule unproven at the store |
| #20 | Approved — executor Implementer, 2026-12-20 | the branch matches neither published pattern in `docs/BRANCHING_STRATEGY.md` | low: non-blocking; reissued in the Issue #15 rebase |
| #26 | Closed `cr:complete`, 2026-12-21 | the four modules composed over one composition root on the merged iteration branch; PR #24 merged | — |
| #27 | Closed `cr:complete`, 2026-12-21 | the report page refuses every malformed month reference inline — TC-056 Pass at CI run 50773104620 | — |
| #4 | Closed `cr:complete`, 2026-12-20 | the migration applies on a fresh PostgreSQL 18 and the two unique indexes fire | — |

**Priority is the CCB's alone; severity stayed as the submitter declared it in every case.** No CR was deferred and none rejected this iteration: #44 holds the iteration-close merge and its remediation is a single file removal; #45 is the iteration's own declared increment and deferring it would cut declared scope (CON-016). #40 holds a boundary a designed case cannot fail at; #41 rides the harness file #35 already orders; #28 carries the eleven boundaries that still lack an assertion; #15 and #18 gate the evidence the milestone reads; #17 and #19 hold the store invariants unproven; #20 rides the rebase #15 already orders.

**No architect gate was exercised.** No open CR carries `impact:architectural`, so none was parked with `needs-architect-review`. #44's remediation is the removal the Software Architect's Iteration Baseline Review already names — the CCB orders the change, it does not re-decide the technical verdict. #45 builds to the inventory the Design Model declares; its rules are fixed by the declared contract.

**Triage of the non-CR issues.** #9, #14, #21, #22, #23, #25, #29, #30, #31, #32, #38, #42 and #43 are self-audit process-defect records; they are not change requests and carry no CR label. No CR was minted from them. #44 was not a self-audit record but the Integrator's integration-blocker record: it was promoted to the CR registry under the `change-request` label in the same series as Issue #15 and dispositioned above.

### CCB review workflow

```plantuml
@startuml
title CCB review workflow — from a logged change request to a disposition

start
:Change Control Manager lists the open CRs of the SCM issue tracker;

while (an open CR is not yet dispositioned?) is (yes)
  :Read the CR Issue — body and labels;
  if (the Issue is a CR in state cr:logged?) then (yes)
    :Impact analysis against the architecture baseline —
affected artifacts, affected use cases, cost impact, schedule impact;
    :Apply the four axis labels — priority, severity, nature, impact;
    if (impact:architectural and no architect decision recorded?) then (yes)
      :Add needs-architect-review — do not approve yet;
    else (gate cleared)
      :Name the executor from the Development Case ownership map
of the artifact the CR targets;
      if (an executor is derivable?) then (yes)
        :Approve — cr:approved + assigned:<role-kebab>, minus cr:logged;
        :Append the CCB decision and the owner role to the Issue body;
      else (no)
        :cr:deferred-next-iteration, with the reason;
      endif
    endif
  else (no)
    :No change control action on this Issue;
  endif
endwhile (no)

:Close each approved CR whose implementation is verified —
every linked PR closed and merged, and the criterion its Issue names met;
stop
@enduml
```

### Open change requests — owner role and change required

| Issue | Artifact § section | Owner role | Change required |
|---|---|---|---|
| #44 | `github/workflows/ci.yml` and the `github/` directory on `iteration/C1`; PR #39 | Implementer | Remove the dead-path `github/workflows/ci.yml` and its `github/` directory from `iteration/C1` — the one remediation the Iteration Baseline Review names. Keep `.github/workflows/ci.yml` as the one pipeline definition; touch no source file of the increment. Where the SCM tool surface creates a blob per file entry and rejects a null entry, record the refusal on the Issue and do not hand-merge or close a `CHANGES_REQUESTED` pull request to clear the way. The Integrator re-runs the Iteration Baseline Review, merges and tags the C-1 baseline, and runs the declared build at the then-head |
| #45 | COMP-005 News Service (INT-004), COMP-009 Audit Trail (INT-008) in `src/Portal.Api`; TBL-002 `news_item` and TBL-004 `audit_record` repositories in `src/Portal.Infrastructure`; the employee news view and the HR news pages in `src/Portal.Web/Pages`; the news suite under `tests/Portal.Tests` | Implementer | Build the Construction C-2 increment on a branch of its own — UC-002..UC-006 to the declared contract: the closed news-category list of CON-021, the at-most-one-featured invariant of CON-003 (manual flag only, no automatic promotion), the audit row per publish, edit and unpublish of NFR-003, and the HR-only authorization of NFR-005. Verification: UC-002..UC-006 implemented, integrated and tested on the head of `main` with the news-family Test Cases reaching an executed verdict there |
| #15 | `src/Portal.Web/Program.cs`, `appsettings.json`, `Portal.Web.csproj` on PRs #10, #12, #13; the mechanism residual the merged branch lacks | Implementer | Rebase the three head branches onto the current iteration head so they compose over the composition root the merged branch now carries — no branch rewrites `Program.cs`. The branches carry the correction service (INT-002), the audit writer (INT-008), the HR overview and the category assignment path, which the ref does not carry, and their merge releases #5 and #7. PR #10's branch is reissued under a conforming name in the same rebase (Issue #20) |
| #40 | `tests/Portal.Tests/Unit/ClockingPageTests.cs` | Tester | One assertion at the injected clock 2026-06-30T22:30:00Z reading the `(year, month)` pair the page passes to INT-001 `CurrentMonthHistoryAsync` (2026, 7 — the Europe/Madrid month) and the rendered 2026-07-01 history row. No production code change implied |
| #41 | `tests/scripts/clocking-retry.harness.mjs`; `tests/Portal.Tests/Script/ClockingRetryScriptHarnessTests.cs` | Tester | One further harness scenario answering a 401 and one `[Fact]` reading it — the 4xx class terminal, pending press cleared, zero timers, no retry, no report-to-HR notice. Same file as #35 |
| #35 | `tests/scripts/clocking-retry.harness.mjs`; `tests/Portal.Tests/Script/ClockingRetryScriptHarnessTests.cs` | Tester | Three further harness scenarios and their `[Fact]`s: TC-047 a session expiring at 120 s of the hold with the retry at 125 s refused (zero rows for K1, queue cleared, no confirmation); TC-067 `a.gomez` presses, the session ends with the hold open, `l.ruiz` signs in on the same browser inside the window (zero rows for `l.ruiz`); TC-068 a client timestamp 3 h ahead of the receipt and one on the previous calendar day (`pressed_at_utc` equals the sent instant, `calendar_date` its Europe/Madrid date) |
| #17 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` | Tester | Assertions that make ux_clocking_supersedes (TC-034), ux_news_item_featured and trg_news_item_featured_clear (TC-035) and ck_audit_subject with ck_audit_clocking_carries_value_and_reason (TC-040) fire on the live PostgreSQL 18 |
| #19 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` | Tester | Assertions that fire trg_clocking_record_guard in its three branches (TC-006, TC-008), ck_clocking_kind and ck_clocking_key_matches_origin (TC-007), the two closed-list CHECKs, fk_clocking_supersedes and fk_audit_news_item, and the audit_record privilege half (TC-037) |
| #28 | `tests/Portal.Tests` — unit suites and integration project | Tester | The assertion each of the eleven cases it carries needs to reach its verdict: TC-053 DST transitions, TC-011 and TC-049 the open prior day, TC-013 the returned set compared to the expected set, TC-019(b) a directory attribute changed between two reads, TC-041/042/045 contrast, focus, target size, keyboard, UI language and actor names and the routes that must not exist, TC-046 the one-script assertion over every page, TC-052 quote-in-name and CSV-reader round-trip, TC-051 a metacharacter search over the wire |
| #18 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` | Tester | Replace the silent `return` when PORTAL_TEST_POSTGRES is absent with an explicit failure (or a runner-reported skip), so a run states whether the store assertions ran |
| #6 | COMP-004 Clocking Report Export — CLS-015, CLS-016, INT-003; the store-side month read | Implementer | The CSV contract executes; what remains is the store-side half: `NpgsqlClockingRepository`'s Europe/Madrid month window asserted against PostgreSQL 18 (TC-028), with TC-053 and TC-064 reaching a verdict. The vehicle is PR #10 (Issue #15) |
| #5 | `src/Portal.Web/wwwroot/js/clocking-retry.js`; `tests/scripts/clocking-retry.harness.mjs` — PR #13 head | Tester | The executed evidence is satisfied at run 50816295162 (TC-001, TC-003, TC-048, TC-050 Pass). What remains is the merge of PR #13, which Issue #15 holds: the script and its harness must be on the mainline with every linked pull request closed and merged before this CR closes |
| #7 | COMP-010 AD Directory Gateway — CLS-026, INT-009 — PR #12 head | Tester | The wire read is satisfied at run 50816295162 (TC-014, TC-015 Pass — the gateway binds over TCP, the empty-attribute entry returns empty). What remains is the merge of PR #12, which Issue #15 holds |
| #8 | `.github/workflows/ci.yml` (Development Case, Tool references) | Integrator | The workflow carries the PostgreSQL 18 service, the migration-apply step and Node 22; the stand-in directory is started in-process on loopback by the suite. The criterion as worded requires a green run at the then-head of `main` in which a store constraint fires and a gateway binds — the C-1 increment is not merged to `main` yet (PR #39 open, Issue #44) |
| #20 | `docs/BRANCHING_STRATEGY.md` — Branch naming conventions | Implementer | Reissue feature/E2-uc009-clocking-report-export under a name conforming to a published pattern at the Issue #15 rebase — never renamed in place; the Configuration Manager's stage states which pattern |

### Closure — verification guard applied

Read live this turn: 13 pull requests — #39 (`iteration/C1` → `main`) open; #37, #36, #33, #24, #16 and #11 closed; #13, #12 and #10 open on `iteration/E2`; #3, #2 and #1 open on `iteration/E1`.

| Issue | Open linked PR | Merged PR | Outcome |
|---|---|---|---|
| #44, #45 | none (#44 holds the merge of #39) | no | left open — approved this turn; the work is the executor's next turn |
| #15, #8 | #39 open, #12/#13/#10 open | no | left open — verification criterion not met |
| #20, #6 | #10 open | no | left open — verification criterion not met |
| #5 | #13 open | no | left open — the evidence clause is satisfied at run 50816295162; the guard refuses closure while a linked pull request is open |
| #7 | #12 open | no | left open — the evidence clause is satisfied at run 50816295162; the guard refuses closure while a linked pull request is open |
| #17, #18, #19, #28, #35, #40, #41 | none | no | left open — the work is the executor's next turn |

**No CR was closed, deferred or rejected this iteration.** The guard requires every linked pull request closed and merged, and the verification criterion each Issue names met: PR #39 is open with review state `CHANGES_REQUESTED`, PRs #12, #13 and #10 stand open on `iteration/E2`, and PRs #1, #2 and #3 stand open on `iteration/E1`. No pull request merged since the Construction C-1 close and no verification criterion has been met since its last checkpoint. An executed result on a candidate ref is not a merge onto the mainline.

**The stale-vehicle closures #5 and #7 wait on.** Their evidence clause is satisfied and is not re-opened. What stands between each and `cr:complete` is the closure guard reading their open linked pull requests (#13, #12) — the same six stale vehicles the review ledger's Implementation Model#F2 orders the branch owners to close without merging.

