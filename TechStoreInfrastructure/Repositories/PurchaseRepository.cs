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

    public async Task<List<PurchasesByUserReport>> GetPurchasesByUserReport(DateTime startDate, DateTime endDate)
    {
        startDate = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);  
        endDate = DateTime.SpecifyKind(endDate, DateTimeKind.Utc);  
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        return await context.Set<Purchase>()
            .Where(p => p.PurchaseDate >= startDate && p.PurchaseDate <= endDate)
            .Join(context.Users,
                purchase => purchase.UserId,
                user => user.Id,
                (purchase, user) => new { purchase, user })
            .GroupBy(x => new { x.user.Id, x.user.Name })
            .Select(g => new PurchasesByUserReport
            {
                UserId = g.Key.Id,
                UserName = g.Key.Name,
                PurchaseCount = g.Count()
            })
            .OrderByDescending(r => r.PurchaseCount)
            .ToListAsync();
    }

    public async Task<List<PurchasesByDateReport>> GetPurchasesByDateReport(DateTime startDate, DateTime endDate)
    {
        startDate = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);  
        endDate = DateTime.SpecifyKind(endDate, DateTimeKind.Utc); 
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        return await context.Set<Purchase>()
            .Where(p => p.PurchaseDate >= startDate && p.PurchaseDate <= endDate)
            .GroupBy(p => p.PurchaseDate.Date)
            .Select(g => new PurchasesByDateReport
            {
                Date = g.Key,
                TotalValue = g.Sum(p => p.Price * p.Quantity)
            })
            .OrderBy(r => r.Date)
            .ToListAsync();
    }
}