namespace BalinoLearn.Web.Models;

/// <summary>
/// Comment on a lesson
/// </summary>
public class LessonComment
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public int UserId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Lesson Lesson { get; set; } = null!;
    public User User { get; set; } = null!;
}
