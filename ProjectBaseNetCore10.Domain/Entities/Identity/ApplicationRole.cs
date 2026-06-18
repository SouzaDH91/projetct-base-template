using ProjectBaseNetCore10.Domain.Interfaces.Entities;
using Microsoft.AspNetCore.Identity;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Domain.Entities.Identity
{
	public class ApplicationRole : IdentityRole, IEntity
	{
		public DBStatus DBStatus { get; set; }
		public DateTime Created { get; set; }
		public DateTime? LastUpdated { get; set; }

		/** Relations **/
		public IEnumerable<ApplicationUser> Users { get; set; }

		public ApplicationRole()
		{
			Id = Guid.NewGuid().ToString();
			DBStatus = DBStatus.Active;
		}
	}
}
