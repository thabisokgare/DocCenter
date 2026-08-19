# Lesson 06 — API design & the React frontend

## Objective

Learn REST API design conventions and connect a typed frontend to your backend — the "full stack"
lesson.

## Read first

- [DocumentsController.cs](../../src/DocCenter.Api/Controllers/DocumentsController.cs),
  [SearchController.cs](../../src/DocCenter.Api/Controllers/SearchController.cs),
  [ChatController.cs](../../src/DocCenter.Api/Controllers/ChatController.cs) — notice the thin
  translate-only pattern from Lesson 01, now applied across a whole surface.
- [client/src/api/client.ts](../../client/src/api/client.ts) — a small typed `fetch` wrapper; no
  axios/SDK needed for an app this size.
- [client/src/App.tsx](../../client/src/App.tsx) — the RAG question/answer UI.

## Documentation to read up on

- [ASP.NET Core Web API — controller conventions](https://learn.microsoft.com/aspnet/core/web-api/)
- [REST API design best practices (Microsoft)](https://learn.microsoft.com/azure/architecture/best-practices/api-design)
- [React — thinking in React](https://react.dev/learn/thinking-in-react)
- [React — useState / useEffect](https://react.dev/reference/react/useState)
- [TypeScript handbook — everyday types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html)
- [MDN — using the Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch)

## Starter helper

Add to `client/src/api/client.ts` (pattern already established for `getDocuments`):

```ts
// deleteDocument: (id: string) =>
//   request<void>(`/documents/${id}`, { method: 'DELETE' }),
```

New component skeleton: `client/src/DocumentsPage.tsx`

```tsx
import { useEffect, useState } from 'react';
import { api, type DocumentSummary } from './api/client';

export default function DocumentsPage() {
  const [documents, setDocuments] = useState<DocumentSummary[]>([]);

  useEffect(() => {
    // api.getDocuments().then(setDocuments);
  }, []);

  return (
    <section>
      <h2>Documents</h2>
      {/* list documents, add a delete button wired to api.deleteDocument */}
    </section>
  );
}
```

You'll need basic routing to show both `App`'s chat view and a documents view —
see [react-router-dom docs](https://reactrouter.com/en/main/start/tutorial) (already a dependency in
`package.json`).

## Exercise

1. Add `deleteDocument` to the typed API client.
2. Build `DocumentsPage` listing documents with a working delete button (calls your Lesson 01 endpoint).
3. Build an upload form (title, tags, file input) that posts multipart form data to
   `POST api/documents` — check `DocumentsController.Upload`'s expected fields.
4. Wire simple navigation between the chat view and the documents view with `react-router-dom`.

## Definition of Done

- You can upload a document and see it appear in the documents list without a page refresh.
- You can delete a document from the UI and it disappears from both the list and the database.
- No `any` types in the new TypeScript code — everything the API returns has a proper interface.
