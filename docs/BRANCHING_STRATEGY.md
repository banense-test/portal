# Branching Strategy — Employee Portal (Cuba Corp)

Owner: Configuration Manager | Scope: all phases (Inception, Elaboration, Construction, Transition) | Authority: RUP Ch.13 baseline and release management, IARI CM conventions, Development Case, `docs/CONTRIBUTING.md`, `docs/DEPLOYMENT_STRATEGY.md`.

This file holds the configuration item identification scheme, branch naming and workspace hierarchy, baseline tag identification scheme, release creation policy, and configuration management policies for Portal. It states conventions and policies only. Configuration status (CI results, PR review state, open CRs, existing tags and branches) is read live from SCM tools and dashboards, never written here.

## 1. Branch Topology and Workspace Hierarchy

```plantuml
@startuml
title Branch Topology and Workspace Hierarchy - Employee Portal (IARI CM Model)

skinparam componentStyle rectangle
skinparam packageStyle rectangle
skinparam ArrowColor #1B2733
skinparam component {
  BackgroundColor #FFFFFF
  BorderColor #145A82
}

package "Main Integration Line" as MainPkg {
  component "main\nProtected default branch\nIntegrator merges only\n(+ direct doc commits by doc owners)" as MAIN
}

package "Elaboration - Evolutionary Architectural Mechanism" as ElabPkg {
  component "iteration/E{n}\nn = 1-based Elaboration iteration\nCreated & written by Integrator only" as ITE
  component "feature/E{n}-RNNN[-mechanism]\nReal mechanism in src/ retiring risk RNNN\nBased on iteration/E{n}\nNo poc/* and no samples/poc/" as FTE
  component "Mechanism PR to iteration/E{n}\nCode Reviewer opens & reviews as production\nIntegrator merges APPROVED + CI-green" as PRE
  component "Iteration-close PR\niteration/E{n} to main\nSoftware Architect approves\nIntegrator merges at iteration end" as PCE
  component "Tag: baseline-elaboration-E{n}-v{x}\nOn merge commit of close PR\nCreated by Integrator only" as TGE
}

package "Construction - Use-Case Feature Branches" as ConsPkg {
  component "iteration/C{n}\nn = 1-based Construction iteration\nCreated & written by Integrator only" as ITC
  component "feature/C{n}-uc-NNN-subject\nUC realization (uc-NNN lowercase, kebab subject)\nBased on iteration/C{n}" as FTC
  component "Feature PR to iteration/C{n}\nCode Reviewer reviews\nready-for-review = Implementer handoff\nIntegrator merges APPROVED + CI-green" as PRC
  component "Iteration-close PR\niteration/C{n} to main\nSoftware Architect approves\nIntegrator merges at iteration end" as PCC
  component "Tag: baseline-construction-C{n}-v{x}\nOn merge commit of close PR\nCreated by Integrator only" as TGC
}

package "Transition - Hotfixes and Release Unit" as TransPkg {
  component "hotfix/T{n}-subject\nBranched from main\nExpress review" as HT
  component "Release baseline tag\nbaseline-transition-T{n}-v{x}\nTagged by Integrator on main merge commit" as TGT
  component "SCM Release (deployment unit)\nCreated by Configuration Manager\non existing release baseline tag\nNotes = Release Notes by Deployment Manager" as REL
}

package "Repository Documents - Direct to main (No PR)" as DocsPkg {
  component "docs/BRANCHING_STRATEGY.md\nOwner: Configuration Manager\nscm_commit_files to main" as DOC_BR
  component "docs/DEPLOYMENT_STRATEGY.md\nOwner: Deployment Manager\nscm_commit_files to main" as DOC_DEP
  component "docs/CONTRIBUTING.md\nOwner: Process Engineer\nscm_commit_files to main" as DOC_CON
}

package "Hosted SCM CI (.github/workflows/ci.yml, owner Integrator)" as CIPkg {
  component "CI Build + Test\nTriggers: push/PR on main, iteration/**,\nfeature/**, hotfix/**, chore/**" as CI
  component "Stand-ins & Ephemeral Test DB only\nTest OIDC issuer + test LDAP (CON-014)\nNo prod secrets/data, never deploys (CON-008)" as CISTAND
}

package "Non-Functional Maintenance Branches" as ChorePkg {
  component "chore/subject\nRepo maintenance / CI config\nPR to main, Integrator merges" as CHORE
}

MAIN --> ITE : Integrator branches at\nElaboration iteration start
FTE --> PRE : Implementer pushes;\nready-for-review label
PRE --> ITE : Integrator merges\n(Code Reviewer APPROVED)
ITE --> PCE : Integrator opens at\niteration close
PCE --> MAIN : Software Architect APPROVED\n+ CI green -> Integrator merges
MAIN --> TGE : Integrator tags merge commit\n(x starts at 1)

MAIN --> ITC : Integrator branches at\nConstruction iteration start
FTC --> PRC : Implementer pushes;\nready-for-review label
PRC --> ITC : Integrator merges\n(Code Reviewer APPROVED)
ITC --> PCC : Integrator opens at\niteration close
PCC --> MAIN : Software Architect APPROVED\n+ CI green -> Integrator merges
MAIN --> TGC : Integrator tags merge commit\n(x starts at 1)

MAIN --> HT : Hotfix branches from main
HT --> MAIN : Express review ->\nIntegrator merges
MAIN --> TGT : Integrator tags release baseline
TGT --> REL : Configuration Manager creates\nONLY if tag exists

DOC_BR --> MAIN : Direct commit (no PR)
DOC_DEP --> MAIN : Direct commit (no PR)
DOC_CON --> MAIN : Direct commit (no PR)
CHORE --> MAIN : PR + CI green ->\nIntegrator merges

ITE ..> CI : CI runs on push/PR
ITC ..> CI : CI runs on push/PR
FTE ..> CI
FTC ..> CI
HT ..> CI
MAIN ..> CI
CI --> CISTAND : Tests run exclusively against\nstand-ins (CON-014, CON-015)

note bottom of ElabPkg
  Risk retirement modes (Architect records decision):
  - analysis-only: Software Architect reasons feasibility, NO code branch.
  - single-mechanism: one feature/E{n}-RNNN[-mechanism] branch.
  - candidates: competing feature/E{n}-RNNN[-mechanism] branches;
    Architect selects winner; Integrator merges winner and
    closes loser PRs per recorded decision.
  Inception produces docs/config + build skeleton only:
  NO baseline-inception-* tag is ever created.
end note

note bottom of MainPkg
  Write access invariant:
  Only Integrator merges into main and writes iteration/*,
  EXCEPT owners of the three repository documents above
  committing their own file direct to main.
  Configuration Manager NEVER merges and NEVER tags.
end note
@enduml
```

## 2. Baseline Pedigree and Release State Machine

```plantuml
@startuml
title Baseline Pedigree and Release State Machine (Integrator Tags, Configuration Manager Releases)

skinparam state {
  BackgroundColor #FFFFFF
  BorderColor #145A82
  ArrowColor #1B2733
}

[*] --> IterationOpen

state "Iteration Workspace Open\niteration/E{n} or iteration/C{n}\n(or main for hotfix/T{n}-subject)" as IterationOpen {
  [*] --> WorkInProgress
  state "Feature / Mechanism Work\nfeature/E{n}-RNNN[-mechanism]\nfeature/C{n}-uc-NNN-subject\nhotfix/T{n}-subject" as WorkInProgress
  state "Handoff Labelled\nready-for-review (Implementer)" as Handoff
  state "Code Review\nCode Reviewer reviews PR\nbase = iteration/* (or main for hotfix)" as CodeReview
  state "Merged Into Integration Line\nIntegrator merges APPROVED + CI-green PR\ninto iteration/* (or main for hotfix)" as MergedIter

  WorkInProgress --> Handoff : Implementer pushes & labels
  Handoff --> CodeReview : Code Reviewer opens/reviews PR
  CodeReview --> WorkInProgress : Changes requested
  CodeReview --> MergedIter : APPROVED + CI green\nIntegrator merges
}

state "Iteration-Close PR Open\niteration/E{n} -> main or iteration/C{n} -> main\nOpened by Integrator at iteration close\nStays open during iteration (normal state)" as ClosePROpen

state "Close PR Approved and CI Green\nSoftware Architect APPROVED\nHosted CI build + test green (CON-008)" as ClosePRReady

state "Iteration Merge Commit on main\nIntegrator merges at iteration end\n(never mid-iteration)" as MergeCommit

state "Baseline Tag Created by Integrator\nbaseline-elaboration-E{n}-v{x}\nbaseline-construction-C{n}-v{x}\nbaseline-transition-T{n}-v{x}\nAnnotated tag on merge commit; x starts at 1" as BaselineTagged

state "Rollback / Re-baseline Required\nExplicit rollback decision recorded\nNew merge commit on main" as Rebaseline

state "Release Baseline Identified\nTransition release baseline tag exists\nbaseline-transition-T{n}-v{x}" as ReleaseBaseline

state "SCM Release Published (Deployment Unit)\nCreated by Configuration Manager\nscm_create_release on existing tag\nBody = Release Notes (Deployment Manager)\nPackage = dotnet publish net10.0 + SQL migration" as SCMRelease

state "Deployed and Operated by Infrastructure\nInternal Windows Server + PostgreSQL 18\nGate 1 -> Human validation -> Gate 2\nHandover at end of Transition (CON-016)" as Deployed

IterationOpen --> ClosePROpen : Integrator opens close PR\nat iteration close
ClosePROpen --> ClosePROpen : Iteration work continues\n(open close PR is NOT a defect)
ClosePROpen --> ClosePRReady : Software Architect approves\n+ CI green
ClosePRReady --> MergeCommit : Integrator merges at\niteration end
MergeCommit --> BaselineTagged : Integrator writes tag\non merge commit

BaselineTagged --> Rebaseline : Explicit rollback only\n(never overwrite tag)
Rebaseline --> ClosePROpen : Corrective change via CR\nand new iteration-close PR
BaselineTagged --> BaselineTagged : Re-baseline after rollback:\nIntegrator tags v{x+1} on new merge commit

BaselineTagged --> ReleaseBaseline : Phase = transition\nand tag matches baseline-transition-T{n}-v{x}
ReleaseBaseline --> SCMRelease : Configuration Manager verifies\ntag exists (scm_list_tags) and creates release
SCMRelease --> Deployed : Infrastructure deploys tagged package\n(CI never deploys, CON-008, CON-016)

note right of ClosePROpen
  Configuration Manager policy:
  - NEVER files "baseline blocked" or "not merged" issues
    for an open iteration-close PR.
  - Reads review/CI/tag state only to report status
    from tools, never writes status into this file.
  - NEVER merges a PR and NEVER creates a baseline tag.
end note

note right of BaselineTagged
  Tag naming grammar:
  baseline-<phase>-<E|C|T><n>-v<x>
  phase in {elaboration, construction, transition}
  letter matches phase (E, C, T)
  n = 1-based iteration number in that phase
  x = 1 on first baseline of that iteration;
      increments only on re-baseline after rollback.
  Inception has NO baseline tag.
end note

note right of SCMRelease
  No release baseline tag -> NO SCM release.
  Configuration Manager never tags to unblock a release.
  Release Notes are written by Deployment Manager;
  Configuration Manager only publishes the SCM release.
end note
@enduml
```

## 3. Configuration Items and Identification Scheme

Every configuration item (CI) is identified by its repository path plus an immutable Git commit SHA, and for released or iteration-closed configurations by the baseline tag naming that commit. Element identifiers from upstream artifacts (`UC-NNN`, `RNNN`, `COMP-NNN`, `FR-NNN`, `CON-NNN`) name what a branch or change realizes; they never replace the commit SHA as the configuration identifier.

| CI Class | Repository Paths | Owner / Writer Rule | Identification and Versioning |
|---|---|---|---|
| Product source | `src/` (`Portal.Web`, `Portal.Application`, `Portal.Infrastructure` per SAD Implementation View; `net10.0`, CON-001) | Implementer on `feature/*` / `hotfix/*`; Integrator merges into `iteration/*` and `main` | Commit SHA on `main`; baselined by `baseline-<phase>-<E\|C\|T><n>-v<x>` |
| Test source | `tests/` (`Portal.UnitTests`, `Portal.IntegrationTests` per SAD; smoke skeleton evolves to these) | Pushed ONLY by Implementer; test roles design/run/judge tests and push no code | Same commit SHA and baseline tag as the source it verifies |
| Build and CI configuration | `Portal.sln`, `Directory.Build.props`, `.github/workflows/ci.yml`, `.editorconfig` | `.github/workflows/` and solution sync: Integrator; `.editorconfig`: Software Architect (committed via Integrator per SAD) | Commit SHA; CI must be green on the exact merge commit tagged |
| Runtime configuration template | `src/Portal.Web/appsettings.json` and config templates | Implementer maintains placeholders only; Infrastructure inserts real values at deployment (CON-014) | Placeholder-only commit SHA in repo; real secrets/endpoints NEVER committed |
| Database schema migrations | EF Core migrations and generated idempotent SQL script under `src/Portal.Infrastructure` / release package | Implementer authors migrations; Integrator packages SQL script; Infrastructure applies to DB | Versioned with source commit SHA; additive/backward-compatible per `docs/DEPLOYMENT_STRATEGY.md` |
| Mandatory UI reference | `docs/inputs/employee-portal-design.html` (CON-019) | Declared project input — never edited by agent roles | Commit SHA of declared input; changes only via stakeholder-approved CR |
| Repository governance documents | `docs/BRANCHING_STRATEGY.md` (Configuration Manager), `docs/DEPLOYMENT_STRATEGY.md` (Deployment Manager), `docs/CONTRIBUTING.md` (Process Engineer) | Owning role commits its own file DIRECT to `main` via `scm_commit_files` — never via PR, never via `upsert_artifact` | Commit SHA on `main`; included in the next baseline merge commit |
| RUP process artifacts | `docs/artifacts/**` | Written ONLY via `upsert_artifact` by the owning role — never via `scm_commit_files` | Commit SHA on `main` captured by the iteration-close merge commit |
| Baseline tag | Git tag `baseline-<phase>-<E\|C\|T><n>-v<x>` | Created ONLY by Integrator on the merge commit of an APPROVED, CI-green iteration-close PR | Tag name + target merge commit SHA; immutable once created |
| SCM release (deployment unit) | SCM release record on `baseline-transition-T<n>-v<x>` | Created ONLY by Configuration Manager in Transition, on an existing Integrator tag | Release tag + Release Notes (Deployment Manager) + attached `dotnet publish` archive and SQL migration script |

## 4. Branch Naming Conventions

Branch names are lowercase except the phase letter `E`, `C`, `T` and the risk/use-case identifier casing shown below. `<subject>` and `<mechanism>` are short kebab-case slugs (`[a-z0-9]+(-[a-z0-9]+)*`) with no spaces, underscores, or trailing hyphens.

| Pattern | Phase | Base Branch | Target of PR | Purpose and Rules |
|---|---|---|---|---|
| `iteration/E<n>` | Elaboration | `main` (branched by Integrator) | `main` (at iteration close) | Integration workspace for Elaboration iteration `n` (1-based). Written and merged ONLY by Integrator. |
| `feature/E<n>-<risk-id>[-<mechanism>]` | Elaboration | `iteration/E<n>` | `iteration/E<n>` | Evolutionary architectural mechanism retiring risk `<risk-id>` (`RNNN`, e.g. `feature/E1-R001-ldap-projection`). Real production code in `src/`, reviewed as production. |
| `iteration/C<n>` | Construction | `main` (branched by Integrator) | `main` (at iteration close) | Integration workspace for Construction iteration `n` (1-based). Written and merged ONLY by Integrator. |
| `feature/C<n>-<uc-id>-<subject>` | Construction | `iteration/C<n>` | `iteration/C<n>` | Use-case realization, e.g. `feature/C1-uc-001-clock-in-out` (`<uc-id>` is lowercase `uc-NNN` matching `UC-NNN`). One UC or cohesive UC slice per branch. |
| `hotfix/T<n>-<subject>` | Transition | `main` | `main` | Express-review production fix in Transition iteration `n`, e.g. `hotfix/T1-csv-timezone-offset`. Merged to `main` by Integrator. |
| `chore/<subject>` | Any | `main` | `main` | Non-functional repository maintenance (CI workflow config, `.gitignore`, build scripts), e.g. `chore/ci-publish-packaging`. PR to `main`, CI green, Integrator merges. |

Prohibited branch and directory conventions:
- **No `poc/*` branches and no `samples/poc/` directory.** Elaboration architecture is evolutionary: mechanisms live in `src/` on `feature/E<n>-<risk-id>[-<mechanism>]` and become the Construction baseline. `analysis-only` risk retirement produces no code branch.
- **No `baseline-inception-*` tags and no Inception release tags.** Inception delivers documentation, configuration and the build/CI skeleton only; architecture is not yet stable.
- **No personal, ad-hoc or un-prefixed branches** (`fix-stuff`, `john-login`, `dev`, `temp`, `v1.2-final`, etc.). Allowed top-level prefixes are exactly `feature/`, `iteration/`, `hotfix/`, `chore/`.
- **No `release/*` branches.** Release baselines are tags on `main` merge commits (`baseline-transition-T<n>-v<x>`), not long-lived release branches.

## 5. Canonical Branching Model per Phase

### Inception (current phase)
- Documentation, configuration and build-environment skeleton only — no production use-case implementation (Development Case §4, Iteration Plan).
- Repository governance documents (`docs/BRANCHING_STRATEGY.md`, `docs/DEPLOYMENT_STRATEGY.md`, `docs/CONTRIBUTING.md`) are committed DIRECT to `main` by their owning roles via `scm_commit_files`. No PR and no review label is opened for them.
- Build/CI setup and non-functional maintenance use `chore/<subject>` branches with a PR to `main` merged by the Integrator when CI is green.
- The Integrator's iteration-close integration into `main` closes the iteration; **no baseline tag is created in Inception**.

### Elaboration — evolutionary architectural mechanism
1. Integrator creates `iteration/E<n>` from `main` at iteration start and is its sole writer/merger.
2. Software Architect records each technical risk's retirement mode as a process fact: `analysis-only` (reasoning only, no branch), `single-mechanism`, or `candidates`.
3. For `single-mechanism` or `candidates`, Implementer builds the real mechanism in `src/` on `feature/E<n>-<risk-id>[-<mechanism>]` based on `iteration/E<n>` and labels the branch `ready-for-review` when handing off.
4. Code Reviewer opens and reviews the mechanism PR (base `iteration/E<n>`) as production code. Integrator merges only APPROVED, CI-green PRs into `iteration/E<n>`.
5. For `candidates`, Software Architect selects the winner; Integrator merges the winner and closes the losing PRs per the recorded Architect decision.
6. At iteration close, Integrator opens `iteration/E<n> → main`. Once Software Architect approves it and hosted CI is green, Integrator merges it **at the iteration's end** and tags `baseline-elaboration-E<n>-v<x>` on the merge commit.
7. Human validation feedback from Infrastructure with HR against real Keycloak/AD (CON-014) arrives before Elaboration closes and enters through Change Requests approved by the Change Control Manager — never as unreviewed direct commits to `main`.

### Construction — use-case feature branches
1. Integrator creates `iteration/C<n>` from `main` at iteration start and is its sole writer/merger.
2. Implementer realizes declared use cases (`UC-001`–`UC-012`) on `feature/C<n>-<uc-id>-<subject>` based on `iteration/C<n>` and applies `ready-for-review` at handoff.
3. Code Reviewer reviews each feature PR (base `iteration/C<n>`); Integrator merges APPROVED, CI-green PRs into `iteration/C<n>`.
4. At iteration close, Integrator opens `iteration/C<n> → main`. Once Software Architect approves it and hosted CI is green, Integrator merges it **at the iteration's end** and tags `baseline-construction-C<n>-v<x>` on the merge commit.

### Transition — hotfixes, release baselines and SCM releases
1. Hotfixes branch from `main` as `hotfix/T<n>-<subject>`, receive express Code Reviewer review, and are merged to `main` by Integrator when APPROVED and CI-green.
2. At Transition iteration close (or release candidate close), Integrator opens the iteration-close PR to `main`; once Software Architect approves it and CI is green, Integrator merges it at iteration end and tags `baseline-transition-T<n>-v<x>` on the merge commit.
3. **Configuration Manager creates the SCM release** (the deployment unit of the iteration) with `scm_create_release` on that existing `baseline-transition-T<n>-v<x>` tag, using the Release Notes written by Deployment Manager as the release body.
4. **No release baseline tag, no release.** Configuration Manager verifies the tag exists via `scm_list_tags` before calling `scm_create_release` and never creates a tag to unblock a release.
5. The deployable payload associated with the release is the versioned `dotnet publish src/Portal.Web -c Release` (`net10.0`) archive plus the idempotent SQL migration script and placeholder configuration template, produced by CI packaging (Integrator's workflow) and handed to Infrastructure per `docs/DEPLOYMENT_STRATEGY.md`. CI never deploys and never holds production secrets or data (CON-008); Infrastructure deploys and operates production (CON-016).

## 6. Baseline Identification Scheme

Canonical tag grammar:

```text
baseline-<phase>-<E|C|T><n>-v<x>
```

| Token | Allowed Values | Rule |
|---|---|---|
| `<phase>` | `elaboration`, `construction`, `transition` | Lowercase full phase name. `inception` is never used. |
| `<E\|C\|T>` | `E` for `elaboration`, `C` for `construction`, `T` for `transition` | Uppercase phase initial; must match `<phase>`. |
| `<n>` | Positive integer `1, 2, 3, …` | 1-based iteration number **within that phase** (e.g. first Elaboration iteration is `E1`, first Construction iteration is `C1`, Transition iteration is `T1`). No zero-padding (`E01` is invalid). |
| `<x>` | Positive integer starting at `1` | Baseline version for that `(phase, n)`. Starts at `1`; increments to `2, 3, …` **only** on an explicit re-baseline after a rollback, on a new merge commit. Never incremented for cosmetic re-tagging. |

Valid examples: `baseline-elaboration-E1-v1`, `baseline-elaboration-E2-v1`, `baseline-construction-C1-v1`, `baseline-construction-C2-v2` (only after rollback and re-baseline of C2), `baseline-transition-T1-v1`.

Invalid examples: `v1.0`, `v1.2-final`, `baseline-inception-I1-v1`, `baseline-elaboration-C1-v1` (letter/phase mismatch), `baseline-construction-C01-v1` (zero-padded `n`), `baseline-construction-C1-v0` (`x` must start at 1).

Baseline pedigree invariants:
- A baseline tag names **exactly one merge commit on `main`** produced by merging an **APPROVED** (Software Architect approval on the iteration-close PR) and **CI-green** iteration-close PR.
- Baselines are created **only at iteration close, never mid-iteration**, and only by the **Integrator**.
- Existing baseline tags are **immutable**: never deleted, moved, or force-overwritten. A rollback is followed by a corrective merge and a new tag with `x+1`.
- Every baseline demonstrates the use cases allocated to that iteration in the Iteration Plan (`UC-001`–`UC-012` allocation); the approval chain behind it is Code Reviewer per feature/mechanism PR and Software Architect per iteration-close PR.

## 7. Cross-Phase Invariants and CM Policies

### Write and merge authority
- **Only the Integrator** merges PRs into `iteration/*` and `main` and pushes to `iteration/*` branches. The single exception is direct `main` commits of the three repository governance documents by their respective owners (`docs/BRANCHING_STRATEGY.md` → Configuration Manager, `docs/DEPLOYMENT_STRATEGY.md` → Deployment Manager, `docs/CONTRIBUTING.md` → Process Engineer).
- **Configuration Manager never merges and never tags.** Configuration Manager commits only `docs/BRANCHING_STRATEGY.md` direct to `main`, files naming-violation issues, and creates Transition SCM releases on existing Integrator tags.
- **`ready-for-review`** is the Implementer → Code Reviewer handoff label on a branch. It signals readiness for review, not approval to merge.
- **Approval chain:** Code Reviewer approves feature/mechanism/hotfix PRs; Software Architect approves iteration-close PRs (`iteration/* → main`); Integrator verifies APPROVED + CI-green state and merges.

### CI and test boundary (CON-008, CON-014, CON-015)
- Hosted SCM CI (`.github/workflows/ci.yml`, owner Integrator) runs restore, Release build and automated tests on push and PR for `main`, `iteration/**`, `feature/**`, `hotfix/**`, `chore/**`.
- CI runs exclusively against team-controlled stand-ins (test OIDC issuer, test LDAP directory with 3-office fixtures including empty job title/extension per R001, HR and non-HR users per NFR-005) and ephemeral PostgreSQL 18 test databases. CI never connects to real Keycloak or real AD.
- CI holds no production data or credentials and has no deployment step. Packaging (`dotnet publish` + SQL migration script upload on tagged baselines) is added by Integrator after green build/test and never deploys.
- Test code under `tests/` is pushed only by Implementer.

### Change control boundary (CCM owns CRs)
- Change Control Manager (CCM) owns the Change Request state machine (`cr:new`, `cr:logged`, `cr:approved`, `cr:complete`, etc.), `priority:*` assignment, `assigned:<role-kebab>` labels, and CCB decisions per `docs/CONTRIBUTING.md`.
- Configuration Manager **never triages CRs**, never assigns `priority:*`, never approves CRs, and never evaluates change impact. Configuration Manager consumes CCM-approved outcomes through the branches and PRs authorized for execution.
- Changes to baselined scope, requirements, design, code or configuration enter through a CR approved by CCM (`change-request` + `cr:approved` + `assigned:<role>`). Only the role named in `assigned:` executes it.

### Naming-violation escalation
- Configuration Manager sweeps branches and labels (including `scm_list_branches_with_label` for `ready-for-review`) and checks branch and tag names against Sections 4 and 6.
- Every non-conforming branch or tag yields an SCM issue via `scm_create_issue` with labels **`severity:minor`**, **`nature:defect`**, **`naming-violation`**. The issue body names the offending branch/tag, the violated pattern from this file, and the expected pattern.
- Configuration Manager **never auto-renames or deletes** branches or tags and never merges a non-conforming branch. Remediation is executed by the responsible role under CCM triage.
- Configuration Manager also monitors open `severity:blocker` issues affecting build or integration configuration and reports their live state from tools.

### Status accounting — read from tools, never written to documents
- Configuration status is queried live from SCM tools and surfaced on dashboards (Grafana/Metabase) that query the branch/PR/tag/issue graph directly:
  - `scm_get_build_status` — CI run id, conclusion, commit SHA, branch (pipeline `.github/workflows/ci.yml`).
  - `scm_list_pull_requests` and PR diff/review data — open/merged PRs, base/head branches, review verdicts.
  - `scm_list_tags` and branch listing — existing baseline tags and active branches.
  - `scm_list_issues` — CR labels (`cr:*`, `severity:*`, `nature:*`) and `naming-violation` issues.
- **An open iteration-close PR during an iteration is normal.** Configuration Manager never files "baseline blocked", "not merged", or "missing baseline" issues because an iteration-close PR is still open or unmerged; the Integrator merges it at iteration end.
- Configuration Manager never upserts status reports, CM plans, or audit findings as RUP artifacts, and never embeds CI run ids, build results, PR states, or blob SHAs in this file.

## 8. Configuration Items, Identification and Status Query Graph

```plantuml
@startuml
title Configuration Items, Identification and Status Query Graph (Audit Without Status Documents)

skinparam componentStyle rectangle
skinparam packageStyle rectangle
skinparam ArrowColor #1B2733

package "Configuration Items in SCM Repository (portal)" as RepoCIs {
  component "CI-SRC: Product Source\nsrc/Portal.Web, src/Portal.Application,\nsrc/Portal.Infrastructure (net10.0)\nIdentified by: commit SHA on main / baseline tag" as CISRC
  component "CI-TST: Test Source\ntests/Portal.UnitTests, tests/Portal.IntegrationTests\nPushed ONLY by Implementer\nIdentified by: commit SHA on same baseline" as CITST
  component "CI-BLD: Build & CI Config\nPortal.sln, .github/workflows/ci.yml,\n.editorconfig, Directory.Build.props\nOwner: Integrator (workflow) / Architect (.editorconfig)" as CIBLD
  component "CI-CFG: Runtime Config Template\nsrc/Portal.Web/appsettings.json\nPlaceholder OIDC/LDAP values ONLY (CON-014)\nReal values inserted by Infrastructure at deploy" as CICFG
  component "CI-UI: Mandatory UI Reference\ndocs/inputs/employee-portal-design.html\nDeclared input (CON-019), never modified by agents" as CIUI
  component "CI-DOC: Repository Governance Docs\ndocs/BRANCHING_STRATEGY.md (CM)\ndocs/DEPLOYMENT_STRATEGY.md (DM)\ndocs/CONTRIBUTING.md (PE)\nDirect commit to main, no PR" as CIDOC
  component "CI-ART: RUP Artifacts\ndocs/artifacts/** (written ONLY via upsert_artifact)\nNever written via scm_commit_files" as CIART
}

package "Baseline and Release Identifiers" as BaselineIDs {
  component "Baseline Tag\nbaseline-<phase>-<E|C|T><n>-v<x>\nPoints to ONE merge commit on main\nAuthor: Integrator" as BTAG
  component "SCM Release\nTag = baseline-transition-T<n>-v<x>\nNotes = Release Notes (Deployment Manager)\nAuthor: Configuration Manager (Transition only)" as SREL
}

package "Live Status Sources (Read via scm_* Tools — Never Copied Into Docs)" as LiveSources {
  component "scm_get_build_status\nCI run id, conclusion, commit SHA, branch\nPipeline: .github/workflows/ci.yml" as QCI
  component "scm_list_pull_requests / diff\nPR state, base/head, review verdicts" as QPR
  component "scm_list_tags / scm_list_branches_with_label\nExisting baseline tags, ready-for-review branches" as QTAG
  component "scm_list_issues\nCR labels (cr:*, severity:*, nature:*),\nnaming-violation issues" as QISS
}

package "Naming-Violation Escalation Path (Configuration Manager)" as EscPath {
  component "Detect Non-Conforming Branch\nOutside feature/, iteration/, hotfix/, chore/\nor malformed E/C/T pattern" as DETECT
  component "File SCM Issue (never auto-rename)\nLabels: severity:minor, nature:defect,\nnaming-violation\nBody cites branch name + expected pattern" as ESCISS
  component "Change Control Manager Triage\nOwns CR state machine and priority\nConfiguration Manager never triages CRs" as CCMT
}

CISRC --> BTAG : Included in baseline\nat merge commit
CITST --> BTAG : Included in baseline\nat merge commit
CIBLD --> BTAG : CI green on merge commit\nbefore tag
CICFG --> BTAG : Placeholders only in tag
CIUI --> BTAG : Unchanged declared input
CIDOC --> BTAG : Doc commits on main\nprecede close merge
CIART --> BTAG : Artifact versions at\nclose merge commit

BTAG --> SREL : Transition release baseline only\n(Configuration Manager creates release)

QCI ..> BTAG : Verifies CI-green claim\nby run id, never prose state
QPR ..> BTAG : Verifies APPROVED close PR\nand merge commit
QTAG ..> BTAG : Verifies tag existence\nbefore any release
QISS ..> ESCISS : Dashboards query issue\ngraph directly

DETECT --> ESCISS : severity:minor +\nnature:defect + naming-violation
ESCISS --> CCMT : CCM applies CR labels;\nCM does not set priority:*

note bottom of LiveSources
  Status accounting rule:
  Configuration status (CI result, PR review state, open CRs,
  tag list, branch list) is ALWAYS read live from these tools
  or dashboards querying them. It is NEVER written into
  docs/BRANCHING_STRATEGY.md or any status report artifact.
end note
@enduml
```
