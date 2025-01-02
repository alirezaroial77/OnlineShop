using System.Linq.Expressions;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.ViewModels;

namespace OnlineShop.DataLayer.Repository;

public interface ICategoryRepository
{
    public IEnumerable<Category> GetAll();
    public IEnumerable<CategoryNamesDTO> GetCategoryNames();
    public Task Add(Category category);
    public Task Edit(Category category);
    public Task Delete(Category category);
    public Task<bool> Any(Expression<Func<Category, bool>> predicate);
    public IQueryable<Category> Where(Expression<Func<Category,bool>> predicate);
    public Task<Category?> Find(Expression<Func<Category,bool>> predicate);

}