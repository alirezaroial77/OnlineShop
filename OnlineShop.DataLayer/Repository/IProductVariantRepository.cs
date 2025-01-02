using OnlineShop.DataLayer.Model;
using System.Linq.Expressions;

namespace OnlineShop.DataLayer.Repository;

public interface IProductVariantRepository
{
    public IEnumerable<Product_Variant> GetAll();
    public Task Add(Product_Variant productVariant);
    public Task Edit(Product_Variant productVariant);
    public Task Delete(Product_Variant productVariant);
    public Task<bool> Any(Expression<Func<Product_Variant, bool>> predicate);
    public IQueryable<Product_Variant> Where(Expression<Func<Product_Variant, bool>> predicate);
    public Task<Product_Variant?> Find(Expression<Func<Product_Variant, bool>> predicate);
}