using System.ComponentModel.DataAnnotations;

namespace OnlineShoppingApi.Models;

public class Product
{
    public int ProductId { get; set; }

    [Required]
    [MaxLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int AvailableQuantity { get; set; }

    [Url]
    [MaxLength(500)]
    public string? ProductUrl { get; set; }

    public Category? Category { get; set; }

    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
