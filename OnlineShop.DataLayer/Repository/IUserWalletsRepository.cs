using OnlineShop.DataLayer.Model;
using System.Linq.Expressions;

namespace OnlineShop.DataLayer.Repository;

public interface IUserWalletsRepository
{
    public Task Add(UserWallet userWallet);
    public Task Edit(UserWallet userWallet);
    public Task Delete(UserWallet userWallet);
    public IQueryable<UserWallet> Where(Expression<Func<UserWallet, bool>> predicate);
    public Task<UserWallet?> Find(Expression<Func<UserWallet, bool>> predicate);
    public Task<bool> Any(Expression<Func<UserWallet, bool>> predicate);
}