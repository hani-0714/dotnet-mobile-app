# Reviewer / Client Checklist — Koperasi Tentera

Use this after extracting the project or cloning the repo.

## Prerequisites

- [ ] .NET 10 SDK installed (`dotnet --version` → 10.x)
- [ ] `dotnet workload install maui`
- [ ] `dotnet tool install -g dotnet-ef`
- [ ] SQL Server available
- [ ] `dotnet dev-certs https --trust` (once per machine)

## First-time config

- [ ] Update `DefaultConnection` in `src/Cbt.Api/appsettings.json`
- [ ] Copy `src/Cbt.Api/appsettings.Development.json.example` → `appsettings.Development.json` (for OTP `0000` testing)
- [ ] Optionally copy `src/Cbt.Mobile/appsettings.Development.json.example` if API URL differs

## Database setup (pick one)

- [ ] **Option A (recommended):** `dotnet ef database update --project src/Cbt.Infrastructure --startup-project src/Cbt.Api`
- [ ] **Option B:** Create empty `cbt_db`, then run `database/cbt_db_schema.sql` in SSMS

> `database/cbt_db_schema.sql` is **structure only** — no user data.

## Run the application

- [ ] Terminal 1: `.\scripts\run-api.ps1` — keep open
- [ ] Verify: http://localhost:5089/health → `Healthy`
- [ ] Verify: https://localhost:7089/swagger opens
- [ ] Terminal 2: `.\scripts\run-mobile.ps1` — opens Koperasi Tentera window

## MAUI flow verification

- [ ] **Register** new user → OTP `0000` (SMS + email) → PIN → Home
- [ ] **Login** with IC `880214566832`, PIN `123456` → Home
- [ ] **Profile** → edit details, logout
- [ ] Language toggle EN/MY on Welcome and Dashboard
- [ ] Branding images load (logo on splash, promo banner on welcome/dashboard)

## Documentation

- [ ] [docs/IMPLEMENTATION.md](docs/IMPLEMENTATION.md) — architecture, flows, config
- [ ] [src/Cbt.Mobile/Resources/Images/README.md](src/Cbt.Mobile/Resources/Images/README.md) — image asset map

## Optional: real SMS/email

- [ ] Fill Twilio + SMTP in `appsettings.Development.json` (see main README)
- [ ] Set `ExposeOtpInDevelopment` to `false` for production-like OTP

## Dev-only warnings

- **Never** run `scripts/reset-dev-database.ps1` on client/production data
- Do **not** commit `appsettings.Development.json` if it contains real API keys
