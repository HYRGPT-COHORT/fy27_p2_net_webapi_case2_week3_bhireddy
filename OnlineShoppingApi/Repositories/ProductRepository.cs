using OnlineShoppingApi.Data;
using OnlineShoppingApi.Models;

namespace OnlineShoppingApi.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext db)
        : base(db)
    {
    }
}