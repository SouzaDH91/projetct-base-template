using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;

namespace ProjectBaseNetCore10.Domain.Interfaces.Services
{
	public interface INotificationService : IBaseService<Notification>
	{
		Task MarkAsReadAsync(string notificationId, string userId);
		Task MarkAllAsReadAsync(string userId);
		Task SaveAndSendToAllAsync(Notification entity);
		Task SaveAndSendToRoleAsync(string roleName, Notification entity);
	}
}