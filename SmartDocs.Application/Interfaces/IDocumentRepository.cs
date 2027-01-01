using SmartDocs.Domain.Entities;
namespace SmartDocs.Application.Interfaces;    

public interface IDocumentRepository
{
    Task AddAsync(Document document);
    Task<List<Document>> GetAllAsync();

    Task AddChunksAsync(List<DocumentChunk> chunks);

    Task<List<DocumentChunk>> GetAllChunksAsync();

    Task<List<DocumentChunk>> GetChunksByDocumentIdAsync(Guid documentId);

    Task<Document?> GetByHashAsync(string fileHash);
}