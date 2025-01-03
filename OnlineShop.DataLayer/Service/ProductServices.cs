using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Context;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;
using OnlineShop.DataLayer.ViewModels;

namespace OnlineShop.DataLayer.Service;

public class ProductServices:IProductRepository
{
    private readonly AppDbContext _db;

    public ProductServices(AppDbContext db)
    {
        _db = db;
    }

    public IEnumerable<Product> GetAll()
    {
        return _db.Products.Include(c=>c.category).Include(c=>c.ProductVariantList).ThenInclude(c=>c.Stock).Include(c=>c.ProductVariantList).ThenInclude(c => c.ListImages);
    }

    public IEnumerable<ProductPresentDTO> GetProductPresent()
    {
        return _db.Products.Select(c => new ProductPresentDTO()
        {
            Id = c.Id,
            Name = c.Name
        });
    }

    public async Task Add(Product product)
    {
        await _db.Products.AddAsync(product);
        await _db.SaveChangesAsync();
    }

    public async Task Edit(Product product)
    {
        _db.Products.Update(product);
        await _db.SaveChangesAsync();
    }

    public async Task Delete(Product product)
    {
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> Any(Expression<Func<Product, bool>> predicate)
    {
       return await _db.Products.AnyAsync(predicate);
    }

    public IQueryable<Product> Where(Expression<Func<Product, bool>> predicate)
    {
        return _db.Products.Where(predicate);
    }

    public IQueryable<ProductPresentDTO> WherePresent(Expression<Func<ProductPresentDTO, bool>> predicate)
    {
        return _db.Products.Select(c => new ProductPresentDTO()
        {
            Id = c.Id,
            Name = c.Name
        }).Where(predicate);

    }

    public async Task<Product?> Find(Expression<Func<Product, bool>> predicate)
    {
        return await _db.Products.FirstOrDefaultAsync(predicate);
    }
}