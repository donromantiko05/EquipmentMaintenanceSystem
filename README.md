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
| `Interfaces/` | Shared interfaces such as `IRepository<T>`                      |
| `Utilities/`  | Helpers: session, password hashing, CSV export                  |
| `Database/`   | SQL scripts: schema, seed data, stored procedures, backup       |
| `docs/`       | ERD, UML diagrams and project documentation                     |

## Setup

1. Clone the repository and open `EquipCheckoutMaintenance_System.sln` in Visual Studio.
2. Create the database by running the scripts in `Database/` in order
   (`01_schema.sql`, `02_seed.sql`, `03_procedures.sql`) against `(localdb)\MSSQLLocalDB`,
   for example from SQL Server Object Explorer or SQL Server Management Studio.
3. If you use SQL Server Express instead of LocalDB, change the `EquipmentDb` connection
   string in `App.config` to `Server=.\SQLEXPRESS;Database=EquipmentDb;Integrated Security=True;`.
4. Build and run (F5).

Sample login accounts will be listed here once the seed data is added.

## Documentation

See the `docs/` folder for the ERD, class diagram, use case diagram and project document.
