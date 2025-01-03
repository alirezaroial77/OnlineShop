using System.Linq;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Context;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;

namespace OnlineShop.DataLayer.Service;

public class CartItemsServices : ICartItemsRepository
{
    private readonly AppDbContext _db;

    public CartItemsServices(AppDbContext db)
    {
        _db = db;
    }
    public async Task Add(Cart_items cartItems)
    {
        await _db.CartItems.AddAsync(cartItems);
        await _db.SaveChangesAsync();
    }

    public async Task Edit(Cart_items cartItems)
    {
        _db.CartItems.Update(cartItems);
        await _db.SaveChangesAsync();
    }

    public async Task Delete(Cart_items cartItems)
    {
        _db.CartItems.Remove(cartItems);
        await _db.SaveChangesAsync();
    }

    public IQueryable<Cart_items> Where(Expression<Func<Cart_items, bool>> predicate)
    {
        return _db.CartItems.Where(predicate)
                .Include(c=>c.ProductVariant)
                .ThenInclude(c=>c.Product)
                .Include(c=>c.ProductVariant.Stock);

    }

    public async Task<Cart_items?> Find(Expression<Func<Cart_items, bool>> predicate)
    {
        return await _db.CartItems.FirstOrDefaultAsync(predicate);
    }

    public async Task<bool> Any(Expression<Func<Cart_items, bool>> predicate)
    {
        return await _db.CartItems.AnyAsync(predicate);
    }

    public async Task<decimal> Sum(Expression<Func<Cart_items, decimal>> predicate)
    {
        return await _db.CartItems.SumAsync(predicate);
    }
}