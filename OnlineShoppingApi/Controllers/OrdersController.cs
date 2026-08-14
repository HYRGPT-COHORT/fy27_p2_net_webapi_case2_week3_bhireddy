using Microsoft.AspNetCore.Mvc;
using OnlineShoppingApi.DTOs;
using OnlineShoppingApi.Enums;
using OnlineShoppingApi.Services;


namespace OnlineShoppingApi.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
    {
        await _orderService.CheckoutAsync(request);
        return Ok("Order placed successfully.");
    }

    [HttpGet("{userId:int}")]
    public async Task<IActionResult> GetOrderHistory(int userId)
    {
        var orders = await _orderService.GetOrderHistoryAsync(userId);
        return Ok(orders);
    }
}