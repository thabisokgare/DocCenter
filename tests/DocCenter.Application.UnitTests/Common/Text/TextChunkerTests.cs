using DocCenter.Application.Common.Text;
using Xunit;

namespace DocCenter.Application.UnitTests.Common.Text;

public class TextChunkerTests
{
    [Fact]
    public void Chunk_ReturnsEmpty_WhenTextIsEmpty()
    {
        var result = TextChunker.Chunk(string.Empty);

        Assert.Empty(result);
    }

    [Fact]
    public void Chunk_ReturnsSingleChunk_WhenTextFitsInOneChunk()
    {
        var text = new string('a', 50);

        var result = TextChunker.Chunk(text, maxChunkSize: 800, overlap: 100);

        Assert.Single(result);
        Assert.Equal(text, result[0]);
    }

    [Fact]
    public void Chunk_SplitsIntoOverlappingChunks_WhenTextExceedsMaxSize()
    {
        var text = new string('a', 1000);

        var result = TextChunker.Chunk(text, maxChunkSize: 400, overlap: 50);

        Assert.True(result.Count > 1);
        Assert.All(result, chunk => Assert.True(chunk.Length <= 400));
    }
}
