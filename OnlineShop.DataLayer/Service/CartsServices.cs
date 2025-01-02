using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Context;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;

namespace OnlineShop.DataLayer.Service;

public class CartsServices:ICartsRepository
{
    private readonly AppDbContext _db;

    public CartsServices(AppDbContext db)
    {
        _db = db;
    }

    public async Task Add(Carts carts)
    {
        await _db.Carts.AddAsync(carts);
        await _db.SaveChangesAsync();
    }

    public async Task Edit(Carts carts)
    {
        _db.Carts.Update(carts);
        await _db.SaveChangesAsync();
    }

    public async Task Delete(Carts carts)
    {
        _db.Carts.Remove(carts);
        await _db.SaveChangesAsync();
    }

    public IQueryable<Carts> Where(Expression<Func<Carts, bool>> predicate)
    {
        return _db.Carts.Where(predicate);
    }

    public async Task<Carts?> Find(Expression<Func<Carts, bool>> predicate)
    {
        return await _db.Carts.FirstOrDefaultAsync(predicate);
    }

    public async Task<bool> Any(Expression<Func<Carts, bool>> predicate)
    {
        return await _db.Carts.AnyAsync(predicate);
    }
}