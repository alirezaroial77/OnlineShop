using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Context;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;

namespace OnlineShop.DataLayer.Service;

public class ProductImagesServices : IProductImagesRepository
{
    private readonly AppDbContext _db;
    public async Task Add(ProductImages productImages)
    {
        await _db.ProductImages.AddAsync(productImages);
        await _db.SaveChangesAsync();
    }

    public async Task AddRange(IEnumerable<ProductImages> productImages)
    {
        await _db.ProductImages.AddRangeAsync(productImages);
        await _db.SaveChangesAsync();
    }

    public async Task Edit(ProductImages productImages)
    {
        await _db.ProductImages.AddAsync(productImages);
        await _db.SaveChangesAsync();
    }

    public async Task Delete(ProductImages productImages)
    {
        _db.ProductImages.Remove(productImages);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteRange(IEnumerable<ProductImages> productImages)
    {
         _db.ProductImages.RemoveRange(productImages);
         await _db.SaveChangesAsync();
    }

    public IQueryable<ProductImages> Where(Expression<Func<ProductImages, bool>> predicate)
    {
        return _db.ProductImages.Where(predicate);
    }

    public async Task<ProductImages?> Find(Expression<Func<ProductImages, bool>> predicate)
    {
        return await _db.ProductImages.FirstOrDefaultAsync(predicate);
    }
}