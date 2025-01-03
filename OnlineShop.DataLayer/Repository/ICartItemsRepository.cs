using OnlineShop.DataLayer.Model;
using System.Linq.Expressions;

namespace OnlineShop.DataLayer.Repository;

public interface ICartItemsRepository
{
    public Task Add(Cart_items cartItems);
    public Task Edit(Cart_items cartItems);
    public Task Delete(Cart_items cartItems);
    public IQueryable<Cart_items> Where(Expression<Func<Cart_items, bool>> predicate);
    public Task<Cart_items?> Find(Expression<Func<Cart_items, bool>> predicate);
    public Task<bool> Any(Expression<Func<Cart_items, bool>> predicate);
    public Task<decimal> Sum(Expression<Func<Cart_items, decimal>> predicate);
}