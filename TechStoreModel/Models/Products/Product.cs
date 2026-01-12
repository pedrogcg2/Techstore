using TechStoreModel.Models.Categories.cs;

namespace TechStoreModel.Models.Products;

public class Product : Entity
{
 
    public Product(int id, string name, string description, string picture, string brand, uint stock,
        decimal price, int categoryId) : base(id)
    {
        Name = name;
        Description = description;
        Picture = picture;
        Brand = brand;
        Stock = stock;
        Price = price;
        CategoryId = categoryId;
    }

    public Product(int id, string name, string description, string picture, string brand, uint stock,
        decimal price, Category category) : this(id, name, description, picture, brand, stock, price, category.Id)
    {
        Category = category;
    }

    public string Name { get; set; }

    public string Description { get; set; }

    public string Picture { get; set; }

    public string Brand { get; set; }

    public uint Stock
    {
        get => _stock;
        set => _stock = value > 0 ? value : 0;
    }
    private uint _stock;
    public decimal Price
    {
        get => _price;
        set => _price = value > 0 ? value : 0;
    }
    private decimal _price;

    public Product(string name, string brand, decimal price, uint stock, string picture, string description, Category category) 
        : this(name, brand, price, stock, picture, description, category.Id)
    {
        Category = category;
    }
    
    public Product(string name, string brand, decimal price, uint stock, string picture, string description, int categoryId)
    {
        Name = name;
        Brand = brand;
        Price = price;
        Stock = stock;
        Picture = picture;
        Description = description;
        CategoryId = categoryId;
    }

    
    public Category Category { get; set; }  
    public int CategoryId { get; set; } 
}