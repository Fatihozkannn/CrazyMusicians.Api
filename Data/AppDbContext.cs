using CrazyMusicians.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CrazyMusicians.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Musician> Musicians => Set<Musician>();
}
