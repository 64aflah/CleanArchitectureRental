# API Documentation - Complete Endpoint Reference

## Base URL

```
http://localhost:5000/api
https://localhost:5001/api
```

## Authentication

All protected endpoints require a JWT token in the Authorization header:

```
Authorization: Bearer <token>
```

## Response Format

All responses follow this standard format:

### Success Response

```json
{
    "success": true,
    "message": "Operation successful",
    "data": { ... }
}
```

### Error Response

```json
{
    "success": false,
    "message": "Error message",
    "errors": ["Error detail 1", "Error detail 2"]
}
```

---

## Authentication Endpoints

### Register

**POST** `/auth/register`

Register a new user account.

**Request Body:**
```json
{
    "name": "John Doe",
    "email": "john@example.com",
    "password": "SecurePassword@123",
    "role": "Renter"
}
```

**Response (201 Created):**
```json
{
    "success": true,
    "message": "User registered successfully.",
    "data": {
        "id": 1,
        "name": "John Doe",
        "email": "john@example.com",
        "role": "Renter",
        "isActive": true,
        "createdAt": "2024-01-15T10:30:00Z"
    }
}
```

**Error Response (400 Bad Request):**
```json
{
    "success": false,
    "message": "Email already registered."
}
```

---

### Login

**POST** `/auth/login`

Authenticate user and receive JWT token.

**Request Body:**
```json
{
    "email": "john@example.com",
    "password": "SecurePassword@123"
}
```

**Response (200 OK):**
```json
{
    "success": true,
    "message": "Login successful.",
    "data": {
        "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
        "user": {
            "id": 1,
            "name": "John Doe",
            "email": "john@example.com",
            "role": "Renter",
            "isActive": true,
            "createdAt": "2024-01-15T10:30:00Z"
        }
    }
}
```

**Error Response (401 Unauthorized):**
```json
{
    "success": false,
    "message": "Invalid email or password."
}
```

---

### Get User by ID

**GET** `/auth/user/{id}`

Get user information by ID. No authentication required.

**Parameters:**
- `id` (int) - User ID

**Response (200 OK):**
```json
{
    "success": true,
    "message": "User retrieved successfully",
    "data": {
        "id": 1,
        "name": "John Doe",
        "email": "john@example.com",
        "role": "Renter",
        "isActive": true,
        "createdAt": "2024-01-15T10:30:00Z"
    }
}
```

---

## Property Endpoints

### Get All Properties

**GET** `/property`

Get all properties in the system.

**Response (200 OK):**
```json
{
    "success": true,
    "message": "Properties retrieved successfully",
    "data": [
        {
            "id": 1,
            "title": "Beautiful 2BR Apartment",
            "description": "Modern apartment in downtown area",
            "address": "123 Main St, New York, NY 10001",
            "price": 1500,
            "bedrooms": 2,
            "bathrooms": 1,
            "propertyType": "Apartment",
            "imageUrl": "https://example.com/image.jpg",
            "isActive": true,
            "ownerId": 1,
            "ownerName": "Property Owner",
            "createdAt": "2024-01-15T10:30:00Z",
            "updatedAt": "2024-01-15T10:30:00Z"
        }
    ],
    "totalCount": 1
}
```

---

### Get Active Properties

**GET** `/property/active`

Get only active properties available for booking.

**Response:** Same as Get All Properties

---

### Get Property by ID

**GET** `/property/{id}`

Get a specific property details.

**Parameters:**
- `id` (int) - Property ID

**Response (200 OK):**
```json
{
    "success": true,
    "message": "Property retrieved successfully",
    "data": {
        "id": 1,
        "title": "Beautiful 2BR Apartment",
        ...
    }
}
```

---

### Get My Properties

**GET** `/property/owner/me` ⚠️ *Requires Authentication*

Get all properties owned by the authenticated user.

**Headers:**
```
Authorization: Bearer <token>
```

**Response:** List of property objects

---

### Get Properties by Owner

**GET** `/property/owner/{ownerId}`

Get all properties owned by a specific user.

**Parameters:**
- `ownerId` (int) - Owner/User ID

**Response:** List of property objects

---

### Create Property

**POST** `/property` ⚠️ *Requires Authentication (Owner/Admin)*

Create a new property listing.

**Request Body:**
```json
{
    "title": "Beautiful 2BR Apartment",
    "description": "Modern apartment with updated appliances",
    "address": "123 Main St, New York, NY 10001",
    "price": 1500,
    "bedrooms": 2,
    "bathrooms": 1,
    "propertyType": "Apartment",
    "imageUrl": "https://example.com/image.jpg"
}
```

**Response (201 Created):**
```json
{
    "success": true,
    "message": "Property created successfully",
    "data": {
        "id": 1,
        "title": "Beautiful 2BR Apartment",
        ...
    }
}
```

---

### Update Property

**PUT** `/property/{id}` ⚠️ *Requires Authentication (Owner/Admin)*

Update an existing property (owner only).

**Parameters:**
- `id` (int) - Property ID

**Request Body:**
```json
{
    "id": 1,
    "title": "Updated Title",
    "description": "Updated description",
    "address": "123 Main St, New York, NY 10001",
    "price": 1600,
    "bedrooms": 2,
    "bathrooms": 1,
    "propertyType": "Apartment",
    "imageUrl": "https://example.com/image.jpg"
}
```

**Response (200 OK):**
```json
{
    "success": true,
    "message": "Property updated successfully",
    "data": { ... }
}
```

---

### Delete Property

**DELETE** `/property/{id}` ⚠️ *Requires Authentication (Owner/Admin)*

Delete a property (owner only).

**Parameters:**
- `id` (int) - Property ID

**Response (200 OK):**
```json
{
    "success": true,
    "message": "Property deleted successfully"
}
```

---

### Toggle Property Status

**PUT** `/property/{id}/status` ⚠️ *Requires Authentication (Admin Only)*

Activate or deactivate a property.

**Parameters:**
- `id` (int) - Property ID

**Request Body:**
```json
{
    "id": 1,
    "isActive": true
}
```

**Response (200 OK):**
```json
{
    "success": true,
    "message": "Property status updated successfully",
    "data": { ... }
}
```

---

## Booking Endpoints

### Get All Bookings

**GET** `/booking` ⚠️ *Requires Authentication (Admin Only)*

Get all bookings in the system.

**Response:**
```json
{
    "success": true,
    "message": "Bookings retrieved successfully",
    "data": [
        {
            "id": 1,
            "propertyId": 1,
            "propertyTitle": "Beautiful 2BR Apartment",
            "renterId": 2,
            "renterName": "John Renter",
            "renterEmail": "john@example.com",
            "status": "Pending",
            "moveInDate": "2024-02-01T00:00:00Z",
            "moveOutDate": "2024-03-01T00:00:00Z",
            "notes": "Looking forward to moving in",
            "createdAt": "2024-01-15T10:30:00Z",
            "updatedAt": "2024-01-15T10:30:00Z"
        }
    ],
    "totalCount": 1
}
```

---

### Get Booking by ID

**GET** `/booking/{id}` ⚠️ *Requires Authentication*

Get specific booking details.

**Parameters:**
- `id` (int) - Booking ID

**Response:** Single booking object

---

### Get Bookings by Property

**GET** `/booking/property/{propertyId}` ⚠️ *Requires Authentication*

Get all bookings for a specific property.

**Parameters:**
- `propertyId` (int) - Property ID

**Response:** List of booking objects

---

### Get My Bookings

**GET** `/booking/renter/me` ⚠️ *Requires Authentication*

Get all bookings made by authenticated user.

**Response:** List of booking objects

---

### Get Pending Bookings for Owner

**GET** `/booking/pending/me` ⚠️ *Requires Authentication (Owner/Admin)*

Get all pending bookings for properties owned by authenticated user.

**Response:** List of pending booking objects

---

### Create Booking

**POST** `/booking` ⚠️ *Requires Authentication (Renter/Admin)*

Create a new booking request.

**Request Body:**
```json
{
    "propertyId": 1,
    "moveInDate": "2024-02-01T00:00:00Z",
    "moveOutDate": "2024-03-01T00:00:00Z",
    "notes": "Interested in this property"
}
```

**Response (201 Created):**
```json
{
    "success": true,
    "message": "Booking created successfully",
    "data": { ... }
}
```

---

### Update Booking Status

**PUT** `/booking/{id}/status` ⚠️ *Requires Authentication (Owner/Admin)*

Approve or reject a booking.

**Parameters:**
- `id` (int) - Booking ID

**Request Body:**
```json
{
    "status": "Approved"
}
```

Valid statuses: `Approved`, `Rejected`, `Cancelled`

**Response (200 OK):**
```json
{
    "success": true,
    "message": "Booking status updated successfully",
    "data": { ... }
}
```

---

### Cancel Booking

**DELETE** `/booking/{id}` ⚠️ *Requires Authentication*

Cancel a booking (renter only).

**Parameters:**
- `id` (int) - Booking ID

**Response (200 OK):**
```json
{
    "success": true,
    "message": "Booking cancelled successfully"
}
```

---

## Admin Endpoints

### Get All Users

**GET** `/admin/users` ⚠️ *Requires Authentication (Admin Only)*

Get list of all users in the system.

**Response:**
```json
{
    "success": true,
    "message": "Users retrieved successfully",
    "data": [
        {
            "id": 1,
            "name": "Admin User",
            "email": "admin@example.com",
            "role": "Admin",
            "isActive": true,
            "createdAt": "2024-01-15T10:30:00Z"
        }
    ],
    "totalCount": 1
}
```

---

### Get All Properties (Admin)

**GET** `/admin/properties` ⚠️ *Requires Authentication (Admin Only)*

Get all properties (admin view).

**Response:** List of all property objects

---

### Get All Bookings (Admin)

**GET** `/admin/bookings` ⚠️ *Requires Authentication (Admin Only)*

Get all bookings in system.

**Response:** List of all booking objects

---

### Toggle User Status

**PUT** `/admin/users/{id}/status` ⚠️ *Requires Authentication (Admin Only)*

Activate or deactivate a user account.

**Parameters:**
- `id` (int) - User ID

**Request Body:**
```json
true
```

**Response (200 OK):**
```json
{
    "success": true,
    "message": "User status updated successfully",
    "data": { ... }
}
```

---

### Get Dashboard Statistics

**GET** `/admin/statistics` ⚠️ *Requires Authentication (Admin Only)*

Get system statistics for admin dashboard.

**Response:**
```json
{
    "success": true,
    "message": "Statistics retrieved successfully",
    "data": {
        "totalUsers": 10,
        "totalProperties": 15,
        "totalBookings": 25,
        "activeProperties": 14,
        "pendingBookings": 5,
        "approvedBookings": 15,
        "rejectedBookings": 5
    }
}
```

---

## Error Codes

| Code | Message | Meaning |
|------|---------|---------|
| 200 | OK | Request successful |
| 201 | Created | Resource created successfully |
| 400 | Bad Request | Invalid request data |
| 401 | Unauthorized | Authentication required or failed |
| 403 | Forbidden | Access denied |
| 404 | Not Found | Resource not found |
| 500 | Internal Server Error | Server error |

---

## Rate Limiting (Future Implementation)

Currently no rate limiting is implemented. Consider adding:
- 100 requests per minute per IP
- 10 requests per minute for login endpoint

---

## Pagination (Future Implementation)

Add pagination to list endpoints:

```
GET /property?page=1&pageSize=10
```

---

For testing, use:
- **Postman:** https://www.postman.com/
- **Thunder Client:** VS Code extension
- **curl:** Command-line tool
- **Swagger UI:** Built into the API at `/swagger`

---

**Last Updated:** 2024
**Version:** 1.0.0
