namespace BalinoLearn.Web.Models;

/// <summary>
/// Tracks user progress on lessons
/// </summary>
public class UserProgress
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int LessonId { get; set; }
    public bool Completed { get; set; }
    public DateTime LastAccessedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Lesson Lesson { get; set; } = null!;
}
