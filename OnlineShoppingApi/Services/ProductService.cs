using Microsoft.EntityFrameworkCore;
using OnlineShoppingApi.DTOs;
using OnlineShoppingApi.Exceptions;
using OnlineShoppingApi.Repositories;

namespace OnlineShoppingApi.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<ProductDto>> GetAllProductsAsync()
    {
        return await _productRepository.Query()
            .AsNoTracking()
            .Include(x => x.Category)
            .Where(x => x.AvailableQuantity > 0)
            .Select(x => new ProductDto
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Description = x.Description,
                CategoryId = x.CategoryId,
                CategoryName = x.Category!.CategoryName,
                Price = x.Price,
                AvailableQuantity = x.AvailableQuantity,
                ProductUrl = x.ProductUrl
            })
            .ToListAsync();
    }

    public async Task<List<ProductDto>> SearchProductsAsync(string search)
    {
        var keyword = search.Trim();

        return await _productRepository.Query()
            .AsNoTracking()
            .Include(x => x.Category)
            .Where(x =>
                x.AvailableQuantity > 0 &&
                (
                    x.ProductName.Contains(keyword) ||
                    x.Category!.CategoryName.Contains(keyword)
                ))
            .Select(x => new ProductDto
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Description = x.Description,
                CategoryId = x.CategoryId,
                CategoryName = x.Category!.CategoryName,
                Price = x.Price,
                AvailableQuantity = x.AvailableQuantity,
                ProductUrl = x.ProductUrl
            })
            .ToListAsync();
    }

    public async Task<ProductDto> GetProductAsync(int id)
    {
        var product = await _productRepository.Query()
            .AsNoTracking()
            .Include(x => x.Category)
            .Where(x => x.ProductId == id)
            .Select(x => new ProductDto
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Description = x.Description,
                CategoryId = x.CategoryId,
                CategoryName = x.Category!.CategoryName,
                Price = x.Price,
                AvailableQuantity = x.AvailableQuantity,
                ProductUrl = x.ProductUrl
            })
            .FirstOrDefaultAsync();

      
        return product;
    }
}