using OnlineShop.DataLayer.Model;
using System.Linq.Expressions;

namespace OnlineShop.DataLayer.Repository;

public interface IAddressRepository
{
    public Task Add(Address Address);
    public Task Edit(Address Address);
    public Task Delete(Address Address);
    public IQueryable<Address> Where(Expression<Func<Address, bool>> predicate);
    public Task<Address?> Find(Expression<Func<Address, bool>> predicate);
    public Task<bool> Any(Expression<Func<Address, bool>> predicate);
}