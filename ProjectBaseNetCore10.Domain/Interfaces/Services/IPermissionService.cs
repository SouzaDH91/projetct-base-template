namespace ProjectBaseNetCore10.Domain.Interfaces.Services
{
	public interface IPermissionService : IDisposable
	{
		Task<bool> HasPermissionAsync(string userId, string[] requiredPermissions);
		Task<bool> HasPermissionMenuAsync(string userId, string permission);
	}
}