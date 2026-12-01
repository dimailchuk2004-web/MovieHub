using Microsoft.EntityFrameworkCore;
using MovieHub.Models;

namespace MovieHub.Data;

public class MovieHubContext : DbContext
{
    public MovieHubContext(DbContextOptions<MovieHubContext> options)
        : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();
public DbSet<Director> Directors => Set<Director>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Movie>().Property(x => x.Rating).HasConversion<double>();
        b.Entity<Movie>()
            .HasIndex(x => new { x.Title, x.ReleaseDate })
            .IsUnique();
            b.Entity<Movie>()
            .HasOne(x => x.Genre)
            .WithMany()
            .HasForeignKey(x => x.GenreId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<Movie>()
            .HasOne(x => x.Director)
            .WithMany()
            .HasForeignKey(x => x.DirectorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}