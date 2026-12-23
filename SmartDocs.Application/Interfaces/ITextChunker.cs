namespace SmartDocs.Application.Interfaces;
public interface ITextChunker
{
    List<string> ChunkText(string text, int chunkSize = 1000, int overlap = 200);
}