using Microsoft.EntityFrameworkCore;
using System.Text.Json;
namespace TP2.Models;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "genres.json");
        var genres = JsonSerializer.Deserialize<List<Genre>>(
                         File.ReadAllText(path),
                         new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                     ?? new List<Genre>();

        modelBuilder.Entity<Genre>().HasData(genres);


        var genreIds = genres.ToDictionary(g => g.Name, g => g.Id);

        modelBuilder.Entity<Movie>().HasData(
            new Movie { Id = 1, Name = "Inception",    GenreId = genreIds["Science-fiction"], IsAvailable = true },
            new Movie { Id = 2, Name = "Gladiator",    GenreId = genreIds["Action"],          IsAvailable = true },
            new Movie { Id = 3, Name = "Interstellar", GenreId = genreIds["Science-fiction"], IsAvailable = true });
       
    }
}