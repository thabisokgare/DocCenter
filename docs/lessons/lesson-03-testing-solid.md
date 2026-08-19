# Lesson 03 — Testing & SOLID

## Objective

Learn to test business logic in isolation, and see Dependency Inversion (the "D" in SOLID) working
for real in this codebase.

## Read first

- [TextChunkerTests.cs](../../tests/DocCenter.Application.UnitTests/Common/Text/TextChunkerTests.cs)
  — testing a pure function, no mocks needed.
- [IEmbeddingService.cs](../../src/DocCenter.Application/Common/Interfaces/IEmbeddingService.cs) and
  [IChatCompletionService.cs](../../src/DocCenter.Application/Common/Interfaces/IChatCompletionService.cs)
  — Application defines the contract; Infrastructure (`OpenAiEmbeddingService`) implements it. Swap
  the implementation and Application code never changes. That's Dependency Inversion.

## Documentation to read up on

- [xUnit — getting started](https://xunit.net/docs/getting-started/netcore/cmdline)
- [Moq quickstart](https://github.com/devlooped/moq/wiki/Quickstart)
- [SOLID principles explained](https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures#the-solid-principles)
- [Testing EF Core apps (mocking DbContext / in-memory provider)](https://learn.microsoft.com/ef/core/testing/)
- [Arrange-Act-Assert pattern](https://learn.microsoft.com/dotnet/core/testing/unit-testing-best-practices#arranging-your-tests)

## Starter helper

Mocking `DbSet<T>` directly with Moq is painful (it needs `IQueryable` plumbing). Two realistic options
— read the EF Core testing doc above, then pick one and justify your choice in the PR/notes:

```csharp
// Option A: EF Core's InMemory provider — real DbContext, fake database.
// dotnet add tests/DocCenter.Application.UnitTests package Microsoft.EntityFrameworkCore.InMemory
var options = new DbContextOptionsBuilder<ApplicationDbContext>()
    .UseInMemoryDatabase(Guid.NewGuid().ToString())
    .Options;
var context = new ApplicationDbContext(options);

// Option B: wrap only the DbSet you need behind a narrower interface and mock that instead.
```

Test skeleton for the `DeleteDocumentCommand` from Lesson 01:

```csharp
[Fact]
public async Task Handle_RemovesDocument_WhenItExists()
{
    // Arrange: seed a Document into the in-memory context
    // Act: await handler.Handle(new DeleteDocumentCommand(document.Id), CancellationToken.None)
    // Assert: dbContext.Documents should no longer contain it
}
```

## Exercise

1. Add the test for `DeleteDocumentCommandHandler` (if not already done in Lesson 01).
2. Write a test proving `AskQuestionCommandHandler` calls `IChatCompletionService.CompleteAsync` with a
   prompt that contains the retrieved context (mock `ISender`/`IChatCompletionService` with Moq).
3. In your own words (a `KnowledgeNote` or comment), explain how swapping `OpenAiEmbeddingService` for
   a fake in a test demonstrates Dependency Inversion — and name one other SOLID principle you can
   point to somewhere in this codebase.

## Definition of Done

- `dotnet test` passes, including your new tests.
- No test touches a real database or makes a real HTTP call.
- You can explain why `Application` has zero package reference to EF Core's SQL Server provider or to
  any HTTP client — only to abstractions it defines itself.
