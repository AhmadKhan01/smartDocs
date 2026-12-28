using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using SmartDocs.Application.Interfaces;

namespace SmartDocs.Infrastructure.Services;

public class GeminiChatService : IChatService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GeminiChatService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException("Gemini:ApiKey Not Found.");
    }

    public async Task<string> GenerateAnswerAsync(string question, List<string> contextChunks)
    {
        var context = string.Join("\n\n---\n\n", contextChunks);

        var prompt = $"""
            You are a document assistant.
            Answer the question using only the document sections given below.
            Rules:
            - Answer only from the document sections.
            - If the answer is not in the sections, say clearly: This information is not available in the document.
            - Do not make up anything on your own.
            - Answer in the same language as the question.
            - Keep the answer short and clear.

            Document sections:
            {context}

            Question: {question}
            """;

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-lite-latest:generateContent?key={_apiKey}";

        //var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-latest:generateContent?key={_apiKey}";

        var response = await _httpClient.PostAsync(url, content);
        var responseText = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Gemini chat error: {responseText}");
        }

        using var document = JsonDocument.Parse(responseText);

        var parts = document.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts");

        var answer = new StringBuilder();

        foreach (var part in parts.EnumerateArray())
        {
            if (part.TryGetProperty("text", out var textElement))
            {
                answer.Append(textElement.GetString());
            }
        }

        return answer.ToString().Trim();
    }
}