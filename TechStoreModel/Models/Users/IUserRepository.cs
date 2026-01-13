using TechStoreModel.Utils;

namespace TechStoreModel.Models;

public interface IUserRepository
{
    Task<Result<User>> RegisterUser(string name, string email, string login, string password, string address, string profilePicture);
    
    Task<Result<User>> Login(string login, string password);
    
    Task<Result<User>> UpdateUser(int id, string name, string email, string password, string address, string profilePicture);
    
    Task<Result> DeleteUser(int id);
    
    Task<List<User>> GetAll();
}