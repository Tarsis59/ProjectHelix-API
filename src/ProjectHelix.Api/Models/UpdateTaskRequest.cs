// src/ProjectHelix.Api/Models/UpdateTaskRequest.cs

using ProjectHelix.Domain.Enums; // O using pode continuar aqui
using System.ComponentModel.DataAnnotations;

public class UpdateTaskRequest
{
    [Required]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Required]
    public int IdAssignedUser { get; set; }

    [Required]
    // CORREÇÃO: Usamos o nome completo do Enum para remover a ambiguidade.
    public ProjectHelix.Domain.Enums.TaskStatus Status { get; set; }

    [Required]
    public TaskPriority Priority { get; set; }
}
