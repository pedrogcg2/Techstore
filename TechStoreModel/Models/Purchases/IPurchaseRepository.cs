using TechStoreModel.Models.Purchases;

namespace TechStoreModel.Models.Purchases;

public interface IPurchaseRepository
{
    Task<List<Purchase>> GetAll();
    Task<List<Purchase>> GetByUserId(int userId);
    Task<Purchase?> GetById(int id);
    Task<Purchase> Create(Purchase purchase);
    Task<Purchase> Update(Purchase purchase);
    Task<bool> Delete(int id);
    Task<List<Purchase>> AddPurchasesAsync(List<Purchase> purchases);
}
