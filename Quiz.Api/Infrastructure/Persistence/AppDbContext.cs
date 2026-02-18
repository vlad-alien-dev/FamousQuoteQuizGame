using Microsoft.EntityFrameworkCore;
using Quiz.Api.Domain.Entities;

namespace Quiz.Api.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Quote> Quotes => Set<Quote>();
        public DbSet<Attempt> Attempts => Set<Attempt>();
    }
}
