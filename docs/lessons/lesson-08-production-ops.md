# Lesson 08 — Running it like production

## Objective

Take the app from "runs on my machine" to "operable": observable, testable in CI, and reproducible
via containers.

## Read first

- [Program.cs](../../src/DocCenter.Api/Program.cs) — current minimal hosting setup (Swagger, CORS,
  auto-migrate in Development).
- [README.md](../../README.md) — current manual run instructions you're about to partially automate.

## Documentation to read up on

- [ASP.NET Core — logging](https://learn.microsoft.com/aspnet/core/fundamentals/logging/)
- [ASP.NET Core — health checks](https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks)
- [ASP.NET Core — authentication overview](https://learn.microsoft.com/aspnet/core/security/authentication/)
- [GitHub Actions — building and testing .NET](https://docs.github.com/actions/automating-builds-and-tests/building-and-testing-net)
- [Docker — multi-stage builds for .NET](https://learn.microsoft.com/dotnet/core/docker/build-container)
- [Docker Compose overview](https://docs.docker.com/compose/)

## Starter helper

Health check registration (`Program.cs`):

```csharp
// builder.Services.AddHealthChecks()
//     .AddDbContextCheck<ApplicationDbContext>();
// ...
// app.MapHealthChecks("/health");
```

Minimal GitHub Actions workflow skeleton (`.github/workflows/ci.yml`):

```yaml
# name: CI
# on: [push, pull_request]
# jobs:
#   build-and-test:
#     runs-on: ubuntu-latest
#     steps:
#       - uses: actions/checkout@v4
#       - uses: actions/setup-dotnet@v4
#         with: { dotnet-version: '8.0.x' }
#       - run: dotnet restore
#       - run: dotnet build --no-restore
#       - run: dotnet test --no-build
#       - uses: actions/setup-node@v4
#         with: { node-version: '20' }
#       - run: npm ci --prefix client
#       - run: npm run build --prefix client
```

Dockerfile skeleton for the API (`src/DocCenter.Api/Dockerfile`):

```dockerfile
# FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
# ...restore + publish...
# FROM mcr.microsoft.com/dotnet/aspnet:8.0
# ...copy publish output, ENTRYPOINT...
```

## Exercise

1. Add structured logging (log the question + top source scores in `AskQuestionCommandHandler` — no
   secrets, no full document text).
2. Add `/health` with a DB check.
3. Write the GitHub Actions CI workflow; make it fail on purpose once (break a test) to confirm it
   actually catches problems.
4. Containerize the API and add a `docker-compose.yml` with the API + SQL Server + client.

## Definition of Done

- `docker compose up` brings up API + DB + client together, and the chat flow works end-to-end
  against the containerized stack.
- CI runs on every push and fails when tests fail.
- `/health` reports unhealthy if the DB connection string is wrong (test this deliberately).
