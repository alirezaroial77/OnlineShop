using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.ViewModels;
using System.Linq.Expressions;

namespace OnlineShop.DataLayer.Repository;

public interface IProductRepository
{
    public IEnumerable<Product> GetAll();
    public IEnumerable<ProductPresentDTO> GetProductPresent();
    public Task Add(Product product);
    public Task Edit(Product product);
    public Task Delete(Product product);
    public Task<bool> Any(Expression<Func<Product, bool>> predicate);
    public IQueryable<Product> Where(Expression<Func<Product, bool>> predicate);
    public IQueryable<ProductPresentDTO> WherePresent(Expression<Func<ProductPresentDTO, bool>> predicate);
    public Task<Product?> Find(Expression<Func<Product, bool>> predicate);
}