using Microsoft.EntityFrameworkCore;
using OnlineShoppingApi.Data;

namespace OnlineShoppingApi.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<T> _table;

    public Repository(AppDbContext db)
    {
        _db = db;
        _table = _db.Set<T>();
    }

    public IQueryable<T> Query()
    {
        return _table;
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _table.FindAsync(id);
    }

    public async Task AddAsync(T entity)
    {
        await _table.AddAsync(entity);
    }

    public async Task AddRangeAsync(IEnumerable<T> entities)
    {
        await _table.AddRangeAsync(entities);
    }

    public void Update(T entity)
    {
        _table.Update(entity);
    }

    public void Remove(T entity)
    {
        _table.Remove(entity);
    }

    public void RemoveRange(IEnumerable<T> entities)
    {
        _table.RemoveRange(entities);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _db.SaveChangesAsync();
    }
}