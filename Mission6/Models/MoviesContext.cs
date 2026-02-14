using Microsoft.EntityFrameworkCore;

namespace Mission6.Models;

public class MoviesContext : DbContext
{
    public MoviesContext(DbContextOptions<MoviesContext> options): base(options) // Constructor
    {
    }
    public DbSet<Movies>  Movies { get; set; } // The tables name is "Movies"
}