using Microsoft.EntityFrameworkCore;
using Quiz.Api.Domain.Entities;

namespace Quiz.Api.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.Users.AnyAsync())
        {
            db.Users.AddRange(
                new User { Id = Guid.NewGuid(), Name = "Alice", Email = "alice@test.com", IsDisabled = false, CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow },
                new User { Id = Guid.NewGuid(), Name = "Bob", Email = "bob@test.com", IsDisabled = false, CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow }
            );
        }

        if (!await db.Quotes.AnyAsync())
        {
            db.Quotes.AddRange(
                new Quote { Text = "Be yourself; everyone else is already taken.", AuthorName = "Oscar Wilde", CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow },
                new Quote { Text = "The secret of getting ahead is getting started.", AuthorName = "Mark Twain", CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow },
                new Quote { Text = "It always seems impossible until it’s done.", AuthorName = "Nelson Mandela", CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow },
                new Quote { Text = "Simplicity is the ultimate sophistication.", AuthorName = "Leonardo da Vinci", CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow },
                new Quote { Text = "In the middle of difficulty lies opportunity.", AuthorName = "Albert Einstein", CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow }
            );
        }

        await db.SaveChangesAsync();
    }
}
