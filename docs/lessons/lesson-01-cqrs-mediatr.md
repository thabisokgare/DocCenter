# Lesson 01 — CQRS & MediatR fundamentals

## Objective

Understand the request/handler pattern this whole codebase is built on, and prove it by adding a
new use case end-to-end (command → handler → controller → test).

## Read first

- [UploadDocumentCommand.cs](../../src/DocCenter.Application/Documents/Commands/UploadDocument/UploadDocumentCommand.cs)
  — the record is pure data, the handler is the only place with behavior.
- [DocumentsController.cs](../../src/DocCenter.Api/Controllers/DocumentsController.cs) — notice it has
  zero business logic, only `sender.Send(...)`.
- [Document.cs](../../src/DocCenter.Domain/Entities/Document.cs) — an entity has identity (`Id`); a
  command is a `record` (value-based, immutable).

## Documentation to read up on

- [MediatR wiki — sending requests to handlers](https://github.com/jbogard/MediatR/wiki)
- [C# records](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/record)
- [Primary constructors (C# 12)](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-12#primary-constructors)
- [ASP.NET Core: routing to controller actions](https://learn.microsoft.com/aspnet/core/mvc/controllers/routing)
- [CQRS pattern overview](https://learn.microsoft.com/azure/architecture/patterns/cqrs)

## Starter helper

Folder to create: `src/DocCenter.Application/Documents/Commands/DeleteDocument/`

```csharp
// DeleteDocumentCommand.cs — fill in the handler yourself
using DocCenter.Application.Common.Interfaces;
using MediatR;

namespace DocCenter.Application.Documents.Commands.DeleteDocument;

public record DeleteDocumentCommand(Guid Id) : IRequest;

public class DeleteDocumentCommandHandler(IApplicationDbContext dbContext) : IRequestHandler<DeleteDocumentCommand>
{
    public async Task Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
    {
        // 1. Find the document by request.Id (dbContext.Documents.FindAsync / FirstOrDefaultAsync)
        // 2. If not found, decide how to signal that (throw a custom NotFoundException? return early?)
        // 3. dbContext.Documents.Remove(document)
        // 4. await dbContext.SaveChangesAsync(cancellationToken)
    }
}
```

Controller stub (add inside `DocumentsController`):

```csharp
[HttpDelete("{id:guid}")]
public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
{
    // await sender.Send(new DeleteDocumentCommand(id), cancellationToken);
    // return NoContent(); — or NotFound() if you added not-found handling
}
```

## Exercise

1. Implement `DeleteDocumentCommandHandler` fully (including a sensible not-found behavior).
2. Wire the `DELETE api/documents/{id}` route.
3. Add a test in `tests/DocCenter.Application.UnitTests` for the handler (a fake/mock `IApplicationDbContext`
   is trickier here than for `TextChunker` — that's intentional, see Lesson 03).

## Definition of Done

- `dotnet build` succeeds.
- Deleting a real (seeded) document via Swagger returns 204 and the row is gone from the DB.
- Deleting a non-existent id returns a sensible status code (404, not 500).
- At least one automated test covers the handler.
