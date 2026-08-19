# DocCenter

A hands-on .NET learning project: a document center where you can upload documents, search them
semantically, chat with them (RAG), and keep a personal knowledge base of notes — while practicing
Clean Architecture, EF Core, testing, and AI engineering along the way.

## Solution layout (Clean Architecture)

```
DocCenter.sln
src/
  DocCenter.Domain          # Entities, no dependencies on anything else
  DocCenter.Application     # Use cases (CQRS via MediatR), interfaces Infrastructure implements
  DocCenter.Infrastructure  # EF Core (SQL Server), OpenAI-backed services, file storage
  DocCenter.Api             # ASP.NET Core Web API (controllers, DI wiring, Swagger)
tests/
  DocCenter.Application.UnitTests
client/                     # React + TypeScript (Vite) frontend
docs/
  architecture.md           # Why Clean Architecture, dependency rule, request flow
  learning-roadmap.md        # Phased curriculum: .NET, EF Core, testing, AI/RAG, system design
```

See [docs/architecture.md](docs/architecture.md), [docs/learning-roadmap.md](docs/learning-roadmap.md),
and the step-by-step [docs/lessons/](docs/lessons/README.md).

## Prerequisites

- .NET 10 SDK
- Node.js 18+ and npm
- An OpenAI API key (for embeddings + chat) — set in `src/DocCenter.Api/appsettings.json` or via
  `dotnet user-secrets set "OpenAI:ApiKey" "sk-..."` (never commit real keys)

No database server to install — the app uses SQLite, a local file-based database
(`src/DocCenter.Api/App_Data/doccenter.db`).

## Running it

Restore and build the whole solution:

```bash
dotnet restore
dotnet build
```

Run the API (applies EF Core migrations automatically in Development):

```bash
dotnet ef migrations add InitialCreate --project src/DocCenter.Infrastructure --startup-project src/DocCenter.Api
dotnet run --project src/DocCenter.Api
```

Run the tests:

```bash
dotnet test
```

Run the frontend:

```bash
cd client
npm install
npm run dev
```

The client expects the API at `http://localhost:5199` (see `client/src/api/client.ts`) and the API
allows CORS from `http://localhost:5173` (see `src/DocCenter.Api/Program.cs`) — adjust both if your
ports differ.

## Note on this scaffold

This project was hand-scaffolded (no `dotnet new` / `npm create` were run) because the local terminal
sandbox couldn't execute commands. Run `dotnet restore`/`dotnet build`/`npm install` yourself the first
time to pull in packages and confirm everything compiles; report back any errors and they'll get fixed.
