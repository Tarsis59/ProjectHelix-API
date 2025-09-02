// src/ProjectHelix.Domain/Entities/Comment.cs

namespace ProjectHelix.Domain.Entities
{
    public class Comment : BaseEntity
    {
        public Comment(string content, int idTask, int idUser)
        {
            Content = content;
            IdTask = idTask;
            IdUser = idUser;
        }

        public string Content { get; private set; }

        public int IdTask { get; private set; }
        // CORREÇÃO: Adicionado `= null!`
        public ProjectTask Task { get; private set; } = null!;

        public int IdUser { get; private set; }
        // CORREÇÃO: Adicionado `= null!`
        public User User { get; private set; } = null!;
    }
}