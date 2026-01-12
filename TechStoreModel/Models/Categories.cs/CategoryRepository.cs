using TechStoreModel.Models.Categories.cs;

namespace TechStoreModel.Models.Categories.cs;

public interface ICategoryRepository
{
    Task<List<Category>> GetAll();
    Task<Category?> GetById(int id);
    Task<Category> Create(Category category);
    Task<Category> Update(Category category);
    Task<bool> Delete(int id);
}
