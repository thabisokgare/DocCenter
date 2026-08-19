# Lesson 04 — AI engineering: chunking & embeddings

## Objective

Understand why raw documents can't be handed straight to a language model, and how chunking +
embeddings turn text into something searchable by *meaning* rather than keywords.

## Read first

- [TextChunker.cs](../../src/DocCenter.Application/Common/Text/TextChunker.cs) — fixed-size,
  overlapping chunks.
- [UploadDocumentCommand.cs](../../src/DocCenter.Application/Documents/Commands/UploadDocument/UploadDocumentCommand.cs)
  — chunks each get embedded and stored as `DocumentChunk.EmbeddingJson`.
- [OpenAiEmbeddingService.cs](../../src/DocCenter.Infrastructure/Services/OpenAiEmbeddingService.cs)
  — the actual HTTP call to OpenAI's embeddings endpoint.

## Documentation to read up on

- [OpenAI — embeddings guide](https://platform.openai.com/docs/guides/embeddings)
- [What is a vector embedding? (conceptual)](https://learn.microsoft.com/azure/ai-services/openai/concepts/understand-embeddings)
- [Cosine similarity (math background)](https://en.wikipedia.org/wiki/Cosine_similarity)
- [Chunking strategies for RAG](https://learn.microsoft.com/azure/search/vector-search-how-to-chunk-documents)
- [pgvector (Postgres vector extension, for later)](https://github.com/pgvector/pgvector)

## Starter helper

Read `SearchDocumentsQueryHandler`'s `CosineSimilarity` method — it's naive on purpose (loads every
chunk into memory, computes similarity in a loop). Your exercise is to reason about, then experiment
with, chunk size trade-offs:

```csharp
// Try these and note what changes in search relevance:
TextChunker.Chunk(text, maxChunkSize: 200, overlap: 20);   // smaller, more precise, less context
TextChunker.Chunk(text, maxChunkSize: 1500, overlap: 200); // bigger, more context, less precise
```

## Exercise

1. Upload the same document 3 times with different `maxChunkSize` values (temporarily hardcode it),
   then run the same search query against each and compare which chunks come back.
2. Write a `KnowledgeNote` (via the API or Swagger) summarizing: what an embedding actually is, why
   cosine similarity works for comparing them, and which chunk size you'd pick for this app and why.
3. Optional stretch: log the token count of each chunk (rough estimate: `text.Length / 4`) and reason
   about embedding API cost per document.

## Definition of Done

- You can explain, without looking at the code, what happens between "user uploads a PDF" and
  "chunks exist with embeddings in the database."
- You have a documented (note or comment) opinion on chunk size trade-offs backed by your own test.
