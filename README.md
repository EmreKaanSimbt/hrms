# HumanResourcesCodex

Angular frontend and .NET backend login system for a small HR workspace.

## Run the backend

```powershell
dotnet run --project backend/HumanResources.Api
```

The API runs on `http://localhost:5145`.

## Run the frontend

Install Node.js with npm if it is not already available, then:

```powershell
cd frontend
npm install
npm start
```

The Angular app runs on `http://localhost:4200`.

## Default login

- Email: `admin@hr.local`
- Password: `Admin123!`

The backend seeds this account on first run and stores local development users in `backend/HumanResources.Api/App_Data/users.json`.

## HR workspace additions

The dashboard includes the new HR menu areas and placeholder backend endpoints for leave, overtime, visa document, payment, birthdays, employee distribution, official holidays, and leave information.

See `docs/hr-workspace-postgresql.md` for the API list, PostgreSQL connection notes, and database table assumptions.
