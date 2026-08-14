using Microsoft.EntityFrameworkCore;
using OnlineShoppingApi.DTOs;
using OnlineShoppingApi.Enums;
using OnlineShoppingApi.Exceptions;
using OnlineShoppingApi.Models;
using OnlineShoppingApi.Repositories;

namespace OnlineShoppingApi.Services;

public class OrderService : IOrderService
{
    private readonly IUserRepository _userRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IOrderRepository _orderRepository;

    public OrderService(
        IUserRepository userRepository,
        IProductRepository productRepository,
        ICartRepository cartRepository,
        IOrderRepository orderRepository)
    {
        _userRepository = userRepository;
        _productRepository = productRepository;
        _cartRepository = cartRepository;
        _orderRepository = orderRepository;
    }

    public async Task<Order> CheckoutAsync(CheckoutRequestDto request)
    {
        if (!Enum.IsDefined(typeof(PaymentMethod), request.PaymentMethod))
            throw new BadRequestException("Give valid payment options.");

        var userExists = await _userRepository.Query()
           .AnyAsync(x => x.UserId == request.UserId);

        if (!userExists)
            throw new UserNotFoundException("User not found.");

        var cartItems = await _cartRepository.Query()
            .Include(x => x.Product)
            .Where(x => x.UserId == request.UserId)
            .ToListAsync();

        if (cartItems.Count == 0)
            throw new BadRequestException("Cart is empty.");

        foreach (var item in cartItems)
        {
            if (item.Product == null)
                throw new ProductNotFoundException("Product not found.");

            if (item.Product.AvailableQuantity < item.Quantity)
                throw new BadRequestException($"Insufficient stock for {item.Product.ProductName}.");
        }

        var order = new Order
        {
            UserId = request.UserId,
            PaymentMethod = request.PaymentMethod,
            OrderDate = DateTime.UtcNow,
            TotalAmount = cartItems.Sum(x => x.Product!.Price * x.Quantity)
        };

        foreach (var item in cartItems)
        {
            item.Product!.AvailableQuantity -= item.Quantity;

            order.OrderDetails.Add(new OrderDetail
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = item.Product.Price
            });
        }

        await _orderRepository.AddAsync(order);
        _cartRepository.RemoveRange(cartItems);

        await _orderRepository.SaveChangesAsync();

        return order;
    }

    public async Task<List<OrderDto>> GetOrderHistoryAsync(int userId)
    {
        var userExists = await _userRepository.Query()
            .AnyAsync(x => x.UserId == userId);

        if (!userExists)
            throw new UserNotFoundException("User not found.");

        var orders = await _orderRepository.Query()
            .AsNoTracking()
            .Include(x => x.OrderDetails)
            .ThenInclude(x => x.Product)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.OrderDate)
            .ToListAsync();

        if (orders.Count == 0)
            throw new OrderNotFoundException("No order history found for this user.");

        var orderHistory = orders.Select(order => new OrderDto
        {
            OrderId = order.OrderId,
            UserId = order.UserId,
            OrderDate = order.OrderDate,
            PaymentMethod = order.PaymentMethod.ToString(),
            TotalAmount = order.TotalAmount,
            Items = order.OrderDetails.Select(detail => new OrderDetailDto
            {
                OrderDetailId = detail.OrderDetailId,
                ProductId = detail.ProductId,
                ProductName = detail.Product!.ProductName,
                Quantity = detail.Quantity,
                Price = detail.Price,
                LineTotal = detail.Price * detail.Quantity
            }).ToList()
        }).ToList();

        return orderHistory;
    }
}