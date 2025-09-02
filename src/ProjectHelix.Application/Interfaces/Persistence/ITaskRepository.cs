// src/ProjectHelix.Application/Interfaces/Persistence/ITaskRepository.cs

using ProjectHelix.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectHelix.Application.Interfaces.Persistence
{
    public interface ITaskRepository
    {
        Task<ProjectTask?> GetByIdAsync(int id);
        Task<List<ProjectTask>> GetTasksByProjectIdAsync(int projectId);
        Task AddAsync(ProjectTask task);
        void Update(ProjectTask task); // A atualização não precisa ser assíncrona
        void Delete(ProjectTask task); // A remoção também não
        Task<int> SaveChangesAsync(); // Para persistir as alterações de Update e Delete
    }
}
