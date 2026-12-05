using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Entities.Base;
using ProjectBaseNetCore10.Domain.Interfaces;
using ProjectBaseNetCore10.Domain.Interfaces.Entities;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Service.Service.Base;
using ProjectBaseNetCore10.Service.Validations;
using static ProjectBaseNetCore10.Domain.Extensions.UploadExtension;

namespace ProjectBaseNetCore10.Service
{
	public class SiteSettingService : BaseService, ISiteSettingService
	{
		private readonly ISiteSettingRepository _repository;
		private readonly IOptions<SiteSetting> _siteSettingOptions;
		private readonly string _defaultPath = "/assets/images/brand-logos/{0}";

		public SiteSettingService(IErrorService errorService, INotificationBroadcaster broadcaster, ISiteSettingRepository repository, IOptions<SiteSetting> siteSettingOptions) : base(errorService, broadcaster)
		{
			_repository = repository;
			_siteSettingOptions = siteSettingOptions;
		}

		public virtual async Task InsertAsync(SiteSetting entity)
		{
			if (!RunValidation(new SiteSettingValidation(), entity)) return;

			await _repository.InsertAsync(entity);
		}

		public virtual async Task UpdateAsync(SiteSetting entity)
		{
			if (!RunValidation(new SiteSettingValidation(), entity)) return;

			await _repository.UpdateAsync(entity);
			if (!ValidOperation()) return;

			UpdatePropertiesSiteSettings(entity);
		}

		public virtual async Task UpdateLogosAsync(IFormFile logoLight = null, IFormFile logoSm = null, IFormFile logoDark = null, IFormFile logoDarkSm = null, IFormFile favicon = null)
		{
			if (logoLight != null)
			{
				await UploadLogos(logoLight, "desktop-logo.png", 100, 35);
			}

			if (logoSm != null)
			{
				await UploadLogos(logoSm, "toggle-logo.png", 36, 36);
			}

			if (logoDark != null)
			{
				await UploadLogos(logoDark, "desktop-dark.png", 100, 35);
			}

			if (logoDarkSm != null)
			{
				await UploadLogos(logoDarkSm, "toggle-dark.png", 36, 36);
			}

			if (favicon != null)
			{
				await UploadLogos(favicon, "favicon.ico", 16, 16);
			}
		}

		public virtual async Task DeleteAsync(string id)
		{
			SiteSetting entity = await _repository.GetById(id);
			if (entity == null)
			{
				ErrorService.Add(new Error("SiteSetting not found!"));
				return;
			}

			await _repository.DeleteAsync(entity);
		}

		public async Task<SiteSetting> GetById(string id)
		{
			SiteSetting entity = await _repository.GetById(id);
			if (entity == null)
			{
				ErrorService.Add(new Error("SiteSetting not found!"));
			}

			return entity;
		}

		#region private methods
		private void UpdatePropertiesSiteSettings(SiteSetting entity)
		{
			var current = _siteSettingOptions.Value;
			current.Name = entity.Name;
			current.Email = entity.Email;
			current.Phone = entity.Phone;
			current.Document = entity.Document;
			current.Address = entity.Address;
		}

		private async Task UploadLogos(IFormFile fileImage, string fileName, int lenWidth, int lenHeight)
		{
			var pathLogo = string.Format(_defaultPath, $"{fileName}");
			Response result = await fileImage.Upload(Path.GetDirectoryName(pathLogo), Path.GetFileName(pathLogo), lenWidth, lenHeight);
			if (!result.Success)
			{
				ErrorService.Add(new Error(result.Error));
				return;
			}

			if (!ValidOperation()) return;
		}
		#endregion

		public void Dispose()
		{
			_repository.Dispose();
		}
	}
}