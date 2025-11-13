namespace TechStoreModel.Models;

public class User : Entity
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Login { get; private set; }
    public string Password { get; private set; }
    public string Address { get; set; }
    public string ProfilePicture { get; set; }
    public bool IsAdmin { get;  }

    public User(string name, string email, string login, string password, string address, string profilePicture, bool isAdmin = false, int id = default) : base(id)
    {
        Name = name;
        Email = email;
        Login = login;
        Password = password;
        Address = address;
        ProfilePicture = profilePicture;
        IsAdmin = isAdmin;
    }
    
    public void SetPassword(string password)
    {
        //todo: hashear a senha
        //todo: criar validacoes
        Password = password;
    }
}
    

