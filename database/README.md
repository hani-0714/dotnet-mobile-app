# Database — `cbt_db` (schema only)

This folder contains **structure only** — no user data, no seed rows.

| File | Purpose |
|---|---|
| `cbt_db_schema.sql` | Idempotent SQL script generated from EF Core migrations |

## Option A — Recommended: EF Core migrations

From the repo root:

```powershell
dotnet ef database update --project src/Cbt.Infrastructure --startup-project src/Cbt.Api
```

This creates `cbt_db` and all tables. In **Development**, the API also seeds test legal content and sample users (see main README).

## Option B — Run the SQL script manually

1. Create an empty database on SQL Server:
   ```sql
   CREATE DATABASE cbt_db;
   ```
2. Open `cbt_db_schema.sql` in SSMS or Azure Data Studio and execute it against `cbt_db`.

> The script is idempotent — safe to re-run. It creates tables and indexes only.

## Regenerate schema script (developers)

After adding new EF migrations:

```powershell
.\scripts\export-schema.ps1
```
