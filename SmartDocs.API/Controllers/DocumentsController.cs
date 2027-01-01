using Microsoft.AspNetCore.Mvc;
using SmartDocs.Application.Interfaces;
using SmartDocs.Domain.Entities;
using System.Text.Json;
using System.Security.Cryptography;

namespace SmartDocs.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IPdfTextExtractor _pdfTextExtractor;
    private readonly ITextChunker _textChunker;
    private readonly IEmbeddingService _embeddingService;
    private readonly IFileStorageService _fileStorageService;

    public DocumentsController(
        IDocumentRepository documentRepository,
        IPdfTextExtractor pdfTextExtractor,
        ITextChunker textChunker,
        IEmbeddingService embeddingService,
        IFileStorageService fileStorageService)
    {
        _documentRepository = documentRepository;
        _pdfTextExtractor = pdfTextExtractor;
        _textChunker = textChunker;
        _embeddingService = embeddingService;
        _fileStorageService = fileStorageService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllDocuments()
    {
        var documents = await _documentRepository.GetAllAsync();
        var result = documents
        .OrderByDescending(document => document.UploadedAt)
        .Select(document => new
        {
            document.Id,
            document.FileName,
            document.FileSize,
            document.UploadedAt
        })
        .ToList();

        return Ok(result);
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded.");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension != ".pdf")
        {
            return BadRequest("Only PDF files are allowed.");
        }

        string fileHash;
        using (var hashStream = file.OpenReadStream())
        {
            var hashBytes = await SHA256.HashDataAsync(hashStream);
            fileHash = Convert.ToHexString(hashBytes);
        }

        var existingDocument = await _documentRepository.GetByHashAsync(fileHash);
        if (existingDocument != null)
        {
            return Ok(new
            {
                existingDocument.Id,
                existingDocument.FileName,
                Message = "This document already exists.",
                IsDuplicate = true
            });
        }

        var storedFileName = $"{Guid.NewGuid()}{extension}";

        using (var uploadStream = file.OpenReadStream())
        {
            await _fileStorageService.UploadAsync(uploadStream, storedFileName, file.ContentType);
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
            StoredFileName = storedFileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            FileHash = fileHash,
            ExtractedText = extractedText,
            UploadedAt = DateTime.UtcNow
        };

        await _documentRepository.AddAsync(document);

        var chunkTexts = _textChunker.ChunkText(extractedText);
        var chunks = chunkTexts
            .Select((content, index) => new DocumentChunk
            {
                DocumentId = document.Id,
                ChunkIndex = index,
                Content = content
            })
            .ToList();

        int embeddingLength = 0;

        foreach (var chunk in chunks)
        {
            var embedding = await _embeddingService.GetEmbeddingAsync(chunk.Content);
            chunk.Embedding = JsonSerializer.Serialize(embedding);
            embeddingLength = embedding.Length;
        }

        await _documentRepository.AddChunksAsync(chunks);

        return Ok(new
        {
            document.Id,
            document.FileName,
            document.StoredFileName,
            TextLength = extractedText.Length,
            ChunkCount = chunks.Count,
            EmbeddingLength = embeddingLength,
            Message = "File uploaded successfully."
        });
    }
}
