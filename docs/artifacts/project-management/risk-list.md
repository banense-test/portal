## Document Control

Phase: Inception
Status: Draft — updated at Inception Iteration 1 close assessment (LCO review pending)
Milestone Target: Lifecycle Objectives (LCO) — end-of-Inception milestone (not yet achieved)

## Risk Classification

All risks are scored on the IARI risk scale (Development Case §9.10 / IARI DC baseline Risk magnitude): Probability 1–5, Impact 1–5, exposure = P × I, and magnitude is strictly the band of that product. This artifact defines no scale of its own. Only declared `RNNN` identifiers are used; no new `RNNN` labels are minted by the Project Manager.

```plantuml
@startuml
title Risk Classification Structure and Inception I1 Close Positions (IARI Scale, DC §9.10)

enum Probability {
  P1 Very low (<=10%)
  P2 Low (11-30%)
  P3 Medium (31-50%)
  P4 High (51-70%)
  P5 Very high (>70%)
}

enum Impact {
  I1 Very low (no deviation worth recording)
  I2 Low (extra work in current iteration)
  I3 Medium (objective slips to later planned iteration)
  I4 High (milestone slips - unplanned iteration)
  I5 Very high (declared requirement/constraint unmet)
}

enum MagnitudeBand {
  Low (1-2)
  Minor (3-4)
  Moderate (5-8)
  Significant (9-12) - stakeholder grant to accept
  High (15-25) - stakeholder grant to accept
}

enum Strategy {
  Avoid
  Transfer
  Accept
}

class Risk {
  id : RNNN (declared input only)
  probability : Probability
  impact : Impact
  exposure : int = P * I
  magnitude : MagnitudeBand (band of exposure)
  strategy : Strategy
  owner : string
  mitigation : string
  contingency : string
}

Risk --> Probability
Risk --> Impact
Risk --> MagnitudeBand : derived from P x I
Risk --> Strategy

class R001_Instance as "R001 (declared)" {
  P = 3, I = 3 -> exposure 9
  magnitude = Significant
  strategy = Avoid (no self-granted accept)
  state at I1 close = Open, avoidance designed not executed
}
class R002_Instance as "R002 (declared)" {
  P = 3, I = 2 -> exposure 6
  magnitude = Moderate
  strategy = Accept (PM authority; mitigation + contingency)
  state at I1 close = Open, accepted, unverified
}

Risk <|-- R001_Instance
Risk <|-- R002_Instance

note bottom of Risk
  Human gates are bounded separately in Risk List:
  estimate NONE, queue ceiling 14 days (then process SUSPENDS,
  nothing auto-filled), actual queue days reported apart.
  Development-organization risks (staffing, morale, turnover)
  retired as not applicable: no human dev-org actor in IARI.
  Keycloak/AD availability, configuration and ownership are
  Infrastructure's per CON-015 — not project risks.
end note
@enduml
```

```plantuml
@startuml
title Risk Response and Human Gate Bound Flow (R001, R002, CON-014)

start
:Identify or re-score declared risk on IARI P (1-5) x I (1-5) scale;
:Compute exposure = P x I and read magnitude band
(Low 1-2, Minor 3-4, Moderate 5-8, Significant 9-12, High 15-25);

if (Mechanism needs human development organization
(staffing, morale, turnover) or violates CON-015?) then (yes)
  :Retire as not applicable with recorded reason;
  stop
else (no)
endif

if (Strategy?) then (Avoid)
  :Name phase, role, stage and artifact that removes cause;
  :Execute avoidance work items in Iteration Plan;
elseif (Transfer) then
  :Name external bearer (e.g., Infrastructure for AD data fixes per CON-013);
else (Accept)
  if (Magnitude is High or Significant?) then (yes)
    :Ask stakeholder via ask_stakeholder (yes_no) in-round;
    if (Stakeholder grants acceptance?) then (yes)
      :Record verbatim answer against risk;
    else (no or unanswered)
      :Keep risk OPEN (never self-grant);
      stop
    endif
  else (Moderate / Minor / Low — PM authority)
    :Record PM acceptance with mitigation AND contingency;
  endif
endif

:Monitor trigger indicators each iteration;
if (Human gate waiting — CON-014 validation or milestone confirmation?) then (yes)
  :Record queue days separately from agent tokens/time (estimate NONE);
  if (Queue time reaches 14 days ceiling?) then (yes)
    :Process SUSPENDS — nothing auto-filled;
    :Escalate to stakeholder via ask_stakeholder;
  else (below 14 days)
    :Continue bounded wait; report queue days in Iteration Assessment;
  endif
endif
stop
@enduml
```

### Feasibility and Alternatives (Risk List Attributes)

| Attribute | Assessment | Affected Alternatives / Contingency Branches |
|---|---|---|
| Technical feasibility | Feasible on declared stack: .NET 10 Razor Pages + REST API (CON-001, CON-002), PostgreSQL 18 (CON-003), pre-existing internal Keycloak OIDC client already registered with credentials held by development team (STK-003, CON-004, CON-005), read-only LDAP to AD (CON-006). Candidate architecture is specified in SAD (`COMP-001`–`COMP-010`, ADR-001–ADR-009) and the `net10.0` build/CI skeleton is proven on hosted CI (`.github/workflows/ci.yml`, run `53299233344`, commit `4d55ec9ce12a05330267abd84687e53db02958c1`, status `success`). Product mechanisms remain unimplemented and unproven. Team builds and tests against stand-ins only (CON-014). Architectural Proof-of-Concept optional trigger is NOT fired (Development Case). | Alternative of querying Keycloak for directory attributes rejected (CON-006). Alternative of caching employee records locally rejected (CON-012). Contingency branch for LDAP attribute-name mismatch: externalize attribute mappings in configuration (CON-014) and adjust mapping via Change Request after human validation feedback, never by writing to AD (CON-013). |
| Operational feasibility | Feasible on Infrastructure's existing internal Windows Server estate with PostgreSQL 18 installed and backed up by Infrastructure's existing practice (CON-003, CON-007, CON-018). Hosting, packaging, configuration handover and two-gate acceptance are specified in `docs/DEPLOYMENT_STRATEGY.md` (IIS + ANCM in-process, framework-dependent publish, idempotent SQL migration scripts applied by Infrastructure). Infrastructure operates production after handover at end of Transition (CON-016). | Alternative of cloud hosting or external access rejected (CON-007, CON-010). Alternative of project-owned backup tooling rejected (CON-018). |
| Economic / funding feasibility | No AI token budget or cap exists and none is set by the team (CON-009). Inception Iteration 1 measured spend is **12,824,461 tokens** and **2:54:21.2597243 agent elapsed time** (human queue time **0:00:00** before the end-of-iteration approval gate, which is not measured). These measured actuals are the baseline for forecasting Elaboration Iteration 1 and the Elaboration phase in the next Iteration Plan update. Declared scope is never cut or deferred to fit an estimate. Funding justification belongs to Vision (System Analyst); no Business Case artifact is produced by PM and no financial ROI figure is invented. | Contingency branch for rising token spend without milestone passage: treat as process slip signal — adjust iteration count or role assignment in next Iteration Plan, never cut declared scope (CON-009). |
| Schedule / human-gate feasibility | Agent work is denominated in tokens and measured agent elapsed time; human gates are denominated in days of queue time (estimate NONE, ceiling 14 days). Inception Iteration 1 recorded **0:00:00** stakeholder waiting time before the end-of-iteration approval gate; the LCO confirmation gate opens only after a satisfactory LCO milestone review. | Contingency branch at 14 days human queue ceiling: process SUSPENDS (nothing auto-filled) and PM escalates to stakeholder via `ask_stakeholder`. |
| Recommendation | Proceed to LCO milestone review on the declared scope with R001 avoided through stand-in + configuration + human-validation controls and R002 accepted at Moderate with usability and communication mitigations. Both risks remain OPEN because Inception produced specifications and candidate design only, not executable avoidance or adoption evidence. No High or Significant risk is accepted, so no stakeholder risk-acceptance grant is requested in this round. | If LCO review finds scope or constraint contradictions, route through Change Control Manager as a Change Request rather than silently altering declared scope. |

### Risk Attribute Measurement Goals

| Risk Attribute / Metric | Measurement Goal (Decision Enabled) |
|---|---|
| Exposure (P × I) and magnitude band per declared risk | Decide whether acceptance requires stakeholder grant (High/Significant) or PM authority (Moderate/Minor/Low), and prioritize avoidance work in the iteration plan. |
| Human gate queue days (actual elapsed days waiting on stakeholder or Infrastructure/HR validation) | Detect human-gate bottleneck before the 14-day suspension ceiling; trigger escalation at ceiling. Never summed with agent tokens or agent elapsed time. |
| Stand-in test coverage of empty AD job title / extension and HR vs. non-HR claims (pass/fail count from test runs) | Decide whether R001 avoidance controls are effective before human validation against real AD (CON-014). |
| Measured tokens and agent elapsed time per iteration (reported apart from human queue days) | Forecast the next iteration's and next phase's spend from measured actuals (CON-009) and detect spend rising without milestone passage. |

## Risk Register

| Risk ID | Description (Mechanism and Actor) | P | I | Exposure | Magnitude | Strategy | Owner | Status | Traces To |
|---|---|---|---|---|---|---|---|---|---|
| R001 | Active Directory integration: LDAP attributes the directory reads (job title, extension) may not be filled consistently across the 3 offices. Actor: AD data state maintained by Infrastructure (CON-013) surfaced through UC-011 / UC-003 / UC-004 LDAP projection; if untested early, directory shows gaps and AC-003 lookup degrades. | 3 (Medium, 31–50%) | 3 (Medium: iteration objective slips to later planned iteration if unhandled) | 9 | Significant | Avoid | Software Architect (mapping/empty-value contract in SAD) and Implementer (stand-in fixtures and tolerant rendering in Elaboration); PM tracks | Open — avoidance designed in SAD (`COMP-006` `AttributeMap`, `—` rendering, ADR-004) and specified in Supp Spec (`CON-014-STANDIN`, UC-011 A1), but not yet executed: SAD State of the Architecture cites no LDAP adapter, no LDAP stand-in fixtures and no passing stand-in tests. Re-score unchanged at P=3, I=3 (exposure 9, Significant). | UC-011, FR-011, CON-006, CON-012, CON-014 |
| R002 | Digital clocking adoption: some employees (STK-004) may keep using Excel out of habit if the change is not communicated well, threatening BG-002 (100% elimination of Excel for new clockings) and BG-003 (80% adoption within 3 months). | 3 (Medium, 31–50%) | 2 (Low: extra work inside current iteration / adoption follow-up; declared iteration objectives still met) | 6 | Moderate | Accept | Project Manager (product mitigations); STK-001 HR Director (external communication and floor support) | Open — accepted (Moderate, PM authority), unverified: SAD State of the Architecture confirms only the skeleton heading page exists; `CON-019` clocking UI, UC-001 implementation, AC-001/AC-004 usability evidence, AC-005 offline resilience and STK-001 go-live communication are all still missing. Re-score unchanged at P=3, I=2 (exposure 6, Moderate). | UC-001, FR-001, FR-013, AC-001, AC-004, BG-002, BG-003 |

### Human Gate Bounds (Estimate NONE — Never Forecast as Work)

Human gates are risks of waiting, not agent work items. Each carries estimate **NONE** and a queue ceiling of **14 days**; at 14 days of queue time the process SUSPENDS and nothing is auto-filled. Actual queue days are measured and reported separately from agent tokens and agent elapsed time.

| Human Gate | Participants | Declared Basis | Estimate | Queue Ceiling | Measured Queue at Inception I1 Close | Trigger / Contingency at Ceiling |
|---|---|---|---|---|---|---|
| Real Keycloak and real AD validation feedback | Infrastructure (STK-003) with HR (STK-001); feedback consumed by System Analyst / Software Architect | CON-014, CON-015 (human work outside team execution; feedback must reach team before Elaboration closes) | NONE | 14 days of queue time | Gate not yet opened (scheduled in Elaboration; SAD OA-6). | If feedback has not arrived within 14 days of the gate opening (or before Elaboration close is threatened), process SUSPENDS and PM escalates via `ask_stakeholder`. Resulting changes enter only via Change Request to Change Control Manager. |
| LCO milestone confirmation and sanction to advance | Stakeholder (asked once by Management Reviewer after satisfactory review) | IARI DC milestone review rule; STK-001 sponsor | NONE | 14 days of queue time | Gate not yet opened: stakeholder waiting before the end-of-iteration approval gate measured **0:00:00**; LCO review has not run. | If unanswered at 14 days queue time, process SUSPENDS; PM does not self-confirm milestone and escalates via `ask_stakeholder`. |

### Risks Retired as Not Applicable (Reason Recorded, No Strategy)

| Candidate Risk Source | Reason Retired as Not Applicable |
|---|---|
| Development-organization staffing, skills, morale, turnover, or interpersonal friction | IARI executes with LLM agent roles; there is no human development organization whose staffing or morale can fail. The stakeholder is the only human decision-maker in the loop (plus external Infrastructure/HR humans in their declared operational roles). |
| Keycloak or Active Directory availability, configuration, or ownership failures | Explicitly assigned to Infrastructure by CON-015 ("not risks of this project"). Team's obligation is correct use-case behavior against stand-ins (CON-014). |
| Mandatory UI design reference not arriving or needing confirmation | CON-019 states `docs/inputs/employee-portal-design.html` is committed with project inputs, mandatory, not pending, and needs no confirmation. |
| Historical Excel data migration errors or backup design failure | Data migration is excluded (CON-017: portal starts empty; historical sheets stay read-only archive). Backup design/tooling/restore procedures are excluded and covered by Infrastructure's verified existing practice (CON-018). |
| Keycloak deployment, realm design, or client provisioning failure | Excluded by Scope Statement and CON-004; OIDC client is already registered and credentials are with the development team (STK-003). |

## Risk Mitigation and Contingency

| Risk / Gate | Strategy | Mitigation Action (Stage, Owner, Deliverable) | Trigger Indicator | Contingency Plan |
|---|---|---|---|---|
| R001 (Significant, exposure 9) | Avoid | 1. **Inception — Software Architect — Candidate Architecture (SAD):** DONE on paper — SAD ADR-004 and `COMP-006` specify read-only LDAP projection, configurable `Directory:Ldap:AttributeMap` mappings (CON-014), `—` empty job title / extension rendering without dropping entries, and zero employee attribute columns in DB (CON-012).<br>2. **Inception — System Analyst — Supplementary Specification:** DONE — `CON-014-STANDIN` (3 offices, empty job title and empty extension entries, HR and non-HR users) and UC-011 A1 empty-value handling specified.<br>3. **Elaboration I1 — Implementer — Executable Architecture:** build LDAP adapter and test LDAP stand-in (in-memory `ILdapGateway` fake + OpenLDAP wire-level container per ADR-009) seeded with empty job title and empty extension entries across 3 offices; implement tolerant directory projection and configurable attribute mapping; align `appsettings.json` keys to SAD contract (SAD OA-3, OA-4).<br>4. **Elaboration I1 — Tester / Test Analyst — Architecture Test Execution / Test Results Analysis:** verify directory search, seven-field display and empty-attribute rendering against stand-in entries with missing attributes (Test Cases designed by Test Designer, test code pushed by Implementer).<br>5. **Human validation (CON-014, Elaboration I1–I2):** Infrastructure with HR validate against real AD before Elaboration closes; feedback routed via Change Request (SAD OA-6). | Stand-in tests failing on empty job title/extension; LDAP attribute mapping mismatch reported in human validation feedback; directory entries rendering blank rows or errors. | If real AD uses different LDAP attribute names or office/department values, update configuration mappings (CON-014) via Change Request without schema or AD changes (CON-013). Missing values in AD itself are fixed in AD by Infrastructure (Scope Statement, CON-013) — never written back by the portal. If human validation feedback slips toward Elaboration close, apply the 14-day human-gate suspension/escalation rule. |
| R002 (Moderate, exposure 6) | Accept (PM authority — Moderate band) | 1. **UI conformance (CON-019, CON-020, NFR-006):** implement mandatory design reference with single prominent Clock In/Clock Out button, English text, AA accessibility and keyboard operability to minimize friction (Construction I1).<br>2. **Usability verification (Test Case / Test Evaluation Summary in Construction–Transition):** verify AC-001 (clock in/out without help) and AC-004 (80% complete at least one clocking with no prior training) and AC-003 (<10 s colleague lookup).<br>3. **Offline resilience (FR-013, AC-005):** preserve clocking presses during up to 5-minute network outages so network drops do not push employees back to Excel (Elaboration I1 slice, Construction I1 full).<br>4. **Sponsor communication (outside software scope):** STK-001 HR Director communicates go-live and Excel retirement for new clockings (CON-017 keeps historical sheets read-only), per `docs/DEPLOYMENT_STRATEGY.md` §8–§9 pilot and cutover plan. | Usability test results below AC-004 threshold; stakeholder feedback indicating continued Excel use for new clockings; elevated failed/abandoned clocking attempts in testing. | STK-001 leads targeted departmental communication and floor support (outside portal scope). Team fixes verified usability friction in the clocking flow via Change Request (Implementer in Construction/Transition defect resolution), without adding unrequested features, cutting declared scope, or building Excel import (CON-017). |
| Human gate — CON-014 real Keycloak/AD validation feedback | Accept (bounded wait — inherent to CON-014 human-only validation) | Open gate early in Elaboration I1 (not at Elaboration close) for Infrastructure (STK-003) and HR (STK-001) to run validation against real systems while team completes stand-in verification; provide clear stand-in-verified build and configuration checklist via `docs/DEPLOYMENT_STRATEGY.md` §5 and §7 (already written in Inception). | Queue time accumulating without feedback; Elaboration close approaching without validation outcome. | Estimate NONE; ceiling 14 days queue time. At 14 days (or if Elaboration close is blocked), process SUSPENDS — nothing auto-filled — and PM escalates to stakeholder via `ask_stakeholder`. Feedback requiring changes goes through Change Control Manager as CRs. |
| Human gate — LCO milestone confirmation | Accept (bounded wait — inherent to milestone review) | PM completed Iteration Assessment and Risk List update before milestone review so Management Reviewer presents a complete, evidence-backed package to the stakeholder after a satisfactory review. | Stakeholder confirmation pending after satisfactory milestone review. | Estimate NONE; ceiling 14 days queue time. At 14 days, process SUSPENDS and PM escalates via `ask_stakeholder`. No role other than Management Reviewer asks milestone confirmation. |

## Traceability

| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| R001 | — | DependsOn | UC-011, FR-011, CON-006, CON-012, CON-014 |
| R002 | — | DependsOn | UC-001, FR-001, FR-013, AC-001, AC-004, BG-002, BG-003 |
