using Microsoft.AspNetCore.Http;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Domain.Interfaces.Services
{
	public interface IApplicationUserService : IDisposable
	{
		Task InsertAsync(ApplicationUser applicationUser, string password, string role, IFormFile image = null);
		Task UpdateAsync(ApplicationUser user, string password = null, IFormFile formFile = null);
		Task UpdatePasswordAsync(ApplicationUser applicationUser, string password);
		Task UpdateRoleAsync(ApplicationUser applicationUser, string roleId);
		//Task UpdateClaimsAsync(ApplicationUser applicationUser, ClaimType claimType, List<ClaimValue> claimsValue);
		Task DeleteAsync(string id);
		Task UpdateStatus(string id);
		Task ResetPasswordAsync(string id);
	}
}
