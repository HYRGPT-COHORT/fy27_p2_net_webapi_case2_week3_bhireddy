using System.ComponentModel.DataAnnotations;

namespace OnlineShoppingApi.DTOs;

public class AddCartItemDto
{
    [Required]
    public int ProductId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }
}

public class UpdateCartItemDto
{
    [Range(1, 100)]
    public int Quantity { get; set; }
}

public class CartItemDto
{
    public int CartItemId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public decimal LineTotal { get; set; }
}

public class CartSummaryDto
{
    public int UserId { get; set; }

    public int TotalItems { get; set; }

    public decimal TotalAmount { get; set; }

    public List<CartItemDto> Items { get; set; } = new();
}
