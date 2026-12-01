namespace MyNotes.Api.Domain;

public class Note
{
    public Guid Id { get; init; }
    public string Title { get; init; }
    public string Content { get; init; }
    public DateTime CreatedAt { get; init; }
}
