using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Presentation.App.Extensions;
using ProjectBaseNetCore10.Presentation.App.ViewModels;
using System.Text;
using X.PagedList.Extensions;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Presentation.App.Controllers
{
	[Route("administrators")]
	public class AdministratorController : BaseController
	{
		private readonly IApplicationUserService _service;
		private readonly RoleManager<ApplicationRole> _roleManager;

		public AdministratorController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService, ILanguageRepository languageRepository, ITranslationRepository translationRepository, IApplicationUserService service, RoleManager<ApplicationRole> roleManager) : base(mapper, userManager, errorService, languageRepository, translationRepository)
		{
			_service = service;
			_roleManager = roleManager;
		}

		[HttpGet]
		[Permission("List_Admin")]
		public async Task<IActionResult> Index(int? page, int itemsByPage = 10, string search = null)
		{
			int pageNumber = page ?? 1;

			var rolesAdmin = await _roleManager.Roles.Where(x => x.Name.Contains(Role.SuperAdmin.ToString()) || x.Name.Contains(Role.Admin.ToString())).ToListAsync();
			List<string> rolesIdAdmin = new List<string>();

			foreach (var item in rolesAdmin)
			{
				rolesIdAdmin.Add(item.Id);
			}

			List<ApplicationUser> users = await UserManager.Users
				.AsNoTracking()
				.Where(x => x.DBStatus != DBStatus.Excluded)
				.ToListAsync();

			users = users.Where(x => rolesIdAdmin.Contains(x.RoleId)
									&& (string.IsNullOrEmpty(search) || x.Name.Contains(search))).ToList();

			var mapped = Mapper.Map<IEnumerable<ApplicationUserViewModel>>(users);

			return View(mapped.ToPagedList(pageNumber, itemsByPage));
		}

		[HttpGet("create")]
		[Permission("Create_Admin")]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost("create")]
		[Permission("Create_Admin")]
		public async Task<IActionResult> Create(ApplicationUserViewModel viewModel)
		{
			try
			{
				if (!ModelState.IsValid) return View(viewModel);

				var role = await _roleManager.FindByNameAsync(Role.Admin.ToString());

				ApplicationUser user = new()
				{
					RoleId = role.Id,
					Name = viewModel.Name,
					UserName = viewModel.UserName.ToLower(),
					NormalizedUserName = viewModel.UserName.ToUpper(),
					Email = viewModel.Email.ToLower(),
					NormalizedEmail = viewModel.Email.ToUpper(),
					EmailConfirmed = true,
					//PhoneNumberConfirmed = true,
				};

				await _service.InsertAsync(user, viewModel.Password, role.Name, viewModel.SelectAvatar);
				if (!ValidOperation()) return View(viewModel);

				return RedirectToAction(nameof(Index));
			}
			catch (Exception ex)
			{
				_errorService.Add(new Error(ex.Message));
				return View(viewModel);
			}
		}

		[HttpGet("edit/{id:guid}")]
		[Permission("Update_Admin")]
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
		[Permission("Update_Admin")]
		public async Task<IActionResult> Edit(string id, ApplicationUserViewModel viewModel)
		{
			try
			{
				if (!ModelState.IsValid) return View(viewModel);

				ApplicationUser user = await UserManager.FindByIdAsync(id);
				user.Name = viewModel.Name;
				user.UserName = viewModel.UserName.ToLower();
				user.NormalizedUserName = viewModel.UserName.ToUpper();
				user.Email = viewModel.Email.ToLower();
				user.NormalizedEmail = viewModel.Email.ToUpper();
				user.EmailConfirmed = true;
				//user.PhoneNumber = usuarioViewModel.Telefone.RemoverMascaraTelefone();
				user.PhoneNumberConfirmed = true;

				await _service.UpdateAsync(user, viewModel.Password, viewModel.SelectAvatar);
				if (!ValidOperation()) return View(viewModel);

				return RedirectToAction(nameof(Index));
			}
			catch (Exception ex)
			{
				_errorService.Add(new Error(ex.Message));
				return View(viewModel);
			}
		}

		[HttpPost("update-status")]
		[Permission("UpdateStatus_Admin")]
		public async Task<IActionResult> UpdateStatus(string id)
		{
			await _service.UpdateStatus(id);
			if (!ValidOperation()) 
			{ 
				return BadRequest();
			}

			return Ok(new
			{
				Success = true,
				Message = "Status successfully updated!"
			});
		}

		[HttpPost("delete")]
		[Permission("Delete_Admin")]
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

		[HttpPost("reset-password")]
		[Permission("ResetPassword_Admin")]
		public async Task<IActionResult> ResetPassword(string id)
		{
			ApplicationUser user = await UserManager.Users
				.FirstOrDefaultAsync(x => x.Id == id);

			await _service.ResetPasswordAsync(user.Id);
			if (!ValidOperation())
			{
				return BadRequest(new { Success = false });
			}

			return Ok(new
			{
				Success = true,
				Message = $"A new password has been generated and sent to the email address {user.Email}."
			});
		}
	}
}
