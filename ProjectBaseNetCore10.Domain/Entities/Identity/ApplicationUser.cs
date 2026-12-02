using Microsoft.AspNetCore.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Entities;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Domain.Entities.Identity
{
	public class ApplicationUser : IdentityUser, IEntity
	{
		public string RoleId { get; set; }
		public string Name { get; set; }
		public string Avatar { get; set; }
		public string Document { get; set; }
		public DateTime? LastLogin { get; set; }
		public string RefreshToken { get; set; }
		public DateTime RefreshTokenExpiryTime { get; set; }
		public DBStatus DBStatus { get; set; }
		public DateTime Created { get; set; }
		public DateTime? LastUpdated { get; set; }
		public bool IsProtected { get; set; }

		public string CodeChangePassword { get; set; }
		public DateTime? DateExpireCode { get; set; }

		public ApplicationRole Role { get; set; }
		public IEnumerable<Notification> Notifications { get; set; }

		public ApplicationUser()
		{
			Id = Guid.NewGuid().ToString();
			DBStatus = DBStatus.Active;
			IsProtected = false;
		}

		public ApplicationUser(string name, string email, ApplicationRole role, bool isProtected)
		{
			Name = name;
			Email = email;
			Role = role;
			IsProtected = isProtected;
		}
	}
}
