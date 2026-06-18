using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Models;
using static ProjectBaseNetCore10.Domain.Interfaces.Services.IApplicationUserService;

namespace ProjectBaseNetCore10.Domain.Interfaces.Services
{
	public interface IAuthService : IDisposable
	{
		public record AuthUserTokenResponse(ApplicationUser applicationUser, string AccessToken, string RefreshToken, DateTime ValidTo);
		Task<AuthUserTokenResponse> LoginAsync(string userName, string password);
		Task<AuthUserTokenResponse> GenerateTokenAsync(string applicationUserId);
		Task<AuthUserTokenResponse> GenerateRefreshTokenAsync(string accessToken, string refreshToken);
		Task RevokeRefreshTokenAsync(string applicationUserId);
		Task<AuthUserTokenResponse> Register(ApplicationUser applicationUser, string password);
		Task CodeChangePasswordAsync(string email);
		Task CheckCodeChangePasswordAsync(string email, string code);
		Task ResetPasswordAsync(string code, string email);
		Task ResendCodeAsync(string email);
	}
}
