using OnlineShoppingApi.Data;
using OnlineShoppingApi.Models;

namespace OnlineShoppingApi.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext db)
        : base(db)
    {
    }
}