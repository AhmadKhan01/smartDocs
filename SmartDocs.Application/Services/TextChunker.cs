using SmartDocs.Application.Interfaces;

namespace SmartDocs.Application.Services;
public class TextChunker : ITextChunker
{
    public List<string> ChunkText(string text, int chunkSize = 1000, int overlap = 200)
    {
        var chunks = new List<string>();

        if (string.IsNullOrWhiteSpace(text))
        {
            return chunks;
        }

        if (overlap >= chunkSize)
        {
            throw new ArgumentException("Overlap must be smaller than chunk size.");
        }

        int start = 0;

        while (start < text.Length)
        {
            int length = Math.Min(chunkSize, text.Length - start);
            string chunk = text.Substring(start, length).Trim();

            if (chunk.Length > 0)
            {
                chunks.Add(chunk);
            }

            if (start + length >= text.Length)
            {
                break;
            }

            start += chunkSize - overlap;
        }

        return chunks;
    }
}