using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Entities.Base;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Extensions;
using ProjectBaseNetCore10.Domain.Interfaces;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Domain.Models.AppSettings;
using ProjectBaseNetCore10.Service.Service.Base;
using ProjectBaseNetCore10.Service.Validations;
using System.Security.Claims;
using System.Transactions;
using static ProjectBaseNetCore10.Domain.Extensions.UploadExtension;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Service.Service
{
	public class ApplicationUserService : BaseService, IApplicationUserService
	{
		private readonly JwtSettings _jwtSettings;
		private readonly SignInManager<ApplicationUser> _signInManager;
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly RoleManager<ApplicationRole> _roleManager;
		private readonly string _defaultPath = "/uploads/users/{0}";
		private readonly IEmailService _emailService;
		private readonly INotificationService _notificationService;

		public ApplicationUserService(IOptions<AppSettings> appSettings, IErrorService errorService, INotificationBroadcaster broadcaster, SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, IEmailService emailService, INotificationService notificationService) : base(errorService, broadcaster)
		{
			_jwtSettings = AppSettings.Jwt;
			_signInManager = signInManager;
			_userManager = userManager;
			_roleManager = roleManager;
			_emailService = emailService;
			_notificationService = notificationService;
		}

		public async Task InsertAsync(ApplicationUser applicationUser, string password, string role, IFormFile image = null)
		{
			using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
			{
				try
				{
					applicationUser.Created = DateTime.Now;
					applicationUser.LastUpdated = applicationUser.Created;

					if (image != null)
					{
						applicationUser.Avatar = string.Format(_defaultPath, $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}");
						Response imageResult = await image.Upload(Path.GetDirectoryName(applicationUser.Avatar), Path.GetFileName(applicationUser.Avatar), 200, 200);
						if (!imageResult.Success)
						{
							ErrorService.Add(new Error(imageResult.Error));
							return;
						}
					}

					if (!RunValidation(new ApplicationUserValidation(), applicationUser)) return;

					IdentityResult result = await _userManager.CreateAsync(applicationUser, password);
					HandleErrors(applicationUser, result);
					if (!ValidOperation()) return;

					result = await _userManager.AddToRoleAsync(applicationUser, role);
					HandleErrors(applicationUser, result);
					if (!ValidOperation()) return;

					scope.Complete();

					await _emailService.SendEmailAsync(
						subject: $"No reply - {AppSettings.ProjectName} - Welcome",
						body: $"Hello, Welcome to {AppSettings.ProjectName}!<br/><p><strong>Here is your password: {password}</strong></p><br/><br/><p style='color: red'>Please do not reply to this message.</p><br/><br/><p>Regards,<br/>{AppSettings.ProjectName}</p>",
						to: new List<string> { applicationUser.Email },
						isBodyHtml: true
					);
				}
				catch (Exception ex)
				{
					scope.Dispose();
					ErrorService.Add(new Error(ex.Message));
					return;
				}
			}
		}

		public async Task UpdateAsync(ApplicationUser applicationUser, string password = null, IFormFile formFile = null)
		{
			using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
			{
				try
				{
					applicationUser.LastUpdated = DateTime.Now;

					string oldPath = applicationUser.Avatar;
					if (formFile != null)
					{
						applicationUser.Avatar = string.Format(_defaultPath, $"{Guid.NewGuid()}.{Path.GetExtension(formFile.FileName)}");
						Response res = await formFile.Upload(Path.GetDirectoryName(applicationUser.Avatar), Path.GetFileName(applicationUser.Avatar), 200, 200);
						if (!res.Success)
						{
							ErrorService.Add(new Error(res.Error));
							return;
						}
					}

					if (!RunValidation(new ApplicationUserValidation(), applicationUser))
					{
						PathDelete(applicationUser.Avatar);
						return;
					}
					;

					IdentityResult result = await _userManager.UpdateAsync(applicationUser);
					HandleErrors(applicationUser, result);
					if (!ValidOperation())
					{
						PathDelete(applicationUser.Avatar);
						return;
					}
					else
					{
						if (formFile != null && oldPath != null)
						{
							PathDelete(oldPath);
						}
					}

					if (!string.IsNullOrWhiteSpace(password))
					{
						await UpdatePasswordAsync(applicationUser, password);
						if (!ValidOperation()) return;
					}

					result = await _userManager.SetUserNameAsync(applicationUser, applicationUser.UserName);
					HandleErrors(applicationUser, result);
					if (!ValidOperation()) return;

					result = await _userManager.SetEmailAsync(applicationUser, applicationUser.Email);
					HandleErrors(applicationUser, result);
					if (!ValidOperation()) return;

					/*result = await _userManager.SetPhoneNumberAsync(applicationUser, applicationUser.PhoneNumber);
					HandleErrors(applicationUser, result);
					if (!ValidOperation()) return;*/

					switch (applicationUser.DBStatus)
					{
						case DBStatus.Active:
							result = await _userManager.SetLockoutEndDateAsync(applicationUser, DateTimeOffset.MinValue);
							HandleErrors(applicationUser, result);
							if (!ValidOperation()) return;
							break;

						case DBStatus.Inactive:
						case DBStatus.Excluded:
							result = await _userManager.SetLockoutEndDateAsync(applicationUser, DateTimeOffset.MaxValue);
							HandleErrors(applicationUser, result);
							if (!ValidOperation()) return;
							break;
					}

					scope.Complete();
				}
				catch (Exception ex)
				{
					scope.Dispose();
					ErrorService.Add(new Error(ex.Message));
					return;
				}
			}
		}

		public async Task UpdateStatus(string id)
		{
			using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
			{
				try
				{
					ApplicationUser entity = await _userManager.FindByIdAsync(id);

					if (entity == null)
					{
						ErrorService.Add(new Error("User not found"));
						return;
					}

					if (entity.DBStatus == DBStatus.Active)
					{
						entity.DBStatus = DBStatus.Inactive;
					}
					else
					{
						entity.DBStatus = DBStatus.Active;
					}

					await _userManager.UpdateAsync(entity);

					scope.Complete();
				}
				catch (Exception ex)
				{
					scope.Dispose();
					ErrorService.Add(new Error(ex.Message));
					return;
				}
			}
		}

		public async Task UpdatePasswordAsync(ApplicationUser applicationUser, string password)
		{
			string code = await _userManager.GeneratePasswordResetTokenAsync(applicationUser);
			IdentityResult result = await _userManager.ResetPasswordAsync(applicationUser, code, password);
			HandleErrors(applicationUser, result);
		}

		public async Task ResetPasswordAsync(string id)
		{
			ApplicationUser user = await _userManager.FindByIdAsync(id);
			if (user == null)
			{
				ErrorService.Add(new Error("User not found"));
				return;
			}

			var password = StringExtension.GenerateStrongPassword();

			IdentityResult result = await _userManager.ResetPasswordAsync(user, await _userManager.GeneratePasswordResetTokenAsync(user), password);
			HandleErrors(user, result);
			if (!ValidOperation()) return;

			var notification = new Notification
			{
				UserId = user.Id,
				Title = "Reset Password",
				Message = "Your password has been reset and sent to your email address.",
				Created = DateTime.Now,
				Type = "Info",
			};

			await _notificationService.InsertAsync(notification);
			if (!ValidOperation()) return;

			await SendNotificationAsync(entity: notification, userId: user.Id);

			await _emailService.SendEmailAsync(
					subject: "No reply - Project Base - Reset password", 
					body: $"Hello, {user.Name}<br/><p><strong>This is new password: {password}</strong></p><br/><br/><p style='color: red'>Please, no reply this message.</p>", 
					to: new List<string> { user.Email }, 
					isBodyHtml: true);
		}

		public async Task UpdateRoleAsync(ApplicationUser applicationUser, string roleId)
		{
			var role = await _roleManager.FindByIdAsync(roleId);

			if (role == null)
			{
				ErrorService.Add(new Error("Role not found"));
				return;
			}

			IdentityResult result = await _userManager.RemoveFromRolesAsync(applicationUser, await _userManager.GetRolesAsync(applicationUser));
			HandleErrors(applicationUser, result);
			if (!ValidOperation()) return;

			result = await _userManager.AddToRoleAsync(applicationUser, role.Name);
			HandleErrors(applicationUser, result);
			if (!ValidOperation()) return;
		}

		/*public async Task UpdateClaimsAsync(ApplicationUser applicationUser, ClaimType claimType, List<ClaimValue> claimsValue)
		{
			IList<Claim> claims = await _userManager.GetClaimsAsync(applicationUser);

			IdentityResult result = await _userManager.RemoveClaimsAsync(applicationUser, claims.Where(x => x.Type == claimType.ToString()));
			HandleErrors(applicationUser, result);
			if (!ValidOperation()) return;

			if (claimsValue.Any())
			{
				result = await _userManager.AddClaimsAsync(applicationUser, claimsValue.Select(x => new Claim(claimType.ToString(), x.ToString())));
				HandleErrors(applicationUser, result);
				if (!ValidOperation()) return;
			}
		}*/

		public virtual async Task DeleteAsync(string id)
		{
			ApplicationUser applicationUser = await _userManager.FindByIdAsync(id.ToString());
			if (applicationUser == null)
			{
				ErrorService.Add(new Error("Not found!"));
				return;
			}

			var prex = Guid.NewGuid().ToString().Substring(0, 4);

			applicationUser.DBStatus = DBStatus.Excluded;
			applicationUser.UserName = $"exc_{prex}_" + applicationUser.UserName;
			applicationUser.NormalizedUserName = $"exc_{prex}_" + applicationUser.NormalizedUserName;
			applicationUser.Email = $"exc_{prex}_" + applicationUser.Email;
			applicationUser.NormalizedEmail = $"exc_{prex}_" + applicationUser.NormalizedEmail;

			IdentityResult result = await _userManager.UpdateAsync(applicationUser);
			HandleErrors(applicationUser, result);
			if (!ValidOperation()) return;

			await _userManager.SetLockoutEndDateAsync(applicationUser, DateTimeOffset.MaxValue);
			HandleErrors(applicationUser, result);
			if (!ValidOperation()) return;
		}

		public void Dispose()
		{
			_userManager.Dispose();
		}
	}
}
