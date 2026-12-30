using SmartDocs.Application.Services;

namespace SmartDocs.Tests;

public class TextChunkerTests
{
    [Fact]
    public void EmptyText_ShouldReturnEmptyList()
    {
        var chunker = new TextChunker();

        var chunks = chunker.ChunkText("");

        Assert.Empty(chunks);
    }

    [Fact]
    public void ShortText_ShouldReturnSingleChunk()
    {
        var chunker = new TextChunker();
        var text = "Sunrise Yoga Studio is located in Patna.";

        var chunks = chunker.ChunkText(text);

        Assert.Single(chunks);
        Assert.Equal(text, chunks[0]);
    }

    [Fact]
    public void LongText_ShouldReturnMultipleChunks()
    {
        var chunker = new TextChunker();
        var text = new string('a', 2500);

        var chunks = chunker.ChunkText(text);

        Assert.Equal(3, chunks.Count);
        Assert.All(chunks, chunk => Assert.True(chunk.Length <= 1000));
    }

    [Fact]
    public void OverlapGreaterThanChunkSize_ShouldThrowException()
    {
        var chunker = new TextChunker();

        Assert.Throws<ArgumentException>(() => chunker.ChunkText("Hello", 100, 100));
    }
}