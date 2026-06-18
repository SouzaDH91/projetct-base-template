using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace ProjectBaseNetCore10.Infrastructure.SignalR
{
	public class CustomUserIdProvider : IUserIdProvider
	{
		public string? GetUserId(HubConnectionContext connection)
		{
			if (connection.User == null) return null;

			// Pega o GUID do usuário logado (Id do ApplicationUser no banco)
			var userId = connection.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (string.IsNullOrEmpty(userId))
			{
				userId = connection.User.FindFirst("sub")?.Value;
			}

			return userId;
		}
	}
}
