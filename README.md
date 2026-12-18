# Equipment Checkout and Maintenance System

A Windows desktop application (Project 8) that manages an organization's equipment inventory,
reservations, checkouts, returns and maintenance. Staff can find equipment, see who is
responsible for each item, record its condition, and keep unavailable equipment out of circulation.

## Technology

- C# WinForms on .NET Framework 4.7.2
- SQL Server (LocalDB or Express) with ADO.NET (`System.Data.SqlClient`)
- Visual Studio 2019 or later

## Modules

1. User management (Admin, Staff, Borrower roles)
2. Equipment catalog and inventory
3. Borrower management
4. Reservation and checkout
5. Return and condition assessment
6. Maintenance management
7. Reports and dashboard

## Project structure

| Folder        | Contents                                                        |
|---------------|-----------------------------------------------------------------|
| `Forms/`      | Login, main window and dialog forms (UI only)                   |
| `Views/`      | The screen for each module, shown inside the main window        |
| `Services/`   | Manager classes that hold the business rules                    |
| `Data/`       | Database connection and repositories (the only place with SQL)  |
| `Models/`     | Entity classes, with enums in `Models/Enums/`                   |
| `Exporters/`  | Prints a report, or saves it as PDF, Excel or CSV               |
| `Interfaces/` | Shared interfaces such as `IReportExporter`                     |
| `Utilities/`  | Helpers: session, password hashing, error messages              |
| `Database/`   | SQL scripts: schema, seed data, stored procedures, backup       |
| `documentation/` | Project document, use case diagram, class diagram and ERD    |

## Setup

1. Clone the repository and open `EquipCheckoutMaintenance_System.sln` in Visual Studio.
2. Create the database by running `Database/01_schema.sql` against `(localdb)\MSSQLLocalDB`:
   in Visual Studio open **View > SQL Server Object Explorer**, right-click
   `(localdb)\MSSQLLocalDB` > **New Query...**, paste the script and press **Execute**
   (Ctrl+Shift+E). The script creates the `EquipmentDb` database and is safe to run again.
   Start the app once so it creates the Admin account, then run `Database/02_seed.sql` the same
   way to add the categories, locations and 10 sample items. Run `Database/03_procedures.sql` last
   to add the stored procedures.
3. If you use SQL Server Express instead of LocalDB, change the `EquipmentDb` connection
   string in `App.config` to `Server=.\SQLEXPRESS;Database=EquipmentDb;Integrated Security=True;`.
   Already have the database from an earlier version? Instead of `01_schema.sql`, run
   `Database/04_migration_borrowers_requests.sql`, `Database/05_migration_equipment.sql`,
   `Database/06_migration_reservations_checkouts.sql`, `Database/07_migration_returns.sql`,
   `Database/08_migration_maintenance.sql`, `Database/10_migration_requests_optional.sql`,
   `Database/02_seed.sql` and `Database/03_procedures.sql`, in that order. They only add what is
   missing, and `10_migration_requests_optional.sql` removes one rule that is no longer used.
4. Build and run (F5).

### Or restore the backup

`Database/EquipmentDb.bak` already contains the demo data. It needs SQL Server 2019 or later. In SQL
Server Management Studio, right-click **Databases** > **Restore Database**, choose **Device** and select
the file. Type `EquipmentDb` as the destination database, and on the **Files** page tick **Relocate all
files to folder**.

### Demo data (optional)

`Database/09_demo_data.sql` adds a staff account, 7 borrowers and sample activity. Run it after
`02_seed.sql`. The logins are `staff` / `Staff@12345` and `borrower1` to `borrower7` /
`Borrower@123`. `borrower6` is pending and `borrower7` is suspended, so they cannot log in.

The dates are based on the day you run it. To load it again with new dates, close the app and run
`Database/10_reset_demo.sql`, `Database/02_seed.sql` and `Database/09_demo_data.sql`, in that order.
**The reset deletes everything except the Admin accounts and the penalty rule.**

## Default Admin account

When the app starts and the `Users` table is empty, it creates one Admin account:

| Username | Temporary password |
|----------|--------------------|
| `admin`  | `Admin@12345`      |

There is no screen to change this password yet.

## Accounts and roles

- The role (Admin, Staff or Borrower) is stored in the database. The login screen only asks
  for a username and password.
- Borrowers can create their own account with **Create an account** on the login screen.
  New accounts are **Pending** and cannot log in until an Admin approves them.
- Admin and Staff can suspend or reinstate borrowers. Every status change needs a reason and is logged.
- Borrowers open their profile by clicking the green **Borrower** badge at the top right. They can
  change only their contact number and email, and must enter their current password to save.
- Borrowers send requests under **My Requests**. Only the Admin can approve or decline them,
  under **Borrower Requests**. Only the message is required: without a subject the app makes one, such
  as "Request: Projector", and the Admin's reply is optional.
- There is no screen for Admin and Staff accounts yet. The app creates the first Admin, and the demo
  data adds a staff account.

## Equipment rules

- Everyone can search the catalog. Only an Admin can add, edit, adjust or retire equipment.
- An item with a serial number is one unit. Identical or consumable items have no serial number
  and are tracked by quantity.
- A new item gets the next asset tag (EQ-0011, EQ-0012, ...) by itself, and a tag never changes.
- Category and location are typed, with suggestions. A name that does not exist yet is added.
- Adding an item, moving it, changing its condition or quantity, and retiring it all need a
  reason and are saved in its history. Equipment is never deleted.
- Writing off the last unit retires the item. Retiring cannot be undone.
- Photos are copied into a `Photos` folder next to the program, so they stay on that computer.

## Reservation and checkout rules

- Borrowers reserve for themselves. Admin and Staff can reserve for any active borrower, and they
  approve, decline and check out.
- A borrower can tick several items, set the quantity of each, and request them together. Each item
  becomes its own reservation, so staff can approve or decline it separately.
- The borrowing limit counts units: 4 microphones use 4. Reserved units and borrowed units both
  count. The limit starts at 5 for new borrowers, and can be changed for each borrower.
- Free units = units on hand minus approved reservations and active checkouts in an overlapping
  period. Late items still count as out. A Pending reservation does not hold the item.
- Under Maintenance, Lost, Retired and Damaged items cannot be reserved or checked out.
- A checkout needs an Active borrower who is within the borrowing limit and has nothing overdue
  and no unresolved damage report.
  It can come from an approved reservation, or be a walk-in.
- Declining or cancelling needs a reason. Every status change is logged.
- After a checkout the slip can be printed, or saved with "Microsoft Print to PDF".
- An item cannot be retired, or its quantity cut, below the units that are checked out or reserved.

## Return rules

- Admin and Staff record returns: the date, the condition and which accessories came back. An Admin
  sets each item's accessory list with **Accessories** in the catalog.
- Late days are counted by date. The penalty is (late days - free days) x the daily rate. It starts
  at 50 per day with 1 free day, and an Admin can change it. Old penalties stay the same.
- A damaged, incomplete or lost item needs an issue type and notes; a photo is optional. This opens
  a damage report, and those units cannot be booked until it is resolved. When no usable unit is
  left, the item becomes Under Maintenance or Lost.
- The borrower cannot check out anything else while a report is open.
- Only an Admin resolves a report: the units go back in service, or they are written off. A damaged
  item is resolved by finishing its work order in Maintenance.
- Penalties and charges are only recorded. The app does not track payments.
- A reminder is a note that staff contacted the borrower. The app does not send messages.

## Maintenance rules

- Admin and Staff can report a problem. Only an Admin schedules, starts, completes or cancels a
  work order. Returning an item as Damaged opens a work order automatically.
- A work order moves one step at a time: Reported, Scheduled, In Progress, Completed. It can be
  cancelled, with a reason, at any time before it is completed.
- While a work order is open, its units cannot be reserved or checked out. When no usable unit is
  left, the item is Under Maintenance.
- Completing it records the date, the work, the cost and the result: back in service with a new
  condition, or written off. If the damage came from a return, this also resolves the damage
  report, with an optional charge to the borrower.
- Cancelling a work order that came from a return leaves the damage report open, so the item stays
  unavailable until an Admin resolves that report.
- Every status change is logged, and finished work orders are the service history of the item.

## Dashboard and reports

- The dashboard shows current numbers and alerts every time it is opened. Admin and Staff see all
  borrowers; a borrower sees only their own checkouts and requests.
- Alerts: overdue, due today, open damage reports without a work order, pending requests, work
  orders that need a schedule or are scheduled within 7 days, and reservations ready for pickup.
- Admin and Staff have four reports: inventory, checkouts and overdue, equipment utilization, and
  maintenance and costs. They can be filtered by date, category, location and status.
- The inventory report shows the situation now, so it does not use the dates.
- Utilization = unit-days borrowed / (units on hand x days in the period). Days in the future are not
  counted. The most borrowed item is listed first.
- The maintenance report uses the completed date, or else the scheduled date, or else the report date.
- A report can be printed, or saved as PDF, Excel or CSV. PDF needs the "Microsoft Print to PDF"
  printer of Windows.

## Test mode

An Admin can open **Test Mode** on the dashboard and choose a date to pretend it is, for example to see
an overdue item and its penalty without waiting.

- A yellow banner shows the date on every screen, for every account, until it is turned off or the app
  closes. It stays on after a logout, so the other roles can be tested too.
- Overdue items, late days, penalties, availability, the dashboard and the reports use that date.
- The only rule that is skipped is "the pickup date cannot be in the past".
- **What you save in test mode is really saved, with the pretend date.** Use the demo data for this.
- In the code, everything reads the date from `Utilities/AppClock.cs` instead of `DateTime.Now`.

## Stored procedures

`Database/03_procedures.sql` adds three procedures that only read data. They are for checking the data
directly in SQL Server; the app itself reads through its repositories.

- `GetOverdueCheckouts`: items that are late, with the borrower's contact number and the days late.
- `GetMostBorrowedEquipment`: the items borrowed most often between two dates.
- `GetMaintenanceCostPerItem`: the number of repairs and the total cost of each item.

The first two have an optional `@Today`, to check another date. Without it they use the real date.

## Documentation

Everything is in the `documentation/` folder:

- `Project-Documentation.docx` (and `.pdf`): scope, requirements, business rules, design,
  diagrams, data dictionary, user guide and test results.
- `Use-Case-Diagram.png`: what each role can do.
- `Class-Diagram.png`: the classes of the whole system.
- `ERD.png`: the whole database.
