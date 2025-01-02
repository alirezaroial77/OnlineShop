using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Context;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;

namespace OnlineShop.DataLayer.Service;

public class UserWalletsServices:IUserWalletsRepository
{
    private readonly AppDbContext _db;

    public UserWalletsServices(AppDbContext db)
    {
        _db = db;
    }

    public async Task Add(UserWallet userWallet)
    {
        await _db.UserWallets.AddAsync(userWallet);
        await _db.SaveChangesAsync();
    }

    public async Task Edit(UserWallet userWallet)
    {
        _db.UserWallets.Update(userWallet);
        await _db.SaveChangesAsync();
    }

    public async Task Delete(UserWallet userWallet)
    {
        _db.UserWallets.Remove(userWallet);
        await _db.SaveChangesAsync();
    }

    public IQueryable<UserWallet> Where(Expression<Func<UserWallet, bool>> predicate)
    {
        return _db.UserWallets.Where(predicate);
    }

    public async Task<UserWallet?> Find(Expression<Func<UserWallet, bool>> predicate)
    {
        return await _db.UserWallets.FirstOrDefaultAsync(predicate);
    }

    public async Task<bool> Any(Expression<Func<UserWallet, bool>> predicate)
    {
        return await _db.UserWallets.AnyAsync(predicate);
    }
}