using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Infrastructure.Data.Repositories;

namespace ProjectBaseNetCore10.Infrastructure.Data.Repositories
{
	public class LanguageRepository : BaseRepository<Language>, ILanguageRepository
    {
        public LanguageRepository(ApplicationDbContext dbContext, IErrorService errorService) : base(dbContext, errorService)
        {
        }

        public async Task<Language> Get(string id)
        {
            return await DbSet
                   .AsNoTracking()
                   .FirstOrDefaultAsync(x => (x.DBStatus != DBStatus.Excluded) && (x.Id == id));
        }
        
        public async Task<Language> GetByCulture(string culture)
        {
            return await DbSet
                   .AsNoTracking()
                   .FirstOrDefaultAsync(x => (x.DBStatus != DBStatus.Excluded) && (x.Culture.Trim().ToLower() == culture.Trim().ToLower()));
        }

		public async Task<Language> GetNotByCultureSelected(string culture)
		{
			return await DbSet
				   .AsNoTracking()
				   .LastOrDefaultAsync(x => (x.DBStatus != DBStatus.Excluded) && (x.Culture.Trim().ToLower() != culture.Trim().ToLower()));
		}

		public async Task<IEnumerable<Language>> Get(bool onlyActives = false, bool showExcluded = false, string search = null, int? skip = null, int? take = null, string orderkey = null, string order = null)
        {
            HandlePagination(ref skip, ref take, ref orderkey, ref order);

            return await DbSet
                 .AsNoTracking()
                 .Include(x => x.Translations)
                 .Where(x => (onlyActives ? x.DBStatus == DBStatus.Active : showExcluded || x.DBStatus != DBStatus.Excluded)
                            && (string.IsNullOrEmpty(search) || x.Name.Contains(search)))
                 .OrderByDescending(x => x.Created)
                 .Skip((int)skip)
                 .Take((int)take)
                 .ToListAsync();
        }

        public async Task<int> Count(bool onlyActives = false, bool showExcluded = false, string search = null)
        {
            return await DbSet
                   .AsNoTracking()
                   .CountAsync(x => (onlyActives ? x.DBStatus == DBStatus.Active : showExcluded || x.DBStatus != DBStatus.Excluded)
                               && (string.IsNullOrWhiteSpace(search) || x.Name.ToLower().Contains(search.ToLower())));
        }
    }
}