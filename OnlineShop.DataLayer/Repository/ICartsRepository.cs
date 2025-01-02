using System.Linq.Expressions;
using OnlineShop.DataLayer.Model;

namespace OnlineShop.DataLayer.Repository;

public interface ICartsRepository
{
    public Task Add(Carts carts);
    public Task Edit(Carts carts);
    public Task Delete(Carts carts);
    public IQueryable<Carts> Where(Expression<Func<Carts, bool>> predicate);
    public Task<Carts?> Find(Expression<Func<Carts, bool>> predicate);
    public Task<bool> Any(Expression<Func<Carts, bool>> predicate);
}