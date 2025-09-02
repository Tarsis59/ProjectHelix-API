// src/ProjectHelix.Application/Services/IPasswordHasher.cs
namespace ProjectHelix.Application.Services
{
    public interface IPasswordHasher
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string hashedPassword);
    }
}