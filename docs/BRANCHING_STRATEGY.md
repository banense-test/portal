# Portal — Branching Strategy

This file is the authoritative statement of the branching model, the naming conventions and the baseline identification scheme for Portal. It is configuration-as-code, owned by the Configuration Manager, committed direct to `main`. Conventions and policies only — configuration status (CI state, build result, tag existence) is read from the repository tools.

Where this file and `docs/CONTRIBUTING.md` could differ, `docs/CONTRIBUTING.md` holds on how a change is requested, labelled and reviewed; this file holds on branching, branch naming and baseline identification.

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
component "feature/C1-uc001-clocking\nConstruction feature" as FC1
component "hotfix/T1-subject\nTransition hotfix" as HF
component "chore/subject\nrepo maintenance (config-as-code)" as CHORE

MAIN <-- IE1 : merged at iteration close
MAIN <-- IC1 : merged at iteration close
IE1 <-- FE1 : merged once APPROVED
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
end note
@enduml
```

## Branch naming conventions

| Branch | Pattern | Base | Purpose |
|---|---|---|---|
| Elaboration mechanism | `feature/E{n}-{risk-id}[-{mechanism}]` | `iteration/E{n}` | Evolutionary architectural mechanism; production code in `src/`; integrated like a feature |
| Construction feature | `feature/C{n}-{uc-id}-{subject}` | `iteration/C{n}` | Use-case realization on one or more `UC-NNN` |
| Elaboration workspace | `iteration/E{n}` | `main` | Integration workspace for Elaboration iteration n |
| Construction workspace | `iteration/C{n}` | `main` | Integration workspace for Construction iteration n |
| Transition hotfix | `hotfix/T{n}-{subject}` | `main` | Express-review hotfix |
| Repository maintenance | `chore/{subject}` | `main` | Config-as-code changes: `docs/BRANCHING_STRATEGY.md`, CI workflow files, repository configuration |

A branch whose name does not match its pattern is surfaced as an SCM issue carrying `severity:minor` + `nature:defect` + `naming-violation`. The branch is never renamed in place.

## Baseline identification scheme

One baseline per iteration close, never mid-iteration. The tag name states the phase and the iteration it closes:

`baseline-<phase>-<E|C|T><n>-v<x>`

| Segment | Values | Meaning |
|---|---|---|
| `phase` | `elaboration` \| `construction` \| `transition` | The phase whose iteration the baseline closes |
| letter | `E` \| `C` \| `T` | Phase letter, matching `phase` |
| `n` | integer, 1..n | The iteration number within that phase |
| `x` | integer, starts at `1` | Patch version; increments only on a re-baseline after an explicit rollback |

Examples: `baseline-elaboration-E1-v1`, `baseline-construction-C1-v1`, `baseline-transition-T1-v1`. No baseline is tagged in Inception — the architecture is not stable.

### Baseline pedigree

A baseline names exactly one merge commit of an APPROVED, CI-green iteration-close PR.

```plantuml
@startuml
title Portal — baseline pedigree: iteration work to a tagged baseline

[*] --> ITERATION_OPEN : baseline of the prior iteration,
iteration/E<n> or iteration/C<n> opened from main
ITERATION_OPEN --> WORK_MERGED : Integrator merges an APPROVED
feature PR into iteration/<phase><n>
WORK_MERGED --> CLOSE_PR_OPEN : Integrator opens
iteration/<phase><n> -> main
CLOSE_PR_OPEN --> ARCHITECT_APPROVED : Software Architect approves
the iteration-close PR
ARCHITECT_APPROVED --> CI_GREEN : iteration-close PR
CI green
CI_GREEN --> MERGED : Integrator merges at
the iteration's end
MERGED --> TAGGED : Integrator tags
baseline-<phase>-<E|C|T><n>-v<x>
on the merge commit
TAGGED --> RELEASED : Transition — Configuration Manager
creates the SCM release on it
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

## Approval chain and merge rules

| Merge | Who approves | Who merges | Condition |
|---|---|---|---|
| `feature/*` -> `iteration/{E,C}<n>` | Code Reviewer, per feature | Integrator | Code Reviewer has reviewed the feature PR |
| `iteration/{E,C}<n>` -> `main` | Software Architect, per iteration | Integrator | Iteration-close PR APPROVED and CI green; merged at the iteration's end |
| `hotfix/T<n>-*` -> `main` | Code Reviewer, express review | Integrator | Express review complete |
| `chore/*` -> `main` | none | Author role | Config-as-code; direct commit, no PR |

The baseline tag is written by the Integrator on the merge commit only. The Configuration Manager publishes the scheme and reports configuration status against it; it does not merge, tag or authorize a merge.

## Per-phase branching model

**Inception — documentation and configuration only.** No product code branch exists. Changes to `docs/BRANCHING_STRATEGY.md` are `chore/` config-as-code commits direct to `main`. No baseline is tagged.

**Elaboration — evolutionary architectural mechanism, mirroring Construction.** The architectural prototype becomes the Construction baseline, not throwaway sample code. A technical risk is retired by analysis (the Software Architect records the decision) or by building the real mechanism in `src/` on `feature/E{n}-{risk-id}[-{mechanism}]` based on `iteration/E{n}`. The Software Architect records the decision as a process fact (`analysis-only` | `single-mechanism` | `candidates`). The Code Reviewer opens and reviews each mechanism PR as production; the Integrator merges the APPROVED mechanism into `iteration/E{n}`. For competing `candidates` the Architect selects the winner and the Integrator closes the loser's PR per the recorded decision. At each iteration's close the Integrator opens `iteration/E{n} -> main`; once the Software Architect approves it, the Integrator merges it at the iteration's end and tags `baseline-elaboration-E{n}-v<x>`. There is no `samples/poc/` and no ephemeral `poc/*` branch.

**Construction — feature branches.** Use-case realizations on `feature/C{n}-{uc-id}-{subject}` based on `iteration/C{n}`; the Code Reviewer reviews, the Integrator merges APPROVED into `iteration/C{n}` and opens `iteration/C{n} -> main` at each iteration's close; once the Software Architect approves it, the Integrator merges it at the iteration's end and tags `baseline-construction-C{n}-v<x>`.

**Transition — hotfixes and the release.** `hotfix/T{n}-{subject}` from `main`, express review; the Integrator merges to `main` and tags `baseline-transition-T{n}-v<x>`. The Configuration Manager creates the SCM release on that release baseline, with the Release Notes the Deployment Manager wrote. No release baseline, no release.

## Cross-phase invariants

- Only the Integrator writes `iteration/*` and `main`. No other role pushes there.
- `ready-for-review` is the Implementer -> Code Reviewer handoff label on a branch.
- Every baseline tag is created by the Integrator, on the merge commit of an APPROVED, CI-green iteration-close PR, never mid-iteration.
- A feature branch is based on its iteration workspace, never directly on `main`.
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

BS ..> SCMI : defines the convention
the issue enforces
BS ..> ITER : names the workspaces
BS ..> CLOSE : names the approval chain
BS ..> TAG : publishes the scheme
TAG --> REL : the release is created
on the release baseline
CR ..> ITER : an approved CR authorises
the branch that carries it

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
