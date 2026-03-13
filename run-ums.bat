@echo off
setlocal EnableDelayedExpansion
title UMS - User Management System

:: Get script directory (project root)
cd /d "%~dp0"
set "PROJECT_ROOT=%CD%"

echo.
echo ============================================
echo   UMS - User Management System
echo   One-Click Setup and Run
echo ============================================
echo.

:: ========== Prerequisites Check ==========
echo [1/6] Checking prerequisites...

where dotnet >nul 2>nul
if %ERRORLEVEL% neq 0 (
    echo ERROR: .NET SDK not found. Please install .NET 8 SDK from https://dotnet.microsoft.com/download
    pause
    exit /b 1
)
echo   - .NET SDK: OK

where node >nul 2>nul
if %ERRORLEVEL% neq 0 (
    echo ERROR: Node.js not found. Please install Node.js 18+ from https://nodejs.org
    pause
    exit /b 1
)
echo   - Node.js: OK

echo.
echo NOTE: Ensure PostgreSQL is installed, running, and database 'ums_db' exists.
echo       Update backend\UMS.API\appsettings.json if your connection string differs.
echo.

:: ========== Backend Setup ==========
echo [2/6] Setting up backend...
cd "%PROJECT_ROOT%\backend"
call dotnet restore
if %ERRORLEVEL% neq 0 (
    echo ERROR: Backend restore failed.
    pause
    exit /b 1
)
echo   - dotnet restore: OK

:: ========== Database Migration ==========
echo [3/6] Running database migrations...
call dotnet ef database update --project UMS.Infrastructure --startup-project UMS.API
if %ERRORLEVEL% neq 0 (
    echo.
    echo WARNING: Database migration failed. Ensure:
    echo   - PostgreSQL is running
    echo   - Database 'ums_db' exists ^(CREATE DATABASE ums_db;^)
    echo   - Connection string in backend\UMS.API\appsettings.json is correct
    echo.
    set /p CONTINUE="Continue anyway? (y/n): "
    if /i not "!CONTINUE!"=="y" exit /b 1
)
echo   - Database: OK

:: ========== Frontend Setup ==========
echo [4/6] Setting up frontend...
cd "%PROJECT_ROOT%\frontend"
call npm install
if %ERRORLEVEL% neq 0 (
    echo ERROR: Frontend npm install failed.
    pause
    exit /b 1
)
echo   - npm install: OK

:: ========== Start Backend ==========
echo [5/6] Starting backend API...
cd "%PROJECT_ROOT%\backend"
start "UMS Backend" cmd /k "dotnet run --project UMS.API\UMS.API.csproj"
echo   - Backend starting at http://localhost:5000

:: Wait for backend to initialize
echo   - Waiting for backend to initialize...
timeout /t 8 /nobreak >nul
echo   - Backend ready.

:: ========== Start Frontend ==========
echo [6/6] Starting frontend...
cd "%PROJECT_ROOT%\frontend"
start "UMS Frontend" cmd /k "npm run dev"
echo   - Frontend starting at http://localhost:5173

:: ========== Done ==========
echo.
echo ============================================
echo   UMS is starting!
echo ============================================
echo.
echo   Backend:  http://localhost:5000
echo   Frontend: http://localhost:5173
echo   Swagger:  http://localhost:5000/swagger
echo.
echo   Default login: superadmin / Super@123
echo.
echo   Two console windows have been opened for backend and frontend.
echo   Close those windows to stop the application.
echo.
pause
