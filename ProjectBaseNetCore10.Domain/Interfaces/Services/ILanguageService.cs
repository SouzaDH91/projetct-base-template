using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;

namespace ProjectBaseNetCore10.Domain.Interfaces.Services
{
	public interface ILanguageService : IBaseService<Language>
	{
		Task<IEnumerable<Language>> GetLanguages();
	}
}