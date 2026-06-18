using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;

namespace ProjectBaseNetCore10.Infrastructure.Data.Repositories
{
	public class NotificationRepository : BaseRepository<Notification>, INotificationRepository
	{
		public NotificationRepository(ApplicationDbContext dbContext, IErrorService errorService) : base(dbContext, errorService)
		{
		}

		public async Task<Notification> Get(string id)
		{
			return await DbSet
				   .AsNoTracking()
				   .FirstOrDefaultAsync(x => (x.DBStatus != DBStatus.Excluded) && (x.Id == id));
		}

		public async Task<Notification> GetNotificationUser(string notificationId, string userId)
		{
			return await DbSet
				   .AsNoTracking()
				   .FirstOrDefaultAsync(x => (x.DBStatus != DBStatus.Excluded)
											&& (x.Id == notificationId && x.UserId == userId));
		}

		public async Task<IEnumerable<Notification>> Get(bool onlyActives = false, bool showExcluded = false, string search = null, int? skip = null, int? take = null, string orderkey = null, string order = null)
		{
			HandlePagination(ref skip, ref take, ref orderkey, ref order);

			return await DbSet
				 .AsNoTracking()
				 .Where(x => (onlyActives ? x.DBStatus == DBStatus.Active : showExcluded || x.DBStatus != DBStatus.Excluded)
							&& (string.IsNullOrEmpty(search) || x.Title.Contains(search) || x.Message.Contains(search)))
				 .OrderByDescending(x => x.Created)
				 .Skip((int)skip)
				 .Take((int)take)
				 .ToListAsync();
		}

		public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId)
		{
			return await DbSet
				.Where(n => n.UserId == userId && !n.IsRead)
				.OrderByDescending(n => n.Created)
				.ToListAsync();
		}

		public async Task<IEnumerable<Notification>> GetUserNotificationsUnreadAsync(string userId)
		{
			return await DbSet
				.Where(n => n.UserId == userId && !n.IsRead)
				.OrderByDescending(n => n.Created)
				.ToListAsync();
		}

		public async Task<int> Count(bool onlyActives = false, bool showExcluded = false, string search = null)
		{
			return await DbSet
				   .AsNoTracking()
				   .CountAsync(x => (onlyActives ? x.DBStatus == DBStatus.Active : showExcluded || x.DBStatus != DBStatus.Excluded)
							   && (string.IsNullOrWhiteSpace(search) || x.Title.Contains(search) || x.Message.ToLower().Contains(search.ToLower())));
		}
	}
}