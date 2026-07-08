# Tradewyk

Where Skills Meet Opportunity — a freelance marketplace connecting buyers with sellers for services and products.

## Tech Stack

| Layer       | Technology                          |
|-------------|-------------------------------------|
| Frontend    | Blazor WebAssembly (.NET 8)         |
| Backend     | ASP.NET Core 8 Web API              |
| Database    | PostgreSQL (Neon)                   |
| Auth        | JWT Bearer tokens                   |
| Media       | Cloudinary                          |
| Styling     | Tailwind CSS (via CDN)              |
| Real-time   | SignalR (chat, notifications)       |

## Project Structure

```
Tradewyk/
├── Client/                  # ASP.NET Core server (API + static files)
│   ├── Controllers/         # REST API endpoints
│   ├── Hubs/                # SignalR hubs
│   └── Program.cs           # Server entry point
├── Client.Wasm/             # Blazor WebAssembly SPA
│   ├── Components/          # Razor pages & components
│   ├── ClientServices/      # HTTP client wrappers
│   └── Program.cs           # WASM entry point
├── Domain/                  # Shared entities & enums
├── Infrastructure/          # EF Core DbContext & repositories
└── Tradewyk.sln             # Solution file
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL instance (local or [Neon](https://neon.tech))
- (Optional) Cloudinary account for media uploads

## Setup

### 1. Clone and configure secrets

```bash
git clone <repo-url>
cd Tradewyk
```

Copy the template and fill in your real secrets:

```bash
cp .env.example .env
# Edit .env with your DB connection string, JWT secret, and Cloudinary secret
```

Or use `appsettings.template.json`:

```bash
cp Client/appsettings.template.json Client/appsettings.json
# Edit Client/appsettings.json with your secrets
```

> **Note:** `appsettings.json`, `.env`, and `.env.*` files are gitignored and **never committed** to the repository. Secrets run via GitHub Actions should use [GitHub Secrets](https://docs.github.com/en/actions/security-guides/using-secrets-in-github-actions).

### 2. Run the application

```bash
dotnet run --project Client/Tradewyk.Client.csproj
```

The app starts at `http://localhost:5000`.

### 3. Seed data

The database is auto-created and seeded on first run with sample categories, services, and an admin user:

| Email             | Password    | Role  |
|-------------------|-------------|-------|
| admin@tradewyk.com | Admin@123   | Admin |

## Deployment

The `.github/workflows/build.yml` workflow runs on every push/PR to `main`:

- Restores NuGet packages
- Builds in Release mode
- Runs tests

To deploy, configure GitHub Secrets (`DB_CONNECTION_STRING`, `JWT_SECRET`, `CLOUDINARY_API_SECRET`) and update the workflow to add a deploy step.

## License

[MIT](LICENSE)
