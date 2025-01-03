using OnlineShop.DataLayer.Model;
using System.Linq.Expressions;

namespace OnlineShop.DataLayer.Repository;

public interface IOrderItemsRepository
{
    public IEnumerable<Order_Items> GetAll();
    public Task Add(Order_Items orderitems);
    public Task AddRange(IEnumerable<Order_Items> orderitems);
    public Task Edit(Order_Items orderitems);
    public Task EditRange(List<Order_Items> orderItems);
    public Task Delete(Order_Items orderitems);
    public Task DeleteRange(IEnumerable<Order_Items> orderitems);
    public IQueryable<Order_Items> Where(Expression<Func<Order_Items, bool>> predicate);
    public Task<Order_Items?> Find(Expression<Func<Order_Items, bool>> predicate);
}