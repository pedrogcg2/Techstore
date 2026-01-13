using Microsoft.EntityFrameworkCore;
using TechStoreController.Context;
using TechStoreModel.Models;
using TechStoreModel.Utils;

namespace TechStoreController.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbContextFactory<TechStoreContext> _dbContextFactory;
    
    public UserRepository(IDbContextFactory<TechStoreContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }
    public async Task<Result<User>> RegisterUser(string name, string email, string login, string password, string address, string profilePicture)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync();

        if (string.IsNullOrEmpty(name))
        {
            return Result<User>.Failure("O nome nao pode ser vazio!");
        }

        if (string.IsNullOrEmpty(email))
        {
            return Result<User>.Failure("Email nao pode ser vazio!");   
        }

        if (string.IsNullOrEmpty(login))
        {
            return Result<User>.Failure("Login nao pode ser vazio!");
        }

        if (string.IsNullOrEmpty(password))
        {
            return Result<User>.Failure("Password nao pode ser vazio!");
        }
        
        if (await dbContext.Users.AnyAsync(x => x.Email == email || x.Login == login))
            return Result<User>.Failure("Ja existe um usuario com este email ou login cadastrado!");
        
        var user =  new User(name, email, login, password, address, profilePicture);
        await dbContext.Users.AddAsync(user);
        
        await dbContext.SaveChangesAsync();
        return Result<User>.Success(user);
    }
    
    public async Task<Result<User>> Login(string login, string password)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Login == login && x.Password == password);
        
        if (user is null)
            return Result<User>.Failure("Nao existe usuario com esta senha ou login!"); 
        
        return Result<User>.Success(user); 
    }

    public async Task<Result<User>> UpdateUser(int id, string name, string email, string password, string address, string profilePicture)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var user = await dbContext.Users.FindAsync(id);
        if (user is null)
            return Result<User>.Failure("Usuario nao encontrado!");

        if (!string.IsNullOrEmpty(name) && user.Name != name)
        {
            user.Name = name;
        }

        if (!string.IsNullOrEmpty(email) && user.Email != email)
        {
            if (await dbContext.Users.AnyAsync(x => x.Email == email))
            {
                return Result<User>.Failure("Email invalido!");
            }
            user.Email = email;
        }

        if (!string.IsNullOrEmpty(password) && user.Password != password)
        {
            user.SetPassword(password);
        }

        if (!string.IsNullOrEmpty(address) && user.Address != address)
        {
            user.Address = address;
        }

        await dbContext.SaveChangesAsync();
        return Result<User>.Success(user);    
    }

    public async Task<Result> DeleteUser(int Id)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var user = await dbContext.Users.FindAsync(Id);
        if (user is null)
            return Result.Failure("Usuario nao encontrado!");
        dbContext.Users.Remove(user);
        await dbContext.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<List<User>> GetAll()
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var users = await dbContext.Users.ToListAsync();
        return users;
    }
}