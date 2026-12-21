# Portal — Branching Strategy

This file is the authoritative statement of the branching model, the naming conventions, the configuration item identification scheme and the baseline identification scheme for Portal. It is configuration-as-code, owned by the Configuration Manager, committed direct to `main`. Conventions and policies only — configuration status (CI state, build result, tag existence) is read from the repository tools.

Where this file and `docs/CONTRIBUTING.md` could differ, `docs/CONTRIBUTING.md` holds on how a change is requested, labelled and reviewed; this file holds on branching, branch naming, configuration items and baseline identification.

## Workspace hierarchy

The model is three levels: a developer branch, an integration workspace per iteration, and the release line `main`. Only the Integrator writes `iteration/*` and `main`.

```plantuml
@startuml
title Portal — branch topology: workspace hierarchy (component view)

skinparam componentStyle rectangle

component "main\nintegration line — every closed iteration" as MAIN
component "iteration/E1\nElaboration integration workspace" as IE1
component "iteration/C1\nConstruction integration workspace" as IC1
component "feature/E1-R001-ldap-gateway\nElaboration mechanism" as FE1
component "feature/E2-UC-009-report-export\nElaboration use-case increment" as FE2
component "feature/C1-UC-001-clocking\nConstruction feature" as FC1
component "hotfix/T1-subject\nTransition hotfix" as HF
component "chore/subject\nrepo maintenance (config-as-code)" as CHORE

MAIN <-- IE1 : merged at iteration close
MAIN <-- IC1 : merged at iteration close
IE1 <-- FE1 : merged once APPROVED
IE1 <-- FE2 : merged once APPROVED
IC1 <-- FC1 : merged once APPROVED
MAIN <-- HF : express review
MAIN <-- CHORE : direct commit, no PR

note bottom of MAIN
  Only the Integrator writes main and iteration/*.
  Every baseline tag is written there, on the merge commit of the
  APPROVED, CI-green iteration-close PR.
  Scheme: baseline-<phase>-<E|C|T><n>-v<x>
end note
note bottom of FE1
  Elaboration mechanisms are production code in src/ —
  an evolutionary architectural mechanism, based on iteration/E<n>.
  There is no samples/poc/ directory and no ephemeral poc/* branch.
  A use-case-driven increment that retires no risk takes
  feature/E<n>-{uc-id}-{subject} and merges the same way.
end note
@enduml
```

## Configuration item identification

Every configuration item is identified by its repository path; at a baseline tag the identity of an item is `<path>@baseline-<phase>-<E|C|T><n>-v<x>`. An item has exactly one home.

| Configuration item | Identifier | Home |
|---|---|---|
| Backend and UI source | repository path | `src/` |
| Automated tests and test data | repository path; test cases by `TC-NNN` | `tests/` |
| Install configuration (placeholder OIDC and LDAP values, per CON-017) | repository path | `deploy/` |
| CI pipeline as code | repository path | `.github/workflows/ci.yml` |
| Branching, naming, baseline scheme | repository path | `docs/BRANCHING_STRATEGY.md` |
| Contribution contract | repository path | `docs/CONTRIBUTING.md` |
| Mandatory UI design reference (CON-019) | repository path | `docs/inputs/employee-portal-design.html` |
| RUP artifacts | canonical artifact name, and section name within it | artifact store |
| Change Requests | the GitHub issue number, with its `cr:*` labels | issue tracker |
| Baselines | the tag name `baseline-<phase>-<E|C|T><n>-v<x>` | `main` merge commit |

```plantuml
@startuml
title Portal — configuration items and their identification (component view)

skinparam componentStyle rectangle

package "Product configuration items" {
  component "src/\n.NET 10 backend, Razor Pages UI\nidentified by repository path" as SRC
  component "tests/\nautomated tests and test data\nidentified by repository path; TC-NNN" as TST
  component "deploy/\ninstall configuration, placeholder-only\nOIDC and LDAP settings (CON-017)" as DEP
}
package "Repository configuration" {
  component ".github/workflows/ci.yml\nCI pipeline as code" as CIP
  component "docs/BRANCHING_STRATEGY.md\nbranching, naming, baseline scheme" as BS
  component "docs/CONTRIBUTING.md\ncontribution contract" as CT
  component "docs/inputs/employee-portal-design.html\nmandatory UI design reference (CON-019)" as DES
}
package "Process configuration items" {
  component "RUP artifacts\ncanonical artifact name + section" as ART
  component "Change Request\nGitHub issue, cr:* labels" as CR
}

CIP --> SRC : builds and tests
CT --> SRC : governs the change
DES --> SRC : authoritative visual layer
DEP --> SRC : install-time values
ART ..> SRC : UC-NNN realized in
CR ..> SRC : approved change authorises

note bottom of SRC
  Every configuration item is identified by its repository path at
  a baseline tag: <path>@baseline-<phase>-<E|C|T><n>-v<x>.
  Real secrets and production connection values never enter the repository.
end note
@enduml
```

### Configuration item lifecycle

An item reaches a baseline only through the approval chain; once tagged, it is immutable and changes through a new Change Request.

```plantuml
@startuml
title Portal — configuration item lifecycle from branch to baseline

[*] --> ON_BRANCH : authored on feature/E<n>-* or feature/C<n>-*
ON_BRANCH --> IN_REVIEW : branch labelled ready-for-review
IN_REVIEW --> HELD : changes requested
HELD --> IN_REVIEW : reworked
IN_REVIEW --> INTEGRATED : Code Reviewer APPROVED;\nIntegrator merges into iteration/{E,C}<n>
INTEGRATED --> CLOSE_PR : Integrator opens iteration/{E,C}<n> -> main
CLOSE_PR --> INTEGRATED : changes requested on the close PR
CLOSE_PR --> BASELINED : Software Architect APPROVED + CI green;\nIntegrator merges at the iteration end and tags the baseline
[*] --> ON_MAIN : chore/* or docs/BRANCHING_STRATEGY.md\ndirect commit to main, no PR
ON_MAIN --> BASELINED : carried into the next iteration-close baseline
BASELINED --> RELEASED : Transition only — Configuration Manager\ncreates the SCM release on the release baseline
BASELINED --> [*] : immutable at the tag; a later change is a new Change Request
RELEASED --> [*]
@enduml
```

## Branch naming conventions

| Branch | Pattern | Base | Purpose |
|---|---|---|---|
| Elaboration mechanism | `feature/E{n}-{risk-id}[-{mechanism}]` | `iteration/E{n}` | Evolutionary architectural mechanism retiring a risk; production code in `src/`; integrated like a feature |
| Elaboration use-case increment | `feature/E{n}-{uc-id}-{subject}` | `iteration/E{n}` | Elaboration work driven by a use case rather than a risk; production code in `src/`; integrated like a feature |
| Construction feature | `feature/C{n}-{uc-id}-{subject}` | `iteration/C{n}` | Use-case realization on one or more `UC-NNN` |
| Elaboration workspace | `iteration/E{n}` | `main` | Integration workspace for Elaboration iteration n |
| Construction workspace | `iteration/C{n}` | `main` | Integration workspace for Construction iteration n |
| Transition hotfix | `hotfix/T{n}-{subject}` | `main` | Express-review hotfix |
| Repository maintenance | `chore/{subject}` | `main` | Config-as-code changes: `docs/BRANCHING_STRATEGY.md`, CI workflow files, repository configuration |

Placeholders: `{n}` is the iteration number within the phase; `{risk-id}` is an `RNNN` identifier from the Risk List; `{uc-id}` is the canonical `UC-NNN` identifier; `{subject}` is a short kebab-case description.

The segment after the iteration number decides the branch family. In Elaboration a risk id selects the mechanism pattern and a `UC-NNN` id selects the use-case increment pattern; in Construction every feature branch is a use-case feature. An Elaboration branch whose work retires no risk and carries a use case is reissued under `feature/E{n}-{uc-id}-{subject}` at its next rebase, with the canonical `UC-NNN` form in the use-case segment — never a lower-case abbreviation, and never renamed in place. Examples: `feature/E1-R001-ldap-gateway`, `feature/E2-UC-009-clocking-report-export`, `feature/C1-UC-001-clocking`, `hotfix/T1-clockout-retry`.

```plantuml
@startuml
title Portal — branch family by phase and work type (state view)

[*] --> SELECT

state "Branch family selection" as SELECT
SELECT : which phase the work belongs to
SELECT : what the branch retires or delivers

SELECT --> ELAB_RISK : Elaboration, a risk is retired\nby a built mechanism
SELECT --> ELAB_UC : Elaboration, a use case is carried\ninto the proof, no risk retires
SELECT --> CONS_UC : Construction, a use case\nis realized
SELECT --> TRAN_HF : Transition, a hotfix
SELECT --> CHORE_B : repository maintenance

state "feature/E{n}-{risk-id}[-{mechanism}]\nbase iteration/E{n}" as ELAB_RISK
state "feature/E{n}-{uc-id}-{subject}\nbase iteration/E{n}" as ELAB_UC
state "feature/C{n}-{uc-id}-{subject}\nbase iteration/C{n}" as CONS_UC
state "hotfix/T{n}-{subject}\nbase main" as TRAN_HF
state "chore/{subject}\nbase main" as CHORE_B

ELAB_RISK --> [*]
ELAB_UC --> [*]
CONS_UC --> [*]
TRAN_HF --> [*]
CHORE_B --> [*]

note right of ELAB_UC
  The segment after E{n} is a use-case id, not a risk id.
  {uc-id} is the canonical UC-NNN identifier; {risk-id} is RNNN.
  Example: feature/E2-UC-009-clocking-report-export on iteration/E2.
end note
@enduml
```

A branch whose name does not match its pattern is surfaced as an SCM issue carrying `severity:minor` + `nature:defect` + `naming-violation`. The branch is never renamed in place.

### Reissuing a non-conforming branch

The reissued name follows the pattern the branch's WORK selects, not the pattern its mis-spelled prefix suggests: work that retires a risk takes `feature/E{n}-{risk-id}[-{mechanism}]`; Elaboration work that delivers a use case and retires no risk takes `feature/E{n}-{uc-id}-{subject}`; a use-case realization in Construction takes `feature/C{n}-{uc-id}-{subject}`. The `{uc-id}` segment is the canonical `UC-NNN` identifier; a lower-case or unhyphenated use-case segment matches no pattern. The reissue happens at the branch's next rebase; the branch is never renamed in place, and no strategy amendment is needed to reissue under a pattern this table already publishes.

```plantuml
@startuml
title Portal — reissue of a non-conforming branch: the pattern its work selects

[*] --> SURVEY
state "Non-conforming branch name" as SURVEY
SURVEY : escalated as an SCM issue
SURVEY : severity:minor + nature:defect + naming-violation
SURVEY : never renamed in place

state "Which pattern does the work select?" as PICK
SURVEY --> PICK

state "Elaboration — retires a risk" as ELAB_RISK
state "Elaboration — delivers a use case, retires no risk" as ELAB_UC
state "Construction — use-case realization" as CONS_UC

PICK --> ELAB_RISK : feature/E{n}-{risk-id}[-{mechanism}]
PICK --> ELAB_UC : feature/E{n}-{uc-id}-{subject}
PICK --> CONS_UC : feature/C{n}-{uc-id}-{subject}

state "Reissued at the branch's next rebase" as REISSUE
ELAB_RISK --> REISSUE
ELAB_UC --> REISSUE
CONS_UC --> REISSUE
REISSUE --> [*]

note right of ELAB_UC
  {uc-id} is the canonical UC-NNN form. A lower-case or
  unhyphenated abbreviation in the use-case segment matches
  no pattern and is reissued in the canonical form.
  This pattern is published in the naming table, so a reissue
  needs no amendment to this strategy.
end note
@enduml
```

## Baseline identification scheme

One baseline per iteration close, never mid-iteration. The tag name states the phase and the iteration it closes:

`baseline-<phase>-<E|C|T><n>-v<x>`

| Segment | Values | Meaning |
|---|---|---|
| `phase` | `elaboration` \| `construction` \| `transition` | The phase whose iteration the baseline closes |
| letter | `E` \| `C` \| `T` | Phase letter, matching `phase` |
| `n` | integer, 1 or greater | The iteration number, within that phase, of the iteration the baseline closes — the number the Iteration Plan and the Iteration Assessment give that iteration. It is never the suffix of the workspace branch that carried the work |
| `x` | integer, starts at `1` | Patch version; increments only on a re-baseline after an explicit rollback |

Examples: `baseline-elaboration-E1-v1`, `baseline-construction-C1-v1`, `baseline-transition-T1-v1`. No baseline is tagged in Inception — the architecture is not stable.

`n` names the iteration closed, not the branch the work was integrated on. An iteration whose integration work is composed on a workspace branch whose suffix is an earlier iteration number still tags the iteration it closes, on the merge commit of that iteration-close PR; a workspace branch re-used across iteration closes never renames a baseline and never renumbers it.

```plantuml
@startuml
title Portal — baseline tag identification (state view)

[*] --> CLOSE_MERGED

state "Iteration-close PR merged" as CLOSE_MERGED
CLOSE_MERGED : APPROVED by the Software Architect, CI green
CLOSE_MERGED : merged by the Integrator at the iteration's end

state "Phase segment" as PHASE
PHASE : elaboration -> letter E
PHASE : construction -> letter C
PHASE : transition -> letter T

state "Iteration segment n" as N
N : the iteration number being closed
N : never the suffix of the workspace branch

state "Patch segment x" as X
X : 1 unless a rollback forces a re-baseline

state "Tag written on the merge commit" as TAGGED
TAGGED : baseline-<phase>-<E|C|T><n>-v<x>
TAGGED : written by the Integrator only, never mid-iteration

CLOSE_MERGED --> PHASE : merge commit fixed
PHASE --> N
N --> X
X --> TAGGED
TAGGED --> [*]

note right of N
  A workspace branch iteration/E<n'> carrying the work of
  iteration n (n != n') does not rename the baseline:
  the tag takes n, the iteration being closed.
end note
note right of X
  A tag is never moved or deleted. A rollback re-baseline
  is a new tag with x incremented, on a new merge commit.
end note
@enduml
```

### Baseline pedigree

A baseline names exactly one merge commit of an APPROVED, CI-green iteration-close PR.

```plantuml
@startuml
title Portal — baseline pedigree: iteration work to a tagged baseline

[*] --> ITERATION_OPEN : baseline of the prior iteration,\niteration/E<n> or iteration/C<n> opened from main
ITERATION_OPEN --> WORK_MERGED : Integrator merges an APPROVED\nfeature PR into iteration/<phase><n>
WORK_MERGED --> CLOSE_PR_OPEN : Integrator opens\niteration/<phase><n> -> main
CLOSE_PR_OPEN --> ARCHITECT_APPROVED : Software Architect approves\nthe iteration-close PR
ARCHITECT_APPROVED --> CI_GREEN : iteration-close PR\nCI green
CI_GREEN --> MERGED : Integrator merges at\nthe iteration's end
MERGED --> TAGGED : Integrator tags\nbaseline-<phase>-<E|C|T><n>-v<x>\non the merge commit
TAGGED --> RELEASED : Transition — Configuration Manager\ncreates the SCM release on it
TAGGED --> [*]
RELEASED --> [*]

note right of CLOSE_PR_OPEN
  An open iteration-close PR during the iteration
  is its normal state. It is never a baseline block.
end note
note right of TAGGED
  x starts at 1 and grows only on a re-baseline
  after an explicit rollback.
end note
@enduml
```

## Per-phase branching model

```plantuml
@startuml
title Portal — per-phase branching model (activity view)

start

partition "Inception" {
  :documentation and configuration only;
  :no product code branch, no baseline tag;
}

partition "Elaboration — evolutionary architectural mechanism" {
  :Integrator opens iteration/E<n> from main;
  :Software Architect records the risk decision
  (analysis-only | single-mechanism | candidates);
  if (mechanism built ?) then (yes)
    :feature/E<n>-<risk-id>[-<mechanism>]
    from iteration/E<n> — production code in src/;
  else (analysis-only or a use-case increment)
    :feature/E<n>-<uc-id>-<subject> from iteration/E<n>
    when a use case, not a risk, drives the increment — or no branch;
  endif
  :Code Reviewer reviews the branch as production;
  :Integrator merges APPROVED into iteration/E<n>;
  :iteration-close PR iteration/E<n> -> main;
  :Software Architect approves + CI green;
  :Integrator merges at the iteration's end;
  :Integrator tags baseline-elaboration-E<n>-v<x>;
}

partition "Construction — feature branches" {
  :Integrator opens iteration/C<n> from main;
  :feature/C<n>-<uc-id>-<subject> from iteration/C<n>;
  :Code Reviewer reviews; Integrator merges APPROVED;
  :iteration-close PR iteration/C<n> -> main;
  :Software Architect approves + CI green;
  :Integrator merges at the iteration's end;
  :Integrator tags baseline-construction-C<n>-v<x>;
}

partition "Transition — hotfixes and release" {
  :hotfix/T<n>-<subject> from main, express review;
  :Integrator merges to main;
  :Integrator tags baseline-transition-T<n>-v<x>;
  :Configuration Manager creates the SCM release
  on that baseline, with the Deployment Manager's Release Notes;
}

stop

note right
  No samples/poc/ directory and no ephemeral poc/* branch:
  the Elaboration mechanism is the Construction baseline.
  A baseline is never tagged mid-iteration.
end note
@enduml
```

Competing `candidates` in Elaboration: the Software Architect selects the winner and the Integrator closes the loser's PR per the recorded decision.

## Approval chain and merge rules

| Merge | Who approves | Who merges | Condition |
|---|---|---|---|
| `feature/*` -> `iteration/{E,C}<n>` | Code Reviewer, per feature | Integrator | Code Reviewer has reviewed the feature PR |
| `iteration/{E,C}<n>` -> `main` | Software Architect, per iteration | Integrator | Iteration-close PR APPROVED and CI green; merged at the iteration's end |
| `hotfix/T<n>-*` -> `main` | Code Reviewer, express review | Integrator | Express review complete |
| `chore/*` -> `main` | none | Author role | Config-as-code; direct commit, no PR |

The baseline tag is written by the Integrator on the merge commit only. The Configuration Manager publishes the scheme and reports configuration status against it; it does not merge, tag or authorize a merge.

## Configuration management policies

| Policy | Rule |
|---|---|
| Commit message | `<type>(<scope>): <summary>` — types `feat`, `fix`, `chore`, `docs`, `test`, `refactor`; scope is the area of change (e.g. `cm`, `clocking`, `directory`) |
| CI gate | A feature branch merges only after the pipeline `.github/workflows/ci.yml` is green on it; an iteration-close PR merges only when APPROVED and CI green |
| CI scope | CI builds and tests only — it never deploys and never holds production data or credentials (CON-015) |
| Secrets | No real credential, secret or production connection value in the repository; placeholder OIDC and LDAP values live in configuration files (CON-017) |
| Direct commits | Only `chore/*` and `docs/BRANCHING_STRATEGY.md` go direct to `main`, without a PR |
| Baseline immutability | A tag is never moved or deleted; a re-baseline is a new tag with `x` incremented after an explicit rollback |
| No mid-iteration baseline | Exactly one baseline per iteration close, on the merge commit of the approved iteration-close PR |
| Change control | A change to a baselined item goes through a Change Request (GitHub issue, `cr:*` labels), triaged by the Change Control Manager |
| Naming violations | A non-conforming branch or tag is escalated as an SCM issue `severity:minor` + `nature:defect` + `naming-violation`; never renamed in place |
| Status accounting | Configuration status is read from the branch, PR, tag and issue graph and the dashboards over it — never written into this file |
| Releases | The Configuration Manager creates the SCM release on a Transition release baseline tagged by the Integrator; no release baseline, no release |

### Test configurations and stand-ins

A test configuration that needs an external service — a PostgreSQL 18 store or a directory — is satisfied by a stand-in in either of two forms: a service the pipeline provisions, or a process the test suite starts for the run on a loopback socket. Both conform, provided the adapter under test binds it over the wire and the suite asserts the bind and the response. An object that implements the adapter's own interface in process and replaces the adapter is not a stand-in: it leaves the adapter unexercised. A run states whether the assertion executed — a missing precondition fails the run; it never returns and reports success. CON-017 asks for a stand-in the team controls, not for a hosted service.

```plantuml
@startuml
title Portal — CI test configurations: the two conforming stand-in forms and the one non-conforming substitute

[*] --> REQ

state "A test configuration requires an external service\n(a directory, a PostgreSQL 18 store)" as REQ
REQ --> FORM

state "Which form does the stand-in take?" as FORM

state "CI service container\nprovisioned by the pipeline\n(PostgreSQL 18)" as SVC
state "Process the test suite starts itself\non a loopback socket for the run\n(a stand-in directory)" as LOOP
state "Object implementing the adapter's own interface\nin process — replaces the adapter" as SUB

FORM --> SVC : conforming
FORM --> LOOP : conforming
FORM --> SUB : non-conforming

state "The bind leaves the process over TCP;\nthe suite asserts the bind and the response" as BIND
SVC --> BIND
LOOP --> BIND
BIND --> RUN

state "The run states whether the assertion executed:\na missing precondition fails, never returns" as RUN
RUN --> [*]

SUB --> [*] : the adapter stays unexercised

note bottom of LOOP
  CON-017 asks for a stand-in the team controls, not for a hosted service.
  Either form satisfies it provided the adapter is exercised over the wire.
end note
note bottom of RUN
  A green run must mean the assertion ran (CI gate policy).
end note
@enduml
```

## Cross-phase invariants

- Only the Integrator writes `iteration/*` and `main`. No other role pushes there.
- `ready-for-review` is the Implementer -> Code Reviewer handoff label on a branch.
- Every baseline tag is created by the Integrator, on the merge commit of an APPROVED, CI-green iteration-close PR, never mid-iteration.
- A feature branch is based on its iteration workspace, never directly on `main`.
- The branch family is chosen by what the work retires: a risk (Elaboration mechanism), a use case (Elaboration increment or Construction feature).
- `chore/*` and `docs/BRANCHING_STRATEGY.md` changes are config-as-code and go direct to `main` without a PR.

## Configuration management outputs and ownership

```plantuml
@startuml
title Portal — configuration management outputs and who writes them

skinparam componentStyle rectangle

package "Configuration Manager" {
  component "docs/BRANCHING_STRATEGY.md\nbranching model, naming conventions,\nbaseline identification scheme" as BS
  component "SCM issue\nseverity:minor + nature:defect\n+ naming-violation" as SCMI
  component "SCM release\nTransition only" as REL
}

package "Integrator" {
  component "iteration/E<n>, iteration/C<n>" as ITER
  component "iteration-close PR\nAPPROVED + CI green" as CLOSE
  component "baseline tag\nbaseline-<phase>-<E|C|T><n>-v<x>" as TAG
}

package "Change Control Manager" {
  component "Change Request\ncr: state machine" as CR
}

BS ..> SCMI : defines the convention\nthe issue enforces
BS ..> ITER : names the workspaces
BS ..> CLOSE : names the approval chain
BS ..> TAG : publishes the scheme
TAG --> REL : the release is created\non the release baseline
CR ..> ITER : an approved CR authorises\nthe branch that carries it

note bottom of BS
  Committed direct to main via scm_commit_files —
  config-as-code, no PR, no review label.
end note
note bottom of REL
  No release baseline, no release.
end note
@enduml
```

## Configuration status

Configuration status — CI state, build results, tag existence, branch compliance, PR state — is read from the repository tools and the dashboards that query the branch, PR, tag and issue graph. It is never written into this file.
