using System.ComponentModel.DataAnnotations;

namespace OnlineShoppingApi.Models;

public class OrderDetail
{
    public int OrderDetailId { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

    public Order? Order { get; set; }

    public Product? Product { get; set; }
}
