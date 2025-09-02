// src/ProjectHelix.Infrastructure/Persistence/Repositories/ProjectRepository.cs

using Microsoft.EntityFrameworkCore;
using ProjectHelix.Application.Interfaces.Persistence;
using ProjectHelix.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectHelix.Infrastructure.Persistence.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ProjectHelixDbContext _context;

        public ProjectRepository(ProjectHelixDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Project project)
        {
            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Project>> GetAllAsync()
        {
            return await _context.Projects.ToListAsync();
        }

        // CORREÇÃO: Adicionado '?' para corresponder à interface
        public async Task<Project?> GetByIdAsync(int id)
        {
            // Este retorno agora é válido, pois o método permite um resultado nulo.
            return await _context.Projects.SingleOrDefaultAsync(p => p.Id == id);
        }
    }
}