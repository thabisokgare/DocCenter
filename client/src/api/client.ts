export const API_BASE_URL = 'http://localhost:5199/api';

async function request<T>(path: string, init?: RequestInit): Promise<T> {
    const response = await fetch(`${API_BASE_URL}${path}`, {
        headers: { 'Content-Type': 'application/json', ...init?.headers },
        ...init,
    });

    if (!response.ok) {
        throw new Error(`Request to ${path} failed with status ${response.status}`);
    }

    return response.status === 204 ? (undefined as T) : ((await response.json()) as T);
}

export interface DocumentSummary {
    id: string;
    title: string;
    fileName: string;
    tags: string[];
    uploadedAt: string;
}

export interface SearchResult {
    documentId: string;
    documentTitle: string;
    chunkContent: string;
    score: number;
}

export interface AskQuestionResult {
    answer: string;
    sources: SearchResult[];
}

export interface Note {
    id: string;
    title: string;
    content: string;
    tags: string[];
    createdAt: string;
}

export const api = {
    getDocuments: () => request<DocumentSummary[]>('/documents'),
    search: (query: string) => request<SearchResult[]>(`/search?q=${encodeURIComponent(query)}`),
    ask: (question: string) =>
        request<AskQuestionResult>('/chat/ask', { method: 'POST', body: JSON.stringify({ question }) }),
    getNotes: () => request<Note[]>('/notes'),
    createNote: (title: string, content: string, tags: string[]) =>
        request<string>('/notes', { method: 'POST', body: JSON.stringify({ title, content, tags }) }),
};
