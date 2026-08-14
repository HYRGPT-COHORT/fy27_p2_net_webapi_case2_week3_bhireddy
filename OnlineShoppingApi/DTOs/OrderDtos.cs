using System.ComponentModel.DataAnnotations;
using OnlineShoppingApi.Enums;

namespace OnlineShoppingApi.DTOs;

public class CheckoutRequestDto
{
    [Required]
    public int UserId { get; set; }

    [Required]
    public PaymentMethod PaymentMethod { get; set; }
}

public class OrderDetailDto
{
    public int OrderDetailId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public decimal LineTotal { get; set; }
}

public class OrderDto
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public DateTime OrderDate { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public List<OrderDetailDto> Items { get; set; } = new();
}
