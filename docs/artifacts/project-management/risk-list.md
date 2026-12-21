## Document Control
- Phase: Construction
- Status: Draft — re-read at the Construction iteration 2 close
- Milestone Target: Initial Operational Capability (IOC) — not achieved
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

**Granting instrument for the accepted risks of this register.** STK-001 pre-grants risk acceptance for R001, R002 and every team-identified risk whose mechanism is set by the declared constraints or lies outside the team's control (Infrastructure, HR, stakeholders) and that cannot be transferred, provided the treatment never cuts or defers declared scope; team-identified risks are adopted as first-class risks in the same numbering series (R003 onwards, in the order raised) so each carries a trace edge into the design. Each risk below states the class it falls in. No risk in this register is accepted on the Project Manager's authority alone; none requires a grant beyond the recorded policy. Two risks stand at High and accepted — R007 and R012, both under the recorded pre-grant; four stand at Significant and accepted — R001 and R004 at exposure 9, R003 and R010 at 12. R015 and R016 stand at High and Significant and are **avoided by a stage**, so no grant is involved in either.

**Risks needing a development organization.** None. Every mechanism named below has an actor inside this project's declared constraints — the team working against the stand-ins of CON-017, the hosted CI, the human gates, or the declared data quality. No risk was retired as not applicable.

**Risks retired by an artifact, a test result or an observation.** Three, none of them at this re-read:

- **R013**, retired at the Elaboration E-2 close on the Design Model's Design Packages and Classes section — CLS-025 AuditRecord and the AuditEntry command carry `SubjectNewsItemId`, `SubjectAdUserId` and `SubjectCalendarDate`, and INT-008 requires the subject of the event per `ck_audit_subject`.
- **R011**, retired at the Construction iteration 1 planning on the build observation this row owns: the declared build's latest `main` run is **50782130326 at commit 9dd742cb, success**. Re-read at the Construction iteration 2 planning, the head has not moved and the run still describes it.
- **R014**, retired at the Construction iteration 1 planning: the composition over one composition root — the four composition modules and the composition root — is on the head of `main` at that same commit, per the Software Architecture Document's Architecture standing section.

**R008 is not retired at this re-read, and the half it lost is named.** R008's cause has two halves. The first — the store does not enforce the idempotency key — is removed by a test result: the unique index on the idempotency key fired on the ephemeral PostgreSQL 18, as the Test Evaluation Summary's Test Summary section records. The second — the day carries at most one effective clock-in and clock-out per employee per calendar date (CON-001) — is **not** removed: `trg_clocking_record_guard` has never fired on a live PostgreSQL 18 and Issue #19 carries the assertion. The concurrent race is Partial on Issue #15. R008 stays open at its recorded Moderate scoring.

**The two avoided risks this register carries, and what the next iteration owes them.** **R015** — a second pipeline file at a path the SCM provider does not read — was re-scored P4 × I4 = 16, High, strategy `avoid` at the Construction C-1 close, on the Iteration Baseline Review's verdict on the iteration-close pull request `PR #39`. At this planning the file stands **emptied on the pull request and not deleted**, so the second pipeline definition is still in the tree and the avoid stage has not executed: the Implementer deletes the file and its directory, the Integrator merges and runs the declared build at the then-head, and the Software Architect re-verdicts the pull request on build structure. **R016** — the executed evidence can report green while the assertions never ran — was raised at the C-1 close at P3 × I4 = 12, Significant, strategy `avoid`, its avoid stage the Tester's Test Execution and the Test Designer's Test Cases stages executing the assertions the seven issues name. Neither stage has executed; both risks stand open at the scoring their rows carry.

**The Construction phase is open and the IOC milestone is not passed.** The IOC milestone review at the Construction C-1 close returned Not Accepted with six open Major records; Gate C was asked there and withheld. This is the Construction iteration 2 planning: the phase iterates on the convergence chain the review recorded, and Gate C is re-asked once at the close of this iteration, after a satisfactory review.

**The head of `main` carries the E-4 composition.** The build observation that decides this is the R011 row's own; the head's architecture content is the Software Architecture Document's Architecture standing section. The C-1 increment is on the iteration branch and not on the head: the iteration-close pull request `PR #39` is open, and its one remediation is outstanding.

**The executed evidence state is its owners' record.** The per-case verdicts belong to the **Test Case artifact**; the mission verdict and the executed evidence state belong to the **Test Evaluation Summary's Test Summary section**. This register states only its own fact per risk: whether an artifact, a test result or an observation has removed the cause named. None has, for R001, R002, R003, R004, R005, R006, R007, R009, R010, R012, R015 or R016; R008 lost the half a test result removed and keeps the half that no result has reached.

**The findings ledger carries the milestone's records; this register cites it and is not their authority.** The IOC milestone review at the Construction C-1 close recorded six open Major records — Design Model#F7, Use-Case Model#F7, Software Architecture Document#F7 and Test Case#F3 (the trace-stewardship class), Implementation Model#F1 and Implementation Model#F2 (the unmerged iteration) — and the open Minor records the ledger names, Risk List#F5, Iteration Assessment#F7 and Test Evaluation Summary#F10 among them. None names a scope change and none raises a risk of this register.

**Seven trace links await a steward's review at this planning.** The trace facts of the Construction C-1 milestone name seven: `SEQ-001 → UC-001` (System Analyst), `R014 → COMP-001` (Software Architect), `R014 → UC-001` and `R014 → UC-007` (System Analyst), `TC-057 → CLS-007` (Designer), `TC-057 → UC-009` and `TC-057 → UC-010` (System Analyst). Each is cleared by its steward's Formal Trace Registration against the end that changed — the SEQ-001 amendment, the R014 retirement this register records, the TC-057 restatement under Issue #34, the CLS-007 and COMP-001 construction amendments. It is not a risk of this register; the Iteration Assessment's Rework Required and the findings ledger carry it.

**What the measured actuals say about spend.** The system records the closed phases in two currencies, reported apart and never summed: **Inception** — 3 iterations, 21,539,828 tokens of agent work, 1.2 h of agent elapsed time, 60 min of stakeholder queue time; **Elaboration** — 4 iterations, 95,516,963 tokens of agent work, 3.2 h of agent elapsed time, 60 min of stakeholder queue time. No per-iteration figure is recorded and none is quoted: the Construction phase has not closed. **The Construction C-1 iteration's own reading stands as that iteration's measurement**: 71,406,311 tokens of agent work, 1:41:28.1785171 of agent elapsed time, 0:00:00 of stakeholder queue time, 22 agent invocations, 19 user interactions, 14 artifacts and 1,470,541 characters of live surface — recorded in the Iteration Assessment's Adherence to Plan and here, a per-iteration observation and never a forecast base. **R007 stays High**: the milestone has not passed and the phase takes another iteration. No token cap exists (CON-016) and none is set.

**Risks raised across the project.** Sixteen: the two declared inputs R001 and R002, and the fourteen team-identified risks R003–R016. Thirteen stand open; three are retired.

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
  accept on High or Significant is the stakeholder grant.
  Here it is exercised through the recorded pre-granted
  risk acceptance policy of STK-001, whose class each such
  risk names — never self-granted.
end note
@enduml
```

```plantuml
@startuml
title Portal — Risk List re-read at the Construction iteration 2 planning: what stands against each risk

skinparam classAttributeIconSize 0

class "R015 — a second pipeline file at a path the provider does not read" as R15 {
  scoring : P4 x I4 = 16, High, avoid
  evidence : the Iteration Baseline Review on PR 39 returns changes
  requested on build structure; the file stands emptied, not deleted
  verdict : OPEN — the avoid stage has not executed
}

class "R016 — the executed evidence reports green while the assertions never ran" as R16 {
  scoring : P3 x I4 = 12, Significant, avoid
  evidence : the integration suite returns silently when the test store is
  absent (Issue 18), and designed boundaries carry no executed assertion
  verdict : OPEN — the avoid stage has not executed
}

class "R007, R012 — High, accepted under the pre-grant" as HIGH {
  R012 : P4 x I4 = 16 — the stakeholder withholds the sanction at a gate
  R007 : P4 x I4 = 16 — spend rises without the milestone passing
  verdict : both OPEN — the IOC milestone is not passed
}

class "R001, R003, R004, R010 — Significant, accepted" as SIG {
  R003 : P3 x I4 = 12 — the human validation of the real Keycloak and AD
  R010 : P3 x I4 = 12 — the acceptance criteria are conditions on people
  R001 : P3 x I3 = 9 — AD attributes may be empty across the three offices
  R004 : P3 x I3 = 9 — a milestone confirmation gate is a queue of days
  verdict : OPEN — no cause removed
}

class "R002, R005, R006, R008, R009 — Moderate, accepted" as MOD {
  R005 8 / R006 8 / R009 8 / R002 6 / R008 6
  verdict : OPEN — R008 lost the idempotency half on a test result
  and keeps the day-rule half, which no result has reached
}

class "R011 — the green state describes an earlier commit" as R11 {
  status : RETIRED at the C-1 planning
  evidence : run 50782130326 at 9dd742cb, success — the head has not moved
}

class "R014 — the three branches merge into one line" as R14 {
  status : RETIRED at the C-1 planning
  evidence : the composed architecture is on the head at that commit, per the SAD
}

class "R013 — the audit row cannot name its subject" as R13 {
  status : RETIRED at the Elaboration E-2 close
}

R15 --> HIGH
R16 --> HIGH
HIGH --> SIG
SIG --> MOD

note bottom of R13
  Thirteen risks stand open and three are retired.
  No risk is retired at this re-read: neither avoid stage has executed.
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
  :score probability 1..5 and impact 1..5 on the IARI baseline scale;
  :magnitude = the band of the product — never chosen;

  if (strategy is avoid?) then (yes)
    :name the stage whose work removes the cause —
    its phase, its role and what it produces there;
  elseif (strategy is transfer?) then (yes)
    :name who bears the risk instead;
  else (accept)
    :state the mitigation action and the contingency plan;
    if (magnitude is High or Significant?) then (yes)
      :the stakeholder grant, cited verbatim;
      if (the recorded risk acceptance policy covers its class?) then (yes)
        :the pre-grant is the granting answer — cite the class;
      else (no)
        :ask the stakeholder in the round the risk is raised;
        :stays OPEN until answered — never self-granted;
      endif
    else (no — Moderate, Minor, Low)
      :acceptance is the Project Manager authority;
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
| R001 | Active Directory integration: the LDAP attributes the directory reads (job title, extension) may not be filled consistently across the three offices; if not tested early the directory shows gaps. Re-read at the Construction iteration 2 planning: the empty-attribute entry read over the wire at the Construction C-1 iteration ref, and the per-case verdicts and evidence state are the Test Case artifact's and the Test Evaluation Summary's record — no cause is removed by this re-read | 3 | 3 | 9 | Significant | accept — pre-granted, mechanism set by declared constraints (CON-006, CON-017) | CON-006, CON-017, FR-007, UC-007 |
| R002 | Digital clocking adoption: some employees may keep using Excel out of habit if the change is not communicated well | 3 | 2 | 6 | Moderate | accept | BG-003, AC-004, FR-001, UC-001 |
| R003 | The human validation of the real Keycloak and Active Directory, which Infrastructure performs with HR (CON-017), arrives late — the stand-in configuration is not confirmed against the real systems. Re-read at the Construction iteration 2 planning: no artifact read at this planning records the validation arriving, and the phase's milestone is not passed | 3 | 4 | 12 | Significant | accept — pre-granted, mechanism outside the team's control (STK-003, STK-001) and not transferable | CON-017, NFR-004, UC-007 |
| R004 | A milestone confirmation gate: the stakeholder's answer to the milestone review is a queue of days, not a working stretch, and the phase closes only after it arrives — so launch, and with it the three-month adoption window, moves with the queue. Re-read at the Construction iteration 2 planning: Gate C — the IOC confirmation — was asked at the Construction C-1 close and withheld, and is re-asked once at this iteration's close after a satisfactory review | 3 | 3 | 9 | Significant | accept — pre-granted, mechanism outside the team's control (STK-001) | BG-003, AC-004 |
| R005 | Placeholder configuration (CON-017) is breached: a real OIDC client secret or a real LDAP bind credential reaches the repository or a CI log, which is the boundary CON-015 states CI must never cross. Re-read at the Construction iteration 2 planning: no artifact, test result or observation names the breach | 2 | 4 | 8 | Moderate | accept | CON-015, CON-017 |
| R006 | The clocking page's page-level script (AC-005 retry, client timestamp, idempotency key) inside Razor Pages with no SPA (CON-012) cannot hold NFR-001's two thresholds — page under 3 s including that script, clocking operation under 1 s. Re-read at the Construction iteration 2 planning: the script is executed by a Node 22 harness; neither threshold is measured, and the human-measured cases await the corporate-network round (R010) | 2 | 4 | 8 | Moderate | accept — mechanism set by declared constraints (CON-012, AC-005, NFR-001) | AC-005, NFR-001, CON-012, UC-001 |
| R007 | Measured spend rises without the milestone passing: the iteration re-reads the accumulated artifact surface and never closes, which is the schedule slip this process has instead of a calendar. Re-read at the Construction iteration 2 planning: the Construction phase is open and has no phase actual; the Construction C-1 iteration spent 71,406,311 tokens of agent work and 1:41:28 of agent elapsed time, with 0:00:00 of stakeholder queue time, and closed two of its eleven exit criteria — the phase's milestone is not passed and a further iteration is needed | 4 | 4 | 16 | High | accept — pre-granted, mechanism set by declared constraints (CON-016: no token cap, no scope cut) | CON-016 |
| R008 | A clocking POST retried on the AC-005 path is accepted twice: the idempotency key is not enforced in the store and the day carries a duplicate clocking. Re-read at the Construction C-1 close: the unique index on the idempotency key fired on the ephemeral PostgreSQL 18 — that half of the cause is removed by a test result. The second half is not: `trg_clocking_record_guard` has never fired on a live PostgreSQL 18 (Issue #19), so the day rule (CON-001) is unproven at the store. Re-read at the Construction iteration 2 planning: unchanged | 2 | 3 | 6 | Moderate | accept — mechanism set by a declared constraint (AC-005; CON-001 one pair per day) | AC-005, CON-001, UC-001 |
| R009 | The recorded version policy (.NET 10, PostgreSQL 18 major pinned, CON-011, CON-013) cannot be honoured by the hosted CI build or the Infrastructure-managed estate, and the pinned major is not available without a deviation. Re-read at the Construction iteration 2 planning: the declared build carries the pinned pair and no artifact names a deviation | 2 | 4 | 8 | Moderate | accept | CON-011, CON-013, NFR-006 |
| R010 | The acceptance criteria AC-001 to AC-005 are conditions on people using the portal on the corporate network (a real outage, 200 employees, three months of adoption): the phase whose exit criteria name them cannot close on CI evidence alone, and a human validation round adds queue time the plan did not count as working time. Re-read at the Construction iteration 2 planning: no acceptance criterion is verified and none is re-bound; the evidence state is the Test Evaluation Summary's record | 3 | 4 | 12 | Significant | accept — pre-granted, mechanism outside the team's control (STK-004, STK-001) | AC-001, AC-002, AC-003, AC-004, AC-005 |
| R011 | The project build's green state describes an earlier commit than the head of `main` — a commit lands at the head with no successful run observed there, and a build rests on a run state nobody has observed. **Retired at the Construction iteration 1 planning**: the declared build's latest `main` run is 50782130326 at commit 9dd742cb, success — a run that describes the then-head — and the Software Architecture Document's Architecture standing section states the composed architecture sits on that head. Re-read at the Construction iteration 2 planning: the head has not moved and the run still describes it. The mechanism returns for any later commit that lands there without a successful run observed at it | 2 | 3 | 6 | Moderate | retired — cause removed by the Integrator's Iteration Build at the then-head of `main` | CON-015 |
| R012 | The stakeholder withholds the sanction at a milestone review: the answer is the stakeholder's alone, and a withheld sanction sends the phase into an iteration the roadmap did not plan. Re-read at the Construction iteration 2 planning: it materialised at the LCO and LCA gates and again at the Construction C-1 close, where the IOC review returned Not Accepted; this phase takes an iteration it did not plan. Gate C is re-asked at this iteration's close and Gate D lies ahead | 4 | 4 | 16 | High | accept — pre-granted, mechanism outside the team's control (STK-001) | BG-001, BG-002, BG-003, AC-004 |
| R013 | The audit record cannot name its subject: CLS-025 AuditRecord and the AuditEntry command carried Event, ActorAccount, OccurredAtUtc, PreviousValue and Reason and no subject, so a row could not tell which news item was published, edited or unpublished, whose worker category changed, or whose day was corrected. **Retired at the Elaboration E-2 close** — the Design Model's Design Packages and Classes section carries `SubjectNewsItemId`, `SubjectAdUserId` and `SubjectCalendarDate` on CLS-025 AuditRecord and on the AuditEntry command, makes INT-008 require the subject of the event per `ck_audit_subject`, and holds the same rule in `AuditTrailWriter.ValidateSubject` | 1 | 3 | 3 | Minor | retired — cause removed by the Design Model, Design Packages and Classes section | NFR-003, CON-002, UC-003, UC-008, UC-011 |
| R014 | The three architectural mechanism branches merge into one line: the branches were built in parallel against the same interfaces and one concrete divergence was already recorded. **Materialised at the Elaboration E-2 close** as Issue #15, and held EC-30, EC-31, EC-41 and EC-42 open through two iterations. **Retired at the Construction iteration 1 planning**: the composition over one composition root — the four composition modules and the composition root — is on the head of `main` at commit 9dd742cb, per the Software Architecture Document's Architecture standing section, so the three mechanisms are one line and no branch holds the composition | 2 | 4 | 8 | Moderate | retired — the merge of the composition over one composition root removed the cause | CON-011, CON-015, UC-001, UC-007 |
| R015 | A second pipeline file sits at a path the SCM provider does not read and has already diverged from the declared build — a green run of the declared build can cease to describe what CI actually executes, and the build state the milestone reads rests on a pipeline nobody runs. **Re-scored at the Construction C-1 close, P2 × I3 → P4 × I4**, and standing at that scoring at the iteration 2 planning: the Iteration Baseline Review on the iteration-close pull request `PR #39` returned changes requested on build structure for it; the file stands **emptied on the pull request and not deleted**, so the second definition is still in the tree, the pull request did not merge, and the phase needs an iteration it did not plan | 4 | 4 | 16 | High | avoid — the Implementer's Component Implementation stage deletes the duplicate workflow file and its directory; behind it the Integrator's Iteration Build merges the pull request and runs the declared build at the then-head, and the Software Architect re-verdicts the pull request on build structure | CON-015 |
| R016 | The executed evidence reports green while the assertions never ran: the integration suite returns silently when the test store is absent (Issue #18), the featured trigger, the supersession index, the audit CHECK and the clocking guard have never fired on a live PostgreSQL 18 (Issues #17, #19), twelve designed boundaries carry no executed assertion (Issue #28), three AC-005 client boundaries are not driven by the harness (Issue #35), and the Madrid month boundary and the 401 scenario are undriven (Issues #40, #41). A designed boundary with no assertion cannot fail, so a defect on any of them ships green. Raised at the Construction C-1 close on the Test Evaluation Summary's residual-risk statement; **open at the Construction iteration 2 planning, its avoid stage not yet executed** | 3 | 4 | 12 | Significant | avoid — the Tester's Test Execution stage executes the assertions those seven issues name, and the Test Designer's Test Cases stage replaces the suite's silent return with an explicit failure (Issue #18) | CON-015, NFR-003, FR-009, UC-001, UC-009 |
## Risk Mitigation and Contingency
Thirteen risks stand open and three are retired. R013's cause was removed at the Elaboration E-2 close; R011's and R014's causes are removed at the Construction C-1 planning, each on the record the row names. **R015 and R016 are avoided by a stage** — the two risks this register's strategy column carries as `avoid`, and the only two, each with the phase, the role and what it produces there named in its row. No stage the team runs removes the mechanism of R001 or R003: the empty AD attributes across the three offices are Infrastructure's data (CON-006) and the validation of the real Keycloak and AD is Infrastructure's with HR (CON-017) — which is why both are accepted with a mitigation and a contingency, as their rows and this table's Status column carry them.

Every other risk is accepted. R001, R003, R004, R007, R010 and R012 stand in the pre-granted class of STK-001 at Significant or High — R001 and R004 at exposure 9, R003 and R010 at 12, R007 and R012 at 16 — and each names the class of the recorded pre-grant it falls in: the mechanism set by the declared constraints or outside the team's control, and not transferable. R002, R005, R006, R008 and R009 are accepted inside Moderate on the Project Manager's authority, each on the declared constraint its strategy column names.

**What the Construction iteration 2 close proved, per risk.** Neither avoid stage executed: the duplicate `github/workflows/ci.yml` still sits on `PR #39` as an emptied file at a path the provider does not read, and no assertion Issue #17, #19, #28, #35, #40 or #41 names reached an executed verdict. R015 therefore stands open at High, its avoid stage the next iteration's first act (Issue #44, `priority:critical`, executor Implementer, then the Software Architect's re-verdict, the Integrator's merge and the run of the declared build at the then-head). R016 stands open at Significant, its avoid stage the Tester's and the Test Designer's next turn. No risk is retired at this close and none is upgraded on a guess: R001, R002, R003, R004, R005, R006, R007, R008, R009, R010, R012, R015 and R016 stand at the scoring their rows carry.

The per-case verdicts and the executed evidence state are the **Test Case artifact's** and the **Test Evaluation Summary's Test Summary section's** record; this table cites them and never restates them. What each row states is the risk's own fact: which mechanism is proved, which is not, and which change request holds it.

| ID | Owner | Mitigation action | Contingency if it materialises | Status |
|---|---|---|---|---|
| R001 | Software Architect | The stand-in directory of CON-017 carries entries whose job title or extension is empty, so the empty-field path of UC-007 is exercised against the stand-in instead of being discovered against real AD; an empty field renders empty and no default is invented. The Design Model fixes this at CLS-020 and INT-009: an absent attribute is null and is stored nowhere. At the Construction C-1 close the empty-attribute entry reads over the wire at the iteration ref; the per-case verdict is the Test Case artifact's record and the evidence state the Test Evaluation Summary's | The affected field renders empty in the directory; a gap in the real data is corrected inside AD by Infrastructure (STK-003), outside the portal and outside this project — no portal-side workaround and no local copy | Open — accepted, pre-granted (STK-001); Significant |
| R002 | Project Manager | Adoption is measured by the declared goals (BG-003, AC-004); the product surface is fixed to require no training (one press for clocking, NFR-009 English UI, CON-019 authoritative design) | If adoption lags BG-003 after go-live, the response is a stakeholder decision: the portal's declared scope is unchanged and no declared scope is cut to chase adoption | Open — accepted, pre-granted (STK-001) |
| R003 | Software Architect | Every directory and sign-in path is built and tested against the CON-017 stand-ins with placeholder values held in configuration, so no stage waits for Infrastructure; the human validation is named a risk in the plan rather than scheduled as work. The Design Model states the placeholders on PortalIdentityOptions and LdapDirectoryOptions. At the Construction iteration 2 close no artifact read records the validation arriving, and the plan carries R003 in every place risks are named | The milestone is not closed before the validation arrives; the remedy the policy names is another iteration, never a scope cut | Open — accepted, pre-granted (STK-001); Significant (P3 × I4 = 12) |
| R004 | Project Manager | Each gate is asked once, with its question stated in the risk it bounds, so the queue is opened once; the gate is carried in the Iteration Plan as days of queue time and never as a forecast. Gate A was granted at the third ask; Gate B at the Elaboration E-4 close; Gate C — the IOC confirmation — was asked at the Construction C-1 close and withheld, and is re-asked at the close of the next iteration | Measured queue time is reported apart from agent time; the ceiling is 14 days, after which the process suspends and nothing is auto-filled; remedy is another iteration | Open — accepted, pre-granted (STK-001); Significant |
| R005 | Integrator | Every OIDC and LDAP setting is a placeholder held in configuration and never in code (CON-017); the CI workflow holds no production data or credentials and never deploys (CON-015); the real values are written by Infrastructure at deployment | A real credential that reaches the repository or a CI log is rotated by its owner — Infrastructure for Keycloak and AD; the configuration is corrected under a Change Request | Open — accepted |
| R006 | Software Architect | The clocking page script is exercised by a Node 22 harness against the AC-005 path, and NFR-001's two thresholds — full page load including the script, and the clocking operation — are the measurements that decide it. The Design Model fixes the path at INT-001 `RecordPressAsync`: one insert, no audit call, a unique index on the idempotency key; CLS-011 is the one client-side script (CON-012). At the Construction C-1 close the script executes at the iteration ref; neither threshold is measured, and the human-measured cases await the corporate-network round (R010) | A deviation from CON-012 or AC-005 is raised as a Change Request for the stakeholder to decide; the team does not self-grant it and declared scope is not cut to fit | Open — accepted |
| R007 | Project Manager | Spend is measured at the phase close and every later forecast is rebuilt from that measured actual; no token box exists and none is set (CON-016); the plan sizes no work item in a unit this system does not measure. The closed-phase actuals the system records — Inception, 3 iterations, 21,539,828 tokens, 1.2 h agent elapsed time, 60 min queue; Elaboration, 4 iterations, 95,516,963 tokens, 3.2 h agent elapsed time, 60 min queue — are carried in both currencies apart and are the only base the plan quotes. The Construction iteration 2 reading is recorded in the Iteration Assessment and here and is quoted nowhere as a forecast base | A phase whose spend keeps rising without passing its milestone does not close early: the remedy is another iteration, never cutting or deferring declared scope. What breaks the rise is landing the increment on the head — the duplicate workflow deleted, `PR #39` merged and its baseline tagged, the news family built and executed — and the iteration scoped to the exit criteria it can actually close | Open — High (P4 × I4 = 16), accepted, pre-granted (STK-001) |
| R008 | Designer | The idempotency key is a unique key on the stored clocking submission and the stored time is the client timestamp; the duplicate path is a test case that verifies UC-001. The Design Model realises this as `ux_clocking_idempotency_key` and INT-001 returning the stored row with `WasDuplicate = true` without writing. At the Construction C-1 close the store unique index fired on the ephemeral PostgreSQL 18, and the day-rule half is unproven: `trg_clocking_record_guard` has never fired (Issue #19); the per-case verdicts are the Test Case artifact's record | A duplicate row on a day is corrected by HR under UC-011 — audited with who, when, previous value and reason; the employee has no self-service path (CON-002) | Open — accepted; the idempotency half removed by a test result, the day-rule half not |
| R009 | Software Architect | The version policy is recorded and anchored before implementation starts; the build targets the pinned major (CON-011, CON-013). The Design Model fixes the physical schema on PostgreSQL 18 with Npgsql 10.0.0 inside the pin; the pin has been exercised in CI on the ephemeral PostgreSQL 18 the build provisions | An unavailable pinned major is a Change Request against the constraint — the team does not float the major; the estate is Infrastructure's and is not re-platformed for this project | Open — accepted |
| R010 | Test Manager | Each acceptance criterion is bound to the iteration whose exit criteria name it and to the evidence that closes it (Iteration Plan, Evaluation Criteria); the AC-005 outage path is exercised at the 5-minute boundary against the stand-in; human validation is recorded as queue time, not as agent work. At the Construction iteration 2 close no acceptance criterion is verified and none is re-bound — the evidence state is the one the Test Evaluation Summary's Test Summary section records | A human validation round that does not complete inside the phase does not let the phase close early; the remedy is another iteration | Open — accepted, pre-granted (STK-001); Significant |
| R011 | Integrator | **Retired at the Construction iteration 1 planning.** The declared build's latest `main` run describes the head it is read against: read live at this close, run 50854079421 at commit f119910b on `main`, success, completed 2026-12-21 17:09:07Z. The mechanism returns for any later commit that lands at the head without a successful run observed there: the plan's Iteration Build work item runs the declared build at the then-head after the iteration-close pull request merges, before any build or test result rests on it | If the run at the head does not go green, the Integrator fixes the build before Test Execution starts: a red or cancelled run at the head is a defect in the build, not a risk to the architecture, and no Test Case is executed against it | Retired — cause removed by the Integrator's Iteration Build at the then-head of `main` |
| R012 | Project Manager | Every finding a withheld sanction turns on is corrected before the milestone review is re-run, so the question is put to a corrected baseline; the declared scope is unchanged by a refusal and no role is added to recover it. The LCO gate was granted at the third ask and the LCA gate at the Elaboration E-4 close, both once the findings were cleared; the IOC gate was asked at the Construction C-1 close and withheld on six open Major findings | Measured queue time is reported apart and never added to agent time; the ceiling is 14 days, after which the process suspends and nothing is auto-filled. A further refusal is answered by another iteration of the phase, never by cutting or deferring declared scope | Open — High (P4 × I4 = 16), accepted, pre-granted (STK-001); materialised at every gate so far |
| R013 | Designer | **Retired at the Elaboration E-2 close.** The Designer's Design Model stage landed the avoid action: `SubjectNewsItemId : long?`, `SubjectAdUserId : string?` and `SubjectCalendarDate : DateOnly?` are on CLS-025 AuditRecord and on the AuditEntry command, INT-008 `AppendAsync` requires the subject of the event per `ck_audit_subject`, and `AuditTrailWriter.ValidateSubject` holds the same rule in code | Closed with the cause. A failure of TC-040 against the implementation is a defect raised in the SCM issue tracker, not a reopening of this register row | Retired — cause removed by the Design Model, Design Packages and Classes section |
| R014 | Integrator | **Retired at the Construction iteration 1 planning.** The composition over one composition root — the four composition modules and the composition root — is on the head of `main` at commit 9dd742cb, per the Software Architecture Document's Architecture standing section; the three mechanisms are one line and no branch holds the composition. For the component work that follows, the composition-root rule of the Implementation View holds: one module per component, `Program.cs` calling the module extensions and nothing else | A behavioural divergence between the branches is a defect in the build, fixed before Test Execution starts; a branch whose contract diverges is reconciled against INT-001..INT-011 in the same rebase and a divergent design is raised as a Change Request | Retired — the merge of the composition over one composition root removed the cause |
| R015 | Integrator | **The avoid stage did not execute at Construction iteration 2, and the risk stands at P4 × I4 = 16.** The declared build is one pipeline, `.github/workflows/ci.yml`, held by path by the Integrator. The duplicate `github/workflows/ci.yml` stands **emptied to zero bytes on `PR #39` and not deleted**, so a second pipeline definition is still in the tree at a path the provider does not read and the Iteration Baseline Review re-emitted its changes-requested verdict on it. The Implementer's Component Implementation stage deletes the file and its directory (Issue #44, `priority:critical`); the Integrator's Iteration Build then merges `PR #39` onto `main`, tags its baseline and runs the declared build at the then-head; the Software Architect's Iteration Baseline Review re-verdicts the pull request on that correction | A build state read from a pipeline the provider does not execute is a defect in the build; the Integrator corrects the pipeline before any test result or gate verdict rests on it, and the milestone review is not asked on a run the declared build did not produce | Open — avoid; High (P4 × I4 = 16) |
| R016 | Tester | **Raised at the Construction C-1 close; its avoid stage did not execute at iteration 2.** The Tester's Test Execution stage executes the assertions Issues #17, #19 (the store constraints fire), #28 (the designed boundaries), #35, #40 and #41 (the harness scenarios and the Madrid month boundary), and the Test Designer's Test Cases stage replaces the integration suite's silent return with an explicit failure (Issue #18), so a run without the store cannot report green. Every one is inside the phase's own declared test scope (CON-015: CI builds and tests only) and none adds declared scope | An assertion that still cannot fail is a defect in the test effort raised in the SCM issue tracker; the milestone review is not asked on an evidence state in which a designed boundary has no assertion, and the phase takes another iteration | Open — avoid; Significant (P3 × I4 = 12) |

**What the two avoid stages owe the next iteration, named once.** R015: the Implementer deletes `github/workflows/ci.yml` and the `github/` directory from `PR #39`; the Software Architect's Iteration Baseline Review re-verdicts the pull request on build structure; the Integrator merges, tags the C-1 baseline and runs the declared build at the then-head. R016: the Test Designer replaces the integration suite's silent return with an explicit failure and the Tester executes the assertions the six issues name on a live PostgreSQL 18 and against the CON-017 stand-ins. Neither stage is a scope change and neither adds an agent role.

**Seven trace links awaited a steward's review at the Construction C-1 close, and all seven read unmarked at this close.** The trace tree read at this assessment returns `SEQ-001 → UC-001`, `R014 → UC-001`, `R014 → UC-007`, `TC-057 → UC-009` and `TC-057 → UC-010` (System Analyst), `TC-057 → CLS-007` (Designer) and `R014 → COMP-001` (Software Architect) with no SUSPECT marker — each steward's Formal Trace Registration landed this cycle, which is EC-73. It was never a risk of this register; the findings ledger and the Iteration Assessment's Rework Required carry it.

```plantuml
@startuml
title Portal — where each avoid stage sits at the Construction iteration 2 close

start

:Risk of the register — sixteen raised, three retired, thirteen open;

if (is the strategy avoid?) then (yes)
  :name the stage whose work removes the cause;

  if (R015 — a second pipeline file, P4 x I4 = 16) then (yes)
    :Implementer — Component Implementation: delete the duplicate
    workflow file and its directory (Issue 44, critical); behind it
    the Integrator Iteration Build merges PR 39, tags the baseline and
    runs the declared build at the then-head, and the Software Architect
    re-verdicts the pull request on build structure;
    note right
      The file was emptied to zero bytes on PR 39 and not deleted. The
      Iteration Baseline Review re-emitted its changes-requested verdict
      for exactly this file. Nothing merges before it is deleted.
    end note
  elseif (R016 — evidence green while the assertions never ran, P3 x I4 = 12) then (yes)
    :Tester — Test Execution: execute the assertions Issues 17, 19, 28,
    35, 40 and 41 name; Test Designer — Test Cases: replace the suite
    silent return with an explicit failure (Issue 18);
    note right
      A designed boundary with no assertion cannot fail, so a defect on
      any of them ships green. CON-015 permits the CI to assert this;
      no scope is added to do it.
    end note
  else (no other avoid stage stands open)
    :no other risk of the register is avoided by a stage;
  endif
else (accept or retired)
  :mitigation and contingency stated in the table above;
  if (magnitude is High or Significant?) then (yes)
    :the stakeholder grant is the recorded pre-grant of STK-001,
    and the class each such risk names;
  else (no — Moderate)
    :acceptance is the Project Manager authority;
  endif
endif

:Retired on the record that removed the cause;
note right
  R013  Elaboration E-2 close — the Design Model section that carries
        the audit subject attributes
  R011  Construction C-1 planning — a run at the head of main, success;
        re-read live at this close: run 50854079421 at f119910b
  R014  Construction C-1 planning — the composed architecture on the head
end note

:Open change requests carrying the execution gap;
note right
  the Change Request ledger is the authority on the live state of
  every one of them, and it is read there; this register cites no
  count of an open issue.
end note

stop

legend right
  No declared scope is cut or deferred to recover an iteration.
  R012 stands open — the IOC milestone is not passed and Gate C is re-asked
  at the close of the next iteration.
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
| R015 | — | DependsOn | CON-015 |
| R016 | — | DependsOn | CON-015, NFR-003, FR-009, UC-001, UC-009 |
