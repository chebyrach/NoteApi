using Microsoft.EntityFrameworkCore;
using Models;

namespace Data;

public class NotesContext : DbContext
{
    public DbSet<Note>  Notes { get; set; } = null!;
    public DbSet<User>  Users { get; set; } = null!;
    
    public NotesContext(DbContextOptions<NotesContext> options) : base(options) {}
}