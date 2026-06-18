namespace ProjectBaseNetCore10.Domain.Interfaces.Services
{
	public interface IPermissionService : IDisposable
	{
		Task<bool> HasPermissionAsync(string userId, string[] requiredPermissions);
	}
}