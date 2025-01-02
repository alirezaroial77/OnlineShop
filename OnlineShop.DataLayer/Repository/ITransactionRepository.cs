using OnlineShop.DataLayer.Model;
using System.Linq.Expressions;

namespace OnlineShop.DataLayer.Repository;

public interface ITransactionRepository
{
    public Task Add(Transactions transaction);
    public Task Edit(Transactions transaction);
    public Task Delete(Transactions transaction);
    public IQueryable<Transactions> Where(Expression<Func<Transactions, bool>> predicate);
    public Task<Transactions?> Find(Expression<Func<Transactions, bool>> predicate);
    public Task<bool> Any(Expression<Func<Transactions, bool>> predicate);

}