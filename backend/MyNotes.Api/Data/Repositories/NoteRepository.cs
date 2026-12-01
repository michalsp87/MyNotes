using Microsoft.EntityFrameworkCore;
using MyNotes.Api.Domain;

namespace MyNotes.Api.Data.Repositories;

public class NoteRepository(NotesDbContext db) : INoteRepository
{
    public async Task<IReadOnlyList<Note>> GetAllAsync(CancellationToken ct) =>
        await db.Notes.AsNoTracking()
                      .OrderByDescending(n => n.CreatedAt)
                      .ToListAsync(ct);

    public Task<Note?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Notes.AsNoTracking().FirstOrDefaultAsync(n => n.Id == id, ct);

    public async Task AddAsync(Note note, CancellationToken ct)
    {
        db.Notes.Add(note);
        await db.SaveChangesAsync(ct);
    }
}
