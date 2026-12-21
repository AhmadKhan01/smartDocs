using Microsoft.AspNetCore.Mvc;
using SmartDocs.Application.Interfaces;
using SmartDocs.Domain.Entities;

namespace SmartDocs.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentRepository _documentRepository;

    public DocumentsController(IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllDocuments()
    {
        var documents = await _documentRepository.GetAllAsync();
        return Ok(documents);
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded.");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if(extension !=".pdf")
        {
            return BadRequest("Only PDF files are allowed.");
        }

        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        Directory.CreateDirectory(uploadsFolder);

        var storedFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, storedFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var document = new Document
        {
            Id = Guid.NewGuid(),
            FileName = file.FileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            ExtractedText = null, 
            UploadedAt = DateTime.UtcNow
        };
        await _documentRepository.AddAsync(document);
        return Ok(new {document.Id, document.FileName, Message = "File uploaded successfully."});
    }
}