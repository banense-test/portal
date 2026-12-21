## Document Control
- Phase: Construction
- Status: Draft — Construction iteration 1
- Milestone Target: Initial Operational Capability (IOC)
## Change Request Log
The CR registry **is** the SCM issue tracker: one change request is one Issue from `cr:logged` to `cr:complete`. The Issue's labels are its live state; its body carries the submitter's record and every CCB decision appended to it. No second ledger exists.

**Registry as read from the issue tracker, 2026-12-21.**

| Issue | Title | State label | Severity | Priority | Nature | Impact | Owner role | Raised |
|---|---|---|---|---|---|---|---|---|
| #15 | Integration blocked: PRs #12, #13, #10 refused with merge conflicts on the composition root (src/Portal.Web/Program.cs) | cr:approved | blocker | critical | defect | local | Implementer | 2026-12-20 |
| #8 | CI pipeline provisions no PostgreSQL 18 and no stand-in directory | cr:approved | major | critical | defect | cross-cutting | Integrator | 2026-12-20 |
| #18 | PostgresStoreIntegrationTests returns without asserting when PORTAL_TEST_POSTGRES is absent — a run without the store reports green | cr:approved | major | critical | defect | local | Tester | 2026-12-20 |
| #5 | AC-005 retry path — the harness executes the script; the vehicle PR #13 has not merged | cr:approved | major | high | defect | cross-cutting | Tester | 2026-12-20 |
| #6 | CSV export (UC-009, FR-009) — the store-side month read is unasserted on any ref | cr:approved | major | high | defect | local | Implementer | 2026-12-20 |
| #7 | LDAP gateway — the wire read executes; the vehicle PR #12 has not merged | cr:approved | major | high | defect | local | Tester | 2026-12-20 |
| #17 | three baseline constraints never fire — ux_clocking_supersedes, ux_news_item_featured and ck_audit_subject asserted as SQL text only | cr:approved | major | high | defect | local | Tester | 2026-12-20 |
| #19 | trg_clocking_record_guard and the remaining baseline constraints never fire — the day rule is proven in C# only, not at the store | cr:approved | major | high | defect | local | Tester | 2026-12-20 |
| #28 | Twelve designed Test Case boundaries carry no assertion at the composed candidate ref | cr:approved | major | high | defect | local | Tester | 2026-12-20 |
| #35 | Three AC-005 client boundaries the script harness does not drive — TC-047, TC-067, TC-068 | cr:approved | major | high | defect | local | Tester | 2026-12-21 |
| #34 | TC-057's designed expectation is superseded by UC-009 A8 — the HR report page refuses an absent month inline and carries no default month | cr:approved | minor | medium | defect | local | Test Designer | 2026-12-21 |
| #20 | Naming violation: branch feature/E2-uc009-clocking-report-export matches no published branch pattern | cr:approved | minor | low | defect | local | Implementer | 2026-12-20 |

**Closed this registry.** Three CRs reached `cr:complete`. Issue #4 (`0001_baseline.sql` aborts on a fresh PostgreSQL 18) closed at the Elaboration E-2 close. Issues #26 and #27 closed this iteration on the verification their own criteria name, read at CI run 50773104620 on the merged iteration branch `iteration/E3` at a67c82ca.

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
| Open CRs | 12 | `change-request` + state open |
| CRs in `cr:logged` | 0 | every open CR carries a disposition |
| CRs in `cr:approved` | 12 | `cr:approved` |
| CRs `cr:deferred-next-iteration` | 0 | none deferred |
| CRs `cr:rejected` | 0 | none rejected |
| CRs completed | 3 (#4, #26, #27) | `cr:complete` |
| Approved without an executor (illegal state) | 0 | `cr:approved` minus `assigned:*` |
| Parked for the Architect | 0 | `needs-architect-review` |
| By severity | blocker 1 (#15); major 9 (#5, #6, #7, #8, #17, #18, #19, #28, #35); minor 2 (#20, #34) | `severity:*` |
| By priority | critical 3 (#8, #15, #18); high 7 (#5, #6, #7, #17, #19, #28, #35); medium 1 (#34); low 1 (#20) | `priority:*` |
| By nature | defect 12 | `nature:defect` |
| By impact | local 10 (#6, #7, #15, #17, #18, #19, #20, #28, #34, #35); cross-cutting 2 (#5, #8); architectural 0 | `impact:*` |
| By owner role | Tester 7 (#5, #7, #17, #18, #19, #28, #35); Implementer 3 (#6, #15, #20); Integrator 1 (#8); Test Designer 1 (#34) | `assigned:*` |
| Aging | none older than the iteration; every open CR was logged, triaged and dispositioned 2026-12-20 or 2026-12-21 | age of open `cr:approved` issues |

**Trend.** The registry held twelve open CRs and one closed at the Elaboration E-3 close; this iteration adds two (#34 the stale TC-057 expectation, #35 the three AC-005 client boundaries) and closes two (#26 the E3 integration blocker, #27 the report page month guard), leaving twelve open and three complete. Every open CR carries an executor; none waits in `cr:logged` and none is approved without an `assigned:<role-kebab>` label. Blocking relationships among the open CRs: Issue #15 gates #6, #20 and the residual of the mechanisms the merged branch does not carry (the correction service, the audit writer, the HR overview, the category assignment path); Issue #15 also holds the merge of the vehicles that carry #5 and #7, whose evidence clauses are satisfied; Issue #18 is the precondition on the evidence #17 and #19 produce; Issue #28 and Issue #35 are the rework orders for the designed boundaries the E-4 execution could not assert; Issue #34 is a case-design restatement only and holds nothing.

**What moved, and what did not.** The executed evidence for two more CRs now exists at a run — #5's Node harness executing the page script with the client half of AC-005 and #7's gateway bound to a stand-in directory over TCP — but each of those two CRs has an open linked pull request (#13, #12), so both stay open: the verification is recorded on the Issue and the CR is not closed on an open pull request. #26 and #27 closed because their criteria name a merged composition and a passing case, both read at run 50773104620. The remaining twelve wait on work no iteration of this phase has yet produced.

## Impact Analysis
Impact of every open CR against the architecture baseline (Software Architecture Document: COMP-001..COMP-012, INT-001..INT-011, ADR-001..ADR-009; Design Model: CLS-012..CLS-027, TBL-001..TBL-004).

```plantuml
@startuml
title Change requests open against the architecture baseline — impact map: CR Issue to affected artifact to affected use case

skinparam componentStyle rectangle

package "Change requests — SCM issues" {
  rectangle "Issue #5\nAC-005 client half executes;\nvehicle PR #13 not merged\npriority:high · impact:cross-cutting" as I5
  rectangle "Issue #6\nCSV export store-side month read\nunasserted\npriority:high · impact:local" as I6
  rectangle "Issue #7\nLDAP wire read executes;\nvehicle PR #12 not merged\npriority:high · impact:local" as I7
  rectangle "Issue #8\nCI provisions no PostgreSQL 18\nno stand-in directory\npriority:critical · impact:cross-cutting" as I8
  rectangle "Issue #15\nthree branches conflict on\nthe composition root\npriority:critical · impact:local" as I15
  rectangle "Issue #17\nux_clocking_supersedes,\nux_news_item_featured, ck_audit_subject\nnever fire\npriority:high · impact:local" as I17
  rectangle "Issue #18\nintegration suite reports green\nwithout asserting\npriority:critical · impact:local" as I18
  rectangle "Issue #19\ntrg_clocking_record_guard and\nremaining constraints never fire\npriority:high · impact:local" as I19
  rectangle "Issue #20\nbranch name matches no\npublished pattern\npriority:low · impact:local" as I20
  rectangle "Issue #28\ntwelve designed boundaries\ncarry no assertion\npriority:high · impact:local" as I28
  rectangle "Issue #34\nTC-057's designed expectation\ncontradicts UC-009 A8\npriority:medium · impact:local" as I34
  rectangle "Issue #35\nthree AC-005 client boundaries\nundriven by the script harness\npriority:high · impact:local" as I35
}

package "Affected artifacts" {
  rectangle "src/Portal.Web/wwwroot/js\nclocking-retry.js — CLS-011" as A2
  rectangle "tests/scripts/clocking-retry.harness.mjs\nand its [Fact] suite" as A12
  rectangle "COMP-004 Clocking Report Export\nCLS-015, CLS-016, INT-003" as A3
  rectangle "COMP-010 AD Directory Gateway\nCLS-026, INT-009; tests/StandIns" as A4
  rectangle ".github/workflows/ci.yml" as A5
  rectangle "src/Portal.Web/Program.cs\nappsettings.json, Portal.Web.csproj" as A6
  rectangle "tests/Portal.Tests/Integration\nPostgresStoreIntegrationTests.cs" as A7
  rectangle "docs/BRANCHING_STRATEGY.md\nbranch naming patterns" as A9
  rectangle "tests/Portal.Tests\nunit suites and integration project" as A11
  rectangle "Test Case artifact\nTC-057 row and its catalogue entry" as A13
}

package "Affected use cases, requirements and risks" {
  rectangle "UC-001\nFR-001, AC-005, CON-001, CON-008" as U1
  rectangle "UC-007\nFR-007, CON-006, R001" as U2
  rectangle "UC-009\nFR-009, CON-008, CON-009, CON-021" as U3
  rectangle "UC-005, UC-006\nCON-003" as U4
  rectangle "UC-011\nCON-002, SS-12" as U5
  rectangle "UC-008\nCON-005" as U6
  rectangle "UC-010\nFR-010, FR-009" as U8
  rectangle "NFR-003\nR013" as U7
}

I5 --> A2
I5 --> A12
I6 --> A3
I7 --> A4
I8 --> A5
I15 --> A6
I17 --> A7
I18 --> A7
I19 --> A7
I20 --> A9
I28 --> A11
I34 --> A13
I35 --> A12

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
A9 --> U3
A11 --> U1
A11 --> U2
A11 --> U3
A12 --> U1
A12 --> U3
A13 --> U3
A13 --> U8

note bottom of I15
  Issue #15 gates #6 and #20 and the mechanism residual the merged
  iteration branch does not carry: the correction service (INT-002),
  the audit writer (INT-008), the HR overview and the category
  assignment path. It also holds the merge of the vehicles that
  carry #5 and #7.
end note
note bottom of I18
  Issue #18 is a precondition on the evidence #17 and #19 produce:
  without it a run without the store reports green.
end note
note bottom of I35
  TC-047, TC-067 and TC-068: a session expiring inside the hold,
  a held press under the next employee's session, and the
  accepted client timestamp against a wrong workstation clock.
end note
note bottom of I34
  The authority is the Use-Case Model UC-009 A8: an absent month
  is refused inline and the report page carries no default month.
  Reverting the page to a default month would contradict it.
end note
@enduml
```

| Issue | Affected artifact (section / path) | Affected use cases and Test Cases | Impact | Cost impact | Schedule impact | Verification that closes it |
|---|---|---|---|---|---|---|
| #34 | Test Case artifact — the TC-057 row, its entry in the TC-056 to TC-057 group, its Coverage Gaps and Test ideas entry | UC-009 (FR-009, CON-008), UC-010 (FR-010). TC-057 | local — one designed case measured against its declared authority; no production code, no component boundary, no interface contract | [ASSUMPTION — requires validation] one case restatement or retirement; basis — one catalog row and its catalogue entries exist | TC-057 cannot reach a verdict against any conforming build until restated or retired; no merge, no baseline and no exit criterion is held | TC-057's row states the declared UC-009 A8 refusal and the case reaches a verdict its own criterion decides in the next execution |
| #35 | `tests/scripts/clocking-retry.harness.mjs`; `tests/Portal.Tests/Script/ClockingRetryScriptHarnessTests.cs` | UC-001 (FR-001, AC-005, NFR-004, CON-002), UC-009 (FR-009, CON-008). TC-047, TC-067, TC-068 | local — three assertions in the existing script-harness suite; the harness already provides the stub DOM, stub localStorage, stub fetch and virtual clock | [ASSUMPTION — requires validation] three harness scenarios and their `[Fact]`s; basis — the harness runs on CI at run 50773104620 with Node 22 provisioned | TC-047 stays Partial and TC-067 and TC-068 stay Blocked until the scenarios land; the executed results for UC-001 read them | each of the three cases carries its assertion executing in the CI run at the ref and reaches a verdict its own criterion decides |
| #28 | `tests/Portal.Tests` — unit suites and the integration project; no production code implied | UC-001 (FR-001, CON-001, AC-005), UC-007 (FR-007, NFR-008, NFR-009), UC-009 (FR-009, CON-008). TC-011, TC-013, TC-019, TC-041, TC-042, TC-045, TC-046, TC-049, TC-051, TC-052, TC-053 | local — assertions in the existing test projects | [ASSUMPTION — requires validation] assertions in the existing unit suites and integration project; basis — the projects and the CI run exist | eleven of the twelve named cases cannot reach Pass until the assertions land; EC-42's executed results read them. TC-057's remainder is Issue #34's restatement | each of the eleven cases still named carries its assertion executing in the CI run at the ref and reaches a verdict its criterion decides |
| #15 | `src/Portal.Web/Program.cs`, `appsettings.json`, `Portal.Web.csproj` on the three head branches (PRs #10, #12, #13); the correction service, audit writer, HR overview and category path they carry | UC-001 (FR-001, AC-005), UC-007 (FR-007, R001), UC-009 (FR-009). TC-009, TC-010, TC-026, TC-031, TC-036, TC-038, TC-039, TC-055, TC-064, TC-066 | local — the rebase over one composition root and the mechanism residual the merged iteration branch does not carry; no design artifact changes | [ASSUMPTION — requires validation] the rebase of three branches plus the module union; basis — three branches, one shared file each | the correction service, the audit writer and the HR overview stay absent from the ref until the three merge; gates #5, #6, #7 and #20 | PRs #10, #12 and #13 merge and the iteration branch is CI-green with the four modules registered together |
| #8 | `.github/workflows/ci.yml` — the Integrator's path (Development Case, Tool references) | UC-001 (AC-005), UC-007 (R001), UC-009 (FR-009). TC-002, TC-014, TC-033 | cross-cutting — the pipeline every mechanism Test Case runs on; CON-015 permits it | [ASSUMPTION — requires validation] the remaining half of one workflow file; basis — the PostgreSQL 18 service, the migration step and Node 22 are on the workflow | the store half and the Node runtime are on the workflow; the criterion as worded asks for both halves on the then-head of `main`, which the merged iteration branch has not yet reached | a green run at the then-head of `main` in which a store constraint fires and a gateway binds to the stand-in directory |
| #18 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` | UC-001 (FR-001, AC-005, CON-001); every Test Case whose evidence depends on the store firing a constraint — TC-002(a), TC-033, TC-037 | local — one test class; no production code, no schema | [ASSUMPTION — requires validation] a precondition assertion in every `[Fact]` of one class; basis — one file, no new infrastructure | the store evidence the gate reads is sound only if a run without the store fails | a run with PORTAL_TEST_POSTGRES unset fails; a run with it set executes the store assertions and reports them as executed |
| #17 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs`; constraints of `deploy/sql/0001_baseline.sql` (TBL-001..TBL-004, audit_record) | UC-001 (CON-001), UC-005 / UC-006 (CON-003), UC-011 (CON-002, SS-12); NFR-003, R013. TC-034, TC-035, TC-040, TC-058 to TC-065 | local — assertions against a store the CI already provisions (#8); ADR-004 holds | [ASSUMPTION — requires validation] assertion methods in one integration test class; basis — the integration project runs on the CI that provisions postgres:18 | CON-003's one-featured rule, SS-12's single-supersession rule and NFR-003's audit subject stay unproven at the store until the assertions land | TC-034, TC-035 and TC-040 reach Pass on a run at the iteration head |
| #19 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs`; `deploy/sql/0001_baseline.sql` (trigger, CHECKs, FKs, audit_record grant) | UC-001 (FR-001, CON-001, CON-008), UC-009 (FR-009, CON-021), UC-008 (CON-005); NFR-003. TC-006, TC-007, TC-008, TC-037 | local — assertions in one integration test class; ADR-004 holds, the invariants stay in the store | [ASSUMPTION — requires validation] assertion methods in one integration test class; basis — the integration project runs on the CI that provisions postgres:18 (#8) | the store-side half of the day rule and the closed-list constraints stay unexercised until the assertions land | TC-006, TC-007, TC-008 and TC-037 reach Pass on a run at the iteration head |
| #5 | `src/Portal.Web/wwwroot/js/clocking-retry.js` (CLS-011, COMP-001); `tests/scripts/clocking-retry.harness.mjs`; PR #13 head | UC-001 (FR-001, AC-005, CON-012, R006). TC-001, TC-003, TC-048, TC-050 | cross-cutting — the page script and its harness; ADR-005, SS-08 hold | [ASSUMPTION — requires validation] the merge of an existing branch; basis — the harness and its `[Fact]`s already execute at run 50773104620 | the executed evidence exists at the merged iteration branch; what is not met is the merge of its vehicle PR #13, which Issue #15 holds | the script and its harness are on the mainline and every linked pull request is closed and merged |
| #7 | COMP-010 AD Directory Gateway — CLS-026, INT-009; the stand-in directory the gateway binds to; PR #12 head | UC-007 (FR-007, CON-006, CON-017, R001). TC-014, TC-015 | local — the merge of an existing branch; SS-09, ADR-003 hold | [ASSUMPTION — requires validation] the merge of an existing branch; basis — the wire suite already executes at run 50773104620 | the read executes over TCP at the merged iteration branch; what is not met is the merge of its vehicle PR #12, which Issue #15 holds | the gateway reads a stand-in directory on the mainline and every linked pull request is closed and merged |
| #6 | `src/Portal.Api` Export area — COMP-004: CLS-015, CLS-016, INT-003; the store-side month read behind `ExportMonthAsync` | UC-009 (FR-009, CON-008, CON-009). TC-028, TC-053, TC-064 | local — one component's store-side read; ADR-008 isolates the contract in COMP-004 as designed | [ASSUMPTION — requires validation] an assertion over `NpgsqlClockingRepository`'s month window; basis — the exporter and its contract tests already execute | the Madrid month window is asserted over a fixture repository only; TC-028 stays Partial and TC-053 and TC-064 stay Blocked | the CSV contract Test Cases execute on a run at the iteration head — the month window read against PostgreSQL 18, the DST day and the two-deep chain included |
| #20 | `docs/BRANCHING_STRATEGY.md` — Branch naming conventions (Configuration Manager's document) | UC-009 (FR-009) — the branch carries PR #10's change | local — one branch name; no code, no design artifact, no baseline | [ASSUMPTION — requires validation] a branch reissue folded into the rebase #15 already requires; basis — no separate handoff | none — the violation holds no merge, no baseline and no exit criterion | the reissued branch name matches a pattern published in `docs/BRANCHING_STRATEGY.md`, and PR #10 is opened from it onto the iteration branch |

**No architectural CR.** None of the open CRs is `impact:architectural`; the Software Architecture Document and the Design Model are not amended by any of them. Cost figures are tagged because no time or token figure for a correction has been measured; the basis named is the artifact count, not an hours estimate.

**The two CRs closed this iteration.** #26 (the E3 integration blocker — the clocking POST mapping in the component's module, the four modules composed over one composition root on the merged iteration branch at run 50773104620) and #27 (the report page's inline refusal of every malformed month reference — TC-056 Pass at that run). Their impact rows leave this table with them. #5 and #7 stay: their evidence clauses are satisfied at the same run, but each has an open linked pull request (#13, #12) and no CR closes on an open pull request.
## Decisions and Status
### CCB decisions taken

| Issue | Disposition | Basis | Priority rationale |
|---|---|---|---|
| #35 | Approved — executor Tester, 2026-12-21 | three AC-005 client boundaries the script harness does not drive — a 401 session expiry inside the hold, a held press under the next employee's session, a client timestamp away from the server's clock | high: holds the phase release; a defect on any of the three would ship green |
| #34 | Approved — executor Test Designer, 2026-12-21 | TC-057's designed expectation presumes a default month the declared authority forbids — UC-009 A8 refuses an absent month inline | medium: normal; the Fail is recorded against the case design, no implementation change implied, no release held |
| #28 | Approved — executor Tester, 2026-12-20 | designed boundaries carry no executed assertion at the composed candidate ref — some no verdict, some an unexercised remainder | high: holds the phase release; a designed boundary with no assertion cannot fail |
| #15 | Approved — executor Implementer, 2026-12-20 | three branches rewrite one composition root; productive code, no design change | critical: the branches cannot merge; holds the merge of the vehicles of #5 and #7 and gates #6 and #20 |
| #18 | Approved — executor Tester, 2026-12-20 | a silent return turns a green build into evidence-free success | critical: the store evidence the gate reads is sound only if a run without the store fails |
| #17 | Approved — executor Tester, 2026-12-20 | constraints of 0001_baseline.sql read as SQL text only; no insert fires them | high: three store invariants unproven |
| #19 | Approved — executor Tester, 2026-12-20 | only two unique indexes and the privilege trio asserted; trigger, CHECKs, FKs never fire | high: CON-001's day rule unproven at the store |
| #20 | Approved — executor Implementer, 2026-12-20 | the branch matches neither published pattern in `docs/BRANCHING_STRATEGY.md` | low: non-blocking; reissued in the Issue #15 rebase |
| #26 | Closed `cr:complete`, 2026-12-21 | the four modules composed over one composition root on the merged iteration branch; PR #24 merged, PR #33 open | — |
| #27 | Closed `cr:complete`, 2026-12-21 | the report page refuses every malformed month reference inline — TC-056 Pass at CI run 50773104620 | — |
| #4 | Closed `cr:complete`, 2026-12-20 | the migration applies on a fresh PostgreSQL 18 and the two unique indexes fire | — |
| #5, #7 | Left open — evidence satisfied, linked PR open, 2026-12-21 | the harness executes the page script and the gateway reads the stand-in directory over TCP at run 50773104620; PRs #13 and #12 are open, and no CR closes on an open linked pull request | unchanged |
| #6, #8 | Left open — verification criterion not met, 2026-12-21 | the export contract executes and its store-side month read is unasserted (#6); the pipeline carries the store and the Node runtime and the criterion asks for both halves on the then-head of `main` (#8) | unchanged |

**Priority is the CCB's alone; severity stayed as the submitter declared it in every case.** No CR was deferred and none rejected: #35 and #28 carry the assertions the designed boundaries still lack; #34 restates one designed case; #15 and #18 gate the evidence the milestone reads; #17 and #19 hold the store invariants unproven; #20 rides the rebase #15 already orders.

**Triage of the non-CR issues.** #9, #14, #21, #22, #23, #25, #29, #30, #31 and #32 are self-audit process-defect records; they are not change requests and carry no CR label. No CR was minted from them.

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
| #15 | `src/Portal.Web/Program.cs`, `appsettings.json`, `Portal.Web.csproj` on PRs #10, #12, #13; the mechanism residual the merged branch lacks | Implementer | Rebase the three head branches onto the current iteration head so they compose over the composition root the merged branch now carries — no branch rewrites `Program.cs`. The branches carry the correction service (INT-002), the audit writer (INT-008), the HR overview and the category assignment path, which the ref does not carry, and their merge releases #5 and #7. PR #10's branch is reissued under a conforming name in the same rebase (Issue #20) |
| #35 | `tests/scripts/clocking-retry.harness.mjs`; `tests/Portal.Tests/Script/ClockingRetryScriptHarnessTests.cs` | Tester | Three further harness scenarios and their `[Fact]`s: TC-047 a session expiring at 120 s of the hold with the retry at 125 s refused (zero rows for K1, queue cleared, no confirmation); TC-067 `a.gomez` presses, the session ends with the hold open, `l.ruiz` signs in on the same browser inside the window (zero rows for `l.ruiz`); TC-068 a client timestamp 3 h ahead of the receipt and one on the previous calendar day (`pressed_at_utc` equals the sent instant, `calendar_date` its Europe/Madrid date) |
| #17 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` | Tester | Assertions that make ux_clocking_supersedes (TC-034), ux_news_item_featured and trg_news_item_featured_clear (TC-035) and ck_audit_subject with ck_audit_clocking_carries_value_and_reason (TC-040) fire on the live PostgreSQL 18 |
| #19 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` | Tester | Assertions that fire trg_clocking_record_guard in its three branches (TC-006, TC-008), ck_clocking_kind and ck_clocking_key_matches_origin (TC-007), the two closed-list CHECKs, fk_clocking_supersedes and fk_audit_news_item, and the audit_record privilege half (TC-037) |
| #28 | `tests/Portal.Tests` — unit suites and integration project | Tester | The assertion each of the eleven cases still named needs to reach its verdict: TC-053 DST transitions, TC-011 and TC-049 the open prior day, TC-013 the returned set compared to the expected set, TC-019(b) a directory attribute changed between two reads, TC-041/042/045 contrast, focus, target size, keyboard, UI language and actor names and the routes that must not exist, TC-046 the one-script assertion over every page, TC-052 quote-in-name and CSV-reader round-trip, TC-051 a metacharacter search over the wire. TC-057's remainder is Issue #34's restatement |
| #34 | Test Case artifact — TC-057 row, TC-056 to TC-057 group, Coverage Gaps and Test ideas entries | Test Designer | Restate TC-057 to the declared UC-009 A8 refusal and the inline-refusal state the page renders, or retire TC-057 as covered by TC-056. No production code change: reverting the page to a default month would contradict UC-009 A8 |
| #18 | `tests/Portal.Tests/Integration/PostgresStoreIntegrationTests.cs` | Tester | Replace the silent `return` when PORTAL_TEST_POSTGRES is absent with an explicit failure (or a runner-reported skip), so a run states whether the store assertions ran |
| #6 | COMP-004 Clocking Report Export — CLS-015, CLS-016, INT-003; the store-side month read | Implementer | The CSV contract executes; what remains is the store-side half: `NpgsqlClockingRepository`'s Europe/Madrid month window asserted against PostgreSQL 18 (TC-028), with TC-053 and TC-064 reaching a verdict. The vehicle is PR #10 (Issue #15) |
| #5 | `src/Portal.Web/wwwroot/js/clocking-retry.js`; `tests/scripts/clocking-retry.harness.mjs` — PR #13 head | Tester | The executed evidence is satisfied at run 50773104620 (TC-001, TC-003, TC-048, TC-050 Pass). What remains is the merge of PR #13, which Issue #15 holds: the script and its harness must be on the mainline with every linked pull request closed and merged before this CR closes |
| #7 | COMP-010 AD Directory Gateway — CLS-026, INT-009 — PR #12 head | Tester | The wire read is satisfied at run 50773104620 (TC-014, TC-015 Pass — the gateway binds over TCP, the empty-attribute entry returns empty). What remains is the merge of PR #12, which Issue #15 holds |
| #8 | `.github/workflows/ci.yml` (Development Case, Tool references) | Integrator | The workflow carries the PostgreSQL 18 service, the migration-apply step and Node 22; the stand-in directory is started in-process on loopback by the suite. The criterion as worded requires a green run at the then-head of `main` in which a store constraint fires and a gateway binds — the merged iteration branch is not merged to `main` yet (PR #33 open) |
| #20 | `docs/BRANCHING_STRATEGY.md` — Branch naming conventions | Implementer | Reissue feature/E2-uc009-clocking-report-export under a name conforming to a published pattern at the Issue #15 rebase — never renamed in place; the Configuration Manager's stage states which pattern |

### Closure — verification guard applied

| Issue | Open linked PR | Merged PR | Outcome |
|---|---|---|---|
| #4 | #11 closed (merged) | yes | closed `cr:complete` — the migration applies and the constraints fire |
| #26 | #33 open | #24 merged | closed `cr:complete` — the four modules are composed over one composition root on the merged iteration branch |
| #27 | #33 open | #24 merged | closed `cr:complete` — TC-056 Pass at CI run 50773104620 |
| #5 | #13 open | no | left open — the evidence clause is satisfied; the guard refuses closure while a linked pull request is open |
| #7 | #12 open | no | left open — the evidence clause is satisfied; the guard refuses closure while a linked pull request is open |
| #6, #8, #15, #20 | #10, #12 open | no | left open — verification criterion not met |
| #17, #18, #19, #28, #34, #35 | none | no | left open — the work is the executor's next turn |

Each closure is taken on the verification its own Issue's criteria name and on the guard: #26's is a composition of four modules over one composition root on the iteration branch, #27's is TC-056 reaching Pass, both read at CI run 50773104620 on `iteration/E3` at a67c82ca; PR #24 is closed and PR #33 (`iteration/E3` → `main`) is open. PR #16 is closed, PRs #10, #12 and #13 remain open on the superseded `iteration/E2` base — all read live from the pull-request tools this turn.

**Not closed, and why.** #5 and #7 carry their executed evidence at run 50773104620 but each has an open linked pull request (#13, #12). The closure guard refuses a closure while a linked pull request is open, so the verification is recorded on the Issue and the CR stays `cr:approved` until the vehicle merges: an executed result on a candidate ref is not a merge onto the mainline.

