# Portal — Deployment Strategy

- Phase: Elaboration
- Status: Draft — Elaboration iteration 4
- Milestone Target: Lifecycle Architecture (LCA)
- Owner: Deployment Manager

This document states how Portal is packaged, handed over and accepted. The target topology
is the Deployment View of the Software Architecture Document; this strategy operationalises it.

## 1. Deployment Mode

**Custom-built, single-tenant, internal installation.** Portal is one .NET 10 web application
(CON-011, CON-012) plus one PostgreSQL 18 database (CON-013) installed on Cuba Corp's existing
internal Windows Server estate by the Infrastructure team (CON-010).

| Mode | Selected | Why |
|---|---|---|
| Custom-built | YES | One internal instance, one customer organisation, schema and identity bindings fixed to Cuba Corp's AD and Keycloak |
| Shrink-wrapped | no | No other customer, no mass distribution, no install wizard |
| Downloadable | no | Users never install anything — they open the portal in a browser (NFR-006) |

Consequences of the mode that bind every later deployment decision:

- One deployment target, no installer, no versioned packaging for redistribution.
- Configuration is environment-specific and lives in configuration, never in code (CON-017):
  OIDC issuer, client id, client secret, LDAP host, bind account, base DN. The team ships
  placeholders; Infrastructure writes the real values at deployment.
- Infrastructure owns installation and the server estate. CI builds and tests and never deploys
  (CON-015).
- Nothing is installed on Keycloak or Active Directory: both are existing corporate systems,
  and the portal is only a client of each (CON-014, CON-006).

## 2. Target User Community and Environment

| Item | Value |
|---|---|
| Users | STK-004, 200 employees across 3 offices; STK-001 HR Director as HR Administrator |
| Client | Current Chrome or Edge on corporate workstations (NFR-006) |
| Reachability | Internal corporate network only (NFR-007); no internet-facing surface |
| Operating window | Monday–Friday 07:00–19:00, Europe/Madrid (NFR-002, CON-008) |
| Runtime estate | Existing internal Windows Server estate, operated by STK-003 Infrastructure (CON-010) |
| Database | PostgreSQL 18, major pinned, patch floats, installed by Infrastructure (CON-013) |
| Backup and restore | Infrastructure's existing server-backup practice, confirmed with a verified restore test (CON-020) — not a deliverable of this project |

Two environments are named and no third one is planned:

- **Development (stand-in) environment** — hosted CI (CON-015) plus the team's CON-017 stand-ins:
  a test OIDC issuer and a test directory carrying the declared attributes, including entries whose
  job title or extension is empty. This is where development and testing happen for the whole team.
- **Production estate** — the existing internal Windows Server estate, with the real Keycloak and
  Active Directory, operated by Infrastructure. The team does not install or configure it.

There is no test, staging or pre-production estate declared; acceptance at the install site is a
human validation by Infrastructure with HR (CON-017), not a second environment the team operates.

## 3. Initial Deployment Topology

The production side of the topology below is the Deployment View of the Software Architecture
Document, restated as the nodes, artifacts and paths the deployment is executed against. The
development side is the team's toolchain — the hosted CI and the CON-017 stand-ins — and is not a
deployment target: no node of it exists on the production estate. COMP-012 is the one publication
surface of the portal; COMP-011 is the one data store. Two artifacts are placed on the production
estate, one per node: the portal application on the portal application host and the schema
migration on the database instance. One SCM release carries both, together with the configuration
contract of placeholder keys.

```plantuml
@startuml
title Portal — deployment topology

node "Development and build side — development toolchain (CON-015)" as DEV {
  node "Hosted CI of the configured SCM provider" as CI {
    artifact "Portal build artifact\nASP.NET Core on .NET 10\nbuild and test (CON-011)" as BUILT
  }
  node "Team stand-ins (CON-017)" as STANDIN {
    artifact "Test OIDC issuer\nplaceholder issuer, client id, secret" as TKC
    artifact "Test directory\nLDAP stand-in, declared attributes,\nempty job title and extension entries" as TAD
  }
}

node "Production side — internal corporate network only (NFR-007)" as CORP {
  node "Corporate workstation\n«device» — 3 offices (STK-004)" as WS {
    artifact "Current Chrome or Edge\n(NFR-006)" as BROWSER
  }
  node "Windows Server estate\nexisting, operated by Infrastructure (CON-010)" as ESTATE {
    node "Portal application host" as APPHOST {
      artifact "COMP-012 Portal Host and Publication Boundary\nHTTPS endpoint bound to the internal network (NFR-007)" as BOUNDARY {
        artifact "Portal\nsingle .NET 10 deployable\nRazor Pages + REST API (CON-011, CON-012)" as PORTAL
      }
    }
    node "Database instance" as DBHOST {
      artifact "COMP-011 Portal Data Store\nPostgreSQL 18, major pinned (CON-013)" as PG
      artifact "deploy/sql/0001_baseline.sql\nportal schema — TBL-001..TBL-004,\ntheir constraints and grants" as SCHEMA
    }
  }
  node "Keycloak\n«existing — not installed by this project» (CON-014)" as KC
  node "Active Directory domain controllers\n«existing — read only» (CON-006)" as AD
}

BUILT ..> PORTAL : SCM release handed to Infrastructure;\nCI never deploys (CON-015)
PORTAL ..> TKC : development and test only
PORTAL ..> TAD : development and test only
BROWSER --> BOUNDARY : HTTPS, internal network only (NFR-007)
BOUNDARY --> PORTAL
PORTAL --> PG : SQL, same estate
PORTAL --> KC : OIDC redirect, intra-network (CON-014)
PORTAL --> AD : LDAP read only (CON-006)
SCHEMA --> PG : applied in order by Infrastructure\nat deployment; the portal starts no migration

note bottom of DEV
  The development side is the team's toolchain, not a production
  node. The Deployment View of the Software Architecture Document
  carries the production side; these nodes exist for build and test
  only (CON-015, CON-017).
end note
note bottom of CORP
  No internet node and no cloud node exist on the production side.
  Sign-in and directory search are intra-network calls (CON-014, CON-006).
  Backup and restore of the PostgreSQL instance are Infrastructure's
  existing practice (CON-020).
end note
note right of BOUNDARY
  COMP-012 is the only publication surface of the portal (NFR-007):
  the one HTTPS endpoint published on the internal estate,
  with no external endpoint and no second serving surface.
end note
@enduml
```

| Node | Artifact deployed there | Deployed by | Constraints |
|---|---|---|---|
| Corporate workstation | No artifact; browser only, and the clocking page's script keeps one press in localStorage for up to 5 minutes | — | NFR-006, AC-005 |
| Portal application host | COMP-012 publishes the single .NET 10 portal deployable (Razor Pages + REST API) over one HTTPS endpoint bound to the internal network | Infrastructure (STK-003) | CON-010, CON-011, CON-012, NFR-002, NFR-007 |
| Database instance | COMP-011 Portal Data Store — the PostgreSQL 18 instance, carrying the portal schema `deploy/sql/0001_baseline.sql` (TBL-001..TBL-004 with their constraints and grants) | Infrastructure (STK-003) | CON-013, CON-020 |
| Keycloak | Nothing — existing OIDC provider in the corporate network | not this project | CON-014, CON-010 |
| Active Directory domain controllers | Nothing — existing directory, read over LDAP | not this project | CON-006 |
| Hosted CI | The build/test pipeline declared at `.github/workflows` | Integrator | CON-015 — no production data or credential, never deploys |

### Communication paths

| From → To | Protocol | Carries | Constraint |
|---|---|---|---|
| Workstation → COMP-012 publication surface | HTTPS, internal network only | All page requests, clocking POST, the AC-005 retry | NFR-007, NFR-001 |
| COMP-012 → portal application | in-process | Every request enters through the one publication surface; no other surface exists | NFR-007 |
| Portal → Keycloak | OIDC authorization-code redirect, intra-network | Sign-in; the redirect never leaves the corporate network | CON-014, NFR-004 |
| Portal → Active Directory | LDAP read | Six directory fields, AD group membership | CON-006, NFR-005 |
| Portal → COMP-011 database | SQL, same estate | Clockings, news, worker categories, audit records | CON-011, CON-013 |
| Schema migration → PostgreSQL instance | one numbered file applied in order, at deployment | The four record families' schema, constraints and grants | CON-013, CON-018 |
| Hosted CI → portal host | none | CI never deploys; the SCM release is handed over | CON-015 |

The application starts no migration: the composition root registers the clocking module and maps
Razor Pages only, and `deploy/sql/0001_baseline.sql` sits outside the `src/` + `tests/` build tree
and is applied by Infrastructure to the estate's PostgreSQL 18 at deployment (Software Architecture
Document § Implementation View — Source-tree conventions). The database is empty at go-live
(CON-018).

[RECOMMENDATION — requires CR] The Software Architecture Document's Deployment View node inventory
places the portal application and names the database instance, but does not place the schema
artifact on the database node; this document does. Aligning the SAD Deployment View with the
Implementation View's `deploy/sql/` placement is the Software Architect's edit, raised here as a
recommendation and not applied by this role.

## 4. Deployment Path and Acceptance Points

Two acceptance gates, in this order; a gate is a formal check, not a discovery exercise. The
release the gates act on is cut from a project build that is green at the head of `main` — a
baseline is never tagged from a run state nobody has observed (R011).

```plantuml
@startuml
title Portal — deployment path: build, release, two acceptance points

start
:Team builds and tests against the CON-017 stand-ins\non the hosted CI declared at .github/workflows (CON-015);
:Integrator tags the release baseline — the project build\nmust be green at the head of main the baseline is cut from;
:ConfigurationManager creates the SCM release\nfrom the release baseline — the deployment unit;
:SCM release handed to Infrastructure (STK-003) —\nCI never deploys (CON-015);
:Infrastructure installs the portal host and PostgreSQL 18\non the existing Windows Server estate (CON-010, CON-013)\nand applies the schema migration in order (deploy/sql);\n:Infrastructure writes the real OIDC and LDAP values into configuration (CON-017);

if (First acceptance point — development site,\nagainst the stand-ins) then (not met)
  :return with the failing criterion;
  stop
else (met)
endif

if (Second acceptance point — install site,\nreal Keycloak and AD, validated by Infrastructure with HR (CON-017)) then (not met)
  :return with the failing criterion;
  stop
else (met)
  :go-live — portal reachable inside the corporate network\nonly (NFR-007);
  :acceptance criteria AC-001 to AC-005 and BG-003\nmeasured on the live portal;
endif
stop
@enduml
```

| Gate | Where | Verified by | Criteria |
|---|---|---|---|
| Development-site acceptance | The CON-017 stand-in environment on the hosted CI | Team | All eleven use cases run against the stand-ins; AC-005 retry and duplicate rejection exercised at the 5-minute boundary; NFR-001 thresholds measured |
| Install-site acceptance | Production estate, real Keycloak and AD | Infrastructure with HR (CON-017) | Sign-in with real AD credentials (NFR-004), directory read of real AD fields including empty attributes (R001), real configuration values in place, AC-001 to AC-004 demonstrated on the live portal |

A failed gate returns the SCM release with the failing criterion; it does not open a new deployment
path. Gate verdicts and any lessons learned are recorded in the Release Notes from Transition onwards.

Both gates are stretches of human validation, not agent work: their queue time is reported apart,
never added to agent time, and bounded by R004 (ceiling 14 days, after which the process suspends
and nothing is auto-filled). The install-site gate turns on the real Keycloak and AD values, whose
arrival is R003 — the deployment never waits on them, because every stand-in path is exercised at
the development-site gate.

## 5. Packaging and Bill of Materials

| Deliverable | Form | Owner |
|---|---|---|
| Portal application | One .NET 10 build artifact — Razor Pages pages plus the REST API | Implementer |
| Database schema | `deploy/sql/0001_baseline.sql` — one numbered file per migration, applied in order by Infrastructure to the estate's PostgreSQL 18 at deployment; the application starts no migration (CON-018: no data migration) | Implementer |
| Configuration contract | The list of placeholder configuration keys (CON-017): OIDC issuer, client id, client secret, LDAP host, bind account, base DN; real values written by Infrastructure | Team, at deployment handover |
| SCM release | Tagged release baseline carrying the build artifact, the schema migration and the configuration contract; the deployment unit | ConfigurationManager |
| Deployment procedure | Installation steps for the portal host and PostgreSQL 18 on the existing estate — authored by the team, executed by Infrastructure (CON-010) | Deployment Manager |
| User documentation | Operations guide, authored by the Technical Writer; read by the Deployment Manager before the install-site gate | TechnicalWriter |
| Release Notes | Features delivered, known issues, BOM summary, acceptance verdict — drafted and evolved in Transition | Deployment Manager |

The dependency lock files in the repository are the authoritative bill of materials; the Release
Notes carry the summary.

## 6. No Data Migration; No Backup Design

- The portal starts empty. Historical Excel clocking sheets stay on the shared drive as a
  read-only archive and are not imported (CON-018). There is no migration step in any deployment.
- Backup and restore of the PostgreSQL instance are Infrastructure's existing practice, confirmed
  with a verified restore test (CON-020). No backup design, tooling or restore procedure is a
  deliverable of this project.

## 7. Deployment Constraints

| Constraint | Effect on the deployment |
|---|---|
| CON-010 | Portal is a .NET application on the existing internal Windows Server estate; Infrastructure operates it and will not modify AD |
| CON-013 | PostgreSQL 18, major pinned, installed by Infrastructure on the same estate |
| CON-014 | Keycloak is inside the corporate network; no cloud node, no internet link needed for sign-in |
| CON-015 | CI builds and tests only — no production data, no credentials, no deploy step |
| CON-017 | Placeholder configuration in configuration files, never in code; real values written by Infrastructure at deployment; validation against real Keycloak and AD is human work by Infrastructure with HR |
| CON-018 | No data migration; empty database at go-live |
| CON-020 | Backup is Infrastructure's practice, not a project deliverable |
| NFR-002 | Deployment and maintenance windows sit inside Monday–Friday 07:00–19:00 Europe/Madrid if they touch availability |
| NFR-007 | Portal is reachable only from the internal corporate network — one publication surface, COMP-012 |
| CON-019 | The UI visual layer is `docs/inputs/employee-portal-design.html`; the deployed artifact carries it unchanged |

## 8. Deployment Risks

The deployment view of each risk the Risk List registers, with the response as the register
states it: R001, R002, R003, R004, R006, R007, R010 and R012 are accepted under STK-001's
pre-granted risk acceptance policy, in the class each names; R005, R008 and R009 are accepted on
the Project Manager's authority inside Moderate; R011 is avoided, not accepted.

| Risk | Effect on deployment | Deployment response |
|---|---|---|
| R001 | Directory shows empty job title or extension after install | The stand-in directory carries empty-attribute entries (CON-017); the empty-field path is exercised at the development-site gate; gaps in real data are corrected in AD by Infrastructure, outside the portal |
| R002 | Employees keep to Excel after go-live | Go-live includes the stakeholder's communication of the change; adoption is measured by BG-003 and AC-004 on the live portal |
| R003 | Validation against real Keycloak and AD arrives late and the install-site gate cannot be scheduled | Deployment never waits on the real values: placeholders in configuration, the whole of build and test runs against the stand-ins; the gate is a scheduled human validation, and its delay is answered by another iteration, never by a scope cut |
| R004 | The install-site gate and the milestone gates are queues of days of human waiting, not working time, and the go-live date moves with the queue | Gate queue time is reported apart from agent time and never summed into it; the ceiling is 14 days, after which the process suspends and nothing is auto-filled |
| R005 | A real OIDC client secret or LDAP bind credential reaches the repository or a CI log | Placeholders only in the repository and CI (CON-017, CON-015); real values are written by Infrastructure at deployment; a leaked real credential is rotated by its owner |
| R006 | The clocking page's script, and with it the AC-005 retry path, breaches NFR-001's two thresholds on the deployed estate | The thresholds are measured at the development-site gate; a deviation from CON-012 or AC-005 is a Change Request, never a silent scope cut |
| R007 | Spend rises across the deployment stages without the milestone passing | The remedy is another iteration of the phase, never cutting or deferring declared scope (CON-016) |
| R008 | A retried clocking POST is accepted twice and the day carries a duplicate clocking | The duplicate path is exercised at the development-site gate at the 5-minute boundary; a duplicate on a day is corrected by HR under UC-011, audited with who, when, previous value and reason |
| R009 | The pinned .NET 10 or PostgreSQL 18 major is not available on the estate | Version policy is a deployment precondition checked at gate one; an unavailable pinned major is a Change Request, never a silent float |
| R010 | Acceptance criteria AC-001 to AC-005 are measured on people using the live portal, not on CI evidence | The two gates above sequence the evidence: development-site gate on CI, install-site gate on the live portal; human validation time is queue time, not working time |
| R011 | A baseline is tagged from a commit whose build run nobody has observed green at the head of `main` | The Integrator re-establishes a successful run of the project build at the head of `main` before any build rests on it; the release baseline is cut only from a commit with an observed green run |
| R012 | A withheld milestone sanction sends the phase into an iteration the roadmap did not plan | The remedy the policy names is another iteration; a gate is asked once per milestone review and no role is added to recover a refusal |

## 9. Open Decisions Carried Forward

- Detailed installation procedure, cutover steps and the go-live checklist are Transition work; this
  strategy fixes the mode, the environments, the topology and the two gates.
- The Deployment Model optional artifact is NOT TRIGGERED (Development Case § Optional Artifact
  Triggers, re-evaluated every iteration through the optional-artifact trigger record): the topology
  stays in the Software Architecture Document's Deployment View and in this strategy. Re-evaluated in
  Elaboration iteration 4 — still not triggered.
- Release Notes are drafted and evolved in Transition; none is produced in Elaboration (§ 5.1 of the
  Development Case).
