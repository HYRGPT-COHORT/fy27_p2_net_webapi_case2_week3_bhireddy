using OnlineShoppingApi.DTOs;

namespace OnlineShoppingApi.Services;

public interface IProductService
{
    Task<List<ProductDto>> GetAllProductsAsync();

    Task<List<ProductDto>> SearchProductsAsync(string search);

    Task<ProductDto> GetProductAsync(int id);
}