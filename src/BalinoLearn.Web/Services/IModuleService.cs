using BalinoLearn.Web.Models;

namespace BalinoLearn.Web.Services;

public interface IModuleService
{
    Task<List<Module>> GetModulesByCourseIdAsync(int courseId);
    Task<Module?> GetModuleByIdAsync(int id);
    Task<Module> CreateModuleAsync(Module module);
    Task<Module> UpdateModuleAsync(Module module);
    Task DeleteModuleAsync(int id);
    Task ReorderModulesAsync(int courseId, List<int> moduleIds);
}
