using Microsoft.EntityFrameworkCore;
using TechStoreController.Context;
using TechStoreModel.Models.Products;

namespace TechStoreInfrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly IDbContextFactory<TechStoreContext> _dbContextFactory;

    public ProductRepository(IDbContextFactory<TechStoreContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<List<Product>> GetAll()
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        return await context.Set<Product>().Include(p => p.Category).ToListAsync();
    }

    public async Task<Product?> GetById(int id)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        return await context.Set<Product>()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product> Create(Product product)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        context.Set<Product>().Add(product);
        await context.SaveChangesAsync();
        return product;
    }

    public async Task<Product> Update(Product product)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        context.Set<Product>().Update(product);
        await context.SaveChangesAsync();
        return product;
    }

    public async Task<bool> Delete(int id)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();

        var product = await GetById(id);
        if (product == null) return false;

        context.Set<Product>().Remove(product);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Product>> GetMissingStockProducts()
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        return await context.Set<Product>()
            .Include(p => p.Category)
            .Where(p => p.Stock == 0)
            .ToListAsync();
    }

    public async Task<List<Product>> SearchByName(string searchText)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        return await context.Set<Product>()
            .Include(p => p.Category)
            .Where(p => p.Stock > 0 && EF.Functions.ILike(p.Name, $"%{searchText}%"))
            .Take(10)
            .ToListAsync();
    }
}
