using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Context;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;

namespace OnlineShop.DataLayer.Service;

public class OrdersServices:IOrderRepository
{
    private readonly AppDbContext _db;

    public OrdersServices(AppDbContext db)
    {
        _db = db;
    }

    public IEnumerable<Order> GetAll()
    {
        return _db.Orders.Include(c => c.OrderItems);
    }

    public async Task Add(Order order)
    {
        await _db.Orders.AddAsync(order);
        await _db.SaveChangesAsync();
    }

    public async Task Edit(Order order)
    {
         _db.Orders.Update(order);
         await _db.SaveChangesAsync();
    }

    public async Task Delete(Order order)
    {
        _db.Orders.Remove(order);
        await _db.SaveChangesAsync();
    }

    public IQueryable<Order> Where(Expression<Func<Order, bool>> predicate)
    {
        return _db.Orders.Include(c=>c.Transaction).Include(c=>c.OrderItems).Where(predicate);
    }

    public async Task<Order?> Find(Expression<Func<Order, bool>> predicate)
    {
        return await _db.Orders.FirstOrDefaultAsync(predicate);
    }
}