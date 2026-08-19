# Architecture

## The Dependency Rule

Clean Architecture's one rule: **dependencies point inward**. Outer layers depend on inner layers,
never the reverse.

```mermaid
flowchart LR
  Api --> Infrastructure
  Api --> Application
  Infrastructure --> Application
  Application --> Domain
```

- **Domain**: entities only (`Document`, `DocumentChunk`, `KnowledgeNote`). Zero dependencies. If you
  changed database or web framework tomorrow, this folder wouldn't need to change.
- **Application**: use cases as CQRS commands/queries (MediatR handlers), plus the *interfaces*
  (`IApplicationDbContext`, `IEmbeddingService`, `IChatCompletionService`, `IFileStorageService`) that
  outer layers must implement. Application defines *what* the system does, not *how*.
- **Infrastructure**: implements those interfaces — EF Core `ApplicationDbContext` (SQL Server),
  `OpenAiEmbeddingService`/`OpenAiChatCompletionService` (HTTP calls to OpenAI), `LocalFileStorageService`
  (disk I/O). This is where all the "messy" I/O concerns live.
- **Api**: the composition root. Wires DI (`AddApplication`, `AddInfrastructure`), exposes HTTP
  controllers that just translate requests into MediatR `Send()` calls.

Why this matters for learning: it forces you to separate *business rules* from *frameworks*, which is
the core system-design skill this project is meant to build. You can unit test `Application` handlers
with fakes/mocks and never touch a real database.

## Request flow example: "Ask a question" (RAG)

```mermaid
sequenceDiagram
  participant Client
  participant ChatController
  participant AskQuestionHandler
  participant SearchDocumentsHandler
  participant EmbeddingService
  participant ChatCompletionService
  participant DB

  Client->>ChatController: POST /api/chat/ask {question}
  ChatController->>AskQuestionHandler: Send(AskQuestionCommand)
  AskQuestionHandler->>SearchDocumentsHandler: Send(SearchDocumentsQuery)
  SearchDocumentsHandler->>EmbeddingService: EmbedAsync(question)
  SearchDocumentsHandler->>DB: load chunks + cosine similarity rank
  DB-->>SearchDocumentsHandler: top-k chunks
  SearchDocumentsHandler-->>AskQuestionHandler: sources
  AskQuestionHandler->>ChatCompletionService: CompleteAsync(system+context+question)
  ChatCompletionService-->>AskQuestionHandler: answer
  AskQuestionHandler-->>ChatController: answer + sources
  ChatController-->>Client: 200 OK
```

## Where to extend as you learn

- Swap naive in-memory cosine similarity (`SearchDocumentsQueryHandler`) for a real vector store
  (pgvector, Azure AI Search, Qdrant) once you understand why it doesn't scale.
- Add `FluentValidation` validators + a MediatR pipeline behavior for cross-cutting validation.
- Add a logging/telemetry pipeline behavior (MediatR `IPipelineBehavior`) to see how the request
  pipeline pattern generalizes.
- Add authentication/authorization once the core flow works — deliberately deferred to keep the first
  pass focused.
