# Lesson 02 — EF Core & persistence

## Objective

Understand how `DbContext`, entity configurations, and migrations turn C# classes into a real SQLite
schema — and how to evolve that schema safely.

## Read first

- [ApplicationDbContext.cs](../../src/DocCenter.Infrastructure/Persistence/ApplicationDbContext.cs)
- [Configurations/*.cs](../../src/DocCenter.Infrastructure/Persistence/Configurations/) — Fluent API,
  including the `Tags` string-array-to-delimited-string conversion (`HasConversion`).
- [DependencyInjection.cs](../../src/DocCenter.Infrastructure/DependencyInjection.cs) — where
  `AddDbContext<ApplicationDbContext>` is wired to the connection string.

## Documentation to read up on

- [EF Core — getting started](https://learn.microsoft.com/ef/core/get-started/overview/first-app)
- [EF Core — managing migrations](https://learn.microsoft.com/ef/core/managing-schemas/migrations/)
- [EF Core — Fluent API configuration](https://learn.microsoft.com/ef/core/modeling/#grouping-configuration)
- [EF Core — value conversions](https://learn.microsoft.com/ef/core/modeling/value-conversions)
- [EF Core — indexes](https://learn.microsoft.com/ef/core/modeling/indexes)
- [EF Core interceptors](https://learn.microsoft.com/ef/core/logging-events-diagnostics/interceptors)
- [EF Core — SQLite provider](https://learn.microsoft.com/ef/core/providers/sqlite/)

## Starter helper

Generate the first migration yourself (this is the exercise's foundation, don't skip reading its output):

```bash
dotnet ef migrations add InitialCreate --project src/DocCenter.Infrastructure --startup-project src/DocCenter.Api
```

Open the generated file under `src/DocCenter.Infrastructure/Migrations/` and find the `Up()` method —
match each `CreateTable`/`AddColumn` call back to an entity or configuration class.

Note: SQLite has limited `ALTER TABLE` support, so EF Core's SQLite provider rebuilds whole tables for
some schema changes (e.g. adding an index sometimes recreates the table under the hood) — read the
SQLite provider doc above before you're surprised by a migration's generated SQL.

For the index exercise, add to `DocumentConfiguration.Configure`:

```csharp
// builder.HasIndex(d => d.Title);
```

For the audit-field exercise, add to `Document.cs`:

```csharp
// public DateTimeOffset? UpdatedAt { get; set; }
```

Then look at `SaveChangesInterceptor` in the EF Core docs above to set it automatically on update,
instead of setting it manually in every handler.

## Exercise

1. Generate and inspect `InitialCreate`.
2. Add an index on `Document.Title` via Fluent API, then generate a second migration
   (`AddDocumentTitleIndex`) and diff it against the first.
3. Add `UpdatedAt` to `Document`, set it via a `SaveChangesInterceptor` registered in
   `AddInfrastructure`, and prove it works with a manual update through Swagger.

## Definition of Done

- Two migrations exist and both apply cleanly (`dotnet ef database update`).
- You can explain, in your own words, what `dotnet ef migrations add` generates and why it's checked
  into source control.
- Updating a document sets `UpdatedAt` without any handler doing it explicitly.
