using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories.Base;

namespace ProjectBaseNetCore10.Domain.Interfaces.Repositories
{
	public interface INotificationRepository : IBaseRepository<Notification>
	{
		Task<Notification> Get(string id);
		Task<IEnumerable<Notification>> Get(bool onlyActives = false, bool showExcluded = false, string search = null, int? skip = null, int? take = null, string orderkey = null, string order = null);
		Task<int> Count(bool onlyActives = false, bool showExcluded = false, string search = null);
		Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId);
		Task<Notification> GetNotificationUser(string notificationId, string userId);
		Task<IEnumerable<Notification>> GetUserNotificationsUnreadAsync(string userId);
	}
}