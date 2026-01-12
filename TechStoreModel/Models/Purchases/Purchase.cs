namespace TechStoreModel.Models.Purchases;

public class Purchase : Entity
{
    public Purchase(int productId, int userId, DateTime purchaseDate, decimal price, int quantity, int id = default) : base(id)
    {
        ProductId = productId;
        UserId = userId;
        PurchaseDate = purchaseDate;
        Price = price;
        Quantity = quantity;
    }

    public int ProductId { get; set; }
    public int UserId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}