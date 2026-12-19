namespace SmartDocs.Domain.Entities;

public class ChatMessage
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
