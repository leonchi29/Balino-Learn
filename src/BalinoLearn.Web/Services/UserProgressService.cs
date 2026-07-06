using Microsoft.EntityFrameworkCore;
using BalinoLearn.Web.Data;
using BalinoLearn.Web.Models;

namespace BalinoLearn.Web.Services;

public class UserProgressService : IUserProgressService
{
    private readonly AppDbContext _context;

    public UserProgressService(AppDbContext context)
    {
        _context = context;
    }

    public async Task MarkLessonAccessedAsync(int userId, int lessonId)
    {
        var progress = await _context.UserProgress
            .FirstOrDefaultAsync(p => p.UserId == userId && p.LessonId == lessonId);

        if (progress == null)
        {
            progress = new UserProgress
            {
                UserId = userId,
                LessonId = lessonId,
                Completed = false,
                LastAccessedAt = DateTime.UtcNow
            };
            _context.UserProgress.Add(progress);
        }
        else
        {
            progress.LastAccessedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    public async Task MarkLessonCompletedAsync(int userId, int lessonId)
    {
        var progress = await _context.UserProgress
            .FirstOrDefaultAsync(p => p.UserId == userId && p.LessonId == lessonId);

        if (progress == null)
        {
            progress = new UserProgress
            {
                UserId = userId,
                LessonId = lessonId,
                Completed = true,
                LastAccessedAt = DateTime.UtcNow
            };
            _context.UserProgress.Add(progress);
        }
        else
        {
            progress.Completed = true;
            progress.LastAccessedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    public async Task<List<UserProgress>> GetUserProgressAsync(int userId)
    {
        return await _context.UserProgress
            .Include(p => p.Lesson)
                .ThenInclude(l => l.Module)
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.LastAccessedAt)
            .ToListAsync();
    }

    public async Task<UserProgress?> GetLessonProgressAsync(int userId, int lessonId)
    {
        return await _context.UserProgress
            .FirstOrDefaultAsync(p => p.UserId == userId && p.LessonId == lessonId);
    }

    public async Task ToggleFavoriteAsync(int userId, int lessonId)
    {
        var favorite = await _context.UserFavorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.LessonId == lessonId);

        if (favorite != null)
        {
            _context.UserFavorites.Remove(favorite);
        }
        else
        {
            _context.UserFavorites.Add(new UserFavorite
            {
                UserId = userId,
                LessonId = lessonId,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task<bool> IsFavoriteAsync(int userId, int lessonId)
    {
        return await _context.UserFavorites
            .AnyAsync(f => f.UserId == userId && f.LessonId == lessonId);
    }

    public async Task<List<UserFavorite>> GetUserFavoritesAsync(int userId)
    {
        return await _context.UserFavorites
            .Include(f => f.Lesson)
                .ThenInclude(l => l.Module)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();
    }

    public async Task<Lesson?> GetLastAccessedLessonAsync(int userId)
    {
        var lastProgress = await _context.UserProgress
            .Include(p => p.Lesson)
            .Where(p => p.UserId == userId && !p.Completed)
            .OrderByDescending(p => p.LastAccessedAt)
            .FirstOrDefaultAsync();

        return lastProgress?.Lesson;
    }
}
