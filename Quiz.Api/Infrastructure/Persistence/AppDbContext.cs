using Microsoft.EntityFrameworkCore;
using Quiz.Api.Domain.Entities;

namespace Quiz.Api.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<Attempt> Attempts => Set<Attempt>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // User
        modelBuilder.Entity<User>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.Email).HasMaxLength(320).IsRequired();
            b.HasIndex(x => x.Email).IsUnique();
        });

        // Quote
        modelBuilder.Entity<Quote>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Text).HasMaxLength(2000).IsRequired();
            b.Property(x => x.AuthorName).HasMaxLength(200).IsRequired();
            b.HasIndex(x => x.AuthorName);
        });

        // Attempt
        modelBuilder.Entity<Attempt>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Answer).HasMaxLength(200).IsRequired();
            b.Property(x => x.ProposedAuthorName).HasMaxLength(200);
            b.Property(x => x.OptionsCsv).HasMaxLength(1000);

            b.HasOne(x => x.User)
                .WithMany(u => u.Attempts)
                .HasForeignKey(x => x.UserId);

            b.HasOne(x => x.Quote)
                .WithMany(q => q.Attempts)
                .HasForeignKey(x => x.QuoteId);

            b.HasIndex(x => x.UserId);
            b.HasIndex(x => x.QuoteId);
            b.HasIndex(x => x.AnsweredAtUtc);
        });
    }
}
