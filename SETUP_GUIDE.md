# Rental Property Management System - Complete Setup Guide

## Table of Contents
1. [Project Structure](#project-structure)
2. [Prerequisites](#prerequisites)
3. [Installation Steps](#installation-steps)
4. [Database Setup](#database-setup)
5. [Running the Application](#running-the-application)
6. [API Endpoints](#api-endpoints)
7. [Frontend Usage](#frontend-usage)
8. [Troubleshooting](#troubleshooting)

## Project Structure

```
RentalProperty.API/
│
├── RentalProperty.API/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── PropertyController.cs
│   │   ├── BookingController.cs
│   │   └── AdminController.cs
│   ├── Program.cs
│   ├── appsettings.json
│   └── appsettings.Development.json
│
├── RentalProperty.Application/
│   ├── DTOs/
│   │   ├── AuthDto.cs
│   │   ├── PropertyDto.cs
│   │   ├── BookingDto.cs
│   │   └── ApiResponseDto.cs
│   ├── Interfaces/
│   │   ├── IRepository.cs
│   │   ├── IAuthService.cs
│   │   ├── IPropertyService.cs
│   │   └── IBookingService.cs
│   └── Services/
│       ├── AuthService.cs
│       ├── PropertyService.cs
│       └── BookingService.cs
│
├── RentalProperty.Domain/
│   └── Entities/
│       ├── User.cs
│       ├── Property.cs
│       └── Booking.cs
│
├── RentalProperty.Infrastructure/
│   ├── Data/
│   │   └── AppDbContext.cs
│   └── Repositories/
│       └── Repository.cs
│
├── Frontend/
│   ├── index.html
│   ├── login.html
│   ├── register.html
│   ├── properties.html
│   ├── booking.html
│   ├── owner-dashboard.html
│   ├── add-property.html
│   ├── admin-dashboard.html
│   ├── css/
│   │   └── style.css
│   └── js/
│       └── app.js
│
└── RentalProperty.sln
```

## Prerequisites

Before you begin, ensure you have the following installed:

- **.NET 8 SDK** - Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
- **SQL Server 2019 or later** (or SQL Server Express LocalDB)
- **Visual Studio 2022** or **Visual Studio Code** with C# extension
- **Git** (optional, for version control)
- A modern web browser (Chrome, Firefox, Edge, Safari)

### Verify Installation

```bash
dotnet --version
# Output should show: 8.0.x or higher
```

## Installation Steps

### Step 1: Install NuGet Packages

Open Visual Studio Package Manager Console and run these commands:

```powershell
# For RentalProperty.Infrastructure
Install-Package Microsoft.EntityFrameworkCore -Version 8.0.0
Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 8.0.0
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 8.0.0
Install-Package BCrypt.Net-Next -Version 4.0.3

# For RentalProperty.Application
Install-Package Microsoft.IdentityModel.Tokens -Version 7.0.0
Install-Package System.IdentityModel.Tokens.Jwt -Version 7.0.0

# For RentalProperty.API
Install-Package Microsoft.AspNetCore.Authentication.JwtBearer -Version 8.0.0
Install-Package Swashbuckle.AspNetCore -Version 6.4.0
```

### Step 2: Set Project References

Ensure each project references the correct dependencies:

**RentalProperty.API references:**
- RentalProperty.Application
- RentalProperty.Domain
- RentalProperty.Infrastructure

**RentalProperty.Application references:**
- RentalProperty.Domain

**RentalProperty.Infrastructure references:**
- RentalProperty.Application
- RentalProperty.Domain

**RentalProperty.Domain:** No dependencies (only .NET)

### Step 3: Verify Configuration Files

Check that `appsettings.json` in RentalProperty.API contains:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=RentalPropertyDB;Integrated Security=True;TrustServerCertificate=True"
  },
  "JwtSettings": {
    "Secret": "your-very-secret-key-change-this-in-production-minimum-32-characters",
    "Issuer": "RentalPropertyApp",
    "Audience": "RentalPropertyAppUsers",
    "ExpirationMinutes": 60
  }
}
```

**⚠️ Important:** Change the JWT Secret in production to a secure random string!

## Database Setup

### Step 1: Create EF Core Migrations

Open Package Manager Console and set **RentalProperty.Infrastructure** as the default project:

```powershell
# Create initial migration
Add-Migration InitialCreate

# Apply migration to database
Update-Database
```

This will:
- Create the RentalPropertyDB database
- Create all tables (Users, Properties, Bookings)
- Set up relationships and constraints

### Step 2: Verify Database Creation

1. Open **SQL Server Management Studio** (SSMS) or **SQL Server Object Explorer** in Visual Studio
2. Connect to `(localdb)\MSSQLLocalDB`
3. Verify database `RentalPropertyDB` exists with tables:
   - Users
   - Properties
   - Bookings

### Step 3: (Optional) Seed Sample Data

Create a new migration for sample data:

```powershell
Add-Migration SeedSampleData
```

## Running the Application

### Step 1: Start the Backend

1. Open the solution in Visual Studio
2. Set **RentalProperty.API** as the startup project
3. Press **F5** or click **Run**
4. The API should start on `https://localhost:5001` or `http://localhost:5000`

**Expected output:**
```
Listening on: https://localhost:5001
Application started. Press Ctrl+C to shut down.
```

### Step 2: Verify API is Running

Open your browser and navigate to:
```
https://localhost:5001/swagger/index.html
```

You should see the Swagger UI with all API endpoints documented.

### Step 3: Run Frontend

1. Navigate to the `Frontend` folder
2. Open `index.html` in a web browser, or
3. Use a local HTTP server:

```bash
# Using Python 3
python -m http.server 8000

# Using Node.js (http-server)
npm install -g http-server
http-server -p 8080
```

Access the frontend at:
- `http://localhost:8000` (if using Python)
- `http://localhost:8080` (if using http-server)

## API Endpoints

### Authentication Endpoints

```http
POST /api/auth/register
POST /api/auth/login
GET /api/auth/user/{id}
```

### Property Endpoints

```http
GET /api/property                    # Get all properties
GET /api/property/active             # Get active properties
GET /api/property/{id}               # Get property by ID
GET /api/property/owner/me           # Get current user's properties (requires auth)
GET /api/property/owner/{ownerId}    # Get properties by owner
POST /api/property                   # Create property (requires Owner/Admin role)
PUT /api/property/{id}               # Update property (requires Owner/Admin role)
DELETE /api/property/{id}            # Delete property (requires Owner/Admin role)
PUT /api/property/{id}/status        # Toggle property status (Admin only)
```

### Booking Endpoints

```http
GET /api/booking                     # Get all bookings (Admin only)
GET /api/booking/{id}                # Get booking by ID
GET /api/booking/property/{propertyId}    # Get bookings for property
GET /api/booking/renter/me           # Get current user's bookings
GET /api/booking/pending/me          # Get pending bookings for owner
POST /api/booking                    # Create booking (requires Renter/Admin role)
PUT /api/booking/{id}/status         # Update booking status (requires Owner/Admin role)
DELETE /api/booking/{id}             # Cancel booking
```

### Admin Endpoints

```http
GET /api/admin/users                 # Get all users (Admin only)
GET /api/admin/properties            # Get all properties (Admin only)
GET /api/admin/bookings              # Get all bookings (Admin only)
PUT /api/admin/users/{id}/status     # Toggle user status (Admin only)
GET /api/admin/statistics            # Get dashboard statistics (Admin only)
```

## Frontend Usage

### Home Page (`index.html`)
- Welcome page with feature overview
- Links to login and property browsing

### Registration (`register.html`)
- Create account as Renter or Owner
- Email validation
- Password confirmation

### Login (`login.html`)
- Login with email and password
- Automatic redirect based on user role

### Browse Properties (`properties.html`)
- View all active properties
- Search properties
- View property details
- Book a property

### My Bookings (`booking.html`)
- View all personal bookings
- Check booking status
- Cancel pending bookings

### Owner Dashboard (`owner-dashboard.html`)
- View statistics
- Manage properties
- View and approve/reject bookings

### Add Property (`add-property.html`)
- Add new rental property
- Set price, rooms, amenities

### Admin Dashboard (`admin-dashboard.html`)
- View all users
- View all properties
- View all bookings
- Manage user/property status

## User Roles and Permissions

### Renter
- Browse properties
- Make bookings
- View own bookings
- Cancel bookings

### Owner
- Add properties
- Edit properties
- Delete properties
- Approve/reject bookings
- View property bookings

### Admin
- View all users
- Toggle user active status
- View all properties
- Toggle property status
- View all bookings
- View system statistics

## Default Test Accounts

After running migrations, you can create test accounts:

**Admin Account:**
```
Email: admin@example.com
Password: Admin@123
Role: Admin
```

**Owner Account:**
```
Email: owner@example.com
Password: Owner@123
Role: Owner
```

**Renter Account:**
```
Email: renter@example.com
Password: Renter@123
Role: Renter
```

To create these accounts:
1. Go to `http://localhost:8000/register.html`
2. Fill in the registration form
3. Select appropriate role

## JWT Token Information

- **Token Expiration:** 60 minutes (development), configurable in appsettings
- **Token Location:** Sent in `Authorization: Bearer <token>` header
- **Token Format:** JwtBearer
- **Signing Algorithm:** HMAC SHA256

## Troubleshooting

### Issue: Database Connection Error

**Error:** `Cannot open database "RentalPropertyDB" requested by the login`

**Solution:**
1. Ensure SQL Server (LocalDB) is installed
2. Check connection string in appsettings.json
3. Run migrations again: `Update-Database`

### Issue: CORS Error in Frontend

**Error:** `Access to XMLHttpRequest has been blocked by CORS policy`

**Solution:**
1. Backend CORS is already configured in Program.cs
2. Ensure frontend is running on correct port
3. Check that API base URL in frontend matches backend URL

### Issue: JWT Token Invalid

**Error:** `The token is invalid`

**Solution:**
1. Ensure JWT Secret in appsettings matches the key used in AuthService
2. Check token expiration
3. Verify token is in correct format: `Bearer <token>`

### Issue: Port Already in Use

**Error:** `The address http://localhost:5000 is already in use`

**Solution:**
```bash
# Find process using port 5000 (Windows)
netstat -ano | findstr :5000

# Kill process (Windows)
taskkill /PID <PID> /F

# On Mac/Linux
lsof -ti:5000 | xargs kill -9
```

### Issue: EF Core Migrations Failed

**Error:** `The migrations assembly in the target project does not match the migrations assembly`

**Solution:**
1. Delete Migrations folder in RentalProperty.Infrastructure
2. Clean solution
3. Rebuild solution
4. Run `Add-Migration InitialCreate` again

## Performance Optimization Tips

1. **Implement Pagination:** Add skip/take parameters to list endpoints
2. **Add Caching:** Use Redis for frequently accessed data
3. **Lazy Loading:** Configure EF Core lazy loading for navigation properties
4. **Indexing:** Add database indexes on frequently queried columns
5. **Async/Await:** Already implemented throughout the API

## Security Recommendations

1. **Change JWT Secret:** Use a strong, random string in production
2. **Enable HTTPS:** Set `RequireHttpsMetadata = true` in production
3. **Validate Input:** Add data validation attributes to DTOs
4. **Rate Limiting:** Implement rate limiting for API endpoints
5. **SQL Injection:** Use parameterized queries (already done with EF Core)
6. **Password Hashing:** Use BCrypt for password hashing (already implemented)

## Deployment

### Deploy to Azure

1. Create Azure App Service
2. Create Azure SQL Database
3. Update connection string
4. Publish API to App Service
5. Host frontend on Azure Static Web Apps

### Deploy to IIS

1. Publish ASP.NET Core application
2. Install hosting bundle
3. Create app pool
4. Configure application in IIS

## Support and Documentation

- **EF Core Docs:** [docs.microsoft.com/ef-core](https://docs.microsoft.com/en-us/ef/core/)
- **ASP.NET Core Docs:** [docs.microsoft.com/aspnet](https://docs.microsoft.com/en-us/aspnet/)
- **JWT Documentation:** [tools.ietf.org/html/rfc7519](https://tools.ietf.org/html/rfc7519)
- **Bootstrap Docs:** [getbootstrap.com](https://getbootstrap.com/)

## License

This project is provided as-is for educational purposes.

---

**Last Updated:** 2024
**Version:** 1.0.0
