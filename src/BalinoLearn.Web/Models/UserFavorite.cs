namespace BalinoLearn.Web.Models;

/// <summary>
/// Tracks user favorite lessons
/// </summary>
public class UserFavorite
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int LessonId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Lesson Lesson { get; set; } = null!;
}
