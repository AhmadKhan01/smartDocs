namespace SmartDocs.Application.Interfaces;

public interface IChatService
{
    Task<string> GenerateAnswerAsync(string question, List<string> contextChunks);
}