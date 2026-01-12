using Microsoft.EntityFrameworkCore;
using TechStoreController.Context;
using TechStoreModel.Models.Categories.cs;

namespace TechStoreInfrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly IDbContextFactory<TechStoreContext> _dbContextFactory;
    
    public CategoryRepository(IDbContextFactory<TechStoreContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }
    public async Task<List<Category>> GetAll()
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        return await context.Set<Category>().ToListAsync();
    }

    public async Task<Category?> GetById(int id)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        return await context.Set<Category>()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Category> Create(Category category)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        context.Set<Category>().Add(category);
        await context.SaveChangesAsync();
        return category;
    }

    public async Task<Category> Update(Category category)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        context.Set<Category>().Update(category);
        await context.SaveChangesAsync();
        return category;
    }

    public async Task<bool> Delete(int id)
    {
        await using var context = await _dbContextFactory.CreateDbContextAsync();
        var category = await GetById(id);

        if (category is null) return false;
        context.Set<Category>().Remove(category);   
        await context.SaveChangesAsync();   
        return true;
    }
}
