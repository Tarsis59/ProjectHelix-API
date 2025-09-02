// src/ProjectHelix.Infrastructure/Persistence/DesignTimeDbContextFactory.cs

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace ProjectHelix.Infrastructure.Persistence
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ProjectHelixDbContext>
    {
        public ProjectHelixDbContext CreateDbContext(string[] args)
        {
            // O log --verbose mostrou que o 'dotnet ef' já executa DENTRO da pasta do projeto Api.
            // Portanto, a forma correta e mais simples de obter o caminho é usar o diretório atual.
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // CORREÇÃO DEFINITIVA AQUI
                .AddJsonFile("appsettings.json")
                .Build();

            var builder = new DbContextOptionsBuilder<ProjectHelixDbContext>();

            var connectionString = configuration.GetConnectionString("ProjectHelixCs");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("A string de conexão 'ProjectHelixCs' não foi encontrada.");
            }

            builder.UseNpgsql(connectionString);

            return new ProjectHelixDbContext(builder.Options);
        }
    }
}