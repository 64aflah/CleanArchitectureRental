# Database Migrations - Quick Reference

## Initial Migration

When you have the entities and DbContext configured, follow these steps:

### 1. Open Package Manager Console

In Visual Studio:
- Tools → NuGet Package Manager → Package Manager Console

### 2. Set Default Project

Select **RentalProperty.Infrastructure** as the default project in the dropdown.

### 3. Create Initial Migration

```powershell
Add-Migration InitialCreate
```

This creates a migration file in the `Migrations` folder that contains:
- Table creation scripts
- Relationship configurations
- Constraints and indices

### 4. Update Database

```powershell
Update-Database
```

This:
- Executes all pending migrations
- Creates RentalPropertyDB database
- Creates all tables (Users, Properties, Bookings)
- Adds relationships and constraints

## After Making Model Changes

### 1. Update Entity Classes

For example, add a new property to the User entity:

```csharp
public string PhoneNumber { get; set; } = string.Empty;
```

### 2. Create New Migration

```powershell
Add-Migration AddPhoneNumberToUser
```

### 3. Review Migration File

Check the generated migration in `Migrations/YYYYMMDDHHMMSS_AddPhoneNumberToUser.cs` to ensure it's correct.

### 4. Apply Migration

```powershell
Update-Database
```

## Useful Migration Commands

### List All Migrations

```powershell
Get-Migration
```

### Get Migration History

```powershell
Get-Migration -History
```

### Revert Last Migration

```powershell
Update-Database -Migration NameOfPreviousMigration
```

### Remove Last Migration (if not applied to database)

```powershell
Remove-Migration
```

### Create Migration Without Adding Records

```powershell
Add-Migration MigrationName -StartupProject RentalProperty.API
```

## Seeding Data

### Create Seed Migration

```powershell
Add-Migration SeedInitialData
```

### Add Seed Code to Migration

Edit the migration file and add seed data in the `Up` method:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.InsertData(
        table: "Users",
        columns: new[] { "Id", "Name", "Email", "PasswordHash", "Role" },
        values: new object[] { 1, "Admin User", "admin@example.com", "hashed_password", "Admin" }
    );
}
```

### Apply Seed Migration

```powershell
Update-Database
```

## Troubleshooting Migrations

### Error: "Migrations assembly in the target project does not match"

**Solution:**
1. Delete `Migrations` folder
2. Clean solution
3. Rebuild solution
4. Run `Add-Migration InitialCreate` again

### Error: "There are pending model changes"

**Solution:**
```powershell
Add-Migration PendingChanges
```

### Error: "The database does not exist"

**Solution:**
```powershell
Update-Database
```

This will create the database and apply all migrations.

### Error: "No constructor could be found"

**Solution:**
Ensure DbContext has a constructor that accepts `DbContextOptions<AppDbContext>`:

```csharp
public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
```

## Connection String Reference

**Development (LocalDB):**
```
Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RentalPropertyDB;Integrated Security=True;TrustServerCertificate=True
```

**SQL Server:**
```
Server=YOUR_SERVER;Database=RentalPropertyDB;User Id=sa;Password=YourPassword;
```

**Azure SQL Database:**
```
Server=tcp:YOUR_SERVER.database.windows.net,1433;Initial Catalog=RentalPropertyDB;Persist Security Info=False;User ID=YOUR_USER;Password=YOUR_PASSWORD;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

## Migration File Structure

Each migration file contains:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    // Forward changes (creation, updates)
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    // Rollback changes (opposite of Up)
}
```

The `Down` method allows you to rollback the migration if needed.

---

For more information, see the [EF Core Migrations Documentation](https://docs.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
