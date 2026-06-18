using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace ProjectBaseNetCore10.Infrastructure.SignalR
{
	public class NotificationHub : Hub
	{
		public override async Task OnConnectedAsync()
		{
			string? userId = Context.UserIdentifier;

			if (!string.IsNullOrEmpty(userId))
			{
				// Recupera as Roles do usuário logado a partir das Claims do Token
				var roles = Context.User?.FindAll(ClaimTypes.Role).Select(c => c.Value) ?? Enumerable.Empty<string>();

				foreach (var role in roles)
				{
					// Coloca o usuário em um grupo específico da Role dele (Ex: "Role_Admin")
					await Groups.AddToGroupAsync(Context.ConnectionId, $"Role_{role}");
				}
			}

			await base.OnConnectedAsync();
		}

		public override async Task OnDisconnectedAsync(Exception? exception)
		{
			string? userId = Context.UserIdentifier;
			if (!string.IsNullOrEmpty(userId))
			{
				var roles = Context.User?.FindAll(ClaimTypes.Role).Select(c => c.Value) ?? Enumerable.Empty<string>();
				foreach (var role in roles)
				{
					await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Role_{role}");
				}
			}
			await base.OnDisconnectedAsync(exception);
		}
	}
}
