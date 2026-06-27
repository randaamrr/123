
using ERP.Domain.Entities;
using ERP.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (!await context.Users.AnyAsync())
        {
            context.Users.AddRange(
                new User
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234"),
                    FullName = "مدير النظام",
                    Role = UserRole.Admin,
                    IsActive = true
                },
                new User
                {
                    Username = "rep1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234"),
                    FullName = "أحمد المندوب",
                    Role = UserRole.SalesRep,
                    IsActive = true
                },
                new User
                {
                    Username = "rep2",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234"),
                    FullName = "محمد المندوب",
                    Role = UserRole.SalesRep,
                    IsActive = true
                }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Categories.AnyAsync())
        {
            context.Categories.AddRange(
                new Category { Name = "زيوت" },
                new Category { Name = "حبوب" },
                new Category { Name = "سكريات" },
                new Category { Name = "مشروبات" }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Customers.AnyAsync())
        {
            context.Customers.AddRange(
                new Customer
                {
                    Code = "C001",
                    Name = "سوبر ماركت النور",
                    Phone = "01012345678",
                    Address = "شارع التحرير، القاهرة",
                    CreditLimit = 50000,
                    Balance = 0
                },
                new Customer
                {
                    Code = "C002",
                    Name = "ميني ماركت الأمل",
                    Phone = "01098765432",
                    Address = "شارع الجمهورية، الجيزة",
                    CreditLimit = 30000,
                    Balance = 0
                },
                new Customer
                {
                    Code = "C003",
                    Name = "هايبر ماركت السلام",
                    Phone = "01155556666",
                    Address = "المعادي، القاهرة",
                    CreditLimit = 100000,
                    Balance = 0
                }
            );
            await context.SaveChangesAsync();
        }
    }
}
