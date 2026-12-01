using MyNotes.Api.Domain;

namespace MyNotes.Api.Contracts;

public record CreateNoteRequest(string Title, string Content);

public record NoteDto(Guid Id, string Title, string Content, DateTime CreatedAt)
{
    public static NoteDto From(Note n) => new(n.Id, n.Title, n.Content, n.CreatedAt);
}
