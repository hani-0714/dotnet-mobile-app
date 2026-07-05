# Koperasi Tentera — .NET 10 API + MAUI

Production-style Clean Architecture solution: Registration, Migration, and Login flows with EF Core on SQL Server (`cbt_db`) and a .NET MAUI Windows client.

---

## Sending this project to a client

### 1. Prepare the package

**Include:**
- Full source code (`src/`, `scripts/`, `database/`, `docs/`, `Cbt.slnx`, `global.json`, `README.md`, `REVIEWER_CHECKLIST.md`)
- `database/cbt_db_schema.sql` — schema-only dump (no data)
- `src/Cbt.Api/appsettings.Development.json.example` — copy template for local dev
- `src/Cbt.Api/appsettings.Local.json.example` — optional local overrides
- `src/Cbt.Mobile/appsettings.Development.json.example` — optional API URL override

**Exclude** (do not zip these):
- `bin/`, `obj/`, `.vs/` — build output (rebuilt on client machine)
- `src/Cbt.Api/appsettings.Development.json` — may contain Twilio/Gmail secrets
- `src/Cbt.Api/appsettings.Local.json` — machine-specific connection strings
- Any `.env`, credentials, or personal config files

**Quick zip command (PowerShell, from repo root):**

```powershell
# Creates koperasi-tentera-source.zip excluding build artifacts
$exclude = @('bin','obj','.vs','.git')
Get-ChildItem -Recurse | Where-Object {
    $p = $_.FullName
    -not ($exclude | ForEach-Object { $p -like "*\$_\*" })
} | Compress-Archive -DestinationPath ..\koperasi-tentera-source.zip -Force
```

Or share via **Git** (recommended): push to a private repo and give the client read access.

### 2. What the client needs installed

| Requirement | Command to verify |
|---|---|
| [.NET 10 SDK](https://dotnet.microsoft.com/download) | `dotnet --version` → 10.x |
| MAUI workload | `dotnet workload install maui` |
| EF Core CLI | `dotnet tool install -g dotnet-ef` |
| SQL Server (Express / LocalDB / full) | SSMS or `sqlcmd -?` |
| Windows 10/11 | For MAUI desktop app |

### 3. Client setup (first time)

Open **two** PowerShell windows from the extracted project folder.

**Terminal 1 — Database**

1. Edit connection string in `src/Cbt.Api/appsettings.json`:
   ```json
   "DefaultConnection": "Server=localhost;Database=cbt_db;Trusted_Connection=True;TrustServerCertificate=True;"
   ```
2. Create database schema (pick one):
   - **Recommended:** `dotnet ef database update --project src/Cbt.Infrastructure --startup-project src/Cbt.Api`
   - **Or run SQL:** execute `database/cbt_db_schema.sql` in SSMS (see [database/README.md](database/README.md))
3. Trust HTTPS dev certificate (once): `dotnet dev-certs https --trust`

**Terminal 2 — API + Mobile**

1. Copy dev config for testing without SMS/email:
   ```powershell
   copy src\Cbt.Api\appsettings.Development.json.example src\Cbt.Api\appsettings.Development.json
   ```
2. Start API (keep this window open):
   ```powershell
   .\scripts\run-api.ps1
   ```
   Swagger: https://localhost:7089/swagger  
   Health: http://localhost:5089/health
3. Start mobile app (new window, or use auto-start script):
   ```powershell
   .\scripts\run-mobile.ps1
   ```
   `run-mobile.ps1` auto-starts the API if it is not already running.

### 4. Test the full flow (no SMS/email keys needed)

With `ExposeOtpInDevelopment: true` in `appsettings.Development.json`:

| Step | Action |
|---|---|
| Register | Fill name, 12-digit IC, +60 mobile, email → tap NEXT |
| SMS OTP | Enter **`0000`** |
| Email OTP | Enter **`0000`** |
| PIN | Create any 6-digit PIN, confirm it |
| Home | Dashboard opens after biometric step |

Pre-seeded test accounts (created on first API run in Development):

| Purpose | IC Number | PIN |
|---|---|---|
| Login test | `880214566832` | `123456` |
| Migration test | `880214566831` | — |
| Registration test | `880214566833` | any new IC |

---

## Prerequisites (summary)

- .NET 10 SDK (see `global.json`)
- MAUI workload: `dotnet workload install maui`
- EF tools: `dotnet tool install -g dotnet-ef`
- SQL Server (Express, LocalDB, or full)

---

## Quick start (developer)

```powershell
# 1. Database
dotnet ef database update --project src/Cbt.Infrastructure --startup-project src/Cbt.Api

# 2. API (Terminal 1)
.\scripts\run-api.ps1

# 3. Mobile (Terminal 2)
.\scripts\run-mobile.ps1
```

---

## Configuration files

| File | Purpose |
|---|---|
| `src/Cbt.Api/appsettings.json` | Base config + connection string |
| `src/Cbt.Api/appsettings.Development.json` | Dev OTP bypass, Twilio/SMTP (copy from `.example`) |
| `src/Cbt.Api/appsettings.Local.json` | Machine-specific overrides (optional, gitignored) |
| `src/Cbt.Mobile/appsettings.json` | API base URL (`https://localhost:7089`) |

**Connection string is never hardcoded in C#** — only in config files.

### SQL Authentication fallback

If Windows Authentication fails:

```sql
CREATE LOGIN cbt_user WITH PASSWORD = '<Use-A-Strong-Local-Password-Here>';
USE cbt_db;
CREATE USER cbt_user FOR LOGIN cbt_user;
ALTER ROLE db_owner ADD MEMBER cbt_user;
```

```text
Server=localhost;Database=cbt_db;User Id=cbt_user;Password=YourPassword;TrustServerCertificate=True;
```

---

## OTP Setup (SMS & Email) — optional for production

When Twilio/SMTP credentials are **not** configured, the API logs a warning and skips sending. In Development with `ExposeOtpInDevelopment: true`, OTP is hardcoded to **`0000`** for testing.

### Email OTP (Gmail SMTP — free)

1. Go to [Google Account Security](https://myaccount.google.com/security) → enable 2-Step Verification
2. Create an **App Password** named "Koperasi Tentera"
3. Add to `src/Cbt.Api/appsettings.Development.json`:

```json
"Smtp": {
  "Host": "smtp.gmail.com",
  "Port": 587,
  "Username": "your-email@gmail.com",
  "Password": "xxxx xxxx xxxx xxxx",
  "FromEmail": "your-email@gmail.com",
  "FromName": "Koperasi Tentera"
}
```

### SMS OTP (Twilio free trial)

1. Sign up at [twilio.com/try-twilio](https://www.twilio.com/try-twilio)
2. Verify recipient phone numbers in Twilio console (trial limitation)
3. Add to `src/Cbt.Api/appsettings.Development.json`:

```json
"Twilio": {
  "AccountSid": "ACxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
  "AuthToken": "your_auth_token_here",
  "FromNumber": "+1234567890"
}
```

Set `ExposeOtpInDevelopment` to `false` when using real SMS/email in production.

---

## Troubleshooting

| Problem | Fix |
|---|---|
| `Connection refused (localhost:7089)` | Start API first: `.\scripts\run-api.ps1` |
| `Cannot connect to SQL Server` | Check connection string; ensure SQL Server service is running |
| OTP screen crashes / FormattedText error | Rebuild mobile app — fixed in latest NumericKeypad |
| HTTPS certificate error | Run `dotnet dev-certs https --trust` and restart |
| NEXT button shows API error | Ensure API is running and database migrations applied |
| MAUI build fails | Run `dotnet workload restore src/Cbt.Mobile/Cbt.Mobile.csproj` |

---

## Project structure

```
src/Cbt.Domain          Entities & enums
src/Cbt.Application     Use cases, validators, DTOs
src/Cbt.Infrastructure  EF Core, OTP sender, security
src/Cbt.Api             ASP.NET Core 10 API (/api/v1)
src/Cbt.Mobile          .NET MAUI MVVM client (Windows)
database/               Schema-only SQL dump
scripts/                run-api.ps1, run-mobile.ps1, export-schema.ps1
docs/                   IMPLEMENTATION.md — features, flows, asset map
```

### Mobile image assets

Production images live under `src/Cbt.Mobile/Resources/Images/` (not in a separate screenshots folder):

| Folder | File | Used on |
|---|---|---|
| `branding/` | `logoicon.png` | Splash, dashboard header, tab bar |
| `branding/` | `logoname.png` | Welcome / login header |
| `content/` | `post.jpg` | Dashboard home card |
| `promos/` | `cashback.jpg` | Welcome + dashboard promo banner |

See [docs/IMPLEMENTATION.md](docs/IMPLEMENTATION.md) for the full feature list and [src/Cbt.Mobile/Resources/Images/README.md](src/Cbt.Mobile/Resources/Images/README.md) for asset conventions.

---

## Scripts

| Script | Purpose |
|---|---|
| `scripts/run-api.ps1` | Build and start API on https://localhost:7089 |
| `scripts/run-mobile.ps1` | Auto-start API if needed, then launch MAUI app |
| `scripts/export-schema.ps1` | Regenerate `database/cbt_db_schema.sql` |
| `scripts/reset-dev-database.ps1` | **DEV ONLY** — drops and recreates database |

See [REVIEWER_CHECKLIST.md](REVIEWER_CHECKLIST.md) for the full verification checklist and [docs/IMPLEMENTATION.md](docs/IMPLEMENTATION.md) for implementation details.
