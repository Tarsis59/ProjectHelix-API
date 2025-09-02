// src/ProjectHelix.Domain/Entities/User.cs

namespace ProjectHelix.Domain.Entities
{
    public class User : BaseEntity
    {
        public User(string fullName, string email, string passwordHash, string role)
        {
            FullName = fullName;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
            Projects = new List<Project>();
            Comments = new List<Comment>();
        }

        public string FullName { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public string Role { get; private set; } // Ex: "Manager", "Member"

        public List<Project> Projects { get; private set; }
        public List<Comment> Comments { get; private set; }
    }
}