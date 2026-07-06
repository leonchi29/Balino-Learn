using Microsoft.EntityFrameworkCore;
using BalinoLearn.Web.Data;
using BalinoLearn.Web.Models;
using System.Security.Cryptography;
using System.Text;

namespace BalinoLearn.Web.Services;

/// <summary>
/// Handles user authentication with session state
/// </summary>
public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private User? _currentUser;

    public AuthService(AppDbContext context)
    {
        _context = context;
    }

    public bool IsLoggedIn => _currentUser != null;
    public bool IsAdmin => _currentUser?.Role == UserRole.Admin;
    public User? CurrentUser => _currentUser;

    public async Task<User?> LoginAsync(string email, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null) return null;

        // Allow Entra ID bypass (user authenticated via Microsoft)
        if (password != "ENTRA_ID_BYPASS")
        {
            if (!VerifyPassword(password, user.PasswordHash)) return null;
        }

        _currentUser = user;
        return user;
    }

    public async Task<User?> RegisterAsync(string name, string email, string password)
    {
        // Check if email already exists
        var exists = await _context.Users.AnyAsync(u => u.Email == email);
        if (exists) return null;

        var user = new User
        {
            Name = name,
            Email = email,
            PasswordHash = HashPassword(password),
            Role = UserRole.Student,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _currentUser = user;
        return user;
    }

    public Task<User?> GetCurrentUserAsync()
    {
        return Task.FromResult(_currentUser);
    }

    public Task LogoutAsync()
    {
        _currentUser = null;
        return Task.CompletedTask;
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    private static bool VerifyPassword(string password, string hash)
    {
        return HashPassword(password) == hash;
    }
}
