namespace SmartDocs.Application.Interfaces;

public interface IEmbeddingService
{
    Task<float[]> GetEmbeddingAsync(string text, bool isQuery = false);
}