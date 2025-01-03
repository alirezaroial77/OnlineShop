using OnlineShop.DataLayer.Model;
using System.Linq.Expressions;
using OnlineShop.DataLayer.ViewModels;

namespace OnlineShop.DataLayer.Repository;

public interface IOrderRepository
{
    public IEnumerable<Order> GetAll();
    public Task Add(Order order);
    public Task Edit(Order order);
    public Task Delete(Order order);
    public IQueryable<Order> Where(Expression<Func<Order, bool>> predicate);
    public Task<Order?> Find(Expression<Func<Order, bool>> predicate);
}