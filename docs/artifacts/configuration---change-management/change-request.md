## Document Control
- Phase: Elaboration
- Status: Draft — Elaboration iteration 2
- Milestone Target: Lifecycle Architecture (LCA)
## Change Request Log
The CR registry **is** the SCM issue tracker: one change request is one Issue from `cr:logged` to `cr:complete`. The Issue's labels are its live state; its body carries the submitter's record and every CCB decision appended to it. No second ledger exists.

**Registry as read from the issue tracker, 2026-12-20.**

| Issue | Title | State label | Severity | Priority | Nature | Impact | Owner role | Raised |
|---|---|---|---|---|---|---|---|---|
| #15 | Integration blocked: PRs #12, #13, #10 refused with merge conflicts on the composition root (src/Portal.Web/Program.cs) | cr:approved | blocker | critical | defect | local | Implementer | 2026-12-20 |
| #8 | CI pipeline provisions no PostgreSQL 18 and no stand-in directory | cr:approved | major | critical | defect | cross-cutting | Integrator | 2026-12-20 |
| #18 | PostgresStoreIntegrationTests returns without asserting when PORTAL_TEST_POSTGRES is absent — a run without the store reports green | cr:approved | major | critical | defect | local | Tester | 2026-12-20 |
| #5 | AC-005 retry path has no executed evidence — clocking-retry.js is asserted by substring match, never executed | cr:approved | major | high | defect | cross-cutting | Tester | 2026-12-20 |
| #6 | CSV export (UC-009, FR-009) has no implementation on any ref — TC-020..TC-032 cannot execute | cr:approved | major | high | defect | local | Implementer | 2026-12-20 |
| #7 | LDAP gateway never binds to a directory — the read over the wire is unexercised (R001) | cr:approved | major | high | defect | local | Tester | 2026-12-20 |
| #17 | three baseline constraints never fire — ux_clocking_supersedes, ux_news_item_featured and ck_audit_subject asserted as SQL text only | cr:approved | major | high | defect | local | Tester | 2026-12-20 |
| #19 | trg_clocking_record_guard and the remaining baseline constraints never fire — the day rule is proven in C# only, not at the store | cr:approved | major | high | defect | local | Tester | 2026-12-20 |
| #20 | Naming violation: branch feature/E2-uc009-clocking-report-export matches no published branch pattern | cr:approved | minor | low | defect | local | Implementer | 2026-12-20 |

**Closed this iteration.** Issue #4 (`0001_baseline.sql` aborts on a fresh PostgreSQL 18) reached `cr:complete` and is closed: the correction is verified against the applied baseline migration and the constraints that now fire on the CI PostgreSQL 18 (Issues #17, #19; PR #11 merged, Issue #15).

**Not change requests.** Issues #9 and #14 are self-audit process-defect records; they stay in their own ledger and carry no CR label.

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
| Open CRs | 9 | `change-request` + state open |
| CRs in `cr:logged` | 0 | all four new CRs triaged and dispositioned this turn |
| CRs in `cr:approved` | 9 | `cr:approved` |
| CRs `cr:deferred-next-iteration` | 0 | none deferred |
| CRs `cr:rejected` | 0 | none rejected |
| CRs completed | 1 (#4) | `cr:complete` |
| Approved without an executor (illegal state) | 0 | `cr:approved` minus `assigned:*` |
| Parked for the Architect | 0 | `needs-architect-review` |
| By severity | blocker 1 (#15); major 7 (#5, #6, #7, #8, #17, #18, #19); minor 1 (#20) | `severity:*` |
| By priority | critical 3 (#8, #15, #18); high 5 (#5, #6, #7, #17, #19); low 1 (#20) | `priority:*` |
| By nature | defect 9 | `nature:defect` |
| By impact | local 7 (#6, #7, #15, #17, #18, #19, #20); cross-cutting 2 (#5, #8); architectural 0 | `impact:*` |
| By owner role | Tester 5 (#5, #7, #17, #18, #19); Implementer 3 (#6, #15, #20); Integrator 1 (#8) | `assigned:*` |
| Aging | none older than the iteration; all open CRs logged and dispositioned 2026-12-20 | age of open `cr:logged` and `cr:approved` issues |

**Trend.** The registry held five open CRs at the end of Elaboration E-1; this iteration adds five (three new defects from Architecture Test Execution, one integration blocker, one naming violation) and closes one, leaving nine open. Every open CR carries an executor — none waits in `cr:logged` and none is approved without an `assigned:<role-kebab>` label. Blocking relationships carried by the open CRs: Issue #15 gates #6, #7 and the R006 vehicle of #5 (the three branches cannot merge onto iteration/E2 until they compose over one composition root); Issue #8 gates the directory half of #5 and #7; Issue #18 is the precondition on the evidence #17 and #19 produce.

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

note bottom of I15
  Issue #15 gates #6 and #7 and the R006 mechanism vehicle of #5:
  PRs #10, #12 and #13 cannot merge onto iteration/E2 until the
  three branches compose over one composition root.
end note
note bottom of I18
  Issue #18 is a precondition on the evidence #17 and #19 produce:
  without it a run without the store reports green.
end note
@enduml
```

| Issue | Affected artifact (section / path) | Affected use cases and Test Cases | Impact | Cost impact | Schedule impact | Verification that closes it |
|---|---|---|---|---|---|---|
| #15 | `src/Portal.Web/Program.cs`, `appsettings.json`, `Portal.Web.csproj` on the three head branches (PRs #10, #12, #13) | UC-001 (FR-001, AC-005), UC-007 (FR-007, R001), UC-009 (FR-009). TC-001, TC-003, TC-014, TC-015, TC-019, TC-020..TC-032 | local — three branch rebases over one composition root; no design artifact changes | [ASSUMPTION — requires validation] three branch rebases plus the union registration of four modules; basis — three branches, one shared file each | EC-30 and EC-31's results for UC-007, the client half of UC-001 and UC-009 cannot be produced until the three merge; gates #6, #7 and the R006 vehicle of #5 | PRs #10, #12 and #13 merge onto iteration/E2 and the iteration branch is CI-green with the four modules registered together |
| #8 | `.github/workflows/ci.yml` — the Integrator's path (Development Case, Tool references) | UC-001 (AC-005), UC-007 (R001), UC-009 (FR-009). TC-002, TC-014, TC-033 | cross-cutting — the pipeline every mechanism Test Case runs on; CON-015 permits it | [ASSUMPTION — requires validation] a services block plus the migration-apply step in one workflow file; basis — no application code | the store half is evidenced on iteration/E2; the directory half waits on the merge of PR #12 | a green run at the then-head of `main` in which a store constraint fires and a gateway binds to the stand-in directory |
| #18 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` | UC-001 (FR-001, AC-005, CON-001); every Test Case whose evidence depends on the store firing a constraint — TC-002(a), TC-033, TC-037 | local — one test class; no production code, no schema | [ASSUMPTION — requires validation] a precondition assertion in every `[Fact]` of one class; basis — one file, no new infrastructure | the store evidence the LCA gate reads is sound only if a run without the store fails | a run with PORTAL_TEST_POSTGRES unset fails; a run with it set executes the store assertions and reports them as executed |
| #17 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs`; constraints of `deploy/sql/0001_baseline.sql` (TBL-001..TBL-004, audit_record) | UC-001 (CON-001), UC-005 / UC-006 (CON-003), UC-011 (CON-002, SS-12); NFR-003, R013. TC-034, TC-035, TC-040 | local — assertions against a store the CI already provisions (#8); ADR-004 holds | [ASSUMPTION — requires validation] assertion methods in one integration test class; basis — the integration project runs on the CI that provisions postgres:18 | CON-003's one-featured rule, SS-12's single-supersession rule and NFR-003's audit subject stay unproven at the store until the assertions land | TC-034, TC-035 and TC-040 reach Pass on a run at the iteration head |
| #19 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs`; `deploy/sql/0001_baseline.sql` (trigger, CHECKs, FKs, audit_record grant) | UC-001 (FR-001, CON-001, CON-008), UC-009 (FR-009, CON-021), UC-008 (CON-005); NFR-003. TC-006, TC-007, TC-008, TC-037 | local — assertions in one integration test class; ADR-004 holds, the invariants stay in the store | [ASSUMPTION — requires validation] assertion methods in one integration test class; basis — the integration project runs on the CI that provisions postgres:18 (#8) | the store-side half of the day rule and the closed-list constraints stay unexercised until the assertions land | TC-006, TC-007, TC-008 and TC-037 reach Pass on a run at the iteration head |
| #5 | `src/Portal.Web/wwwroot/js/clocking-retry.js` (CLS-011, COMP-001); `tests/Portal.Tests/Unit/ClockingPageTests.cs`; `.github/workflows/ci.yml` | UC-001 (FR-001, AC-005, CON-012, R006). TC-001, TC-003 — the Development Case's mandatory Test Case | cross-cutting — script, harness and CI; ADR-005, SS-08 hold | [ASSUMPTION — requires validation] a script-executing harness and its CI step plus the Test Cases that drive it; basis — one script, one test project, one CI step | the client half of AC-005 has no executed evidence until it lands; rides PR #13, held by #15 | a press held in localStorage, retried up to 5 minutes with the same timestamp and idempotency key; the report-to-HR notice after 300 s |
| #6 | `src/Portal.Api` Export area — COMP-004: CLS-015, CLS-016, INT-003; CLS-007 export action | UC-009 (FR-009, CON-008, CON-009). TC-020..TC-032 | local — one component built to its baselined design; ADR-008 | [ASSUMPTION — requires validation] one service, one value object with the CSV line formatter, the month-window read, one page action and their Test Cases; basis — Design Model INT-003 fixes every signature | EC-31's third executed result does not exist until built and merged; rides PR #10, held by #15 | the CSV contract Test Cases execute: eight columns in order, Madrid month window, empty not zero on an incomplete day, Corrected Y/N |
| #7 | `tests/Portal.Tests/Unit/LdapDirectoryGatewayTests.cs`; `tests/Portal.Tests/StandIns/StandInDirectory.cs`; CLS-026, INT-009; `.github/workflows/ci.yml` | UC-007 (FR-007, CON-006, CON-017, R001). TC-014, TC-015, TC-019 | local — harness and integration test project; SS-09, ADR-003 hold | [ASSUMPTION — requires validation] a stand-in directory the gateway binds to over the wire plus an integration test project; basis — one harness, one test project | R001's acceptance criterion unmet until the read is exercised; rides PR #12, held by #15 | the gateway binds to the stand-in directory over TCP; an entry with empty job title and extension returns empty; an unreachable directory surfaced |
| #20 | `docs/BRANCHING_STRATEGY.md` — Branch naming conventions (Configuration Manager's document) | UC-009 (FR-009) — the branch carries PR #10's change | local — one branch name; no code, no design artifact, no baseline | [ASSUMPTION — requires validation] a branch reissue folded into the rebase #15 already requires; basis — no separate handoff | none — the violation holds no merge, no baseline and no exit criterion | the reissued branch name matches a pattern published in `docs/BRANCHING_STRATEGY.md`, and PR #10 is opened from it onto iteration/E2 |

**No architectural CR.** None of the open CRs is `impact:architectural`; the Software Architecture Document and the Design Model are not amended by any of them. Cost figures are tagged because no time or token figure for a correction has been measured; the basis named is the artifact count, not an hours estimate.
## Decisions and Status
### CCB decisions taken

| Issue | Artifact § section | Owner role | Change required |
|---|---|---|---|
| #8 | `.github/workflows/ci.yml` (Development Case, Tool references) | Integrator | Add the CI services the evaluation mission's Test configurations require: an ephemeral PostgreSQL 18 container with 0001_baseline applied, a stand-in directory the gateway binds to over TCP, and the runtime a page-script harness needs |
| #4 | `deploy/sql/0001_baseline.sql` — TBL-001..TBL-004, privileges (Design Model physical schema) | Implementer | Create role portal_app from configuration (CON-017) before the GRANTs so the baseline migration applies in one transaction on a fresh PostgreSQL 18 |
| #5 | `src/Portal.Web/wwwroot/js/clocking-retry.js` — CLS-011, COMP-001 | Tester | Replace the substring assertion with executed evidence: a harness that runs the script and the Test Cases TC-001, TC-003 for the AC-005 retry path |
| #7 | COMP-010 AD Directory Gateway — CLS-026, INT-009; `tests/Portal.Tests/StandIns` | Tester | Stand-in directory the gateway binds to over TCP (CON-017); the integration Test Cases TC-014, TC-015, TC-019 that drive the read over the wire, including the empty job title and extension entry |
| #6 | COMP-004 Clocking Report Export — CLS-015, CLS-016, INT-003 | Implementer | Build the CSV export to its baselined contract (FR-009, SS-07) and produce the executed Test Cases TC-020..TC-032 |

**Disposition.** All five CRs were approved by the Change Control Manager on 2026-12-20, each with its executor named in the same transition (`cr:approved` + `assigned:<role-kebab>`, minus `cr:logged`). No CR was deferred and none rejected: all five block exit criterion EC-31 of Elaboration E-1, and the two `priority:critical` items (#4, #8) hold the LCA release outright.

**Priority rationale.** Priority is the CCB's alone. Two items are `critical` because they block the *store* half of every architectural mechanism and gate the other three (#8 provisions the services; #4 makes the migration apply at all). Three are `high` because each blocks one of the three executed results EC-31 names — the AC-005 retry (#5), the CSV contract (#6), the empty-attribute LDAP read (#7). Severity stayed exactly as the submitter declared it: `major` in all five.

**Closure.** No approved CR is closed at this point. Verification guard applied: PRs #1, #2 and #3 are open and none references Issues #4–#8; no linked PR is merged, so no CR reaches `cr:complete`. Each will close on the evidence its Verification row names — the artifact read corrected, or every linked PR closed and merged — checked again next iteration.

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
