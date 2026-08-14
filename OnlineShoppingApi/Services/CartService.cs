using Microsoft.EntityFrameworkCore;
using OnlineShoppingApi.DTOs;
using OnlineShoppingApi.Exceptions;
using OnlineShoppingApi.Models;
using OnlineShoppingApi.Repositories;


namespace OnlineShoppingApi.Services;

public class CartService : ICartService
{
    private readonly IUserRepository _userRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICartRepository _cartRepository;

    public CartService(
        IUserRepository userRepository,
        IProductRepository productRepository,
        ICartRepository cartRepository)
    {
        _userRepository = userRepository;
        _productRepository = productRepository;
        _cartRepository = cartRepository;
    }

    public async Task<CartSummaryDto> GetCartAsync(int userId)
    {
        var userExists = await _userRepository.Query()
            .AnyAsync(x => x.UserId == userId);

        if (!userExists)
            throw new UserNotFoundException("User not found.");

        var items = await _cartRepository.Query()
            .AsNoTracking()
            .Include(x => x.Product)
            .Where(x => x.UserId == userId)
            .Select(x => new CartItemDto
            {
                CartItemId = x.CartItemId,
                ProductId = x.ProductId,
                ProductName = x.Product!.ProductName,
                Price = x.Product.Price,
                Quantity = x.Quantity,
                LineTotal = x.Product.Price * x.Quantity
            })
            .ToListAsync();

        return new CartSummaryDto
        {
            UserId = userId,
            TotalItems = items.Sum(x => x.Quantity),
            TotalAmount = items.Sum(x => x.LineTotal),
            Items = items
        };
    }

    public async Task<CartItem> AddToCartAsync(int userId, AddCartItemDto request)
    {
        if (request.Quantity <= 0)
            throw new BadRequestException("Quantity must be greater than zero.");

        var userExists = await _userRepository.Query()
            .AnyAsync(x => x.UserId == userId);

        if (!userExists)
            throw new UserNotFoundException("User not found.");

        var product = await _productRepository.Query()
            .FirstOrDefaultAsync(x => x.ProductId == request.ProductId);

        if (product == null)
            throw new ProductNotFoundException("Product not found.");

        var existingItem = await _cartRepository.Query()
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.ProductId == request.ProductId);

        var newQuantity = (existingItem?.Quantity ?? 0) + request.Quantity;

        if (newQuantity > product.AvailableQuantity)
            throw new BadRequestException("Requested quantity is not available.");

        CartItem cartItem;

        if (existingItem == null)
        {
            cartItem = new CartItem
            {
                UserId = userId,
                ProductId = request.ProductId,
                Quantity = request.Quantity
            };

            await _cartRepository.AddAsync(cartItem);
        }
        else
        {
            existingItem.Quantity = newQuantity;
            cartItem = existingItem;
            _cartRepository.Update(existingItem);
        }

        await _cartRepository.SaveChangesAsync();

        return cartItem;
    }

    public async Task<CartItem> UpdateCartItemAsync(int userId, int cartItemId, UpdateCartItemDto request)
    {
        if (request.Quantity <= 0)
            throw new BadRequestException("Quantity must be greater than zero. Use DELETE to remove the item.");

        var cartItem = await _cartRepository.Query()
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x =>
                x.CartItemId == cartItemId &&
                x.UserId == userId);

        if (cartItem == null)
            throw new CartNotFoundException("Cart item not found.");

        if (cartItem.Product == null)
            throw new ProductNotFoundException("Product not found.");

        if (request.Quantity > cartItem.Product.AvailableQuantity)
            throw new BadRequestException("Requested quantity is not available.");

        cartItem.Quantity = request.Quantity;

        _cartRepository.Update(cartItem);
        await _cartRepository.SaveChangesAsync();

        return cartItem;
    }

    public async Task RemoveCartItemAsync(int userId, int cartItemId)
    {
        var cartItem = await _cartRepository.Query()
            .FirstOrDefaultAsync(x =>
                x.CartItemId == cartItemId &&
                x.UserId == userId);

        if (cartItem == null)
            throw new CartNotFoundException("Cart item not found.");

        _cartRepository.Remove(cartItem);
        await _cartRepository.SaveChangesAsync();
    }
}