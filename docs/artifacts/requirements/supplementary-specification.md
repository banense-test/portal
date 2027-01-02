## Document Control

Phase: Inception
Status: Draft
Milestone Target: Lifecycle Objectives (LCO) — end-of-Inception milestone (not yet achieved)

## Functionality

FURPS+ Functionality covers security, authentication, authorization, auditability, licensing and cross-cutting functional mechanisms that are not standalone use cases (Scope Guard Rule 7, Development Case). Declared sources: NFR-004, NFR-005, FR-001, FR-005, FR-007 to FR-010, FR-012, FR-013, AC-005, CON-004, CON-005, CON-012, CON-013, CON-014. Requirements Specifier refines edge-case flows in Elaboration without relaxing any rule below.

### Cross-Cutting Mechanisms (`<<include>>` from Use Cases — Never Standalone UCs)

Mechanism identifiers `MECH-01` to `MECH-04` are the same labels referenced by the Use-Case Model. They are realized as architecture/design components, never as use cases.

```plantuml
@startuml
title Cross-Cutting Mechanisms and <<include>> Relationships (Not Standalone UCs)

left to right direction
skinparam packageStyle rectangle
skinparam usecase {
  BackgroundColor #FFFFFF
  BorderColor #145A82
  ArrowColor #1B2733
}

actor "Employee\n(STK-004)" as Employee
actor "HR Administrator\n(HR AD group, NFR-005)" as HR
Employee <|-- HR

rectangle "Employee Portal Use Cases (Use-Case Model)" {
  usecase "UC-001..UC-012\n(all 12 use cases)" as AllUC
  usecase "UC-005, UC-007, UC-008,\nUC-009, UC-010, UC-012" as AuditedUC
  usecase "UC-001\nClock In or Out" as UC001
  usecase "UC-004\nExport Monthly CSV" as UC004
}

package "Cross-Cutting Mechanisms (Supplementary Specification)" as Mech {
  usecase "MECH-01 OIDC Authentication\n(CON-004, CON-005, FR-001)" as M_OIDC
  usecase "MECH-02 Two-Level AD-Group\nAuthorization (NFR-005)" as M_AuthZ
  usecase "MECH-03 Audit Trail\n(NFR-004)" as M_Audit
  usecase "MECH-04 Offline Clocking Retry\nand Idempotency (FR-013)" as M_Retry
}

Employee --> AllUC
HR --> AllUC

AllUC ..> M_OIDC : <<include>>
AllUC ..> M_AuthZ : <<include>>
AuditedUC ..> M_Audit : <<include>>
UC001 ..> M_Retry : <<include>>\n(alternative flow A2)
UC004 ..> M_Audit : reads correction audit\nfor Corrected Y/N (no audit write)

note bottom of Mech
  Mechanisms are specified here and realized as
  architecture/design components — NEVER UCs
  (Scope Guard Rule 7, Development Case).
  MECH-04 never applies to directory or news.
end note
@enduml
```

| Mechanism ID | Name | Included By | Declared Source | Binding Rule |
|---|---|---|---|---|
| MECH-01 | OIDC Authentication | `<<include>>` from UC-001 to UC-012 | FR-001, CON-004, CON-005, CON-014 | Portal is strictly an OIDC client of the already-running internal Keycloak: redirect for login, validate token, read roles/groups from claims. Keycloak runs inside the corporate network; login redirect is intra-network and works with no internet link. No Keycloak deployment, realm design, client provisioning scripts or hosting. |
| MECH-02 | Two-Level AD-Group Authorization | `<<include>>` from UC-001 to UC-012 | NFR-005 | Exactly two levels from AD group membership (via claims): members of the HR AD group get HR capabilities; everybody else is an employee with directory/news read and own clockings. No role matrix, no permission administration screen, no rule reading worker category to decide permissions. |
| MECH-03 | Audit Trail (Direct-SQL Read) | `<<include>>` from UC-005, UC-007, UC-008, UC-009, UC-010, UC-012 | NFR-004, FR-005, FR-008, FR-012 | Written in the same database transaction as the business change; read ad hoc directly from PostgreSQL by HR or Infrastructure; no in-portal audit view screen. UC-004 reads clocking-correction audit data to compute `Corrected` (`Y`/`N`) but writes no audit row itself. |
| MECH-04 | Offline Clocking Retry and Idempotency | `<<include>>` from UC-001 (alternative flow A2) | FR-013, AC-005, CON-002 | Page-level JavaScript on the clocking page only; `localStorage` queue; client press timestamp `t_press`; idempotency key; 5-minute retry window measured from `t_press`. Never applied to directory or news. |

### MECH-01 and MECH-02 — Authentication and Two-Level Authorization Flow

```plantuml
@startuml
title MECH-01 OIDC Authentication and MECH-02 Two-Level Authorization (CON-004, CON-005, NFR-005)

|Browser (Chrome / Edge, CON-011)|
start
:Request portal page or action;

|Employee Portal (.NET 10)|
if (Valid OIDC session cookie / token?) then (no)
  :Redirect to Keycloak authorization endpoint
  (intra-network inside corporate network, CON-005);
  |Keycloak (external, pre-existing)|
  :Authenticate corporate AD credentials
  (federated to AD, maintained by Infrastructure);
  :Issue OIDC token with identity and group/role claims;
  |Browser (Chrome / Edge, CON-011)|
  :Follow redirect back to portal callback;
  |Employee Portal (.NET 10)|
  :Validate token signature, issuer and audience
  against configured OIDC settings (CON-014);
else (yes)
endif

:Read group/role claims from validated token (CON-004);
if (Requested action requires HR AD group? (NFR-005)) then (yes)
  if (Principal is member of HR AD group?) then (yes)
    :Execute HR capability (UC-003, UC-004, UC-005,
    UC-007, UC-008, UC-009, UC-010, UC-012);
  else (no)
    :Deny access (403 / access-denied view);
    note right: Worker category NEVER grants permissions (NFR-005).
  endif
else (employee capability)
  :Execute employee capability (UC-001, UC-002, UC-006, UC-011)
  scoped to own AD user id for clockings;
endif
stop
@enduml
```

### NFR-005 — Authorization Model Rules (Functionality / Security)

| Rule ID | Source | Requirement (Testable Statement) | Threshold / Verification |
|---|---|---|---|
| NFR-005-R1 | NFR-005, CON-004 | Authorization derives exclusively from AD group membership (HR AD group) carried in validated OIDC claims. The HR AD group name/identifier is supplied via configuration, never hard-coded. | Stand-in tests with HR-group claim vs. without HR-group claim produce exactly the two declared capability sets. |
| NFR-005-R2 | NFR-005, FR-010 | HR AD group members can: publish, edit, unpublish and feature/unfeature news (FR-007 to FR-010), manage worker categories (FR-012), view all clockings (FR-003), export CSV (FR-004), and correct/insert clockings (FR-005). | 100% of listed HR endpoints/actions succeed for HR-group principal and are denied (403 or access-denied page, never just hidden buttons) for non-HR principal. |
| NFR-005-R3 | NFR-005 | Non-HR employees can: read directory, read news, clock in/out, and view their own clockings. They cannot access any HR action or another employee's clockings. | 100% of HR-only endpoints deny non-HR principal (including direct URL/POST calls); own-clockings queries filter strictly by authenticated AD user id. |
| NFR-005-R4 | NFR-005, Scope Statement | No role matrix, no permission administration screen, no per-worker-category permission rule. HR Administrator is an actor specialization via AD group membership, not a third role tier. | Changing or clearing a user's worker category (UC-012) never alters any authorization outcome. |
| NFR-005-R5 | NFR-005, CON-019 | HR-only navigation items (`Publish news`, `Clocking report`, `Worker categories` in the design reference sidebar, and `Export CSV (HR)` button) are rendered only for HR AD group members, and server-side checks enforce the same rule independently of UI visibility. | Non-HR principal sees no HR-only nav items/buttons and receives denial on direct requests. |

### NFR-004 — Audit Traceability Rules (Functionality / Security)

Scope boundary between a clocking record and an audit record: an ordinary employee clock press (UC-001) persists a clocking record carrying the employee's identity (AD user id / username) and exact recorded time (FR-001; design reference copy "audited with your username and the exact time" refers to this record). NFR-004's separate audit trail applies to the HR actions listed below. Setting or clearing the featured flag (FR-010, UC-010), whether during publish/edit or as a standalone feature action, is audited as a news edit with author + timestamp (FR-008, NFR-004).

```plantuml
@startuml
title MECH-03 Audit Trail Rules and Direct-SQL Read Boundary (NFR-004, FR-005, FR-009, FR-012)

|HR Administrator|
start
:Perform HR action in portal;

|Employee Portal|
:Verify HR AD group membership (MECH-02, NFR-005);

if (Action type?) then (Clocking correction / insertion — UC-005)
  :Validate non-empty free-text reason and valid times;
  if (Valid?) then (no)
    :Reject with validation message; write nothing;
    stop
  else (yes)
    :In ONE database transaction:
    save clocking change AND insert audit row
    (who, when, previous value [null if pure insert], reason);
  endif
elseif (News publish / edit / unpublish / feature — UC-007/008/009/010) then
  :In ONE database transaction:
  save news change (unpublish sets hidden state, NEVER deletes row)
  AND insert audit row (author + timestamp);
elseif (Worker category assign / clear — UC-012) then
  :In ONE database transaction:
  upsert/clear AD user id -> worker category mapping
  AND insert audit row (author + timestamp);
else (Ordinary employee clock press — UC-001)
  :Save clocking record with employee identity and exact time;
  note right: NFR-004 does NOT mandate a separate audit row\nfor ordinary employee clock presses.
endif

|PostgreSQL 18 (CON-003)|
:Commit business row(s) and audit row atomically
(or roll back both on failure);

|HR or Infrastructure (outside portal UI)|
:Read audit ad hoc via direct SQL queries (NFR-004);
note right
  No in-portal audit view screen exists.
  No external compliance regime and no mandated
  retention period apply (NFR-004).
end note
stop
@enduml
```

| Rule ID | Source | Requirement (Testable Statement) | Threshold / Verification |
|---|---|---|---|
| NFR-004-R1 | NFR-004, FR-007 | Every news publication writes an audit record capturing author (AD user id / username of HR user) and timestamp. | 100% of publish commits have a matching audit row; verified by direct SQL query on PostgreSQL. |
| NFR-004-R2 | NFR-004, FR-008, FR-010 | Every news edit — including setting or clearing the featured flag — writes an audit record capturing who edited and when (author + timestamp). | 100% of edit and feature/unfeature commits have a matching audit row (author + timestamp). |
| NFR-004-R3 | NFR-004, FR-009 | Every news unpublish writes an audit record capturing who unpublished and when; the news record itself is never deleted. | 100% of unpublish commits have a matching audit row; news row count unchanged by unpublish. |
| NFR-004-R4 | NFR-004, FR-012 | Every worker-category assignment or clear writes an audit record capturing who changed it and when (author + timestamp). | 100% of category changes (including clear) have a matching audit row. |
| NFR-004-R5 | NFR-004, FR-005 | Every clocking correction or insertion by HR writes an audit record capturing who corrected/inserted it, when, the previous value, and a free-text reason. | 100% of HR clocking corrections/insertions have who, when and non-blank reason populated; previous value holds the prior clocking value(s) and is null/empty only for a pure insertion where no prior value existed. |
| NFR-004-R6 | NFR-004 | Only clocking correction/insertion stores previous value and reason. News publish/edit/unpublish/feature and worker-category change store author + timestamp (no previous-value/reason requirement). | Audit schema/writer does not require previous value or reason for non-clocking events. |
| NFR-004-R7 | NFR-004, CON-013 | Employee AD fields are read-only; nothing about AD employee fields is audited because the portal never edits them. | Zero audit rows for AD attribute edits (no such operation exists). |
| NFR-004-R8 | NFR-004 | Audit is read ad hoc directly from PostgreSQL by HR or Infrastructure. There is no in-portal audit view screen. No external compliance regime applies and no retention period is mandated (no automated purge job is introduced by this project). | UI/navigation/routes contain no audit screen; audit tables persist without a project-defined purge job. |
| NFR-004-R9 | NFR-004, FR-004 | Audit and business change commit atomically: if the business write fails or rolls back, no audit row is committed, and vice versa. Clocking correction/insertion audit linkage lets UC-004 determine `Corrected = Y` for any employee-day touched by an HR correction or insertion. | Fault-injection test forcing business-write failure leaves zero orphan audit rows; CSV `Corrected` matches correction audit history per employee-day. |

### MECH-04 — Offline Clocking Retry, Idempotency and Data Minimization (FR-013, CON-012)

The 5-minute limit in FR-013 is the **client retry window** measured from the client press timestamp `t_press` (per project decision: 5-minute retry window measured from `t_press`). The server accepts the client-sent `t_press` and deduplicates by idempotency key; FR-013 does not declare a server-side rejection of timestamps older than 5 minutes (a delayed request already in flight when the window expires must still be idempotently recorded rather than lost or duplicated). Expiry is enforced by the browser script, which stops retrying and never auto-submits an expired queue entry again.

```plantuml
@startuml
title MECH-04 Offline Clocking Retry vs. Directory/News Offline Behavior (FR-013, AC-005, CON-002)

|Browser Page-Level Script (clocking page only, CON-002)|
start
:Employee presses Clock In or Clock Out at client press time t_press;
:Create entry {idempotencyKey K, type, t_press, expiresAt = t_press + 5 min}
in localStorage queue (one action, one queue, one entity);
:POST clocking {type, t_press, idempotencyKey: K} to REST API;

if (POST succeeds before expiresAt?) then (yes)
  |Employee Portal (.NET 10 + PostgreSQL 18)|
  :Validate OIDC session (MECH-01);
  :Insert clocking with client timestamp t_press
  (unique constraint on idempotency key K — duplicates return existing record);
  |Browser Page-Level Script (clocking page only, CON-002)|
  :Remove K from localStorage queue;
  :Show confirmation and updated status (FR-001);
  stop
else (network down / unreachable)
  :Show pending state; retry POST with SAME t_press and SAME K
  while now < expiresAt (across page reloads while browser profile persists);
  if (Network restored before expiresAt?) then (yes)
    :POST succeeds -> server records original t_press idempotently;
    :Remove K from localStorage and show confirmation (AC-005);
    stop
  else (now >= expiresAt — 5 minutes elapsed from t_press)
    :Mark entry expired in localStorage and NEVER auto-POST it again;
    :Display instruction: report the clocking to HR (FR-013, AC-005);
    |Employee|
    :Report clocking to HR outside portal (HR may insert via UC-005);
    stop
  endif
endif

|Directory or News Page (no offline queue, no cache)|
:Employee opens Directory or News while network is down;
:Show "no connection" message (FR-013, AC-005);
note right
  Nothing copied locally, cached or synced.
  No service worker, no PWA manifest, no Cache API
  storage of directory or news (Scope Statement).
end note
stop
@enduml
```

| Rule ID | Source | Requirement (Testable Statement) | Threshold / Verification |
|---|---|---|---|
| FR-013-R1 | FR-013, AC-005 | On network failure, clocking page script stores the press in browser `localStorage` with client press timestamp `t_press`, clocking type and a unique idempotency key `K`, and retries its POST for up to 5 minutes measured from `t_press`. | Press retried and recorded with original `t_press` when network returns within 5 minutes of `t_press` (AC-005). |
| FR-013-R2 | FR-013 | Server records the client-sent press timestamp `t_press` (time employee pressed button), not server receipt time. | Stored clocking timestamp equals client `t_press` (no substitution of server receipt time). |
| FR-013-R3 | FR-013 | Server rejects duplicates by idempotency key, enforced by a database uniqueness constraint (or equivalent atomic check) so concurrent duplicate POSTs cannot both insert. One action, one queue, one entity — no conflict resolution or reconciliation. | N sequential or concurrent POSTs with the same idempotency key yield exactly 1 persisted clocking row and return the recorded result. |
| FR-013-R4 | FR-013, AC-005 | At 5 minutes from `t_press` without success, the browser stops retrying, marks the entry expired so it is never auto-POSTed later (including after a page reload), and instructs the employee to report the clocking to HR (who may insert via UC-005). | Fault-injection test at 4 min 59 s (retried and recorded) and at >= 5 min (no further automatic POST; HR instruction shown; reload does not resume retrying the expired entry). |
| FR-013-R5 | FR-013, AC-005, Scope Statement | Offline retry applies to clocking only. Directory and news require the network and show a "no connection" message, with nothing copied locally, cached or synced. No PWA, no service worker, no installable app, no client cache of directory or news. | Offline directory/news requests render "no connection"; browser DevTools / automated inspection confirms zero service worker registrations, no web app manifest, and no directory or news payloads in `localStorage`, `sessionStorage`, IndexedDB or Cache Storage. |
| FR-013-R6 | FR-013, CON-002 | Only the clocking page carries the offline retry script and writes clocking entries to `localStorage`. Confirmed entries are removed from `localStorage` immediately upon server confirmation. | After confirmed clock-in/out, `localStorage` contains no confirmed clocking entry; non-clocking pages register no retry logic. |
| CON-012-R1 | CON-012, CON-006 | Portal database stores only AD user id → worker category about a person (plus clockings, news and audit records). All other employee attributes are projected from AD at read time. | Database schema contains no employee name, job title, department, office, email or extension columns; no sync job or reconciliation screen exists. |

### Worker Category Value Set (FR-011, FR-012, CON-019, NFR-005)

- FR-012 requires HR to assign one worker category or clear it; FR-011 requires filtering by worker category. FR-012 does not fix a closed enumeration in text, but the mandatory design reference (`docs/inputs/employee-portal-design.html`, CON-019) defines the Worker category filter options as `Full-time`, `Part-time`, `Contractor`, `Intern` (plus `All categories` for filtering).
- The initial worker category option set is therefore `Full-time`, `Part-time`, `Contractor`, `Intern`, taken from CON-019. Category options are held as configurable reference data (not hard-coded across UI, validation and CSV logic) so a future stakeholder-approved change does not require schema redesign. Clearing is always permitted and stores no category (displayed as `—` in directory per design reference and empty `WorkerCategory` in CSV per FR-004).
- Worker category is never read by authorization (NFR-005) and is never written to AD (CON-013).

### Licensing

No third-party commercial license requirement is declared. Stack components are .NET 10 (CON-001), Razor Pages (CON-002) and PostgreSQL 18 (CON-003); Keycloak and Active Directory are pre-existing Infrastructure-operated systems (CON-004, CON-013). Any third-party NuGet package introduced by Software Architect / Implementer must use a permissive open-source license compatible with internal corporate use and be flagged in design review; no license procurement scope is declared.

## Usability

FURPS+ Usability covers UI conformance, accessibility, language, learnability and browser compatibility. Declared sources: NFR-006, CON-019, CON-020, CON-011, AC-001 to AC-004, R002.

| NFR / Rule ID | Source | Category | Requirement Outline and Quantified Threshold | Verification Approach |
|---|---|---|---|---|
| NFR-006 | NFR-006, CON-019 | Accessibility | Portal UI meets WCAG AA contrast, provides visible focus, has interactive targets >= 40px, and is fully operable keyboard-only, as specified in `docs/inputs/employee-portal-design.html`. | Automated contrast/target checks plus keyboard-only walkthrough of UC-001, UC-006, UC-011 and HR actions; focus indicator visible on every interactive element. |
| CON-019-R1 | CON-019 | Visual Conformance | UI implements `docs/inputs/employee-portal-design.html` faithfully and authoritatively: layout (topbar 56px, 220px sidebar shell, max container 1120px, gutter 24px, responsive collapse at max-width 900px), components (cards, buttons `.btn-in`/`.btn-out`/`.btn-primary`/`.btn-ghost`, chips, banner, tables, person cards), states (Clock In green `--accent` vs Clock Out red `--danger`, present status pill, active nav/chip states), palette and design tokens (`--brand-900 #0B3D5C`, `--brand-700 #145A82`, `--brand-500 #1E7FB5`, `--brand-100 #E3F0F8`, `--accent #17A398`, `--danger #C0392B`, `--warn #E6A817`, neutrals, Segoe UI/system-ui typography scale 12/14/16/20/28px, radius 8px/6px/999px, declared shadows). | UI review and visual comparison against the committed HTML reference for every view and state. |
| CON-020-R1 | CON-020 | Language | All user-facing text of the portal is in English (including labels, buttons, validation messages, "no connection" message, offline retry instructions and CSV header names per FR-004). | UI text audit and automated tests asserting English strings; `<html lang="en">`. |
| AC-001-R1 | AC-001 | Learnability / Self-service | An employee can clock in and out without help from HR or the development team. | Usability/acceptance test: unassisted employee completes clock-in and clock-out on first attempt. |
| AC-002-R1 | AC-002 | Learnability (HR) | An HR Administrator can publish a news item without technical assistance. | Usability/acceptance test: HR user publishes title/body/date/category unaided. |
| AC-003-R1 | AC-003 | Efficiency of Lookup | Any employee finds a colleague's phone/email in under 10 seconds. | Timed task test from directory screen open to locating target colleague's extension/email: < 10 s. |
| AC-004-R1 | AC-004, R002 | Untrained Adoption | 80% of employees complete at least one clocking with no prior training. | Measured in adoption/usability validation; supported by single prominent toggle button per design reference. |
| CON-011-R1 | CON-011 | Browser Compatibility | Compatible with current Chrome and Edge (desktop corporate browsers; responsive web layout per design reference media query, no native mobile app). | Test pass on current stable Chrome and current stable Edge. |
## Reliability

FURPS+ Reliability covers availability window, fault tolerance, data integrity and recoverability boundaries. Declared sources: NFR-003, FR-013, CON-015, CON-016, CON-017, CON-018. Scope Guard proportionality applies: no unrequested clustering, multi-node failover farm or 24/7 SLA is introduced.

| NFR / Rule ID | Source | Requirement and Quantified Threshold | Verification / Boundary |
|---|---|---|---|
| NFR-003-R1 | NFR-003 | Portal is available during extended working hours Monday–Friday 07:00–19:00 (Europe/Madrid business-time convention consistent with FR-004). 24/7 availability is not required; no uptime percentage or weekend/night SLA is declared. | Availability observed during Mon–Fri 07:00–19:00 window in production by Infrastructure (CON-016); acceptance testing verifies service readiness during that window. |
| NFR-003-R2 | NFR-003, FR-013, NFR-004 | Fault tolerance within the corporate network means: (a) transient browser-to-server network loss up to 5 minutes does not lose a clocking press (FR-013); (b) duplicate submissions never corrupt clocking state (idempotency key uniqueness); (c) business writes and their audit rows commit or roll back atomically (NFR-004); (d) single-featured news invariant holds under concurrent HR requests (FR-010); (e) loss of AD/LDAP connectivity degrades directory-dependent views to a clear "no connection" / unavailable message rather than corrupting data or serving stale cached employee copies (CON-012, FR-013). It does NOT mandate multi-server clustering hardware. | Fault-injection tests against stand-ins and test PostgreSQL: network drop, duplicate concurrent POST, transaction abort, concurrent feature requests, LDAP unreachable. |
| FR-013-REL | FR-013, AC-005 | Transient corporate network outage up to 5 minutes from `t_press` does not lose a clocking press: client retries and server records original press time idempotently. | Boundary tests at < 5 min and >= 5 min from `t_press`, plus duplicate delivery after response loss. |
| CON-015-REL | CON-015 | Availability, configuration and ownership of Keycloak and AD are Infrastructure's responsibility, not risks of this project. Team's reliability obligation is that every use case works correctly against stand-ins. | All automated reliability tests run against stand-in OIDC issuer and stand-in LDAP directory (CON-014). |
| CON-018-REL | CON-018 | Backups are covered by Infrastructure's existing server-backup practice in restorable form, confirmed in writing with a verified restore test. No backup design, backup tooling or restore procedure is part of this project. | Written confirmation + verified restore test evidence from Infrastructure; zero backup scripts/jobs in project deliverables. |
| CON-017-REL | CON-017 | No data migration: portal starts empty and records clockings from go-live onwards. Historical Excel sheets remain read-only archive on shared drive. | Initial database contains zero migrated clocking rows; no Excel import feature exists. |
| CON-016-REL | CON-016 | Production monitoring, patching and operation belong to Infrastructure after handover at end of Transition. | Handover package (`docs/DEPLOYMENT_STRATEGY.md`) supports Infrastructure operation; development team holds no production runbook ownership after handover. |

## Performance

FURPS+ Performance covers end-user page load, clocking operation response time and scale assumptions. Declared sources: NFR-001, NFR-002, STK-004 (200 employees, 3 offices), AC-003. No gold-plated throughput or horizontal-scaling targets are added (Scope Guard Rule 3).

| NFR / Rule ID | Source | Metric and Quantified Threshold | Measurement Boundary and Conditions |
|---|---|---|---|
| NFR-001-R1 | NFR-001 | Full page load < 3 seconds on the corporate network. | Measured as the employee experiences it: from the browser's navigation request (`navigationStart`) to the page displayed and usable — DOM rendered, styles applied, and page-level JavaScript (including the clocking page's script and button interactivity) initialized. Measured on current Chrome and Edge (CON-011) over the corporate network. Server response time is an engineering sub-target that makes this achievable, never a substitute metric. |
| NFR-001-R2 | NFR-001, CON-002 | Page weight and script budget support NFR-001 without SPA frameworks: server-rendered Razor Pages HTML with page-level JavaScript only where needed (clocking retry on clocking page). | No client-side framework bundle or client router shipped (CON-002); browser performance trace confirms time-to-interactive of clocking button < 3 s on corporate network. |
| NFR-002-R1 | NFR-002 | Clock in/out operation responds in < 1 second. | Measured on the online clock in/out POST round trip (browser request sent to response received and confirmation rendered) under normal corporate network conditions (UC-001 main flow). Offline retry path is governed by FR-013's 5-minute window, not the 1-second online target. |
| AC-003-PERF | AC-003 | Colleague phone/email found in under 10 seconds end-to-end (human task time including search interaction). | Complements NFR-001 page load target; LDAP query and in-memory worker-category join must leave ample budget within the 10-second human task time. |
| SCALE-01 | STK-004, CON-012, CON-007 | Design load basis: 200 employees across 3 offices; directory reads on demand from AD over LDAP with no local employee table and no sync job. | Single internal Windows Server deployment (CON-007); no horizontal scaling, clustering or distributed cache requirement is declared. Software Architect / Requirements Specifier may set server-side response-time sub-targets in Elaboration strictly as engineering means to meet NFR-001 and NFR-002. |

## Supportability

FURPS+ Supportability covers maintainability, configurability, testability against stand-ins, operability handover and change control. Declared sources: CON-008, CON-009, CON-014, CON-016, CON-019, CON-020, NFR-004, Development Case.

| Rule ID | Source | Requirement and Quantified Threshold | Verification |
|---|---|---|---|
| CON-014-SUP | CON-014 | All OIDC settings (issuer, client id, client secret, redirect URI) and LDAP settings (host, port, bind account, bind password, base DN, attribute-name mappings, HR AD group identifier) are externalized in configuration with placeholder values, never hard-coded in source. Infrastructure inserts real values at deployment. | Configuration inspection and source scan: zero real endpoints/secrets in code; stand-in values supplied via configuration/environment settings. |
| CON-014-STANDIN | CON-014, CON-015, R001, NFR-005 | Team builds and tests exclusively against a team-controlled test OIDC issuer stand-in and test LDAP directory stand-in. Stand-in directory carries the directory attributes across 3 offices, including entries with empty job title and empty extension (R001), plus HR-group and non-HR-group users (NFR-005). | Automated test suite runs green on hosted CI with stand-ins only and zero network calls to real Keycloak or real AD. |
| CON-014-HUMAN | CON-014 | Validation against real Keycloak and real AD is performed by people — Infrastructure (STK-003) with HR (STK-001) — outside team execution; its feedback reaches the team before Elaboration closes. Changes from that feedback enter via Change Request. | Human validation feedback recorded before Elaboration close; any required change tracked as a CR. |
| CON-008-SUP | CON-008 | CI runs on the hosted SCM provider for build and automated tests only. CI never holds production data or credentials and never deploys. | CI workflow inspection (`.github/workflows/`): build/test steps only, no production secrets, no deploy step. |
| CON-016-SUP | CON-016 | Development team hands over to Infrastructure at end of Transition; Infrastructure performs deployment, monitoring and patching thereafter. | Deployment/handover documentation (`docs/DEPLOYMENT_STRATEGY.md` per Development Case) sufficient for Infrastructure to deploy and operate without developer intervention. |
| NFR-004-SUP | NFR-004 | Audit records are queryable directly in PostgreSQL by HR or Infrastructure ad hoc using standard SQL, with clear table/column naming for action type, author, timestamp, and (clocking correction/insertion only) previous value and reason. | Direct-SQL verification queries executed by Tester/Test Analyst against test database (Development Case Thin Plug-in 3). |
| CON-009-SUP | CON-009 | No token budget or cap is set by the team. Measured token spend per iteration is recorded and used to forecast the next; declared scope is never cut or deferred to fit an estimate. | Iteration Assessment records measured tokens and elapsed time split into agent time and human queue time (never summed). |
| MAINT-01 | CON-001, CON-002, CON-019, CON-020 | Codebase follows .NET 10 / Razor Pages conventions with page-level JS isolated to pages that need it (clocking retry); UI tokens/components trace to `docs/inputs/employee-portal-design.html` so visual changes have one reference source; user-facing strings are English and centralized enough to keep non-English text out of views. | Code review against `docs/CONTRIBUTING.md` and `.editorconfig` (owned by Software Architect). |
| VOL-01 | Vision Features (Volatility), FR-004, FR-011, FR-012, FR-013 | Medium-volatility rules are encapsulated behind dedicated components rather than spread across UI and persistence: CSV formatting/timezone/correction-flag rules (FR-004), LDAP attribute mapping and empty-attribute presentation (FR-011, R001), worker-category option set (FR-012), and offline retry timing/storage (FR-013). | Software Architecture Document and Design Model show dedicated components/services for these four volatility loci. |

## Design Constraints
All declared technical, architectural, business-rule and operational constraints CON-001 to CON-020 bind design and implementation. None is optional.

| Constraint ID | Type | Binding Design Constraint |
|---|---|---|
| CON-001 | Technical | Backend: .NET 10 (`net10.0`), REST API. |
| CON-002 | Technical | Frontend: Razor Pages (intranet, no SPA). No client-side framework and no client-side router. Page-level JavaScript on an already-rendered page is permitted and required on the clocking page for offline retry (FR-013). |
| CON-003 | Technical | Database: PostgreSQL 18 — major pinned at 18, patch level floats. Installed by Infrastructure on the same internal Windows Server estate. |
| CON-004 | Technical | Keycloak already running and maintained separately. Portal is only an OIDC client (redirect, token validation, roles from claims). No Keycloak deployment, provisioning scripts, realm design or hosting. |
| CON-005 | Architectural | Keycloak runs inside the corporate network. OIDC redirect is intra-network; login works with no internet link. Deployment/architecture views must never place Keycloak in a cloud node or as something this project installs. |
| CON-006 | Technical | Employee directory read directly from Active Directory over LDAP. Keycloak is authentication/authorization only, never queried as a directory. AD is system of record for job title, department, office, email and extension. |
| CON-007 | Technical | Hosting: internal Windows Server (no cloud). |
| CON-008 | Technical | CI on hosted SCM provider for build and test only; no production data or credentials in CI; CI never deploys (Infrastructure deploys). |
| CON-009 | Operational | No AI token budget/cap set by team; measured spend recorded and used to forecast next iteration; scope never cut to fit an estimate. |
| CON-010 | Technical | No access from outside the corporate network. |
| CON-011 | Technical | Compatible with current Chrome and Edge. |
| CON-012 | Architectural | Employee data read from AD on demand, never copied into portal DB. No sync job, nothing to reconcile. Portal stores only AD user id → worker category about a person; everything else projected from AD at read time. |
| CON-013 | Technical | Active Directory operated by Infrastructure. Project neither administers AD nor writes to it. |
| CON-014 | Operational | Stand-in-only development/test integration; placeholder OIDC/LDAP settings in configuration, never in code; stand-in includes empty job title/extension entries; human validation against real Keycloak/AD by Infrastructure with HR before Elaboration closes. |
| CON-015 | BusinessRule | Keycloak and AD availability/configuration/ownership are Infrastructure's, not project risks; team's job is correct use-case behavior against stand-ins. |
| CON-016 | Operational | Infrastructure operates production (deployment, monitoring, patching) after handover at end of Transition; development team does not run it afterwards. |
| CON-017 | BusinessRule | No data migration; portal starts empty; historical Excel sheets stay read-only on shared drive and are not imported; BG-002 applies to new clockings only. |
| CON-018 | Operational | Backups via Infrastructure's existing server-backup practice (restorable, confirmed in writing with verified restore test); no backup design/tooling/restore procedure in project. |
| CON-019 | Technical | `docs/inputs/employee-portal-design.html` is mandatory and authoritative for layout, components, states, palette and design tokens. Committed in repository; not pending. NFR-006 accessibility thresholds (AA contrast, visible focus, interactive targets >= 40px, full keyboard-only operability) apply alongside CON-019: interactive chips are rendered as keyboard-focusable controls with >= 40px hit area, and any mockup color pairing below AA contrast is adjusted within the declared palette to reach AA. |
| CON-020 | BusinessRule | UI language English for all user-facing text, per `docs/inputs/employee-portal-design.html`. |

### Scope Exclusions Binding on Design (Scope Statement and Declared NFRs)

Design must not introduce: native mobile app, push notifications, payroll integration, biometric clocking, PWA/service worker/installable app/client cache of directory or news, vacation/sick-leave management, AD write-back or employee field editing, local employee copy/sync/reconciliation/conflict resolution, news archive screen, hard delete of news, permission model beyond two levels (role matrix, permission screen, category-based permission rule), automatic news featuring ("most recent", "most read", banner expiry), in-portal audit view screen (NFR-004), data migration from Excel (CON-017), or project-owned backup tooling/procedures (CON-018).

## Interfaces

Interfaces cover external system interfaces (Keycloak OIDC, Active Directory LDAP), user/browser interface, persistence interface and CI boundary. No payroll, email/SMTP notification, push or external cloud interface is declared. Interface IDs (`INT-NNN`) are assigned later by Designer in the Design Model; this section defines the interface contracts without minting them.

```plantuml
@startuml
title Runtime Network and Trust Boundaries (CON-004 to CON-016)

skinparam packageStyle rectangle

package "Corporate Network (intra-network only, CON-005, CON-010)" as CorpNet {
  node "Corporate Browser\n(current Chrome / Edge, CON-011)\nEmployee workstation" as Browser

  node "Internal Windows Server Estate\n(operated by Infrastructure, CON-007, CON-016)" as WinSrv {
    component ".NET 10 Portal\nRazor Pages + REST API\n(CON-001, CON-002)" as App
    database "PostgreSQL 18\n(CON-003)\nclockings, news, audit,\nAD id -> category only" as DB
  }

  node "Keycloak (pre-existing, CON-004, CON-005)\nOIDC provider — NOT installed by project" as KC
  node "Active Directory (pre-existing, CON-006, CON-013)\nLDAP + AD groups — read-only" as AD
}

package "Outside Corporate Network (development toolchain only)" as DevNet {
  node "Hosted SCM Provider CI\nbuild + automated tests only (CON-008)\nno prod data, no prod secrets, never deploys" as CI
  node "Team Stand-ins (CON-014)\ntest OIDC issuer + test LDAP directory\n(incl. empty job title / extension, R001)" as Standins
}

Browser --> App : HTTPS intra-network\n(no external access, CON-010)
Browser --> KC : OIDC redirect (intra-network,\nworks with no internet link, CON-005)
App --> KC : token validation / claims (CON-004)
App --> AD : LDAP read on demand (CON-006)\nnever write (CON-013)
App --> DB : SQL (CON-003, CON-012)

CI ..> Standins : automated tests only\n(never real KC / real AD, CON-014)

note right of CI
  CI has NO path to production:
  never holds production data or credentials
  and never deploys (CON-008).
  Infrastructure deploys and operates (CON-016).
end note

note bottom of CorpNet
  No internet link required for login (CON-005).
  No cloud node for Keycloak or portal (CON-005, CON-007).
  No PWA / service worker / client cache of directory or news (Scope Statement, FR-013).
end note
@enduml
```

| Interface | Protocol / Mechanism | Declared Contract and Data Exchanged | Constraints and Stand-in Contract |
|---|---|---|---|
| Portal ↔ Keycloak (OIDC) | OpenID Connect over HTTP(S) inside corporate network (CON-004, CON-005) | Authorization redirect for login; token validation; identity claims (AD user id / username, name) and group/role claims for HR AD group membership (NFR-005). | Keycloak pre-existing inside corporate network (CON-005); client already registered and credentials with dev team (STK-003). Config keys: issuer, client id, client secret, redirect URI — placeholders in config (CON-014). Stand-in: team-controlled test OIDC issuer emitting HR-group and non-HR-group claims. Never query Keycloak for directory attributes (CON-006). |
| Portal ↔ Active Directory (LDAP) | LDAP / LDAPS read-only queries (CON-006) | Read on demand: name, job title, department, office, email, extension phone number (FR-011) and employee identity (`EmployeeId` / `FullName`) for clocking views and CSV (FR-003, FR-004, UC-005). Filter by name, department, office (FR-011). | Read-only — never write to AD (CON-013). No local copy or sync (CON-012). Config keys: LDAP host, port, bind account, bind password, base DN, attribute mappings — placeholders in config (CON-014). Stand-in: test LDAP directory with 3 offices, empty job title and empty extension entries (R001), HR and non-HR users. Exact LDAP attribute names mapped in configuration/design and verified in human validation (CON-014). |
| Employee/HR Browser ↔ Portal | HTTPS intra-network; Razor Pages HTML + REST API endpoints (.NET 10) + page-level JS on clocking page (CON-001, CON-002, CON-010) | Views per `docs/inputs/employee-portal-design.html` (CON-019): Home (clocking widget + featured banner), Clock In/Out + own history, News + category chips, Directory + search/filters, HR actions (publish/edit/unpublish/feature news, clocking report + CSV export + correction, worker category assignment from directory). Clocking POST carries clocking type, client press timestamp `t_press` and idempotency key `K` (FR-013). CSV download carries exact FR-004 columns in order. | English text only (CON-020); AA contrast, visible focus, >= 40px targets, keyboard-only (NFR-006); current Chrome and Edge (CON-011); no SPA framework/router, no service worker, no PWA manifest, no client cache of directory/news (CON-002, FR-013). |
| Portal ↔ PostgreSQL 18 | SQL via .NET 10 data access (CON-001, CON-003) | Persists clockings (exact recorded timestamps, employee AD user id, unique idempotency key), news items (title, body, date, category, publication state, featured flag), audit records (NFR-004 fields), and AD user id → worker category mapping only (CON-012). | PostgreSQL major 18 pinned, patch floats (CON-003); hosted on internal Windows Server estate by Infrastructure (CON-003, CON-007). Audit read directly via SQL by HR/Infrastructure (NFR-004). |
| Repository ↔ Hosted SCM CI | Hosted SCM provider CI pipeline (CON-008) | Build .NET 10 solution and run automated tests against stand-ins on push/PR. | CI holds no production data or credentials and never deploys (CON-008). Source lives under `src/`, test code under `tests/` (per `docs/CONTRIBUTING.md`). |

## Applicable Standards

Only standards and conventions grounded in declared requirements, constraints and project inputs apply. No external regulatory or compliance regime is declared (NFR-004 explicitly states none applies).

| Standard / Reference | Source | Applicability |
|---|---|---|
| OpenID Connect (OIDC) / OAuth 2.0 token validation | CON-004, FR-001 | Authentication protocol between portal (OIDC client) and pre-existing internal Keycloak. |
| LDAP (Lightweight Directory Access Protocol) | CON-006, FR-011 | Read-only directory queries against Active Directory; AD schema and attribute population owned by Infrastructure (CON-013). |
| ISO 8601 date format (`yyyy-MM-dd`) and 24-hour `HH:mm` time format; IANA timezone `Europe/Madrid` | FR-004 | CSV `Date`, `ClockIn`, `ClockOut` formatting; `Europe/Madrid` for month bounds and local timestamps. |
| WCAG 2.1 Level AA (contrast 4.5:1 / 3:1, non-text contrast 3:1, keyboard operability, focus visible, target size >= 40px per NFR-006) | NFR-006, CON-019 | AA contrast, visible focus, interactive targets >= 40px, full keyboard-only operability per NFR-006 and `docs/inputs/employee-portal-design.html`. |
| HTML5 / CSS custom properties design tokens in `docs/inputs/employee-portal-design.html` | CON-019, CON-020 | Authoritative visual layer reference (layout, components, states, palette, tokens, typography, shadows, radii) and English UI language (`lang="en"`). |
| .NET 10 (`net10.0`) / Razor Pages conventions and `.editorconfig` | CON-001, CON-002, Development Case | Backend and frontend implementation standards; C# formatting/analyzer rules owned by Software Architect in `.editorconfig`. |
| Repository contribution and change-control contract (`docs/CONTRIBUTING.md`) | CON-008, Development Case | Branching/CR labels, test code ownership (Implementer pushes test code under `tests/`), review checks, stand-in and audit verification conventions. |
| RUP / IARI Development Case tailoring | Development Case | Business Modeling inactive; all 6 optional artifacts not triggered; cross-cutting mechanisms in Supplementary Specification rather than UCs; measurement in tokens and two separate clocks (agent time vs. human queue time). |
