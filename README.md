# User Management System (UMS)

A production-ready full-stack User Management System with role-based access control and project-level permissions.

## Technology Stack

### Backend
- .NET 8 / ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- JWT Authentication
- Clean Architecture (Domain, Application, Infrastructure, API)

### Frontend
- React 18 with TypeScript
- Tailwind CSS
- React Router
- Axios
- Vite

## Prerequisites

- .NET 8 SDK
- Node.js 18+
- PostgreSQL

## Quick Start (Windows)

1. Ensure PostgreSQL is running and create the database:
   ```sql
   CREATE DATABASE ums_db;
   ```
2. Update `backend/UMS.API/appsettings.json` with your connection string if needed.
3. Run the one-click launcher:
   ```
   run-ums.bat
   ```
   This will restore dependencies, run migrations, and start both backend and frontend.

## Manual Setup

### Database

1. Create PostgreSQL database:
   ```sql
   CREATE DATABASE ums_db;
   ```

2. Update connection string in `backend/UMS.API/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=ums_db;Username=postgres;Password=YOUR_PASSWORD"
   }
   ```

### Backend

```bash
cd backend
dotnet restore
dotnet ef database update --project UMS.Infrastructure --startup-project UMS.API
dotnet run --project UMS.API
```

API runs at http://localhost:5000

### Frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend runs at http://localhost:5173

## Running Tests

### Backend
```bash
cd backend
dotnet test UMS.API.Tests/UMS.API.Tests.csproj
```

### Frontend
```bash
cd frontend
npm install
npm run test
```

## Default Credentials

- **Username:** superadmin
- **Password:** Super@123

## Features

- **Applications**: Manage RE, RV, QoB and custom applications
- **Projects**: Projects per application
- **Roles**: Application-specific roles (e.g., RE: Admin, Installer, Designer)
- **Users**: Create users with multi-select projects filtered by application
- **User Role Assignment**: Assign roles to users per project
- **Dashboard**: Stats and recent activity

## API Endpoints

| Endpoint | Method |
|----------|--------|
| /api/auth/login | POST |
| /api/auth/register | POST |
| /api/auth/forgot-password | POST |
| /api/auth/reset-password | POST |
| /api/applications | GET, POST |
| /api/applications/{id} | GET, PUT, DELETE |
| /api/projects | GET, POST |
| /api/projects?applicationId={id} | GET |
| /api/projects/{id} | GET, PUT, DELETE |
| /api/roles | GET, POST |
| /api/roles?applicationId={id} | GET |
| /api/users | GET, POST |
| /api/users/{id} | GET, PUT, DELETE |
| /api/userroles | GET, POST |
| /api/userroles?userId={id} | GET |
| /api/dashboard/stats | GET |
| /api/dashboard/recent-activities | GET |

## Seeded Data

- Applications: RE, RV, QoB
- RE Roles: Admin, Installer, Designer
- RV Roles: Administrator, Verifier, Engineer
- Projects: proj001, proj002, proj003 (RE), pro-1, pro-2 (RV)
- Super Admin user (superadmin / Super@123)
