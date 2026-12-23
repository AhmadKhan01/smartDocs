using Microsoft.EntityFrameworkCore;
using SmartDocs.Domain.Entities;

namespace SmartDocs.Infrastructure.Persistence;

public class SmartDocsDbContext : DbContext
{
    public SmartDocsDbContext(DbContextOptions<SmartDocsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Document> Documents => Set<Document>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<DocumentChunk> DocumentChunks => Set<DocumentChunk>();
    
}