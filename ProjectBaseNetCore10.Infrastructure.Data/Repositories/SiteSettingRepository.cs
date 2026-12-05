using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;

namespace ProjectBaseNetCore10.Infrastructure.Data.Repositories
{
	public class SiteSettingRepository : BaseRepository<SiteSetting>, ISiteSettingRepository
	{
		public SiteSettingRepository(ApplicationDbContext dbContext, IErrorService errorService) : base(dbContext, errorService)
		{
		}

		public async Task<SiteSetting> First()
		{
			return await DbSet
				   .AsNoTracking()
				   .FirstOrDefaultAsync();
		}

		public async Task<SiteSetting> Get(string id)
		{
			return await DbSet
				   .AsNoTracking()
				   .FirstOrDefaultAsync(x => (x.DBStatus != DBStatus.Excluded) && (x.Id == id));
		}
	}
}