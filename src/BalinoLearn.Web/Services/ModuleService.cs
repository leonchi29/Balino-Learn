using Microsoft.EntityFrameworkCore;
using BalinoLearn.Web.Data;
using BalinoLearn.Web.Models;

namespace BalinoLearn.Web.Services;

public class ModuleService : IModuleService
{
    private readonly AppDbContext _context;

    public ModuleService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Module>> GetModulesByCourseIdAsync(int courseId)
    {
        return await _context.Modules
            .Include(m => m.Lessons.OrderBy(l => l.Order))
            .Where(m => m.CourseId == courseId)
            .OrderBy(m => m.Order)
            .ToListAsync();
    }

    public async Task<Module?> GetModuleByIdAsync(int id)
    {
        return await _context.Modules
            .Include(m => m.Lessons.OrderBy(l => l.Order))
                .ThenInclude(l => l.Steps.OrderBy(s => s.Order))
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Module> CreateModuleAsync(Module module)
    {
        // Set order to last position
        var maxOrder = await _context.Modules
            .Where(m => m.CourseId == module.CourseId)
            .MaxAsync(m => (int?)m.Order) ?? 0;
        module.Order = maxOrder + 1;
        module.CreatedAt = DateTime.UtcNow;

        _context.Modules.Add(module);
        await _context.SaveChangesAsync();
        return module;
    }

    public async Task<Module> UpdateModuleAsync(Module module)
    {
        _context.Modules.Update(module);
        await _context.SaveChangesAsync();
        return module;
    }

    public async Task DeleteModuleAsync(int id)
    {
        var module = await _context.Modules.FindAsync(id);
        if (module != null)
        {
            _context.Modules.Remove(module);
            await _context.SaveChangesAsync();
        }
    }

    public async Task ReorderModulesAsync(int courseId, List<int> moduleIds)
    {
        var modules = await _context.Modules
            .Where(m => m.CourseId == courseId)
            .ToListAsync();

        for (int i = 0; i < moduleIds.Count; i++)
        {
            var module = modules.FirstOrDefault(m => m.Id == moduleIds[i]);
            if (module != null)
            {
                module.Order = i + 1;
            }
        }

        await _context.SaveChangesAsync();
    }
}
