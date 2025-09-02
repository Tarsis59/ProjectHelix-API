// src/ProjectHelix.Domain/Entities/ProjectTask.cs

using ProjectHelix.Domain.Enums;
using System.Collections.Generic;

namespace ProjectHelix.Domain.Entities
{
    public class ProjectTask : BaseEntity
    {
        // Construtor para criar uma nova tarefa
        public ProjectTask(string title, string description, int idProject, int idAssignedUser)
        {
            Title = title;
            Description = description;
            Status = Enums.TaskStatus.Pending;
            Priority = Enums.TaskPriority.Normal;
            IdProject = idProject;
            IdAssignedUser = idAssignedUser;
            Comments = new List<Comment>();
        }

        // Método público para atualizar os detalhes de uma tarefa existente
        public void UpdateDetails(string title, string description, int idAssignedUser, Enums.TaskStatus status, TaskPriority priority)
        {
            Title = title;
            Description = description;
            IdAssignedUser = idAssignedUser;
            Status = status;
            Priority = priority;
        }

        public string Title { get; private set; }
        public string Description { get; private set; }
        public Enums.TaskStatus Status { get; private set; }
        public Enums.TaskPriority Priority { get; private set; }
        public DateTime? DueDate { get; private set; }

        public int IdProject { get; private set; }
        public Project Project { get; private set; } = null!;

        public int IdAssignedUser { get; private set; }
        public User AssignedUser { get; private set; } = null!;
        
        public List<Comment> Comments { get; private set; }
    }
}
