# Equipment Checkout and Maintenance System

School project (Project 8): a Windows desktop app that manages equipment inventory, reservations, checkouts, returns and maintenance.
Requirements: `Project-8-Equipment-Checkout-and-Maintenance-System.docx` in this folder. Roadmap: https://claude.ai/artifact/GXBWtntyJ7sZ7oPtcdskfG

## Stack (fixed by the assignment - do not change)

- C# WinForms on **.NET Framework 4.7.2**, old-style `.csproj`, C# 7.3 syntax only.
- **SQL Server** (Express/LocalDB) with plain ADO.NET (`System.Data.SqlClient`). Not SQLite, not EF Core, no Dapper.
- No NuGet packages without asking first.
- Always follow the `winforms-framework-sqlserver` skill in `.claude/skills/`.

## Architecture

```
Forms/, Views/   UI only (existing). No SQL, never set entity.Status directly.
Services/        7 managers: User, Equipment, Reservation, Checkout, Return, Maintenance, Report. All business rules.
Data/            DbConnectionFactory + repositories. The only place SQL appears. Parameterized, transactions for multi-table writes.
Models/          User (abstract) -> Admin/Staff/Borrower, Equipment, Reservation, Checkout, CheckoutItem, ReturnRecord,
                 EquipmentReport (abstract) -> ConditionReport/DamageReport, MaintenanceRequest, MaintenanceRecord. Enums in Models/Enums/.
Interfaces/      IPenaltyPolicy, IReportExporter, IRefreshable, IRoleAware
Exporters/       CSV, Excel, PDF and print for reports
Utilities/       AppClock, Session, PasswordHasher, BusinessRuleException, ErrorReporter, EnumText, PhotoStore
Database/        01_schema.sql, 02_seed.sql, 03_procedures.sql (+ .bak at submission)
docs/            ERD, class diagram, use case diagram, project document
```

Managers and repositories are created once in `Program.cs` and passed into form constructors.

## Rules that must always hold

- Availability reflects reservations, active checkouts and maintenance. Periods overlap when `existing.Start < newEnd && existing.End > newStart`.
- Under Maintenance, Lost and Retired items can't be reserved or checked out.
- Checkout requires an Active borrower, under MaxItems, with no overdue items and no unresolved damage.
- Overdue is computed (`Active && DueDate < today`), never stored.
- Use `AppClock.Now` / `AppClock.Today`, never `DateTime.Now` / `DateTime.Today`, and pass the date to SQL as a parameter. Otherwise test mode does not work.
- Never DELETE history. Retire, deactivate and cancel are status changes. Every status, condition or custody change writes a history row.
- The role comes from the database at login, never from a dropdown.
- Errors: managers throw `BusinessRuleException`, forms show a MessageBox, and a global handler in `Program.cs` stops crashes.

## Working rules for Claude

- Don't hand-edit `*.Designer.cs` beyond designer-style changes. Ask the user to close the form's designer tab in Visual Studio before editing a form.
- Add every new `.cs` file to `EquipCheckoutMaintenance_System.csproj` (old-style projects don't pick files up automatically).
- Build after each change with MSBuild (find it with `vswhere`) and fix errors before saying a change is done.
- PascalCase for classes and methods, camelCase for locals. Control names follow `PurposeTypeName` (e.g. `SaveButton`).
- Keep explanations simple: the user has to explain this code for grading.
- Suggest a commit after each working step, with messages like `feat(checkout): block overlapping reservations`.
- After finishing a phase, tick it off in the Progress section below.

## Progress

- [x] UI shell for all 7 modules (sample data, empty handlers)
- [x] Phase 0: cleanup (delete Form1), folders, App.config connection string, README
- [x] Phase 1: database schema, seed and procedures + ERD (03_procedures.sql has 3 read-only procedures that the app does not call; Users, Borrowers, BorrowerStatusLog, BorrowerRequests, EquipmentCategories, Locations, Equipment, EquipmentHistory, Reservations, ReservationStatusLog, Checkouts, CheckoutItems, EquipmentAccessories, PenaltyRules, ReturnRecords, DamageReports, CheckoutReminders, MaintenanceRequests, MaintenanceRecords, MaintenanceStatusLog and 02_seed.sql done)
- [x] Phase 2: models and enums (User/Admin/Staff/Borrower, UserRole, BorrowerStatus, AppModule, BorrowerRequest, RequestStatus, Equipment and its category, location, history and enums, Reservation, Checkout, CheckoutItem, ReturnRecord, EquipmentReport, ConditionReport, DamageReport, MaintenanceRequest and MaintenanceRecord done)
- [x] Phase 3: repositories and managers (ReportManager reads through the existing repositories, so there is no report repository)
- [x] Phase 4: real login and role-based navigation, plus borrower sign-up
- [x] Phase 5: equipment catalog and inventory
- [x] Phase 6: borrowers
- [x] Phase 7: reservation and checkout (no waitlist)
- [x] Phase 8: returns and condition
- [x] Phase 9: maintenance (a damaged return opens a work order; completing it resolves the damage report)
- [x] Phase 10: dashboard and reports (reports in Services/Reports, a new one is a class that inherits from ReportBase)
- [ ] Phase 11: docs, test cases, submission (docs/ and Database/EquipmentDb.bak done; the cover page details, the commit and the push are left)
