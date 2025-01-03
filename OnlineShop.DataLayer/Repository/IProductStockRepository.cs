using OnlineShop.DataLayer.Model;
using System.Linq.Expressions;

namespace OnlineShop.DataLayer.Repository;

public interface IProductStockRepository
{
    public Task Add(Stock stock);
    public Task Edit(Stock stock);
    public Task EditRange(List<Stock> stocks);
    public Task Delete(Stock stock);
    public Task<bool> Any(Expression<Func<Stock, bool>> predicate);
    public IQueryable<Stock> Where(Expression<Func<Stock, bool>> predicate);
    public Task<Stock?> Find(Expression<Func<Stock, bool>> predicate);
}