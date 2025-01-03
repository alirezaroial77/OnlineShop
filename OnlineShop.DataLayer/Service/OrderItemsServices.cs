using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Context;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;

namespace OnlineShop.DataLayer.Service;

public class OrderItemsServices:IOrderItemsRepository
{
    private readonly AppDbContext _db;

    public OrderItemsServices(AppDbContext db)
    {
        _db = db;
    }

    public IEnumerable<Order_Items> GetAll()
    {
        return _db.OrderItems;
    }

    public async Task Add(Order_Items orderitems)
    {
         _db.OrderItems.Update(orderitems);
         await _db.SaveChangesAsync();
    }

    public async Task AddRange(IEnumerable<Order_Items> orderitems)
    {
        await _db.OrderItems.AddRangeAsync(orderitems);
        await _db.SaveChangesAsync();
    }

    public async Task Edit(Order_Items orderitems)
    {
        _db.OrderItems.Update(orderitems);
        await _db.SaveChangesAsync();
    }

    public async Task EditRange(List<Order_Items> orderItems)
    {
        _db.OrderItems.UpdateRange(orderItems);
        await _db.SaveChangesAsync();
    }

    public async Task Delete(Order_Items orderitems)
    {
        _db.OrderItems.Remove(orderitems);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteRange(IEnumerable<Order_Items> orderitems)
    {
        _db.OrderItems.RemoveRange(orderitems);
        await _db.SaveChangesAsync();
    }

    public IQueryable<Order_Items> Where(Expression<Func<Order_Items, bool>> predicate)
    {
        return _db.OrderItems
            .Include(c=>c.ProductVariant)
            .ThenInclude(c=>c.Product)
            .Include(c=>c.ProductVariant.Stock)
            .Where(predicate);
    }

    public async Task<Order_Items?> Find(Expression<Func<Order_Items, bool>> predicate)
    {
        return await _db.OrderItems.FirstOrDefaultAsync(predicate);
    }
}