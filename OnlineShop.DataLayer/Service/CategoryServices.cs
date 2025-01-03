using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Context;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;
using OnlineShop.DataLayer.ViewModels;

namespace OnlineShop.DataLayer.Service;

public class CategoryServices:ICategoryRepository
{
    private readonly AppDbContext _db;

    public CategoryServices(AppDbContext db)
    {
        _db = db;
    }
    public IEnumerable<Category> GetAll()
    {
        return _db.Categories.Include(c=>c.Parent);
    }

    public IEnumerable<CategoryNamesDTO> GetCategoryNames()
    {
        return _db.Categories.Select(c => new CategoryNamesDTO()
        {
            CategoryName = c.CategoryName
        });
    }

    public async Task Add(Category category)
    {
        await _db.Categories.AddAsync(category);
        await _db.SaveChangesAsync();
    }

    public async Task Edit(Category category)
    {
        _db.Categories.Update(category);
        await _db.SaveChangesAsync();
    }

    public async Task Delete(Category category)
    {
        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> Any(Expression<Func<Category, bool>> predicate)
    {
        return await _db.Categories.AnyAsync(predicate);

    }

    public IQueryable<Category> Where(Expression<Func<Category, bool>> predicate)
    {
        return _db.Categories.Where(predicate);
    }

    public async Task<Category?> Find(Expression<Func<Category, bool>> predicate)
    {
        return await _db.Categories.FirstOrDefaultAsync(predicate);
    }
}