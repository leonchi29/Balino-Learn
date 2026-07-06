namespace BalinoLearn.Web.Models;

/// <summary>
/// Represents a module/section within a course
/// </summary>
public class Module
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool IsFree { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Course Course { get; set; } = null!;
    public List<Lesson> Lessons { get; set; } = new();
}
