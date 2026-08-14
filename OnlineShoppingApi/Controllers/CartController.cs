using Microsoft.AspNetCore.Mvc;
using OnlineShoppingApi.DTOs;
using OnlineShoppingApi.Services;

namespace OnlineShoppingApi.Controllers;

[ApiController]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    // GET: /api/cart/{userId}
    [HttpGet("{userId:int}")]
    public async Task<IActionResult> GetCart(int userId)
    {
        var summary = await _cartService.GetCartAsync(userId);
        return Ok(summary);
    }

    // POST: /api/cart/add?userId=1
    [HttpPost("add")]
    public async Task<IActionResult> AddToCart(
        [FromQuery] int userId,
        [FromBody] AddCartItemDto request)
    {
        var cartItem = await _cartService.AddToCartAsync(userId, request);

        return Ok(new
        {
            Message = "Product added to cart.",
            CartItemId = cartItem.CartItemId,
            UserId = cartItem.UserId,
            ProductId = cartItem.ProductId,
            Quantity = cartItem.Quantity
        });
    }

    // PUT: /api/cart/{userId}/{cartItemId}
    [HttpPut("{userId:int}/{cartItemId:int}")]
    public async Task<IActionResult> UpdateCartItem(
        int userId,
        int cartItemId,
        [FromBody] UpdateCartItemDto request)
    {
        await _cartService.UpdateCartItemAsync(userId, cartItemId, request);
        return Ok("Cart item updated.");
    }

    // DELETE: /api/cart/{userId}/{cartItemId}
    [HttpDelete("{userId:int}/{cartItemId:int}")]
    public async Task<IActionResult> RemoveCartItem(
        int userId,
        int cartItemId)
    {
        await _cartService.RemoveCartItemAsync(userId, cartItemId);
        return Ok("Cart item removed.");
    }
}