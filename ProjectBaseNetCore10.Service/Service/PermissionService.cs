using Microsoft.AspNetCore.Identity;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Service.Service.Base;

namespace ProjectBaseNetCore10.Service.Service
{
	public class PermissionService : BaseService, IPermissionService
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly RoleManager<ApplicationRole> _roleManager;

		public PermissionService(IErrorService errorService, INotificationBroadcaster broadcaster, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager) : base(errorService, broadcaster)
		{
			_userManager = userManager;
			_roleManager = roleManager;
		}

		public async Task<bool> HasPermissionMenuAsync(string userId, string permission)
		{
			var user = await _userManager.FindByIdAsync(userId);
			if (user == null) return false;

			var claims = await _userManager.GetClaimsAsync(user);
			if (claims.Any(c => c.Type == "Permission" && c.Value == permission))
				return true;

			var roles = await _userManager.GetRolesAsync(user);
			foreach (var roleName in roles)
			{
				var role = await _roleManager.FindByNameAsync(roleName);
				var roleClaims = await _roleManager.GetClaimsAsync(role);
				if (roleClaims.Any(c => c.Type == "Permission" && c.Value == permission))
					return true;
			}

			return false;
		}

		public async Task<bool> HasPermissionAsync(string userId, string[] requiredPermissions)
		{
			var user = await _userManager.FindByIdAsync(userId);
			if (user == null)
			{
				ErrorService.Add(new Error("User not found"));
				return false;
			}

			/*var claims = await _userManager.GetClaimsAsync(user);
			if (claims.Any(c => c.Type == "Permission" && c.Value == permission))
				return true;*/

			var roles = await _userManager.GetRolesAsync(user);
			foreach (var roleName in roles)
			{
				var role = await _roleManager.FindByNameAsync(roleName);
				if (role == null)
					return false;

				var roleClaims = await _roleManager.GetClaimsAsync(role);
				if (requiredPermissions.Any(rp => roleClaims.Any(rc => rc.Type == "Permission" && rc.Value == rp)))
					return true;
			}

			return false;
		}

		public async Task<List<string>> GetAllPermissionsAsync(ApplicationUser user)
		{
			var usr = await _userManager.FindByIdAsync(user.Id);

			if (user == null)
			{
				ErrorService.Add(new Error("User not found!"));
				return null;
			}

			var claims = await _userManager.GetClaimsAsync(usr);

			var permissions = new List<string>();

			if (claims.Any())
			{
				foreach (var item in claims)
				{
					if (item.Type == "Permission")
					{
						permissions.Add(item.Value);
					}
				}
			}

			return permissions.OrderBy(p => p).ToList();
		}

		public void Dispose()
		{
			_userManager.Dispose();
		}
	}
}
