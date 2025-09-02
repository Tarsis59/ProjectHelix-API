// src/ProjectHelix.Infrastructure/Persistence/ProjectHelixDbContext.cs

using Microsoft.EntityFrameworkCore;
using ProjectHelix.Domain.Entities;

namespace ProjectHelix.Infrastructure.Persistence
{
    public class ProjectHelixDbContext : DbContext
    {
        public ProjectHelixDbContext(DbContextOptions<ProjectHelixDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectTask> Tasks { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Garante que o Id seja gerado pelo banco de dados
            modelBuilder.Entity<BaseEntity>()
                .HasKey(b => b.Id);

            modelBuilder.Entity<BaseEntity>()
                .Property(b => b.Id)
                .ValueGeneratedOnAdd();

            // Configurando Relacionamentos (Exemplo: Projeto e Tarefas)
            modelBuilder.Entity<Project>()
                .HasMany(p => p.Tasks)
                .WithOne(t => t.Project)
                .HasForeignKey(t => t.IdProject)
                .OnDelete(DeleteBehavior.Restrict); // Não deletar projetos se tiverem tarefas

            // Configurando Relacionamentos (Exemplo: Tarefa e Comentários)
             modelBuilder.Entity<ProjectTask>()
                .HasMany(t => t.Comments)
                .WithOne(c => c.Task)
                .HasForeignKey(c => c.IdTask);
        }
    }
}