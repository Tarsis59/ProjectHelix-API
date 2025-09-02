// src/ProjectHelix.Api/Models/CreateTaskRequest.cs

using System.ComponentModel.DataAnnotations;

public class CreateTaskRequest
{
    [Required]
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    [Required]
    public int IdProject { get; set; }
    [Required]
    public int IdAssignedUser { get; set; }
}
