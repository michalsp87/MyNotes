namespace MyNotes.Api.Domain;

public class Note
{
    public Guid Id { get; init; }
    public required string Title { get; init; }
    public required string Content { get; init; }
    public DateTime CreatedAt { get; init; }
}
