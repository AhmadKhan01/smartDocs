using Microsoft.AspNetCore.Mvc;
using SmartDocs.Application.Interfaces;
using SmartDocs.Domain.Entities;

namespace SmartDocs.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IPdfTextExtractor _pdfTextExtractor;

    public DocumentsController(IDocumentRepository documentRepository, IPdfTextExtractor pdfTextExtractor)
    {
        _documentRepository = documentRepository;
        _pdfTextExtractor = pdfTextExtractor;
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

        string extractedText;
        using (var pdfStream = file.OpenReadStream())
        {
            extractedText = await _pdfTextExtractor.ExtractTextAsync(pdfStream);
        }

        var document = new Document
        {
            Id = Guid.NewGuid(),
            FileName = file.FileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            ExtractedText = extractedText, 
            UploadedAt = DateTime.UtcNow
        };
        await _documentRepository.AddAsync(document);
        return Ok(new {document.Id, document.FileName, TextLength = extractedText.Length, Message = "File uploaded successfully."});
    }
}