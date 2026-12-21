## Document Control
- Phase: Construction
- Status: Draft — Construction iteration 2
- Milestone Target: Initial Operational Capability (IOC)
- Owner: Technical Writer
- Edition: covers the Construction iteration 2 build — UC-001 Clock In and Clock Out, UC-002 Read Internal News, UC-003 Publish News Item, UC-004 Edit Published News Item, UC-005 Unpublish News Item, UC-006 Feature News Item, UC-007 Search the Employee Directory, UC-009 Export Monthly Clocking CSV
- Audience: Employee (STK-004), HR Administrator (member of the HR AD group), Infrastructure (STK-003)
## Overview
The Portal is Cuba Corp's internal website. It replaces the shared Excel clocking sheets, the mass e-mails and the outdated PDF phone list with one site reachable from the corporate browser on the internal network. 200 employees across 3 offices use it; HR Administrators use it to run the clocking month and to publish the company's internal news.

### What the portal does in this edition

```plantuml
@startuml
title Portal — what the two actors can do in this edition (UC-001, UC-002..UC-007, UC-009)

left to right direction

actor "Employee\nSTK-004" as EMP
actor "HR Administrator\nmember of the HR AD group — NFR-005" as HR

rectangle "Portal — internal website, corporate network only (NFR-007)" as PORTAL {
  usecase "UC-001\nClock in or clock out\nand view your current month" as UC001
  usecase "UC-002\nRead internal news" as UC002
  usecase "UC-007\nSearch the employee directory\nand filter by worker category" as UC007
  usecase "UC-009\nExport the monthly\nclocking CSV" as UC009
  usecase "UC-003\nPublish a news item" as UC003
  usecase "UC-004\nEdit a published news item" as UC004
  usecase "UC-005\nUnpublish a news item" as UC005
  usecase "UC-006\nFeature a news item" as UC006
  usecase "Sign in with your\ncorporate account (SS-01)" as SS01
}

HR --|> EMP
EMP --> UC001
EMP --> UC002
EMP --> UC007
HR --> UC009
HR --> UC003
HR --> UC004
HR --> UC005
HR --> UC006

UC001 ..> SS01 : <<include>>
UC002 ..> SS01 : <<include>>
UC007 ..> SS01 : <<include>>
UC009 ..> SS01 : <<include>>

note right of UC006
  HR Administrator only: the news tasks are shown to the
  HR AD group only, and the server refuses them for every
  other account.
end note
note bottom of PORTAL
  This edition documents the Construction iteration 2 build:
  the news family (UC-002..UC-006) beside clocking, the directory
  and the monthly export. The HR clocking oversight and correction
  screens are not in this build and are documented in the edition
  that delivers them.
end note
@enduml
```

### What this edition covers, and what it does not

This edition describes the tasks the Construction iteration 2 build delivers: **clocking** (sign in, press the one button, read your own current-month history), **the internal news** (read the news list; publish, edit, unpublish and feature a news item as an HR Administrator), **the employee directory** (search and filter) and **the monthly clocking CSV export** for HR.

The HR clocking oversight screen and the HR correction form are named in this edition where the clocking and export tasks lead to them, and their step-by-step procedures are documented in the edition that delivers them. The worker-category assignment control on the directory entry is likewise named only.

Capabilities that do not exist in the portal are not documented here — each is absent by the stakeholder's declaration, not by omission: an employee edit form (change the value in Active Directory); a self-service clocking correction screen; an audit view screen (the audit is read from the database); a permission screen or role matrix; a news archive; a delete for a news item; comments or reactions on news; any rule that features a news item by itself; any offline mode beyond the clocking retry; private personal information in the directory; a mobile app.

### Who this documentation addresses

The portal has exactly two on-screen actors (NFR-009), and one more reader off-screen.

| Reader | Address on screen | Who it is | What you will use in this document |
|---|---|---|---|
| Employee (STK-004) | Employee | The 200 Cuba Corp employees across the 3 offices | Getting Started; the clocking task, the news reading task, the directory task; the FAQ |
| HR Administrator | HR Administrator | A member of the HR AD group | Everything the Employee uses, plus the news publishing tasks and the monthly CSV export |
| Infrastructure (STK-003) | (not an on-screen actor) | The team that operates Active Directory, Keycloak and the Windows Server estate | Operations Guide — installation, configuration, routine operations |

No other actor exists. Access is decided by Active Directory group membership alone: a member of the HR AD group is an HR Administrator; everybody else is an Employee with read access to the directory and the news plus their own clockings (NFR-005).

### Terminology

One word for one thing, throughout this document. Where a screen label and these terms differ, the screen label is quoted in double quotes ("Publish").

| Term | Means | Not to be confused with |
|---|---|---|
| **clocking** | One recorded press: a clock-in or a clock-out | a shift, a timesheet, a leave day — the portal records clockings, not absences |
| **clocking day** | One employee's calendar date in Europe/Madrid, holding at most one clock-in and one clock-out | a 24-hour period across midnight — a clocking day never crosses midnight (CON-001) |
| **clock-in / clock-out** | The two kinds of clocking | "clock in" as a verb: use "press Clock In" |
| **Clocking card** | The card on the portal's first screen that holds the one clocking button and your history | the Clocking report screen (HR only) |
| **Clocking report** | The HR screen that lists every employee's clockings for a calendar month and offers "Export CSV" | the employee's own history |
| **news item** | One internal news publication: title, body, date and category | an e-mail, a notice on a board — the portal's news is the internal site's own list |
| **published** | A news item employees can see in the news list | "posted", "sent" — the portal does not send anything |
| **unpublished** | A news item hidden from employees and kept in the record | deleted — the record is never deleted (CON-004) |
| **featured** | A news item shown as a banner at the top of the news list, set or cleared by HR | automatic, "promoted", "pinned" — featuring is a manual flag only (CON-003) |
| **news category** | One of four fixed values — General, HR, IT, Events | the worker category, which classifies a person (CON-021) |
| **directory** | The colleague list, read from Active Directory | the worker category, which the portal owns |
| **worker category** | One of four fixed values — Full-time, Part-time, Contractor, Intern | the news category; the AD group, which decides access |
| **HR Administrator** | A member of the HR AD group | a senior employee; a worker category |
| **Employee** | Everyone else who signs in | "user" — the portal has two actors, and "user" names neither |
| **calendar month** | The Madrid month, 00:00 on the first day to 23:59:59 on the last | a 4-week period, a payroll period |
| **Europe/Madrid** | The time zone all three offices are in; times on screen and in the CSV are local to it, stored times are UTC | — |
| **CSV** | The exported monthly clocking file, with exactly eight columns | the Excel clocking sheets, which stay on the shared drive as a read-only archive |
| **the portal** | This internal website | the corporate network it runs on |

**Two rules this document keeps, and asks you to keep when you quote it.**

- A closed list is exactly four values, never extended: worker categories **Full-time, Part-time, Contractor, Intern**; news categories **General, HR, IT, Events**. There is no fifth value in either list.
- A blank field is **not** zero and **not** "unknown". An empty field in the directory means Active Directory holds no value for it; an empty `ClockOut` in the CSV means no clock-out was recorded for that day; a blank worker category means the colleague has no category.

### How to read this document

Sections map to tasks, not to screens or to the software's internal parts. Each task section opens with a diagram of the flow, then the steps only where a diagram cannot carry them.

| You want to | Read |
|---|---|
| sign in for the first time | Getting Started |
| clock in or out, and see your month | User Guide — Clock in and clock out |
| find a colleague's phone or email | User Guide — Search the employee directory |
| export the month's clockings | User Guide — Export the monthly clocking CSV |
| read the internal news | User Guide — Read the internal news |
| publish, edit, unpublish or feature a news item | User Guide — News items as HR Administrator |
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
| News | Employee, HR Administrator | read the news list, filter by category | Read the internal news |
| News — HR | HR Administrator | see published and unpublished items; edit, unpublish, feature | News items as HR Administrator |
| News form | HR Administrator | publish one item; edit a published item | News items as HR Administrator |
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
| News | the news list | everyone |
| Directory | the directory search | everyone |
| Worker categories | the directory with the category control — not in this build | HR Administrator |
| Publish news | the HR news list and the publish form | HR Administrator |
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

#### The states a clocking day can be in

The same four states show up on your history card, in the HR report and in the CSV's `Corrected` column.

```plantuml
@startuml
title The clocking day of one employee — the states you will see in the report and the export

[*] --> Open : the employee presses Clock In\none clocking row, no clock-out yet
Open --> Complete : the employee presses Clock Out\nsame calendar date (CON-001)
Open --> Incomplete : the date ends with no clock-out
Complete --> Complete : nobody writes — a read changes nothing
Incomplete --> Corrected : HR corrects or inserts the missing clock-out\n(CON-002 — the original row is kept)
Complete --> Corrected : HR corrects a time\n(CON-002 — the original row is kept)
Corrected --> Corrected : HR corrects again\nanother superseding row

note right of Incomplete
  CON-001: a clocking still open at midnight is an
  incomplete day for that date. It never carries into
  the next day. In the CSV the row is exported with
  ClockOut and HoursWorked EMPTY, and Corrected = N.
end note
note bottom of Corrected
  After a correction the day exports Corrected = Y.
  A day with no clocking at all produces no row —
  the portal records clockings, not absences.
end note
@enduml
```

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

### Read the internal news

**Who:** Employee, HR Administrator. **Use case:** UC-002 (FR-002).

```plantuml
@startuml
title UC-002 — Read the internal news: the featured banner, the category filter and the failure paths

start
:Sign in with your corporate account\n(SS-01 — you are returned to the portal automatically);
:Open News from the sidebar, or from the main page;

if (Was the portal reached?) then (no — network down)
  :The page shows a no-connection message —
  nothing is kept on your machine;
  stop
else (yes)
endif

:The list shows published items only —\nan unpublished item never appears (CON-004);

if (Is an item featured?) then (yes)
  :The featured item appears as a banner at the top;
else (no)
  :No banner appears — HR may leave none featured;
endif

:The list runs newest first; each item shows title,\nbody, date and category;

if (Do you want one category only?) then (yes)
  :Choose General, HR, IT or Events (CON-021);
  if (Does any published item carry that category?) then (yes)
    :The matching items are listed;
  else (no)
    :The list is empty — clear the filter to see all;
  endif
else (no)
endif

:Read the item — reading is one-way:\nno comment and no reaction (FR-002);
stop
@enduml
```

**Newest first.** The list is sorted by date, most recent first. Each item shows its title, its body, its date and its category.

**The banner.** When HR has flagged one item as featured, it appears as a banner at the top of the news list. When nothing is featured, no banner appears — a list with no banner is a normal state, not an error. At most one item is featured at any moment, and nothing promotes an item by itself (CON-003).

**The category filter.** Choose one of the four news categories — General, HR, IT, Events. The four are fixed: no fifth value exists and no screen creates or renames one (CON-021). Clear the filter to see the whole list again.

**Reading is one-way.** There is no comment and no reaction on a news item — not for employees and not for HR (FR-002). You cannot edit a news item unless your account is in the HR AD group.

**An unpublished item is gone from every screen.** When HR unpublishes an item it disappears from the list, and there is no archive screen and no other place to find it (CON-004). The record is kept in the portal — it is hidden, never deleted — but nothing in the portal shows it to an employee.

**No connection.** The news needs the corporate network. If the network is down the page shows a no-connection message and keeps nothing on your machine: use "Try again" when the network is back.

### News items as HR Administrator

**Who:** HR Administrator only. **Use cases:** UC-003 (FR-003), UC-004 (FR-004), UC-005 (FR-005), UC-006 (FR-006).

```plantuml
@startuml
title UC-003 / UC-004 / UC-005 — HR publishes, edits and unpublishes a news item

|HR Administrator|
start
:Sign in and open Publish news in the sidebar\n(HR AD group — NFR-005);

if (Is your account in the HR AD group?) then (no)
  :The entry is not shown to you,\nand the call is refused on the server;
  stop
else (yes)
endif

:Enter the title, the body and the date;
:Pick the category from the four declared values —
General, HR, IT, Events (CON-021);
:Optionally set the featured flag on the same form (UC-006);

if (Are the required fields present and the category\none of the four?) then (no)
  :The form stays open with the refusal —
  nothing is stored and nothing is audited;
  stop
else (yes)
endif

:Save the item — it is published and an audit record is\nwritten: who, when, and the news item it concerns;

if (Is the item being edited later? — UC-004) then (yes)
  :Open the published item and change its title, body,\ndate, category or featured flag;
  :Save — the same item keeps its identity, no new publication;
  :A second audit record is written: who, when, the item;
else (no)
endif

if (Is the item being unpublished? — UC-005) then (yes)
  :Choose Unpublish — the item is hidden from employees\nand never deleted (CON-004);
  :If it was the featured one it is un-featured and\nno other item is promoted (CON-003);
  :A third audit record is written: who, when, the item;
else (no)
endif

|Employee|
:Sees the published item newest first on the news list;\na published item that was edited shows the corrected text —\nan unpublished item appears nowhere;
stop
@enduml
```

**Publish a news item.** Open "Publish news". Enter the title, the body and the date, pick the category from the four declared values, and optionally set the featured flag on the same form. Press Publish. All four fields are required; a missing field or a category outside the four is refused and nothing is stored (CON-021, AC-002).

**Edit a published item.** Open the item from the HR news list and change its title, body, date, category or featured flag, then save. The item keeps its identity — no new publication is created — so a typo never forces a republish (FR-004).

**Unpublish an item.** Choose Unpublish on a published item. It is hidden from employees and its record is kept: the portal has no delete and no archive screen (CON-004). Unpublishing an item that is already unpublished changes nothing and writes no second audit record.

**Feature an item.** Set the featured flag when publishing or when editing; clear it to remove the banner. Featuring one item un-features the item featured now, in the same action, so at most one is ever featured (CON-003). You may clear the flag and leave none — the banner simply does not appear. Nothing promotes an item by itself: no most-recent, no most-read, no expiry.

**Every one of these actions is audited.** Publishing, editing and unpublishing each write an audit record carrying who did it, when, and the news item it concerns. You do not see that record: there is no audit screen in the portal, and the audit is read from the database by whoever needs it for compliance (NFR-003). If the save fails, nothing is stored and no audit record is written — the change and its audit record succeed or fail together.

#### The states a news item can be in

The three things HR does to an item — edit it, feature it, unpublish it — move it between these states.

```plantuml
@startuml
title The life of a news item — the states HR manages, and the audit row each change writes

[*] --> Drafted : HR fills the publish form\n(title, body, date, category)
Drafted --> Published : HR presses Publish\none audit row — NewsPublished
Drafted --> [*] : form cancelled — nothing stored

Published --> Published : HR edits it (UC-004)\none audit row — NewsEdited\nsame item, same identity
Published --> Featured : HR sets the featured flag\non publish or on edit (UC-006)
Featured --> Published : HR clears the flag, or another item is featured\nthe previous one is un-featured — at most one
Published --> Unpublished : HR unpublishes it (UC-005)\none audit row — NewsUnpublished
Featured --> Unpublished : HR unpublishes the featured item\nun-featured in the same action, nothing promoted
Unpublished --> Unpublished : HR unpublishes it again —\nnothing changes, no second audit row

note right of Featured
  CON-003: at most one item is featured at any moment,
  wherever the change comes from. Featuring is a manual
  flag only — no criterion, date or rule promotes an item
  by itself. HR may leave none featured and the banner
  simply does not appear.
end note
note bottom of Unpublished
  CON-004: the record is never deleted — deletion would
  destroy the audit trail. There is no archive screen, so an
  unpublished item appears on no employee-facing screen.
end note
@enduml
```

**What the HR news list shows.** Every item, published and unpublished. An unpublished item stays in this list, marked as hidden from employees; it appears on no employee-facing screen (CON-004).

## Operations Guide
This section addresses Infrastructure (STK-003) — the team that operates the Windows Server estate, Active Directory and Keycloak — and whoever holds the HR Administrator account. It covers installation, configuration, scheduled jobs, backup and restore, monitoring and maintenance.

**Deployment is Infrastructure's, not the team's.** The build and test pipeline runs on the hosted CI of the configured SCM provider; it never holds production data or credentials, and it never deploys (CON-015). The release is handed over and installed by Infrastructure on the existing internal Windows Server estate (CON-010).

### The installation topology

```plantuml
@startuml
title Portal — what is installed where, and what the portal only connects to

skinparam componentStyle rectangle

node "Corporate workstation\n3 offices — current Chrome or Edge (NFR-006)" as WS {
  component "Browser\nno plug-in, no install, no local cache" as BR
}

node "Internal corporate network — reachable only from inside (NFR-007)" as LAN {

  node "Existing Windows Server estate — operated by Infrastructure (CON-010)" as ESTATE {

    node "Portal application host\nIIS or ASP.NET Core host on .NET 10 (CON-011)" as APPHOST {
      component "Portal application\nCOMP-012 publication boundary\none HTTPS endpoint, internal bind only" as APP
      component "Razor Pages + REST API\nCON-012\nPOST /api/clocking/press (API-001)" as SURF
    }

    node "Database instance\nPostgreSQL 18 — major pinned (CON-013)" as DBHOST {
      component "Portal database\nclocking_record · news_item\nworker_category_link · audit_record\nrole portal_app — least privilege" as DB
      component "deploy/sql/0001_baseline.sql\napplied once, in order, by Infrastructure" as MIG
    }
  }

  node "Keycloak\nEXISTING — not installed by this project (CON-014)" as KC
  node "Active Directory domain controllers\nEXISTING — read only (CON-006)" as AD
}

node "Hosted CI — SCM provider (CON-015)\nbuilds and tests; holds no production credential; never deploys" as CI

BR --> APP : HTTPS — internal network only (NFR-007)
APP --> SURF
SURF --> DB : SQL — same estate
SURF --> KC : OIDC sign-in redirect,\nintra-network (CON-014)
SURF --> AD : LDAP read only (CON-006)
MIG ..> DB : applied at deployment,\nbefore first start
CI ..> APP : the release artifact is handed over;\nInfrastructure installs it

note bottom of LAN
  Two things are installed here: the portal application on the
  application host, and the schema script on the database instance.
  Keycloak and Active Directory are already there — the portal is
  only a client of each. No cloud node and no internet node exists.
end note
note right of DB
  The portal starts no migration of its own.
  The application role portal_app may not UPDATE or DELETE
  clockings or audit rows (CON-002, NFR-003).
end note
@enduml
```

| Node | What runs there | Installed by this project | Constraint |
|---|---|---|---|
| Corporate workstation | current Chrome or Edge; the clocking page's script keeps a press in browser localStorage for up to 5 minutes | no — browser only | NFR-006, AC-005 |
| Portal application host | the one ASP.NET Core application on .NET 10 (Razor Pages + REST API), published over one HTTPS endpoint bound to the internal network | **yes** | CON-010, CON-011, CON-012, NFR-007 |
| Database instance | PostgreSQL 18, carrying the four portal tables | **yes** — the schema script, not the database engine | CON-013 |
| Keycloak | the existing OIDC provider inside the corporate network | **no** — the portal is a client of it | CON-014 |
| Active Directory domain controllers | the six employee fields and the AD group membership | **no** — read only, never written to | CON-006 |
| Hosted CI | build and test of the release | not a production node | CON-015 |

There is exactly one deployment unit: the single portal application. No second service, no queue consumer and no scheduled job is placed (Process view of the Software Architecture Document).

### Pre-requisites

| Pre-requisite | Value | Source |
|---|---|---|
| .NET 10 runtime on the portal application host | .NET 10, as the release was built against | CON-011 |
| PostgreSQL 18 on the database instance, reachable from the application host | major 18 pinned; the patch level floats | CON-013 |
| One HTTPS endpoint on the internal network for the portal | internal bind only; no external endpoint | NFR-007 |
| The OIDC client for the portal registered in the corporate Keycloak | this is **not** project work — the client is already registered and its credentials are with the team | CON-010, CON-017 |
| A read-only bind account on Active Directory | the account the portal reads the directory with | CON-006 |
| The real configuration values | issuer, client id, client secret, LDAP host, bind account, base DN, HR AD group, connection string | CON-017 |

The portal writes nothing to Active Directory and nothing to Keycloak. It requires no LDAP write privilege, no directory schema change and no Keycloak realm change.

### Install the portal

```plantuml
@startuml
title Install the portal on the corporate estate (Infrastructure) — the steps that decide success

start
:Unpack the release handed over by the team
(application artifact, deploy/sql/0001_baseline.sql, configuration key list);

:Check the pre-requisites:
- .NET 10 runtime present on the application host (CON-011)
- PostgreSQL 18 installed on the database instance (CON-013)
- one HTTPS endpoint on the internal network for the portal (NFR-007);

if (Do all three hold?) then (yes)
else (no)
  :An unavailable pinned major is a change request,
  never a silent upgrade (R009);
  stop
endif

:Apply deploy/sql/0001_baseline.sql to the portal database,
in order — it runs in one transaction;
note right
  It creates the four tables, their constraints,
  the two triggers, the schema_migration table and
  the role portal_app with least privilege.
  The portal starts no migration of its own.
end note

:Write the real configuration values into the portal's configuration
(file or environment variables — never into the release):
Portal:Identity, Portal:Ldap, Portal:Store;

:Grant the portal_app role a login credential and
put that credential in Portal:Store:ConnectionString;

:Start the portal application on the application host;

if (Does the portal answer on the internal endpoint?) then (yes)
  :Sign in with a test corporate account (NFR-004);
  :Open the News page and read the list (UC-002);
  :Open the Directory and search for a colleague (UC-007);
  :Record a test clocking, then check the Clocking report (UC-001, UC-009);
else (no)
  :Read the application log — a configuration key
  or a network path is wrong; correct it and restart;
  stop
endif

stop
@enduml
```

**The steps, in order.**

1. **Check the two pinned majors.** .NET 10 on the application host and PostgreSQL 18 on the database instance. A pinned major that is not available on the estate is a change request, never a silent move to another major (R009).
2. **Apply the schema script.** Run `deploy/sql/0001_baseline.sql` against the portal database, inside one transaction, as the role that can create tables, functions, triggers and roles. It creates the four tables — `clocking_record`, `news_item`, `worker_category_link`, `audit_record` — with their constraints and indexes, the two triggers, the `schema_migration` table, and the application role `portal_app` with its least-privilege grants. Re-running it is a no-op: the role creation is guarded and `schema_migration` records the applied version.
3. **Write the configuration values.** Set the keys of the configuration reference below in the portal's configuration — in the deployed configuration file or in environment variables. The release ships placeholders only; the real values are written here and are never committed to the source repository or a CI log (CON-017, R005).
4. **Create the role credential.** Give the `portal_app` role a login password on the database instance and put that credential in `Portal:Store:ConnectionString`. The credential is not in the schema script.
5. **Start the portal application** on the application host, bound to the HTTPS endpoint on the internal network.
6. **Verify** — below.

**The database starts empty.** There is no data migration: no Excel sheet is imported, the historical Excel clocking sheets stay on the shared drive as a read-only archive, and the portal records new clockings from go-live onwards (CON-018).

### Verify the installation

| Check | Expected result |
|---|---|
| The portal answers on the HTTPS endpoint from a corporate workstation | the sign-in redirect to Keycloak, not a certificate or connection error |
| Sign in with a corporate account | you land on the clocking card; the sidebar shows the entries for your AD group |
| Sign in with an account in the HR AD group | the sidebar additionally shows the HR Administrator entries |
| Open the News page | the published items newest first, each with title, body, date and category; a banner at the top when one item is featured, and no banner when none is |
| Open the Directory and search for a colleague | the colleague's entry shows the six AD fields plus the worker category; an empty AD field shows an em dash |
| Record a test clocking | the card confirms the recorded time in Madrid local time |
| Open Clocking report as an HR Administrator and export the month | a CSV with the eight columns `EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected`, in that order |
| Export as a non-HR account | refused — nothing read, no file produced |
| Publish a test news item as an HR Administrator, then open the News page | the item appears newest first; a second item published with the featured flag un-features the first — at most one banner |
| Unpublish the test item | it disappears from the News page and stays in the HR news list; nothing is deleted |
| Open the publish form as a non-HR account | the entry is not shown, and the call is refused server-side |
| Read the `audit_record` table after those actions | one row per publish, edit and unpublish, carrying the actor, the timestamp and the news item as its subject |
| Stop the network path to Active Directory and open the Directory, then the News page | the no-connection message on each, and no cached data |

After verification, the test clocking, the test CSV and the test news item are ordinary records in the portal: a clocking is corrected or inserted by HR through the portal's correction form, and a news item is edited or unpublished through the portal's HR news screens — never by writing to the database.

### Configuration reference

All configuration values are placeholders in the release and are written by Infrastructure at deployment (CON-017). They live in configuration, never in code.

```json
{
  "Portal": {
    "Identity": {
      "Issuer": "<oidc-issuer-placeholder>",
      "ClientId": "<oidc-client-id-placeholder>",
      "ClientSecret": "<oidc-client-secret-placeholder>",
      "HrGroupClaimValue": "<hr-ad-group-placeholder>"
    },
    "Ldap": {
      "Host": "<ldap-host-placeholder>",
      "Port": 389,
      "BindAccount": "<bind-account-placeholder>",
      "BindPassword": "<bind-password-placeholder>",
      "BaseDn": "<base-dn-placeholder>",
      "UseTls": false
    },
    "Store": {
      "ConnectionString": "<postgres-connection-string-placeholder>"
    }
  }
}
```

| Key | What it must hold | Valid values | Default in the release |
|---|---|---|---|
| `Portal:Identity:Issuer` | the OIDC issuer of the corporate Keycloak, inside the corporate network | the issuer address the Keycloak realm publishes | placeholder |
| `Portal:Identity:ClientId` | the client id of the portal's already-registered OIDC client | the registered client id | placeholder |
| `Portal:Identity:ClientSecret` | the client secret of that client | the registered secret | placeholder |
| `Portal:Identity:HrGroupClaimValue` | the claim value that identifies membership of the HR AD group | the HR AD group value your Keycloak puts in the session claim | placeholder |
| `Portal:Ldap:Host` | the host of the Active Directory domain controller the portal reads | a reachable host on the internal network | placeholder |
| `Portal:Ldap:Port` | the LDAP port | an integer; 389 is the plain LDAP port | 389 |
| `Portal:Ldap:BindAccount` | the read-only bind account | an account permitted to read the six employee fields | placeholder |
| `Portal:Ldap:BindPassword` | the password of the bind account | the account's password | placeholder |
| `Portal:Ldap:BaseDn` | the base DN the directory search starts from | the distinguished name of the search base | placeholder |
| `Portal:Ldap:UseTls` | whether the LDAP connection is made over TLS | `true` or `false` | `false` |
| `Portal:Store:ConnectionString` | the PostgreSQL 18 connection to the portal database, carrying the `portal_app` credential | a connection string that connects as `portal_app` | placeholder |

**Two settings decide who is an HR Administrator.** `Portal:Identity:Issuer`, `ClientId` and `ClientSecret` make the sign-in work; `Portal:Identity:HrGroupClaimValue` decides which accounts are HR Administrators. It is the claim the corporate Keycloak puts in the session — the portal does not query Active Directory for group membership (NFR-005). If `HrGroupClaimValue` is wrong, every account signs in as an Employee: no HR Administrator entry appears and every HR operation is refused.

**No other setting exists.** The worker categories (Full-time, Part-time, Contractor, Intern) and the news categories (General, HR, IT, Events) are fixed data with no configuration and no administration screen — a fifth value is a change request (CON-005, CON-021). The time zone is Europe/Madrid and is not configurable (CON-008).

**Keeping the secrets out.** Real values are written into the deployed configuration only. They are never committed to the source repository, never echoed in a CI log and never sent to the build pipeline; a real credential that does reach the repository or a log is rotated by its owner (R005, CON-015).

### Scheduled jobs

**The portal runs no scheduled job.** There is no background service, no scheduler, no synchronisation job and no queue consumer: nothing runs when no request is in flight (Process view of the Software Architecture Document). No job, and no trigger for one, exists in the delivered repository.

| Job an operator might expect | Exists? | What happens instead |
|---|---|---|
| nightly clocking export or e-mail | **no** | HR exports the month from the Clocking report screen when HR wants it (UC-009) |
| automatic news featuring or expiry | **no** | featuring is a manual flag HR sets when publishing or editing (CON-003) |
| synchronisation of employees from Active Directory | **no** | there is no local copy: the directory is read over LDAP on each request (CON-006, CON-007) |
| reconciliation or conflict job | **no** | nothing is copied, so there is nothing to reconcile |
| purge or retention job | **no** | unpublishing hides a news item and never deletes it; no retention period is mandated (CON-004, NFR-003) |
| backup job | not this project's | the PostgreSQL instance is covered by Infrastructure's existing server-backup practice (CON-020) |

The only time-driven behaviour in the system runs in the employee's browser: the clocking page's page-level script retries a held press for up to 5 minutes (AC-005). It is not a job, it starts only on a press, and it runs on the workstation, not on the server.

### Backup and restore

**What is backed up.** One store holds all portal data: the PostgreSQL 18 database instance on the corporate estate, carrying four tables — `clocking_record`, `news_item`, `worker_category_link` and `audit_record`. Nothing else is portal data: there is no local employee copy to protect (the six AD fields live in Active Directory, which Infrastructure already protects) and no file store.

**Who does it.** The Infrastructure team's existing server-backup practice already covers this PostgreSQL instance in restorable form, confirmed in writing with a verified restore test (CON-020). **No backup design, no backup tooling and no restore procedure is built by this project** — the portal adds none and configures none. An operator restores the instance by the estate's existing practice.

**What the portal needs on a restore.** Two things must hold after a restore for the portal to work: the restored database carries the schema migration recorded in `schema_migration`, and the `portal_app` role and its privileges are present. A restore that reverts the database to a point before the migration was applied leaves the portal unable to read or write — re-apply the schema script and restart the application.

**Not established.** The following facts are not stated in any project source. They are recorded here as not established rather than filled in, and they are put to Infrastructure as a question:

- the frequency of the backup of this PostgreSQL instance (how often a restore point is taken);
- how long a restore takes, and how far back a restore returns;
- whether the backup covers the four tables only or the whole instance.

| Backup fact | Value | Source |
|---|---|---|
| What is backed up | the PostgreSQL 18 instance carrying the four tables: clockings, news items, the worker-category link, audit records | CON-020, deploy/sql/0001_baseline.sql |
| Who backs up | Infrastructure, by their existing practice | CON-020 |
| Restore test | confirmed in writing, by Infrastructure | CON-020 |
| Backup frequency | **not established** — not stated in any project source | put to Infrastructure |
| Restore duration, and the point a restore returns to | **not established** — not stated in any project source | put to Infrastructure |
| Backup design, tooling or a restore procedure built by this project | none — out of scope | CON-020 |

### The store the operator protects

One PostgreSQL 18 instance carries the whole portal. Four record families, one applied-schema table, and one application role that cannot do what the constraints forbid.

```plantuml
@startuml
title Portal — the one store, its four record families, and what an operator must protect

skinparam componentStyle rectangle

database "PostgreSQL 18 — the portal database (CON-013)\ninstance backed up by Infrastructure's existing practice (CON-020)" as DB {

  component "clocking_record\nclockings: the employee account, the Madrid\ncalendar date, the UTC press time, the key\nGRANT: SELECT, INSERT only — no UPDATE, no DELETE" as T1
  component "news_item\nnews items: title, body, category, published_at,\nis_published, is_featured\nGRANT: SELECT, INSERT, UPDATE — no DELETE" as T2
  component "worker_category_link\nAD user id -> one of the four categories\nGRANT: SELECT, INSERT, UPDATE, DELETE\n(a clear removes the link)" as T3
  component "audit_record\nthe append-only compliance record\nGRANT: SELECT, INSERT only — read it here" as T4
  component "schema_migration\napplied schema versions — one row per\napplied file in deploy/sql/" as TM
}

component "deploy/sql/0001_baseline.sql\napplied once, inside one transaction,\nby Infrastructure at deployment" as SQL

SQL ..> DB : creates the four tables, the two triggers,\nthe indexes, this table and the role portal_app

note right of T2
  Store invariants an operator must not work around:
  ux_news_item_featured — at most one item featured (CON-003)
  ck_news_item_unpublished_not_featured
  trg_news_item_featured_clear — clears the previous
  featured item whichever path writes (CON-003, CON-004)
end note
note right of T1
  ux_clocking_root — one root row per employee,
  calendar date and kind (CON-001)
  trg_clocking_record_guard — the Madrid date of the
  press, the supersession rule, no ClockOut without
  a ClockIn that day (CON-001, CON-002)
end note
note bottom of T4
  Read the audit records directly from this table — there is
  no audit screen in the portal (NFR-003). Five event values:
  NewsPublished, NewsEdited, NewsUnpublished, CategoryChanged,
  ClockingCorrected. Each row names its subject.
end note
@enduml
```

**Nothing an operator needs to do to these tables.** Each invariant is held by the store, so it holds whichever path writes: a second featured item, a second clocking pair on one day, a clock-out with no clock-in that day, a correction that overwrites its original and an audit row without its subject are all refused by the constraint rather than by a form (CON-001, CON-002, CON-003).

**The audit record is append-only.** `portal_app` holds `SELECT, INSERT` on `audit_record` — no update and no delete. The five event values the table accepts are `NewsPublished`, `NewsEdited`, `NewsUnpublished`, `CategoryChanged` and `ClockingCorrected`; a sixth value does not exist. Only `ClockingCorrected` carries a previous value and a free-text reason (NFR-003).

**Two closed lists are enforced in the store.** `ck_news_item_category` accepts General, HR, IT and Events; `ck_worker_category_link_category` accepts Full-time, Part-time, Contractor and Intern. A fifth value in either is refused by the database, so no configuration and no screen can add one (CON-005, CON-021).

### Monitoring and maintenance

```plantuml
@startuml
title Routine operations of the portal — who does what, and when

|Infrastructure|
start
:Keeps the application host and the PostgreSQL 18 instance running
inside the operating window — Mon-Fri 07:00-19:00 Europe/Madrid (NFR-002);
:Backs up and restores the PostgreSQL instance with the existing
server-backup practice (CON-020 — not a deliverable of this project);
:Applies a schema script when a release ships one, in order,
before the new application version starts;
:Leaves Active Directory and Keycloak unchanged — the portal is
only a client of each (CON-006, CON-014);

|HR Administrator|
:Uses the portal during the working day —
reads the month's clockings, exports the CSV at month end,
publishes and corrects the internal news;
note right
  The export is HR-initiated. Nothing runs on a schedule:
  there is no nightly job, no automatic e-mail, no
  automatic export and no automatic featuring rule
  (Process view of the SAD, CON-003).
end note
:Checks the exported file for empty ClockOut cells —
each one is a day with an incomplete clocking;
:Handles each incident by the process HR owns — the portal
records clockings, it does not record absences or leave;

|Employee|
:Clocks in and out from the clocking card;
:Reads the news list;
:Reports a missed clocking to HR — there is no
self-service correction screen for employees (CON-002);

|Infrastructure|
:Reads the audit records directly from the database when
compliance asks — there is no audit screen in the portal (NFR-003);
stop
@enduml
```

**Operating window.** The portal is expected to be available Monday to Friday, 07:00–19:00 Europe/Madrid, with fault tolerance inside the corporate network. 24/7 operation is not required (NFR-002). Plan maintenance outside that window where you can.

**What to watch.**

| Signal | Where | What it means |
|---|---|---|
| The portal answers on the internal HTTPS endpoint | the endpoint | if it does not, the application is down or misconfigured — read the application log |
| Sign-in redirects to Keycloak and returns | the browser | the OIDC values (`Portal:Identity:Issuer`, `ClientId`, `ClientSecret`) or the network path to Keycloak are wrong |
| The Directory or the News page shows a no-connection message | the browser | the LDAP path, the bind credential or the base DN is wrong, or Active Directory is unreachable |
| The Clocking report or the export shows a no-connection message | the browser | Active Directory could not be reached to resolve full names — no partial file is produced |
| A user reports an HR screen is missing | the browser | their account is not in the HR AD group, or `Portal:Identity:HrGroupClaimValue` does not match the claim |
| A news save is refused as a bad category | the browser | the submitted category is not one of the four declared values — `ck_news_item_category` refuses it (CON-021) |
| The news list shows no banner | the browser | no item is featured — a valid state HR leaves deliberately (CON-003), not a fault |
| Two items appear featured at once | the news list | a defect — the store holds `ux_news_item_featured`, so report it; do not clear a flag by hand in the database |
| The database refuses a write | the application log | a store constraint fired — a rule of the day (CON-001), the featured invariant (CON-003), a privilege the `portal_app` role does not hold |

**The operating constraints you must keep.**

- **Access is reachable from the internal network only.** There is one publication surface and no external endpoint (NFR-007). Do not publish the portal outside the corporate network.
- **The portal writes nothing to Active Directory and nothing to Keycloak.** It needs a read-only bind account and no directory change (CON-006, CON-014).
- **Do not change rows by hand to fix data.** A clocking is corrected or inserted by HR through the portal, which records who, when, the previous value and a reason; a news item is edited or unpublished by HR through the portal, which records who and when (NFR-003). The `portal_app` role itself cannot update or delete a clocking row or an audit row — a manual change as a privileged user bypasses the audit trail the compliance record depends on (CON-002, NFR-003).
- **The audit records are read directly from the database.** There is no audit screen and none is built (NFR-003). Read `audit_record`; each row names its subject. The five event values are `NewsPublished`, `NewsEdited`, `NewsUnpublished`, `CategoryChanged` and `ClockingCorrected`.
- **The application role cannot delete.** `portal_app` holds no DELETE privilege on `news_item`; a news item is hidden, never removed (CON-004). It holds DELETE on `worker_category_link` only, because clearing a category removes its one link row (CON-005).
- **Do not import the historical Excel sheets.** The portal starts empty and records clockings from go-live (CON-018).

**A later schema change.** Each migration is one numbered file under `deploy/sql/`, applied in order before the new application version starts. A schema change is applied by Infrastructure, never started by the application. `schema_migration` holds the applied versions, so a re-applied version is a no-op. Once clockings exist, a change is a new forward script — data is never dropped to undo a design mistake.

**A later release.** Same path as the first install: hand over is by the team, install is by Infrastructure, the pinned majors (.NET 10, PostgreSQL 18) are checked, any new schema script is applied, the configuration values are re-confirmed, the application is restarted, and the verification table above is run again.

## FAQ and Support
### Frequently asked questions

**"The portal does not open at all."** You are on a machine outside the corporate network, or your browser is not Chrome or Edge. The portal is reachable only from the internal network (NFR-007) and supports current Chrome and Edge (NFR-006).

**"I sign in with my corporate password and it is refused."** The portal keeps no password of its own: sign-in is your Active Directory account through the corporate sign-in page. Check the password with your normal corporate sign-in; if it works there and not here, contact Infrastructure.

**"I cannot see the Clocking report or the Publish news entries."** Your account is not in the HR AD group. Access is defined by AD group membership alone (NFR-005); ask Infrastructure and HR about the group, not about a portal permission.

**"The clocking card has no button today."** Today's clocking is already complete — a clock-in and a clock-out are both recorded. The portal allows one pair per calendar day (CON-001) and will not offer a second.

**"I pressed the button and the network was down."** The page keeps your press and retries for up to 5 minutes, with the time you pressed rather than the time the retry arrived. If it arrives, the card confirms the time you pressed. If five minutes pass without an answer, the page says to report the clocking to HR.

**"I forgot to clock out yesterday."** Ask HR. Only HR corrects or inserts a clocking; there is no self-service correction screen (CON-002). Do not expect to fix it yourself in the portal.

**"My history shows a time I did not press."** HR corrected that day. A correction is recorded as a new fact — the original is never overwritten or deleted — and the corrected day exports with `Corrected` = `Y`.

**"There is no banner on the news list."** No item is featured. HR sets the featured flag manually when publishing or editing, and may leave none featured (CON-003). Nothing promotes an item by itself — not its date, not how many people read it.

**"Two news items show the banner, or an old one still does."** That should not happen: at most one item is featured at any moment (CON-003). Report it to HR and Infrastructure. Do not clear a flag in the database — an edit made outside the portal bypasses the audit record.

**"I cannot comment on or react to a news item."** Reading the news is one-way. The declared scope has no comments and no reactions, for employees and for HR alike (FR-002).

**"How do I correct a typo in a news item?"** HR opens the published item from the HR news list, fixes it and saves. The item keeps its identity — no republish — and the edit is audited exactly like the publication (FR-004).

**"I unpublished a news item and now cannot find it."** It is hidden from employees, not deleted (CON-004). It stays in the HR news list. There is no archive screen and no way to restore it to employees from the portal: an unpublished item is not republished by an edit.

**"Can I delete a news item permanently?"** No. Unpublishing hides it and the record stays; deletion would destroy the audit trail (CON-004). The application role holds no DELETE privilege on the news table.

**"Can we add a fifth news category?"** No. The four are fixed — General, HR, IT, Events — and no screen creates or renames one (CON-021). A fifth value needs a change request.

**"Can we set a news item to expire, or to be featured automatically?"** No. Featuring is a manual flag only: no most-recent, no most-read, no expiry rule exists (CON-003). HR flags an item and HR unflags it.

**"I see an unpublished item in the HR news list. Do employees see it?"** No. An unpublished item appears on no employee-facing screen and in no archive (CON-004).

**"Where is the audit view?"** There is none, and none is built. The audit records are read directly from the database by whoever needs them for compliance (NFR-003) — from the `audit_record` table. Publishing, editing and unpublishing a news item each write one row there, carrying the actor, the timestamp and the news item as its subject.

**"A colleague's extension is a dash."** Active Directory holds no extension for that colleague. The portal shows an em dash and invents nothing. Change the value in Active Directory (CON-006); the portal is read-only.

**"I want to correct a colleague's job title in the portal."** You cannot. The six directory fields come from Active Directory and are read-only in the portal. Change them in Active Directory and the portal shows the new value the next time you search.

**"I filtered by worker category and a colleague disappeared."** A colleague with no category is not returned when a category filter is applied. Clear the filter to see them. The four categories are fixed — Full-time, Part-time, Contractor, Intern (CON-005).

**"Can a worker category be added or renamed?"** No. The four categories are fixed and there is no administration screen (CON-005). A fifth value would need a change request.

**"The CSV has an empty ClockOut cell."** No clock-out was recorded for that employee that day. The row is exported on purpose so the incident stays visible; `HoursWorked` is empty too. A zero would assert the employee worked no hours. HR resolves it.

**"A day is missing from the CSV."** The portal records clockings, not absences: a day with no clocking produces no row. Do not read a missing row as an absence.

**"Why is HoursWorked 8.25 rather than 8 hours 15 minutes?"** `HoursWorked` is decimal hours with two decimals, computed from the recorded clocking times — not from the minute-rounded values shown on screen. 8.25 means 8 hours and 15 minutes.

**"Can I export the month again?"** Yes. The export only reads; nothing changes.

**"The export gives me a no-connection message."** Active Directory could not be reached to resolve the employees' names. No partial file is produced. Try again when the network is back.

**"Is there a mobile app?"** No. The portal is a responsive website, used from the corporate browser (Chrome or Edge). There is no installable app, no service worker and no offline mode beyond the 5-minute clocking retry.

### Support

| You have a question about | Ask | How |
|---|---|---|
| your sign-in, the corporate network, or the portal's address | Infrastructure (STK-003) | your internal IT channel |
| a clocking you missed, or a wrong time in your history | HR | your normal HR contact — only HR corrects or inserts a clocking |
| a news item — publishing, editing, unpublishing, featuring | HR (the portal's business owner) | through HR — only the HR AD group publishes |
| the portal's features and priorities | HR (the portal's business owner) | through HR |
| a suspected defect in the portal | Infrastructure first, then the team | Infrastructure triages and reports |

**What to include in a report.** The screen you were on, the time in Europe/Madrid, exactly what you did, and the message the screen showed. For a clocking problem, include the date and whether the clocking was refused, retried, or reported to HR — the notice tells you which. For a news problem, include the item's title and the action you were taking.

