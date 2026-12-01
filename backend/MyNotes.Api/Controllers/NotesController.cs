using Microsoft.AspNetCore.Mvc;
using MyNotes.Api.Contracts;
using MyNotes.Api.Data.Repositories;
using MyNotes.Api.Domain;

namespace MyNotes.Api.Controllers;

[ApiController, Route("api/notes")]
public class NotesController(INoteRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<NoteDto>> GetAll(CancellationToken ct) =>
        (await repo.GetAllAsync(ct)).Select(NoteDto.From);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<NoteDto>> Get(Guid id, CancellationToken ct) =>
        await repo.GetByIdAsync(id, ct) is { } note ? NoteDto.From(note) : NotFound();

    [HttpPost]
    public async Task<ActionResult<NoteDto>> Create(CreateNoteRequest req, CancellationToken ct)
    {
        var note = new Note
        {
            Id = Guid.NewGuid(),
            Title = req.Title,
            Content = req.Content,
            CreatedAt = DateTime.UtcNow
        };
        await repo.AddAsync(note, ct);
        return CreatedAtAction(nameof(Get), new { id = note.Id }, NoteDto.From(note));
    }
}
