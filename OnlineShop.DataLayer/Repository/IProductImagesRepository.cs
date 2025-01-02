using OnlineShop.DataLayer.Model;
using System.Linq.Expressions;

namespace OnlineShop.DataLayer.Repository;

public interface IProductImagesRepository
{
    public Task Add(ProductImages productImages);
    public Task AddRange(IEnumerable<ProductImages> productImages);
    public Task Edit(ProductImages productImages);
    public Task Delete(ProductImages productImages);
    public Task DeleteRange(IEnumerable<ProductImages> productImages);
    public IQueryable<ProductImages> Where(Expression<Func<ProductImages, bool>> predicate);
    public Task<ProductImages?> Find(Expression<Func<ProductImages, bool>> predicate);
}