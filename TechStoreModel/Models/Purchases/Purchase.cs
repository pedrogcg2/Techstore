namespace TechStoreModel.Models.Purchases;

public class Purchase : Entity
{
    public Purchase(int id, int productId, int userId, DateTime purchaseDate) : base(id)
    {
        ProductId = productId;
        UserId = userId;
        PurchaseDate = purchaseDate;
    }

    public int ProductId { get; set; }
    public int UserId { get; set; }
    public DateTime PurchaseDate { get; set; }
}