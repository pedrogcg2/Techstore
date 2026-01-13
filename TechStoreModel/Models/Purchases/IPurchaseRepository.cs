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
    Task<List<PurchasesByUserReport>> GetPurchasesByUserReport(DateTime startDate, DateTime endDate);
    Task<List<PurchasesByDateReport>> GetPurchasesByDateReport(DateTime startDate, DateTime endDate);
}

public class PurchasesByUserReport
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int PurchaseCount { get; set; }
}

public class PurchasesByDateReport
{
    public DateTime Date { get; set; }
    public decimal TotalValue { get; set; }
}
