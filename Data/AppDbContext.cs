using Microsoft.EntityFrameworkCore;

using WebApplication11.Models;

namespace WebApplication11.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Tournament> Tournaments { get; set; }
    public DbSet<Bracket> Brackets { get; set; }
    public DbSet<MatchGame> Matches { get; set; }
}
