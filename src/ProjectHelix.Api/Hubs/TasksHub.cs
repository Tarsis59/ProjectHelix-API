// src/ProjectHelix.Api/Hubs/TasksHub.cs

using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace ProjectHelix.Api.Hubs
{
    // O Hub não precisa de [Authorize] aqui, pois a autenticação
    // é configurada no endpoint no Program.cs.
    public class TasksHub : Hub
    {
        // Este método permite que um cliente se junte a um "grupo" específico do projeto.
        // Assim, só enviamos notificações para quem está interessado nesse projeto.
        public async Task JoinProjectGroup(string projectId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, projectId);
        }

        // Este método permite que um cliente saia do grupo quando ele fecha a página do projeto.
        public async Task LeaveProjectGroup(string projectId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, projectId);
        }
    }
}
