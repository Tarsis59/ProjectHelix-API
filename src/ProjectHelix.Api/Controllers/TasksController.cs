// src/ProjectHelix.Api/Controllers/TasksController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR; // Adicionar este using
using ProjectHelix.Api.Hubs; // Adicionar este using
using ProjectHelix.Application.Interfaces.Persistence;
using ProjectHelix.Domain.Entities;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _taskRepository;
    private readonly IHubContext<TasksHub> _hubContext; // Injetar o contexto do Hub

    public TasksController(ITaskRepository taskRepository, IHubContext<TasksHub> hubContext)
    {
        _taskRepository = taskRepository;
        _hubContext = hubContext;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask(CreateTaskRequest request)
    {
        var task = new ProjectTask(
            request.Title,
            request.Description,
            request.IdProject,
            request.IdAssignedUser
        );

        await _taskRepository.AddAsync(task);

        // Notificar todos os clientes no grupo deste projeto que uma nova tarefa foi criada
        await _hubContext.Clients.Group(task.IdProject.ToString())
            .SendAsync("TaskCreated", task); // "TaskCreated" é o nome do evento, `task` são os dados

        return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, task);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTaskById(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null)
        {
            return NotFound();
        }
        return Ok(task);
    }
    
    [HttpGet("project/{projectId}")]
    public async Task<IActionResult> GetTasksByProject(int projectId)
    {
        var tasks = await _taskRepository.GetTasksByProjectIdAsync(projectId);
        return Ok(tasks);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, UpdateTaskRequest request)
    {
        var taskToUpdate = await _taskRepository.GetByIdAsync(id);

        if (taskToUpdate == null)
        {
            return NotFound();
        }

        // TODO: Refatorar esta lógica de update no futuro.
        // Por agora, vamos simular a atualização para a notificação funcionar.
        taskToUpdate.UpdateDetails(request.Title, request.Description, request.IdAssignedUser, request.Status, request.Priority);
        _taskRepository.Update(taskToUpdate);
        await _taskRepository.SaveChangesAsync();

        // Notificar todos os clientes no grupo que uma tarefa foi atualizada
        await _hubContext.Clients.Group(taskToUpdate.IdProject.ToString())
            .SendAsync("TaskUpdated", taskToUpdate);

        return Ok(taskToUpdate);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var taskToDelete = await _taskRepository.GetByIdAsync(id);

        if (taskToDelete == null)
        {
            return NotFound();
        }

        _taskRepository.Delete(taskToDelete);
        await _taskRepository.SaveChangesAsync();

        // Notificar todos os clientes no grupo que uma tarefa foi removida
        // Enviamos o objeto inteiro para o front-end saber qual tarefa remover da tela
        await _hubContext.Clients.Group(taskToDelete.IdProject.ToString())
            .SendAsync("TaskDeleted", taskToDelete);

        return NoContent();
    }
}
