import { useEffect, useState } from 'react';
import { api, type AskQuestionResult } from './api/client';

export default function App() {
    const [question, setQuestion] = useState('');
    const [result, setResult] = useState<AskQuestionResult | null>(null);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        document.title = 'DocCenter';
    }, []);

    async function handleAsk(event: React.FormEvent) {
        event.preventDefault();
        setLoading(true);
        setError(null);
        try {
            setResult(await api.ask(question));
        } catch (err) {
            setError(err instanceof Error ? err.message : 'Something went wrong.');
        } finally {
            setLoading(false);
        }
    }

    return (
        <main style={{ maxWidth: 720, margin: '2rem auto', fontFamily: 'sans-serif' }}>
            <h1>DocCenter</h1>
            <p>Ask a question grounded in your uploaded documents.</p>

            <form onSubmit={handleAsk}>
                <input
                    value={question}
                    onChange={(event) => setQuestion(event.target.value)}
                    placeholder="Ask about your docs..."
                    style={{ width: '70%', padding: '0.5rem' }}
                />
                <button type="submit" disabled={loading || !question}>
                    {loading ? 'Asking...' : 'Ask'}
                </button>
            </form>

            {error && <p style={{ color: 'crimson' }}>{error}</p>}

            {result && (
                <section>
                    <h2>Answer</h2>
                    <p>{result.answer}</p>
                    <h3>Sources</h3>
                    <ul>
                        {result.sources.map((source, index) => (
                            <li key={index}>
                                <strong>{source.documentTitle}</strong>: {source.chunkContent}
                            </li>
                        ))}
                    </ul>
                </section>
            )}
        </main>
    );
}
