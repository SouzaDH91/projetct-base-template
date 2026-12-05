using Microsoft.AspNetCore.Http;
using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;

namespace ProjectBaseNetCore10.Domain.Interfaces.Services
{
	public interface ILanguageService : IBaseService<Language>
	{
		Task InsertAsync(Language entity, IFormFile image = null);
		Task UpdateAsync(Language entity, IFormFile formFile = null);
		Task<IEnumerable<Language>> GetLanguages();
		Task UpdateStatus(string id);
		Task ChangeLanguage(string culture);

		#region Obsolete

		[Obsolete]
		new Task InsertAsync(Language entity);

		[Obsolete]
		new Task UpdateAsync(Language entity);

		#endregion Obsolete
	}
}