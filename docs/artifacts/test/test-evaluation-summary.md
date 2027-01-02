## Document Control

Phase: Inception
Status: Draft — Initial Evaluation Mission and Baseline (product test execution not yet applicable)
Milestone Target: Lifecycle Objectives (LCO) — end-of-Inception milestone (not yet achieved)

## Test Scope

The **Test Plan** optional artifact is **not produced**: `get_optional_artifact_triggers` reports `fired: false` (trigger: formal delivery / regulatory audit / contractual test reporting; Development Case §Optional Artifact Triggers). Per the Development Case and Iteration Plan, per-iteration testing scope lives in the **Iteration Plan**, and this **Test Evaluation Summary** carries the initial **Evaluation Mission**, testing risks, testability assessment and observed SCM quality baseline. It is updated at each iteration's evaluation point once there are test results to record.

### Evaluation Mission

**Mission for Inception Iteration 1 (current):** establish that the declared scope (FR-001 to FR-013, NFR-001 to NFR-006, AC-001 to AC-005, CON-001 to CON-020) is testable within the declared constraints, that the build/CI baseline executes automated tests on hosted CI against stand-ins only (CON-008, CON-014), and that the verification strategy, resources, regression policy and defect workflow are ready for Elaboration executable-architecture testing. Inception Iteration 1 does **not** implement production use-case code (Iteration Plan), so this mission verifies testability and environment readiness, not product behavior.

**Mission across the lifecycle (Elaboration → Construction → Transition):** provide stakeholder decision-makers (STK-001 sponsor, Management Reviewer at milestones) with evidence-based verdicts on whether each iteration's increment and, at Transition, the release candidate are acceptable against declared use-case scenarios, non-functional thresholds and acceptance criteria — achieving an **acceptable Evaluation Mission**, not a perfection standard of zero defects or 100% coverage.

| Mission Element | Commitment |
|---|---|
| Objectives | Verify every declared Must use-case flow and cross-cutting mechanism against stand-ins; verify declared NFR thresholds with their specified measurement boundaries; verify AC-001 to AC-005 with the required evidence type; protect delivered increments with mandatory per-iteration regression. |
| Scope focus | Highest technical and business risk first (SAD priorities): UC-001/FR-013 offline retry and idempotency, UC-011/R001 LDAP projection and empty attributes, MECH-01/MECH-02 OIDC and two-level authorization, then UC-004 CSV exactness, UC-005/NFR-004 audit atomicity, FR-010 single-featured concurrency, and remaining read-side UCs. |
| Resource strategy | One hosted CI build/test environment (CON-008) plus one corporate-network browser verification path for NFR-001/CON-011/acceptance checks; team-controlled OIDC and LDAP stand-ins and ephemeral PostgreSQL 18 (CON-014, CON-003); test roles design/run/judge while Implementer writes and pushes all test code under `tests/` (`docs/CONTRIBUTING.md`). |
| Monitoring approach | SCM issue tracker is authoritative for defects and CRs (`scm_list_issues`, labels `change-request`, `nature:defect`, `severity:*`, `priority:*`, `cr:*`); CI status from `scm_get_build_status` on `.github/workflows/ci.yml`; coverage tracked against UC-001 to UC-012, FR-001 to FR-013, NFR-001 to NFR-006 and AC-001 to AC-005. |
| Stakeholder agreement | Proposed here for LCO milestone review. Stakeholder confirmation of LCO and sanction to advance are asked once by the Management Reviewer (never by Test Manager). Subsequent per-iteration missions are confirmed through the iteration/milestone review cycle. |

### Test Workflow

```plantuml
@startuml
title Initial Test Workflow — Per-Iteration Evaluation Mission to Verdict (Inception to Transition)

skinparam activity {
  BackgroundColor #FFFFFF
  BorderColor #145A82
  ArrowColor #1B2733
}
skinparam swimlane {
  BorderColor #145A82
}

|Test Manager|
start
:Define iteration Evaluation Mission
(objectives, UC scenario scope, NFR focus,
entry/exit criteria, regression set, resources);
:Confirm Development Case optional triggers
(Test Plan trigger false -> scope lives in
Iteration Plan and Test Evaluation Summary);
:Publish mission and monitor SCM signals
(CI runs via scm_get_build_status,
defect CRs via scm_list_issues);

|Test Designer|
:Derive test ideas and Test Cases (TC-NNN
assigned by Test Designer only) from
UC-001..UC-012, FR-001..FR-013, NFR-001..NFR-006,
AC-001..AC-005 and Supplementary Spec rules;
:Specify stand-in fixtures: HR and non-HR group
claims (NFR-005), 3 offices with empty job title
and empty extension (R001, CON-014),
Europe/Madrid boundary instants (FR-004);

|Implementer|
:Write and push automated test code under tests/
only (test roles design, run and judge tests
and push no code — docs/CONTRIBUTING.md);
:Commit on feature/iteration branch and open PR;

|Hosted CI / SCM|
:Sync Portal.sln from src/ and tests/ projects;
:dotnet restore and dotnet build Release (net10.0);
:dotnet test against test OIDC issuer stand-in,
LDAP stand-in and PostgreSQL 18 test DB
(CON-008, CON-014 — never real Keycloak or AD);

|Tester / Test Analyst|
:Execute scheduled manual, browser (Chrome/Edge,
CON-011), fault-injection, accessibility (NFR-006)
and direct-SQL audit checks (NFR-004, Thin Plug-in 3);

|Hosted CI / SCM|
if (Automated build/tests and scheduled checks pass?) then (no)
  |Tester / Test Analyst|
  if (Product defect confirmed?) then (yes)
    :Raise SCM issue with change-request,
    nature:defect and severity:* label
    (Tester raises; CCM alone assigns priority:*);
    note right
      Defect lifecycle follows SCM labels:
      cr:logged -> cr:approved -> cr:assigned
      -> verified -> cr:complete (see state machine).
      Architectural impact parks at
      needs-architect-review until architect decision.
    end note
    |Implementer|
    :Fix only under approved CR carrying
    assigned:role-kebab label;
    :Add or update regression test under tests/;
    |Hosted CI / SCM|
    :Re-run failed tests AND full iteration
    regression suite on integrated branch;
  else (no — test or fixture defect)
    |Test Designer|
    :Correct test specification;
    |Implementer|
    :Correct test code/fixture under tests/;
    |Hosted CI / SCM|
    :Re-run CI build and test jobs;
  endif
  stop
else (yes)
endif

|Tester / Test Analyst|
:Run iteration regression suite covering all
previously delivered use cases (mandatory every
iteration — no regression omission);

|Test Manager|
if (Iteration Evaluation Mission exit criteria met?
(scope scenarios verified, regression green,
no unresolved blocker/major defect holding
iteration scope, scheduled NFR evidence recorded)) then (yes)
  :Record mission verdict MET (for this iteration scope)
  in Test Evaluation Summary with observed SCM run ids,
  commit SHAs and issue references;
else (no)
  :Record mission verdict NOT MET with unmet scenarios,
  open defect exposure and residual risk;
  :Recommend remediation via CRs — never cut or defer
  declared scope to pass (CON-009);
endif

|Infrastructure + HR (human)|
:CON-014 gate (Elaboration only): validate real Keycloak
and real AD outside team execution; feedback before
Elaboration close (estimate NONE, 14-day queue ceiling,
queue days tracked apart from agent time);
:Feedback requiring change enters via CR to CCM;

|Test Manager|
:Feed iteration results and measured actuals to
Iteration Assessment and next Evaluation Mission;
note right
  Milestone confirmation (LCO, LCA, IOC, PR) is asked
  once by Management Reviewer — never by Test Manager.
  LCO is not achieved by this workflow alone.
end note
stop
@enduml
```

### Coverage and Verification Strategy

```plantuml
@startuml
title Test Coverage and Verification Level Map — Use Cases, Mechanisms, NFRs and Acceptance Criteria

left to right direction
skinparam packageStyle rectangle
skinparam componentStyle rectangle

package "Declared Scope (Work Order)" as Scope {
  package "Use Cases (UC-001..UC-012)" {
    usecase "UC-001 Clock In/Out\n(FR-001, FR-013)" as UC01
    usecase "UC-002 Own History\n(FR-002)" as UC02
    usecase "UC-003 All Clockings\n(FR-003)" as UC03
    usecase "UC-004 Export CSV\n(FR-004)" as UC04
    usecase "UC-005 Correct/Insert\n(FR-005)" as UC05
    usecase "UC-006 Read/Filter News\n(FR-006)" as UC06
    usecase "UC-007..UC-010\nNews Write (FR-007..010)" as UC07_10
    usecase "UC-011 Search Dir\n(FR-011)" as UC11
    usecase "UC-012 Category\n(FR-012)" as UC12
  }
  package "Cross-Cutting & NFRs" {
    usecase "MECH-01 / MECH-02\nOIDC + AuthZ (NFR-005)" as MECH12
    usecase "MECH-03 Audit\n(NFR-004)" as MECH3
    usecase "MECH-04 Retry\n(FR-013, AC-005)" as MECH4
    usecase "NFR-001 / NFR-002\nPerformance" as NFRPerf
    usecase "NFR-003 Availability\n& Fault Tolerance" as NFRRel
    usecase "NFR-006 Accessibility\n+ CON-019 / CON-020" as NFRA11y
  }
  package "Acceptance Criteria" {
    usecase "AC-001 Unaided clock" as AC1
    usecase "AC-002 Unaided publish" as AC2
    usecase "AC-003 Lookup < 10 s" as AC3
    usecase "AC-004 80% untrained" as AC4
    usecase "AC-005 Offline <= 5 min" as AC5
  }
  package "Declared Risks" {
    usecase "R001 AD attributes\n(exposure 9)" as R001
    usecase "R002 Excel habit\n(exposure 6)" as R002
  }
}

package "Verification Levels (Test Designer designs; Implementer codes tests/)" as Levels {
  component "L1 Unit Tests\nPortal.Application rules\n(CSV, retry window, news,\nauthz policy, category)" as L1
  component "L2 HTTP Integration Tests\nWebApplicationFactory +\ntest OIDC issuer + LDAP\nstand-in + PostgreSQL 18" as L2
  component "L3 Direct-SQL Audit Checks\nPostgreSQL queries on\naudit_records (NFR-004)" as L3
  component "L4 Browser & Fault-Injection\nChrome/Edge (CON-011),\nlocalStorage, network drop,\nconcurrency, no-cache" as L4
  component "L5 UI / Accessibility /\nUsability & Timed Tasks\nCON-019 tokens, NFR-006,\nAC-001..AC-004" as L5
  component "L6 Human Real-System Gate\nInfrastructure + HR on real\nKeycloak/AD (CON-014)" as L6
}

UC01 --> L1
UC01 --> L2
UC01 --> L4
UC02 --> L2
UC03 --> L2
UC04 --> L1
UC04 --> L2
UC05 --> L2
UC05 --> L3
UC06 --> L2
UC06 --> L4
UC07_10 --> L1
UC07_10 --> L2
UC07_10 --> L3
UC07_10 --> L4
UC11 --> L2
UC11 --> L4
UC12 --> L2
UC12 --> L3

MECH12 --> L2
MECH3 --> L3
MECH4 --> L1
MECH4 --> L4
NFRPerf --> L4
NFRRel --> L4
NFRA11y --> L5

AC1 --> L5
AC2 --> L5
AC3 --> L5
AC4 --> L5
AC5 --> L4

R001 --> L2
R001 --> L6
R002 --> L5

L6 ..> L2 : feedback deltas enter via CR\nand re-verify on stand-ins (CON-014)

note bottom of Levels
  Phase allocation (Iteration Plan roadmap):
  - Inception I1: specification/architecture testability review + CI smoke baseline only.
  - Elaboration I1: L1/L2/L4 on UC-001, UC-011, MECH-01/02/04 (executable architecture).
  - Elaboration I2: L1/L2/L3/L4 on UC-004, UC-005, UC-007..UC-010, UC-012 + L6 human gate intake.
  - Construction I1: full L1..L5 on UC-001, UC-002, UC-006, UC-011, UC-012 + regression.
  - Construction I2: full L1..L5 on UC-003, UC-004, UC-005, UC-007..UC-010 + full regression.
  - Transition I1: AC-001..AC-005, NFR-001..NFR-006 acceptance + full regression + handover evidence.
end note
@enduml
```

Strategy rules that the diagrams do not express:
- **Golden-file CSV verification (`FR-004`):** compare exported bytes/rows against golden expectations covering exact header order, `Europe/Madrid` month bounds (including DST transition months and `23:59:59` fractional seconds via half-open `[start, nextMonthStart)` bounds per SAD), `HH:mm` formatting, `HoursWorked` computed from exact recorded instants (`08:02:50`–`17:03:10` → `9.01`, never `9.02` from rounded display strings), empty `ClockOut`/`HoursWorked` on missing clock-out (never `0.00`), `Corrected` `Y`/`N` derived from committed correction audit rows, and omission of clocking-free days.
- **Fault injection over happy-path-only checks (`FR-013`, `NFR-003`, `NFR-004`):** network drop and restore at 4 min 59 s vs. ≥ 5 min from `t_press`, page reload after expiry (no resumed auto-POST), concurrent duplicate POSTs with the same idempotency key (exactly one row), forced business-write rollback (zero orphan audit rows), concurrent feature swaps (`COUNT(is_featured = true) <= 1`), and LDAP unavailability (clean "no connection" / unavailable message, zero cached employee copies, clock press still succeeds without LDAP per SAD).
- **Server-side authorization checks (`NFR-005`):** UI button hiding is never accepted as authorization evidence; every HR endpoint is tested by direct URL/POST with a non-HR token expecting denial (`403` or access-denied), and own-clockings queries are tested for cross-employee isolation. Changing worker category must never change any authorization outcome.
- **UI authority and accessibility (`CON-019`, `CON-020`, `NFR-006`):** visual conformance is checked against `docs/inputs/employee-portal-design.html`; `NFR-006` overrides sub-AA mockup details (interactive chips rendered as keyboard-focusable controls with `>= 40px` hit area and AA-compliant palette pairings per Supplementary Specification and SAD). All user-facing text is English.

### Use-Case and Requirement Testability Assessment

Every declared functional requirement, non-functional requirement and acceptance criterion is testable within declared constraints, subject to the stated verification boundary. None requires an undeclared tool, environment or scope addition.

| Declared Element | Testable? | Verification Method and Level | Phase / Iteration of Closure Evidence | Testability Conditions / Boundaries |
|---|---|---|---|---|
| FR-001 / UC-001 Clock In or Out | Yes | L1 status toggle rules; L2 authenticated POST with `t_press` and `K`; L4 browser button state, confirmation and `< 1 s` online round trip (`NFR-002`) | Elaboration I1 (slice), Construction I1 (full), Transition I1 (acceptance) | Test OIDC issuer stand-in and PostgreSQL 18; online path must not depend on LDAP read (SAD) |
| FR-002 / UC-002 View Own Clocking History | Yes | L2 query scoped to authenticated AD user id; current `Europe/Madrid` month; empty month and missing clock-out (`—` / open state) cases | Construction I1, Transition I1 | Stand-in users with distinct clocking histories; cross-employee isolation asserted |
| FR-003 / UC-003 View All Employee Clockings | Yes | L2 HR-group token succeeds, non-HR token denied; live LDAP identity projection; AD-down and unknown-AD-id alternatives | Construction I2, Transition I1 | LDAP stand-in with HR/non-HR users; no local employee table (`CON-012`) |
| FR-004 / UC-004 Export Monthly Clocking CSV | Yes | L1 golden-file formatter tests; L2 end-to-end CSV download with AD identities, category map and correction audit linkage; A3 non-HR denial; A4 AD-down failure | Elaboration I2 (rules slice), Construction I2 (full), Transition I1 | Real PostgreSQL 18 for audit linkage; `TimeZoneInfo` `Europe/Madrid` verified on target host (SAD) |
| FR-005 / UC-005 Correct or Insert Clocking | Yes | L2 HR-only correction/insertion, blank-reason and invalid-time-order rejection; L3 direct-SQL audit check (who, when, previous value, reason); rollback atomicity | Elaboration I2 (audit slice), Construction I2 (full), Transition I1 | Direct SQL access to test PostgreSQL 18 (Thin Plug-in 3); `previous_value` null only on pure insert |
| FR-006 / UC-006 Read and Filter News | Yes | L2 newest-first published-only query and category filter (`General`, `HR`, `IT`, `Events`); L4 banner presence/absence and offline "no connection" with zero local cache | Construction I1, Transition I1 | Browser storage inspection (`localStorage`, `sessionStorage`, IndexedDB, Cache Storage, service workers) |
| FR-007 / UC-007 Publish News | Yes | L2 field/category validation, optional featured flag atomic swap, non-HR denial; L3 audit author + timestamp; L5 unaided HR publish (`AC-002`) | Construction I2, Transition I1 | Human HR participant (or STK-001 delegate) for unaided `AC-002` evidence |
| FR-008 / UC-008 Edit News | Yes | L2 edit without republish, featured set/clear during edit, validation failure writes nothing; L3 audit who + when | Construction I2, Transition I1 | Direct-SQL audit verification |
| FR-009 / UC-009 Unpublish News | Yes | L2 hidden from employee feed/banner, row retained in DB (never deleted), non-HR denied; L3 audit author + timestamp | Construction I2, Transition I1 | Assert news row count unchanged and no `DELETE` behavior; no auto-featuring of another item |
| FR-010 / UC-010 Feature or Unfeature News | Yes | L1/L2 set/clear and zero-featured state; L4 concurrent feature requests asserting at most one featured row after commit; L3 audit | Elaboration I2 (invariant slice), Construction I2 (full) | Real PostgreSQL 18 partial unique index and transaction locking (not an in-memory provider) |
| FR-011 / UC-011 Search Employee Directory | Yes | L2 LDAP search by name/department/office and category filter, seven fields, empty job title/extension rendered `—` (`R001`), AD-down "no connection"; L5 timed lookup `< 10 s` (`AC-003`) | Elaboration I1 (LDAP slice), Construction I1 (full), Transition I1 (`AC-003`) | Stand-in seeded across 3 offices with empty job title/extension (`CON-014`); timed human task for `AC-003` |
| FR-012 / UC-012 Assign Worker Category | Yes | L2 HR-only assign/clear from directory screen, non-HR denied, AD untouched, permissions unchanged; L3 audit author + timestamp | Construction I1, Transition I1 | Configurable category options (`Full-time`, `Part-time`, `Contractor`, `Intern` initially per `CON-019`) |
| FR-013 (flow of UC-001, `MECH-04`) Retry Offline Clocking | Yes | L1 retry-window state machine; L4 browser `localStorage` queue, 4m59s vs. ≥5m boundary, reload non-resumption, duplicate `K` concurrency, directory/news offline no-cache checks | Elaboration I1 (executable architecture), Construction I1 (full browser), Transition I1 (`AC-005`) | Browser automation / manual DevTools network control on Chrome and Edge; server never rejects `t_press` by age (`MECH-04`) |
| NFR-001 Page Load `< 3 s` | Yes, with boundary condition | L4 browser navigation timing from `navigationStart` to page displayed and usable (including clocking script interactivity) on current Chrome and Edge | Construction I1/I2, Transition I1 | **Must be measured on the corporate network** (`NFR-001-R1`). Hosted CI (`ubuntu-latest`, outside corporate network) and server response times alone cannot close `NFR-001` |
| NFR-002 Clock In/Out `< 1 s` | Yes | L4 online POST round trip from fetch dispatch to confirmation rendered; L2 server timing as diagnostic sub-target only | Elaboration I1 (indicative), Construction I1, Transition I1 | Measured online under normal corporate network conditions; offline retry governed by 5-minute window |
| NFR-003 Availability & Fault Tolerance | Yes (fault tolerance); operational window observed in production | L4 fault-injection suite (`NFR-003-R2` items a–e); production Mon–Fri 07:00–19:00 availability observed by Infrastructure | Fault tolerance: Elaboration I1–I2, Construction; window: Transition / post-handover operation | 24/7 and clustering are not required; production monitoring belongs to Infrastructure (`CON-016`) |
| NFR-004 Audit Traceability | Yes | L3 direct-SQL queries on PostgreSQL for every audited action, field discipline (`previous_value`/`reason` only for clocking correction/insertion), atomic rollback, no audit UI route, no purge job | Elaboration I2, Construction I2, Transition I1 | Test PostgreSQL 18; no in-portal audit screen exists to test (`NFR-004-R8`) |
| NFR-005 Authorization Model | Yes | L2 stand-in OIDC tokens with/without configured HR group claim across all HR endpoints and own-clockings scope; category-change non-authorization check | Elaboration I1, Construction I1–I2, Transition I1 | Real Keycloak group claim type/value mapping confirmed by `CON-014` human validation before Elaboration close |
| NFR-006 UI Accessibility | Yes | L5 automated contrast and target-size checks plus manual keyboard-only walkthroughs of UC-001, UC-006, UC-011 and HR actions; visible focus check | Construction I1–I2, Transition I1 | `NFR-006` thresholds govern over sub-AA mockup chip size/color pairings (`CON-019` reconciliation in Supp Spec / SAD) |
| AC-001 Unaided clock in/out | Yes | L5 unassisted task test on implemented UC-001 in Chrome and Edge | Construction I1 (verification), Transition I1 (acceptance) | Human participant unassisted by HR/development team for acceptance evidence |
| AC-002 Unaided HR news publish | Yes | L5 unassisted HR publish task test with direct-SQL audit check | Construction I2, Transition I1 | Human HR participant (STK-001 or HR AD group member) |
| AC-003 Colleague phone/email `< 10 s` | Yes | L5 timed human lookup task from directory screen open to locating target extension/email | Construction I1, Transition I1 | Corporate-network browser and reachable LDAP (stand-in for team tests; real AD in human validation/production) |
| AC-004 80% untrained clocking | Yes | L5 untrained usability session measuring share of participating untrained employees completing at least one clocking with no prior training | Construction I1 (usability check), Transition I1 (acceptance evidence) | Requires untrained human participants coordinated with STK-001; participant count fixed in test design with sponsor (not invented here). Post-launch `BG-003` adoption is tracked by sponsor |
| AC-005 Offline clocking ≤ 5 min & no local cache | Yes | L4 automated browser fault-injection and storage inspection suite (`FR-013-R1` to `FR-013-R6`) | Elaboration I1 (slice), Construction I1 (full), Transition I1 (acceptance) | Clocking page open (or reloaded) during outage per no-service-worker constraint (`ADR-002`) |

Business goals `BG-001` (50% HR time reduction), `BG-002` (100% elimination of Excel for new clockings) and `BG-003` (80% adoption within 3 months) are **business outcomes**, not pre-release test cases: tests verify their product enablers (HR self-service reporting/correction, no Excel import per `CON-017`, self-service clocking usability and offline resilience), while post-go-live realization is measured by STK-001 in operation.

### Per-Iteration Testing Scope, Entry and Exit Criteria

Detailed numeric acceptance thresholds are not redefined here; tests apply the declared thresholds in FR/NFR/AC and Supplementary Specification verbatim. Exit criteria below are mission-level go/no-go rules, not a zero-defect standard.

| Iteration | New Test Scope (Evaluation Mission Focus) | Mandatory Regression Scope | Entry Criteria | Mission Exit Criteria (Go/No-Go for Iteration Scope) |
|---|---|---|---|---|
| Inception I1 (current) | Testability review of all 12 UCs, NFRs and ACs; CI smoke baseline observation; Evaluation Mission definition | CI build + smoke test on `main` via `.github/workflows/ci.yml` | Vision, Use-Case Model, Supp Spec, Risk List, Iteration Plan, SAD and build environment available | Evaluation Mission documented; all declared requirements assessed testable with named boundaries; CI baseline observed from SCM; Test Plan omitted per trigger. Does **not** close LCO by itself |
| Elaboration I1 | Executable architecture slice: UC-001 (incl. FR-013 retry/idempotency), UC-011 (incl. R001 empty attributes), MECH-01/MECH-02 (OIDC + two-level authz); indicative NFR-002 timing | All prior automated tests plus CI smoke tests on integrated branch | LCO sanctioned; slice code integrated with green CI; test OIDC issuer, LDAP stand-in (with R001 fixtures) and PostgreSQL 18 test DB running in CI; Test Cases designed by Test Designer and test code pushed by Implementer | All planned slice test cases executed; UC-001/UC-011/MECH-01/02 Must scenarios and AC-005 slice checks pass; regression suite green on integrated branch; no open `severity:blocker`/`severity:major` defect or `priority:critical`/`priority:high` CR holding slice scope; residual minor/trivial defects dispositioned via CCM |
| Elaboration I2 | Architecture baseline completion: UC-004 CSV golden rules, UC-005 + MECH-03 audit atomicity/direct SQL, UC-007–UC-010 news invariants and concurrency, UC-012 category write; intake of `CON-014` human validation feedback | Elaboration I1 slice suite (UC-001, UC-011, MECH-01/02/04) + all unit/integration tests | Elaboration I1 mission met or residual risks explicitly accepted via CR; PostgreSQL 18 and OpenLDAP wire-level stand-in active in CI; `CON-014` human validation gate opened early enough for feedback before Elaboration close | All planned baseline test cases executed; CSV/audit/news/category invariants verified; regression green; `CON-014` human validation feedback received before Elaboration close (or human gate handled per 14-day suspension/escalation rule — never auto-filled); no open blocker/major defect holding architecture baseline |
| Construction I1 | Full component delivery: UC-001, UC-002, UC-006, UC-011, UC-012; UI conformance (`CON-019`, `CON-020`), accessibility (`NFR-006`), NFR-001/NFR-002 browser measurements on delivered pages, usability checks for AC-001/AC-003/AC-004 | All Elaboration suites + all Construction I1 automated tests on integrated branch | Construction I1 increment integrated and CI green; stand-ins and PostgreSQL 18 available; corporate-network browser verification path scheduled for NFR-001/CON-011 | All planned Construction I1 scenarios verified; declared NFR thresholds met on their specified measurement boundaries for delivered pages; regression green; no open blocker/major defect or `priority:critical`/`priority:high` CR holding increment scope; minor residuals listed with CCM disposition |
| Construction I2 | Full component delivery: UC-003, UC-004, UC-005, UC-007, UC-008, UC-009, UC-010 — completing all 12 UCs; full NFR-004 audit and FR-004 CSV verification; AC-002 unaided publish check | Full suite across all 12 UCs and MECH-01–MECH-04 (complete product regression) | Construction I2 increment integrated and CI green; HR usability participant arranged for AC-002 | All 12 UCs covered by executed tests; full regression green; no open blocker/major defect or `priority:critical`/`priority:high` CR holding release scope; IOC readiness evidence recorded in Test Evaluation Summary |
| Transition I1 | Acceptance verification of AC-001 to AC-005 and NFR-001 to NFR-006 on release candidate; final UI/accessibility/browser pass on current Chrome and Edge; handover verification support (`CON-016`) | Full automated and manual regression suite on the exact release build/commit | Release candidate commit tagged/baselined by Integrator; CI green on that commit; corporate-network test window and human participants (STK-001/HR, employees, Infrastructure) scheduled | Every AC-001 to AC-005 has recorded pass evidence (or explicit stakeholder disposition via CR — never silent waiver); NFR evidence recorded with measurement conditions; full regression green on release commit; open defects and residual risks explicitly listed for PR milestone review. Final PR acceptance belongs to stakeholder confirmation via Management Reviewer |

### Test Infrastructure and Resource Requirements

Every resource below is justified against the Evaluation Mission; no extra environments, clusters or tools are requested.

| Resource | Justification Against Mission | Timing / Owner |
|---|---|---|
| Hosted SCM CI (`.github/workflows/ci.yml`, `ubuntu-latest`, `net10.0`) | Single authoritative automated build and test gate on every push/PR (`CON-008`); runs unit and HTTP integration tests against stand-ins with zero production secrets and zero deploy steps | Already declared by Integrator (run `53296880934`); Integrator extends test services in Elaboration I1 |
| Ephemeral PostgreSQL 18 service in CI and local test runs | Required to verify `CON-003` behavior that in-memory providers cannot enforce: unique `idempotency_key` with `ON CONFLICT`, partial unique index on `is_featured`, `SELECT ... FOR UPDATE` correction locking, and direct-SQL audit checks (`NFR-004`, `ADR-008`) | Add to CI `test` job before Elaboration I1 integration tests (Integrator / Implementer) |
| Test OIDC issuer stand-in (in-process discovery + JWKS + signed JWTs) | Exercises real OIDC middleware token validation and group claims (`MECH-01`, `NFR-005`) without touching real Keycloak (`CON-014`, `ADR-009`) | Elaboration I1 (Implementer builds test harness under `tests/`) |
| Test LDAP stand-in: in-memory `ILdapGateway` fake + OpenLDAP wire-level container, seeded with 3-office LDIF fixtures | Covers both fast search/filter/join logic and real `System.DirectoryServices.Protocols` bind/search wire behavior; fixtures include empty `jobTitle` and empty `extension` (`R001`) and HR/non-HR users (`NFR-005`) | Elaboration I1 (Implementer / Integrator for CI service container) |
| One corporate-network browser verification path (current Chrome and current Edge on a corporate workstation, `CON-011`) | Required because `NFR-001` is full page load `< 3 s` **on the corporate network** as experienced by the employee, and `CON-011` requires current Edge; hosted Linux CI outside the corporate network cannot certify either | Available by Construction I1 for NFR-001/CON-011 checks; coordinated with STK-003 / STK-001 (no new server platform requested) |
| Direct-SQL query access to test PostgreSQL 18 | Only way to verify `NFR-004` audit rows and atomicity because audit is read ad hoc from the database and has no in-portal screen (`Thin Plug-in 3`) | Elaboration I2 onward (Tester / Test Analyst execute queries; Implementer provides connection config for test DB) |
| Human participants for usability/acceptance and real-system validation | `AC-001`–`AC-004` measure unaided/untrained human performance; `CON-014` real Keycloak/AD validation is explicitly human work by Infrastructure (`STK-003`) with HR (`STK-001`) | Scheduled with STK-001/STK-003; human gates carry estimate **NONE**, 14-day queue ceiling, queue days reported apart from agent time |

**Role allocation and test-code ownership (binding):**
- **Test Manager:** owns Evaluation Mission, resources, monitoring, regression policy and mission verdict; raises no code and never asks milestone confirmation.
- **Test Designer:** designs test ideas and Test Cases and assigns `TC-NNN` identifiers (Test Manager never mints `TC-NNN`).
- **Tester / Test Analyst:** execute tests, run direct-SQL checks, analyze results against mission, and raise defect CRs in SCM (`Tester` raises `change-request` + `nature:defect` + `severity:*`).
- **Implementer:** writes and pushes **all** test code under `tests/` (`docs/CONTRIBUTING.md`: "test roles (Test Manager, Test Designer, Test Analyst, Tester) design, run and judge tests and push no code"). Test Designer specifications must therefore be precise enough for Implementer to implement directly.
- **Integrator:** owns `.github/workflows/`, CI service wiring, merges and baseline tags.
- **Change Control Manager (CCM):** triages CRs, alone assigns `priority:*`, approves/rejects/defers CRs and assigns `assigned:<role-kebab>`.
- **Software Architect:** decides `impact:architectural` CRs parked at `needs-architect-review`.

**Effort and cost awareness (order-of-magnitude, no fabricated units):** testing is a major share of total project effort and is distributed across all four phases rather than concentrated at the end. Relative effort profile: **Inception** minimal (mission, testability review, CI baseline observation); **Elaboration** moderate (test design and automated verification of high-risk executable architecture slices plus audit/CSV harnesses); **Construction** peak (bulk of test case design, Implementer test-code authoring, browser/fault-injection/accessibility execution and full regression each iteration); **Transition** focused (acceptance, usability, corporate-network NFR verification and release regression). Per `CON-009` and Data Integrity rules, effort is denominated only in **measured tokens and agent elapsed time** (reported separately from human queue days); no person-hours, person-weeks or story points are used, and no token forecast is stated before the first measured iteration actual exists.

### Testing Risks and Contingencies

Declared risks `R001` and `R002` are weighed alongside test-specific execution risks. Keycloak/AD availability, configuration and ownership are Infrastructure's domain (`CON-015`), not project risks; the testing risk below concerns only **stand-in fidelity and claim/attribute mapping**, which is the team's obligation (`CON-014`).

| Testing Risk (Linked IDs) | Likelihood / Impact on Mission | Prevention / Mitigation | What Is Done If It Comes True (Contingency) |
|---|---|---|---|
| AD attribute gaps or LDAP attribute-name mismatch across 3 offices (`R001`, exposure 9, Significant; `FR-011`, `CON-006`, `CON-014`) | Medium probability; degrades directory display and `AC-003` lookup, slips iteration objective if found late | Stand-in fixtures include empty `jobTitle` and empty `extension` across 3 offices; tests assert `—` rendering without dropping entries; `Directory:Ldap:AttributeMap` tested via configuration overrides, never hard-coded; `CON-014` human validation before Elaboration close | Adjust configuration mapping via CR (never code schema hacks, never AD writes per `CON-013`); missing AD values themselves are fixed in AD by Infrastructure; re-run UC-011/UC-003/UC-004 regression; if human validation feedback stalls, apply 14-day queue ceiling → process suspends and PM escalates via `ask_stakeholder` |
| Excel habit persists despite working software (`R002`, exposure 6, Moderate; `BG-002`, `BG-003`, `AC-001`, `AC-004`) | Medium probability; threatens adoption goals, not software correctness | Verify single prominent toggle per `CON-019`, unaided clocking (`AC-001`), untrained completion (`AC-004`) and offline press survival (`AC-005`) so network drops do not push users back to Excel | STK-001 leads departmental communication and floor support (outside software scope); verified usability friction fixed via CR; never build Excel import or migration (`CON-017`) |
| Stand-in green masks real Keycloak/AD contract mismatch (group claim type/value, `objectGUID` formatting, AD LDAP syntax, OIDC client settings) (`CON-004`, `CON-006`, `CON-014`, `NFR-005`) | Medium probability; high impact if discovered at deployment | Use real OIDC discovery/JWKS/signature validation against in-process issuer (not mocked `HttpMessageHandler` only); run OpenLDAP wire-level tests in addition to in-memory fake; isolate AD-specific mapping in `COMP-006`; enforce `CON-014` human validation gate before Elaboration close | Route human validation findings through CCM as CRs (config mapping change where possible); Implementer updates code/tests under approved CR; re-run full stand-in regression and human re-validation within bounded gate window |
| Corporate-network performance or Edge incompatibility not caught by hosted Linux CI (`NFR-001`, `NFR-002`, `CON-011`, `CON-008`) | Medium probability; `NFR-001` acceptance fails despite green CI | Schedule corporate-network Chrome and Edge measurement from Construction I1 onward using browser `navigationStart`-to-usable timing; track SAD sub-targets (server HTML, LDAP `< 500 ms` p95, asset sizes) as early warning indicators only | Raise `nature:defect` CR with measured browser traces; if LDAP/DB/rendering budget is the cause, flag `impact:architectural` for Software Architect decision; re-measure on corporate network after fix — never substitute server response time for `NFR-001` |
| Human participant unavailability for `AC-001`–`AC-004` usability evidence or `CON-014` validation | Medium probability; leaves acceptance criteria without required human evidence | Book STK-001/HR and employee participants one iteration ahead; prepare stand-in accounts, scripts and timing sheets in advance; open `CON-014` gate in Elaboration I1 rather than at Elaboration close | Record human gate queue days separately (estimate **NONE**, ceiling 14 days); at ceiling process suspends and PM escalates via `ask_stakeholder`; Test Evaluation Summary marks affected AC evidence **not yet obtained** rather than substituting agent self-assessment |
| Test-code ownership bottleneck (only Implementer pushes under `tests/`) delays test execution | Medium probability; test design ready but unexecuted in iteration | Test Designer delivers implementation-ready test specifications at start of each slice; Iteration Plan sequences Implementer test-code tasks alongside component code | Prioritize Must/AC-linked test code first within declared scope (never cut scope per `CON-009`); carry unexecuted planned tests explicitly into mission verdict (`NOT MET` for unverified scope) and next iteration plan — test roles never push code around the rule |
| CI/test harness drift from SAD baseline before Elaboration (current `ci.yml` has no PostgreSQL/OpenLDAP services; `tests/Portal.Web.Tests` uses `xunit` `2.9.3` while SAD specifies `xunit.v3` `4.0.4` and `Portal.UnitTests`/`Portal.IntegrationTests`) | Observed gap at Inception I1 baseline; blocks L2/L3 tests if unresolved | Record gap now (see Test Summary); align test project structure/packages and add service containers during Elaboration I1 build/test setup via normal PR review | If Elaboration I1 entry finds CI lacking PostgreSQL 18 or stand-ins, hold L2/L3 execution entry, raise setup task/CR with Integrator/Implementer, and report affected scope as not yet verified until CI runs green against real test services |
| Regression omission under schedule pressure | Low–Medium probability; accumulates undiscovered defect debt across increments | Regression scope is explicit in every iteration row above and in the workflow diagram; CI runs `dotnet test` on the whole solution on every push/PR | Mission verdict is **NOT MET** for an iteration whose regression suite was not run or is red on the integrated branch; Integrator labels merge-induced failures `integration-regression` and restores green before mission sign-off |

## Test Summary

### Inception Iteration 1 Observed Baseline (Real SCM Data Only)

No production use-case code exists in Inception Iteration 1 (Iteration Plan: executable implementation begins in Elaboration). Accordingly, **no `TC-NNN` test cases have been designed or executed and no product pass/fail rate is claimed**. The only executed automated test evidence available is the Integrator's CI baseline on hosted SCM, read through `scm_get_build_status` and repository file reads:

| Evidence Source | Observed Value (from tool call) |
|---|---|
| `scm_get_build_status` (project default pipeline) | Pipeline `.github/workflows/ci.yml`; Run `53296880934`; Branch `main`; Commit `cdcc1f38758a25ec482084169820acf7396ec94f`; Build status `success`; Started `2027-01-02 12:23:35Z`; Completed `2027-01-02 12:24:38Z` |
| `.github/workflows/ci.yml` (read via `scm_get_file_content`) | Two jobs: `build` (`dotnet restore`, `dotnet build --configuration Release`) and `test` (`dotnet test Portal.sln --configuration Release`, `needs: build`), both syncing `Portal.sln` from all `*.csproj` under `src/` and `tests/`; triggers on push/PR to `main`, `iteration/**`, `chore/**`, `feature/**`, `hotfix/**`; no deploy step and no service containers declared |
| `tests/Portal.Web.Tests/SmokeTests.cs` and `.csproj` (read via `scm_get_file_content`) | One smoke test method `Get_Index_ReturnsOkWithEmployeePortalHeading` using `WebApplicationFactory<Program>` asserting HTTP `200 OK` and `"Employee Portal"` in HTML; test project references `Microsoft.AspNetCore.Mvc.Testing` `10.0.16`, `Microsoft.NET.Test.Sdk` `18.13.0`, `xunit` `2.9.3`, `xunit.runner.visualstudio` `3.1.5` |
| `scm_list_issues` (`state: all`) | No issues returned (zero open or closed CRs/defects in SCM at time of check) |

Note on evidence precision: `scm_get_build_status` reports workflow-run status (`success` for run `53296880934`), not per-test counts; the tool returned no test-count breakdown, so none is stated. The smoke test verifies only that `/` renders the skeleton heading — it does **not** exercise OIDC login, LDAP, PostgreSQL or any `UC-001`–`UC-012` behavior.

### Current Mission Verdict

- **Inception Iteration 1 testing mission:** **Defined — baseline observed, product verification deferred to implementation phases as planned.** The Evaluation Mission, testability assessment, resources, regression policy and defect workflow are established above for LCO review. LCO is **not yet achieved**.
- **Product readiness verdict:** **Not applicable in Inception I1** (no product increment implemented). Product mission verdicts (`MET` / `NOT MET` for iteration scope) begin with Elaboration I1 executable-architecture test execution and will cite observed CI run ids, commit SHAs and SCM issue numbers.

## Defects and Incidents

### Defect Lifecycle and Authority

SCM issues are the single authoritative source of defect state. Review findings on documents live in the Review Record; defects found in test execution are raised as SCM issues per `docs/CONTRIBUTING.md`.

```plantuml
@startuml
title Defect Lifecycle State Machine — SCM Issue Labels Are Authoritative (docs/CONTRIBUTING.md)

skinparam state {
  BackgroundColor #FFFFFF
  BorderColor #145A82
  ArrowColor #1B2733
}

[*] --> Detected

state "Detected (test failure or review observation)" as Detected
state "Logged CR\nlabels: change-request, nature:defect,\nseverity:*, cr:logged" as Logged
state "Triaged by CCM\nCCM assigns priority:* (never inferred\nfrom severity by Tester)" as Triaged
state "Architect Review Gate\nlabels: impact:architectural,\nneeds-architect-review" as ArchReview
state "Approved for Execution\nlabels: cr:approved, assigned:<role-kebab>" as Approved
state "In Correction\nexecuted ONLY by role named in\nassigned:<role-kebab>" as InProgress
state "Verification\nre-run failed test + iteration regression\non integrated branch" as Verification
state "Closed — Verified\nlabel: cr:complete (issue closed)" as ClosedComplete
state "Closed — Rejected\nlabel: cr:rejected (issue closed)" as ClosedRejected
state "Deferred\nlabel: cr:deferred-next-iteration or\ncr:deferred-next-release" as Deferred
state "On Hold\nlabel: cr:hold" as OnHold

Detected --> Logged : Tester / Integrator / CM raises\nSCM issue (scm_create_issue)
Logged --> Triaged : CCM triage
Triaged --> ArchReview : impact:architectural
ArchReview --> Triaged : architect:concurs
ArchReview --> ClosedRejected : architect:rejects
Triaged --> Approved : CCM approves (cr:approved)\nwith assigned:<role-kebab>
Triaged --> Deferred : CCM defers
Triaged --> OnHold : CCM places on hold
Triaged --> ClosedRejected : CCM rejects
OnHold --> Triaged : CCM resumes
Deferred --> Logged : next iteration / release intake

Approved --> InProgress : assigned role starts work
InProgress --> Verification : fix + regression test pushed\nby Implementer under tests/
Verification --> ClosedComplete : Test Manager / Tester confirms\npass on CI + regression green
Verification --> InProgress : still failing (reopen work\nunder same approved CR)

ClosedComplete --> [*]
ClosedRejected --> [*]

note right of Logged
  Severity labels (raised by Tester, Integrator, CM or CCM):
  - severity:blocker — product, build or integration unusable
  - severity:major — a major function is not performed
  - severity:minor — function works, minor annoyance
  - severity:trivial — cosmetic, no function affected

  Priority labels (assigned ONLY by CCM):
  - priority:critical / priority:high — hold the release
  - priority:medium / priority:low — do not hold the release
end note

note bottom of Verification
  Integration regression guard:
  if a merge leaves integration line or main red,
  Integrator labels issue integration-regression
  and CI must return to green before mission verdict MET.
end note
@enduml
```

### Defect Recording Rules for Test Execution

- **Who raises and what they set:** Tester (also Integrator or Configuration Manager where applicable) raises the SCM issue with `change-request`, `nature:defect`, `cr:logged` and one `severity:*` label (`blocker`, `major`, `minor`, `trivial` by consequence). Tester never assigns `priority:*` — only CCM assigns priority by urgency.
- **Evidence required in every defect issue:** affected `UC-NNN` / `FR-NNN` / `NFR-NNN` / `AC-NNN` identifier, `TC-NNN` (once Test Designer has assigned it), commit SHA and CI run id (if CI failure), stand-in fixture identity (e.g., empty-extension user, HR vs. non-HR claim), exact reproduction steps, expected vs. observed result, and for audit defects the direct-SQL query and result.
- **Execution and closure discipline:** only the role named in `assigned:<role-kebab>` on an approved CR (`cr:approved`) executes the fix. A defect is never closed on a local or unmerged fix: closure to `cr:complete` requires the failing test plus the iteration regression suite passing on the integrated branch, verified via `scm_get_build_status` and test evidence. Deferred defects carry `cr:deferred-next-iteration` or `cr:deferred-next-release` and remain visible in the Test Evaluation Summary's residual-risk list until closed.

### Current Defect and Incident Count

At Inception Iteration 1 baseline check, `scm_list_issues` (`state: all`) returned **no issues**: there are **0 open defect CRs and 0 closed defect CRs** in SCM. No test incidents have occurred because product test execution has not started. Future Test Evaluation Summary updates will query `scm_list_issues` (labels `nature:defect`) and cite issue numbers (`Issue #N`) rather than restating label state in trace tables.

## Conclusions

1. **Declared scope is testable.** All 13 functional requirements (mapped to `UC-001`–`UC-012`), all 6 non-functional requirements and all 5 acceptance criteria can be verified within declared constraints using team-controlled OIDC and LDAP stand-ins, real PostgreSQL 18, direct-SQL audit queries, browser fault injection on current Chrome/Edge, and bounded human participation for usability and `CON-014` real-system validation. No undeclared scope, environment or compliance regime is needed.
2. **Four verification boundaries must be respected by every later test verdict:**
   - `NFR-001` (`< 3 s` full page load on the corporate network) and `CON-011` (current Chrome and Edge) require browser measurement on the corporate network — hosted Linux CI and server response times are supporting indicators only.
   - `AC-001`–`AC-004` require unaided/untrained human task evidence; agent walkthroughs alone do not close them.
   - `CON-014` real Keycloak/AD validation is human work by Infrastructure with HR whose feedback must arrive before Elaboration closes; team tests never connect to real Keycloak or AD.
   - Test code under `tests/` is written and pushed only by Implementer; test roles design, run and judge.
3. **Environment actions required before Elaboration I1 test execution entry:** add ephemeral PostgreSQL 18 and OpenLDAP wire-level stand-in services to CI (or equivalent test job services), stand up the in-process test OIDC issuer, seed 3-office LDAP fixtures including empty job title/extension and HR/non-HR users, and align test project packages/layout with the SAD baseline (`xunit.v3` `4.0.4` vs. current `xunit` `2.9.3`; SAD `Portal.UnitTests`/`Portal.IntegrationTests` vs. current `Portal.Web.Tests`) through normal Implementer/Integrator changes. CI must remain build/test-only with no production secrets and no deploy step (`CON-008`).
4. **Artifact governance:** Test Plan remains omitted because its Development Case trigger is not fired; per-iteration testing scope is maintained in the Iteration Plan and this Evaluation Mission is evolved in the Test Evaluation Summary as results arrive. This document does not mark Inception, Iteration 1 or LCO as completed; LCO confirmation belongs to the stakeholder via the Management Reviewer.
