using IWantMovies.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace IWantMovies.Api.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<Watchlist> Watchlist => Set<Watchlist>();
    public DbSet<Favorite> Favorites => Set<Favorite>();

    // SQLite does not keep the time zone, so mark every date as UTC when reading it back.
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcConverter>();

    // Movies come from the dataset, not from this database, so MovieId has no foreign key.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Review>(review =>
        {
            review.HasIndex(r => new { r.UserId, r.MovieId }).IsUnique();
            review.HasIndex(r => new { r.MovieId, r.CreatedAt });
            review.Property(r => r.Title).HasMaxLength(Review.MaxTitleLength);
            review.Property(r => r.Content).HasMaxLength(Review.MaxContentLength);
        });

        modelBuilder.Entity<Rating>(rating =>
        {
            rating.HasIndex(r => new { r.UserId, r.MovieId }).IsUnique();
            rating.HasOne<User>().WithMany().HasForeignKey(r => r.UserId);
        });
    }

    private class UtcConverter() : ValueConverter<DateTime, DateTime>(
        date => date,
        date => DateTime.SpecifyKind(date, DateTimeKind.Utc));
}
