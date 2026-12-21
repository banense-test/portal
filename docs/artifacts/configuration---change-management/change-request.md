## Document Control
- Phase: Elaboration
- Status: Draft — Elaboration iteration 4
- Milestone Target: Lifecycle Architecture (LCA)
## Change Request Log
The CR registry **is** the SCM issue tracker: one change request is one Issue from `cr:logged` to `cr:complete`. The Issue's labels are its live state; its body carries the submitter's record and every CCB decision appended to it. No second ledger exists.

**Registry as read from the issue tracker, 2026-12-21.**

| Issue | Title | State label | Severity | Priority | Nature | Impact | Owner role | Raised |
|---|---|---|---|---|---|---|---|---|
| #15 | Integration blocked: PRs #12, #13, #10 refused with merge conflicts on the composition root (src/Portal.Web/Program.cs) | cr:approved | blocker | critical | defect | local | Implementer | 2026-12-20 |
| #8 | CI pipeline provisions no PostgreSQL 18 and no stand-in directory | cr:approved | major | critical | defect | cross-cutting | Integrator | 2026-12-20 |
| #18 | PostgresStoreIntegrationTests returns without asserting when PORTAL_TEST_POSTGRES is absent — a run without the store reports green | cr:approved | major | critical | defect | local | Tester | 2026-12-20 |
| #6 | CSV export (UC-009, FR-009) — the store-side month read is unasserted on any ref | cr:approved | major | high | defect | local | Implementer | 2026-12-20 |
| #17 | three baseline constraints never fire — ux_clocking_supersedes, ux_news_item_featured and ck_audit_subject asserted as SQL text only | cr:approved | major | high | defect | local | Tester | 2026-12-20 |
| #19 | trg_clocking_record_guard and the remaining baseline constraints never fire — the day rule is proven in C# only, not at the store | cr:approved | major | high | defect | local | Tester | 2026-12-20 |
| #28 | Twelve designed Test Case boundaries carry no assertion at the composed candidate ref | cr:approved | major | high | defect | local | Tester | 2026-12-20 |
| #35 | Three AC-005 client boundaries the script harness does not drive — TC-047, TC-067, TC-068 | cr:approved | major | high | defect | local | Tester | 2026-12-21 |
| #34 | TC-057's designed expectation is superseded by UC-009 A8 — the HR report page refuses an absent month inline and carries no default month | cr:approved | minor | medium | defect | local | Test Designer | 2026-12-21 |
| #20 | Naming violation: branch feature/E2-uc009-clocking-report-export matches no published branch pattern | cr:approved | minor | low | defect | local | Implementer | 2026-12-20 |

**Closed this registry.** Five CRs reached `cr:complete`. Issue #4 (`0001_baseline.sql` aborts on a fresh PostgreSQL 18) closed at the Elaboration E-2 close. Issues #5, #7, #26 and #27 closed this iteration on the verification their own criteria name, read at CI run 50773104620 on the merged iteration branch `iteration/E3` at a67c82ca.

**Not change requests.** Issues #9, #14, #21, #22, #23, #25, #29, #30, #31 and #32 are self-audit process-defect records; they stay in their own ledger and carry no CR label. No CR was minted from them.

**None carries `needs-architect-review`.** No open CR is `impact:architectural`: each corrects code, test code or a branch name against the design the Software Architecture Document and the Design Model already fix, so no component boundary, interface contract or architectural decision is reopened.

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
Approved --> Complete : implementation verified — artifact read corrected, or every linked PR closed and merged
Rejected --> [*]
Complete --> [*]

note right of Approved
  Illegal state: cr:approved without assigned:<role-kebab>.
  The executor filters by that label, so approved work without
  it is invisible to the only role that can implement it.
end note
note bottom of Complete
  The Issue is closed with the verification cited in its body.
  Never closed on an open linked pull request.
end note
@enduml
```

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

### Metrics — computed from the issue registry by label filter

Computed on demand via the issue tracker; no metrics document is kept.

| Measure | Value | Label filter that produces it |
|---|---|---|
| Open CRs | 10 | `change-request` + state open |
| CRs in `cr:logged` | 0 | every open CR carries a disposition |
| CRs in `cr:approved` | 10 | `cr:approved` |
| CRs `cr:deferred-next-iteration` | 0 | none deferred |
| CRs `cr:rejected` | 0 | none rejected |
| CRs completed | 5 (#4, #5, #7, #26, #27) | `cr:complete` |
| Approved without an executor (illegal state) | 0 | `cr:approved` minus `assigned:*` |
| Parked for the Architect | 0 | `needs-architect-review` |
| By severity | blocker 1 (#15); major 7 (#6, #8, #17, #18, #19, #28, #35); minor 2 (#20, #34) | `severity:*` |
| By priority | critical 3 (#8, #15, #18); high 5 (#6, #17, #19, #28, #35); medium 1 (#34); low 1 (#20) | `priority:*` |
| By nature | defect 10 | `nature:defect` |
| By impact | local 9 (#6, #15, #17, #18, #19, #20, #28, #34, #35); cross-cutting 1 (#8); architectural 0 | `impact:*` |
| By owner role | Tester 5 (#17, #18, #19, #28, #35); Implementer 3 (#6, #15, #20); Integrator 1 (#8); Test Designer 1 (#34) | `assigned:*` |
| Aging | none older than the iteration; every open CR was logged, triaged and dispositioned 2026-12-20 or 2026-12-21 | age of open `cr:approved` issues |

**Trend.** The registry held twelve open CRs and one closed at the Elaboration E-3 close; this iteration adds two (#34 the stale TC-057 expectation, #35 the three AC-005 client boundaries) and closes four (#5, #7, #26, #27) on the verification their own criteria name, leaving ten open and five complete — the first net fall in the open count. Every open CR carries an executor; none waits in `cr:logged` and none is approved without an `assigned:<role-kebab>` label. Blocking relationships among the open CRs: Issue #15 gates #6, #20 and the residual of the mechanisms the merged branch does not carry (the correction service, the audit writer, the HR overview, the category assignment path); Issue #18 is the precondition on the evidence #17 and #19 produce; Issue #28 and Issue #35 are the rework orders for the designed boundaries the E-4 execution could not assert; Issue #34 is a case-design restatement only and holds nothing.

**The closure this iteration is the first.** Four CRs left the open count because the evidence each criterion named now exists at a run: the Node script harness executing the page script (#5), the LDAP read bound over TCP to the stand-in directory (#7), the four modules composed over one composition root on the merged iteration branch (#26), and the report page's inline refusal of every malformed month reference (#27). The remaining ten wait on work no iteration of this phase has yet produced.

## Impact Analysis
Impact of every open CR against the architecture baseline (Software Architecture Document: COMP-001..COMP-012, INT-001..INT-011, ADR-001..ADR-009; Design Model: CLS-012..CLS-027, TBL-001..TBL-004).

```plantuml
@startuml
title Change requests open against the architecture baseline — impact map: CR Issue to affected artifact to affected use case

skinparam componentStyle rectangle

package "Change requests — SCM issues" {
  rectangle "Issue #5\nAC-005 retry not executed\npriority:high · impact:cross-cutting" as I5
  rectangle "Issue #6\nCSV export not implemented\npriority:high · impact:local" as I6
  rectangle "Issue #7\nLDAP gateway never binds\npriority:high · impact:local" as I7
  rectangle "Issue #8\nCI provisions no PostgreSQL 18\nno stand-in directory\npriority:critical · impact:cross-cutting" as I8
  rectangle "Issue #15\nthree branches conflict on\nthe composition root\npriority:critical · impact:local" as I15
  rectangle "Issue #17\nux_clocking_supersedes,\nux_news_item_featured, ck_audit_subject\nnever fire\npriority:high · impact:local" as I17
  rectangle "Issue #18\nintegration suite reports green\nwithout asserting\npriority:critical · impact:local" as I18
  rectangle "Issue #19\ntrg_clocking_record_guard and\nremaining constraints never fire\npriority:high · impact:local" as I19
  rectangle "Issue #20\nbranch name matches no\npublished pattern\npriority:low · impact:local" as I20
  rectangle "Issue #26\niteration/E3 carries no commit —\nPR #24 CHANGES_REQUESTED\npriority:critical · impact:local" as I26
  rectangle "Issue #27\nHR report page defaults a\nmalformed month\npriority:high · impact:local" as I27
  rectangle "Issue #28\ntwelve designed boundaries\ncarry no assertion\npriority:high · impact:local" as I28
}

package "Affected artifacts" {
  rectangle "src/Portal.Web/wwwroot/js\nclocking-retry.js — CLS-011" as A2
  rectangle "COMP-004 Clocking Report Export\nCLS-015, CLS-016, INT-003" as A3
  rectangle "COMP-010 AD Directory Gateway\nCLS-026, INT-009; tests/StandIns" as A4
  rectangle ".github/workflows/ci.yml" as A5
  rectangle "src/Portal.Web/Program.cs\nappsettings.json, Portal.Web.csproj" as A6
  rectangle "tests/Portal.Tests/Integration\nPostgresStoreIntegrationTests.cs" as A7
  rectangle "deploy/sql/0001_baseline.sql\ntrigger, CHECKs, FKs, grants" as A8
  rectangle "docs/BRANCHING_STRATEGY.md\nbranch naming patterns" as A9
  rectangle "Pages/HrClocking/Report.cshtml.cs\nCLS-007 — the month guard" as A10
  rectangle "tests/Portal.Tests\nunit suites and integration project" as A11
}

package "Affected use cases, requirements and risks" {
  rectangle "UC-001\nFR-001, AC-005, CON-001, CON-008" as U1
  rectangle "UC-007\nFR-007, CON-006, R001" as U2
  rectangle "UC-009\nFR-009, CON-008, CON-009, CON-021" as U3
  rectangle "UC-005, UC-006\nCON-003" as U4
  rectangle "UC-011\nCON-002, SS-12" as U5
  rectangle "UC-008\nCON-005" as U6
  rectangle "NFR-003\nR013" as U7
}

I5 --> A2
I6 --> A3
I7 --> A4
I8 --> A5
I15 --> A6
I17 --> A7
I18 --> A7
I19 --> A7
I20 --> A9
I26 --> A6
I27 --> A10
I28 --> A11

A2 --> U1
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
A8 --> U1
A8 --> U4
A8 --> U5
A8 --> U3
A9 --> U3
A10 --> U3
A11 --> U1
A11 --> U2
A11 --> U3

note bottom of I15
  Issue #15 gates #6 and #7 and the R006 mechanism vehicle of #5:
  PRs #10, #12 and #13 cannot merge onto iteration/E2 until the
  three branches compose over one composition root.
end note
note bottom of I18
  Issue #18 is a precondition on the evidence #17 and #19 produce:
  without it a run without the store reports green.
end note
note bottom of I26
  Issue #26 precedes the #15 rebase: PR #24 closes
  Implementation Model#F7 on iteration/E3, then the three
  mechanism branches compose over the same composition root.
end note
@enduml
```

| Issue | Affected artifact (section / path) | Affected use cases and Test Cases | Impact | Cost impact | Schedule impact | Verification that closes it |
|---|---|---|---|---|---|---|
| #26 | `src/Portal.Web/Program.cs` and the `src/Portal.Web/Composition/` module that should hold the `/api/clocking/press` mapping (PR #24 head) | UC-001 (FR-001, AC-005), UC-007 (FR-007, R001), UC-009 (FR-009) | local — one composition root and its module; SAD § Implementation View — Composition root already fixes the rule | [ASSUMPTION — requires validation] one PR rework on an existing branch; basis — PR #24 and its CI run exist | `iteration/E3` carries no commit and the Architecture Build cannot run at the then-head until PR #24 merges; EC-30, EC-41, EC-42 | PR #24 APPROVED and merged into `iteration/E3`; the post-merge CI run green; the iteration-close pull request `iteration/E3` → `main` exists |
| #27 | `src/Portal.Web/Pages/HrClocking/Report.cshtml.cs` (CLS-007 `DefaultMonth()`); `tests/Portal.Tests/Unit/ClockingReportExporterTests.cs` | UC-009 (FR-009, CON-008). TC-056 | local — one page's month guard and its four tests; Design Model UC-009 A8 decides the wording | [ASSUMPTION — requires validation] one guard method and four test assertions; basis — one page file and one unit test file | TC-056 cannot pass and the refusal path stays unperformed; a payroll input CSV is produced for an unrequested month | TC-056 reaches Pass at the ref — all four malformed pairs render the inline refusal, no exporter or repository call |
| #28 | `tests/Portal.Tests` — unit suites and the integration project; no production code implied | UC-001 (FR-001, CON-001, AC-005), UC-007 (FR-007, NFR-008, NFR-009), UC-009 (FR-009, CON-008). TC-011, TC-013, TC-019, TC-041, TC-042, TC-045, TC-046, TC-049, TC-051, TC-052, TC-053, TC-057 | local — assertions in the existing test projects | [ASSUMPTION — requires validation] assertions in the existing unit suites and integration project; basis — the projects and the CI run exist | six designed cases cannot reach a verdict and six more cannot reach Pass; EC-42's executed results read them | each of the twelve cases carries its assertion executing in the CI run at the ref and reaches a verdict its criterion decides |
| #15 | `src/Portal.Web/Program.cs`, `appsettings.json`, `Portal.Web.csproj` on the three head branches (PRs #10, #12, #13) | UC-001 (FR-001, AC-005), UC-007 (FR-007, R001), UC-009 (FR-009). TC-001, TC-003, TC-014, TC-015, TC-019, TC-020..TC-032 | local — three branch rebases over one composition root; no design artifact changes | [ASSUMPTION — requires validation] three branch rebases plus the union registration of four modules; basis — three branches, one shared file each | EC-30 and EC-31's results for UC-007, the client half of UC-001 and UC-009 cannot be produced until the three merge; gates #6, #7 and the R006 vehicle of #5 | PRs #10, #12 and #13 merge onto iteration/E2 and the iteration branch is CI-green with the four modules registered together |
| #8 | `.github/workflows/ci.yml` — the Integrator's path (Development Case, Tool references) | UC-001 (AC-005), UC-007 (R001), UC-009 (FR-009). TC-002, TC-014, TC-033 | cross-cutting — the pipeline every mechanism Test Case runs on; CON-015 permits it | [ASSUMPTION — requires validation] a services block plus the migration-apply step in one workflow file; basis — no application code | the store half is evidenced on iteration/E2; the directory half waits on the merge of PR #12 | a green run at the then-head of `main` in which a store constraint fires and a gateway binds to the stand-in directory |
| #18 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` | UC-001 (FR-001, AC-005, CON-001); every Test Case whose evidence depends on the store firing a constraint — TC-002(a), TC-033, TC-037 | local — one test class; no production code, no schema | [ASSUMPTION — requires validation] a precondition assertion in every `[Fact]` of one class; basis — one file, no new infrastructure | the store evidence the gate reads is sound only if a run without the store fails | a run with PORTAL_TEST_POSTGRES unset fails; a run with it set executes the store assertions and reports them as executed |
| #17 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs`; constraints of `deploy/sql/0001_baseline.sql` (TBL-001..TBL-004, audit_record) | UC-001 (CON-001), UC-005 / UC-006 (CON-003), UC-011 (CON-002, SS-12); NFR-003, R013. TC-034, TC-035, TC-040 | local — assertions against a store the CI already provisions (#8); ADR-004 holds | [ASSUMPTION — requires validation] assertion methods in one integration test class; basis — the integration project runs on the CI that provisions postgres:18 | CON-003's one-featured rule, SS-12's single-supersession rule and NFR-003's audit subject stay unproven at the store until the assertions land | TC-034, TC-035 and TC-040 reach Pass on a run at the iteration head |
| #19 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs`; `deploy/sql/0001_baseline.sql` (trigger, CHECKs, FKs, audit_record grant) | UC-001 (FR-001, CON-001, CON-008), UC-009 (FR-009, CON-021), UC-008 (CON-005); NFR-003. TC-006, TC-007, TC-008, TC-037 | local — assertions in one integration test class; ADR-004 holds, the invariants stay in the store | [ASSUMPTION — requires validation] assertion methods in one integration test class; basis — the integration project runs on the CI that provisions postgres:18 (#8) | the store-side half of the day rule and the closed-list constraints stay unexercised until the assertions land | TC-006, TC-007, TC-008 and TC-037 reach Pass on a run at the iteration head |
| #5 | `src/Portal.Web/wwwroot/js/clocking-retry.js` (CLS-011, COMP-001); `tests/Portal.Tests/Unit/ClockingPageTests.cs`; `.github/workflows/ci.yml` | UC-001 (FR-001, AC-005, CON-012, R006). TC-001, TC-003 — the Development Case's mandatory Test Case | cross-cutting — script, harness and CI; ADR-005, SS-08 hold | [ASSUMPTION — requires validation] a script-executing harness and its CI step plus the Test Cases that drive it; basis — one script, one test project, one CI step | the client half of AC-005 has no executed evidence until it lands; rides PR #13, held by #15 | a press held in localStorage, retried up to 5 minutes with the same timestamp and idempotency key; the report-to-HR notice after 300 s |
| #6 | `src/Portal.Api` Export area — COMP-004: CLS-015, CLS-016, INT-003; CLS-007 export action | UC-009 (FR-009, CON-008, CON-009). TC-020..TC-032 | local — one component built to its baselined design; ADR-008 | [ASSUMPTION — requires validation] one service, one value object with the CSV line formatter, the month-window read, one page action and their Test Cases; basis — Design Model INT-003 fixes every signature | EC-31's third executed result does not exist until built and merged; rides PR #10, held by #15 | the CSV contract Test Cases execute: eight columns in order, Madrid month window, empty not zero on an incomplete day, Corrected Y/N |
| #7 | `tests/Portal.Tests/Unit/LdapDirectoryGatewayTests.cs`; `tests/Portal.Tests/StandIns/StandInDirectory.cs`; CLS-026, INT-009; `.github/workflows/ci.yml` | UC-007 (FR-007, CON-006, CON-017, R001). TC-014, TC-015, TC-019 | local — harness and integration test project; SS-09, ADR-003 hold | [ASSUMPTION — requires validation] a stand-in directory the gateway binds to over the wire plus an integration test project; basis — one harness, one test project | R001's acceptance criterion unmet until the read is exercised; rides PR #12, held by #15 | the gateway binds to the stand-in directory over TCP; an entry with empty job title and extension returns empty; an unreachable directory surfaced |
| #20 | `docs/BRANCHING_STRATEGY.md` — Branch naming conventions (Configuration Manager's document) | UC-009 (FR-009) — the branch carries PR #10's change | local — one branch name; no code, no design artifact, no baseline | [ASSUMPTION — requires validation] a branch reissue folded into the rebase #15 already requires; basis — no separate handoff | none — the violation holds no merge, no baseline and no exit criterion | the reissued branch name matches a pattern published in `docs/BRANCHING_STRATEGY.md`, and PR #10 is opened from it onto iteration/E2 |

**No architectural CR.** None of the open CRs is `impact:architectural`; the Software Architecture Document and the Design Model are not amended by any of them. Cost figures are tagged because no time or token figure for a correction has been measured; the basis named is the artifact count, not an hours estimate.
## Decisions and Status
### CCB decisions taken

| Issue | Disposition | Basis | Priority rationale |
|---|---|---|---|
| #26 | Approved — E3 integration blocker, executor Implementer, 2026-12-20 | PR #24 CHANGES_REQUESTED on Implementation Model#F7 — the clocking POST mapping inline in `Program.cs`; `iteration/E3` carries no commit | critical: holds the phase release; EC-30, EC-41, EC-42 cannot be produced until PR #24 merges |
| #27 | Approved — executor Implementer, 2026-12-20 | `DefaultMonth()` defaults a malformed month pair instead of refusing it; TC-056 fails at the composed candidate ref | high: holds the phase release; a payroll input CSV is produced for a month nobody asked for |
| #28 | Approved — executor Tester, 2026-12-20 | twelve designed boundaries carry no executed assertion at the composed candidate ref e94517a2 — six no verdict, six an unexercised remainder | high: holds the phase release; a designed boundary with no assertion cannot fail |
| #15 | Approved — Integrator blocker, executor Implementer, 2026-12-20 | three branches rewrite one composition root; productive code, no design change | critical: the branches cannot merge; gates #6, #7 and the R006 vehicle of #5 |
| #18 | Approved — executor Tester, 2026-12-20 | a silent return turns a green build into evidence-free success | critical: the store evidence the gate reads is sound only if a run without the store fails |
| #17 | Approved — executor Tester, 2026-12-20 | constraints of 0001_baseline.sql read as SQL text only; no insert fires them | high: three store invariants unproven |
| #19 | Approved — executor Tester, 2026-12-20 | only two unique indexes and the privilege trio asserted; trigger, CHECKs, FKs never fire | high: CON-001's day rule unproven at the store |
| #20 | Approved — executor Implementer, 2026-12-20 | the branch matches neither published pattern in `docs/BRANCHING_STRATEGY.md` | low: non-blocking; reissued in the Issue #15 rebase |
| #4 | Closed `cr:complete`, 2026-12-20 | the migration applies on a fresh PostgreSQL 18 and the two unique indexes fire (Issues #17, #19; PR #11 merged) | — |
| #5, #6, #7, #8 | Left open — verification criterion not met, 2026-12-20 | PRs #10, #12, #13 and PR #24 open; no merged PR links any of them | unchanged |

**Priority is the CCB's alone; severity stayed as the submitter declared it in every case.** No CR was deferred and none rejected: #26 and #15 block the integration and the evidence of EC-30/EC-41/EC-42; #27 and #28 carry the rework orders on the composed candidate ref; #18, #17 and #19 hold the store evidence unproven or unsound; #20 rides the rebase #15 already orders.

**Triage of the non-CR issues.** #9, #14, #21, #22, #23 and #25 are self-audit process-defect records; they are not change requests and carry no CR label. No CR was minted from them.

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
the artifact read corrected, or every linked PR closed and merged;
stop
@enduml
```

### Open change requests — owner role and change required

| Issue | Artifact § section | Owner role | Change required |
|---|---|---|---|
| #26 | `src/Portal.Web/Program.cs` and the `src/Portal.Web/Composition/` module — PR #24 head | Implementer | Close Implementation Model#F7 on PR #24: move the `/api/clocking/press` mapping out of `Program.cs` into a `ClockingModule` extension called as one line beside the other module calls, and drop the `Portal.Api.Clocking` / `Portal.Domain.Clocking` using directives. PR #24 re-enters Code Reviewer review; it merges into `iteration/E3`, the post-merge CI run is verified, and the iteration-close PR `iteration/E3` → `main` is opened |
| #15 | `src/Portal.Web/Program.cs`, `appsettings.json`, `Portal.Web.csproj` on PRs #10, #12, #13 | Implementer | Rebase the three head branches onto the iteration/E2 head so they compose over the R008 composition root: Program.cs registering AddIdentityModule, AddDirectoryModule, AddClockingModule and AddExportModule with UseAuthentication/UseAuthorization and the clocking POST mapped; appsettings.json keeping Identity, Ldap and Store together. PR #10's branch is reissued under a conforming name in the same rebase (Issue #20) |
| #27 | `src/Portal.Web/Pages/HrClocking/Report.cshtml.cs` (CLS-007); `tests/Portal.Tests/Unit/ClockingReportExporterTests.cs` | Implementer | `DefaultMonth()` refuses every malformed month reference (year absent, year 0, month 0, month 13) with the inline refusal of TC-056 / Design Model UC-009 A8; neither `MonthOverviewAsync` nor `ExportMonthAsync` is called; the four month-guard tests move with it. The Design Model's UC-009 A8 wording decides the conflict; an amendment is a new CR against the Design Model |
| #28 | `tests/Portal.Tests` — unit suites and integration project | Tester | The assertion each of the twelve named cases needs to reach its verdict: TC-053 DST transitions, TC-057 the Madrid-vs-UTC default-month boundary, TC-011 and TC-049 the open prior day, TC-013 the returned set compared to the expected set, TC-019(b) a directory attribute changed between two reads, TC-041/042/045 contrast, focus, target size, keyboard, UI language and actor names and the routes that must not exist, TC-046 the one-script assertion over every page, TC-052 quote-in-name and CSV-reader round-trip, TC-051 a metacharacter search over the wire |
| #8 | `.github/workflows/ci.yml` (Development Case, Tool references) | Integrator | The directory half of the verification remains: a stand-in directory the gateway binds to over TCP on the build, so the verification criterion — a store constraint fires and a gateway binds — is met on the then-head of main |
| #18 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` | Tester | Replace the silent `return` when PORTAL_TEST_POSTGRES is absent with an explicit failure (or a runner-reported skip), so a run states whether the store assertions ran |
| #17 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` | Tester | Assertions that make ux_clocking_supersedes (TC-034), ux_news_item_featured and trg_news_item_featured_clear (TC-035) and ck_audit_subject with ck_audit_clocking_carries_value_and_reason (TC-040) fire on the live PostgreSQL 18 |
| #19 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` | Tester | Assertions that fire trg_clocking_record_guard in its three branches (TC-006, TC-008), ck_clocking_kind and ck_clocking_key_matches_origin (TC-007), the two closed-list CHECKs, fk_clocking_supersedes and fk_audit_news_item, and the audit_record privilege half (TC-037) |
| #5 | `src/Portal.Web/wwwroot/js/clocking-retry.js` — CLS-011, COMP-001; `tests/Portal.Tests/Unit/ClockingPageTests.cs` | Tester | Executed evidence for the AC-005 retry path — a harness that runs the script and Test Cases TC-001, TC-003: press held in localStorage, retried up to 5 minutes with the same client timestamp and idempotency key, the notice to report to HR after 300 s. The vehicle is PR #13 (Issue #15) |
| #6 | COMP-004 Clocking Report Export — CLS-015, CLS-016, INT-003 | Implementer | Build the CSV export to its baselined contract (FR-009, SS-07) and produce the executed Test Cases TC-020..TC-032. The vehicle is PR #10 (Issue #15); Issues #27 and #28 are the rework orders on the same component |
| #7 | COMP-010 AD Directory Gateway — CLS-026, INT-009; `tests/Portal.Tests/StandIns` | Tester | Stand-in directory the gateway binds to over TCP (CON-017) and the integration Test Cases TC-014, TC-015, TC-019, including the empty job title and extension entry. The vehicle is PR #12 (Issue #15) |
| #20 | `docs/BRANCHING_STRATEGY.md` — Branch naming conventions | Implementer | Reissue feature/E2-uc009-clocking-report-export under a name conforming to a published pattern at the Issue #15 rebase — never renamed in place; the Configuration Manager's stage states which pattern |

### Closure — verification guard applied

| Issue | Open linked PR | Merged PR | Outcome |
|---|---|---|---|
| #4 | #11 closed (merged into iteration/E2) | yes | closed `cr:complete` — the migration applies and the constraints fire |
| #5 | #13 open | no | left open |
| #6 | #10 open | no | left open |
| #7 | #12 open | no | left open |
| #8 | #12 open | no | left open — the directory half of its verification is unmet |
| #15 | #10, #12, #13 open | no | left open — verification criterion not met |
| #20 | #10 open | no | left open — the branch name is unchanged |
| #26, #27, #28 | none | no | left open — approved this turn; the work is the executor's next turn |
| #17, #18, #19 | none | no | left open — the work is the executor's next turn |

PR #16 (the Elaboration E2 close pull request, iteration/E2 → main) is closed, review state APPROVED — read live from the pull-request tools this turn. No CR of this registry is closed on it: each CR closes on the verification row its Issue names. The live pull-request read this turn also lists PR #24 open on iteration/E3 and PRs #10, #12 and #13 open on iteration/E2.

