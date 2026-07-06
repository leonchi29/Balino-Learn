namespace BalinoLearn.Web.Models;

/// <summary>
/// Represents a step within a lesson (for step-by-step guides)
/// </summary>
public class LessonStep
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int Order { get; set; }

    public Lesson Lesson { get; set; } = null!;
}
