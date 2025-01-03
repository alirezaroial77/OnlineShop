using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Context;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;

namespace OnlineShop.DataLayer.Service;

public class ProductStockServices : IProductStockRepository
{
    private readonly AppDbContext _db;

    public ProductStockServices(AppDbContext db)
    {
        _db = db;
    }

    public async Task Add(Stock stock)
    {
        await _db.Stocks.AddAsync(stock);
        await _db.SaveChangesAsync();
    }

    public async Task Edit(Stock stock)
    {
        _db.Stocks.Update(stock);
        await _db.SaveChangesAsync();
    }

    public async Task EditRange(List<Stock> stocks)
    {
        _db.Stocks.UpdateRange(stocks);
        await _db.SaveChangesAsync();
    }

    public async Task Delete(Stock stock)
    {
        _db.Stocks.Remove(stock);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> Any(Expression<Func<Stock, bool>> predicate)
    {
        return await _db.Stocks.AnyAsync(predicate);
    }

    public IQueryable<Stock> Where(Expression<Func<Stock, bool>> predicate)
    {
        return _db.Stocks.Where(predicate);
    }

    public async Task<Stock?> Find(Expression<Func<Stock, bool>> predicate)
    {
        return await _db.Stocks.FirstOrDefaultAsync(predicate);
    }
}