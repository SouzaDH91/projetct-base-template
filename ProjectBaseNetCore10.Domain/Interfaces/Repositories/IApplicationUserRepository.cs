using ProjectBaseNetCore10.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectBaseNetCore10.Domain.Interfaces.Repositories
{
    public interface IApplicationUserRepository : IDisposable
    {
        Task<int> Count(bool onlyActives = false, bool showExcluded = false, string search = null);
        Task<ApplicationUser> Get(string id);
        Task<IEnumerable<ApplicationUser>> Get(bool onlyActives = false, bool showExcluded = false, string search = null, int? skip = null, int? take = null, string orderkey = null, string order = null);
    }
}
