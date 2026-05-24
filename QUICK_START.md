# QUICK START - 5 Minutes to Running Application

## Before You Begin
- Visual Studio 2022 Community Edition installed
- .NET 8 SDK installed
- SQL Server / LocalDB available

## Step 1: Install NuGet Packages (2 minutes)

Open **Package Manager Console** in Visual Studio (Tools → NuGet Package Manager → Package Manager Console)

### Copy & Paste These Commands:

```powershell
# Select RentalProperty.Infrastructure project
Install-Package Microsoft.EntityFrameworkCore -Version 8.0.0
Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 8.0.0
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 8.0.0
Install-Package BCrypt.Net-Next -Version 4.0.3

# Select RentalProperty.Application project
Install-Package System.IdentityModel.Tokens.Jwt -Version 7.0.0
Install-Package Microsoft.IdentityModel.Tokens -Version 7.0.0

# Select RentalProperty.API project
Install-Package Microsoft.AspNetCore.Authentication.JwtBearer -Version 8.0.0
Install-Package Swashbuckle.AspNetCore -Version 6.4.0
```

**Note:** Remember to change the **default project** dropdown for each project!

## Step 2: Create Database (1 minute)

In Package Manager Console (make sure RentalProperty.Infrastructure is selected):

```powershell
Add-Migration InitialCreate
Update-Database
```

Wait for completion (you'll see success message)

## Step 3: Run Backend (1 minute)

1. In Visual Studio, make sure **RentalProperty.API** is the startup project
2. Press **F5** or click Run
3. Wait for it to start (browser will open to Swagger page)

**Backend is now running at:** `https://localhost:5001`

## Step 4: Run Frontend (1 minute)

### Option A: Open HTML File
1. Navigate to the `Frontend` folder
2. Double-click `index.html`

### Option B: Use Local Server
```bash
cd Frontend
python -m http.server 8000
```
Then open: `http://localhost:8000`

## Step 5: Test Application

1. Go to Register page
2. Create a test account:
   - Name: John Doe
   - Email: john@example.com
   - Password: Test@123
   - Role: Renter
3. Click Register
4. Login with your credentials
5. Browse properties and test features!

## ✅ You're Done!

The application is now running with:
- ✅ Backend API
- ✅ Database
- ✅ Frontend UI
- ✅ All features working

## 🎯 Next Steps

### Try These Features:

1. **As Renter:**
   - Browse properties
   - Make a booking
   - View your bookings

2. **As Owner:**
   - Register as Owner
   - Add a new property
   - View property bookings
   - Approve/Reject bookings

3. **As Admin:**
   - Register as Admin
   - Go to admin dashboard
   - View all users, properties, bookings
   - Toggle user/property status

## 🔗 Important URLs

- **Backend API:** https://localhost:5001
- **API Docs:** https://localhost:5001/swagger
- **Frontend:** http://localhost:8000 (or file://)

## 💡 Common Issues & Fixes

### Issue: "CS0234 - Type does not exist"
**Fix:** You forgot to install NuGet packages!
1. Go to Package Manager Console
2. Follow Step 1 above

### Issue: "Cannot open database"
**Fix:** Database wasn't created
1. Run migrations (Step 2)
2. Or restart SQL Server service

### Issue: "Port already in use"
**Fix:** Another app using the port
1. Close other Visual Studio instances
2. Or change port in launchSettings.json

### Issue: Frontend showing blank/errors
**Fix:** Check browser console (F12)
1. Make sure backend is running
2. Check API URL in Frontend/js/app.js

## 📞 Need Help?

1. Check **README.md** for overview
2. Check **SETUP_GUIDE.md** for detailed setup
3. Check **PACKAGE_INSTALLATION.md** for package issues
4. Check **API_DOCUMENTATION.md** for API reference

## 🎉 Success!

You now have a fully functional Rental Property Management System!

---

**Total Setup Time: 5-10 minutes** ⏱️

**Enjoy building with ASP.NET Core!** 🚀
