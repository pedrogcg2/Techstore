using TechStoreModel.Models;

namespace TechStore.Services;

public class UserStateService
{
    public User? CurrentUser { get; set; } = null;

    public bool HasUser => CurrentUser is not null;
}