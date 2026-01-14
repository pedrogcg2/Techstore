namespace TechStoreModel.Models.Products;

public interface IProductRepository
{
    Task<List<Product>> GetAll();
    Task<Product?> GetById(int id);
    Task<Product> Create(Product product);
    Task<Product> Update(Product product);
    Task<bool> Delete(int id);
    Task<List<Product>> GetMissingStockProducts();
    Task<List<Product>> SearchByName(string searchText);
}
