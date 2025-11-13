namespace TechStoreModel.Models.Categories.cs;

public class Category : Entity
{
    public Category(int id, string name) : base(id)
    {
        Name = name;
    }

    public string Name { get; set; }
}