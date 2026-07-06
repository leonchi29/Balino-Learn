using BalinoLearn.Web.Models;

namespace BalinoLearn.Web.Services;

public interface ILessonService
{
    Task<List<Lesson>> GetLessonsByModuleIdAsync(int moduleId);
    Task<Lesson?> GetLessonByIdAsync(int id);
    Task<Lesson> CreateLessonAsync(Lesson lesson);
    Task<Lesson> UpdateLessonAsync(Lesson lesson);
    Task DeleteLessonAsync(int id);
    Task<LessonStep> AddStepAsync(LessonStep step);
    Task<LessonStep> UpdateStepAsync(LessonStep step);
    Task DeleteStepAsync(int stepId);
}
