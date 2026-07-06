using BalinoLearn.Web.Models;

namespace BalinoLearn.Web.Services;

public interface IUserProgressService
{
    Task MarkLessonAccessedAsync(int userId, int lessonId);
    Task MarkLessonCompletedAsync(int userId, int lessonId);
    Task<List<UserProgress>> GetUserProgressAsync(int userId);
    Task<UserProgress?> GetLessonProgressAsync(int userId, int lessonId);
    Task ToggleFavoriteAsync(int userId, int lessonId);
    Task<bool> IsFavoriteAsync(int userId, int lessonId);
    Task<List<UserFavorite>> GetUserFavoritesAsync(int userId);
    Task<Lesson?> GetLastAccessedLessonAsync(int userId);
}
