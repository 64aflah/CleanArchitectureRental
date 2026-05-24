# Rental Property Management System

A complete beginner-friendly ASP.NET Core Web API with Clean Architecture for managing rental properties. Build with .NET 8, Entity Framework Core, JWT Authentication, and responsive Bootstrap UI.

## 🎯 Project Overview

This is a full-stack rental property management system featuring:

- **Backend:** ASP.NET Core 8 Web API with Clean Architecture
- **Database:** SQL Server with Entity Framework Core (Code First)
- **Authentication:** JWT-based role-based access control
- **Frontend:** Responsive HTML5, CSS3, Bootstrap 5, and JavaScript
- **Architecture:** Domain-Driven Design with Repository Pattern

## ✨ Key Features

### Authentication & Authorization
- ✅ User registration (Renter, Owner, Admin roles)
- ✅ JWT-based login
- ✅ Role-based access control (RBAC)
- ✅ Secure password hashing with BCrypt

### Property Management
- ✅ List properties
- ✅ Search and filter properties
- ✅ Add new properties (Owner)
- ✅ Edit properties (Owner)
- ✅ Delete properties (Owner)
- ✅ Admin property management

### Booking System
- ✅ Request property bookings (Renter)
- ✅ Approve/Reject bookings (Owner)
- ✅ View booking status
- ✅ Cancel bookings
- ✅ Admin booking oversight

### Dashboards
- ✅ Renter: Browse and manage bookings
- ✅ Owner: Manage properties and bookings
- ✅ Admin: System-wide statistics and management

## 🏗️ Clean Architecture

```
Domain Layer
  ↓ (contains business entities)
Application Layer
  ↓ (contains business logic, services, DTOs)
Infrastructure Layer
  ↓ (contains data access, repositories, EF Core)
API Layer
  ↓ (contains controllers, endpoints)
Frontend Layer
  ↓ (contains HTML, CSS, JavaScript)
```

## 📋 Prerequisites

- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download)
- **SQL Server 2019+** or **SQL Server Express LocalDB**
- **Visual Studio 2022** Community Edition or later
- **Modern Web Browser** (Chrome, Firefox, Edge, Safari)
- **Git** (optional)

## 🚀 Quick Start

### 1. Clone or Download Project

```bash
cd RentalProperty.API
```

### 2. Install NuGet Packages

Open **Package Manager Console** in Visual Studio and follow instructions in [PACKAGE_INSTALLATION.md](PACKAGE_INSTALLATION.md)

### 3. Create Database

In **Package Manager Console**:

```powershell
# Make sure RentalProperty.Infrastructure is default project
Add-Migration InitialCreate
Update-Database
```

### 4. Run Backend

Press **F5** in Visual Studio or:

```bash
dotnet run --project RentalProperty.API
```

Backend will start at: `https://localhost:5001`

### 5. Run Frontend

Navigate to `Frontend` folder and open `index.html` in browser, or use a local server:

```bash
cd Frontend
python -m http.server 8000
```

Frontend available at: `http://localhost:8000`

## 📚 Documentation

- **[SETUP_GUIDE.md](SETUP_GUIDE.md)** - Comprehensive setup instructions
- **[PACKAGE_INSTALLATION.md](PACKAGE_INSTALLATION.md)** - NuGet package installation
- **[MIGRATIONS_GUIDE.md](MIGRATIONS_GUIDE.md)** - Database migration commands
- **[API_DOCUMENTATION.md](API_DOCUMENTATION.md)** - Complete API endpoint reference

## 🔑 Test Accounts

After registration, create test accounts:

**Admin:**
- Email: `admin@example.com`
- Password: `Admin@123`

**Property Owner:**
- Email: `owner@example.com`
- Password: `Owner@123`

**Renter:**
- Email: `renter@example.com`
- Password: `Renter@123`

## 📁 Project Structure

```
RentalProperty.API/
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
│   ├── Migrations/
│   │   └── [Migration files]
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
├── RentalProperty.sln
├── SETUP_GUIDE.md
├── PACKAGE_INSTALLATION.md
├── MIGRATIONS_GUIDE.md
├── API_DOCUMENTATION.md
└── README.md
```

## 🔐 User Roles

### Renter
- Browse available properties
- Make booking requests
- View booking status
- Manage own bookings

### Owner
- Add/Edit/Delete properties
- Manage property listings
- Approve or reject booking requests
- View property bookings

### Admin
- View all users and toggle status
- Manage all properties
- Oversee all bookings
- View system statistics

## 🛠️ Technology Stack

### Backend
- **Framework:** ASP.NET Core 8.0
- **Database:** SQL Server / LocalDB
- **ORM:** Entity Framework Core 8.0
- **Authentication:** JWT Bearer
- **API Documentation:** Swagger/OpenAPI

### Frontend
- **UI Framework:** Bootstrap 5.3
- **Styling:** Custom CSS3
- **JavaScript:** Vanilla ES6+
- **Storage:** LocalStorage for JWT tokens

### Development
- **IDE:** Visual Studio 2022
- **Version Control:** Git
- **Package Manager:** NuGet

## 📖 API Endpoints Summary

### Authentication
```
POST   /api/auth/register       - Register new user
POST   /api/auth/login          - Login and get JWT token
GET    /api/auth/user/{id}      - Get user by ID
```

### Properties
```
GET    /api/property            - Get all properties
GET    /api/property/active     - Get active properties
GET    /api/property/{id}       - Get property details
GET    /api/property/owner/me   - Get my properties (Auth required)
POST   /api/property            - Create property (Owner/Admin)
PUT    /api/property/{id}       - Update property (Owner/Admin)
DELETE /api/property/{id}       - Delete property (Owner/Admin)
```

### Bookings
```
GET    /api/booking/{id}                - Get booking details
GET    /api/booking/renter/me           - Get my bookings (Auth)
GET    /api/booking/pending/me          - Get pending bookings (Owner)
POST   /api/booking                     - Create booking (Renter)
PUT    /api/booking/{id}/status         - Update status (Owner)
DELETE /api/booking/{id}                - Cancel booking
```

### Admin
```
GET    /api/admin/users         - Get all users
GET    /api/admin/properties    - Get all properties
GET    /api/admin/bookings      - Get all bookings
GET    /api/admin/statistics    - Get system stats
PUT    /api/admin/users/{id}/status - Toggle user status
```

## 🔍 API Testing

Use any of these tools to test API endpoints:

- **Postman:** https://www.postman.com/
- **Thunder Client:** VS Code extension
- **Swagger UI:** Built-in at `https://localhost:5001/swagger`
- **curl:** Command-line tool

## 🐛 Troubleshooting

### Build Errors
1. Clean solution: `Build → Clean Solution`
2. Rebuild: `Build → Rebuild Solution`
3. Check NuGet packages are installed (see PACKAGE_INSTALLATION.md)

### Database Issues
1. Ensure SQL Server is running
2. Check connection string in appsettings.json
3. Run migrations: `Update-Database`

### CORS Errors
- Backend CORS is already configured
- Ensure frontend runs on correct URL
- Check API base URL in frontend/js/app.js

### Port Already in Use
```bash
# Windows
netstat -ano | findstr :5000
taskkill /PID <PID> /F

# Mac/Linux
lsof -ti:5000 | xargs kill -9
```

## 📝 Code Examples

### Create a Property (C#)

```csharp
var property = new Property
{
    Title = "Beautiful Apartment",
    Address = "123 Main St",
    Price = 1500,
    Bedrooms = 2,
    Bathrooms = 1,
    OwnerId = currentUserId
};
await propertyRepository.AddAsync(property);
```

### Fetch Properties (JavaScript)

```javascript
const response = await fetch('http://localhost:5000/api/property/active');
const data = await response.json();
if (data.success) {
    console.log(data.data); // Array of properties
}
```

### Create Booking (JavaScript)

```javascript
const booking = {
    propertyId: 1,
    moveInDate: '2024-02-01T00:00:00Z',
    moveOutDate: '2024-03-01T00:00:00Z',
    notes: 'Interested in this property'
};

const response = await fetch('http://localhost:5000/api/booking', {
    method: 'POST',
    headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
    },
    body: JSON.stringify(booking)
});
```

## 🎓 Learning Resources

- **EF Core:** https://docs.microsoft.com/en-us/ef/core/
- **ASP.NET Core:** https://docs.microsoft.com/en-us/aspnet/
- **JWT Auth:** https://tools.ietf.org/html/rfc7519
- **Bootstrap:** https://getbootstrap.com/
- **JavaScript:** https://javascript.info/

## 🚀 Deployment

### Azure Deployment
1. Create Azure App Service
2. Create Azure SQL Database
3. Update connection string in appsettings.json
4. Publish API to App Service
5. Host frontend on Azure Static Web Apps

### IIS Deployment
1. Publish ASP.NET Core app
2. Install .NET Hosting Bundle
3. Create application pool in IIS
4. Configure and publish

## 🔒 Security Recommendations

- ✅ Change JWT Secret in production
- ✅ Enable HTTPS in production
- ✅ Use strong, random passwords
- ✅ Implement rate limiting
- ✅ Add input validation
- ✅ Use parameterized queries (EF Core default)
- ✅ Hash passwords with BCrypt (implemented)

## 📊 Performance Optimization

- Implement pagination for large datasets
- Add caching with Redis
- Use database indexes
- Optimize database queries
- Implement lazy loading for relationships

## 🤝 Contributing

Contributions are welcome! Please:
1. Fork the repository
2. Create feature branch
3. Make changes
4. Submit pull request

## 📄 License

This project is provided as-is for educational purposes.

## 💬 Support

For issues or questions:
1. Check documentation files
2. Review API_DOCUMENTATION.md
3. Check troubleshooting sections
4. Consult official framework docs

## 📅 Changelog

### Version 1.0.0 (Initial Release)
- ✅ Complete backend API with Clean Architecture
- ✅ Full authentication and authorization system
- ✅ Property management system
- ✅ Booking system with approval workflow
- ✅ Admin dashboard
- ✅ Responsive Bootstrap UI
- ✅ Complete documentation

---

**Happy Coding! 🎉**

Built with ❤️ using ASP.NET Core, Entity Framework Core, and Bootstrap

**Last Updated:** 2024 | **Version:** 1.0.0
