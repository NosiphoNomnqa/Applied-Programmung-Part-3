using Microsoft.EntityFrameworkCore;
using AAPRPOEPART2.Models;

namespace AAPRPOEPART2.Tests
{
    public class TestFoundationDbContext : FoundationDbContext
    {
        public TestFoundationDbContext(DbContextOptions<FoundationDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // For in-memory database, we need to manually create unique indexes
            // to simulate the unique constraint behavior
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Volunteer>(entity =>
            {
                entity.HasIndex(v => v.UserId).IsUnique();
            });
        }
    }
}