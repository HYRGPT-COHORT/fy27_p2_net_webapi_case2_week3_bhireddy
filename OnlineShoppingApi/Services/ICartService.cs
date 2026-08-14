using OnlineShoppingApi.DTOs;
using OnlineShoppingApi.Models;

namespace OnlineShoppingApi.Services;

public interface ICartService
{
    Task<CartSummaryDto> GetCartAsync(int userId);

    Task<CartItem> AddToCartAsync(int userId, AddCartItemDto request);

    Task<CartItem> UpdateCartItemAsync(int userId, int cartItemId, UpdateCartItemDto request);

    Task RemoveCartItemAsync(int userId, int cartItemId);
}