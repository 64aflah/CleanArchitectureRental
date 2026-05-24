# NuGet Package Installation Instructions

## Quick Installation

Copy and paste these commands into Visual Studio's **Package Manager Console** (Tools → NuGet Package Manager → Package Manager Console).

### For RentalProperty.Infrastructure Project

Set default project to **RentalProperty.Infrastructure**, then run:

```powershell
# Entity Framework Core
Install-Package Microsoft.EntityFrameworkCore -Version 8.0.0
Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 8.0.0
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 8.0.0

# Password Hashing
Install-Package BCrypt.Net-Next -Version 4.0.3
```

### For RentalProperty.Application Project

Set default project to **RentalProperty.Application**, then run:

```powershell
# JWT Token Support
Install-Package System.IdentityModel.Tokens.Jwt -Version 7.0.0
Install-Package Microsoft.IdentityModel.Tokens -Version 7.0.0
```

### For RentalProperty.API Project

Set default project to **RentalProperty.API**, then run:

```powershell
# JWT Authentication
Install-Package Microsoft.AspNetCore.Authentication.JwtBearer -Version 8.0.0

# API Documentation (Swagger)
Install-Package Swashbuckle.AspNetCore -Version 6.4.0
```

### For RentalProperty.Domain Project

No additional packages needed (uses only .NET Framework)

---

## Step-by-Step Installation Guide

### Step 1: Open Package Manager Console

In Visual Studio:
1. Click **Tools** menu
2. Select **NuGet Package Manager**
3. Click **Package Manager Console**

### Step 2: Set Default Project

In the Package Manager Console dropdown, select each project and install packages:

**First:** Select `RentalProperty.Infrastructure`

```powershell
Install-Package Microsoft.EntityFrameworkCore -Version 8.0.0
Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 8.0.0
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 8.0.0
Install-Package BCrypt.Net-Next -Version 4.0.3
```

**Second:** Select `RentalProperty.Application`

```powershell
Install-Package System.IdentityModel.Tokens.Jwt -Version 7.0.0
Install-Package Microsoft.IdentityModel.Tokens -Version 7.0.0
```

**Third:** Select `RentalProperty.API`

```powershell
Install-Package Microsoft.AspNetCore.Authentication.JwtBearer -Version 8.0.0
Install-Package Swashbuckle.AspNetCore -Version 6.4.0
```

### Step 3: Verify Installation

After all installations complete, you should see success messages like:

```
Successfully installed 'Microsoft.EntityFrameworkCore 8.0.0' to [Project]
```

### Step 4: Build Solution

Press **Ctrl+Shift+B** or go to **Build → Build Solution**

The build should now succeed!

---

## Package Descriptions

### Microsoft.EntityFrameworkCore 8.0.0
- **Purpose:** ORM (Object-Relational Mapper) for .NET
- **Used In:** Infrastructure layer for database operations
- **Features:** LINQ queries, change tracking, migrations

### Microsoft.EntityFrameworkCore.SqlServer 8.0.0
- **Purpose:** SQL Server provider for Entity Framework Core
- **Used In:** Infrastructure layer
- **Features:** Enables EF Core to work with SQL Server databases

### Microsoft.EntityFrameworkCore.Tools 8.0.0
- **Purpose:** CLI tools for EF Core migrations
- **Used In:** Development environment
- **Features:** `Add-Migration`, `Update-Database`, `Remove-Migration`

### BCrypt.Net-Next 4.0.3
- **Purpose:** Secure password hashing
- **Used In:** Application layer (AuthService)
- **Features:** One-way encryption, salt generation

### System.IdentityModel.Tokens.Jwt 7.0.0
- **Purpose:** JWT token creation and validation
- **Used In:** Application layer (AuthService)
- **Features:** Token generation, claims management

### Microsoft.IdentityModel.Tokens 7.0.0
- **Purpose:** Token validation support
- **Used In:** Application layer (AuthService)
- **Features:** Security algorithms, key validation

### Microsoft.AspNetCore.Authentication.JwtBearer 8.0.0
- **Purpose:** Middleware for JWT authentication in ASP.NET Core
- **Used In:** API layer (Program.cs middleware)
- **Features:** Automatic token validation, authorization policies

### Swashbuckle.AspNetCore 6.4.0
- **Purpose:** Generates Swagger documentation
- **Used In:** API layer
- **Features:** Interactive API documentation at `/swagger`

---

## Alternative Installation Methods

### Using CLI (Command Line)

Navigate to solution folder and run:

```bash
# From command line in project folders
dotnet add RentalProperty.Infrastructure package Microsoft.EntityFrameworkCore
dotnet add RentalProperty.Infrastructure package Microsoft.EntityFrameworkCore.SqlServer
# ... etc
```

### Using NuGet Package Manager UI

1. Right-click solution → **Manage NuGet Packages for Solution**
2. Click **Browse** tab
3. Search for package name
4. Select projects and click **Install**

---

## Troubleshooting Package Installation

### Issue: "Could not find file or assembly"

**Solution:** Packages may not have been installed properly. 
1. Clean solution: **Build → Clean Solution**
2. Rebuild: **Build → Rebuild Solution**

### Issue: "The type or namespace does not exist"

**Solution:** Add missing using statements or reinstall package:
```powershell
Update-Package -Reinstall
```

### Issue: "Multiple versions found"

**Solution:** Unify versions or reinstall all packages:
```powershell
Update-Package
```

### Issue: Package restore failed

**Solution:** 
1. Delete `.vs` folder in solution directory
2. Close Visual Studio
3. Reopen solution
4. Try installation again

---

## Package Version Notes

- **ASP.NET Core 8.0** released in November 2023
- All packages target **.NET 8.0** for LTS support
- Version compatibility tested for this application
- Do NOT use different major versions (e.g., mixing v7 and v8)

---

## Verify All Packages Installed

In Package Manager Console:

```powershell
# See all installed packages
Get-Package

# See specific package details
Get-Package | Where {$_.Id -like "*EntityFramework*"}
```

---

## After Installation

1. **Build Solution:** Ctrl+Shift+B
2. **Create Database:** 
   - Add-Migration InitialCreate
   - Update-Database
3. **Run Application:** F5

---

For more information:
- NuGet Official: https://www.nuget.org/
- Microsoft Packages: https://www.nuget.org/profiles/Microsoft
- Package Documentation: Each package has docs on nuget.org

**Important:** Always use versions compatible with .NET 8.0!
