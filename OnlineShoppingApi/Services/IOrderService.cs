using OnlineShoppingApi.DTOs;
using OnlineShoppingApi.Models;

namespace OnlineShoppingApi.Services;

public interface IOrderService
{
    Task<Order> CheckoutAsync(CheckoutRequestDto request);

    Task<List<OrderDto>> GetOrderHistoryAsync(int userId);
}