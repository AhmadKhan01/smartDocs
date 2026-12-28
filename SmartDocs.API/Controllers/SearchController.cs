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

    public SearchController(
        IEmbeddingService embeddingService,
        IDocumentRepository documentRepository)
    {
        _embeddingService = embeddingService;
        _documentRepository = documentRepository;
    }

    [HttpPost]
    public async Task<IActionResult> Search([FromBody] SearchRequest request)
    {
        var questionEmbedding = await _embeddingService.GetEmbeddingAsync(request.Question, isQuery: true);

        var chunks = await _documentRepository.GetAllChunksAsync();

        var results = chunks
            .Select(chunk =>
            {
                var chunkEmbedding = JsonSerializer.Deserialize<float[]>(chunk.Embedding) ?? Array.Empty<float>();
                var score = CosineSimilarity.Calculate(questionEmbedding, chunkEmbedding);

                return new
                {
                    chunk.ChunkIndex,
                    Score = Math.Round(score, 4),
                    Preview = chunk.Content.Length > 200
                        ? chunk.Content.Substring(0, 200)
                        : chunk.Content
                };
            })
            .OrderByDescending(result => result.Score)
            .Take(3)
            .ToList();

        return Ok(new { request.Question, Results = results });
    }
}

public record SearchRequest(string Question);