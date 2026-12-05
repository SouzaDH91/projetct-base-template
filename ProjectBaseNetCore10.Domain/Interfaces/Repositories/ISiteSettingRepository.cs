using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories.Base;

namespace ProjectBaseNetCore10.Domain.Interfaces.Repositories
{
	public interface ISiteSettingRepository : IBaseRepository<SiteSetting>
	{
		Task<SiteSetting> First();
		Task<SiteSetting> Get(string id);
	}
}