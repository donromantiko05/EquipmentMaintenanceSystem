---
name: winforms-framework-sqlserver
description: Use when writing, reviewing or planning C# code for a .NET Framework 4.7.2 WinForms + SQL Server desktop app, such as the Equipment Checkout and Maintenance System.
---

# WinForms (.NET Framework 4.7.2) + SQL Server

Guidance for building a layered, OOP-graded WinForms desktop app on .NET Framework 4.7.2 with SQL Server and plain ADO.NET. Written for the Equipment Checkout and Maintenance System (repo: EquipCheckoutMaintenance_System), but it applies to any app on the same stack.

## 1. Hard constraints (never break these)

- **Target stays .NET Framework 4.7.2 WinForms.** Never migrate to .NET 6/8/9, never suggest `dotnet new winforms`, Host builder, `Application.SetColorMode`, or SDK-style project conversion. The assignment requires .NET Framework.
- **Language level is C# 7.3** (the default for 4.7.2). Do NOT use: records, `init`, nullable reference types (`string?`), switch expressions, `using var` declarations, target-typed `new()`, file-scoped namespaces, global usings, `is not`, ranges/indices (`^1`, `..`), default interface methods. OK to use: string interpolation, expression-bodied members, `out var`, `is Type x` patterns, tuples (`ValueTuple` ships in 4.7+), `nameof`, `async/await`, local functions.
- **Data access is ADO.NET with `System.Data.SqlClient`** (built into the framework, no NuGet). Do not add EF Core, Dapper or other packages unless the user explicitly agrees.
- **Never hand-edit `*.Designer.cs`** beyond what the designer would generate. Add new controls through the designer or, if editing text-only, keep the `InitializeComponent` structure intact. Put logic in the `.cs` code-behind or below it.
- **Never DELETE history.** Retiring equipment, deactivating users, cancelling requests are status changes. History/log tables are insert-only.
- **This workspace may be Linux.** WinForms on .NET Framework cannot be built or run there. If you cannot run MSBuild/Visual Studio, say clearly that the code is unverified and list what the user should test on Windows.

## 2. Layering

```
Forms/ + Views/   UI only: show data, collect input, catch BusinessRuleException
      | calls
Services/         Manager classes: ALL business rules live here
      | calls
Data/             Repositories + DbConnectionFactory: the only place SQL appears
      |
SQL Server        Tables (3NF), CHECK constraints, stored procedures

Models/ (+ Models/Enums/) and Interfaces/ are shared by all layers and reference neither WinForms nor SqlClient.
Utilities/        Session, PasswordHasher, BusinessRuleException, CsvExporter
Database/         01_schema.sql, 02_seed.sql, 03_procedures.sql
```

Rules:
- A form never contains SQL and never sets `entity.Status = ...` directly; it calls a manager method.
- A manager never touches a control or `MessageBox`.
- Repositories return model objects, never `DataTable`, to the layers above (a `DataTable` is acceptable only inside a report repository feeding a grid).

## 3. OOP and SOLID: make every principle visible

The app is graded on OOP, so each principle needs code someone can point to.

- **Encapsulation:** private setters on state; transitions through methods that validate and throw.
  ```csharp
  public void SendToMaintenance()
  {
      if (Status == EquipmentStatus.Retired || Status == EquipmentStatus.Lost)
          throw new BusinessRuleException($"{AssetTag} is {Status} and cannot go to maintenance.");
      Status = EquipmentStatus.UnderMaintenance;
  }
  ```
- **Inheritance:** `abstract class User` -> `Admin`, `Staff`, `Borrower`; `abstract class EquipmentReport` -> `ConditionReport`, `DamageReport`.
- **Polymorphism:** `user.CanAccess(AppModule module)` overridden per role and used by `MainForm` to show/hide nav buttons; `ReportBase.Generate(filter)` overridden per report; `IPenaltyPolicy.Calculate(...)`.
- **Abstraction:** `IRepository<T>`, `IPenaltyPolicy`, `IReportExporter`, `IRefreshable`; UI depends on interfaces.
- **SRP:** one manager per area (User, Equipment, Reservation, Checkout, Return, Maintenance, Report).
- **OCP:** a new report or penalty rule = a new class, no edits to existing ones.
- **DIP:** construct repositories and managers once in `Program.cs` (composition root) and pass them into form constructors. No `new SqlConnection` inside forms.

Patterns to use and name in documentation: Repository, Factory (`UserFactory` by role), Strategy (`IPenaltyPolicy`), Template Method (`ReportBase`), manual Dependency Injection.

## 4. ADO.NET patterns

Connection string lives in `App.config` and is read with `ConfigurationManager` (add a reference to `System.Configuration`).

```xml
<connectionStrings>
  <add name="EquipmentDb" connectionString="Server=.\SQLEXPRESS;Database=EquipmentDb;Integrated Security=True;" providerName="System.Data.SqlClient" />
</connectionStrings>
```

```csharp
public sealed class DbConnectionFactory
{
    private readonly string connectionString =
        ConfigurationManager.ConnectionStrings["EquipmentDb"].ConnectionString;

    public SqlConnection Create() => new SqlConnection(connectionString);
}
```

Queries: always `using` blocks, always parameters with explicit types, never string concatenation.

```csharp
public Equipment GetById(int id)
{
    using (SqlConnection connection = factory.Create())
    using (SqlCommand command = new SqlCommand(
        "SELECT EquipmentId, AssetTag, Name, Status, ... FROM Equipment WHERE EquipmentId = @Id", connection))
    {
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        connection.Open();
        using (SqlDataReader reader = command.ExecuteReader())
        {
            return reader.Read() ? Map(reader) : null;
        }
    }
}
```

- Nullable columns: `reader.IsDBNull(i) ? (DateTime?)null : reader.GetDateTime(i)`; when writing, `(object)value ?? DBNull.Value`.
- Enums: store as the string name matching the table's `CHECK` list; map with `Enum.Parse`.
- Multi-table operations (checkout, return, completing maintenance) run in ONE `SqlTransaction` or one stored procedure:

```csharp
using (SqlConnection connection = factory.Create())
{
    connection.Open();
    using (SqlTransaction transaction = connection.BeginTransaction())
    {
        try
        {
            // insert Checkout, CheckoutItems, ConditionReports; update Equipment status; insert history
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
```

## 5. Business rules for the equipment system

Enforce these in managers (and, where noted, in the database too):

- **Statuses** - Equipment: Available, Reserved, CheckedOut, UnderMaintenance, Lost, Retired. Reservation: Pending, Approved, Declined, Cancelled, Waitlisted, Fulfilled. Maintenance: Reported, Scheduled, InProgress, Completed, Cancelled. C# enum names must match the database `CHECK` values.
- **Availability / no overlap:** two periods overlap when `existing.Start < newEnd && existing.End > newStart`. Check against Approved reservations AND Active checkouts. For quantity-tracked items, the sum of booked quantity in the overlapping period plus the request must not exceed `QuantityOnHand`.
- **Blocked items:** UnderMaintenance, Lost and Retired items can't be reserved or checked out.
- **Borrower eligibility at checkout:** status Active, active items < MaxItems, no overdue checkouts, no unresolved damage reports.
- **Dates:** return/due date must be after pickup/checkout date; pickup can't be in the past; no duplicate request for the same borrower + item + period.
- **Overdue is computed, not stored:** `Status == Active && DueDate < DateTime.Today`; `OverdueDays = (DateTime.Today - DueDate.Date).Days`. Penalty comes from `IPenaltyPolicy` using PolicySettings (per-day rate, grace days).
- **Return outcome:** condition fine -> Available; damaged or missing accessories -> UnderMaintenance + auto-create a MaintenanceRequest (Reported) + DamageReport; lost -> Lost.
- **Maintenance flow:** Reported -> Scheduled -> InProgress -> Completed; Cancelled allowed from any state before Completed. Equipment stays UnderMaintenance while a request is open; on Completed set Available (or Retired if beyond repair) and record an Inspection condition report.
- **Audit:** every change to status, condition, custody or location writes an EquipmentHistory row (who, when, old, new, reason). Suspend/reinstate writes BorrowerStatusLog with a required reason.

## 6. Forms and views

- **Constructor injection:** views receive the managers they need. Replace any `GetView<T>() where T : new()` with a factory method in `MainForm` that builds each view with its dependencies, cached per type.
- **Refresh on show:** views implement `IRefreshable.RefreshData()`; `MainForm.ShowView` calls it so grids and dashboard counts are current.
- **Role-based navigation:** `MainForm(User currentUser, ...)` hides nav buttons where `!currentUser.CanAccess(module)`. The role comes from the database after login, never from a dropdown.
- **Validation:** use `ErrorProvider` per field + a summary `MessageBox` on save; validate in the form for format (required, numeric, date order) and in the manager for rules. Disable buttons that can't apply (e.g., Approve when no Pending request is selected).
- **User feedback:** catch `BusinessRuleException` and show its message with `MessageBoxIcon.Warning`; show success briefly (status label or MessageBox). Confirm destructive-looking actions (Retire, Suspend, Cancel) with Yes/No.
- **Grids:** bind `DataGridView.DataSource` to a `BindingList<T>` or `BindingSource`; set `AutoGenerateColumns = false` when columns are defined in the designer and map with `DataPropertyName`. Keep `UiTheme.StyleGrid` and status badges.
- **Dynamic checklists:** build accessory checklists from data (`CheckedListBox`), never hard-coded checkboxes per equipment type.
- **Photos:** `OpenFileDialog` -> copy into an app `Photos/` folder with a unique name -> store the relative path; load with `Image.FromStream` on a copied `MemoryStream` so the file isn't locked.
- **Printing:** checkout slips and reports via `PrintDocument` + `PrintPreviewDialog`; "Microsoft Print to PDF" covers PDF without extra libraries.
- **CSV export:** `SaveFileDialog` + `StreamWriter` with UTF-8; quote fields containing commas, quotes or newlines.
- **Long work off the UI thread:** for slow queries use `async` handlers with `await Task.Run(...)` or ADO.NET `*Async` methods; disable the button while running.

## 7. Login and security

- Hash passwords with a random 16-byte salt and PBKDF2: `new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256)` (this overload exists from .NET Framework 4.7.2). Store hash and salt; compare with a constant-time loop.
- Never log or display passwords; generic "Invalid username or password" message.
- `Session.CurrentUser` holds the logged-in user; the issuing staff on a checkout comes from it, not from a text box.

## 8. Crash-proofing

In `Program.Main`, before `Application.Run`:

```csharp
Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
Application.ThreadException += (s, e) => ErrorReporter.Show(e.Exception);
AppDomain.CurrentDomain.UnhandledException += (s, e) => ErrorReporter.Show(e.ExceptionObject as Exception);
```

`ErrorReporter` shows a friendly message (and the detail for SqlException connection failures: "Cannot reach the database - check SQL Server is running and the connection string in App.config").

## 9. Conventions

- PascalCase for classes, methods, properties, constants; camelCase for locals and parameters; `_camelCase` or plain camelCase for private fields - pick one and keep it.
- Control names keep the existing style: `PurposeTypeName` (`SearchTextBox`, `EquipmentGrid`, `SaveButton`).
- One class per file; file name = class name; namespace `EquipCheckoutMaintenance_System` (+ `.Models`, `.Services`, `.Data` if sub-namespaces are used consistently).
- XML doc comments on public manager methods (they feed the class diagram and documentation).
- Small commits with conventional messages: `feat(checkout): block overlapping reservations`, `fix(return): set UnderMaintenance on damage`.

## 10. Before you call a change done

- [ ] No C# 8+ syntax; no new NuGet packages without agreement.
- [ ] No SQL outside `Data/`; all SQL parameterized; multi-table writes in a transaction.
- [ ] Rule violations throw `BusinessRuleException`; the form catches and shows them.
- [ ] History rows written for every status/condition/custody change; nothing deleted.
- [ ] Designer files untouched except designer-generated changes; new `.cs` files added to the `.csproj` (old-style projects don't include files automatically).
- [ ] Any schema change is reflected in `Database/*.sql` and noted for the ERD.
- [ ] State whether the code was built and run; if not (e.g., on Linux), list the manual test steps for Windows.
