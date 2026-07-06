namespace BalinoLearn.Web.Models;

/// <summary>
/// Represents a lesson within a module (video, guide, quiz)
/// </summary>
public class Lesson
{
    public int Id { get; set; }
    public int ModuleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public LessonType Type { get; set; }
    public int Order { get; set; }

    // Video properties
    public string? VideoUrl { get; set; }
    public string? VideoDuration { get; set; }

    // Guide/document properties
    public string? DocumentUrl { get; set; }
    public int? PageCount { get; set; }

    // Image properties
    public string? ImageUrl { get; set; }

    // Content/instructions (rich text)
    public string? Content { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Module Module { get; set; } = null!;
    public List<LessonStep> Steps { get; set; } = new();
}

public enum LessonType
{
    Video,
    Guide,
    Quiz,
    Image,
    Instructions
}
