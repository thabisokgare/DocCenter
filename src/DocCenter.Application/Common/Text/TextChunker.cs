namespace DocCenter.Application.Common.Text;

/// <summary>Splits raw document text into overlapping chunks sized for embedding models.</summary>
public static class TextChunker
{
    public static IReadOnlyList<string> Chunk(string text, int maxChunkSize = 800, int overlap = 100)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        var chunks = new List<string>();
        var start = 0;

        while (start < text.Length)
        {
            var length = Math.Min(maxChunkSize, text.Length - start);
            chunks.Add(text.Substring(start, length));

            if (start + length >= text.Length)
            {
                break;
            }

            start += maxChunkSize - overlap;
        }

        return chunks;
    }
}
