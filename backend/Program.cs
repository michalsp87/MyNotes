using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<NotesDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Notes")));
builder.Services.AddScoped<INoteRepository, NoteRepository>();

var app = builder.Build();
app.MapControllers();
app.Run();