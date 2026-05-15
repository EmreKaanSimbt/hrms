# HR workspace menu, API, and PostgreSQL notes

## What changed

- The Angular dashboard now has a main menu with these HR areas: `İzin talepleri`, `Mesai talepleri`, `Vize belgesi talepleri`, `Ödeme talepleri`, `Yaklaşan doğum günleri`, `Çalışan dağılımı`, `Resmi tatiller`, and `İzin bilgileri`.
- Each menu item displays placeholder data from the backend instead of hardcoded frontend-only values.
- The .NET API now has an `HrWorkspaceService` with placeholder methods for every HR menu area.
- `appsettings.json` now includes a PostgreSQL connection point under `ConnectionStrings:PostgreSql`.

## New backend endpoints

All endpoints are protected by the existing bearer-token check.

| Area | Endpoint |
| --- | --- |
| Data source status | `GET /api/hr/data-source` |
| İzin talepleri | `GET /api/hr/leave-requests` |
| Mesai talepleri | `GET /api/hr/overtime-requests` |
| Vize belgesi talepleri | `GET /api/hr/visa-document-requests` |
| Ödeme talepleri | `GET /api/hr/payment-requests` |
| Yaklaşan doğum günleri | `GET /api/hr/upcoming-birthdays` |
| Çalışan dağılımı | `GET /api/hr/employee-distribution` |
| Resmi tatiller | `GET /api/hr/official-holidays` |
| İzin bilgileri | `GET /api/hr/leave-info` |

## PostgreSQL connection setup

The current connection placeholder is:

```json
"ConnectionStrings": {
  "PostgreSql": "Host=localhost;Port=5432;Database=human_resources_codex;Username=hr_app;Password=change-me"
}
```

For a real environment, store the real value in `appsettings.Development.json`, production secrets, or an environment variable:

```powershell
$env:ConnectionStrings__PostgreSql="Host=localhost;Port=5432;Database=human_resources_codex;Username=hr_app;Password=strong-password"
```

Then add a PostgreSQL client layer, for example with `Npgsql` or `Npgsql.EntityFrameworkCore.PostgreSQL`, and replace the placeholder return values inside `backend/HumanResources.Api/Services/HrWorkspaceService.cs` with repository queries. Keep the existing service methods as the contract used by the API endpoints.

## Database table assumptions

These table assumptions match the placeholder API shape and can be adjusted to the real HR domain.

| Table | Purpose | Suggested columns |
| --- | --- | --- |
| `departments` | Organization units | `id uuid primary key`, `name text not null`, `manager_employee_id uuid null`, `created_at timestamptz` |
| `employees` | Employee master data | `id uuid primary key`, `employee_number int unique`, `full_name text`, `email text unique`, `department_id uuid`, `title text`, `status text`, `birth_date date`, `start_date date` |
| `leave_requests` | İzin talepleri | `id uuid primary key`, `employee_id uuid`, `leave_type text`, `start_date date`, `end_date date`, `total_days numeric(5,2)`, `status text`, `requested_at timestamptz`, `approved_by uuid null` |
| `overtime_requests` | Mesai talepleri | `id uuid primary key`, `employee_id uuid`, `work_date date`, `hours numeric(5,2)`, `reason text`, `status text`, `requested_at timestamptz`, `approved_by uuid null` |
| `visa_document_requests` | Vize belgesi talepleri | `id uuid primary key`, `employee_id uuid`, `country text`, `purpose text`, `requested_at date`, `status text`, `document_url text null` |
| `payment_requests` | Ödeme talepleri | `id uuid primary key`, `requester_employee_id uuid`, `category text`, `amount numeric(12,2)`, `currency char(3)`, `due_date date`, `status text`, `created_at timestamptz` |
| `official_holidays` | Resmi tatiller | `id uuid primary key`, `name text`, `holiday_date date`, `region text`, `duration_days numeric(3,1)` |
| `leave_balances` | İzin bilgileri | `id uuid primary key`, `employee_id uuid`, `period_year int`, `annual_entitlement_days numeric(5,2)`, `used_days numeric(5,2)`, `pending_days numeric(5,2)`, `remaining_days numeric(5,2)` |

## Query mapping notes

- `GET /api/hr/upcoming-birthdays` can be derived from `employees.birth_date` by comparing month/day against the current date.
- `GET /api/hr/employee-distribution` can group active employees by `departments.name`.
- `GET /api/hr/leave-info` can read from `leave_balances` and join `employees`.
- Request endpoints should join their request table to `employees` and `departments` for display names.
