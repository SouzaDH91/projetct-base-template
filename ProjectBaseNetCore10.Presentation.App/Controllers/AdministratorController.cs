using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Presentation.App.Extensions;
using ProjectBaseNetCore10.Presentation.App.ViewModels;
using System.Security.Claims;
using System.Text;
using X.PagedList.Extensions;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Presentation.App.Controllers
{
	[Route("administrators")]
	public class AdministratorController : BaseController
	{
		public AdministratorController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService, ILanguageRepository languageRepository, ITranslationRepository translationRepository) : base(mapper, userManager, errorService, languageRepository, translationRepository)
		{
		}

		[HttpGet]
		public async Task<IActionResult> Index(int? page, int itemsByPage = 10, string search = null)
		{
			int pageNumber = page ?? 1;

			List<string> rolesIdAdmin = new List<string>() { "E24DC9E5-8861-4D3B-954F-29197DD555C3", "97b37423-7c08-4720-b056-46938305637c" };

			List<ApplicationUser> users = await UserManager.Users
				.AsNoTracking()
				.Where(x => x.DBStatus == DBStatus.Active
							&& (string.IsNullOrEmpty(search) || x.Name.Contains(search)))
				.ToListAsync();

			users = users.Where(x => rolesIdAdmin.Contains(x.RoleId)).ToList();

			var mapped = Mapper.Map<IEnumerable<ApplicationUserViewModel>>(users);

			return View(mapped.ToPagedList(pageNumber, itemsByPage));
		}

		[HttpGet("create")]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost("create")]
		public async Task<IActionResult> Create(ApplicationUserViewModel viewModel)
		{
			try
			{
				ModelState.Remove("SelectProfile");
				if (!ModelState.IsValid) return View(viewModel);

				/*if ((await UserManager.GetClaimsAsync(await GetUser())).Any(x => x.Type != $"{ClaimType.SuperAdmin}"))
				{
					errorService.Add(new Error("Only the super admin is authorized to create an administrator."));
					return View(viewModel);
				}*/

				ApplicationUser user = new()
				{
					Name = viewModel.Name,
					UserName = viewModel.UserName.ToLower(),
					NormalizedUserName = viewModel.UserName.ToUpper(),
					Email = viewModel.Email.ToLower(),
					NormalizedEmail = viewModel.Email.ToUpper(),
					EmailConfirmed = true,
					//PhoneNumberConfirmed = true,
				};

				IdentityResult result = await UserManager.CreateAsync(user, viewModel.Password);
				if (result.Succeeded)
				{
					//await UserManager.AddClaimAsync(user, new Claim($"{ClaimType.Administrator}", $"'{ClaimValue.C}','{ClaimValue.R}','{ClaimValue.U}','{ClaimValue.D}'"));
				}
				else
				{
					foreach (IdentityError error in result.Errors)
					{
						errorService.Add(new Error(error.Description));
					}

					return View(viewModel);
				}

				return RedirectToAction(nameof(Index));
			}
			catch (Exception ex)
			{
				errorService.Add(new Error(ex.Message));
				return View(viewModel);
			}
		}

		[HttpGet("edit/{id:guid}")]
		public async Task<IActionResult> Edit(string id)
		{
			ApplicationUser user = await UserManager.Users
				.FirstOrDefaultAsync(x => x.Id == id);

			if (user == null)
			{
				return NotFound();
			}

			ApplicationUserViewModel viewModel = Mapper.Map<ApplicationUserViewModel>(user);

			return View(viewModel);
		}

		[HttpPost("edit/{id:guid}")]
		public async Task<IActionResult> Edit(string id, ApplicationUserViewModel viewModel)
		{
			try
			{
				ModelState.Remove("SelectProfile");
				if (!ModelState.IsValid) return View(viewModel);

				/*if ((await UserManager.GetClaimsAsync(await GetUser())).Any(x => x.Type != $"{ClaimType.SuperAdmin}"))
				{
					errorService.Add(new Error("Only the super admin is authorized to create an administrator"));
					return View(viewModel);
				}*/

				ApplicationUser user = await UserManager.FindByIdAsync(id);
				user.Name = viewModel.Name;
				user.UserName = viewModel.UserName.ToLower();
				user.NormalizedUserName = viewModel.UserName.ToUpper();
				user.Email = viewModel.Email.ToLower();
				user.NormalizedEmail = viewModel.Email.ToUpper();
				user.EmailConfirmed = true;
				//user.PhoneNumber = usuarioViewModel.Telefone.RemoverMascaraTelefone();
				user.PhoneNumberConfirmed = true;

				if (!ValidOperation()) return View(viewModel);

				IdentityResult result = await UserManager.UpdateAsync(user);
				if (result.Succeeded)
				{
					IList<Claim> claims = await UserManager.GetClaimsAsync(user);
					await UserManager.RemoveClaimsAsync(user, claims);
					IList<string> roles = await UserManager.GetRolesAsync(user);
					await UserManager.RemoveFromRolesAsync(user, roles);

					//await UserManager.AddClaimAsync(user, new Claim($"{ClaimType.Administrator}", $"'{ClaimValue.C}','{ClaimValue.R}','{ClaimValue.U}','{ClaimValue.D}'"));
				}
				else
				{
					foreach (IdentityError error in result.Errors)
					{
						errorService.Add(new Error(error.Description));
					}

					return View(viewModel);
				}

				return RedirectToAction(nameof(Index));
			}
			catch (Exception ex)
			{
				errorService.Add(new Error(ex.Message));
				return View(viewModel);
			}
		}

		[HttpPost("delete")]
		public async Task<IActionResult> Delete(string id)
		{
			ApplicationUser user = await UserManager.FindByIdAsync(id);

			if (user == null)
			{
				TempData["FeedbackError"] = "User not found";
			}
			else
			{
				IdentityResult result = await UserManager.DeleteAsync(user);
				if (!result.Succeeded)
				{
					StringBuilder message = new();
					foreach (IdentityError error in result.Errors)
					{
						message.Append($"• {error.Description}");
						message.Append("<br />");
					}

					TempData["FeedbackError"] = message.ToString();
				}
			}

			return RedirectToAction(nameof(Index));
		}
	}
}
