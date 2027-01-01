using Microsoft.EntityFrameworkCore;
using SmartDocs.Application.Interfaces;
using SmartDocs.Domain.Entities;

namespace SmartDocs.Infrastructure.Persistence.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly SmartDocsDbContext _db;

    public DocumentRepository(SmartDocsDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Document document)
    {
        await _db.Documents.AddAsync(document);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Document>> GetAllAsync()
    {
        return await _db.Documents.ToListAsync();
    }

    public async Task AddChunksAsync(List<DocumentChunk> chunks)
    {
        await _db.DocumentChunks.AddRangeAsync(chunks);
        await _db.SaveChangesAsync();
    }

    public async Task<List<DocumentChunk>> GetAllChunksAsync()
    {
        return await _db.DocumentChunks
            .Where(chunk => chunk.Embedding != string.Empty)
            .ToListAsync();
    }

    public async Task<List<DocumentChunk>> GetChunksByDocumentIdAsync(Guid documentId)
    {
        return await _db.DocumentChunks
            .Where(chunk => chunk.DocumentId == documentId && chunk.Embedding != string.Empty)
            .OrderBy(chunk => chunk.ChunkIndex)
            .ToListAsync();
    }

    public async Task<Document?> GetByHashAsync(string fileHash)
    {
        return await _db.Documents
            .FirstOrDefaultAsync(document => document.FileHash == fileHash);
    }


}