// src/ProjectHelix.Application/Interfaces/Persistence/IProjectRepository.cs

using ProjectHelix.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectHelix.Application.Interfaces.Persistence
{
    public interface IProjectRepository
    { Task<Project?> GetByIdAsync(int id);
        Task<List<Project>> GetAllAsync();
        Task AddAsync(Project project);
    }
}