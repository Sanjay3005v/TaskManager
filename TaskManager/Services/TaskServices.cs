using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.DTOs;

namespace TaskManager.Services
{
    public class TaskServices : ITaskService
    {
        private readonly AppDbContext _dbcontext;

        public TaskServices(AppDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task<IEnumerable<Models.Task>> GetAllAsync()
        {
            return await _dbcontext.Tasks.ToListAsync();
        }
        public async Task<Models.Task> GetByIdAsync(int id)
        {
            return await _dbcontext.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        }




        public async Task<Models.Task> CreateAsync(CreateTaskDto dto)
        {
            var task = new Models.Task
            {
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                DueDate = dto.DueDate.ToUniversalTime(),
                Priority = dto.Priority,
                Status = dto.Status
            };

            _dbcontext.Tasks.Add(task);
            await _dbcontext.SaveChangesAsync();
            return task;
        }
        public async Task<Models.Task> UpdateAsync(int id, UpdateTaskDto dto)
        {
            var task = await _dbcontext.Tasks.FindAsync(id);
            if (task is null)
            {
                return null;
            }

            task.Title = dto.Title.Trim();
            task.Description = dto.Description.Trim();
            task.DueDate = dto.DueDate;
            task.Priority = dto.Priority;
            task.Status = dto.Status;

            await _dbcontext.SaveChangesAsync();
            return task;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _dbcontext.Tasks.FindAsync(id);
            if (task is null) return false;

            _dbcontext.Tasks.Remove(task);
            await _dbcontext.SaveChangesAsync();
            return true;
        }

    }
}
