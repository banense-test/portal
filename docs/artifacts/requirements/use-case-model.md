## Document Control

- Phase: Inception
- Status: Draft — Inception iteration 2
- Milestone Target: Lifecycle Objectives (LCO)

## Use-Case Diagram

```plantuml
@startuml
title Portal — Use-Case Model, Inception iteration 1 (system boundary, actors, use cases)

left to right direction
skinparam packageStyle rectangle

actor "Employee\nSTK-004" as EMP
actor "HR Administrator\nHR AD group — NFR-005" as HR
actor "Keycloak\nOIDC identity provider\ninternal to the network — CON-014" as KC
actor "Active Directory\nLDAP directory and AD groups — CON-006" as AD

HR --|> EMP

rectangle "Cuba Corp Employee Portal" {

  package "Clocking" {
    usecase "UC-001 Clock In and Clock Out" as UC001
    usecase "UC-010 View All Employees' Clockings" as UC010
    usecase "UC-011 Correct or Insert Clockings" as UC011
    usecase "UC-009 Export Monthly Clocking CSV" as UC009
  }

  package "Internal news" {
    usecase "UC-002 Read Internal News" as UC002
    usecase "UC-003 Publish News Item" as UC003
    usecase "UC-004 Edit Published News Item" as UC004
    usecase "UC-005 Unpublish News Item" as UC005
    usecase "UC-006 Feature News Item" as UC006
  }

  package "Corporate directory" {
    usecase "UC-007 Search Employee Directory" as UC007
    usecase "UC-008 Assign Worker Category" as UC008
  }
}

EMP --> UC001
EMP --> UC002
EMP --> UC007
HR --> UC003
HR --> UC004
HR --> UC005
HR --> UC006
HR --> UC008
HR --> UC009
HR --> UC010
HR --> UC011
KC --> UC001
AD --> UC007
AD --> UC008

note top of UC001
  Architecturally significant: client timestamp,
  idempotency key, 5-minute browser retry (AC-005)
end note
note top of UC007
  Architecturally significant: read-only LDAP over AD,
  no local copy of the employee (CON-006, CON-007)
end note
note bottom of UC009
  Architecturally significant: CSV contract stated once in
  the Supplementary Specification; EmployeeId from the session (CON-009)
end note
note bottom of KC
  NFR-004: every use case authenticates through Keycloak.
  Drawn once to keep the boundary readable — it is a
  cross-cutting mechanism, not a use case.
end note
@enduml
```

**Scope of the boundary.** Eleven use cases, grouped in the three declared capability areas: clocking, internal news, corporate directory. Cross-cutting mechanisms — corporate SSO (NFR-004), AD-group authorization (NFR-005), audit recording (NFR-003), the CSV format, the closed category lists (CON-005, CON-021) — are constraints in the Supplementary Specification, not use cases. Each use case that depends on them carries an `<<include>>` to the corresponding supplementary entry there.

## Actors

| Actor | Type | Who it is | Why it is on the boundary |
|---|---|---|---|
| **Employee** — STK-004 | Primary, human | One of Cuba Corp's 200 employees across 3 offices; authenticated via Keycloak with corporate AD credentials | Initiates UC-001, UC-002, UC-007; is the default authorization level of NFR-005 |
| **HR Administrator** — a member of the HR AD group | Primary, human | HR staff whose AD group membership grants the second authorization level (NFR-005); STK-001 is its owner | Generalizes Employee — performs every employee use case plus UC-003, UC-004, UC-005, UC-006, UC-008, UC-009, UC-010, UC-011 |
| **Keycloak** | Supporting, external system | The company's internal OIDC identity provider, federating Active Directory (NFR-004, CON-014); operated by STK-003 | Participates in every use case through the authentication step; internal to the corporate network, not installed by this project |
| **Active Directory** | Supporting, external system | Holds the six non-category employee fields and the AD group membership (CON-006); operated by STK-003; never modified by the portal | Read over LDAP by UC-007 and UC-008; source of the HR/employee authorization level |

No time-triggered actor exists: nothing in the declared scope runs on a schedule — the CSV export is HR-initiated (UC-009) and no automatic featuring rule exists (CON-003). No device actor exists: clocking is an on-screen button press, biometric clocking is excluded. No separate administrative actor exists: the two AD-group levels of NFR-005 are the whole permission model.

## Use-Case Survey

Three architecturally significant use cases are specified below; the rest are outlined and detailed in Elaboration.

| UC | Name | Primary actor | Priority | Volatility | Traces to | Detail this iteration |
|---|---|---|---|---|---|---|
| UC-001 | Clock In and Clock Out | Employee | Must | High | FR-001 | Specified — client timestamp, idempotency key, 5-minute browser retry (AC-005) |
| UC-002 | Read Internal News | Employee | Must | Low | FR-002 | Outlined |
| UC-003 | Publish News Item | HR Administrator | Must | Low | FR-003 | Outlined |
| UC-004 | Edit Published News Item | HR Administrator | Must | Low | FR-004 | Outlined |
| UC-005 | Unpublish News Item | HR Administrator | Must | Low | FR-005 | Outlined |
| UC-006 | Feature News Item | HR Administrator | Must | Medium | FR-006 | Outlined |
| UC-007 | Search Employee Directory | Employee | Must | High | FR-007 | Specified — read-only LDAP, category link, empty attributes, no-connection path |
| UC-008 | Assign Worker Category | HR Administrator | Must | Low | FR-008 | Outlined |
| UC-009 | Export Monthly Clocking CSV | HR Administrator | Must | High | FR-009 | Specified — column contract, Madrid month window, empty rather than zero |
| UC-010 | View All Employees' Clockings | HR Administrator | Must | Medium | FR-010 | Outlined |
| UC-011 | Correct or Insert Clockings | HR Administrator | Must | Medium | FR-011 | Outlined |

Volatility notes, for the architect's decomposition: **UC-001 is High** — the retry queue, client-supplied timestamp and idempotency key are the one place where behaviour depends on a client-side script inside Razor Pages (CON-012) and on a constraint (AC-005) likely to be revisited. **UC-007 is High** — it depends on AD attribute quality (R001) and on the shape of the LDAP read (CON-006, CON-007). **UC-009 is High** — the CSV contract is a fixed external interface whose column set will change with organisational reporting needs. **UC-006 and UC-010, UC-011 are Medium** — the featuring invariant (CON-003) and the correction audit fields (CON-002) carry business rules that may be tightened, though the goals are stable. The news browse surface (UC-002) and category assignment (UC-008) are Low — both are settled by the closed lists of CON-005 and CON-021.

Priority is MoSCoW. Every use case is **Must**: the declared scope contains no lower priority, and declared scope is never cut or deferred (CON-016).

## Use-Case Specifications


## Traceability

| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| UC-001 | FR-001 | Refines | — |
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
