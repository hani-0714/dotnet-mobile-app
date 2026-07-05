# Implementation overview — Koperasi Tentera

This document describes what was built and how the main pieces fit together.

## Architecture

| Layer | Project | Responsibility |
|---|---|---|
| Domain | `Cbt.Domain` | Entities, enums |
| Application | `Cbt.Application` | Use cases, DTOs, validation, flow engine |
| Infrastructure | `Cbt.Infrastructure` | EF Core, SQL Server, OTP sender, PIN hashing |
| API | `Cbt.Api` | REST API `/api/v1/*`, Swagger, health checks |
| Mobile | `Cbt.Mobile` | .NET MAUI MVVM client (Windows desktop) |

## User flows (mobile)

### Registration
1. Welcome → Register overview → Step 1 (name, 12-digit IC, +60 mobile, email)
2. SMS OTP → Email OTP → Privacy terms → Create PIN → Confirm PIN → Biometric (optional) → Dashboard

### Login
1. Welcome → IC + PIN (or OTP for new device) → Dashboard

### Profile
- View/edit name, email, mobile
- Changing email or mobile triggers OTP re-verification
- Change PIN, logout

## Mobile app features

| Feature | Details |
|---|---|
| **Branding** | `logoicon.png`, `logoname.png` in `Resources/Images/branding/` |
| **Fonts** | Poppins (Regular, SemiBold, Bold) — matches design screenshots |
| **Language** | EN / MY toggle on Welcome and Dashboard (inline translations) |
| **IC validation** | Malaysia format — exactly 12 digits |
| **Mobile prefix** | Fixed `+60` on registration (Malaysia) |
| **OTP (dev)** | Hardcoded `0000` when `ExposeOtpInDevelopment: true` |
| **Window size** | 390×700 px phone-style window on Windows |

## API features

| Feature | Details |
|---|---|
| **Auth** | Session token (`X-Session-Token` header), no JWT/OAuth |
| **OTP** | 4-digit codes; Twilio SMS + Gmail SMTP when configured |
| **Database** | SQL Server `cbt_db`; schema via EF migrations or `database/cbt_db_schema.sql` |
| **Dev seed** | Test ICs, legal content, promotions (Development only) |

## Key files

```
src/Cbt.Mobile/
  App.xaml.cs              Window size, app theme
  AppShell.xaml            Shell routes
  ViewModels/ViewModels.cs All screen ViewModels
  Views/                   XAML pages
  Services/MobileServices.cs  API client, session, localization
  Resources/Images/        App image assets (see Images/README.md)

src/Cbt.Api/
  Program.cs               API startup, Swagger, health
  appsettings.json         Connection string, app settings

src/Cbt.Application/
  Services/FlowEngine.cs   OTP generation, session, PIN logic
  Services/RegistrationService.cs  Registration flow

database/
  cbt_db_schema.sql        Schema-only SQL dump (no data)

scripts/
  run-api.ps1              Start API
  run-mobile.ps1           Start API (if needed) + mobile app
  export-schema.ps1        Regenerate schema SQL
```

## Configuration

| Setting | File | Purpose |
|---|---|---|
| SQL connection | `src/Cbt.Api/appsettings.json` | Database server |
| Dev OTP bypass | `appsettings.Development.json` | OTP = `0000`, expose in API response |
| Twilio / SMTP | `appsettings.Development.json` | Real SMS/email (optional) |
| API URL | `src/Cbt.Mobile/appsettings.json` | Default `https://localhost:7089` |

## Test accounts (Development seed)

| IC | Purpose | PIN |
|---|---|---|
| `880214566832` | Login | `123456` |
| `880214566831` | Migration | — |
| `880214566833` | New registration | any unused IC |

For registration testing without SMS/email, use OTP **`0000`** for both SMS and email steps.
