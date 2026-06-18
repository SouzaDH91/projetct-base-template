using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Extensions;
using ProjectBaseNetCore10.Domain.Interfaces;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Domain.Models.AppSettings;
using ProjectBaseNetCore10.Service.Service.Base;
using ProjectBaseNetCore10.Service.Validations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using static ProjectBaseNetCore10.Domain.Interfaces.Services.IAuthService;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Service.Service
{
	public class AuthService : BaseService, IAuthService
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly SignInManager<ApplicationUser> _signInManager;
		private readonly IEmailService _emailService;

		public AuthService(IErrorService errorService, INotificationBroadcaster broadcaster, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IEmailService emailService) : base(errorService, broadcaster)
		{
			_userManager = userManager;
			_signInManager = signInManager;
			_emailService = emailService;
		}

		public async Task<AuthUserTokenResponse?> Register(ApplicationUser applicationUser, string password)
		{
			applicationUser.Created = DateTime.Now;
			applicationUser.LastUpdated = applicationUser.Created;

			if (!RunValidation(new ApplicationUserValidation(), applicationUser)) return null;

			IdentityResult result = await _userManager.CreateAsync(applicationUser, password);
			HandleErrors(applicationUser, result);
			if (!ValidOperation()) return null;

			/*result = await _userManager.AddToRoleAsync(applicationUser, role.ToString());
			HandleErrors(applicationUser, result);*/
			return !ValidOperation() ? null : await GenerateTokenAsync(applicationUser.Id);
		}

		public async Task<AuthUserTokenResponse> LoginAsync(string userName, string password)
		{
			ApplicationUser applicationUser = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == userName);
			if (applicationUser == null)
			{
				ErrorService.Add(new Error("Incorrect username or password!"));
				return null;
			}

			if (applicationUser.DBStatus == DBStatus.Inactive)
			{
				ErrorService.Add(new Error("Account blocked!"));
				return null;
			}

			Role[] roles = new Role[] { Role.SuperAdmin, Role.Administrator };
			IList<string> userRoles = await _userManager.GetRolesAsync(applicationUser);
			if (!userRoles.Any(x => roles.Any(y => y.ToString() == x)))
			{
				ErrorService.Add(new Error("You do not have permissions to access the application. Please contact the administrator!"));
				return null;
			}
			;

			SignInResult resultado = await _signInManager.PasswordSignInAsync(applicationUser, password, true, true);
			if (!resultado.Succeeded)
			{
				ErrorService.Add(new Error("Incorrect username or password!"));
				return null;
			}
			if (resultado.IsLockedOut)
			{
				ErrorService.Add(new Error("User temporarily blocked!"));
				return null;
			}
			if (resultado.IsNotAllowed)
			{
				ErrorService.Add(new Error("Unconfirmed email!"));
				return null;
			}

			try
			{
				applicationUser.LastLogin = DateTime.Now;
				await _userManager.UpdateAsync(applicationUser);
			}
			catch (Exception) { }

			return await GenerateTokenAsync(applicationUser.Id);
		}

		public async Task<AuthUserTokenResponse> GenerateTokenAsync(string applicationUserId)
		{
			ApplicationUser applicationUser = await _userManager.FindByIdAsync(applicationUserId);

			IList<Claim> claims = await _userManager.GetClaimsAsync(applicationUser);
			IList<string> roles = await _userManager.GetRolesAsync(applicationUser);

			claims.Add(new Claim("id", applicationUser.Id));
			claims.Add(new Claim("userName", applicationUser.UserName));
			claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
			claims.Add(new Claim(JwtRegisteredClaimNames.Nbf, DateTime.UtcNow.ToUnixEpochDateInSeconds().ToString()));
			claims.Add(new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToUnixEpochDateInSeconds().ToString(), ClaimValueTypes.Integer64));
			foreach (string role in roles)
			{
				claims.Add(new Claim(ClaimTypes.Role, role));
			}

			SymmetricSecurityKey authSigningKey = new(Encoding.UTF8.GetBytes(AppSettings.Jwt.Secret));
			JwtSecurityToken token = new(
					issuer: AppSettings.Jwt.Issuer,
					audience: AppSettings.Jwt.Audience,
					expires: DateTime.Now.AddMinutes(AppSettings.Jwt.TokenValidityInMinutes),
					claims: claims,
					signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
				);
			string refreshToken = GenerateRefreshToken();

			applicationUser.RefreshToken = refreshToken;
			applicationUser.RefreshTokenExpiryTime = DateTime.Now.AddMinutes(AppSettings.Jwt.RefreshTokenValidityInMinutes);

			await _userManager.UpdateAsync(applicationUser);

			return new AuthUserTokenResponse(applicationUser, new JwtSecurityTokenHandler().WriteToken(token), refreshToken, token.ValidTo);
		}

		public async Task<AuthUserTokenResponse> GenerateRefreshTokenAsync(string accessToken, string refreshToken)
		{
			ClaimsPrincipal principal = GetPrincipalFromExpiredToken(accessToken);
			if (principal == null)
			{
				ErrorService.Add(new Error("Invalid access token/refresh token"));
				return null;
			}

			Claim claim = ((ClaimsIdentity)principal.Identity).Claims.FirstOrDefault(x => x.Type == "id");
			ApplicationUser applicationUser = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == claim.Value);

			if (applicationUser == null || applicationUser.RefreshToken != refreshToken || applicationUser.RefreshTokenExpiryTime <= DateTime.Now)
			{
				ErrorService.Add(new Error("Invalid access token/refresh token"));
				return null;
			}

			return await GenerateTokenAsync(applicationUser.Id);
		}

		public async Task RevokeRefreshTokenAsync(string applicationUserId)
		{
			ApplicationUser applicationUser = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == applicationUserId);
			applicationUser.RefreshToken = null;
			applicationUser.RefreshTokenExpiryTime = DateTime.MinValue;

			IdentityResult result = await _userManager.UpdateAsync(applicationUser);
			HandleErrors(applicationUser, result);
		}

		public async Task CodeChangePasswordAsync(string email)
		{
			ApplicationUser user = await _userManager.Users.FirstOrDefaultAsync(x => x.Email == email);
			if (user == null)
			{
				ErrorService.Add(new Error("User not found"));
				return;
			}

			user.CodeChangePassword = new Random().Next(000000, 999999).ToString("D6");
			user.DateExpireCode = DateTime.Now.AddHours(1);

			IdentityResult result = await _userManager.UpdateAsync(user);
			HandleErrors(user, result);
			if (!ValidOperation()) return;

			await _emailService.CodeChangePassword(user.Email, user.CodeChangePassword);
		}

		public async Task ResendCodeAsync(string email)
		{
			ApplicationUser user = await _userManager.Users.FirstOrDefaultAsync(x => x.Email == email);
			if (user == null)
			{
				ErrorService.Add(new Error("User not found"));
				return;
			}

			if (DateTime.Now <= user.DateExpireCode)
			{
				await _emailService.CodeChangePassword(user.Email, user.CodeChangePassword);
				return;
			}

			if (DateTime.Now > user.DateExpireCode)
			{
				user.CodeChangePassword = null;
				user.DateExpireCode = null;

				user.CodeChangePassword = new Random().Next(000000, 999999).ToString("D6");
				user.DateExpireCode = DateTime.Now.AddHours(1);
				await _userManager.UpdateAsync(user);
				await _emailService.CodeChangePassword(user.Email, user.CodeChangePassword);
				return;
			}
		}

		public async Task CheckCodeChangePasswordAsync(string email, string code)
		{
			ApplicationUser user = await _userManager.Users.FirstOrDefaultAsync(x => x.Email == email);
			if (user == null)
			{
				ErrorService.Add(new Error("User not found"));
				return;
			}

			if (user.CodeChangePassword != code || DateTime.Now > user.DateExpireCode)
			{
				ErrorService.Add(new Error("Invalid or expired code"));
				return;
			}
		}

		public async Task ResetPasswordAsync(string code, string email)
		{
			ApplicationUser user = await _userManager.Users.FirstOrDefaultAsync(x => x.Email == email);
			if (user == null)
			{
				ErrorService.Add(new Error("User not found"));
				return;
			}

			if (user.CodeChangePassword != code)
			{
				ErrorService.Add(new Error("Invalid or expired code"));
				return;
			}

			var password = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 8);

			IdentityResult result = await _userManager.ResetPasswordAsync(user, await _userManager.GeneratePasswordResetTokenAsync(user), password);
			HandleErrors(user, result);
			if (!ValidOperation()) return;

			user.CodeChangePassword = null;
			user.DateExpireCode = null;

			result = await _userManager.UpdateAsync(user);
			HandleErrors(user, result);
			if (!ValidOperation()) return;

			await _emailService.SendEmailAsync(
					"No reply - Project Base - Reset password"
					, $"Hello, Welcome to Project Base!<br/><p><strong>This is new password: {password}</strong></p><br/><br/><p style='color: red'>Please, no reply this message.</p>"
					, new List<string> { user.Email }
					, null
					, null
					, null
					, true);
		}

		public void Dispose()
		{
			_userManager.Dispose();
		}

		#region Private Methods
		private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
		{
			TokenValidationParameters tokenValidationParameters = new()
			{
				ValidateAudience = false,
				ValidateIssuer = false,
				ValidateIssuerSigningKey = true,
				IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(AppSettings.Jwt.Secret)),
				ValidateLifetime = false
			};

			JwtSecurityTokenHandler tokenHandler = new();

			ClaimsPrincipal principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

			if (securityToken is not JwtSecurityToken jwtSecurityToken || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
			{
				ErrorService.Add(new Error("Invalid access token"));
				return null;
			}

			return principal;
		}

		private string GenerateRefreshToken()
		{
			byte[] randomNumber = new byte[64];
			using RandomNumberGenerator rng = RandomNumberGenerator.Create();
			rng.GetBytes(randomNumber);
			return Convert.ToBase64String(randomNumber);
		}
		#endregion
	}
}
