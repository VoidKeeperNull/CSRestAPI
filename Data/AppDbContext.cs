namespace CSRestAPI.Data;

using Microsoft.EntityFrameworkCore;
using CSRestAPI.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Game> Games { get; set; }
}