using System.ComponentModel.DataAnnotations;

namespace ProductPortal.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = "";

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(0, 1_000_000)]
    public decimal Price { get; set; }
}
