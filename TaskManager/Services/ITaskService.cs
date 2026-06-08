using TaskManager.DTOs;

namespace TaskManager.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<Models.Task>> GetAllAsync();
        Task<Models.Task> GetByIdAsync(int id);
        Task<Models.Task> CreateAsync(CreateTaskDto dto);
        Task<Models.Task> UpdateAsync(int id, UpdateTaskDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
