# Learning Roadmap

A suggested order to work through DocCenter so it teaches .NET, software engineering principles,
AI engineering, and system design together — instead of separately.

For step-by-step lessons with documentation links and starter code for each phase, see
[docs/lessons/README.md](lessons/README.md).

## Phase 1 — .NET & C# fundamentals (using Domain + Application)

- Read `src/DocCenter.Domain/Entities/*.cs`. Understand why entities have no framework dependencies.
- Read the CQRS handlers in `src/DocCenter.Application`. Learn MediatR's request/handler pattern and
  why it decouples "what happens" from "who calls it."
- Exercise: add a `DeleteDocumentCommand` (command, handler, controller route, test).

## Phase 2 — Persistence & EF Core

- Read `ApplicationDbContext` and the `Configurations/*.cs` fluent-API classes.
- Run `dotnet ef migrations add InitialCreate ...` yourself and inspect the generated migration.
- Exercise: add an index on `Document.Title`, add a `Updated` audit field with an EF interceptor.

## Phase 3 — Testing & software engineering principles

- Read `tests/DocCenter.Application.UnitTests/Common/Text/TextChunkerTests.cs` as an example of
  testing pure logic in isolation (no DB, no HTTP).
- Exercise: write a handler test using Moq against `IApplicationDbContext`/`IEmbeddingService`.
- Learn SOLID by tracing how `IEmbeddingService`/`IChatCompletionService` let you swap OpenAI for a
  local model without touching Application code (Dependency Inversion in practice).

## Phase 4 — AI engineering (RAG pipeline)

- Read `docs/architecture.md`'s sequence diagram for `AskQuestionCommand`.
- Understand chunking (`TextChunker`), embeddings, and cosine similarity ranking
  (`SearchDocumentsQueryHandler`).
- Exercise: replace the naive in-memory similarity search with a real vector index; compare
  relevance and latency.
- Exercise: add prompt-engineering improvements (few-shot examples, citation formatting) and measure
  answer quality manually.

## Phase 5 — API design & the frontend

- Read the controllers in `src/DocCenter.Api/Controllers`. Notice they contain no business logic —
  only translate HTTP <-> MediatR.
- Read `client/src/api/client.ts` and `App.tsx` for a minimal typed API client + RAG UI.
- Exercise: add a Documents list page and an Upload form to the React client.

## Phase 6 — System design

- Sketch (on paper or Mermaid) how you'd scale this: separate the embedding/ingestion pipeline into
  a background worker/queue, move file storage to blob storage, shard the vector index.
- Exercise: introduce a message queue (e.g. simple in-process `Channel<T>` first, then a real broker)
  so document ingestion doesn't block the upload HTTP request.
- Exercise: add caching for repeated searches, and reason about cache invalidation.

## Phase 7 — Operate it like production

- Add structured logging, health checks (`/health`), and basic auth.
- Add a CI workflow (`dotnet build`, `dotnet test`, `npm run build`) once you're happy with the app.
- Containerize with Docker Compose (API + SQL Server + client).

Use your personal `KnowledgeNote`s inside the app itself to log what you learn at each phase — that's
the "learning journal" half of DocCenter's purpose.
