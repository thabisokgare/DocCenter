# Lesson 05 — AI engineering: RAG & prompts

## Objective

Understand Retrieval-Augmented Generation end-to-end, and practice prompt engineering to improve
answer quality and reduce hallucination.

## Read first

- [AskQuestionCommand.cs](../../src/DocCenter.Application/Chat/Commands/AskQuestion/AskQuestionCommand.cs)
  — retrieval (`SearchDocumentsQuery`) then generation (`IChatCompletionService`).
- [architecture.md](../architecture.md) — the RAG sequence diagram.
- [OpenAiChatCompletionService.cs](../../src/DocCenter.Infrastructure/Services/OpenAiChatCompletionService.cs)

## Documentation to read up on

- [RAG — conceptual overview](https://learn.microsoft.com/azure/search/retrieval-augmented-generation-overview)
- [OpenAI — prompt engineering guide](https://platform.openai.com/docs/guides/prompt-engineering)
- [OpenAI — chat completions API reference](https://platform.openai.com/docs/api-reference/chat)
- [Grounding & reducing hallucination](https://learn.microsoft.com/azure/ai-services/openai/concepts/prompt-engineering)

## Starter helper

Current system prompt (in `AskQuestionCommandHandler`):

```csharp
private const string SystemPrompt =
    "You are DocCenter's assistant. Answer only using the provided context. " +
    "If the context does not contain the answer, say you don't know.";
```

Things to experiment with (change one at a time, compare answers on the same question):

```csharp
// 1. Ask for citations:
// "...Cite the document title in brackets after each claim, e.g. [My Doc]."

// 2. Ask for a confidence signal:
// "...If you are not confident, say so explicitly."

// 3. Limit hallucinated elaboration:
// "...Do not add information not present in the context, even if you know it."
```

Also try changing `SearchDocumentsQuery`'s `TopK` (currently 5) — too few sources starves the model,
too many drowns the real answer in noise.

## Exercise

1. Run the same question through 3 different system prompts and record the answers (a `KnowledgeNote`
   per experiment works well).
2. Add citations to the answer: modify the prompt to ask the model to reference `[DocumentTitle]`, and
   verify the frontend (`App.tsx`) already surfaces `sources` alongside the answer.
3. Try a deliberately unanswerable question (something not in any uploaded doc) and confirm the model
   says it doesn't know, rather than making something up. If it hallucinates, tighten the prompt.

## Definition of Done

- You have at least 3 documented prompt variants with your own comparison notes.
- Asking about something not in your documents reliably produces an honest "I don't know" style answer.
- You can explain, in your own words, why RAG is described as "retrieval before generation" and what
  problem it solves compared to just asking the model directly.
