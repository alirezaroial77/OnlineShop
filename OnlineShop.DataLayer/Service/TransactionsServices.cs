using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Context;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;

namespace OnlineShop.DataLayer.Service;

public class TransactionsServices:ITransactionRepository
{
    private readonly AppDbContext _db;
    public TransactionsServices(AppDbContext db)
    {
        _db = db;
    }
    public async Task Add(Transactions transaction)
    {
        await _db.Transactions.AddAsync(transaction);
        await _db.SaveChangesAsync();
    }

    public async Task Edit(Transactions transaction)
    {
        _db.Transactions.Update(transaction);
        await _db.SaveChangesAsync();
    }

    public async Task Delete(Transactions transaction)
    {
        _db.Transactions.Remove(transaction);
        await _db.SaveChangesAsync();
    }

    public IQueryable<Transactions> Where(Expression<Func<Transactions, bool>> predicate)
    {
        return _db.Transactions.Where(predicate);
    }

    public async Task<Transactions?> Find(Expression<Func<Transactions, bool>> predicate)
    {
        return await _db.Transactions.FirstOrDefaultAsync(predicate);
    }

    public async Task<bool> Any(Expression<Func<Transactions, bool>> predicate)
    {
        return await _db.Transactions.AnyAsync(predicate);
    }
}