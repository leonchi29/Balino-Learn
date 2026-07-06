namespace BalinoLearn.Web.Models;

/// <summary>
/// Represents a user account
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Student;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<UserProgress> Progress { get; set; } = new();
    public List<UserFavorite> Favorites { get; set; } = new();
}

public enum UserRole
{
    Student,
    Admin
}
