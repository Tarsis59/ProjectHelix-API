// src/ProjectHelix.Infrastructure/Persistence/Repositories/TaskRepository.cs

using Microsoft.EntityFrameworkCore;
using ProjectHelix.Application.Interfaces.Persistence;
using ProjectHelix.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectHelix.Infrastructure.Persistence.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ProjectHelixDbContext _context;

        public TaskRepository(ProjectHelixDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(ProjectTask task)
        {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
        }

        public void Delete(ProjectTask task)
        {
            _context.Tasks.Remove(task);
        }

        public async Task<ProjectTask?> GetByIdAsync(int id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        public async Task<List<ProjectTask>> GetTasksByProjectIdAsync(int projectId)
        {
            return await _context.Tasks
                .Where(t => t.IdProject == projectId)
                .ToListAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Update(ProjectTask task)
        {
            _context.Tasks.Update(task);
        }
    }
}
