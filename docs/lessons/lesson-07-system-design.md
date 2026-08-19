# Lesson 07 — System design: scaling DocCenter

## Objective

Practice the mental model of "how would this break at scale, and what's the smallest change that
fixes it" — the core system-design skill.

## Read first

- [architecture.md](../architecture.md) — current single-process, synchronous request flow.
- [SearchDocumentsQuery.cs](../../src/DocCenter.Application/Documents/Queries/SearchDocuments/SearchDocumentsQuery.cs)
  — loads **every** chunk into memory on every search. Ask yourself: what happens at 100k chunks?
- [UploadDocumentCommand.cs](../../src/DocCenter.Application/Documents/Commands/UploadDocument/UploadDocumentCommand.cs)
  — embeds every chunk synchronously inside the HTTP request. What happens if OpenAI is slow, or the
  document is 500 pages?

## Documentation to read up on

- [Azure architecture — CQRS + async processing patterns](https://learn.microsoft.com/azure/architecture/patterns/)
- [.NET — System.Threading.Channels (in-process queue)](https://learn.microsoft.com/dotnet/core/extensions/channels)
- [Background tasks with hosted services in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/host/hosted-services)
- [Caching guidance](https://learn.microsoft.com/aspnet/core/performance/caching/overview)
- [Database indexing & query performance basics](https://learn.microsoft.com/sql/relational-databases/sql-server-index-design-guide)
- [pgvector / vector databases overview](https://learn.microsoft.com/azure/ai-services/openai/concepts/use-your-data) (concept transfers even though this app uses SQL Server)

## Starter helper

Sketch this on paper/Mermaid before writing code — a diagram is the deliverable for the first part
of this exercise:

```mermaid
flowchart LR
  Client -->|upload| Api
  Api -->|enqueue| Queue[("In-process Channel<T>")]
  Queue --> Worker[BackgroundService]
  Worker -->|embed + persist| DB
```

Skeleton for decoupling ingestion (`src/DocCenter.Api/Workers/DocumentIngestionWorker.cs`):

```csharp
// public class DocumentIngestionWorker(Channel<Guid> queue, IServiceScopeFactory scopeFactory)
//     : BackgroundService
// {
//     protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//     {
//         await foreach (var documentId in queue.Reader.ReadAllAsync(stoppingToken))
//         {
//             // resolve a scoped handler/service and do the embedding work here
//         }
//     }
// }
```

## Exercise

1. Diagram the current synchronous flow and a proposed async flow (upload returns immediately with a
   "processing" status; embedding happens in the background).
2. Implement it with `System.Threading.Channels` + a `BackgroundService` — the simplest possible queue,
   entirely in-process (no external broker yet).
3. Add a `Document.Status` field (`Pending`/`Ready`/`Failed`) so the frontend can show upload progress.
4. Write up (in a `KnowledgeNote`) what you'd change to make this durable across process restarts
   (hint: a real message broker — Azure Service Bus, RabbitMQ, or a DB-backed outbox table).

## Definition of Done

- Uploading a large document returns the HTTP response immediately; embedding happens after, visible
  via the `Status` field.
- You can explain the tradeoff between the in-process `Channel<T>` approach and a real message broker.
- You have a written opinion on when `SearchDocumentsQueryHandler`'s in-memory approach needs to be
  replaced by a real vector index, and what "needs to be replaced" would look like in metrics (latency,
  chunk count, etc).
