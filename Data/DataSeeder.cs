using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProductPortal.Models;

namespace ProductPortal.Data;

public class DataSeeder
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _um;
    private readonly RoleManager<IdentityRole> _rm;

    public DataSeeder(ApplicationDbContext db, UserManager<IdentityUser> um, RoleManager<IdentityRole> rm)
    {
        _db = db; _um = um; _rm = rm;
    }

    public async Task SeedAsync()
    {
        // roles
        foreach (var role in new[] { "Admin", "User" })
            if (!await _rm.RoleExistsAsync(role)) 
                await _rm.CreateAsync(new IdentityRole(role));

        // users
        async Task EnsureUser(string email, string pwd, string role)
        {
            var u = await _um.FindByEmailAsync(email);
            if (u == null)
            {
                u = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                await _um.CreateAsync(u, pwd);
                await _um.AddToRoleAsync(u, role);
            }
        }
        await EnsureUser("admin@example.com", "Admin123!", "Admin");
        await EnsureUser("user@example.com", "User123!", "User");

        // 🔄 Always reseed products
        _db.Products.RemoveRange(_db.Products);   // delete old
        await _db.SaveChangesAsync();

        _db.Products.AddRange(
            new Product { Title = "HDD 1TB", Quantity = 55, Price = 74.09m },
            new Product { Title = "HDD SSD 512GB", Quantity = 102, Price = 190.99m },
            new Product { Title = "RAM DDR4 16GB", Quantity = 47, Price = 80.32m }
        );
        await _db.SaveChangesAsync();
    }
}
