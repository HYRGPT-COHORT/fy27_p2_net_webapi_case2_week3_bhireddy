using System.ComponentModel.DataAnnotations;

namespace OnlineShoppingApi.Models;

public class CartItem
{
    public int CartItemId { get; set; }

    public int UserId { get; set; }

    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    public User? User { get; set; }

    public Product? Product { get; set; }
}
