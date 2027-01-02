## Document Control

Phase: Inception
Status: Draft
Milestone Target: Lifecycle Objectives (LCO) — end-of-Inception milestone (not yet achieved)

## Use-Case Diagram

Scope: 12 system use cases covering all 13 declared functional requirements (FR-001 to FR-013). Business Modeling is inactive on this project (Development Case: `business-process-led = false`), so there are no Business Use Cases and no BUC → UC derivations.

Inception depth policy: all 12 use cases are identified with primary actor, trigger, preconditions, postconditions, main flow, alternatives, MoSCoW and volatility. Two architecturally significant use cases — UC-001 (clocking with offline retry, client press timestamp and idempotency) and UC-004 (monthly CSV export with exact format/timezone/correction-flag contract) — are detailed further with sequence/activity diagrams and concrete scenario walkthroughs (2/12 = 16.7%, within the 10–20% Inception band). Supporting flow diagrams are also provided for UC-005, UC-010 and UC-011/UC-012 where cross-entity invariants or external LDAP boundaries benefit from visual specification. Requirements Specifier details the remaining per-UC flows in Elaboration.

Cross-cutting technical mechanisms are never use cases (Scope Guard Rule 7, Development Case). They are specified in the Supplementary Specification (MECH-01 to MECH-04) and included via `<<include>>` from dependent use cases:
- **MECH-01 OIDC Authentication** (CON-004, CON-005, FR-001): `<<include>>` from every UC (all portal access requires an authenticated OIDC session).
- **MECH-02 Two-Level AD-Group Authorization** (NFR-005): `<<include>>` from every UC (HR-only UCs require HR AD group membership; employee UCs allow any authenticated employee).
- **MECH-03 Audit Trail** (NFR-004): `<<include>>` from UC-005, UC-007, UC-008, UC-009, UC-010, UC-012. Audit rows are written to PostgreSQL and read ad hoc via SQL — never an in-portal screen. UC-004 reads correction audit data to compute `Corrected` (`Y`/`N`) but writes no audit row itself.
- **MECH-04 Offline Clocking Retry and Idempotency** (FR-013): `<<include>>` from UC-001 (realized as alternative flow A2). Never applied to directory or news.

```plantuml
@startuml
title Employee Portal - System Boundary and Use Cases (Inception)

left to right direction
skinparam packageStyle rectangle
skinparam usecase {
  BackgroundColor #FFFFFF
  BorderColor #145A82
  ArrowColor #1B2733
}
skinparam actor {
  BorderColor #0B3D5C
}

actor "Employee\n(STK-004)" as Employee
actor "HR Administrator\n(HR AD group, NFR-005;\nsponsor STK-001)" as HR
actor "Keycloak\n(external OIDC, CON-004)" as Keycloak
actor "Active Directory\n(external LDAP, CON-006)" as AD

Employee <|-- HR

rectangle "Employee Portal (System Boundary)" as Portal {
  package "Clocking" {
    usecase "UC-001 Clock In or Out\n(FR-001, FR-013)" as UC001
    usecase "UC-002 View Own\nClocking History (FR-002)" as UC002
    usecase "UC-003 View All Employee\nClockings (FR-003)" as UC003
    usecase "UC-004 Export Monthly\nClocking CSV (FR-004)" as UC004
    usecase "UC-005 Correct or Insert\nClocking (FR-005)" as UC005
  }
  package "News" {
    usecase "UC-006 Read and Filter\nNews (FR-006)" as UC006
    usecase "UC-007 Publish News\n(FR-007)" as UC007
    usecase "UC-008 Edit News\n(FR-008)" as UC008
    usecase "UC-009 Unpublish News\n(FR-009)" as UC009
    usecase "UC-010 Feature or\nUnfeature News (FR-010)" as UC010
  }
  package "Directory" {
    usecase "UC-011 Search Employee\nDirectory (FR-011)" as UC011
    usecase "UC-012 Assign Worker\nCategory (FR-012)" as UC012
  }
}

Employee --> UC001
Employee --> UC002
Employee --> UC006
Employee --> UC011

HR --> UC003
HR --> UC004
HR --> UC005
HR --> UC007
HR --> UC008
HR --> UC009
HR --> UC010
HR --> UC012

UC001 -- Keycloak : OIDC login\n(FR-001, CON-004)
UC011 -- AD : LDAP read-only\n(CON-006)
UC003 -- AD : identity projection\n(CON-012)
UC004 -- AD : EmployeeId / FullName\nprojection (CON-012)
UC005 -- AD : target employee\nidentity (CON-012)

note bottom of Portal
  HR Administrator inherits UC-001, UC-002, UC-006 and UC-011
  from Employee via generalization (NFR-005).
  Cross-cutting mechanisms (MECH-01 to MECH-04) are NOT use cases:
  they are specified in Supplementary Specification and included
  via <<include>> (see next diagram).
  Outside boundary, inside corporate network: Keycloak (CON-005),
  Active Directory (CON-013), Windows Server (CON-007), PostgreSQL 18 (CON-003).
end note
@enduml
```

```plantuml
@startuml
title Cross-Cutting Mechanisms Included by Use Cases (Supplementary Specification)

left to right direction
skinparam packageStyle rectangle
skinparam usecase {
  BackgroundColor #FFFFFF
  BorderColor #145A82
}

rectangle "Employee Portal Use Cases" {
  usecase "UC-001..UC-012\n(all 12 use cases)" as AllUC
  usecase "UC-005, UC-007, UC-008,\nUC-009, UC-010, UC-012" as AuditedUC
  usecase "UC-001\nClock In or Out" as UC001
}

package "Cross-Cutting Mechanisms (Supplementary Specification)" as Mech {
  usecase "MECH-01 OIDC Authentication\n(CON-004, CON-005)" as M_OIDC
  usecase "MECH-02 Two-Level AD-Group\nAuthorization (NFR-005)" as M_AuthZ
  usecase "MECH-03 Audit Trail\n(NFR-004)" as M_Audit
  usecase "MECH-04 Offline Retry &\nIdempotency (FR-013)" as M_Retry
}

AllUC ..> M_OIDC : <<include>>
AllUC ..> M_AuthZ : <<include>>
AuditedUC ..> M_Audit : <<include>>
UC001 ..> M_Retry : <<include>>\n(alternative flow A2)

note bottom of Mech
  Mechanisms are specified in Supplementary Specification
  and realized as architectural components — never UCs.
  UC-004 reads correction audit data to compute Corrected (Y/N)
  but writes no audit row itself (NFR-004).
end note
@enduml
```

News publication and featured-flag invariants shared by UC-006 to UC-010:

```plantuml
@startuml
title News Publication and Featured-Flag State Machine (FR-006 to FR-010, NFR-004)

state "Published (visible to employees)" as Published {
  [*] --> Normal
  Normal --> Featured : set featured flag\n(FR-007, FR-008, FR-010)
  Featured --> Normal : clear featured flag or\nanother item featured (FR-010)
}

state "Unpublished (hidden from employees,\nrecord retained — never deleted)" as Unpublished

[*] --> Published : HR publishes (FR-007)\n[audit: author + timestamp]
Published --> Unpublished : HR unpublishes (FR-009)\n[audit: author + timestamp;\nif featured, banner disappears]
Published --> Published : HR edits fields (FR-008)\n[audit: author + timestamp]

note right of Published
  Invariants:
  - At most ONE news item has featured = true
    at any moment (FR-010).
  - Featuring one un-features the previous one atomically (FR-010).
  - Zero featured items is valid: banner omitted (FR-006).
  - Unpublished items are never shown to employees (FR-009);
    no hard delete exists (FR-009).
  - No automatic featuring ("most recent", "most read")
    and no banner expiry (Scope Statement).
  - Publish, edit, unpublish and feature changes write
    audit with author + timestamp (NFR-004).
end note
@enduml
```

## Actors

| Actor ID / Name | Type | Description and Source | Goals in This System | Associated Use Cases |
|---|---|---|---|---|
| Employee (STK-004) | Human (primary) | Any Cuba Corp employee (200 people across 3 offices) authenticated via Keycloak OIDC against AD credentials, not acting with HR AD group privileges. Source: STK-004, FR-001, NFR-005. | Clock in/out unaided (AC-001), survive up to 5 min network outage without losing a press (AC-005), view own current-month clockings, read/filter news, find a colleague's phone/email in < 10 s (AC-003). | UC-001, UC-002, UC-006, UC-011 |
| HR Administrator | Human (primary, specialized) | Member of the HR AD group (NFR-005); sponsored by HR Director Laura Gómez (STK-001). Inherits Employee generalization (an HR member also has their own clockings, reads news and searches the directory). Source: NFR-005, STK-001, FR-003 to FR-005, FR-007 to FR-010, FR-012. | View all clockings, export exact monthly CSV, correct/insert clockings with audit, publish/edit/unpublish/feature news unaided (AC-002), assign/clear worker category from directory. | UC-001, UC-002, UC-003, UC-004, UC-005, UC-006, UC-007, UC-008, UC-009, UC-010, UC-011, UC-012 |
| Keycloak | External system (identity provider) | Already running inside the corporate network, federated to AD, maintained by Infrastructure (CON-004, CON-005, STK-003). OIDC client already registered. | Issue/validate OIDC tokens and supply group/role claims for two-level authorization. Consumed only — never deployed, provisioned or administered by this project. | Supports UC-001 (login per FR-001) and `<<include>>` MECH-01 / MECH-02 for all UCs |
| Active Directory | External system (directory and group store) | Operated by Infrastructure (CON-013); system of record for employee attributes and HR AD group membership (CON-006, NFR-005). | Answer read-only LDAP queries for directory search and employee identity projection; supply group membership via claims. Never written to, never copied into portal DB (CON-012, CON-013). | UC-011 (LDAP search), UC-003, UC-004, UC-005 (identity projection at read time), supports NFR-005 group claims |

Actor completeness check:
- Humans: Employee (STK-004), HR Administrator (HR AD group; STK-001 sponsor). STK-002 (Software Engineer) clarifies engineering doubts and does not use the system as a business actor; STK-003 (Infrastructure) operates hosting/AD/Keycloak and reads audit ad hoc via SQL outside the portal (NFR-004, CON-016) — neither is a portal use-case initiator.
- External systems: Keycloak (OIDC), Active Directory (LDAP). PostgreSQL 18 is internal persistence infrastructure, not an external actor.
- Time-based triggers: none (no sync job per CON-012, no banner expiry per Scope Statement, no scheduled report — CSV is HR-initiated per FR-004).
- Hardware devices: none (biometric clocking excluded; corporate browser only).
- Administrative actors: HR Administrator covers in-portal administration; Infrastructure's operational/audit SQL access is outside the portal boundary (NFR-004, CON-016).

UI label mapping to `docs/inputs/employee-portal-design.html` (CON-019): the design reference's internal labels `UC01` (Clock In/Out widget and clocking history), `UC02` (Read News / featured banner) and `UC03` (Employee Directory) are mockup section labels, not this model's identifiers. They map respectively to UC-001/UC-002, UC-006 and UC-011; HR actions listed in the design reference's implementation notes map to UC-004, UC-005, UC-007, UC-008, UC-009, UC-010 and UC-012. The design reference's sidebar entries (`Home`, `Clock In/Out`, `News`, `Directory`, and HR-only `Publish news`, `Clocking report`, `Worker categories`) are navigation entry points to these same use cases, not additional use cases.

## Use-Case Survey

| UC ID | Name | Source | Primary Actor | Supporting Actors | MoSCoW | Volatility | Inception Detail Level |
|---|---|---|---|---|---|---|---|
| UC-001 | Clock In or Out | FR-001 (with FR-013 offline retry flow) | Employee | Keycloak | Must | Medium | Detailed (architecturally significant) |
| UC-002 | View Own Clocking History | FR-002 | Employee | — | Must | Low | Outline |
| UC-003 | View All Employee Clockings | FR-003 | HR Administrator | Active Directory | Must | Low | Outline |
| UC-004 | Export Monthly Clocking CSV | FR-004 | HR Administrator | Active Directory | Must | Medium | Detailed (architecturally significant) |
| UC-005 | Correct or Insert Clocking | FR-005 | HR Administrator | Active Directory | Must | Medium | Outline + flow diagram |
| UC-006 | Read and Filter News | FR-006 | Employee | — | Must | Low | Outline |
| UC-007 | Publish News | FR-007 | HR Administrator | — | Must | Low | Outline |
| UC-008 | Edit News | FR-008 | HR Administrator | — | Must | Low | Outline |
| UC-009 | Unpublish News | FR-009 | HR Administrator | — | Must | Low | Outline |
| UC-010 | Feature or Unfeature News | FR-010 | HR Administrator | — | Must | Low | Outline + flow diagram |
| UC-011 | Search Employee Directory | FR-011 | Employee | Active Directory | Must | Medium | Outline + flow diagram (R001/LDAP boundary) |
| UC-012 | Assign Worker Category | FR-012 | HR Administrator | — | Must | Medium | Outline (HR branch in UC-011 flow diagram) |

Scope Guard notes:
- Every UC above cites a declared `FR-NNN` verbatim from the Work Order. No UC is inferred, so no `[DERIVED]` or `[SCOPE_QUESTION]` marker applies.
- FR-013 (Retry Offline Clocking) is realized as the offline alternative flow of UC-001 plus mechanism MECH-04 in the Supplementary Specification, per Development Case ("offline retry [is] never [a] standalone UC") and Scope Guard Rule 7. It is traced to UC-001 in Traceability.
- Multi-actor processes are single UCs: UC-006 and UC-011 serve both Employee and HR Administrator (via generalization) with one flow; UC-012 is initiated from the directory screen by HR only (FR-012, NFR-005).

## Use-Case Specifications

### UC-001 | Source: FR-001

Additional declared source realized in this UC: **FR-013** (offline clocking retry as alternative flow A2; cross-cutting retry/idempotency rules also in Supplementary Specification MECH-04).

- **Primary Actor:** Employee (STK-004; also HR Administrator acting on their own clocking via generalization).
- **Supporting Actors:** Keycloak (OIDC login, CON-004).
- **Trigger:** Employee opens the portal / clocking page and presses the Clock In or Clock Out button (FR-001).
- **Preconditions:** Employee has corporate AD credentials; Keycloak is reachable inside the corporate network for initial login (CON-005); employee is authenticated via OIDC (`<<include>>` MECH-01 OIDC Authentication, `<<include>>` MECH-02 Two-Level AD-Group Authorization).
- **Postconditions (success):** Exactly one clocking record exists for the press with the employee's AD user id and the client press timestamp; duplicate submissions with the same idempotency key create no additional record; employee sees a confirmation and updated status (Clock In ↔ Clock Out).
- **Postconditions (offline beyond 5 min):** No server record is created by the expired retry; browser stops retrying and instructs employee to report the clocking to HR (FR-013, AC-005).
- **MoSCoW:** Must | **Volatility:** Medium (offline retry window/storage and client-timestamp handling are more likely to be tuned than the basic toggle).
- **Included mechanisms (`<<include>>`):** MECH-01 OIDC Authentication (CON-004, CON-005), MECH-02 Two-Level AD-Group Authorization (NFR-005), MECH-04 Offline Clocking Retry and Idempotency (FR-013, alternative flow A2). Audit note: NFR-004 mandates audit records for HR corrections/insertions (UC-005), not ordinary employee clock presses; the clocking record itself stores the employee identity (username/AD user id) and exact recorded time per FR-001 and the design reference.

**Main Flow (online):**
1. Employee opens the portal in current Chrome or Edge (CON-011) and authenticates via Keycloak OIDC redirect inside the corporate network (FR-001, CON-004, CON-005).
2. System reads the employee's current clocking status and renders the main/clocking view per `docs/inputs/employee-portal-design.html` (CON-019): green **Clock In** button (`.btn-in`) when not clocked in, red **Clock Out** button (`.btn-out`) when clocked in, plus current status pill.
3. Employee presses the button at client press time `t_press`.
4. Browser page-level script (CON-002) captures `t_press` and generates an idempotency key `K`, places the press in the `localStorage` retry queue, and POSTs to the REST API (CON-001, FR-013).
5. System validates the session, records the clocking using `t_press` (not server receipt time), deduplicates by `K`, and responds in under 1 second (NFR-002).
6. Browser script removes the confirmed press `K` from `localStorage` and displays the confirmation and updated status (FR-001).

**Alternative Flows:**
- **A1 — Already clocked in / toggled state:** At step 2 the employee is currently clocked in, so the button shown is Clock Out; pressing it records a clock-out and returns status to not-clocked-in. Steps 3–6 are unchanged.
- **A2 — Corporate network down at press (FR-013, AC-005):** At step 5 the POST cannot reach the server. The browser keeps the press in `localStorage` and retries the POST with the same idempotency key `K` and original client press timestamp `t_press` for up to 5 minutes measured from `t_press`. If connectivity returns within 5 minutes of `t_press`, the server records the clocking with `t_press` (not receipt time), ignores any duplicate delivery of `K`, and the UI shows confirmation. If 5 minutes elapse from `t_press` without success, the browser stops retrying and tells the employee to report the clocking to HR (who may insert it via UC-005).
- **A3 — Duplicate submission / double click / retry after response loss:** Server receives the same idempotency key `K` more than once; it persists at most one clocking and returns the already-recorded result so the browser clears the queue and shows confirmation.
- **A4 — Unauthenticated or expired session:** OIDC session invalid at step 1 or 5 → redirect to Keycloak login (intra-network, CON-005); no clocking is recorded without an authenticated identity.

**Concrete Scenarios (discovery walkthroughs):**
1. *Normal morning clock-in:* Miguel (Engineering, Havana office) opens the portal at 08:02 on Chrome, sees green Clock In, presses it; server stores `t_press` and returns in 0.3 s; button switches to red Clock Out and status shows present since 08:02 (AC-001).
2. *Network outage of 3 minutes:* Ana (IT, Santiago office) presses Clock Out at 17:03:00 while the corporate network drops. The press stays in `localStorage` with `t_press = 17:03:00` and key `K`. Network returns at 17:06:00 (3 minutes after `t_press`); retry POST succeeds; server stores 17:03:00 (not 17:06:00). A duplicate retry of `K` arrives 200 ms later and is ignored (AC-005).
3. *Outage exceeds 5 minutes:* An employee presses Clock In at 07:55:00 during an outage lasting past 08:00:00. At 08:00:00 (5 minutes from `t_press`) the browser stops retrying and displays the instruction to report the clocking to HR. The employee reports it to HR outside the portal, and HR inserts it via UC-005 with free-text reason and audit (FR-005, FR-013).

```plantuml
@startuml
title UC-001 Clock In or Out - Main and Offline Retry Flow (FR-001, FR-013)

|Employee|
start
:Open portal in Chrome or Edge on corporate network;
:Authenticate via Keycloak OIDC (CON-004, CON-005);

|Employee Portal|
:Read current clocking status for AD user id;
:Render Clock In (if not clocked in) or Clock Out (if clocked in)
per docs/inputs/employee-portal-design.html (CON-019);

|Employee|
:Press Clock In or Clock Out at t_press;

|Browser Script (clocking page)|
:Capture client press timestamp t_press and generate idempotency key K;
:Store press in localStorage queue (FR-013);
:POST clocking with t_press and K;

if (Server reachable and responds < 1 s (NFR-002)?) then (yes)
  |Employee Portal|
  :Validate OIDC session (NFR-005);
  :Persist clocking with client press timestamp t_press
  (idempotent on K);
  |Browser Script (clocking page)|
  :Remove confirmed press K from localStorage queue;
  |Employee Portal|
  :Show confirmation and updated status;
  |Employee|
  :See confirmation (AC-001);
  stop
else (network down or unreachable)
  |Browser Script (clocking page)|
  :Keep press in localStorage and retry POST with same t_press and K
  while now - t_press <= 5 minutes (FR-013);
  if (Network restored within 5 minutes of t_press?) then (yes)
    |Employee Portal|
    :Record clocking with original client press timestamp t_press
    (idempotent on K) (AC-005);
    |Browser Script (clocking page)|
    :Clear confirmed press K from localStorage;
    |Employee Portal|
    :Show confirmation with recorded press time;
    stop
  else (beyond 5 minutes from t_press)
    |Browser Script (clocking page)|
    :Stop retrying and inform employee
    to report clocking to HR (FR-013, AC-005);
    |Employee|
    :Report clocking to HR outside portal;
    stop
  endif
endif
@enduml
```

```plantuml
@startuml
title UC-001 Offline Clocking Retry and Idempotency Sequence (FR-001, FR-013, AC-005)

actor "Employee" as Emp
participant "Clocking Page\n(Razor + page JS)" as Page
participant "localStorage\nQueue" as LS
participant "Portal REST API\n(.NET 10)" as API
database "PostgreSQL 18" as DB

Emp -> Page : Press Clock In / Clock Out at t_press
Page -> LS : Save {idempotencyKey K, type, t_press}
Page -> API : POST /clockings {type, t_press, idempotencyKey: K}

alt Network available (normal path, < 1 s NFR-002)
  API -> DB : INSERT clocking (client timestamp t_press)\nON CONFLICT idempotencyKey DO NOTHING
  API --> Page : 200 OK (recorded clocking, confirmation)
  Page -> LS : Remove K
  Page --> Emp : Show confirmation and updated status
else Corporate network down
  API --> Page : (no response / network error)
  Page --> Emp : Show pending state (retrying up to 5 min from t_press)
  loop Retry while now - t_press <= 5 minutes
    Page -> API : POST /clockings {type, t_press, idempotencyKey: K}
    alt Still offline
      API --> Page : (network error)
    else Network restored within 5 min of t_press
      API -> DB : INSERT with original t_press\n(idempotent on K)
      API --> Page : 200 OK (recorded at t_press)
      Page -> LS : Remove K
      Page --> Emp : Show confirmation with press time t_press
    end
  end
  opt Still offline after 5 minutes from t_press
    Page -> LS : Stop retrying (never auto-POST after 5 min from t_press)
    Page --> Emp : Inform employee to report clocking to HR (AC-005)
  end
end

note over API, DB
  Server accepts client press timestamp t_press (not receipt time).
  Duplicate idempotencyKey never creates a second clocking.
  One action, one queue, one entity — no reconciliation (FR-013).
end note
@enduml
```

### UC-002 | Source: FR-002

- **Primary Actor:** Employee (STK-004; inherited by HR Administrator).
- **Trigger:** Employee opens "My clocking history" on the portal (Clock In/Out view, `#clocking-history` in design reference).
- **Preconditions:** Authenticated via OIDC (`<<include>>` MECH-01 OIDC Authentication, `<<include>>` MECH-02 Two-Level AD-Group Authorization).
- **Postconditions:** Employee sees their own clocking entries for the current calendar month (Europe/Madrid local dates per FR-004 convention); no other employee's clockings are exposed.
- **Main Flow:** (1) Employee opens own clocking history. (2) System determines current calendar month and queries clockings for the authenticated AD user id only. (3) System renders the history table per design reference (Date, Clock In, Clock Out, Hours, Status; `Export CSV (HR)` button visible to HR Administrator only per design reference and FR-004).
- **Alternatives:** A1 — No clockings yet this month: show empty table state per design reference, no error. A2 — Day with missing clock-out: show open/in-progress state (design reference shows `—` for Clock Out and Hours and `In progress` status tag), never fabricate hours.
- **MoSCoW:** Must | **Volatility:** Low | **Included:** `<<include>>` MECH-01 OIDC Authentication, `<<include>>` MECH-02 Two-Level AD-Group Authorization.

### UC-003 | Source: FR-003

- **Primary Actor:** HR Administrator (HR AD group, NFR-005).
- **Supporting Actors:** Active Directory (employee identity projection at read time, CON-006, CON-012).
- **Trigger:** HR opens the Clocking report / all-clockings view (`#admin-clockings` in design reference).
- **Preconditions:** Authenticated via OIDC and member of HR AD group (`<<include>>` MECH-02 Two-Level AD-Group Authorization).
- **Postconditions:** HR sees all employees' clockings with employee identity projected live from AD; no employee data persisted in portal DB beyond AD user id (CON-012).
- **Main Flow:** (1) HR opens all-clockings view (optionally selecting period/filter per design reference Clocking report screen). (2) System queries clocking records from PostgreSQL. (3) System reads matching employee names/identifiers from AD over LDAP on demand (CON-006). (4) System renders combined list to HR.
- **Alternatives:** A1 — Non-HR employee attempts access: denied by NFR-005 authorization check. A2 — AD unreachable while portal DB reachable: show "no connection" / directory-unavailable message rather than stale cached names (FR-013 offline principle, CON-012). A3 — Clocking exists for an AD user id no longer returned by LDAP: show AD user id with unavailable-name indicator rather than dropping the clocking row.
- **MoSCoW:** Must | **Volatility:** Low | **Included:** `<<include>>` MECH-01 OIDC Authentication, `<<include>>` MECH-02 Two-Level AD-Group Authorization.

### UC-004 | Source: FR-004

- **Primary Actor:** HR Administrator (HR AD group, NFR-005).
- **Supporting Actors:** Active Directory (`EmployeeId` / `FullName` projection at export time, CON-006, CON-012).
- **Trigger:** HR requests export of a monthly clocking report in CSV (`Export CSV (HR)` action).
- **Preconditions:** Authenticated via OIDC and HR AD group member; target calendar month specified; clocking records stored with exact recorded timestamps and correction audit linkage.
- **Postconditions:** A CSV file is delivered to HR matching every formatting and row rule of FR-004; no portal data is mutated by exporting.
- **MoSCoW:** Must | **Volatility:** Medium (exact column/format/timezone contract is fixed now, but report rules are a classic change locus — isolate in a dedicated export component).
- **Included mechanisms (`<<include>>`):** MECH-01 OIDC Authentication, MECH-02 Two-Level AD-Group Authorization (HR only). Reads MECH-03 audit data to compute `Corrected` without writing audit rows.

**Main Flow:**
1. HR selects a calendar month and requests CSV export.
2. System verifies HR AD group membership (NFR-005) and computes month bounds in Europe/Madrid: 00:00 on the first day through 23:59:59 on the last day (FR-004).
3. System retrieves clockings in that window and groups them by employee and Europe/Madrid local calendar date, keeping only employee-days with at least one clocking.
4. System projects `EmployeeId` and `FullName` from Active Directory on demand (CON-006, CON-012) and reads `WorkerCategory` from the portal's AD user id → worker category mapping (empty when unset).
5. For each employee-day, system formats `Date` (ISO 8601 `yyyy-MM-dd`), `ClockIn` and `ClockOut` (24-hour `HH:mm`, no seconds, Europe/Madrid local time), computes `HoursWorked` from recorded timestamps (not minute-rounded display values) as decimal hours with two decimals — leaving `ClockOut` and `HoursWorked` empty when clock-out is missing — and sets `Corrected` to `Y` if HR corrected or inserted any clocking of that day, else `N`.
6. System writes the header and rows in exact column order `EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected` and delivers the CSV.

**Alternative Flows:**
- **A1 — Missing clock-out on a day:** Row is still exported with `ClockOut` and `HoursWorked` empty (never `0` or `0.00`) and `Corrected` set per that day's correction history (FR-004).
- **A2 — Day with no clocking for an employee:** No row emitted for that employee-day (FR-004).
- **A3 — Non-HR user requests export:** Rejected by authorization check (NFR-005); no file returned.
- **A4 — AD unreachable at export time:** Export cannot project `FullName` from AD without violating CON-012 (no local copy); report failure / "no connection" to HR rather than exporting stale cached names.

**Concrete Scenarios:**
1. *Recorded timestamps vs. minute-rounded display:* Employee `E-104` (`Ana Ramírez`, category `Contractor`) has recorded clock-in `2026-06-22T08:02:50+02:00` and clock-out `2026-06-22T17:03:10+02:00`, never corrected. Exact duration is 9 h 0 min 20 s = 32420 s = 9.00555… h → `9.01`. Computing from the minute-rounded display strings `08:02` and `17:03` would give 9 h 1 min = 9.01666… h → `9.02`, which is wrong. Correct row: `E-104,Ana Ramírez,Contractor,2026-06-22,08:02,17:03,9.01,N`.
2. *Forgotten clock-out and correction flag:* Same employee on `2026-06-23` has clock-in `08:10` and no clock-out → row has empty `ClockOut` and `HoursWorked` (`,,`), and `Corrected` = `N` if no HR correction/insertion touched that day. On `2026-06-19` HR inserted a missing clock-out via UC-005 → that day's row has `Corrected` = `Y`.
3. *Month boundary and empty days:* Month `2026-06` covers `2026-06-01 00:00:00` to `2026-06-30 23:59:59` Europe/Madrid. A clock-in at `2026-07-01 00:15` Madrid time belongs to July, not June. An employee with zero clockings on June 21 produces no row for June 21.

```plantuml
@startuml
title UC-004 Export Monthly Clocking CSV - Rules Flow (FR-004)

|HR Administrator|
start
:Select calendar month to export;

|Employee Portal|
:Verify HR AD group membership (NFR-005);
:Compute month bounds in Europe/Madrid:
00:00:00 first day to 23:59:59 last day;
:Load clockings in month grouped by employee and local date;
:Project EmployeeId and FullName from AD on demand (CON-006, CON-012);

while (More employee-days with at least one clocking?) is (yes)
  :Read WorkerCategory from portal mapping (empty if unset);
  :Format Date as ISO 8601 (yyyy-MM-dd);
  :Format ClockIn and ClockOut as 24-hour HH:mm (no seconds);
  if (ClockOut missing?) then (yes)
    :Leave ClockOut and HoursWorked empty
    (empty states unknown, not zero);
  else (no)
    :Compute HoursWorked from recorded timestamps
    (not minute-rounded display values), 2 decimals;
  endif
  if (HR corrected or inserted any clocking of that day?) then (yes)
    :Set Corrected = Y;
  else (no)
    :Set Corrected = N;
  endif
  :Emit row: EmployeeId, FullName, WorkerCategory, Date,
  ClockIn, ClockOut, HoursWorked, Corrected;
endwhile (no more rows)

note right
  Days with no clocking produce no row.
  Timestamps written in Europe/Madrid local time.
end note

:Deliver CSV file to HR;
stop
@enduml
```

### UC-005 | Source: FR-005

- **Primary Actor:** HR Administrator (HR AD group, NFR-005). Only HR corrects or inserts a clocking (FR-005).
- **Supporting Actors:** Active Directory (target employee identity projection at read time, CON-006, CON-012).
- **Trigger:** An employee asks HR outside the portal to fix a forgotten clock-out or missing clocking, and HR opens the clocking correction action from the Clocking report.
- **Preconditions:** HR authenticated and in HR AD group; target employee and date identified; HR has obtained the correction details and free-text reason from the employee outside the portal (FR-005).
- **Postconditions:** Clocking corrected or inserted with the specified time(s); an audit record is persisted with who corrected/inserted it, when, the previous value (empty/none for a pure insertion where no prior value existed) and the free-text reason (FR-005, NFR-004); subsequent CSV export marks that employee-day `Corrected = Y` (FR-004).
- **Main Flow:** (1) HR opens clocking correction/insertion for an employee and date. (2) System displays existing clocking values if any (with employee identity projected from AD). (3) HR enters corrected or new clock-in/clock-out time(s) and a free-text reason. (4) System validates input and HR permission, saves the clocking change and writes the audit record (who, when, previous value, reason) atomically. (5) System confirms the saved values to HR.
- **Alternatives:** A1 — Missing or blank reason: reject submission and require free-text reason (FR-005, NFR-004). A2 — Non-HR employee attempts correction (including on own clocking): denied (FR-005, NFR-005). A3 — Invalid time order (clock-out earlier than clock-in on same day): reject with validation message and write nothing.
- **MoSCoW:** Must | **Volatility:** Medium (validation rules around multi-press days and previous-value representation are refinement candidates for RS in Elaboration).
- **Included mechanisms (`<<include>>`):** MECH-01 OIDC Authentication, MECH-02 Two-Level AD-Group Authorization, MECH-03 Audit Trail (NFR-004 — previous value and reason stored only for clocking correction/insertion).

```plantuml
@startuml
title UC-005 Correct or Insert Clocking - Flow (FR-005, NFR-004, FR-004)

|HR Administrator|
start
:Receive employee request outside portal (FR-005);
:Open clocking correction / insertion for employee and date;

|Employee Portal|
:Verify HR AD group membership (NFR-005);
:Load existing clocking values for employee and date
(project employee identity from AD, CON-012);

|HR Administrator|
:Enter corrected or new clock-in / clock-out time(s)
and free-text reason;

|Employee Portal|
if (Reason non-empty and times valid?) then (no)
  :Show validation error; persist nothing;
  stop
else (yes)
  :In one transaction: save clocking change and write audit
  (who, when, previous value, reason) (NFR-004);
  :Confirm saved values to HR;
  note right: Subsequent CSV export marks this\nemployee-day Corrected = Y (FR-004).
  stop
endif
@enduml
```

### UC-006 | Source: FR-006

- **Primary Actor:** Employee (STK-004; inherited by HR Administrator).
- **Trigger:** Employee opens the main page / Home or News section, or selects a category filter.
- **Preconditions:** Authenticated via OIDC (`<<include>>` MECH-01 OIDC Authentication, `<<include>>` MECH-02 Two-Level AD-Group Authorization); corporate network available (FR-013).
- **Postconditions:** Employee sees published (not unpublished) news sorted newest first, optionally filtered by category, plus the featured banner if and only if one published news item is currently featured. Nothing is cached locally.
- **Main Flow:** (1) Employee opens main page / News. (2) System queries published news items ordered by date descending and checks the single featured flag. (3) If a published featured item exists, system renders the banner at the top (`.banner` per design reference); otherwise banner is omitted (FR-006). (4) System renders news list with category chips (`All`, `General`, `HR`, `IT`, `Events` per design reference and FR-006). (5) Employee optionally selects a category chip; system re-renders filtered newest-first list.
- **Alternatives:** A1 — No featured item (or featured item is unpublished): banner simply does not appear (FR-006, FR-009). A2 — Category has no published items: show empty list state per design reference. A3 — Corporate network down: show "no connection" message, with nothing copied, cached or synced locally (FR-013, AC-005). A4 — Unpublished item: never shown to employees (FR-009).
- **MoSCoW:** Must | **Volatility:** Low | **Included:** `<<include>>` MECH-01 OIDC Authentication, `<<include>>` MECH-02 Two-Level AD-Group Authorization.

### UC-007 | Source: FR-007

- **Primary Actor:** HR Administrator (HR AD group, NFR-005).
- **Trigger:** HR opens Publish news (`#admin-news` in design reference) and submits a news item.
- **Preconditions:** HR authenticated and in HR AD group (`<<include>>` MECH-02 Two-Level AD-Group Authorization).
- **Postconditions:** News item persisted as published with title, body, date, category (General, HR, IT, Events) and featured flag as chosen; visible to employees per UC-006; audit record written with author and timestamp (NFR-004); if featured flag set, at most one item remains featured (FR-010).
- **Main Flow:** (1) HR opens Publish news form (per design reference). (2) HR enters title, body, date and category and optionally sets the featured flag. (3) HR submits. (4) System validates required fields and category, saves the news item, applies single-featured invariant if featured, and writes audit (author + timestamp). (5) System confirms publication to HR.
- **Alternatives:** A1 — Missing title/body/date or invalid category: reject with field validation, write nothing. A2 — Featured flag set while another item is featured: previous item is un-featured atomically so at most one is featured (FR-010). A3 — Non-HR user attempts publish: denied (NFR-005).
- **MoSCoW:** Must | **Volatility:** Low | **Included:** `<<include>>` MECH-01 OIDC Authentication, `<<include>>` MECH-02 Two-Level AD-Group Authorization, `<<include>>` MECH-03 Audit Trail (author + timestamp, NFR-004).

### UC-008 | Source: FR-008

- **Primary Actor:** HR Administrator (HR AD group, NFR-005).
- **Trigger:** HR chooses to edit an existing news item (e.g., fix a typo) or change its featured flag.
- **Preconditions:** HR authenticated and in HR AD group; target news item exists (published or unpublished record retained in DB).
- **Postconditions:** News item fields and/or featured flag updated; edit audited with who and when (NFR-004); single-featured invariant preserved (FR-010); no republish required for a typo fix.
- **Main Flow:** (1) HR opens edit on a news item. (2) System loads current title, body, date, category and featured flag. (3) HR modifies fields and/or sets/clears featured flag and saves. (4) System validates, persists changes, enforces at-most-one-featured if set, and writes audit (who, when). (5) System confirms save.
- **Alternatives:** A1 — HR clears featured flag during edit: item saved unfeatured; banner disappears if it was the only featured item (FR-006, FR-010). A2 — HR sets featured flag on an item while another is featured: previous item un-featured atomically (FR-010). A3 — Validation failure: no change persisted, no audit row written.
- **MoSCoW:** Must | **Volatility:** Low | **Included:** `<<include>>` MECH-01 OIDC Authentication, `<<include>>` MECH-02 Two-Level AD-Group Authorization, `<<include>>` MECH-03 Audit Trail (author + timestamp, NFR-004).

### UC-009 | Source: FR-009

- **Primary Actor:** HR Administrator (HR AD group, NFR-005).
- **Trigger:** HR chooses to unpublish a published news item.
- **Preconditions:** HR authenticated and in HR AD group; target news item currently published.
- **Postconditions:** News item hidden from employees (UC-006); record never deleted and retained for audit trail (FR-009); unpublish audited with author and timestamp (NFR-004). If the unpublished item was featured, it no longer appears in the employee banner (banner omitted unless another published item is featured — no other item is auto-featured).
- **Main Flow:** (1) HR selects unpublish on a published news item. (2) System marks item unpublished (without deleting the row), removes its visibility to employees, and writes audit (author + timestamp). (3) System confirms unpublish to HR.
- **Alternatives:** A1 — Unpublish the currently featured item: item hidden from employees and banner no longer shows it; no other item is auto-featured (Scope Statement forbids automatic featuring). A2 — Non-HR user attempts unpublish: denied (NFR-005). A3 — Attempt to hard-delete: no hard-delete operation exists in the system (FR-009, Scope Statement).
- **MoSCoW:** Must | **Volatility:** Low | **Included:** `<<include>>` MECH-01 OIDC Authentication, `<<include>>` MECH-02 Two-Level AD-Group Authorization, `<<include>>` MECH-03 Audit Trail (author + timestamp, NFR-004).

### UC-010 | Source: FR-010

- **Primary Actor:** HR Administrator (HR AD group, NFR-005).
- **Trigger:** HR manually sets or clears the featured flag on a news item (from publish, edit, or a dedicated feature/unfeature action).
- **Preconditions:** HR authenticated and in HR AD group; target news item exists. Employee banner displays a featured item only while that item is published (FR-006, FR-009).
- **Postconditions:** At most one news item has featured flag set across the system; if HR cleared it, zero items are featured and no banner appears (FR-006, FR-010); change audited with author and timestamp (NFR-004).
- **Main Flow:** (1) HR sets featured on item B (or clears featured on current item A). (2) System, in one transaction, clears featured on any previously featured item and sets/clears it on the target item. (3) System writes audit (author + timestamp). (4) System confirms state to HR; employee banner reflects it on next read (UC-006).
- **Alternatives:** A1 — Clear featured when none is featured: idempotent no-op on flags, still valid state (zero featured). A2 — Concurrent feature requests by two HR users: database transaction/constraint guarantees at most one featured row after commit. A3 — Automatic featuring request (most recent / most read / expiry): not supported by design (Scope Statement).
- **MoSCoW:** Must | **Volatility:** Low | **Included:** `<<include>>` MECH-01 OIDC Authentication, `<<include>>` MECH-02 Two-Level AD-Group Authorization, `<<include>>` MECH-03 Audit Trail (author + timestamp, NFR-004).

```plantuml
@startuml
title UC-010 Feature or Unfeature News - Single-Featured Transaction (FR-010, FR-006, NFR-004)

|HR Administrator|
start
:Choose set featured on item B or clear featured on current item;

|Employee Portal|
:Verify HR AD group membership (NFR-005);

if (Action is set featured on item B?) then (yes)
  :In one transaction: clear featured on any previously featured item,
  set featured on B, and write audit (author + timestamp);
else (clear featured)
  :In one transaction: clear featured on target item
  and write audit (author + timestamp);
endif

:Confirm resulting featured state to HR;

|Employee (next UC-006 read)|
if (Exactly one published item featured?) then (yes)
  :Render featured banner at top of news (FR-006);
else (zero featured)
  :Omit featured banner entirely (FR-006);
endif
stop
@enduml
```

### UC-011 | Source: FR-011

- **Primary Actor:** Employee (STK-004; inherited by HR Administrator).
- **Supporting Actors:** Active Directory (LDAP read on demand, CON-006).
- **Trigger:** Employee opens Directory (`#directory` in design reference) or submits a search/filter on the directory screen.
- **Preconditions:** Authenticated via OIDC (`<<include>>` MECH-01 OIDC Authentication, `<<include>>` MECH-02 Two-Level AD-Group Authorization); corporate network and AD reachable over LDAP (CON-006, FR-013).
- **Postconditions:** Matching directory entries displayed with exactly the seven declared fields (name, job title, department, office, email, extension phone number, worker category); no employee attributes persisted in portal DB or browser cache (CON-012, FR-013).
- **Main Flow:** (1) Employee opens Directory screen. (2) System queries AD over LDAP on demand and joins the portal's AD user id → worker category mapping in memory at read time (CON-012). (3) System renders entries with the seven fields per `docs/inputs/employee-portal-design.html` (CON-019: person card shows name and job title in header, then Department, Office, Email, Extension, Worker category). (4) Employee enters search text (name, department or office — via search input and/or Department and Office selects per design reference) and/or selects worker category filter and submits. (5) System filters via LDAP query and category mapping and returns matching entries; employee locates phone/email in under 10 seconds (AC-003).
- **Alternatives:** A1 — Empty AD job title or extension (R001): render entry with empty value shown cleanly (`—` per design reference empty-value convention) without dropping the colleague or failing the page. A2 — Worker category unset on a person: shown as `—` (design reference) and matched by `All categories` (no undeclared extra filter required). A3 — Corporate network / AD down: show "no connection" message with nothing copied, cached or synced locally (FR-013, AC-005). A4 — No matches: show empty result state per design reference.
- **MoSCoW:** Must | **Volatility:** Medium (LDAP attribute mapping and empty-attribute presentation vary with real AD data quality — R001).
- **Included mechanisms (`<<include>>`):** MECH-01 OIDC Authentication, MECH-02 Two-Level AD-Group Authorization. (Worker-category edit control on this screen is visible/enabled for HR only — UC-012.)

```plantuml
@startuml
title UC-011 Search Employee Directory and UC-012 Category Assignment (FR-011, FR-012)

|Employee or HR Administrator|
start
:Open Directory screen (authenticated via OIDC, NFR-005);

|Employee Portal|
:Check network / LDAP reachability;

if (Corporate network / AD reachable?) then (no)
  :Show "no connection" message (FR-013, AC-005);
  note right: Nothing copied, cached or synced locally\n(Scope Statement, FR-013).
  stop
else (yes)
  |Employee|
  :Enter search by name, department or office
  and/or select worker category filter (FR-011);
  |Employee Portal|
  :Query Active Directory over LDAP on demand (CON-006);
  :Read AD user id -> worker category mapping
  from PostgreSQL (CON-012);
  :Project seven fields per entry: name, job title, department,
  office, email, extension phone number, worker category;
  if (AD job title or extension empty? (R001)) then (yes)
    :Render empty value cleanly (per design reference "—")
    without failing the entry;
  else (no)
    :Render AD value as read;
  endif
  :Display matching entries (no local employee cache retained);
  |Employee|
  :Find colleague phone/email in under 10 seconds (AC-003);

  if (Actor is HR Administrator and assigns/clears category? (UC-012)) then (yes)
    |HR Administrator|
    :Select or clear worker category on a person entry (FR-012);
    |Employee Portal|
    :Verify HR AD group membership (NFR-005);
    :In one transaction: upsert/clear AD user id -> worker category
    mapping and write audit (author + timestamp) (NFR-004);
    :Refresh displayed worker category (AD untouched, CON-013);
  else (no)
  endif
  stop
endif
@enduml
```

### UC-012 | Source: FR-012

- **Primary Actor:** HR Administrator (HR AD group, NFR-005).
- **Trigger:** From the directory screen, HR assigns a worker category to a colleague or clears an existing one (FR-012; `Worker categories` / directory person card action).
- **Preconditions:** HR authenticated and in HR AD group; target person identified by AD user id from live LDAP directory results.
- **Postconditions:** Portal database holds updated AD user id → worker category mapping (or removes/clears it when cleared); this is the only write the portal makes about a person (FR-012, CON-012); audit record written with author and timestamp (NFR-004); employee's permissions unchanged (NFR-005); AD itself untouched (CON-013).
- **Main Flow:** (1) HR on the directory screen chooses assign/clear worker category on a person's entry. (2) System presents category selection (or clear option). (3) HR confirms selection. (4) System upserts or clears the AD user id → worker category mapping in PostgreSQL and writes audit (author + timestamp) atomically. (5) System refreshes that entry's displayed worker category. (Flow diagram: HR branch in UC-011 diagram above.)
- **Alternatives:** A1 — Clear category: mapping removed or set to null so directory shows `—` (design reference) and CSV `WorkerCategory` is empty for subsequent exports. A2 — Non-HR employee attempts assignment: denied (NFR-005). A3 — Attempt to edit job title, department, office, email or extension: no such write exists anywhere in the portal (Scope Statement, CON-013); wrong AD values are fixed in AD by Infrastructure.
- **MoSCoW:** Must | **Volatility:** Medium (worker category value set is not fixed as a closed enum in FR-012; design reference lists Full-time, Part-time, Contractor, Intern — isolate category values from code and never use them for authorization).
- **Included mechanisms (`<<include>>`):** MECH-01 OIDC Authentication, MECH-02 Two-Level AD-Group Authorization, `<<include>>` MECH-03 Audit Trail (author + timestamp, NFR-004).

## Traceability

| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| UC-001 | FR-001, FR-013 | Refines | — |
| UC-002 | FR-002 | Refines | — |
| UC-003 | FR-003 | Refines | — |
| UC-004 | FR-004 | Refines | — |
| UC-005 | FR-005 | Refines | — |
| UC-006 | FR-006 | Refines | — |
| UC-007 | FR-007 | Refines | — |
| UC-008 | FR-008 | Refines | — |
| UC-009 | FR-009 | Refines | — |
| UC-010 | FR-010 | Refines | — |
| UC-011 | FR-011 | Refines | — |
| UC-012 | FR-012 | Refines | — |
