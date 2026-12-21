using SmartDocs.Domain.Entities;
namespace SmartDocs.Application.Interfaces;    

public interface IDocumentRepository
{
    Task AddAsync(Document document);
    Task<List<Document>> GetAllAsync();
}