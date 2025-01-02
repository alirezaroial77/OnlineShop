using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Context;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;

namespace OnlineShop.DataLayer.Service;

public class ProductVariantServices:IProductVariantRepository
{
    private readonly AppDbContext _db;

    public ProductVariantServices(AppDbContext db)
    {
        _db = db;
    }

    public IEnumerable<Product_Variant> GetAll()
    {
        return _db.Product_Varients;
    }

    public async Task Add(Product_Variant productVariant)
    {
        await _db.Product_Varients.AddAsync(productVariant);
        await _db.SaveChangesAsync();
    }

    public async Task Edit(Product_Variant productVariant)
    {
         _db.Product_Varients.Update(productVariant);
         await _db.SaveChangesAsync();
    }

    public async Task Delete(Product_Variant productVariant)
    {
        _db.Product_Varients.Remove(productVariant);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> Any(Expression<Func<Product_Variant, bool>> predicate)
    {
        return await _db.Product_Varients.AnyAsync(predicate);
    }

    public IQueryable<Product_Variant> Where(Expression<Func<Product_Variant, bool>> predicate)
    {
        return _db.Product_Varients.Where(predicate)
            .Include(c=>c.Product)
            .Include(c => c.Stock);
    }

    public async Task<Product_Variant?> Find(Expression<Func<Product_Variant, bool>> predicate)
    {
        return await _db.Product_Varients.Include(c => c.Product).Include(c => c.Stock).FirstOrDefaultAsync(predicate);
    }
}