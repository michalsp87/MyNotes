using Microsoft.EntityFrameworkCore;
using MyNotes.Api.Domain;

namespace MyNotes.Api.Data;

public class NotesDbContext(DbContextOptions<NotesDbContext> options) : DbContext(options)
{
    public DbSet<Note> Notes => Set<Note>();
}
