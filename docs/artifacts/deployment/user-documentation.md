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

## User Guide
Every task below is a task an actor performs, not a screen the software has. Each opens with the flow, then the points a diagram cannot carry.

**One thing to know before any task.** The portal is reachable only from the corporate network (NFR-007). It keeps nothing on your computer while you work: what you see is read from the portal each time you open it. The single exception is the clocking button, described under Clock in and clock out.

### Clock in and clock out

**Who:** Employee, HR Administrator. **Use case:** UC-001 (FR-001).

```plantuml
@startuml
title UC-001 — Clock in or clock out, and view your current month

start
:Sign in with your corporate account\n(SS-01 — you are returned to the portal automatically);
:Open the portal — the clocking card is the first screen;

if (Does today already have both a clock-in and a clock-out?) then (yes)
  :The card shows today's day as complete —
  there is no button to press;
  stop
else (no)
  :The card shows ONE button —\nClock In, or Clock Out,\nmatching your current status;
endif

:Press the button;
:Your browser stamps the moment of the press\nand a one-time key for this press;

if (Does the server answer within a moment?) then (yes)
  if (Was the press accepted?) then (yes — 200)
    :The card shows the recorded time\nin Madrid local time;
    :The confirmation states your clocking was recorded;
  else (refused — 4xx)
    if (Was the reason a clocking rule?) then (yes — 409)
      :The card shows the server's reason once\n(a complete pair already exists today,\nor there is no open clock-in to close);
    else (no — session ended)
      :The card says your session ended\nand the clocking was not recorded;
      :Sign in again — nothing was retried;
    endif
  endif
else (no — network down, or the server failed)
  :The page keeps your press in this browser\nand retries it for up to 5 minutes;
  note right
    The time recorded is the time you pressed,
    not the time the retry arrived.
    Pressing again is safe: one press is
    recorded once.
  end note
  if (Did the press reach the server within 5 minutes?) then (yes)
    :The card shows the recorded time —
    the time you pressed;
  else (no)
    :The page stops retrying and tells you\nto report the clocking to HR;
    :You ask HR to correct the day (HR action);
  endif
endif

:Open your history for the current month;
:The history lists your own clockings for this month,\ntimes in Madrid local time;
stop
@enduml
```

**The one button.** The card shows exactly one button — "Clock In" when you have no clock-in today, "Clock Out" when you have a clock-in and no clock-out. There is nothing to choose and nothing to configure. If today is already complete, the card shows the completed day and no button: a second pair on one day is not allowed (CON-001), and the portal will not offer it.

**One pair per day.** A clocking day is one calendar date in Europe/Madrid. A clocking pair never crosses midnight: a clock-in at 23:58 belongs to that date, and a clock-out after midnight belongs to the next date. A day whose clock-out you never pressed stays open — it does not carry into the next day (CON-001).

**Press once. Pressing again is safe.** Each press carries a one-time key. If the network drops or the server fails, the page keeps your press in this browser and retries it for up to 5 minutes — with the time you pressed, not the time the retry arrives. If you press again, or a retry arrives twice, one clocking is recorded and the second is ignored (AC-005).

**What the card can tell you after a press.**

| The card says | What happened | What you do |
|---|---|---|
| The recorded time, in Madrid local time | the clocking is recorded | nothing — it is saved |
| The recorded time, after a short delay | the network was down; the press was held and then arrived; the time shown is the time you pressed | nothing — it is saved |
| A rule refusal — "a complete pair already exists today" or "there is no open clock-in to close" | the press was refused; nothing was recorded | read your history; if the day is wrong, ask HR |
| "Your session ended. Sign in again — the clocking was not recorded." | your sign-in had expired; the press was refused and nothing was recorded | sign in again; press the button again |
| "Report this clocking to HR" | 5 minutes passed and the press never reached the server | ask HR to correct the day (CON-002) |

A refused press is **never** something to report to HR: the portal answered it, and nothing was recorded. Only the message that tells you to report the clocking to HR means HR has to act.

**If you forgot to clock out.** Ask HR. Only HR corrects or inserts a clocking; there is no self-service correction screen for employees (CON-002). The day stays incomplete until HR corrects it — and when HR does, the corrected day shows in your history and exports with `Corrected` = `Y`.

**Your current month.** The clocking card lists your own clockings for the current calendar month in Madrid local time, including any correction HR has made. You see your own history and no other employee's.

### Search the employee directory

**Who:** Employee, HR Administrator. **Use case:** UC-007 (FR-007).

```plantuml
@startuml
title UC-007 — Find a colleague in the directory

start
:Open the portal and choose Directory in the sidebar;
:Type a name — or choose a department or an office\n(any one of the three, or several together);
if (Do you also want only one worker category?) then (yes)
  :Choose Full-time, Part-time, Contractor or Intern;
else (no)
endif
:Search;

if (Was the directory reached?) then (yes)
  :The results list the matching colleagues;
  :Each entry shows name, job title, department, office,\nemail, extension and worker category;
  note right
    A field that is empty in Active Directory is shown
    as an em dash — never a blank value invented by
    the portal. Change the value in Active Directory;
    the portal is read-only.
  end note
  if (Did anything match?) then (yes)
    :Read the colleague's extension or email;
  else (no)
    :The list is empty — clear a filter and search again;
  endif
else (no)
  :The page shows a no-connection message;
  :Nothing is cached — try again when the network is back;
  stop
endif

if (Did you filter by worker category?) then (yes)
  note right
    A colleague with no category is not returned
    when a category filter is applied.
  end note
endif
stop
@enduml
```

**What each entry shows.** Name, job title, department, office, e-mail, extension phone number, and worker category. The six fields other than the category come from Active Directory. The category is the one thing the portal itself holds.

**Read-only is read-only.** You cannot change a colleague's details in the portal — there is no edit form. To change a name, job title, department, office, e-mail or extension, the change is made in Active Directory, and the portal shows the new value the next time you search (CON-006).

**An empty field is an empty field.** Where Active Directory holds no value for a field, the portal shows an em dash (—) and invents nothing: no zero, no "unknown", no default. An empty extension means Active Directory has no extension recorded for that colleague.

**Filtering by worker category.** Choose one of the four categories — Full-time, Part-time, Contractor, Intern. The four are fixed and cannot be added to or renamed (CON-005). A colleague with no category is not returned when a category filter is applied; clear the filter to see them.

**What the directory never shows.** Corporate data only — the same fields a printed phone list would carry. The portal is not a source of private personal information, and it holds no copy of any employee record.

**The category control (HR Administrator).** A member of the HR AD group also sees the worker-category control on the directory entry, which assigns or clears a colleague's category. That task is not in this edition; no other account sees the control, and the server refuses the call for any account outside the HR AD group (NFR-005).

**No connection.** If the directory cannot be reached, the page shows a no-connection message. Nothing is cached on your machine: use "Try again" when the network is back.

### Export the monthly clocking CSV

**Who:** HR Administrator only. **Use case:** UC-009 (FR-009).

```plantuml
@startuml
title UC-009 — Export the monthly clocking CSV (HR Administrator)

start
:Sign in with your corporate account and open the portal;
:Open Clocking report — or the Export CSV control\non the clocking card;

if (Is your account in the HR AD group?) then (yes)
else (no)
  :The export control is not shown to you,\nand the export is refused if you request it;
  stop
endif

:Choose the calendar month (year and month);

if (Is the month a valid calendar month?) then (yes)
else (no)
  :The page stays open and shows the refusal —
  no file is produced and nothing is read;
  stop
endif

:Choose Export CSV;

if (Was Active Directory reached?) then (yes)
  :The download carries exactly these eight columns,\nin this order:
  EmployeeId, FullName, WorkerCategory,
  Date, ClockIn, ClockOut, HoursWorked, Corrected;
  note right
    One row per employee per day that has at
    least one clocking. A day with no clocking
    produces no row.
    A day with no clock-out has ClockOut and
    HoursWorked EMPTY — the row is still exported.
    Corrected is Y where HR corrected or inserted
    a clocking that day, N instead.
    Dates are ISO 8601 (2026-06-22); times are
    24-hour HH:mm Madrid local; HoursWorked has
    two decimals (8.25).
  end note
else (no)
  :The page shows a no-connection message —
  no partial file is produced;
  :Try again when the network is back;
  stop
endif
stop
@enduml
```

**The month you get.** One calendar month in Europe/Madrid — 00:00 on the first day to 23:59:59 on the last day — with every timestamp written in Madrid local time. Pick the month on the screen. A month that is not a calendar month (a month outside 1–12, or a missing year) is refused on the page: nothing is read and no file is produced. There is no default month — the portal never exports a month nobody asked for.

**The eight columns, in this order.**

| Column | Holds | Notes |
|---|---|---|
| `EmployeeId` | the colleague's Active Directory account name (sAMAccountName) | written as the account stands; no mapping table |
| `FullName` | the colleague's display name from Active Directory | resolved from the directory at export time |
| `WorkerCategory` | Full-time, Part-time, Contractor or Intern | empty where the colleague has no category |
| `Date` | the clocking day, ISO 8601 — `2026-06-22` | the Madrid calendar date of the day's clockings |
| `ClockIn` | 24-hour `HH:mm` without seconds — `08:02` | Madrid local time |
| `ClockOut` | 24-hour `HH:mm` without seconds — `17:03` | **empty** where no clock-out was recorded |
| `HoursWorked` | decimal hours, two decimals — `8.25` | computed from the recorded clocking times, not from the minute-rounded values shown; **empty** where no clock-out was recorded |
| `Corrected` | `Y` or `N` | `Y` when HR corrected or inserted any clocking of that day, `N` otherwise |

**One row per employee per day with at least one clocking.** A day with no clocking produces no row at all — the portal records clockings, not absences. Do not read a missing row as an absence.

**An empty `ClockOut` is a to-do, not a zero.** A day whose clock-out was never recorded is exported with `ClockOut` and `HoursWorked` empty and the row is still present. A zero would say the employee worked no hours, which is false; an empty cell says the value is unknown, which is true. The row stays in the file on purpose — it keeps the incident visible to the people who fix it. Resolving it is HR's task outside the portal.

**A corrected day says so.** After HR corrects or inserts a clocking for a day, that day's row carries `Corrected` = `Y` and the corrected times. The original record is never overwritten or deleted — the correction is recorded as a new fact (CON-002).

**The export reads; it changes nothing.** Exporting the month writes nothing to the portal. You can export the same month again at any time.

**If the directory cannot be reached,** the page shows a no-connection message and produces no file at all — never a partial file with missing names. Try again when the network is back.

