using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories.Base;

namespace ProjectBaseNetCore10.Domain.Interfaces.Repositories
{
	public interface ILanguageRepository : IBaseRepository<Language>
    {
        Task<Language> Get(string id);
		Task<IEnumerable<Language>> Get(bool onlyActives = false, bool showExcluded = false, string search = null, int? skip = null, int? take = null, string orderkey = null, string order = null);
		Task<int> Count(bool onlyActives = false, bool showExcluded = false, string search = null);
		Task<Language> GetByCulture(string culture);
		Task<Language> GetNotByCultureSelected(string culture);
	}
}