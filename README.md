# SkyRoute — Hotel Stay Availability

Search, reserve, and look up hotel stays aggregated across two in-process stub providers (PremierStays, BudgetNests). No auth, no real provider calls, no persistence beyond process lifetime — see [spec.md](./spec.md) for the full domain/API contract.

## Stack

- **Backend:** .NET 8 Minimal API (C#) — `HotelStay.Api`
- **Tests:** xUnit — `HotelStay.Tests`
- **Frontend:** React + Vite (JavaScript, no TypeScript) + Tailwind CSS — `hotel-stay-ui`

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 20.19+ or 22.12+](https://nodejs.org/) and npm (Vite 8's minimum)

## 1. Clone and restore

```bash
git clone <repo-url>
cd TestChallenge
dotnet restore HotelStay.slnx
cd hotel-stay-ui && npm install && cd ..
```

## 2. Run the backend

```bash
cd HotelStay.Api
dotnet run
```

By default this listens on `http://localhost:5244` (see `Properties/launchSettings.json`; an HTTPS profile is also available on `https://localhost:7113`). On first run it will prompt to trust the local dev HTTPS certificate if you use the `https` profile — safe to accept for local development.

Once running:

- Swagger UI: `http://localhost:5244/swagger`
- Health check: `http://localhost:5244/health`
- API base: `http://localhost:5244/hotels/...` (`search`, `reserve`, `reservation/{reference}`, `destinations`)

Data is in-memory only and resets on restart.

## 3. Run the frontend

In a second terminal:

```bash
cd hotel-stay-ui
npm run dev
```

Opens on `http://localhost:5173` (Vite picks the next free port if that one's taken). It talks to the API at `http://localhost:5244` by default. To point it at a different API URL, create `hotel-stay-ui/.env.local`:

```
VITE_API_BASE_URL=http://localhost:5244
```

The backend has CORS enabled for any origin, so no extra configuration is needed to call it from the Vite dev server.

## 4. Run the tests

```bash
dotnet test HotelStay.Tests/HotelStay.Tests.csproj
```

Covers provider seed-data guarantees, pricing/enum mapping, search aggregation and provider-failure resilience, the reservation store, and all four endpoints end-to-end via `WebApplicationFactory`.

> **Windows note:** if Smart App Control is enabled on your machine, it may block the freshly-built test DLL from loading with `FileLoadException: ... An Application Control policy has blocked this file.` This is an OS-level policy, not a project issue — rebuilding, running from an IDE's Test Explorer, or running in CI typically avoids it.

## Other useful commands

| Command | Where | What |
|---|---|---|
| `dotnet build HotelStay.slnx` | root | Build both API and test projects |
| `npm run lint` | `hotel-stay-ui` | Lint the frontend |
| `npm run build` | `hotel-stay-ui` | Production frontend build (`dist/`) |
| `dotnet publish -c Release` | `HotelStay.Api` | Production backend build |

## Project layout

```
HotelStay.Api/      Minimal API — endpoints, domain model, providers, services
HotelStay.Tests/    xUnit unit + integration tests
hotel-stay-ui/      React + Vite + Tailwind frontend
spec.md             Domain model, provider contract, and API contract (source of truth)
```
