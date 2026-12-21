## Document Control
- Phase: Construction
- Status: Draft — Construction iteration 1
- Milestone Target: Initial Operational Capability (IOC)
## Test Scope
### Evaluation Mission

**Purpose.** Prove the architecture baseline by execution before Construction builds on it: the three mechanisms the Risk List's top technical risks name are exercised against the CON-017 stand-ins and produce a result — not an assertion — for each; and state plainly what the test effort can and cannot close on its own.

**Objectives.**

| # | Objective | Met by |
|---|---|---|
| M1 | The whole declared boundary is scoped once: UC-001..UC-011, the twelve cross-cutting mechanisms SS-01..SS-12, NFR-001..NFR-009, AC-001..AC-005, CON-001..CON-021, and the twelve components COMP-001..COMP-012 | Scope of the test effort below |
| M2 | Each architectural mechanism named by a top technical risk is executed, not asserted: the empty AD attribute (R001), the clocking script inside Razor Pages (R006), the duplicate key (R008) | Test types and Test configurations below; the mandatory test case |
| M3 | Every threshold the mission is judged on is a declared one; nothing that is not declared is set here | Acceptance thresholds below |
| M4 | Each testing risk is named against the items it threatens, with what is done if it comes true | Testing Risks below |
| M5 | No result is claimed that was not executed, and the defect ledger and its lifecycle stay the SCM issue tracker | Test Summary; Defects and Incidents |

**Scope of the test effort.** The whole declared boundary: UC-001..UC-011 traced 1:1 to FR-001..FR-011, the twelve cross-cutting mechanisms SS-01..SS-12 of the Supplementary Specification, NFR-001..NFR-009, AC-001..AC-005 and the business rules CON-001..CON-021. The twelve components COMP-001..COMP-012 the Software Architecture Document declares are the units under test at the boundary — COMP-012 (Portal Host and Publication Boundary, deriving from NFR-007) included; the interfaces the Software Architecture Document names are the seams where an integration Test Case is possible.

**Evidence seam by component family** (components as the Software Architecture Document declares them, COMP-001..COMP-012):

| Component family | Components | Seam under test | Evidence source that closes it |
|---|---|---|---|
| Presentation | COMP-001 Portal Pages | The six application interfaces it consumes — Clocking, HRClocking, ClockingExport, News, DirectorySearch, CategoryRegistry — and the clocking page-level script | Test Case against the CON-017 stand-ins on the hosted CI; NFR-001's two thresholds as the employee experiences them are human-measured (R006, R010) |
| Application | COMP-002 Clocking Service, COMP-003 HR Clocking Operations, COMP-004 Clocking Report Export, COMP-005 News Service, COMP-006 Directory Search, COMP-007 Worker Category Registry | The interface each offers — Clocking, HRClocking, ClockingExport, News, DirectorySearch, CategoryRegistry — and the single decision each component encapsulates | Test Case against the CON-017 stand-ins on the hosted CI; COMP-006's empty-attribute path against a stand-in directory the gateway binds to (R001) |
| Cross-cutting | COMP-008 Identity and Authorisation, COMP-009 Audit Trail | Authorisation, AuditTrail | Test Case: the two AD-group levels refused and granted per operation (NFR-005); the audit rows read directly from the store, carrying their subject columns (NFR-003, R013) |
| Integration | COMP-010 AD Directory Gateway | ADDirectoryRead | Test Case with the gateway bound to a stand-in directory over the wire, including entries whose job title and extension are empty (R001, CON-017); the real Keycloak/AD validation is Infrastructure's, not a Test Case |
| Persistence | COMP-011 Portal Data Store | PortalStore | Test Case against an ephemeral PostgreSQL 18 instance with the migration applied: the constraints fire rather than being read as SQL text — the idempotency key (AC-005, R008), one effective row per kind per day (CON-001), supersession (SS-12), featured-at-most-one (CON-003) |
| Hosting boundary | COMP-012 Portal Host and Publication Boundary | PortalEndpoint — the HTTPS endpoint bound to the internal network only | Inspection of the record for the bound endpoint (NFR-007), corroborated by human measurement of reachability on the corporate network (R010); no Test Case proves reachability |

**Acceptable outcome of the Elaboration evaluation mission.** Not a pass rate. The mission is met when each of the three architectural mechanisms named in Test types has an executed result recorded against a Test Case, a failure is raised as a defect in the SCM issue tracker, and the Test Summary records no result it does not have. A mechanism whose constraint was never fired is not proven; a stand-in object that impersonates an adapter does not exercise it.

**Out of the test effort's scope.** Validation of the real Keycloak and Active Directory, which Infrastructure performs with HR against CON-017's declaration that it reaches the team before Elaboration closes. The test effort proves behaviour against the team-controlled stand-in OIDC issuer and stand-in directory; the real-system validation is recorded as queue time under R003, not planned as test work. PostgreSQL backup and restore are Infrastructure's existing practice (CON-020).

### Testability — whether each declared item can be proven

```plantuml
@startuml
title Portal — testability: how a declared item becomes evidence

start

:Declared item — FR, NFR, AC or CON;

if (is the behaviour in the portal's own code and store?) then (yes)
  :Evidence from a Test Case executed by the team
  against the CON-017 stand-ins;
  if (does it depend on AD attribute data quality?) then (yes — R001)
    :The stand-in directory carries the declared cases,
    including entries with empty job title and extension;
  endif
  :Closable on the team's own evidence and the CI run;
else (no)
  if (is it measured by people or on the corporate network?) then (yes — NFR-001, NFR-007, AC-001..AC-005)
    :Evidence is human-measured on Infrastructure's estate;
    :Bound to Transition T-1 and recorded as queue time (R010);
    :The test effort supplies only the supporting Test Case;
  else (no — Infrastructure's practice or an external validation)
    :Not testable by the test effort;
    :Verified by inspection of the record:
    CON-015 CI never deploys, CON-020 backup,
    CON-017 real Keycloak and AD validation;
  endif
endif

stop
@enduml
```

| Evidence source | Items it closes | Who produces the evidence |
|---|---|---|
| Test Case executed by the team, against the CON-017 stand-ins and on the hosted CI | FR-001..FR-011 the portal's own behaviour: clocking capture and de-duplication, news lifecycle and the featured-at-most-one invariant, the category link, the CSV contract, the audit rows, AD-group authorization, keyboard operability and the English UI. CON-001, CON-002, CON-003, CON-004, CON-005, CON-006, CON-007, CON-008, CON-009, CON-011, CON-012, CON-013, CON-017, CON-018, CON-021. NFR-003, NFR-004, NFR-005, NFR-006, NFR-008, NFR-009 | Test Designer (TC-NNN), Tester, on the CI run of the project build |
| Human measurement on the corporate network | NFR-001's two thresholds as the employee experiences them, NFR-002, NFR-007, AC-001, AC-002, AC-003, AC-004, AC-005 at the 5-minute boundary | Infrastructure and HR on the estate (R010); the test effort supplies the procedure and the supporting Test Case |
| Inspection of the record only | CON-010, CON-014, CON-015, CON-016, CON-019, CON-020, CON-017's real-system validation; COMP-012's PortalEndpoint binding (NFR-007) as the SAD declares it | No Test Case proves these; the evidence is the written record already named by the constraint |

### Test approach across the roadmap

```plantuml
@startuml
title Portal — initial test workflow: the Evaluation Mission across the roadmap

start

:Inception — Evaluation Mission fixed;
note right
  Every declared requirement and constraint
  carries a stated way of being proven.
  No test is executed: nothing is implemented yet.
end note

if (can the team prove it against the CON-017 stand-ins?) then (yes)
  :It becomes a Test Case in the Test Designer's turn;
else (no — evidence needs a human, the corporate network or Infrastructure)
  :Record it as human-measured evidence,
  bound to the iteration and the role that produces it;
endif

:Elaboration E-1 — Test Cases for UC-001, UC-007, UC-009;
note right
  Test Designer owns TC-NNN, each with a Tests link.
  The AC-005 retry and duplicate-rejection path
  is a mandatory test case (Development Case).
end note

:Architecture Test Execution against the test OIDC issuer
and the stand-in directory;

:Test Ideas and Coverage Analysis — every use case covered?;

:Construction C-1 to C-3 — Test Cases for the remaining use cases;
:Test Execution each iteration;
:Regression — the Test Cases of the use cases already built
re-executed every iteration;

if (does a Test Case fail?) then (yes)
  :Record the defect in the SCM issue tracker;
  :Fix, re-run the Test Case and the regression set, close;
else (no)
  :Outcome recorded against the Evaluation Mission;
endif

:Transition T-1 — Acceptance Test Design and Execution;
note right
  AC-001..AC-005 are conditions on people using the portal
  on the corporate network. Their evidence is human and
  recorded as queue time, not as agent work (R010).
end note

:Test Evaluation Summary — the mission verdict per iteration;
stop
@enduml
```

**Mandatory test case.** The AC-005 path — a clocking press held in localStorage, retried for up to 5 minutes, stored with the client timestamp, a duplicate POST rejected by its idempotency key — is the Development Case's mandatory Test Case. It is the evidence for AC-005, SS-08 and R008, and it is executed from Elaboration E-1, not first in Transition.

**Regression obligation.** Every iteration whose Construction work adds a use case re-executes the Test Cases of the use cases already built. A use case is not counted as still passing because it passed in an earlier iteration.

**Coverage measure.** Coverage is counted against the use-case boundary: a use case is covered when a Test Case links to it and to the declared requirement it refines. All eleven use cases are Must, so a use case with no Test Case is a finding, not a deferred item. AC-005 is additionally covered at the Elaboration Architecture Test Execution, before its owning use case is fully built.

### Resources and monitoring

- **Roles.** Test Manager (this Evaluation Mission, the verdict per iteration), Test Designer (TC-NNN, each with a `Tests` link), Tester (execution on the hosted CI and against the stand-ins), Test Analyst (coverage against the use-case boundary). The Development Case's intensity matrix sets their level per phase — Medium in Elaboration, Critical in Construction, High in Transition.
- **Environments.** The project build on the hosted CI (`.github/workflows/ci.yml`, CON-015, which never deploys and holds no production credential), the CON-017 stand-in OIDC issuer, the CON-017 stand-in directory including entries whose job title and extension are empty, and an ephemeral PostgreSQL 18 instance inside CI so the store constraints execute (CON-013). No environment is planned for the real Keycloak or AD: that validation is Infrastructure's.
- **Monitoring.** The CI run of the project build is the quality signal of the build; the SCM issue tracker is the only defect record; the findings ledger of each review lens is read where it states a mechanism was never exercised. All three are read per iteration, not summarised from memory.
- **Size.** No test effort is estimated in hours, days or person-weeks — this project measures tokens and elapsed time. The forecast base is the measured Inception phase actual: 21,539,828 tokens of agent work, 1.2 h of agent elapsed time and 60 min of stakeholder queue time over three iterations (Iteration Assessment), the two clocks reported apart and never summed. Elaboration's own actual replaces it at the phase close (CON-016).

### Testing Risks

Each risk below is already scored and owned in the Risk List; what is stated here is the test consequence and what is done if it comes true.

| Risk | Test consequence | What is done if it comes true |
|---|---|---|
| R001 — AD attributes may be empty across the three offices | The directory's empty-attribute path would only be discovered against real AD if the stand-in did not carry it, and a stand-in object that impersonates the gateway would never exercise the read | The stand-in directory carries entries with empty job title and extension from Elaboration E-1, and the gateway binds to it over the wire; the affected field renders empty and no default is invented |
| R006 — the clocking page script inside Razor Pages may not hold NFR-001's two thresholds | The page-load measure cannot be approximated by a server-response measure | Both thresholds are measured as the employee experiences them, including the script; a deviation is raised as a Change Request, never self-granted |
| R008 — a retried clocking POST may be accepted twice | A duplicate on a day is a silent error the CSV would export as a fact; a mock that re-implements the store's invariant proves nothing | The duplicate path is a Test Case executed against PostgreSQL 18 where the unique index fires, verifying one stored row per press |
| R010 — the acceptance criteria are conditions on people on the corporate network | AC-001..AC-005 cannot close on CI evidence alone | Each AC is bound to the iteration and the evidence that closes it; human validation is recorded as queue time, not as agent work |
| R011 — the build's green state may describe an earlier commit than the head of main | A Test Case result recorded against a run that does not describe the head proves nothing about the head | No result is recorded against a build until the Integrator's Architecture Build establishes a successful run at the then-head; the observation is cited from the Risk List's R011 row |
| R013 — the audit record cannot name its subject | An audit row without its subject cannot attribute a change to its news item, worker or day, and the test would read a row that says who and when but not what | The audit Test Case asserts the subject columns on the row for each audited event, and the correction row's previous value and reason |
| R003 — the human validation of the real Keycloak and AD arrives late | Nothing in the team's own evidence substitutes for it | The team proves the whole path against the stand-ins; the gap stays named until the validation arrives |

### Test types required by the Elaboration evaluation mission

The three High-volatility use cases fix the test types of this iteration. Each type is a kind of evidence, not a document.

| Test type | What it proves | Configuration it runs in |
|---|---|---|
| Mechanism over the wire — LDAP | COMP-010 binds to a directory and reads the six AD-owned fields; empty job title and extension return empty, no default invented, the category join still applies (R001, CON-006, SS-09) | Stand-in directory the gateway binds to, hosted CI |
| Store invariant execution — PostgreSQL 18 | The migration applied to an instance; the unique idempotency key, the one-effective-row-per-day rule, the supersession index and the featured-at-most-one index fire on a real second write (R008, AC-005, CON-001, CON-003, SS-12) | Ephemeral PostgreSQL 18 instance, hosted CI |
| Retry and duplicate rejection — mandatory | A press held in localStorage and retried for up to 5 minutes; the stored time is the client timestamp; a duplicate POST carrying the same idempotency key is rejected (AC-005, SS-08) | Hosted CI against the stand-ins |
| Contract — CSV export | Eight columns in the declared order, the Europe/Madrid month window, `HH:mm` without seconds, two-decimal hours from recorded times, empty rather than zero on an incomplete day, `Corrected` Y/N, one row per employee per day with a clocking (FR-009, CON-009, SS-07) | Hosted CI against the stand-ins |
| Authorisation | The two AD-group levels granted and refused server-side per operation; the worker category never participates (NFR-005, SS-02) | Hosted CI |
| Audit recording | The rows for the audited events of SS-03 carry who, when and the subject of the change; the clocking correction row alone carries previous value and free-text reason (NFR-003, CON-002, R013) | Hosted CI, read directly from the store |
| UI baseline | AA contrast, visible focus, 40px targets, keyboard-only operability, English labels addressed to Employee and HR Administrator (NFR-008, NFR-009) | Hosted CI, corroborated by human pass |
| Performance, availability and reachability | NFR-001's two thresholds as the employee experiences them; NFR-002's window; NFR-007's internal-only reachability | Human measurement on the corporate network (R010) — not closable on CI evidence |

### Test configurations required

```plantuml
@startuml
title Portal — test configurations the Elaboration evaluation mission requires

skinparam componentStyle rectangle

package "Hosted CI of the SCM provider — CON-015 builds and tests only, never deploys" as CI {
  component "Project build\n.github/workflows/ci.yml" as BUILD
  component "Test Cases — mechanism, contract,\ninvariant, authorisation" as TC
  component "Ephemeral PostgreSQL 18\nmigration applied, constraints fired (CON-013)" as PG
}

package "Stand-ins the team controls — CON-017" as STANDIN {
  component "Stand-in OIDC issuer\nplaceholder client id and secret\nread from configuration" as OIDC
  component "Stand-in directory\ndirectory the gateway binds to,\nwith empty job title and extension (R001)" as DIR
}

package "Corporate network — human measurement (R010)" as HUMAN {
  component "Live pages, 200 employees,\n3 offices" as LIVE
}

package "Not a test configuration of this effort" as NOTOURS {
  component "Real Keycloak and AD\nInfrastructure with HR (CON-017, R003)" as REAL
}

TC --> PG : store constraints fired, not grepped
TC --> OIDC : sign-in and session path
TC --> DIR : LDAP read over the wire
LIVE ..> REAL : validated by its owner, not by a Test Case

note bottom of STANDIN
  A stand-in object that impersonates the gateway in-process
  does not exercise it: the gateway must bind to the directory.
end note
note bottom of NOTOURS
  No environment is planned for the real Keycloak or AD.
  Placeholders stay placeholder values (CON-017).
end note
@enduml
```

| Configuration | What it is | Constraint it answers |
|---|---|---|
| Hosted CI of the SCM provider | The project build `.github/workflows/ci.yml`; holds no production data or credential and never deploys | CON-015 |
| Ephemeral PostgreSQL 18 instance | The migration applied in CI so the store constraints execute; major pinned, patch floats | CON-013, AC-005, CON-001, CON-003 |
| Stand-in OIDC issuer | The team-controlled issuer the placeholder client id and secret point at | CON-017 |
| Stand-in directory | A directory the gateway binds to, carrying entries whose job title and extension are empty | CON-017, R001 |
| Corporate network | The live pages, the 200 employees and the three offices, for the human-measured thresholds | NFR-001, NFR-002, NFR-007, AC-001..AC-005 (R010) |

No environment is planned for the real Keycloak or Active Directory: that validation is Infrastructure's with HR and is recorded as queue time (R003).

### Acceptance thresholds the mission is judged on

```plantuml
@startuml
title Portal — declared thresholds, the evidence that decides each, and the declared absences

package "Declared thresholds — go/no-go" {
  rectangle "NFR-001 page load under 3 s\nbrowser request to page usable,\nincluding the clocking script" as T1
  rectangle "NFR-001 clocking operation under 1 s\npress to confirmation" as T2
  rectangle "NFR-002 available Mon-Fri\n07:00-19:00 Europe/Madrid" as T3
  rectangle "AC-005 a press survives a 5-minute outage\nduplicate rejected by idempotency key" as T4
  rectangle "CON-001 one effective clock-in and\nclock-out per employee per day" as T5
  rectangle "CON-003 at most one featured item,\nwherever the write comes from" as T6
  rectangle "FR-009 eight CSV columns in order;\nempty, not zero, on an incomplete day" as T7
  rectangle "NFR-003 audit row per audited event,\nwith its subject; correction row carries\nprevious value and reason" as T8
  rectangle "NFR-005 two AD-group levels,\nrefused server-side" as T9
  rectangle "NFR-008 AA contrast, visible focus,\n40px targets, keyboard-only" as T10
  rectangle "NFR-009 English UI,\nEmployee and HR Administrator" as T11
}

package "Evidence source that decides" {
  rectangle "Test Case on the hosted CI\nagainst the CON-017 stand-ins" as E1
  rectangle "Human measurement on the\ncorporate network (R010)" as E2
}

package "Not declared — no threshold set here" {
  rectangle "no throughput or\nconcurrent-user figure" as N1
  rectangle "no CSV export duration\nor file size" as N2
  rectangle "no availability percentage,\nno recovery-time or recovery-point objective" as N3
}

T1 ..> E2
T2 ..> E2
T3 ..> E2
T4 ..> E1
T5 ..> E1
T6 ..> E1
T7 ..> E1
T8 ..> E1
T9 ..> E1
T10 ..> E1
T11 ..> E1
@enduml
```

| Threshold | Value | Decided by |
|---|---|---|
| NFR-001 page load | under 3 s, from the browser's request to the page displayed and usable, including the clocking page's script | Human measurement on the corporate network (R010, R006) |
| NFR-001 clocking operation | under 1 s, press to confirmation | Human measurement on the corporate network (R010) |
| NFR-002 availability | Monday–Friday 07:00–19:00 Europe/Madrid, fault tolerance inside the corporate network | Human observation inside the window |
| AC-005 | a clocking press survives a 5-minute outage with the client timestamp; one row per idempotency key | Test Case — mandatory |
| CON-001, CON-003, FR-009, NFR-003, NFR-005, NFR-008, NFR-009 | as declared: one effective pair per employee per day; at most one featured item; the eight-column CSV contract with empty in place of zero; audit row per audited event with its subject; two AD-group levels refused server-side; AA contrast, visible focus, 40px targets, keyboard-only; English UI | Test Case against the stand-ins |

**Not declared, and no threshold set here.** No throughput figure, no concurrent-user profile, no percentile and no resource-usage ceiling; no CSV export duration or file size; no availability percentage for any period and no recovery-time or recovery-point objective. A figure any of these needs later enters as `[RECOMMENDATION — requires CR]`.

## Test Summary
**The Test Case artifact holds the verdicts; this section states the surface and does not restate a per-case verdict.** After the Elaboration iteration 3 Architecture Test Execution the catalog carries 65 designed cases, TC-001..TC-065 — 19 Pass, one Fail (TC-056, Issue #27), 18 Partial, 24 Blocked, three Not run. The Fail is the single failing case the execution raised; every Blocked and Partial case is named with its cause in Architecture Test Execution Findings, which owns each verdict and each sub-assertion. No merged ref carries the mechanisms this execution measured: the verdicts were read at the composed candidate ref `feature/E3-R014-composition-root` — CI run 50650173709 at e94517a2, green — and the store cases at the head of `main`, run 50634013952 at 4734ab45. The integration the milestone waits on is held by Issue #26 and Issue #15.

Observation read at this iteration (2026-12-21), not carried from an earlier iteration:

| Signal | Observation | What it says about quality |
|---|---|---|
| Build of the project `.github/workflows/ci.yml` — the declared build of record | run 50516901981, commit 0c1a5bab, branch `main`, success, as the Integrator declared it; the pipeline run read live this turn is run 50654403330 at commit 8118d0ca on `main`, success (completed 2026-12-20 17:07:43Z) | The build environment produces the project's executable build and its test job provisions a PostgreSQL 18 and the Node 22 runtime the script harness needs |
| Head-of-`main` build state | Cited from the Risk List's R011 row, the observation's owner — not restated here | The R011 row carries the current observation and its avoid stage is the Integrator's Architecture Build; no result of this effort is recorded against a build until that stage establishes a successful run at the then-head of `main` |
| SCM issue tracker, all states | 23 issues — 22 open, one closed: twelve open change requests, and ten self-audit process defects triaged as non-CRs | The defect ledger is not empty; its content is listed in Defects and Incidents below |
| Test Case artifact | exists: 65 designed cases TC-001..TC-065, the Elaboration iteration 3 execution recorded — 19 Pass, one Fail (TC-056, Issue #27), 18 Partial, 24 Blocked, TC-043, TC-044 and TC-054 Not run | The test cases are designed and the three architecturally significant paths have executed; the verdict of each and the condition deciding it are owned by the Test Case artifact |

**The one failing result.** TC-056 **Fail** — the HR report page defaults a malformed month reference (year 0, month 13, month 0, a yearless request) to the current Europe/Madrid month and proceeds: the export action returns a CSV named for a month nobody asked for, with no inline refusal on the page. Raised as Issue #27. The fail is against the declared refusal path of UC-009 A8, and Issue #27 is its rework order.

**What the E-3 execution executed.** The LDAP read over the wire against the TCP stand-in (`StandInLdapServer`) including the entry whose job title and extension are empty — TC-012 and TC-014..TC-018 Pass; the CSV export contract in its eight columns, Madrid `HH:mm`, hours from the recorded times, empty-never-zero and `Corrected` Y/N — TC-020..TC-025, TC-027, TC-029, TC-030 and TC-032 Pass; the clocking day's pair and its refusal of a second effective row — TC-004 and TC-005 Pass; the one-effective-row-per-day rule at the store — TC-033 Pass. The evidence run is 50650173709 at e94517a2, cited from the Test Case artifact.

**The 24 Blocked and their four causes**, as the Test Case artifact names them, disjoint and summing to 24:

| Cause | Cases | Change request it names |
|---|---|---|
| No harness executes `clocking-retry.js` — the script is on the ref and no step runs it | 4 — TC-003, TC-047, TC-048, TC-050 | Issue #5 |
| The constraint exists in `0001_baseline.sql` and no insert fires it | 11 — TC-034, TC-035, TC-040, TC-058..TC-065 | Issues #17, #19 |
| No correction service (INT-002), no audit writer (INT-008) and no category assignment path on the ref | 3 — TC-031, TC-036, TC-039 | Issue #15 |
| A designed boundary with no assertion at the ref | 6 — TC-011, TC-041, TC-042, TC-045, TC-049, TC-053 | Issue #28 |

TC-064 and TC-065 sit under the constraint cause and additionally need the correction service: the chain two deep and the blank-reason refusal are asserted at the store first.

**The three Not run** — TC-043, TC-044, TC-054 — are the human-measured thresholds: their evidence source is human measurement on the corporate network (R010), and no deployed build exists.

**What the trace graph shows at this iteration.** Every `TC-NNN` carries `Tests` edges to the use case and the declared requirement, constraint or risk it verifies — TC-001 to UC-001, FR-001, AC-005, CON-001, NFR-001 and R008; TC-014 to UC-007, CON-006, CON-017 and R001; the UC-009 cases TC-020..TC-032 and TC-056, TC-057, TC-064 to UC-009. The Implementer's unit-test source files also carry `Tests` edges. Those are unit tests, not Test Cases: they carry no `TC-NNN`.

**Evidence state of the mechanisms this mission is accountable for.** R001 is executed over the wire at the composed candidate ref (TC-014 and TC-015 Pass) and not merged. R008 is proven at the store for the unique index and partially proven for the rest. R006's client half has no executed evidence. The CSV export contract executes at the contract level and its store-side month read is unasserted. The change request behind every Partial and Blocked case is recorded in the Test Case artifact's Architecture Test Execution Findings; the change requests themselves are listed in Defects and Incidents.

| Mechanism | Test Cases designed for it | Evidence state |
|---|---|---|
| R001 — the empty AD attribute | TC-012..TC-019, TC-051 | Executed over the wire at the composed candidate ref, TC-014 and TC-015 Pass; TC-013, TC-019, TC-051 Partial (Issue #28); not merged (Issue #26) |
| R006 — the clocking script inside Razor Pages | TC-001, TC-003, TC-047, TC-048, TC-050; TC-043, TC-044 | TC-001 **Partial** — the server half executes, the client half awaits the harness Issue #5 names; TC-003, TC-047, TC-048, TC-050 Blocked (Issue #5); TC-043 and TC-044 Not run — human measurement on the corporate network (R010) |
| R008 — the duplicate clocking POST | TC-002, TC-005, TC-033, TC-034 | TC-033 **Pass** — `ux_clocking_root` fired against the ephemeral PostgreSQL 18 (run 50650173709 at e94517a2, repeated at run 50634013952); TC-002 **Partial** — the repeated key proven at the store, the concurrent race asserted only against an in-process stand-in; TC-005 Pass; TC-034 Blocked — `ux_clocking_supersedes` never fired (Issue #17) |
| UC-009 — the CSV export contract | TC-020..TC-032, TC-052, TC-053, TC-056, TC-057, TC-064 | TC-020..TC-025, TC-027, TC-029, TC-030, TC-032 **Pass**; TC-056 **Fail** (Issue #27); TC-026, TC-028, TC-052, TC-057 Partial; TC-053, TC-064 Blocked; TC-031 Blocked (Issue #15) |
| R013 — the audit row names its subject | TC-040 | Blocked — `ck_audit_subject` never fired (Issue #17) |
| Append-only privilege (NFR-003) | TC-037 | **Partial** — `clocking_record` privilege proven on the live server; the `audit_record` half unasserted (Issue #19) |

**Consequence for this Evaluation Mission.** All three architecturally significant paths now carry executed results at the composed candidate ref, and one of them carries a Fail. Per Test Scope, a mechanism proven only on a candidate branch is not yet proven on the baseline: the verdicts are read at `feature/E3-R014-composition-root` because the head of `main` carries the store half only, and Issue #26 records that `iteration/E3` carries no commit. The evidence state of every other declared item in Test Scope remains *planned*.

**Evidence state of the declared items.** Executed in part or in full: CON-001 and the idempotency key of AC-005 at the store; the FR-009 CSV contract; the LDAP read of CON-006; the append-only privilege on `clocking_record`. Every other item listed in Test Scope is at *planned* — its evidence source is assigned, none executed. AC-005's client half — the held press and the 5-minute retry — is not executed, and binds to the harness Issue #5 names and to Transition T-1 for the boundary measure.

**What the mission does not claim.** That the portal works, that any requirement is met, or that any acceptance criterion is verified. It claims the basis on which those will be judged, the executed results it has observed at the refs they were read at, and the Fail the execution raised.

```plantuml
@startuml
title Portal — Elaboration evidence state: the architectural mechanisms and the Test Cases that decide each

skinparam classAttributeIconSize 0

class "R001 — empty AD attribute" as R1 {
  mechanism : COMP-010 LDAP gateway, COMP-006 directory search
  evidence state : executed over the wire at the composed candidate ref,
  run 50650173709 — TC-012, TC-014, TC-015, TC-016, TC-017, TC-018 Pass
  TC-013, TC-019, TC-051 Partial — Issue #28
  not merged — Issue #26
}

class "R006 — clocking script in Razor Pages" as R6 {
  mechanism : COMP-001 clocking page script, COMP-002 clocking POST
  criterion : page load under 3 s including the script,
  operation under 1 s, measured as the employee experiences it
  evidence state : TC-001 Partial — the server half executes,
  the client half awaits the harness Issue #5 names;
  TC-003, TC-047, TC-048, TC-050 Blocked — Issue #5;
  TC-043, TC-044 Not run — human measurement (R010)
}

class "R008 — duplicate clocking POST" as R8 {
  mechanism : COMP-011 unique idempotency key, client timestamp
  evidence state : TC-033 Pass — ux_clocking_root fired against the
  ephemeral PostgreSQL 18 (run 50650173709, repeated at 50634013952);
  TC-002 Partial — the repeated key proven at the store, the concurrent
  race asserted only against an in-process stand-in;
  TC-006, TC-007, TC-008, TC-009, TC-010 Partial;
  TC-034 Blocked — ux_clocking_supersedes never fired (Issue #17)
}

class "UC-009 — the CSV export contract" as R9 {
  mechanism : COMP-004 Clocking Report Export, INT-003
  evidence state : TC-020 to TC-025, TC-027, TC-029, TC-030, TC-032 Pass;
  TC-056 Fail — the malformed month is defaulted, not refused (Issue #27);
  TC-026, TC-028, TC-052, TC-057 Partial;
  TC-053, TC-064 Blocked
}

class "R013 — audit row names its subject" as R13 {
  mechanism : COMP-009 audit row, CLS-025 subject columns
  evidence state : TC-040 Blocked — ck_audit_subject never fired (Issue #17)
}

class "Test Case artifact — TC-001 to TC-065" as TC {
  owner : Test Designer
  verdict per case : recorded in Architecture Test Execution Findings,
  not restated here
  verdicts after the Elaboration iteration 3 execution :
  19 Pass, 1 Fail, 18 Partial, 24 Blocked, 3 Not run
  change requests : cited in Defects and Incidents,
  owned by the SCM issue tracker
}

R1 --> TC : verdict recorded in
R6 --> TC : verdict recorded in
R8 --> TC : verdict recorded in
R9 --> TC : verdict recorded in
R13 --> TC : verdict recorded in

note bottom of TC
  Read at CI run 50650173709 on feature/E3-R014-composition-root at e94517a2,
  the composed candidate ref — not the head of main (Issue #26). A result is
  recorded only against a run that describes the ref its assertion was read at;
  the head-of-main condition is owned by the Risk List's R011 row.
end note
@enduml
```
## Defects and Incidents
**The SCM issue tracker is the defect ledger of this effort, and it was read live at this iteration (2026-12-21): 23 issues returned, 22 open and one closed.** What the repository tracks, as the tracker records it:

**Open change requests — `cr:approved`, each with a CCB disposition.**

| Issue | What the tracker records | Severity | Priority | Assigned executor |
|---|---|---|---|---|
| Issue #15 | integration blocker — PRs #12, #13 and #10 refused with merge conflicts on the shared composition root `src/Portal.Web/Program.cs` | blocker | critical | Implementer |
| Issue #26 | Elaboration E3 integration blocked — `iteration/E3` carries no commit; PR #24 held at CHANGES_REQUESTED on Implementation Model#F7; the iteration-close pull request refused | blocker | critical | Implementer |
| Issue #8 | the CI pipeline provisions no PostgreSQL 18 and no stand-in directory — no constraint can fire and no LDAP bind can happen on the build | major | critical | Integrator |
| Issue #18 | `PostgresStoreIntegrationTests` returns without asserting when `PORTAL_TEST_POSTGRES` is absent — a run without the store reports green | major | critical | Tester |
| Issue #5 | the AC-005 retry path has no executed evidence — `clocking-retry.js` is asserted by substring on source text | major | high | Tester |
| Issue #6 | the CSV export (UC-009, FR-009) has no implementation on a merged ref — the store-side month read unasserted | major | high | Implementer |
| Issue #7 | the LDAP gateway never binds to a directory on a merged ref — the in-process stand-in replaces it (R001) | major | high | Tester |
| Issue #17 | `ux_clocking_supersedes`, `ux_news_item_featured`, `trg_news_item_featured_clear`, `ck_audit_subject` and `ck_audit_clocking_carries_value_and_reason` never fire — asserted as SQL text only | major | high | Tester |
| Issue #19 | `trg_clocking_record_guard` and the remaining baseline constraints never fire — the day rule is proven in C# only, not at the store | major | high | Tester |
| Issue #27 | the HR report page defaults a malformed month reference instead of refusing it — TC-056 fails at the composed candidate ref | major | high | Implementer |
| Issue #28 | twelve designed Test Case boundaries carry no assertion at the composed candidate ref — TC-011, TC-013, TC-019, TC-041, TC-042, TC-045, TC-046, TC-049, TC-051, TC-052, TC-053, TC-057 | major | high | Tester |
| Issue #20 | branch `feature/E2-uc009-clocking-report-export` matches no published branch pattern | minor | low | Implementer |

**Closed this cycle — `cr:complete`.**

| Issue | What the tracker records | Verification checkpoint the closure cites |
|---|---|---|
| Issue #4 | `deploy/sql/0001_baseline.sql` aborted on a fresh PostgreSQL 18 — four GRANTs named a role the file never creates | the migration applies on a fresh PostgreSQL 18 and the two unique indexes fire (Issues #17, #19; PR #11 merged) |

**Open self-audit process defects — `process-defect`, not change requests.** Issues #9, #14, #21, #22, #23, #25, #29, #30, #31 and #32 were raised by IARI's self-audit of a role's recorded tool calls. They carry no CR label and no CCB disposition; they are triaged as the tracker records them. #29 and #30 are Elaboration iteration 3 records; #31 and #32 are Elaboration iteration 4 records.

**Reading of the ledger.** Issues #4..#8 were raised from Architecture Test Execution in Elaboration iteration 1; Issues #17, #18 and #19 from the Elaboration iteration 2 execution; Issues #27 and #28 from the Elaboration iteration 3 execution at the composed candidate ref. Issue #15 is the Integrator's integration blocker of Elaboration iteration 2 and Issue #26 the Elaboration E-3 integration blocker; both name the subsystems they hold — UC-001, UC-007 and UC-009. Priority is the Change Control Manager's; the Change Request artifact is the registry of the CCB dispositions and the SCM tracker carries the live state, which is read per iteration rather than carried forward.

**What the findings ledger holds is not a defect record.** The review lenses' findings on the artifacts are a review record against those artifacts; they are where the unexercised mechanisms were named, and the change requests that carry those mechanisms into this tracker are the issues above. They are not test results and not defect records of this effort.

**A defect enters this ledger from a Test Case result** — a failure, or a case that cannot be executed because the mechanism it names is absent or unexercised. **The defect ledger is the SCM issue tracker** — one record per defect, carrying its state, its labels, the Test Case that showed it and the build run that proves the fix. No second defect ledger is kept. Priority is the Change Control Manager's; the test effort contributes the reproduction, the Test Case and the severity evidence.

```plantuml
@startuml
title Portal — defect lifecycle: a change request in the SCM issue tracker

[*] --> New : a Test Case fails and the expected behaviour is a\nstated requirement or constraint
New --> Assigned : Change Control Manager assigns priority
Assigned --> Fixed : fix implemented and integrated
Fixed --> Verified : the failing Test Case and the iteration's\nregression set re-run and pass
Verified --> Closed : the run that proves the fix is cited
Verified --> Assigned : the regression set fails
Assigned --> Rejected : not a defect — the behaviour is declared
Rejected --> [*]
Closed --> [*]

note right of New
  One record per defect in the SCM issue tracker.
  No second defect ledger exists.
end note
note right of Assigned
  Priority is the Change Control Manager's;
  the test effort contributes the reproduction,
  the Test Case and the severity evidence.
end note
@enduml
```

```plantuml
@startuml
title Portal — defect lifecycle: the SCM issue tracker is the only defect ledger

start

:Test Case fails —
expected behaviour stated by a declared requirement or constraint;

:Raise a change request in the SCM issue tracker;
note right
  One record per defect: its state, its labels,
  the Test Case and the build run that showed it.
  No separate defect ledger is kept.
end note

:Change Control Manager assigns priority;
note right
  Priority is the Change Control Manager's.
  The test effort contributes the reproduction and the severity evidence.
end note

if (does the fix change declared scope or a constraint?) then (yes)
  :The CCB decides — a change request, not a test decision;
else (no)
  :Fix implemented and integrated;
endif

:Re-run the failing Test Case and the iteration's regression set;

if (does it pass?) then (yes)
  :Close the change request, citing the run that proves it;
else (no)
  :The change request stays in the tracker;
endif

:Outcome reported in the Test Evaluation Summary;
stop
@enduml
```

```plantuml
@startuml
title Portal — the defect ledger at this iteration: the SCM issue tracker, read live (2026-12-21)

skinparam classAttributeIconSize 0

package "Open change requests — cr:approved" as CRS {
  class "Issue #15" as I15 {
    severity : blocker
    priority : critical
    executor : Implementer
  }
  class "Issue #26" as I26 {
    severity : blocker
    priority : critical
    executor : Implementer
  }
  class "Issue #8" as I8 {
    severity : major
    priority : critical
    executor : Integrator
  }
  class "Issue #18" as I18 {
    severity : major
    priority : critical
    executor : Tester
  }
  class "Issue #5" as I5 {
    severity : major
    priority : high
    executor : Tester
  }
  class "Issue #6" as I6 {
    severity : major
    priority : high
    executor : Implementer
  }
  class "Issue #7" as I7 {
    severity : major
    priority : high
    executor : Tester
  }
  class "Issue #17" as I17 {
    severity : major
    priority : high
    executor : Tester
  }
  class "Issue #19" as I19 {
    severity : major
    priority : high
    executor : Tester
  }
  class "Issue #27" as I27 {
    severity : major
    priority : high
    executor : Implementer
  }
  class "Issue #28" as I28 {
    severity : major
    priority : high
    executor : Tester
  }
  class "Issue #20" as I20 {
    severity : minor
    priority : low
    executor : Implementer
  }
}

package "Open self-audit process defects — not change requests" as SA {
  class "Issues #9, #14" as I914 {
    roles : Reviewer, Code Reviewer
  }
  class "Issues #21, #22, #23, #25" as I2125 {
    roles : Reviewer, Implementer, Code Reviewer
  }
  class "Issues #29, #30" as I2930 {
    roles : Reviewer
  }
  class "Issues #31, #32" as I3132 {
    roles : Implementer, Code Reviewer
  }
}

package "Closed — cr:complete" as CL {
  class "Issue #4" as I4 {
    verification : the migration applies on a fresh
    PostgreSQL 18 and the two unique indexes fire
  }
}

class "SCM issue tracker — the only defect ledger" as LEDGER {
  live read : 23 issues — 22 open, 1 closed
  read : at this iteration, 2026-12-21
  priority owner : Change Control Manager
}

I15 --> LEDGER
I26 --> LEDGER
I8 --> LEDGER
I18 --> LEDGER
I5 --> LEDGER
I6 --> LEDGER
I7 --> LEDGER
I17 --> LEDGER
I19 --> LEDGER
I27 --> LEDGER
I28 --> LEDGER
I20 --> LEDGER
I914 --> LEDGER
I2125 --> LEDGER
I2930 --> LEDGER
I3132 --> LEDGER
I4 --> LEDGER

note bottom of LEDGER
  Priority is the Change Control Manager's; the executor named on each
  change request is the assigned label the tracker carries.
  No second defect ledger is kept.
end note
@enduml
```
## Conclusions
**Mission verdict — Elaboration: MISSION NOT YET MET.** The Evaluation Mission is declared, the boundary is scoped once, and the test types, configurations and thresholds the architecture milestone is judged on are stated. The three architecturally significant paths now carry executed results at the composed candidate ref — the LDAP read over the wire, the CSV export contract, and the clocking day's pair with the store's one-effective-row rule — and one of them carries a Fail. None of those results is on a merged ref: the milestone's own condition, an executable architecture on the head of `main`, is not met (Issue #26, Issue #15). The Test Case artifact carries the 65 designed cases TC-001..TC-065 with the Elaboration iteration 3 execution recorded — 19 Pass, one Fail (TC-056, Issue #27), 18 Partial, 24 Blocked, three Not run — and it owns each verdict and the condition that decides it.

**Observation of this iteration.** The declared build of record is run 50516901981 at commit 0c1a5bab (`main`, success), as the Integrator declared it; the pipeline run read live this turn is run 50654403330 at commit 8118d0ca on `main`, success (completed 2026-12-20 17:07:43Z). The head-of-`main` build state is cited from the Risk List's R011 row — the row owns the observation and its avoid stage is the Integrator's Architecture Build. The SCM issue tracker was read live at this iteration: 23 issues returned, 22 open and one closed (Issue #4, `cr:complete`), listed in Defects and Incidents.

**Evidence state.** Executed at CI run 50650173709 on `feature/E3-R014-composition-root` at e94517a2, and for the store cases at run 50634013952 on `main` at 4734ab45: the LDAP read over the TCP stand-in with the empty-attribute entry (TC-014 and TC-015 Pass), the CSV export contract (TC-020..TC-025, TC-027, TC-029, TC-030 and TC-032 Pass, with TC-056 Failing on Issue #27), the clocking day's pair and the refusal of a second effective row (TC-004 and TC-005 Pass), and `ux_clocking_root` firing on the live PostgreSQL 18 (TC-033 Pass). R001 is executed over the wire and not merged; R008 is proven at the store for the unique index; R006's client half and the audit subject constraint have no executed evidence. The change requests carrying the unexercised mechanisms are Issues #5, #6, #7, #15, #17, #18, #19, #26, #27 and #28; the two integration blockers name the subsystems they hold. A stand-in that impersonates an adapter does not exercise it, and a constraint that was never fired is not proven.

**Testability assessment.** Of the declared items, the portal's own behaviour — clocking, news, directory, category link, CSV contract, audit rows, authorization, UI baseline — is closable by the team's Test Cases against the CON-017 stand-ins and the hosted CI. The response-time thresholds, network reachability and the five acceptance criteria tied to 200 employees are closable only by human measurement on Infrastructure's estate, and are bound to Transition T-1. The operational constraints (CON-010, CON-014, CON-015, CON-016, CON-020) and COMP-012's PortalEndpoint binding (NFR-007) are verified by inspection of the record and get no Test Case. No declared item was found untestable for a reason the team could fix.

**Test scope boundary.** The twelve components COMP-001..COMP-012 the Software Architecture Document declares are the units under test; the evidence seam is named per component family in Test Scope, including COMP-012's PortalEndpoint closed by inspection of the record. The twelve mechanisms SS-01..SS-12 of the Supplementary Specification are the cross-cutting surface the mission scopes, SS-12 (Clocking correction rule, CON-002) included.

**What closes the gap this iteration.** The verdicts must be re-read at a merged ref: Issue #26's rework on PR #24, the merge into `iteration/E3`, the rebase Issue #15 orders so PRs #10, #12 and #13 compose over one composition root, the Integrator's Architecture Build at the then-head of `main`, and the re-execution of the 65 cases there. A Test Case result recorded against a run that does not describe the then-head of `main` does not close an exit criterion — the condition is the Risk List's R011 row. The Fail is carried by Issue #27, the unasserted boundaries by Issue #28, the script harness by Issue #5, the store constraint assertions by Issues #17 and #19, and the correction and audit paths by Issue #15. NFR-001's two thresholds stay bound to the human measurement that closes them (R010), and AC-001..AC-005 stay bound to Transition T-1. A failing Test Case is raised as a defect in the SCM issue tracker, with the Change Control Manager assigning priority.

```plantuml
@startuml
title Portal — Elaboration Evaluation Mission: from the design baseline to executed evidence

start

:Architecture baseline — the mechanisms of the three High-volatility
use cases resolved to a concrete solution inside the pinned stack;

:Test Manager — Evaluation Mission declared, thresholds and
test configurations named;

:Test Designer — TC-NNN for the architectural mechanisms of
UC-001, UC-007 and UC-009, each case Tests the use case it verifies;
note right
  AC-005 retry and duplicate rejection is the mandatory Test Case:
  a press held and retried for up to 5 minutes, stored with the
  client timestamp, a duplicate rejected by its idempotency key.
end note

:Mechanisms merged onto the integration branch and built at the
then-head of main — the Integrator's Architecture Build;

:Tester — Architecture Test Execution against the CON-017 stand-ins
on the hosted CI, a stand-in OIDC issuer, a stand-in directory over the wire,
an ephemeral PostgreSQL 18 instance;

if (does the mechanism hold?) then (yes)
  :Result recorded against the Evaluation Mission in the Test Case artifact;
else (no)
  :Defect raised in the SCM issue tracker;
  :Change Control Manager assigns priority;
endif

:Test Analyst — coverage over the three architecturally significant use cases,
a gap is a finding and not a waiver;

:LCA milestone review — the mission verdict is the review's and the
stakeholder's, not the test effort's;

stop
@enduml
```
