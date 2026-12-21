- Phase: Construction
- Status: Draft — Construction iteration 1
- Milestone Target: Initial Operational Capability (IOC)
- Owner: Technical Writer
- Edition: covers the Construction iteration 1 build — UC-001 Clock In and Clock Out, UC-007 Search the Employee Directory, UC-009 Export Monthly Clocking CSV
- Audience: Employee (STK-004), HR Administrator (member of the HR AD group), Infrastructure (STK-003)

## Document Control
- Phase: Construction
- Status: Draft — Construction iteration 1
- Milestone Target: Initial Operational Capability (IOC)
- Owner: Technical Writer
- Edition: covers the Construction iteration 1 build — UC-001 Clock In and Clock Out, UC-007 Search the Employee Directory, UC-009 Export Monthly Clocking CSV
- Audience: Employee (STK-004), HR Administrator (member of the HR AD group), Infrastructure (STK-003)

## Overview
The Portal is Cuba Corp's internal website. It replaces the shared Excel clocking sheets, the mass e-mails and the outdated PDF phone list with one site reachable from the corporate browser on the internal network. 200 employees across 3 offices use it; HR Administrators use it to run the clocking month.

### What the portal does in this edition

```plantuml
@startuml
title Portal — what the two actors can do in this edition (UC-001, UC-007, UC-009)

left to right direction

actor "Employee\nSTK-004" as EMP
actor "HR Administrator\nmember of the HR AD group — NFR-005" as HR

rectangle "Portal — internal website, corporate network only (NFR-007)" as PORTAL {
  usecase "UC-001\nClock in or clock out\nand view your current month" as UC001
  usecase "UC-007\nSearch the employee directory\nand filter by worker category" as UC007
  usecase "UC-009\nExport the monthly\nclocking CSV" as UC009
  usecase "Sign in with your\ncorporate account (SS-01)" as SS01
}

EMP --> UC001
EMP --> UC007
HR --> UC001
HR --> UC007
HR --> UC009

UC001 ..> SS01 : <<include>>
UC007 ..> SS01 : <<include>>
UC009 ..> SS01 : <<include>>

note right of UC009
  HR Administrator only: the export control is shown
  to the HR AD group only, and the export is refused
  for every other account on the server side.
end note
note bottom of PORTAL
  This edition documents the three tasks the Construction
  iteration 1 build delivers. The news screens and the HR
  clocking oversight and correction screens arrive in
  later iterations and are documented in the edition
  that delivers them.
end note
@enduml
```

### What this edition covers, and what it does not

This edition describes the tasks the Construction iteration 1 build delivers: **clocking** (sign in, press the one button, read your own current-month history), **the employee directory** (search and filter) and **the monthly clocking CSV export** for HR.

The HR clocking oversight screen and the HR correction form are named in this edition where the clocking and export tasks lead to them, and their step-by-step procedures are documented in the edition that delivers them. The news screens are not in this build.

Capabilities that do not exist in the portal, and are therefore not documented here — each is absent by the stakeholder's declaration, not by omission: an employee edit form (change the value in Active Directory); a self-service clocking correction screen; an audit view screen (the audit is read from the database); a permission screen or role matrix; a news archive; a delete for a news item; any offline mode beyond the clocking retry; an employee with no personal data beyond corporate data.

### Who this documentation addresses

The portal has exactly two on-screen actors (NFR-009), and one more reader off-screen.

| Reader | Address on screen | Who it is | What you will use in this document |
|---|---|---|---|
| Employee (STK-004) | Employee | The 200 Cuba Corp employees across the 3 offices | Getting Started; the clocking task, the directory task; the FAQ |
| HR Administrator | HR Administrator | A member of the HR AD group | Everything the Employee uses, plus the monthly CSV export |
| Infrastructure (STK-003) | (not an on-screen actor) | The team that operates Active Directory, Keycloak and the Windows Server estate | Operations Guide — installation, configuration, routine operations |

No other actor exists. Access is decided by Active Directory group membership alone: a member of the HR AD group is an HR Administrator; everybody else is an Employee with read access to the directory plus their own clockings (NFR-005).

### Terminology

One word for one thing, throughout this document. Where a screen label and these terms differ, the screen label is quoted in double quotes ("Clock In").

| Term | Means | Not to be confused with |
|---|---|---|
| **clocking** | One recorded press: a clock-in or a clock-out | a shift, a timesheet, a leave day — the portal records clockings, not absences |
| **clocking day** | One employee's calendar date in Europe/Madrid, holding at most one clock-in and one clock-out | a 24-hour period across midnight — a clocking day never crosses midnight (CON-001) |
| **clock-in / clock-out** | The two kinds of clocking | "clock in" as a verb: use "press Clock In" |
| **Clocking card** | The card on the portal's first screen that holds the one clocking button and your history | the Clocking report screen (HR only) |
| **Clocking report** | The HR screen that lists every employee's clockings for a calendar month and offers "Export CSV" | the employee's own history |
| **directory** | The colleague list, read from Active Directory | the worker category, which the portal owns |
| **worker category** | One of four fixed values — Full-time, Part-time, Contractor, Intern | the news category (not in this edition); the AD group, which decides access |
| **HR Administrator** | A member of the HR AD group | a senior employee; a worker category |
| **Employee** | Everyone else who signs in | "user" — the portal has two actors, and "user" names neither |
| **calendar month** | The Madrid month, 00:00 on the first day to 23:59:59 on the last | a 4-week period, a payroll period |
| **Europe/Madrid** | The time zone all three offices are in; times on screen and in the CSV are local to it, stored times are UTC | — |
| **CSV** | The exported monthly clocking file, with exactly eight columns | the Excel clocking sheets, which stay on the shared drive as a read-only archive |
| **the portal** | This internal website | the corporate network it runs on |

**Two rules this document keeps, and asks you to keep when you quote it.**

- A worker category is one of exactly four values — **Full-time, Part-time, Contractor, Intern** — never abridged, never reordered, never extended. There is no fifth value.
- A blank field is **not** zero and **not** "unknown". An empty field in the directory means Active Directory holds no value for it; an empty `ClockOut` in the CSV means no clock-out was recorded for that day.

### How to read this document

Sections map to tasks, not to screens or to the software's internal parts. Each task section opens with a diagram of the flow, then the steps only where a diagram cannot carry them.

| You want to | Read |
|---|---|
| sign in for the first time | Getting Started |
| clock in or out, and see your month | User Guide — Clock in and clock out |
| find a colleague's phone or email | User Guide — Search the employee directory |
| export the month's clockings | User Guide — Export the monthly clocking CSV |
| install, configure or operate the portal | Operations Guide |
| get a quick answer to a common question | FAQ and Support |

## Getting Started
### Before you start

| You need | Why | Source |
|---|---|---|
| A corporate workstation on the internal network | the portal is reachable only from the corporate network (NFR-007) | your office |
| Current Chrome or Edge | the supported browsers (NFR-006) | your workstation |
| Your Active Directory username and password | sign-in is single sign-on against the corporate directory; the portal has no separate password (NFR-004) | your corporate account |
| The portal's address | published by Infrastructure on the internal network | ask Infrastructure |
| No training | the clocking card shows one button that matches your status (AC-004) | — |

### Sign in for the first time

```plantuml
@startuml
title Your first sign-in, and the two things that can go wrong

start
:Open current Chrome or Edge on a corporate workstation
(an internal-network machine — NFR-006, NFR-007);

:Go to the portal address published by Infrastructure;
note right
  Infrastructure publishes this address on the internal network.
  No project source fixes it — ask Infrastructure for it.
end note

:You are redirected to the corporate sign-in page (Keycloak, SS-01);

:Enter your corporate Active Directory username and password;
note right
  The portal keeps no separate password of its own.
  It never sees or stores your AD password.
end note

if (Did the sign-in succeed?) then (yes)
  :You land on the clocking card — the portal's first screen;
  :The sidebar shows your entries:
  Home · Clock In/Out · News · Directory
  plus, for the HR Administrator only:
  Worker categories · Publish news · Clocking report;
else (no)
  :You stay on the sign-in page — check your AD password
  or contact Infrastructure;
  stop
endif

:Choose a task from the sidebar, or press the one
Clock In / Clock Out button on the clocking card;
stop
@enduml
```

The clocking card is the first screen after sign-in. What it shows, and why, is one thing: the single button that matches your status today. If today's clocking is already complete, the card shows the completed day and no button.

### The screens in this edition

| Screen | Who sees it | What you do there | Documented in |
|---|---|---|---|
| Clocking card (Home) | Employee, HR Administrator | press the one clocking button; read your current month | Clock in and clock out |
| Directory | Employee, HR Administrator | search colleagues, filter by worker category | Search the employee directory |
| Clocking report | HR Administrator | see the month, export the CSV | Export the monthly clocking CSV |
| Session ended | anyone whose sign-in expired | sign in again | Session ended — below |
| No connection | anyone when the network or a backing service fails | try again | No connection — below |

### Your sidebar

The sidebar carries your entries. The HR Administrator entries appear below a role separator, and only for the HR AD group — if you do not see them, your account is not in the HR AD group.

| Sidebar entry | Opens | Visible to |
|---|---|---|
| Home | the clocking card | everyone |
| Clock In/Out | the clocking card | everyone |
| News | the news list — not in this build | everyone |
| Directory | the directory search | everyone |
| Worker categories | the directory with the category control — not in this build | HR Administrator |
| Publish news | the news form — not in this build | HR Administrator |
| Clocking report | the month's clockings and "Export CSV" | HR Administrator |

### Two things that can interrupt you

**Session ended.** Your sign-in expires after a period of inactivity. When it does, the page says so and offers "Sign in again". Nothing you had typed is submitted, and nothing is recorded. Sign in again and repeat the action. If you had just pressed the clocking button, read the notice on the clocking card: it tells you whether the press was recorded.

**No connection.** The portal needs the network — the directory and the news pages show a no-connection message and hold nothing on your machine; use "Try again" when the network is back. The one exception is the clocking button: a press made while the network is down is kept in your browser and retried for up to 5 minutes. That is documented in Clock in and clock out.

