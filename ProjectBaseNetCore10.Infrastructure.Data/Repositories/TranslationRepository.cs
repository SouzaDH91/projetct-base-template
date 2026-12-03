using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Infrastructure.Data.Repositories;

namespace ProjectBaseNetCore10.Infrastructure.Data.Repositories
{
	public class TranslationRepository : BaseRepository<Translation>, ITranslationRepository
	{
		public TranslationRepository(ApplicationDbContext dbContext, IErrorService errorService) : base(dbContext, errorService)
		{
		}

		public async Task<Translation> Get(string id)
		{
			return await DbSet
				   .AsNoTracking()
				   .FirstOrDefaultAsync(x => (x.DBStatus != DBStatus.Excluded) && (x.Id == id));
		}
		
		public async Task<Translation> GetByLangIdKeyName(string languageId, string keyName)
		{
			return await DbSet
				   .AsNoTracking()
				   .FirstOrDefaultAsync(x => (x.DBStatus != DBStatus.Excluded) && (x.LanguageId == languageId && x.KeyName.Trim().ToLower() == keyName.Trim().ToLower()));
		}

		public async Task<IEnumerable<Translation>> Get(bool onlyActives = false, bool showExcluded = false, string search = null, int? skip = null, int? take = null, string orderkey = null, string order = null)
		{
			HandlePagination(ref skip, ref take, ref orderkey, ref order);

			return await DbSet
				 .AsNoTracking()
				 .Where(x => (onlyActives ? x.DBStatus == DBStatus.Active : showExcluded || x.DBStatus != DBStatus.Excluded)
							&& (string.IsNullOrEmpty(search) || x.KeyName.Contains(search)))
				 .OrderByDescending(x => x.Created)
				 .Skip((int)skip)
				 .Take((int)take)
				 .ToListAsync();
		}

		public async Task<IEnumerable<Translation>> GetByLanguageId(string langId)
		{
			return await DbSet
				 .AsNoTracking()
				 .Where(x => (x.DBStatus != DBStatus.Excluded)
							&& (x.LanguageId == langId))
				 .ToListAsync();
		}

		public async Task<IEnumerable<IGrouping<string, Translation>>> GroupBySector(string langId)
		{
			var result = DbSet
				 .AsNoTracking()
				 .Include(x => x.Language)
				 .Where(x => x.LanguageId == langId)
				 .ToList()
				 .GroupBy(x => x.Sector);

			return await Task.FromResult(result);
		}

		public async Task<int> Count(bool onlyActives = false, bool showExcluded = false, string search = null)
		{
			return await DbSet
				   .AsNoTracking()
				   .CountAsync(x => (onlyActives ? x.DBStatus == DBStatus.Active : showExcluded || x.DBStatus != DBStatus.Excluded)
							   && (string.IsNullOrWhiteSpace(search) || x.KeyName.ToLower().Contains(search.ToLower())));
		}
	}
}