# Mini Project Manager (Home Assignment 2)

This repository contains a minimal **Mini Project Manager**:
- **Backend:** .NET 8, EF Core (SQLite), JWT Authentication
- **Frontend:** React + TypeScript, React Router, Axios

## Quick start (Backend)
1. Install .NET 8 SDK.
2. From `/backend/MiniProjectManager.API` run:
   ```bash
   dotnet restore
   dotnet tool restore
   dotnet ef database update
   dotnet run
   ```
   The API will run at `https://localhost:5001`.

## Quick start (Frontend)
1. From `/frontend`:
   ```bash
   npm install
   npm start
   ```
2. Open `http://localhost:3000`

## Notes
- JWT secret and DB path are in `appsettings.Development.json` (development only).
- The SQLite DB file `mini_project_manager.db` will be created automatically when the backend runs.
- Use the Register page to create a user, then Login to access Dashboard and Projects.

