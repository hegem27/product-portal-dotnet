using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductPortal.Data;
using ProductPortal.Models;
using ProductPortal.Services;
using System.Text.Json;

namespace ProductPortal.Controllers;

[Authorize]
public class ProductsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ProductPricingService _pricing;
    private readonly UserManager<IdentityUser> _um;

    public ProductsController(ApplicationDbContext db, ProductPricingService pricing, UserManager<IdentityUser> um)
    {
        _db = db; _pricing = pricing; _um = um;
    }

    // GET: Products
    public async Task<IActionResult> Index()
    {
        var items = await _db.Products.AsNoTracking().ToListAsync();
        var vm = items.Select(p => new ProductListVm
        {
            Id = p.Id,
            Title = p.Title,
            Quantity = p.Quantity,
            Price = p.Price,
            TotalWithVat = _pricing.TotalWithVat(p.Quantity, p.Price)
        }).ToList();
        return View(vm);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View(new Product());

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Product model)
    {
        if (!ModelState.IsValid) return View(model);
        _db.Products.Add(model);
        await _db.SaveChangesAsync();
        await AuditAsync(model.Id, "Created", model);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p == null) return NotFound();
        return View(p);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, Product model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        _db.Products.Update(model);
        await _db.SaveChangesAsync();
        await AuditAsync(model.Id, "Updated", model);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p == null) return NotFound();
        return View(p);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p != null)
        {
            _db.Products.Remove(p);
            await _db.SaveChangesAsync();
            await AuditAsync(id, "Deleted", p);
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task AuditAsync(int productId, string action, Product snapshot)
    {
        var user = await _um.GetUserAsync(User);
        _db.ProductAudits.Add(new ProductAudit
        {
            ProductId = productId,
            Action = action,
            PerformedBy = user?.Email ?? "system",
            PerformedAtUtc = DateTime.UtcNow,
            SnapshotJson = JsonSerializer.Serialize(snapshot)
        });
        await _db.SaveChangesAsync();
    }
}

public class ProductListVm
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal TotalWithVat { get; set; }
}
