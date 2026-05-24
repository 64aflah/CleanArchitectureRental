# Project Architecture Overview

## System Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                          FRONTEND LAYER                          │
│                    (HTML, CSS, JavaScript)                       │
│                                                                  │
│  ┌─────────┬──────────┬────────┬────────┬────────┬──────────┐  │
│  │ Login   │ Register │Browse  │Bookings│ Owner  │  Admin   │  │
│  │  Page   │  Page    │Props   │ Page   │Dashboard│Dashboard│  │
│  └─────────┴──────────┴────────┴────────┴────────┴──────────┘  │
│                                                                  │
│              Communicates via REST API (HTTP/HTTPS)             │
└─────────────────────────────────────────────────────────────────┘
                              ↕
                         API GATEWAY
                              ↕
┌─────────────────────────────────────────────────────────────────┐
│                      API LAYER (Controllers)                    │
│                                                                  │
│  ┌──────────────┬──────────────┬───────────┬──────────────┐    │
│  │AuthController│PropertyCtrlr │BookingCtrlr│AdminCtrlr   │    │
│  │              │              │           │             │    │
│  │ - Register   │ - Get All    │ - Get All │ - Statistics│    │
│  │ - Login      │ - Get Active │ - Get By  │ - Get Users │    │
│  │ - Get User   │ - Get By ID  │ Property  │ - Get Props │    │
│  │              │ - Create     │ - Get By  │ - Get Bookng│    │
│  │              │ - Update     │ Renter    │ - Toggle    │    │
│  │              │ - Delete     │ - Create  │   Status    │    │
│  │              │ - Toggle     │ - Update  │             │    │
│  │              │              │ - Delete  │             │    │
│  └──────────────┴──────────────┴───────────┴──────────────┘    │
│                                                                  │
│  JWT Token Validation | Authorization | CORS Middleware       │
└─────────────────────────────────────────────────────────────────┘
                              ↕
┌─────────────────────────────────────────────────────────────────┐
│                   APPLICATION LAYER (Services)                  │
│                                                                  │
│  ┌───────────────┬──────────────┬───────────────────────────┐   │
│  │ AuthService   │PropertyService│ BookingService          │   │
│  │               │              │                         │   │
│  │ - Register    │ - Get All    │ - Get All              │   │
│  │ - Login       │ - Get Active │ - Get By ID            │   │
│  │ - Validate    │ - Get By ID  │ - Get By Property      │   │
│  │ - Generate    │ - Create     │ - Get By Renter        │   │
│  │   JWT         │ - Update     │ - Get Pending          │   │
│  │ - Hash Pass   │ - Delete     │ - Create               │   │
│  │               │ - Toggle     │ - Update Status        │   │
│  │               │   Status     │ - Cancel               │   │
│  └───────────────┴──────────────┴───────────────────────────┘   │
│                                                                  │
│  DTOs: AuthDto | PropertyDto | BookingDto | ApiResponseDto    │
│  Interfaces: IAuthService | IPropertyService | IBookingService │
└─────────────────────────────────────────────────────────────────┘
                              ↕
┌─────────────────────────────────────────────────────────────────┐
│                INFRASTRUCTURE LAYER (Data Access)               │
│                                                                  │
│  ┌──────────────────────────────────────────────────────────┐   │
│  │              AppDbContext (EF Core)                      │   │
│  │                                                          │   │
│  │  DbSet<User>       DbSet<Property>   DbSet<Booking>    │   │
│  │   - Users            - Properties      - Bookings       │   │
│  └──────────────────────────────────────────────────────────┘   │
│                              ↕                                  │
│  ┌──────────────────────────────────────────────────────────┐   │
│  │         Generic Repository<T>                           │   │
│  │                                                          │   │
│  │  - GetByIdAsync()      - FindAsync()    - DeleteAsync() │   │
│  │  - GetAllAsync()       - ExistsAsync()  - SaveChanges() │   │
│  │  - AddAsync()          - UpdateAsync()                  │   │
│  └──────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────┘
                              ↕
┌─────────────────────────────────────────────────────────────────┐
│                   DOMAIN LAYER (Entities)                       │
│                                                                  │
│  ┌──────────────┐   ┌──────────────┐   ┌──────────────┐        │
│  │    User      │   │   Property   │   │   Booking    │        │
│  ├──────────────┤   ├──────────────┤   ├──────────────┤        │
│  │- Id          │   │- Id          │   │- Id          │        │
│  │- Name        │   │- Title       │   │- PropertyId  │        │
│  │- Email       │   │- Description │   │- RenterId    │        │
│  │- PassHash    │   │- Address     │   │- Status      │        │
│  │- Role        │   │- Price       │   │- MoveInDate  │        │
│  │- IsActive    │   │- Bedrooms    │   │- MoveOutDate │        │
│  │- CreatedAt   │   │- Bathrooms   │   │- Notes       │        │
│  │              │   │- Type        │   │- CreatedAt   │        │
│  │  Relations:  │   │- ImageUrl    │   │- UpdatedAt   │        │
│  │ * PropOwner  │   │- IsActive    │   │              │        │
│  │ * Bookings   │   │- OwnerId FK  │   │  Relations:  │        │
│  │              │   │- CreatedAt   │   │ * Property   │        │
│  │              │   │- UpdatedAt   │   │ * Renter     │        │
│  │              │   │              │   │              │        │
│  │              │   │  Relations:  │   └──────────────┘        │
│  │              │   │ * Owner FK   │                            │
│  │              │   │ * Bookings   │                            │
│  └──────────────┘   └──────────────┘                            │
└─────────────────────────────────────────────────────────────────┘
                              ↕
┌─────────────────────────────────────────────────────────────────┐
│                      DATABASE LAYER                             │
│                 (SQL Server / LocalDB)                          │
│                                                                  │
│  ┌──────────┐  ┌──────────────┐  ┌──────────────────┐          │
│  │  Users   │  │  Properties  │  │    Bookings      │          │
│  ├──────────┤  ├──────────────┤  ├──────────────────┤          │
│  │Id        │  │Id            │  │Id                │          │
│  │Name      │  │Title         │  │PropertyId (FK)   │          │
│  │Email     │  │Description   │  │RenterId (FK)     │          │
│  │PassHash  │  │Address       │  │Status            │          │
│  │Role      │  │Price         │  │MoveInDate        │          │
│  │IsActive  │  │Bedrooms      │  │MoveOutDate       │          │
│  │CreatedAt │  │Bathrooms     │  │Notes             │          │
│  │          │  │Type          │  │CreatedAt         │          │
│  │          │  │ImageUrl      │  │UpdatedAt         │          │
│  │          │  │IsActive      │  │                  │          │
│  │          │  │OwnerId (FK)  │  │                  │          │
│  │          │  │CreatedAt     │  │                  │          │
│  │          │  │UpdatedAt     │  │                  │          │
│  └──────────┘  └──────────────┘  └──────────────────┘          │
└─────────────────────────────────────────────────────────────────┘
```

## Data Flow Example: User Registration

```
1. USER ENTERS DATA
   ↓
   Frontend: register.html form
   ↓
2. JAVASCRIPT VALIDATION
   ↓
   Frontend: js/app.js
   ↓
3. SEND TO BACKEND
   ↓
   HTTP POST to /api/auth/register
   ↓
4. ROUTE TO CONTROLLER
   ↓
   AuthController.Register()
   ↓
5. CALL SERVICE
   ↓
   AuthService.RegisterAsync()
   ↓
6. DATA PROCESSING
   ↓
   Hash password with BCrypt
   Create User entity
   ↓
7. PERSIST TO DATABASE
   ↓
   Repository<User>.AddAsync()
   ↓
   AppDbContext.SaveChangesAsync()
   ↓
   SQL Server INSERT
   ↓
8. RETURN RESPONSE
   ↓
   ApiResponseDto { success: true, user: {...} }
   ↓
9. HANDLE IN FRONTEND
   ↓
   JavaScript receives JSON
   Shows success message
   Redirects to login
```

## Authentication Flow with JWT

```
1. LOGIN
   Frontend → POST /api/auth/login
              { email, password }
   ↓
2. VALIDATE CREDENTIALS
   AuthService checks password hash
   ↓
3. GENERATE JWT TOKEN
   - Header: { alg: "HS256", typ: "JWT" }
   - Payload: { userId, email, name, role }
   - Signature: HMAC SHA256
   - Expiration: 60 minutes
   ↓
4. SEND TOKEN TO FRONTEND
   Response: { token, user }
   ↓
5. STORE TOKEN LOCALLY
   localStorage.setItem('token', token)
   ↓
6. SUBSEQUENT REQUESTS
   Frontend includes:
   Headers: { Authorization: "Bearer <token>" }
   ↓
7. VALIDATE TOKEN ON BACKEND
   Program.cs middleware validates
   Checks signature, expiration, claims
   ↓
8. AUTHORIZE REQUEST
   - Is user authenticated?
   - Does user have required role?
   - Route to appropriate controller
   ↓
9. PROCESS REQUEST
   Controller executes with user context
   ↓
10. RETURN RESPONSE
    Response includes data
    User automatically logged in
```

## Role-Based Access Control (RBAC)

```
┌─────────────────────────────────────────────────────────────┐
│                    RENTER                                    │
├─────────────────────────────────────────────────────────────┤
│ ✓ Browse all properties                                     │
│ ✓ Search properties                                         │
│ ✓ Make booking requests                                     │
│ ✓ View own bookings                                         │
│ ✓ Cancel own bookings (if pending)                          │
│ ✗ Cannot create properties                                  │
│ ✗ Cannot approve/reject bookings                            │
│ ✗ Cannot access admin panel                                 │
└─────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────┐
│                    OWNER                                     │
├─────────────────────────────────────────────────────────────┤
│ ✓ Browse all properties                                     │
│ ✓ Create new properties                                     │
│ ✓ Edit own properties                                       │
│ ✓ Delete own properties                                     │
│ ✓ View bookings for own properties                          │
│ ✓ Approve booking requests                                  │
│ ✓ Reject booking requests                                   │
│ ✓ View own profile                                          │
│ ✗ Cannot access other owners' properties                    │
│ ✗ Cannot approve bookings from other properties             │
│ ✗ Cannot access admin panel                                 │
└─────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────┐
│                     ADMIN                                    │
├─────────────────────────────────────────────────────────────┤
│ ✓ Access everything renters can do                          │
│ ✓ Access everything owners can do                           │
│ ✓ View all users                                            │
│ ✓ Deactivate/Activate users                                 │
│ ✓ View all properties                                       │
│ ✓ Deactivate/Activate properties                            │
│ ✓ View all bookings                                         │
│ ✓ Override any booking status                               │
│ ✓ View system statistics                                    │
│ ✓ Full access to admin dashboard                            │
└─────────────────────────────────────────────────────────────┘
```

## API Call Flow

```
Frontend
   ↓
JavaScript fetch()
   ↓
HTTP Request
   ├─ Method: GET/POST/PUT/DELETE
   ├─ URL: http://localhost:5000/api/endpoint
   ├─ Headers:
   │  ├─ Content-Type: application/json
   │  ├─ Authorization: Bearer <token>
   │  └─ (CORS headers)
   └─ Body: JSON data (if POST/PUT)
   ↓
ASP.NET Core Middleware Pipeline
   ├─ CORS Middleware ✓
   ├─ Authentication Middleware ✓
   ├─ Authorization Middleware ✓
   ├─ Routing ✓
   └─ Controller Action
   ↓
Controller
   ├─ Parse request
   ├─ Call Service
   └─ Return response
   ↓
Service
   ├─ Business logic
   ├─ Call Repository
   └─ Return result
   ↓
Repository
   ├─ Query/Insert/Update/Delete
   ├─ Using EF Core
   └─ Database operation
   ↓
Database (SQL Server)
   ├─ Execute query
   └─ Return data
   ↓
Response (JSON)
   ├─ Status Code: 200/201/400/401/404/500
   ├─ Body: { success, message, data }
   └─ Headers
   ↓
Frontend JavaScript
   ├─ Parse JSON
   ├─ Update UI
   └─ Show to user
```

## Project Dependencies

```
RentalProperty.API
    ↓ depends on
RentalProperty.Application
    ├─ depends on
    │  └─ RentalProperty.Domain
    ↓
RentalProperty.Infrastructure
    ├─ depends on
    │  ├─ RentalProperty.Application
    │  └─ RentalProperty.Domain
    ↓
RentalProperty.Domain
    └─ no dependencies (only .NET)

Frontend
    └─ no dependencies (pure HTML/CSS/JS)
```

## Technology Stack Summary

```
┌────────────────────┬──────────────────────────────┐
│     Layer          │      Technology              │
├────────────────────┼──────────────────────────────┤
│  Frontend          │ HTML5, CSS3, Bootstrap 5     │
│                    │ Vanilla JavaScript (ES6+)    │
│  ─────────────────────────────────────────────────│
│  API               │ ASP.NET Core 8.0             │
│                    │ REST Architecture            │
│                    │ Swagger/OpenAPI Docs         │
│  ─────────────────────────────────────────────────│
│  Services          │ C# / .NET 8.0                │
│                    │ Async/Await Pattern          │
│                    │ Dependency Injection         │
│  ─────────────────────────────────────────────────│
│  Data Access       │ Entity Framework Core 8.0    │
│                    │ LINQ Queries                 │
│                    │ Code First Approach          │
│  ─────────────────────────────────────────────────│
│  Authentication    │ JWT (JSON Web Tokens)        │
│                    │ BCrypt Password Hashing      │
│                    │ RBAC (Role-Based Access)     │
│  ─────────────────────────────────────────────────│
│  Database          │ SQL Server / LocalDB         │
│                    │ T-SQL                        │
│  ─────────────────────────────────────────────────│
│  IDE               │ Visual Studio 2022           │
│  ─────────────────────────────────────────────────│
│  Version Control   │ Git                          │
└────────────────────┴──────────────────────────────┘
```

## File Organization

```
Solution Root
│
├── RentalProperty.API/          (API Layer - Entry Point)
│   ├── Controllers/
│   ├── Program.cs               (Configuration & Startup)
│   ├── appsettings.json         (Configuration)
│   └── [Properties/]
│
├── RentalProperty.Application/  (Application Layer - Business Logic)
│   ├── DTOs/                    (Data Transfer Objects)
│   ├── Interfaces/              (Service Contracts)
│   └── Services/                (Business Logic)
│
├── RentalProperty.Domain/       (Domain Layer - Entities)
│   └── Entities/                (Business Models)
│
├── RentalProperty.Infrastructure/  (Infrastructure Layer - Data)
│   ├── Data/                    (DbContext & Configuration)
│   ├── Repositories/            (Data Access)
│   └── Migrations/              (Database Changes)
│
├── Frontend/                    (Presentation Layer - UI)
│   ├── index.html
│   ├── login.html
│   ├── register.html
│   ├── properties.html
│   ├── booking.html
│   ├── owner-dashboard.html
│   ├── add-property.html
│   ├── admin-dashboard.html
│   ├── css/style.css
│   └── js/app.js
│
└── Documentation/
    ├── README.md
    ├── SETUP_GUIDE.md
    ├── QUICK_START.md
    ├── PACKAGE_INSTALLATION.md
    ├── MIGRATIONS_GUIDE.md
    ├── API_DOCUMENTATION.md
    ├── PROJECT_SUMMARY.md
    └── PROJECT_ARCHITECTURE.md (this file)
```

---

This architecture ensures:
- **Separation of Concerns:** Each layer has a specific responsibility
- **Maintainability:** Easy to modify one layer without affecting others
- **Testability:** Services can be tested independently
- **Scalability:** Can add new features without affecting existing code
- **Reusability:** Services can be reused across different controllers
- **Security:** JWT authentication and authorization at each layer

