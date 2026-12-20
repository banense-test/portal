## Document Control
- Phase: Elaboration
- Status: Draft — Elaboration iteration 2 close, re-read at the iteration assessment
- Milestone Target: Lifecycle Architecture (LCA)
## Risk Classification
Every risk is scored on the risk-magnitude scale of the IARI baseline — probability 1–5 and impact 1–5, with the magnitude being the band the exposure (probability × impact) falls in. This register defines no scale of its own; it restates the baseline's scale for readability only. Magnitude is read off the exposure, never chosen.

| Probability | Level | Means |
|---|---|---|
| 1 | Very low | 10 % or less |
| 2 | Low | 11 % to 30 % |
| 3 | Medium | 31 % to 50 % |
| 4 | High | 51 % to 70 % |
| 5 | Very high | More than 70 % |

| Impact | Level | Means |
|---|---|---|
| 1 | Very low | No deviation from the plan worth recording |
| 2 | Low | Extra work inside the current iteration; its objectives are still met |
| 3 | Medium | An iteration objective slips to a later iteration the phase already plans |
| 4 | High | The milestone slips: the phase needs an iteration it did not plan |
| 5 | Very high | Success is endangered: a declared requirement or constraint can no longer be met as declared |

| Magnitude | Exposure | Acceptance |
|---|---|---|
| High | 15–25 | Stakeholder's grant |
| Significant | 9–12 | Stakeholder's grant |
| Moderate | 5–8 | Project Manager |
| Minor | 3–4 | Project Manager |
| Low | 1–2 | Project Manager |

**Granting instrument for the accepted risks of this register.** STK-001 pre-grants risk acceptance for R001, R002 and every team-identified risk whose mechanism is set by the declared constraints or lies outside the team's control (Infrastructure, HR, stakeholders) and that cannot be transferred, provided the treatment never cuts or defers declared scope; team-identified risks are adopted as first-class risks in the same numbering series (R003 onwards, in the order raised) so each carries a trace edge into the design. Each risk below states the class it falls in. No risk in this register is accepted on the Project Manager's authority alone; none requires a grant beyond the recorded policy. Two risks stand at High — R007 and R012 — and each names the class of the pre-grant it falls in.

**Risks needing a development organization.** None. Every mechanism named below has an actor inside this project's declared constraints — the team working against the stand-ins of CON-017, the hosted CI, the human gates, or the declared data quality. No risk was retired as not applicable.

**Risks retired by an artifact, a test result or an observation.** None. Fourteen risks were re-read at the Elaboration E-2 planning stage; no artifact, test result or observation removes the cause of any of them.

- **The iteration E-1 produced no executed evidence.** All 46 Test Cases are Blocked: the migration was never applied to a PostgreSQL 18 instance (Implementation Model#F2, Issues #4 and #8), the LDAP gateway was never bound over the wire (Implementation Model#F3, Issue #7), the clocking page script was never executed (Issue #5), the CSV export exists on no ref (Issue #6). R001, R006, R008 and R010 stay open on the evidence rather than on the assumption.
- **The audit subject columns reached the table and not the class.** TBL-004 carries `subject_news_item_id`, `subject_ad_user_id` and `subject_calendar_date` under `ck_audit_subject`; CLS-025 AuditRecord and the AuditEntry command carry no matching attribute and INT-008 requires none. R013's avoid stage did not land; the risk is open and its stage is the Designer's Design Model stage of the current iteration (work item 6).
- **The architecture was not merged and built at the head.** The three mechanisms sit on three feature branches under REQUEST CHANGES (Implementation Model#F1..#F5); the head of `main` carries the web scaffold only. R011's avoid stage did not execute; it is the Integrator's Architecture Build in the current iteration (work item 14), and the first merge of the three branches is R014 (work item 14).
- **The sanction was withheld at Gate B.** The stakeholder confirmed what the LCA milestone reviews and refused to sanction advancing past it (Review Record, Management Reviewer lens, Gate B). R012 materialised: the phase takes the second Elaboration iteration the roadmap planned, and a further refusal would need one it did not plan.

**What the E-1 close proved about spend and about the gate.** One Elaboration iteration cost 59,110,372 tokens of agent work and 1:55:33 of agent elapsed time — 2.7 times the token spend of the three closed Inception iterations combined — and took the live artifact surface from 331,018 to 773,296 characters, while closing none of the three exit criteria that require execution. This is the measured figure the Iteration Assessment records for E-1; the Iteration Plan cites this row by id and restates neither figure (Iteration Plan#F2). R007 is re-scored to High (P4 × I4 = 16) on that measured observation. R012 is High (P4 × I4 = 16): the mechanism was withheld twice at the LCO gate, granted only on the third ask, and withheld again at the LCA gate. Neither re-scoring retires a risk and neither cuts declared scope.

**Suspect trace cleared.** None is open at this re-read.

**Risks raised before this iteration.** Fourteen: the two declared inputs R001 and R002, the eleven team-identified risks R003–R013, and R014 raised at the E-1 close.

```plantuml
@startuml
title Portal — Risk List structure: scoring, magnitude band and response

class "Risk" as RISK {
  +id : RNNN
  +description : text
  +probability : 1..5
  +impact : 1..5
  +exposure : probability x impact
  +magnitude : Magnitude
  +strategy : avoid | transfer | accept
  +owner : role
  +mitigationAction : text
  +contingency : text
  +stakeholderGrant : text
  +status : Open | Accepted | Retired
}

class "ProbabilityLevel" as P {
  +1 Very low  : 10% or less
  +2 Low       : 11-30%
  +3 Medium    : 31-50%
  +4 High      : 51-70%
  +5 Very high : more than 70%
}

class "ImpactLevel" as I {
  +1 Very low  : no deviation worth recording
  +2 Low       : extra work inside the iteration
  +3 Medium    : an iteration objective slips
  +4 High      : the milestone slips
  +5 Very high : success is endangered
}

class "MagnitudeBand" as M {
  +High         : exposure 15-25
  +Significant  : exposure 9-12
  +Moderate     : exposure 5-8
  +Minor        : exposure 3-4
  +Low          : exposure 1-2
}

class "ThreatenedElement" as T {
  +element : FR / NFR / CON / AC / UC
}

RISK --> P : scored on
RISK --> I : scored on
RISK --> M : exposure = P x I\nband read off
RISK --> T : DependsOn (Traces To)

note right of RISK
  Scale is the risk-magnitude scale of the IARI baseline
  (probability 1-5 x impact 1-5; magnitude is the band of the product).
  This register defines none of its own.
  A declared risk with no stated probability or impact
  is unscored until the Project Manager scores it.
end note
note right of M
  accept on High or Significant is the stakeholder's grant.
  Here it is exercised through the recorded pre-granted
  risk acceptance policy of STK-001, whose class each such
  risk names — never self-granted.
end note
@enduml
```

```plantuml
@startuml
title Portal — Risk List re-read at the Elaboration E-2 planning stage: what stands against each risk

skinparam classAttributeIconSize 0

class "R007 — spend rises without the milestone passing" as R7 {
  scoring : P4 x I4 = 16, High, accepted under the pre-grant of STK-001
  evidence : the E-1 close measurement recorded in the Iteration Assessment —
  one Elaboration iteration cost 59,110,372 tokens and 1:55:33 of agent time,
  the surface 331,018 to 773,296 characters, no execution exit criterion closed
  verdict : OPEN — re-scored upward, mitigation and contingency unchanged
}

class "R001 — empty AD attribute" as R1 {
  scoring : P3 x I3 = 9, Significant, accepted under the pre-grant of STK-001
  evidence : the gateway was never bound over the wire,
  the stand-in replaces it in process (Implementation Model F3, Issue 7)
  verdict : OPEN — the cause is not removed
}

class "R008 — retried POST accepted twice" as R8 {
  scoring : P2 x I3 = 6, Moderate, accepted
  evidence : ux_clocking_idempotency_key never fired, the
  migration never applied to PostgreSQL 18 (Implementation Model F2, Issues 4 and 8)
  verdict : OPEN — the cause is not removed
}

class "R013 — the audit row cannot name its subject" as R13 {
  scoring : P3 x I3 = 9, Significant, avoid
  evidence : TBL-004 carries the three subject columns,
  CLS-025 and AuditEntry carry none and INT-008 requires none
  verdict : OPEN — avoid stage is the Designer's Design Model stage, E-2 work item 6
}

class "R011 — green state describes an earlier commit" as R11 {
  scoring : P2 x I3 = 6, Moderate, avoid
  evidence : the head of main carries the scaffold only,
  the three mechanisms sit on unmerged branches
  verdict : OPEN — avoid stage is the Integrator's Architecture Build, E-2 work item 14
}

class "R012 — the stakeholder withholds the sanction" as R12 {
  scoring : P4 x I4 = 16, High, accepted under the pre-grant of STK-001
  evidence : MATERIALISED at the E-1 close — the stakeholder confirmed what
  the LCA milestone reviews and refused to sanction advancing past it;
  E-2 is the iteration that refusal orders
  verdict : OPEN — High, the mechanism recurred at every gate asked so far
}

class "R014 — the three branches merge for the first time" as R14 {
  scoring : P2 x I3 = 6, Moderate, accepted, raised at the E-1 close
  evidence : PR 1 catches a Portal.Api exception token, not
  the Portal.Domain DuplicateIdempotencyKeyException that PR 2 throws
  verdict : OPEN — E-2 work item 14, merge order store then LDAP then script
}

class "R003, R004, R010 — the human gates and validations" as R3 {
  scoring : Significant, accepted under the pre-grant of STK-001
  evidence : nothing retires them; the human validation has not arrived and
  the LCA gate lies ahead a second time
  verdict : OPEN — unchanged
}

class "R002, R005, R006, R009 — adoption, placeholders, script, version pin" as R2 {
  scoring : Moderate, accepted
  evidence : no artifact cites the removal of any cause
  verdict : OPEN — unchanged
}

R7 --> R1
R1 --> R8
R8 --> R13
R13 --> R11
R11 --> R12
R12 --> R14
R14 --> R3
R3 --> R2

note bottom of R13
  No risk of the register was retired at this re-read: no artifact, test result
  or observation removes the cause of any of the fourteen.
end note
@enduml
```

### How each risk in this register is answered

```plantuml
@startuml
title Portal — how each risk in this register is answered

start

:Risk identified — declared input or team-identified;

if (does its mechanism need a development organization —
staffing, skills, morale, friction between people?) then (yes)
  :RETIRE as not applicable — record the reason;
else (no — every mechanism has an actor in this project)
  :score probability 1..5 and impact 1..5 on the IARI baseline's scale;
  :magnitude = the band of the product — never chosen;

  if (strategy is avoid?) then (yes)
    :name the stage whose work removes the cause —
    its phase, its role and what it produces there;
  elseif (strategy is transfer?) then (yes)
    :name who bears the risk instead;
  else (accept)
    :state the mitigation action and the contingency plan;
    if (magnitude is High or Significant?) then (yes)
      :the stakeholder's grant, cited verbatim;
      if (the recorded risk acceptance policy covers its class?) then (yes)
        :the pre-grant is the granting answer — cite the class;
      else (no)
        :ask the stakeholder in the round the risk is raised;
        :stays OPEN until answered — never self-granted;
      endif
    else (no — Moderate, Minor, Low)
      :acceptance is the Project Manager's;
    endif
  endif
endif

:numbered in the declared series — R001, R002 declared
and R003 onwards in the order raised;

:model_add_trace DependsOn — RNNN to each element
its mechanism threatens;

stop
@enduml
```

## Risk Register
| ID | Risk | P | I | Exposure | Magnitude | Strategy | Traces To |
|---|---|---|---|---|---|---|---|
| R001 | Active Directory integration: the LDAP attributes the directory reads (job title, extension) may not be filled consistently across the three offices; if not tested early the directory shows gaps. Re-read at the E-2 planning stage: the gateway is never bound over the wire — an in-process stand-in replaces it (Implementation Model#F3, Issue #7); E-2 work items 14 and 18 bind it over TCP | 3 | 3 | 9 | Significant | accept — pre-granted, mechanism set by declared constraints (CON-006, CON-017) | CON-006, CON-017, FR-007, UC-007 |
| R002 | Digital clocking adoption: some employees may keep using Excel out of habit if the change is not communicated well | 3 | 2 | 6 | Moderate | accept | BG-003, AC-004, FR-001, UC-001 |
| R003 | The human validation of the real Keycloak and Active Directory, which Infrastructure performs with HR and which must reach the team before Elaboration closes (CON-017), arrives late — the stand-in configuration is not confirmed against the real systems and an Elaboration objective cannot close. Re-read at the E-2 planning stage: nothing has arrived; the gate is a second ask away | 3 | 4 | 12 | Significant | accept — pre-granted, mechanism outside the team's control (STK-003, STK-001) and not transferable | CON-017, NFR-004, UC-007 |
| R004 | A milestone confirmation gate: the stakeholder's answer to the milestone review is a queue of days, not a working stretch, and the phase closes only after it arrives — so launch, and with it the three-month adoption window, moves with the queue. Re-read at the E-2 planning stage: Gate B was asked once at the E-1 close and the sanction withheld; it is re-asked once at this iteration's close | 3 | 3 | 9 | Significant | accept — pre-granted, mechanism outside the team's control (STK-001) | BG-003, AC-004 |
| R005 | Placeholder configuration (CON-017) is breached: a real OIDC client secret or a real LDAP bind credential reaches the repository or a CI log, which is the boundary CON-015 states CI must never cross | 2 | 4 | 8 | Moderate | accept | CON-015, CON-017 |
| R006 | The clocking page's page-level script (AC-005 retry, client timestamp, idempotency key) inside Razor Pages with no SPA (CON-012) cannot hold NFR-001's two thresholds — page under 3 s including that script, clocking operation under 1 s. Re-read at the E-2 planning stage: the script is asserted by substring on its source text and never executed (Issue #5); neither threshold is measured | 2 | 4 | 8 | Moderate | accept — mechanism set by declared constraints (CON-012, AC-005, NFR-001) | AC-005, NFR-001, CON-012, UC-001 |
| R007 | Measured spend rises without the milestone passing: the iteration re-reads the accumulated artifact surface and never closes, which is the schedule slip this process has instead of a calendar. Measured at the Elaboration E-1 close — the figure this register carries is the Iteration Assessment's own record | 4 | 4 | 16 | High | accept — pre-granted, mechanism set by declared constraints (CON-016: no token cap, no scope cut) | CON-016 |
| R008 | A clocking POST retried on the AC-005 path is accepted twice: the idempotency key is not enforced in the store and the day carries a duplicate clocking. Re-read at the E-2 planning stage: `ux_clocking_idempotency_key` has never fired — the migration is not applied to a PostgreSQL 18 instance (Implementation Model#F2, Issues #4 and #8) | 2 | 3 | 6 | Moderate | accept — mechanism set by a declared constraint (AC-005; CON-001 one pair per day) | AC-005, CON-001, UC-001 |
| R009 | The recorded version policy (.NET 10, PostgreSQL 18 major pinned, CON-011, CON-013) cannot be honoured by the hosted CI build or the Infrastructure-managed estate, and the pinned major is not available without a deviation | 2 | 4 | 8 | Moderate | accept | CON-011, CON-013, NFR-006 |
| R010 | The acceptance criteria AC-001 to AC-005 are conditions on people using the portal on the corporate network (a real outage, 200 employees, three months of adoption): the phase whose exit criteria name them cannot close on CI evidence alone, and a human validation round adds queue time the plan did not count as working time. Re-read at the E-2 planning stage: AC-005's mechanism was not exercised at E-1; E-2 EC-31 and EC-42 name its execution | 3 | 4 | 12 | Significant | accept — pre-granted, mechanism outside the team's control (STK-004, STK-001) | AC-001, AC-002, AC-003, AC-004, AC-005 |
| R011 | The project build's green state describes an earlier commit than the head of main — a commit lands at the head with no successful run observed there, and an Elaboration build rests on a run state nobody has observed. Re-read at the E-2 planning stage: the latest main-branch run is 50531663753 at commit 47818c55, success (completed 2026-12-19 19:47:26Z), the declared build of record is run 50516901981 at commit 0c1a5bab, and the head build carries the web scaffold only — the three architectural mechanisms sit on three unmerged feature branches | 2 | 3 | 6 | Moderate | avoid — the Integrator's Architecture Build stage of Elaboration E-2 (work item 14) re-establishes a successful run of the project build at the then-head of main after the three branches merge (R014), before any component build rests on it (CON-015) | CON-015 |
| R012 | The stakeholder withholds the sanction at a milestone review: the answer is the stakeholder's alone, and a withheld sanction sends the phase into an iteration the roadmap did not plan. Re-read at the E-2 planning stage: MATERIALISED at the E-1 close — the stakeholder confirmed what the LCA milestone reviews and refused to sanction advancing past it (Review Record, Management Reviewer lens). The mechanism was withheld twice at the LCO gate before it was granted on the third ask; it recurs at the LCA, IOC and PR gates | 4 | 4 | 16 | High | accept — pre-granted, mechanism outside the team's control (STK-001) | BG-001, BG-002, BG-003, AC-004 |
| R013 | The audit record cannot name its subject: CLS-025 AuditRecord and the AuditEntry command carry Event, ActorAccount, OccurredAtUtc, PreviousValue and Reason and no subject, so a row cannot tell which news item was published, edited or unpublished, whose worker category changed, or whose day was corrected — NFR-003's attribution cannot be met from the row alone. Re-read at the E-2 planning stage: TBL-004 carries `subject_news_item_id`, `subject_ad_user_id` and `subject_calendar_date` under `ck_audit_subject`; CLS-025 and AuditEntry carry no matching attribute and INT-008 requires none | 3 | 3 | 9 | Significant | avoid — the Designer's Design Model stage of Elaboration E-2 (work item 6) adds SubjectNewsItemId, SubjectAdUserId and SubjectCalendarDate to CLS-025 and AuditEntry and makes INT-008 require them per event | NFR-003, CON-002, UC-003, UC-008, UC-011 |
| R014 | The three architectural mechanism branches merge into one line for the first time in Elaboration E-2: PR #1 (R006), PR #2 (R008) and PR #3 (R001) were built in parallel against the same interfaces, and a concrete divergence is already recorded — PR #1's catch block catches a Portal.Api exception token, not the Portal.Domain DuplicateIdempotencyKeyException that PR #2 throws (Implementation Model#F1) — so the merged head may not compile or may not behave as each branch did alone | 2 | 3 | 6 | Moderate | accept | CON-011, CON-015, UC-001, UC-007 |
## Risk Mitigation and Contingency
Each risk carries a mitigation action and a contingency. Two risks are avoided by a stage, both in the current iteration — Elaboration E-2 — because neither avoid stage executed in E-1: R011 by the Integrator's Architecture Build (work item 14) and R013 by the Designer's Design Model stage (work item 6). Every other risk of the register is accepted: R001, R003, R004, R007, R010 and R012 under the pre-grant of STK-001 and the class each names — the four Significant acceptances R001, R003, R004 and R010 and the two High acceptances R007 and R012 all fall in the pre-granted class of risks whose mechanism is set by the declared constraints or lies outside the team's control and cannot be transferred — and R002, R005, R006, R008, R009 and R014 on the Project Manager's authority inside Moderate.

| ID | Owner | Mitigation action | Contingency if it materialises | Status |
|---|---|---|---|---|
| R001 | Software Architect | The stand-in directory of CON-017 carries entries whose job title or extension is empty, so the empty-field path of UC-007 is designed and exercised against the stand-in instead of being discovered against real AD; an empty field renders empty and no default is invented. The Design Model fixes this at the value object CLS-020 and at INT-009: an absent attribute is null and is stored nowhere. At the E-2 planning stage the design holds and the execution does not: the gateway is never bound over the wire (Implementation Model#F3, Issue #7). E-2 work item 14 provisions a stand-in directory it binds to over TCP (Issue #8); work item 18 drives TC-014, TC-015 and TC-019 across it | The affected field renders empty in the directory; a gap in the real data is corrected inside AD by Infrastructure (STK-003), outside the portal and outside this project — no portal-side workaround and no local copy | Open — accepted, pre-granted (STK-001) |
| R002 | Project Manager | Adoption is measured by the declared goals (BG-003, AC-004); the product surface is fixed to require no training (one press for clocking, NFR-009 English UI, CON-019 authoritative design) | If adoption lags BG-003 after go-live, the response is a stakeholder decision: the portal's declared scope is unchanged and no declared scope is cut to chase adoption | Open — accepted, pre-granted (STK-001) |
| R003 | Software Architect | Every directory and sign-in path is built and tested against the CON-017 stand-ins with placeholder values held in configuration, so no stage of Elaboration waits for Infrastructure; the human validation is named a risk in the plan rather than scheduled as work. The Design Model states the placeholders on PortalIdentityOptions and LdapDirectoryOptions. At the E-2 planning stage the validation has not arrived | The milestone is not closed before the validation arrives; the remedy the policy names is another iteration, never a scope cut | Open — accepted, pre-granted (STK-001) |
| R004 | Project Manager | Each gate is asked once, with its question stated in the risk it bounds, so the queue is opened once; the gate is carried in the Iteration Plan as days of queue time and never as a forecast. Gate A was granted at the third ask; Gate B was asked once at the E-1 close and the sanction withheld; it is re-asked once at the E-2 close after a satisfactory review | Measured queue time is reported apart from agent time; the ceiling is 14 days, after which the process suspends and nothing is auto-filled; remedy is another iteration | Open — accepted, pre-granted (STK-001) |
| R005 | Integrator | Every OIDC and LDAP setting is a placeholder held in configuration and never in code (CON-017); the CI workflow holds no production data or credentials and never deploys (CON-015); the real values are written by Infrastructure at deployment | A real credential that reaches the repository or a CI log is rotated by its owner — Infrastructure for Keycloak and AD; the configuration is corrected under a Change Request | Open — accepted |
| R006 | Software Architect | The clocking page script is designed and exercised in Elaboration against the AC-005 path, and NFR-001's two thresholds — full page load including the script, and the clocking operation — are the measurements that decide it. The Design Model fixes the path at INT-001 `RecordPressAsync`: one insert, no audit call, a unique index on the idempotency key; CLS-011 is the one client-side script (CON-012). At the E-2 planning stage the script is asserted by substring on its source text and never executed (Issue #5); neither threshold is measured. E-2 work item 17 replaces the substring assertion with a harness (Issue #5) that runs the script for TC-001 and TC-003 | A deviation from CON-012 or AC-005 is raised as a Change Request for the stakeholder to decide; the team does not self-grant it and declared scope is not cut to fit | Open — accepted, pre-granted (STK-001) |
| R007 | Project Manager | Spend is measured at the phase close and every later forecast is rebuilt from that measured actual; no token box exists and none is set (CON-016); the plan sizes no work item in a unit this system does not measure. Re-scored to High on the E-1 close measurement — the Iteration Assessment records the measured spend and this row is its risk owner, cited by id, never restated in the Iteration Plan | A phase whose spend keeps rising without passing its milestone does not close early: the remedy is another iteration, never cutting or deferring declared scope. What breaks the rise is convergence on the three unmet exit criteria — the five approved change requests and the two avoid stages E-2 carries | Open — re-scored High (P4 × I4 = 16), accepted, pre-granted (STK-001) |
| R008 | Designer | The idempotency key is a unique key on the stored clocking submission and the stored time is the client timestamp; the duplicate path is a test case that verifies UC-001. The Design Model realises this as `ux_clocking_idempotency_key` and INT-001 returning the stored row with `WasDuplicate = true` without writing. At the E-2 planning stage the index has never fired: the migration is not applied to a PostgreSQL 18 instance (Implementation Model#F2, Issues #4 and #8). E-2 work items 11 and 14 make the migration apply in one transaction (Issue #4) and provision the ephemeral PostgreSQL 18 in CI (Issue #8); an integration test asserts the 23505 | A duplicate row on a day is corrected by HR under UC-011 — audited with who, when, previous value and reason; the employee has no self-service path (CON-002) | Open — accepted |
| R009 | Software Architect | The version policy is recorded and anchored before implementation starts, and the Architecture Baseline stage of Elaboration resolves it against the registry; the build targets the pinned major (CON-011, CON-013). The Design Model fixes the physical schema on PostgreSQL 18 with Npgsql 10.0.0 inside the pin — the resolution the mitigation names; the pin is not yet exercised on the Infrastructure-managed estate | An unavailable pinned major is a Change Request against the constraint — the team does not float the major; the estate is Infrastructure's and is not re-platformed for this project | Open — accepted |
| R010 | Test Manager | Each acceptance criterion is bound to the iteration whose exit criteria name it and to the evidence that closes it (Iteration Plan, Evaluation Criteria); the AC-005 outage path is exercised at the 5-minute boundary against the stand-in; human validation is recorded as queue time, not as agent work. At the E-2 planning stage AC-005's mechanism was not exercised — TC-001, TC-002 and TC-003 are Blocked (Issues #4, #5, #8); E-2 EC-31 and EC-42 name that it executes now | A human validation round that does not complete inside the phase does not let the phase close early; the remedy is another iteration | Open — accepted, pre-granted (STK-001) |
| R011 | Integrator | The Integrator re-runs the project build `.github/workflows/ci.yml` at the then-head of `main` as the Architecture Build stage and establishes a successful run there before any component build or architecture build rests on it; the declared build of record is only ever a run whose commit is the head it is read against. The observation is carried by this row and cited, never restated, by the Iteration Plan. At the E-2 planning stage the avoid stage did not execute in E-1: the three mechanisms sit on three unmerged feature branches under REQUEST CHANGES (Implementation Model#F1..#F5) and the head carries the web scaffold only. It is E-2 work item 14, executed after the merge in the order R014 names | If the run at the head does not go green, the Integrator fixes the build before Architecture Test Execution starts: a red or cancelled run at the head is a defect in the build, not a risk to the architecture, and no Test Case is executed against it | Open — avoid; the avoid stage is the current iteration's work item 14; Moderate (P2 × I3 = 6) |
| R012 | Project Manager | Every finding a withheld sanction turns on is corrected before the milestone review is re-run, so the question is put to a corrected baseline; the declared scope is unchanged by a refusal and no role is added to recover it. The LCO gate was granted at the third ask once the findings were cleared. At the E-2 planning stage the mechanism MATERIALISED at the E-1 close: the stakeholder confirmed what the LCA milestone reviews and refused to sanction advancing past it; E-2 is the iteration that answer orders, and the five findings and three unmet criteria the refusal turned on are this iteration's work items | Measured queue time is reported apart and never added to agent time; the ceiling is 14 days, after which the process suspends and nothing is auto-filled. A further refusal is answered by another iteration of the phase, never by cutting or deferring declared scope | Open — High (P4 × I4 = 16), accepted, pre-granted (STK-001); materialised at Gate B |
| R013 | Designer | The Designer's Design Model stage adds `SubjectNewsItemId : long?`, `SubjectAdUserId : string?` and `SubjectCalendarDate : DateOnly?` to CLS-025 AuditRecord and to the AuditEntry command, and makes INT-008 `AppendAsync` require the subject columns of the event per `ck_audit_subject`. At the E-2 planning stage the avoid stage did not land in E-1: TBL-004 carries the three columns and `ck_audit_subject`, CLS-025 and AuditEntry carry none of them and INT-008 requires none. It is E-2 work item 6, and EC-33 judges it | If the audit row is coded without its subject, the audit record cannot attribute a change to the news item, worker or day it concerns; the correction is a Change Request on the audit row and the affected rows keep who and when but no subject — NFR-003's attribution is not met until it lands | Open — avoid; the avoid stage is the current iteration's work item 6 |
| R014 | Integrator | The three mechanism branches are merged into one line before any build or test result is recorded against the head: each branch's interface use is reconciled against the Design Model's INT-001..INT-011 in one integration step (E-2 work item 14), in the order R008 (store) then R001 (LDAP read) then R006 (page script), because the store contract the other two call is the first thing they share | A merge conflict or a behavioural divergence between the branches is a defect in the build, fixed by the Integrator before Architecture Test Execution starts; the reconciliation rides the Code Reviewer findings F1, F4 and F5, which remove the parallel contract and the dead code the branches introduced | Open — accepted; E-2 work item 14, re-read under EC-41 |

```plantuml
@startuml
title Portal — where each avoid stage sits in Elaboration E-2, and what the five approved change requests carry

start

:Risk of the register — thirteen re-read, one carried from E-1 (R014);

if (is the strategy avoid?) then (yes)
  :name the stage whose work removes the cause;

  if (R013 — the audit row cannot name its subject) then (yes)
    :the Designer's Design Model stage — E-2 work item 6 —
    adds the three subject attributes to CLS-025 and AuditEntry
    and makes INT-008 require them per event;
    note right
      E-1's Designer stage landed the columns in TBL-004 and not
      in the class. The cause stands. R013 stays open, EC-33.
    end note
  elseif (R011 — the green state describes an earlier commit) then (yes)
    :the Integrator's Architecture Build — E-2 work item 14 —
    re-establishes a successful run at the then-head of main after
    the three mechanism branches merge (R014);
    note right
      E-1's Architecture Build stage rested on a head that carries
      the scaffold only. The cause stands. R011 stays open, EC-30.
    end note
  endif
else (accept)
  :mitigation and contingency stated in the table above;
  if (magnitude is High or Significant?) then (yes)
    :the stakeholder's grant is the recorded pre-grant of STK-001,
    and the class each such risk names;
  else (no — Moderate)
    :acceptance is the Project Manager's;
  endif
endif

:Five approved change requests carry the execution gap into this iteration;
note right
  Issue 4  Implementer  critical  role portal_app before the GRANTs
  Issue 8  Integrator   critical  CI services: PostgreSQL 18, stand-in directory
  Issue 5  Tester       high      clocking-retry.js executed by a harness
  Issue 7  Tester       high      stand-in directory over TCP
  Issue 6  Implementer  high      COMP-004 CSV export to the contract
end note

stop

legend right
  No risk was retired at this re-read: no artifact, test result or observation
  removes the cause of any of the fourteen.
  No declared scope is cut or deferred to recover an iteration.
  R012 materialised at Gate B — the stakeholder withheld the LCA sanction;
  E-2 is the iteration that refusal orders.
endlegend
@enduml
```
## Traceability
| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| R001 | — | DependsOn | CON-006, CON-017, FR-007, UC-007 |
| R002 | — | DependsOn | BG-003, AC-004, FR-001, UC-001 |
| R003 | — | DependsOn | CON-017, NFR-004, UC-007 |
| R004 | — | DependsOn | BG-003, AC-004 |
| R005 | — | DependsOn | CON-015, CON-017 |
| R006 | — | DependsOn | AC-005, NFR-001, CON-012, UC-001 |
| R007 | — | DependsOn | CON-016 |
| R008 | — | DependsOn | AC-005, CON-001, UC-001 |
| R009 | — | DependsOn | CON-011, CON-013, NFR-006 |
| R010 | — | DependsOn | AC-001, AC-002, AC-003, AC-004, AC-005 |
| R011 | — | DependsOn | CON-015 |
| R012 | — | DependsOn | BG-001, BG-002, BG-003, AC-004 |
| R013 | — | DependsOn | NFR-003, CON-002, UC-003, UC-008, UC-011 |
| R014 | — | DependsOn | CON-011, CON-015, UC-001, UC-007 |
