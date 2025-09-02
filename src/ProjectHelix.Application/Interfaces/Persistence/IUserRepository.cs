// src/ProjectHelix.Application/Interfaces/Persistence/IUserRepository.cs
using ProjectHelix.Domain.Entities;
using System.Threading.Tasks;

namespace ProjectHelix.Application.Interfaces.Persistence
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task AddAsync(User user);
    }
}