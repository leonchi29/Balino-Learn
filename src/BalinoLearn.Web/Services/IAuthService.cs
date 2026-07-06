using BalinoLearn.Web.Models;

namespace BalinoLearn.Web.Services;

public interface IAuthService
{
    Task<User?> LoginAsync(string email, string password);
    Task<User?> RegisterAsync(string name, string email, string password);
    Task<User?> GetCurrentUserAsync();
    Task LogoutAsync();
    bool IsLoggedIn { get; }
    bool IsAdmin { get; }
    User? CurrentUser { get; }
}
