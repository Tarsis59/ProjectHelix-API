// src/ProjectHelix.Domain/Entities/Project.cs

namespace ProjectHelix.Domain.Entities
{
    public class Project : BaseEntity
    {
        public Project(string name, string description, int idClient)
        {
            Name = name;
            Description = description;
            IdClient = idClient;
            Tasks = new List<ProjectTask>();
        }

        public string Name { get; private set; }
        public string Description { get; private set; }
        public int IdClient { get; private set; }
        
        // CORREÇÃO: Adicionado `= null!` para satisfazer o compilador.
        // Dizemos que confiamos que o EF Core irá popular esta propriedade.
        public User Client { get; private set; } = null!; 
        
        public List<ProjectTask> Tasks { get; private set; }
    }
}