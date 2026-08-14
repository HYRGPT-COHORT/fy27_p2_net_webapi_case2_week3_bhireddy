using OnlineShoppingApi.Data;
using OnlineShoppingApi.Models;

namespace OnlineShoppingApi.Repositories;

public class CartRepository : Repository<CartItem>, ICartRepository
{
    public CartRepository(AppDbContext db)
        : base(db)
    {
    }
}