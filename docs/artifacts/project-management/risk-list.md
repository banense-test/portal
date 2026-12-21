## Document Control
- Phase: Elaboration
- Status: Draft — re-read at the Elaboration iteration 4 close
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

**Granting instrument for the accepted risks of this register.** STK-001 pre-grants risk acceptance for R001, R002 and every team-identified risk whose mechanism is set by the declared constraints or lies outside the team's control (Infrastructure, HR, stakeholders) and that cannot be transferred, provided the treatment never cuts or defers declared scope; team-identified risks are adopted as first-class risks in the same numbering series (R003 onwards, in the order raised) so each carries a trace edge into the design. Each risk below states the class it falls in. No risk in this register is accepted on the Project Manager's authority alone; none requires a grant beyond the recorded policy. Two risks stand at High and accepted — R012 and R007, both under the recorded pre-grant — and R014 stands at High, avoided by a stage.

**Risks needing a development organization.** None. Every mechanism named below has an actor inside this project's declared constraints — the team working against the stand-ins of CON-017, the hosted CI, the human gates, or the declared data quality. No risk was retired as not applicable.

**Risks retired by an artifact, a test result or an observation.** One: **R013**, retired at the Elaboration E-2 close on the Design Model's Design Packages and Classes section — CLS-025 AuditRecord and the AuditEntry command carry `SubjectNewsItemId`, `SubjectAdUserId` and `SubjectCalendarDate`, and INT-008 requires the subject of the event per `ck_audit_subject`. The cause named in the risk — a class and a contract with no subject attribute — is gone from that section, and nothing since restores it. **No risk is retired at this re-read** — no artifact, test result or observation removed the cause of any open risk.

**The three architectural mechanisms are not proven on the head.** The evidence state each carries is the owner register's record, cited and never restated: the **Test Evaluation Summary, Test Summary section** holds the executed evidence state of this mission, and the **Test Case artifact** holds the per-case verdict and the condition that decides it. This register states only its own fact: R001 (the empty AD attribute over the wire), R006 (the page script exercised) and R008 (the duplicate clocking POST rejected in the store) have no executed result behind them on the head of `main`. Issues #5, #6, #7, #17, #18, #19, #27 and #28 stand open. R001, R006 and R008 stay open on that evidence rather than on the assumption.

**The composition exists; the merge did not happen.** R014 did not resolve. The composed candidate ref `feature/E3-R014-composition-root` (PR #24) carries the modules over one composition root and its CI run is green on its head; the Code Reviewer's review is CHANGES REQUESTED on Implementation Model#F7, and **Issue #26** — approved `priority:critical`, executor Implementer — records that the composition is held and that `iteration/E3` carries no commit. The avoid stage Issue #15 orders is executed up to the review and not past it; the merge and the Architecture Build behind it have not run. The iteration the E-3 close ordered therefore opens on that same blocker.

**The head of `main` carries no architectural mechanism.** The build observation that decides this is the R011 row's — the latest `main` run at the then-head against the declared build of record. R011's avoid stage — the Integrator's Architecture Build — has not executed, because no approved composition sits on the head for it to build.

**What the E-3 milestone review left open on the design baseline.** Four contained findings the review recorded bear on the design and architecture artifacts the next iteration's stages own: Software Architecture Document#F6 (the rank-6 technical-risk row states R013 at a superseded standing), Design Model#F3 (the CLS-027 Traceability row inverts the registered edge), Design Model#F4 (INT-009 `ReadGroupMembershipAsync` has no consuming realization) and Design Model#F5 (the Open → Corrected `InsertAsync` annotation contradicts INT-002's null-supersedes postcondition). None names a scope change and none raises a risk; they are the design work the E-4 plan carries.

**The audit subject edges are clean in the trace graph.** The fifteen Realizes edges of CLS-025, INT-008 and ACL-014 to UC-003, UC-004, UC-005, UC-008 and UC-011 read in the trace graph with no SUSPECT marker. No SUSPECT trace is open at this re-read: the R001 → CLS-026 edge was flagged when the Designer removed `ReadGroupMembershipAsync` from the adapter and is cleared here — that method belongs to the HR authorization level (NFR-005), resolved from the session's AD group claim by CLS-023, and is not part of R001's cause; the adapter keeps `ReadEmployeesAsync` and `BuildFilter`, which is the whole path R001's mechanism traverses.

**The LCA milestone is not passed and the phase takes a fourth iteration.** Gate B was asked once and refused at the E-1 close; the LCA milestone review at the E-2 close returned Not Accepted on EC-30, EC-41 and EC-42, held by Issue #15; the review at the E-3 close returned Not Accepted on EC-30, EC-36, EC-40, EC-41 and EC-42, held by Issue #26. R012 stands open, and the remedy the policy names is another iteration of the phase. No re-scoring here retires a risk, cuts declared scope or defers it.

**What the measured actuals say about spend and about the gate.** The system records the measured actual of each phase to date in two currencies, reported apart and never summed: **Inception** — 3 iterations, 21,539,828 tokens of agent work, 1.2 h of agent elapsed time, 60 min of stakeholder queue time; **Elaboration** — 3 iterations, 62,357,309 tokens of agent work, 2.7 h of agent elapsed time, 0 s of stakeholder queue time. No per-iteration figure is recorded and none is quoted. R007 stays High: three Elaboration iterations have spent more than twice the whole Inception phase, and the milestone is still not passed. No token cap exists (CON-016) and none is set.

**Risks raised across the project.** Fourteen: the two declared inputs R001 and R002, and the twelve team-identified risks R003–R014.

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
title Portal — Risk List re-read at the Elaboration E-4 planning stage: what stands against each risk

skinparam classAttributeIconSize 0

class "R014 — the three branches merge into one line" as R14 {
  scoring : P4 x I4 = 16, High, avoid
  evidence : the composed candidate ref PR 24 exists and is held
  CHANGES REQUESTED on Implementation Model F7 by Issue 26;
  iteration/E3 carries no commit
  verdict : OPEN — avoid stage did not execute
}

class "R011 — the green state describes an earlier commit" as R11 {
  scoring : P2 x I3 = 6, Moderate, avoid
  evidence : the head of main carries no architectural mechanism,
  so the build there is not a build of the mechanisms
  verdict : OPEN — avoid stage did not execute
}

class "R001, R006, R008 — the three mechanisms" as R1 {
  scoring : Significant and Moderate, accepted
  evidence : the executed evidence state is the Test Evaluation Summary
  Test Summary section's and the per-case verdicts the Test Case
  artifact's; Issues 5, 6, 7, 17, 18, 19, 27 and 28 stand open
  verdict : OPEN — no cause removed
}

class "R007 — spend rises without the milestone passing" as R7 {
  scoring : P4 x I4 = 16, High, accepted under the pre-grant of STK-001
  evidence : a fourth Elaboration iteration follows; the measured actual
  of the three closed iterations is recorded and the milestone is not passed
  verdict : OPEN — stays High
}

class "R012 — the stakeholder withholds the sanction" as R12 {
  scoring : P4 x I4 = 16, High, accepted under the pre-grant of STK-001
  evidence : Gate B put once and refused; the LCA review at the E-3 close
  returned Not Accepted and the gate was not put; it lies ahead again
  verdict : OPEN
}

class "R003, R004, R010 — the human gates and validations" as R3 {
  scoring : Significant, accepted under the pre-grant of STK-001
  evidence : the human validation has still not arrived and the gate
  is ahead; no artifact cites the removal of any cause
  verdict : OPEN — unchanged
}

class "R002, R005, R009 — adoption, placeholders, version pin" as R2 {
  scoring : Moderate, accepted
  evidence : no artifact of this iteration cites the removal of any cause
  verdict : OPEN — unchanged
}

class "R013 — the audit row cannot name its subject" as R13 {
  scoring : P1 x I3 = 3, Minor — retired at the E-2 close
  evidence : the Design Model section that removed its cause stands
  verdict : RETIRED — not re-opened
}

R14 --> R11
R11 --> R1
R1 --> R7
R7 --> R12
R12 --> R3
R3 --> R2

note bottom of R13
  Thirteen risks stand open and one is retired.
  This re-read retires none: no artifact, test result or observation
  removed the cause of any risk.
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
| R001 | Active Directory integration: the LDAP attributes the directory reads (job title, extension) may not be filled consistently across the three offices; if not tested early the directory shows gaps. Re-read at the Elaboration E-4 close: the directory read is composed over the composition root merged into `iteration/E3` and the execution there read CI run 50773104620 — the executed evidence state is the Test Evaluation Summary's Test Summary section and the per-case verdicts the Test Case artifact's. Issue #7 is open and PR #12 stands on the superseded `iteration/E2` base; no result exists on the head of `main` | 3 | 3 | 9 | Significant | accept — pre-granted, mechanism set by declared constraints (CON-006, CON-017) | CON-006, CON-017, FR-007, UC-007 |
| R002 | Digital clocking adoption: some employees may keep using Excel out of habit if the change is not communicated well | 3 | 2 | 6 | Moderate | accept | BG-003, AC-004, FR-001, UC-001 |
| R003 | The human validation of the real Keycloak and Active Directory, which Infrastructure performs with HR and which must reach the team before Elaboration closes (CON-017), arrives late — the stand-in configuration is not confirmed against the real systems and an Elaboration objective cannot close. Re-read at the Elaboration E-4 close: nothing has arrived and the phase enters a further iteration | 3 | 4 | 12 | Significant | accept — pre-granted, mechanism outside the team's control (STK-003, STK-001) and not transferable | CON-017, NFR-004, UC-007 |
| R004 | A milestone confirmation gate: the stakeholder's answer to the milestone review is a queue of days, not a working stretch, and the phase closes only after it arrives — so launch, and with it the three-month adoption window, moves with the queue. Re-read at the Elaboration E-4 close: Gate B was asked once at the E-1 close and the sanction withheld; the LCA review at the E-2 close and the E-3 close returned Not Accepted and the gate was not put; it lies ahead of this close again | 3 | 3 | 9 | Significant | accept — pre-granted, mechanism outside the team's control (STK-001) | BG-003, AC-004 |
| R005 | Placeholder configuration (CON-017) is breached: a real OIDC client secret or a real LDAP bind credential reaches the repository or a CI log, which is the boundary CON-015 states CI must never cross. Re-read at the Elaboration E-4 close: no artifact, test result or observation of the iteration names the breach | 2 | 4 | 8 | Moderate | accept | CON-015, CON-017 |
| R006 | The clocking page's page-level script (AC-005 retry, client timestamp, idempotency key) inside Razor Pages with no SPA (CON-012) cannot hold NFR-001's two thresholds — page under 3 s including that script, clocking operation under 1 s. Re-read at the Elaboration E-4 close: the script is composed over the composition root merged into `iteration/E3` and the execution there read CI run 50773104620 — the executed evidence state is the Test Evaluation Summary's Test Summary section. Issue #5 is open and PR #13 stands on the superseded `iteration/E2` base; neither threshold is measured, and the human-measured cases await the corporate-network round (R010) | 2 | 4 | 8 | Moderate | accept — mechanism set by declared constraints (CON-012, AC-005, NFR-001) | AC-005, NFR-001, CON-012, UC-001 |
| R007 | Measured spend rises without the milestone passing: the iteration re-reads the accumulated artifact surface and never closes, which is the schedule slip this process has instead of a calendar. Re-read at the Elaboration E-4 close: the measured spend of this iteration is 60,393,045 tokens of agent work and 1:49:27 of agent elapsed time against an Elaboration actual of 62,357,309 tokens and 2.7 h for its three earlier iterations, and the milestone is not passed — the phase has run a fourth iteration | 4 | 4 | 16 | High | accept — pre-granted, mechanism set by declared constraints (CON-016: no token cap, no scope cut) | CON-016 |
| R008 | A clocking POST retried on the AC-005 path is accepted twice: the idempotency key is not enforced in the store and the day carries a duplicate clocking. Re-read at the Elaboration E-4 close: this risk's own remaining gap is Issue #17 — the assertion that fires `ux_clocking_supersedes` is not written; the per-case verdicts are the Test Case artifact's record and the executed evidence state is the Test Evaluation Summary's Test Summary section | 2 | 3 | 6 | Moderate | accept — mechanism set by a declared constraint (AC-005; CON-001 one pair per day) | AC-005, CON-001, UC-001 |
| R009 | The recorded version policy (.NET 10, PostgreSQL 18 major pinned, CON-011, CON-013) cannot be honoured by the hosted CI build or the Infrastructure-managed estate, and the pinned major is not available without a deviation. Re-read at the Elaboration E-4 close: the build carries the pinned pair and no artifact names a deviation | 2 | 4 | 8 | Moderate | accept | CON-011, CON-013, NFR-006 |
| R010 | The acceptance criteria AC-001 to AC-005 are conditions on people using the portal on the corporate network (a real outage, 200 employees, three months of adoption): the phase whose exit criteria name them cannot close on CI evidence alone, and a human validation round adds queue time the plan did not count as working time. Re-read at the Elaboration E-4 close: AC-005's mechanism is executed on the merged iteration branch and its human-measured thresholds are not — the evidence state is the Test Evaluation Summary's Test Summary section and the per-case verdicts are the Test Case artifact's | 3 | 4 | 12 | Significant | accept — pre-granted, mechanism outside the team's control (STK-004, STK-001) | AC-001, AC-002, AC-003, AC-004, AC-005 |
| R011 | The project build's green state describes an earlier commit than the head of main — a commit lands at the head with no successful run observed there, and an Elaboration build rests on a run state nobody has observed. Re-read at the Elaboration E-4 close: the observation is this row's own — the latest `main` run read at the then-head against the declared build of record; the head carries no architectural mechanism, because PR #33 (`iteration/E3` → `main`) is open and the composition sits on the iteration branch, so the avoid stage has not executed | 2 | 3 | 6 | Moderate | avoid — the Integrator's Architecture Build re-establishes a successful run of the project build at the then-head of main once PR #33 merges, before any component build or test result rests on it (CON-015) | CON-015 |
| R012 | The stakeholder withholds the sanction at a milestone review: the answer is the stakeholder's alone, and a withheld sanction sends the phase into an iteration the roadmap did not plan. Re-read at the Elaboration E-4 close: MATERIALISED at the E-1 close — the stakeholder confirmed what the LCA milestone reviews and refused to sanction advancing past it; the LCA reviews at the E-2 and E-3 closes returned Not Accepted; the phase took a fourth iteration, and the gate lies ahead of this close | 4 | 4 | 16 | High | accept — pre-granted, mechanism outside the team's control (STK-001) | BG-001, BG-002, BG-003, AC-004 |
| R013 | The audit record cannot name its subject: CLS-025 AuditRecord and the AuditEntry command carried Event, ActorAccount, OccurredAtUtc, PreviousValue and Reason and no subject, so a row could not tell which news item was published, edited or unpublished, whose worker category changed, or whose day was corrected. **Retired at the Elaboration E-2 close** — the Design Model's Design Packages and Classes section carries `SubjectNewsItemId`, `SubjectAdUserId` and `SubjectCalendarDate` on CLS-025 AuditRecord and on the AuditEntry command, makes INT-008 require the subject of the event per `ck_audit_subject`, and holds the same rule in `AuditTrailWriter.ValidateSubject`; the cause the risk names is gone from that section | 1 | 3 | 3 | Minor | retired — cause removed by the Design Model, Design Packages and Classes section | NFR-003, CON-002, UC-003, UC-008, UC-011 |
| R014 | The three architectural mechanism branches merge into one line: the branches were built in parallel against the same interfaces and one concrete divergence was already recorded (PR #1's catch block catches a Portal.Api exception token, not the Portal.Domain `DuplicateIdempotencyKeyException` PR #2 throws). **Materialised at the Elaboration E-2 close** as Issue #15 — three branches rewriting `src/Portal.Web/Program.cs`, holding UC-001, UC-007 and UC-009. **The composition merged at the Elaboration E-4 close**: Issue #26 is closed `cr:complete` — the identity, directory, clocking and export modules are composed over one composition root and PR #24 is merged into `iteration/E3`, its CI run green on the merged branch. What remains is the iteration-close pull request PR #33 (`iteration/E3` → `main`), open; PRs #10, #12 and #13 stand open on the superseded `iteration/E2` base | 2 | 4 | 8 | Moderate | avoid — PR #33 merged onto the head of main, then the Integrator's Architecture Build at the then-head; the merge order is the store contract first, then the LDAP read, then the page script | CON-011, CON-015, UC-001, UC-007 |
## Risk Mitigation and Contingency
Thirteen risks stand open and one is retired. R013's cause is removed by the Design Model's Design Packages and Classes section; every other risk of the register is answered. Two risks are avoided by a stage — R011 by the Integrator's Architecture Build and R014 by the merge of the composed candidate ref — and both stages are outstanding at this re-read, because the composed ref is held CHANGES REQUESTED on Implementation Model#F7 by Issue #26 and `iteration/E3` carries no commit. The remainder are accepted: R001, R003, R004, R007, R010 and R012 under the pre-grant of STK-001 and the class each names — the four Significant acceptances R001, R003, R004 and R010 and the two High acceptances R007 and R012 all fall in the pre-granted class of risks whose mechanism is set by the declared constraints or lies outside the team's control and cannot be transferred — and R002, R005, R006, R008 and R009 on the Project Manager's authority inside Moderate.

The per-case verdicts and the executed evidence state are the **Test Case artifact's** and the **Test Evaluation Summary's Test Summary section's** record; this table cites them and never restates them. What each row states is the risk's own fact: which mechanism is proved, which is not, and which change request holds it.

| ID | Owner | Mitigation action | Contingency if it materialises | Status |
|---|---|---|---|---|
| R001 | Software Architect | The stand-in directory of CON-017 carries entries whose job title or extension is empty, so the empty-field path of UC-007 is designed and exercised against the stand-in instead of being discovered against real AD; an empty field renders empty and no default is invented. The Design Model fixes this at CLS-020 and INT-009: an absent attribute is null and is stored nowhere. At the Elaboration E-4 planning stage the design holds and the execution does not: the read is composed on the candidate ref PR #24 and held by Issue #26, Issue #7 is open, the gateway is never bound over the wire, and the LDAP read has no executed result on the head | The affected field renders empty in the directory; a gap in the real data is corrected inside AD by Infrastructure (STK-003), outside the portal and outside this project — no portal-side workaround and no local copy | Open — accepted, pre-granted (STK-001) |
| R002 | Project Manager | Adoption is measured by the declared goals (BG-003, AC-004); the product surface is fixed to require no training (one press for clocking, NFR-009 English UI, CON-019 authoritative design) | If adoption lags BG-003 after go-live, the response is a stakeholder decision: the portal's declared scope is unchanged and no declared scope is cut to chase adoption | Open — accepted, pre-granted (STK-001) |
| R003 | Software Architect | Every directory and sign-in path is built and tested against the CON-017 stand-ins with placeholder values held in configuration, so no stage of Elaboration waits for Infrastructure; the human validation is named a risk in the plan rather than scheduled as work. The Design Model states the placeholders on PortalIdentityOptions and LdapDirectoryOptions. At the Elaboration E-4 planning stage the validation has still not arrived | The milestone is not closed before the validation arrives; the remedy the policy names is another iteration, never a scope cut | Open — accepted, pre-granted (STK-001) |
| R004 | Project Manager | Each gate is asked once, with its question stated in the risk it bounds, so the queue is opened once; the gate is carried in the Iteration Plan as days of queue time and never as a forecast. Gate A was granted at the third ask; Gate B was asked once at the E-1 close and the sanction withheld; the LCA reviews at the E-2 and E-3 closes returned Not Accepted and the gate was not put; it lies ahead of the E-4 close again | Measured queue time is reported apart from agent time; the ceiling is 14 days, after which the process suspends and nothing is auto-filled; remedy is another iteration | Open — accepted, pre-granted (STK-001) |
| R005 | Integrator | Every OIDC and LDAP setting is a placeholder held in configuration and never in code (CON-017); the CI workflow holds no production data or credentials and never deploys (CON-015); the real values are written by Infrastructure at deployment | A real credential that reaches the repository or a CI log is rotated by its owner — Infrastructure for Keycloak and AD; the configuration is corrected under a Change Request | Open — accepted |
| R006 | Software Architect | The clocking page script is designed and exercised in Elaboration against the AC-005 path, and NFR-001's two thresholds — full page load including the script, and the clocking operation — are the measurements that decide it. The Design Model fixes the path at INT-001 `RecordPressAsync`: one insert, no audit call, a unique index on the idempotency key; CLS-011 is the one client-side script (CON-012). At the Elaboration E-4 planning stage the script is composed on the candidate ref PR #24 and held by Issue #26; Issue #5 is open — no harness runs the script and neither threshold is measured | A deviation from CON-012 or AC-005 is raised as a Change Request for the stakeholder to decide; the team does not self-grant it and declared scope is not cut to fit | Open — accepted, pre-granted (STK-001) |
| R007 | Project Manager | Spend is measured at the phase close and every later forecast is rebuilt from that measured actual; no token box exists and none is set (CON-016); the plan sizes no work item in a unit this system does not measure. The measured actuals the system records — Inception, 3 iterations, 21,539,828 tokens, 1.2 h agent elapsed time, 60 min queue; Elaboration, 3 iterations, 62,357,309 tokens, 2.7 h agent elapsed time, 0 s queue — are carried in both currencies apart and are the only base the plan quotes | A phase whose spend keeps rising without passing its milestone does not close early: the remedy is another iteration, never cutting or deferring declared scope. What breaks the rise is convergence on the one blocker — Implementation Model#F7 corrected so PR #24 merges onto `iteration/E3`, then the merge onto the head and the Architecture Build | Open — High (P4 × I4 = 16), accepted, pre-granted (STK-001) |
| R008 | Designer | The idempotency key is a unique key on the stored clocking submission and the stored time is the client timestamp; the duplicate path is a test case that verifies UC-001. The Design Model realises this as `ux_clocking_idempotency_key` and INT-001 returning the stored row with `WasDuplicate = true` without writing. At the Elaboration E-4 planning stage the supersession index `ux_clocking_supersedes` still has no assertion that fires it — Issue #17 is open — and the per-case verdict for the duplicate-rejection path is the Test Case artifact's record | A duplicate row on a day is corrected by HR under UC-011 — audited with who, when, previous value and reason; the employee has no self-service path (CON-002) | Open — accepted |
| R009 | Software Architect | The version policy is recorded and anchored before implementation starts, and the Architecture Baseline stage of Elaboration resolves it against the registry; the build targets the pinned major (CON-011, CON-013). The Design Model fixes the physical schema on PostgreSQL 18 with Npgsql 10.0.0 inside the pin — the resolution the mitigation names; the pin has been exercised in CI on the ephemeral PostgreSQL 18 the build provisions | An unavailable pinned major is a Change Request against the constraint — the team does not float the major; the estate is Infrastructure's and is not re-platformed for this project | Open — accepted |
| R010 | Test Manager | Each acceptance criterion is bound to the iteration whose exit criteria name it and to the evidence that closes it (Iteration Plan, Evaluation Criteria); the AC-005 outage path is exercised at the 5-minute boundary against the stand-in; human validation is recorded as queue time, not as agent work. At the Elaboration E-4 planning stage AC-005's client half is still unexecuted — the evidence state is the one the Test Evaluation Summary's Test Summary section records, and the exit criteria name what must execute | A human validation round that does not complete inside the phase does not let the phase close early; the remedy is another iteration | Open — accepted, pre-granted (STK-001) |
| R011 | Integrator | The Integrator re-runs the project build `.github/workflows/ci.yml` at the then-head of `main` as the Architecture Build stage and establishes a successful run there before any component build or architecture build rests on it; the declared build of record is only ever a run whose commit is the head it is read against. The observation is carried by this row and cited, never restated, by the Iteration Plan. At the Elaboration E-4 planning stage the avoid stage has not executed: the head of `main` carries no architectural mechanism, because the composition is held by Issue #26 and is not merged | If the run at the head does not go green, the Integrator fixes the build before Architecture Test Execution starts: a red or cancelled run at the head is a defect in the build, not a risk to the architecture, and no Test Case is executed against it | Open — avoid; the avoid stage is the Integrator's Architecture Build, after the composed candidate ref merges; Moderate (P2 × I3 = 6) |
| R012 | Project Manager | Every finding a withheld sanction turns on is corrected before the milestone review is re-run, so the question is put to a corrected baseline; the declared scope is unchanged by a refusal and no role is added to recover it. The LCO gate was granted at the third ask once the findings were cleared. At the Elaboration E-4 planning stage the mechanism stands open and un-retired: the stakeholder confirmed what the LCA milestone reviews and refused to sanction advancing at the E-1 close; the LCA reviews at the E-2 and E-3 closes returned Not Accepted | Measured queue time is reported apart and never added to agent time; the ceiling is 14 days, after which the process suspends and nothing is auto-filled. A further refusal is answered by another iteration of the phase, never by cutting or deferring declared scope | Open — High (P4 × I4 = 16), accepted, pre-granted (STK-001); materialised at Gate B |
| R013 | Designer | **Retired at the Elaboration E-2 close.** The Designer's Design Model stage landed the avoid action: `SubjectNewsItemId : long?`, `SubjectAdUserId : string?` and `SubjectCalendarDate : DateOnly?` are on CLS-025 AuditRecord and on the AuditEntry command, INT-008 `AppendAsync` requires the subject of the event per `ck_audit_subject`, and `AuditTrailWriter.ValidateSubject` holds the same rule in code. The cause named in the risk — a class and a contract carrying no subject attribute — is gone from the Design Model's Design Packages and Classes section | Closed with the cause. A failure of TC-040 against the implementation is a defect raised in the SCM issue tracker, not a reopening of this register row | Retired — cause removed by the Design Model, Design Packages and Classes section |
| R014 | Integrator | The three mechanism branches are composed over one composition root before any build or test result is recorded against the head. At the Elaboration E-4 planning stage the composition exists on PR #24 (`feature/E3-R014-composition-root`) and is held CHANGES REQUESTED on Implementation Model#F7 by Issue #26: the clocking POST is mapped inline in `Program.cs`. The avoid stage is F7 corrected on PR #24 (the mapping moved to a `ClockingModule` extension called as one line beside the other module calls; the `using` directives dropped), the Code Reviewer's re-review, PR #24 merged into `iteration/E3`, the post-merge CI run verified, and the iteration-close pull request opened — then the Integrator's Architecture Build. The merge order is the store contract first, then the LDAP read, then the page script | A merge conflict or a behavioural divergence between the branches is a defect in the build, fixed before Architecture Test Execution starts; a branch whose contract diverges is reconciled against INT-001..INT-011 in the same rebase and a divergent design is raised as a Change Request | Open — High (P4 × I4 = 16); MATERIALISED as Issue #15 at the E-2 close, unresolved at the E-3 close (Issue #26) |

```plantuml
@startuml
title Portal — where each avoid stage sits at the Elaboration E-4 planning stage

start

:Risk of the register — fourteen raised, one retired, thirteen open;

if (is the strategy avoid?) then (yes)
  :name the stage whose work removes the cause;

  if (R013 — the audit row cannot name its subject) then (yes)
    :RETIRED — the Designer's Design Model stage landed it;
    note right
      CLS-025 AuditRecord and the AuditEntry command carry
      SubjectNewsItemId, SubjectAdUserId and SubjectCalendarDate;
      INT-008 requires the subject of the event per ck_audit_subject.
      Nothing since restores the cause.
    end note
  elseif (R014 — the three branches merge into one line) then (yes)
    :the merge of the composed candidate ref, then the Architecture Build;
    note right
      The composition EXISTS on PR 24 and its CI run is green on its head.
      It is held CHANGES REQUESTED on Implementation Model F7 by Issue 26,
      and iteration/E3 carries no commit.
      Re-scored High, P4 x I4 = 16 — the avoid stage did not execute.
    end note
  elseif (R011 — the green state describes an earlier commit) then (yes)
    :the Integrator Architecture Build;
    note right
      Not executed — the head of main carries no architectural mechanism,
      because the composition is not merged.
    end note
  endif
else (accept)
  :mitigation and contingency stated in the table above;
  if (magnitude is High or Significant?) then (yes)
    :the stakeholder grant is the recorded pre-grant of STK-001,
    and the class each such risk names;
  else (no — Moderate)
    :acceptance is the Project Manager authority;
  endif
endif

:Open change requests carrying the execution gap;
note right
  Issue 26  Implementer  critical  close F7 on PR 24, merge into iteration/E3
  Issue 27  Implementer  high      the HR report page refuses a malformed month
  Issue 28  Tester       high      twelve designed boundaries unasserted
  Issue 15  Implementer  critical  rebase the three branches over one composition root
  Issue 18  Tester       critical  fail, never return silently, when the store is absent
  Issue 17  Tester       high      fire ux_clocking_supersedes, ux_news_item_featured, ck_audit_subject
  Issue 19  Tester       high      fire trg_clocking_record_guard and the CHECKs
  Issue 20  Implementer  low       reissue the branch under a conforming name
  Issue 5   Tester       high      clocking-retry.js executed by a harness
  Issue 6   Implementer  high      COMP-004 CSV export to the declared contract
  Issue 7   Tester       high      stand-in directory the gateway binds to over TCP
  Issue 8   Integrator   high      CI services: the directory half still unmet
end note

stop

legend right
  No declared scope is cut or deferred to recover an iteration.
  R012 stands open — the LCA milestone reviews at the E-2 and E-3 closes
  returned Not Accepted; the phase opens a fourth iteration.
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
