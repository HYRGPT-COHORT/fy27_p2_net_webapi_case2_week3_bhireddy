using OnlineShoppingApi.Data;
using OnlineShoppingApi.Models;

namespace OnlineShoppingApi.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext db)
        : base(db)
    {
    }
}