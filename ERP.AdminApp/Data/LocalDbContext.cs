using Microsoft.EntityFrameworkCore;

namespace ERP.AdminApp.Data;

public class LocalUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = "Admin";
    public bool IsActive { get; set; } = true;
}

public class LocalDbContext : DbContext
{
    public DbSet<LocalUser> Users => Set<LocalUser>();

    public LocalDbContext(DbContextOptions<LocalDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LocalUser>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.Username).HasMaxLength(100);
        });
    }

    public async Task SeedAsync()
    {
        await Database.EnsureCreatedAsync();

        if (!await Users.AnyAsync())
        {
            Users.AddRange(
                new LocalUser
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234"),
                    FullName = "مدير النظام",
                    Role = "Admin",
                    IsActive = true
                },
                new LocalUser
                {
                    Username = "rep1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234"),
                    FullName = "أحمد المندوب",
                    Role = "SalesRep",
                    IsActive = true
                },
                new LocalUser
                {
                    Username = "rep2",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234"),
                    FullName = "محمد المندوب",
                    Role = "SalesRep",
                    IsActive = true
                }
            );
            await SaveChangesAsync();
        }
    }
}
