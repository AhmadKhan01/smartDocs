using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SmartDocs.Application.Interfaces;
using SmartDocs.Application.Services;

namespace SmartDocs.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IDocumentRepository _documentRepository;
    private readonly IChatService _chatService;

    public SearchController(
        IEmbeddingService embeddingService,
        IDocumentRepository documentRepository,
        IChatService chatService)
    {
        _embeddingService = embeddingService;
        _documentRepository = documentRepository;
        _chatService = chatService;
    }

    [HttpPost]
    public async Task<IActionResult> Search([FromBody] SearchRequest request)
    {

        // Changed: reject request without a document id
        if (request.DocumentId == Guid.Empty)
        {
            return BadRequest("DocumentId is required.");
        }

        var questionEmbedding = await _embeddingService.GetEmbeddingAsync(request.Question, isQuery: true);

        var chunks = await _documentRepository.GetChunksByDocumentIdAsync(request.DocumentId);

        if (chunks.Count == 0)
        {
            return NotFound("Document not found or it has no indexed chunks.");
        }

        var topChunks = chunks
            .Select(chunk =>
            {
                var chunkEmbedding = JsonSerializer.Deserialize<float[]>(chunk.Embedding) ?? Array.Empty<float>();
                var score = CosineSimilarity.Calculate(questionEmbedding, chunkEmbedding);

                return new
                {
                    chunk.ChunkIndex,
                    chunk.Content,
                    Score = Math.Round(score, 4)
                };
            })
            .OrderByDescending(result => result.Score)
            .Take(3)
            .ToList();

        var contextChunks = topChunks
            .Select(chunk => chunk.Content)
            .ToList();

        var answer = await _chatService.GenerateAnswerAsync(request.Question, contextChunks);


        var results = topChunks
            .Select(chunk => new
            {
                chunk.ChunkIndex,
                chunk.Score,
                Preview = chunk.Content.Length > 200
                    ? chunk.Content.Substring(0, 200)
                    : chunk.Content
            })
            .ToList();

        return Ok(new { request.Question, Answer = answer, Results = results });
    }
}

public record SearchRequest(Guid DocumentId, string Question);