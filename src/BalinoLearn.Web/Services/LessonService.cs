using Microsoft.EntityFrameworkCore;
using BalinoLearn.Web.Data;
using BalinoLearn.Web.Models;

namespace BalinoLearn.Web.Services;

public class LessonService : ILessonService
{
    private readonly AppDbContext _context;

    public LessonService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Lesson>> GetLessonsByModuleIdAsync(int moduleId)
    {
        return await _context.Lessons
            .Include(l => l.Steps.OrderBy(s => s.Order))
            .Where(l => l.ModuleId == moduleId)
            .OrderBy(l => l.Order)
            .ToListAsync();
    }

    public async Task<Lesson?> GetLessonByIdAsync(int id)
    {
        return await _context.Lessons
            .Include(l => l.Steps.OrderBy(s => s.Order))
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<Lesson> CreateLessonAsync(Lesson lesson)
    {
        var maxOrder = await _context.Lessons
            .Where(l => l.ModuleId == lesson.ModuleId)
            .MaxAsync(l => (int?)l.Order) ?? 0;
        lesson.Order = maxOrder + 1;
        lesson.CreatedAt = DateTime.UtcNow;

        _context.Lessons.Add(lesson);
        await _context.SaveChangesAsync();
        return lesson;
    }

    public async Task<Lesson> UpdateLessonAsync(Lesson lesson)
    {
        _context.Lessons.Update(lesson);
        await _context.SaveChangesAsync();
        return lesson;
    }

    public async Task DeleteLessonAsync(int id)
    {
        var lesson = await _context.Lessons.FindAsync(id);
        if (lesson != null)
        {
            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<LessonStep> AddStepAsync(LessonStep step)
    {
        var maxOrder = await _context.LessonSteps
            .Where(s => s.LessonId == step.LessonId)
            .MaxAsync(s => (int?)s.Order) ?? 0;
        step.Order = maxOrder + 1;

        _context.LessonSteps.Add(step);
        await _context.SaveChangesAsync();
        return step;
    }

    public async Task<LessonStep> UpdateStepAsync(LessonStep step)
    {
        _context.LessonSteps.Update(step);
        await _context.SaveChangesAsync();
        return step;
    }

    public async Task DeleteStepAsync(int stepId)
    {
        var step = await _context.LessonSteps.FindAsync(stepId);
        if (step != null)
        {
            _context.LessonSteps.Remove(step);
            await _context.SaveChangesAsync();
        }
    }
}
