using Microsoft.EntityFrameworkCore;
using SafeVault.Api.Models;

namespace SafeVault.Api.Data
{
    public class SafeVaultDbContext : DbContext
    {
        public SafeVaultDbContext(DbContextOptions<SafeVaultDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<SecretNote> SecretNotes => Set<SecretNote>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // WARNING: These are development-only seed credentials.
            // In production, seed accounts should be created via a secure admin setup flow.
            string adminPasswordHash = BCrypt.Net.BCrypt.HashPassword(
                System.Environment.GetEnvironmentVariable("SEED_ADMIN_PASSWORD") ?? "Admin123!");
            string userPasswordHash = BCrypt.Net.BCrypt.HashPassword(
                System.Environment.GetEnvironmentVariable("SEED_USER_PASSWORD") ?? "User123!");

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = adminPasswordHash,
                    Email = "admin@safevault.com",
                    Role = "Admin"
                },
                new User
                {
                    Id = 2,
                    Username = "user",
                    PasswordHash = userPasswordHash,
                    Email = "user@safevault.com",
                    Role = "User"
                }
            );
        }
    }
}
