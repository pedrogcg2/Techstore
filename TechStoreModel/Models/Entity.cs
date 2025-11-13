namespace TechStoreModel.Models;

public class Entity
{
    public int Id { get; private set; }
    public Entity() {}
    public Entity(int id)
    {
        Id = id;
    }
}