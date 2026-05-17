# EduTrack — Student Management System
### ASP.NET Core MVC + Entity Framework Core + SQL Server

---

## 📁 Project Structure

```
StudentManagement/
├── Controllers/
│   ├── StudentsController.cs      ← Full CRUD + toggle status
│   └── HomeController.cs
├── Data/
│   └── ApplicationDbContext.cs    ← EF Core DbContext + seed data
├── Migrations/
│   └── 20240101000000_InitialCreate.cs
├── Models/
│   └── Student.cs                 ← Model with validation attributes
├── Views/
│   ├── Students/
│   │   ├── Index.cshtml           ← List with search, filter, sort, stats
│   │   ├── Create.cshtml          ← Add student form
│   │   ├── Edit.cshtml            ← Edit student
│   │   ├── Details.cshtml         ← Student profile
│   │   └── Delete.cshtml          ← Delete confirmation
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── wwwroot/
│   ├── css/site.css
│   └── js/site.js
├── appsettings.json
├── Program.cs
└── StudentManagement.csproj
```

---

## ⚙️ Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or SQL Server Express / LocalDB
- Visual Studio 2022 **or** VS Code with C# Dev Kit

---

## 🚀 Setup & Run

### 1. Clone / copy the project
```bash
cd StudentManagement
```

### 2. Update connection string
Edit `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=StudentManagementDB;Trusted_Connection=True;"
}
```
For a full SQL Server instance, use:
```
Server=YOUR_SERVER;Database=StudentManagementDB;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;
```

### 3. Apply database migrations
```bash
dotnet ef database update
```
> The app also auto-runs `db.Database.Migrate()` on startup (see `Program.cs`).

### 4. Run the app
```bash
dotnet run
```
Open your browser at `https://localhost:5001` (or the port shown in the terminal).

---

## ✨ Features

| Feature | Details |
|---|---|
| **Student List** | Paginated table with avatar initials, GPA color badge, status badge |
| **Search** | Filter by name or email |
| **Filter** | By course (dynamic dropdown), by active/inactive status |
| **Sort** | By name, GPA, enrollment date (ascending/descending) |
| **Stats Dashboard** | Total, active students, average GPA |
| **Add Student** | Full form with client + server validation, duplicate email check |
| **Edit Student** | Pre-filled form, self-exclusive email uniqueness check |
| **Delete Student** | Confirmation page before permanent deletion |
| **Toggle Status** | Mark student active/inactive with one click |
| **Seed Data** | 4 sample students loaded automatically |

---

## 🗃️ Student Entity

| Field | Type | Notes |
|---|---|---|
| Id | int | PK, auto-increment |
| FirstName | string(50) | Required |
| LastName | string(50) | Required |
| Email | string(100) | Required, unique |
| DateOfBirth | DateTime | Required |
| Course | string(100) | Required |
| EnrollmentDate | DateTime | Default: today |
| GPA | double | 0–10 |
| PhoneNumber | string(15) | Optional |
| IsActive | bool | Default: true |

---

## 🛠️ Common EF Core Commands

```bash
# Add a new migration
dotnet ef migrations add MigrationName

# Apply migrations
dotnet ef database update

# Drop the database (caution!)
dotnet ef database drop
```

---

## 📦 NuGet Packages Used

- `Microsoft.EntityFrameworkCore.SqlServer` (8.0.0)
- `Microsoft.EntityFrameworkCore.Tools` (8.0.0)
- `Microsoft.EntityFrameworkCore.Design` (8.0.0)
