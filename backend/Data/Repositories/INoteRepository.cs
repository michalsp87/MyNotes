public interface INoteRepository
{
    Task<IReadOnlyList<Note>> GetAllAsync(CancellationToken ct);
    Task<Note?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Note note, CancellationToken ct);
}