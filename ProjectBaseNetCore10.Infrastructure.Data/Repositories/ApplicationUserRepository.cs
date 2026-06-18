using Microsoft.EntityFrameworkCore;
using ProjectBaseNetCore10.Domain.Entities.Base;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Infrastructure.Data.Context;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Infrastructure.Data.Repositories
{
    public class ApplicationUserRepository : IApplicationUserRepository
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly DbSet<ApplicationUser> _dbSet;

        public ApplicationUserRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = dbContext.Set<ApplicationUser>();
        }

        public async Task<ApplicationUser> Get(string id)
        {
            return await _dbSet
                    .AsTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<ApplicationUser>> Get(bool onlyActives = false, bool showExcluded = false, string search = null, int? skip = null, int? take = null, string orderkey = null, string order = null)
        {
            HandlePagination<ApplicationUser>(ref skip, ref take, ref orderkey, ref order);

            return await _dbSet
                 .AsNoTracking()
                 .Where(x => (onlyActives ? x.DBStatus == DBStatus.Active : showExcluded || x.DBStatus != DBStatus.Excluded))
                 .ToListAsync();
        }


        public async Task<int> Count(bool onlyActives = false, bool showExcluded = false, string search = null)
        {
            return await _dbSet
                   .AsNoTracking()
                   .CountAsync(x => (onlyActives ? x.DBStatus == DBStatus.Active : showExcluded || x.DBStatus != DBStatus.Excluded)
                               && (
                                       string.IsNullOrWhiteSpace(search)
                                       || x.Name.ToLower().Contains(search.ToLower())
                                   )
                               );
        }

        public void Dispose()
        {
            _dbContext?.Dispose();
        }

        #region protected

        private static void HandlePagination<T>(ref int? skip, ref int? take, ref string orderkey, ref string order)
        {
            skip ??= 0;
            take ??= 100;
            order = string.IsNullOrWhiteSpace(order) || (order != "asc" && order != "desc") ? "asc" : "desc";

            if (orderkey != null)
            {
                string name = orderkey;
                System.Reflection.PropertyInfo property = typeof(T).GetProperties().FirstOrDefault(x => x.Name.ToLower() == name.ToLower());
                orderkey = property == null ? nameof(Entity.Created) : property.Name;
            }
            else
            {
                orderkey = nameof(Entity.Created);
            }
        }

        #endregion protected
    }
}