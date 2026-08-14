using OnlineShoppingApi.DTOs;

namespace OnlineShoppingApi.Services;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetCategoriesAsync();
}