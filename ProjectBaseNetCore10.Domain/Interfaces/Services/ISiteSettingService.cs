using Microsoft.AspNetCore.Http;
using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;

namespace ProjectBaseNetCore10.Domain.Interfaces.Services
{
	public interface ISiteSettingService : IBaseService<SiteSetting>
	{
		Task UpdateLogosAsync(IFormFile logoLight = null, IFormFile logoSm = null, IFormFile logoDark = null, IFormFile logoDarkSm = null, IFormFile favicon = null);
	}
}