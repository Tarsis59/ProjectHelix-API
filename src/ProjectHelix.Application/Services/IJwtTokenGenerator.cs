// src/ProjectHelix.Application/Services/IJwtTokenGenerator.cs
using ProjectHelix.Domain.Entities;

namespace ProjectHelix.Application.Services
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}