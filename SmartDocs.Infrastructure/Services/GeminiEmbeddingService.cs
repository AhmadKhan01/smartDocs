using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using SmartDocs.Application.Interfaces;

namespace SmartDocs.Infrastructure.Services;

public class GeminiEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GeminiEmbeddingService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException("Gemini API key is missing.");
    }

    public async Task<float[]> GetEmbeddingAsync(string text, bool isQuery = false)
    {
        var requestBody = new
        {
            content = new
            {
                parts = new[]
                {
                    new { text = text }
                }
            },
            outputDimensionality = 768,
            taskType = isQuery ? "RETRIEVAL_QUERY" : "RETRIEVAL_DOCUMENT"
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://generativelanguage.googleapis.com/v1beta/models/gemini-embedding-001:embedContent");

        request.Headers.Add("x-goog-api-key", _apiKey);
        request.Content = JsonContent.Create(requestBody);

        using var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync();
        using var document = await JsonDocument.ParseAsync(stream);

        var values = document.RootElement
            .GetProperty("embedding")
            .GetProperty("values");

        var embedding = new float[values.GetArrayLength()];
        int index = 0;

        foreach (var value in values.EnumerateArray())
        {
            embedding[index] = value.GetSingle();
            index++;
        }

        return embedding;
    }
}