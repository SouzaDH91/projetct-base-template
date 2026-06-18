using Microsoft.AspNetCore.SignalR;
using ProjectBaseNetCore10.Domain.Interfaces;

namespace ProjectBaseNetCore10.Infrastructure.SignalR
{
	public class SignalRNotificationBroadcaster : INotificationBroadcaster
	{
		private readonly IHubContext<NotificationHub> _hubContext;

		public SignalRNotificationBroadcaster(IHubContext<NotificationHub> hubContext)
		{
			_hubContext = hubContext;
		}

		public async Task SendToUserAsync(string userId, object payload)
		{
			await _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", payload);
		}

		public async Task SendToAllAsync(object payload)
		{
			await _hubContext.Clients.All.SendAsync("ReceiveNotification", payload);
		}

		public async Task SendToGroupAsync(string groupName, object payload)
		{
			await _hubContext.Clients.Group(groupName).SendAsync("ReceiveNotification", payload);
		}
	}
}
