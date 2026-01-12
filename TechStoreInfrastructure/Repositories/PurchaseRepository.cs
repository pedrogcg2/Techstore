using Microsoft.EntityFrameworkCore;
using TechStoreController.Context;
using TechStoreModel.Models.Purchases;

namespace TechStoreInfrastructure.Repositories;

public class PurchaseRepository : IPurchaseRepository
{
    private readonly IDbContextFactory<TechStoreContext> _dbContextFactory;

    public PurchaseRepository(IDbContextFactory<TechStoreContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<List<Purchase>> GetAll()
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        return await context.Set<Purchase>().ToListAsync();
    }

    public async Task<List<Purchase>> GetByUserId(int userId)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        return await context.Set<Purchase>()
            .Where(p => p.UserId == userId)
            .ToListAsync();
    }

    public async Task<Purchase?> GetById(int id)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        return await context.Set<Purchase>()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Purchase> Create(Purchase purchase)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        context.Set<Purchase>().Add(purchase);
        await context.SaveChangesAsync();
        return purchase;
    }

    public async Task<Purchase> Update(Purchase purchase)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        context.Set<Purchase>().Update(purchase);
        await context.SaveChangesAsync();
        return purchase;
    }

    public async Task<bool> Delete(int id)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        var purchase = await GetById(id);
        if (purchase == null) return false;

        context.Set<Purchase>().Remove(purchase);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Purchase>> AddPurchasesAsync(List<Purchase> purchases)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        context.Set<Purchase>().AddRange(purchases);
        await context.SaveChangesAsync();
        return purchases;   
    }
}
