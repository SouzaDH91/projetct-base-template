using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories.Base;

namespace ProjectBaseNetCore10.Domain.Interfaces.Repositories
{
	public interface ITranslationRepository : IBaseRepository<Translation>
	{
		Task<Translation> Get(string id);
		Task<IEnumerable<Translation>> Get(bool onlyActives = false, bool showExcluded = false, string search = null, int? skip = null, int? take = null, string orderkey = null, string order = null);
		Task<int> Count(bool onlyActives = false, bool showExcluded = false, string search = null);
		Task<Translation> GetByLangIdKeyName(string languageId, string keyName);
		Task<IEnumerable<Translation>> GetByLanguageId(string langId);
		Task<IEnumerable<IGrouping<string, Translation>>> GroupBySector(string langId);
	}
}