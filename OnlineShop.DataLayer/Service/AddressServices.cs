using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Context;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;

namespace OnlineShop.DataLayer.Service;

public class AddressServices : IAddressRepository
{
    private readonly AppDbContext _db;
    public AddressServices(AppDbContext db)
    {
        _db = db;
    }
    public async Task Add(Address Address)
    {
        await _db.Addresses.AddAsync(Address);
        await _db.SaveChangesAsync();
    }

    public async Task Edit(Address Address)
    {
        _db.Addresses.Update(Address);
        await _db.SaveChangesAsync();
    }

    public async Task Delete(Address Address)
    {
        _db.Addresses.Remove(Address);
        await _db.SaveChangesAsync();
    }

    public IQueryable<Address> Where(Expression<Func<Address, bool>> predicate)
    {
        return _db.Addresses.Where(predicate);
    }

    public async Task<Address?> Find(Expression<Func<Address, bool>> predicate)
    {
        return await _db.Addresses.FirstOrDefaultAsync(predicate);
    }

    public async Task<bool> Any(Expression<Func<Address, bool>> predicate)
    {
        return await _db.Addresses.AnyAsync(predicate);
    }
}