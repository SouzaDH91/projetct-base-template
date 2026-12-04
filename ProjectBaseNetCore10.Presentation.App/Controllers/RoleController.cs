using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Extensions;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Domain.Models.DTO.PermissionDTO;
using ProjectBaseNetCore10.Presentation.App.ViewModels;
using System.Security.Claims;
using System.Text;
using X.PagedList.Extensions;

namespace ProjectBaseNetCore10.Presentation.App.Controllers
{
	[Route("roles")]
	public class RoleController : BaseController
	{
		private readonly RoleManager<ApplicationRole> _roleManager;

		public RoleController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService, ILanguageRepository languageRepository, ITranslationRepository translationRepository, RoleManager<ApplicationRole> roleManager) : base(mapper, userManager, errorService, languageRepository, translationRepository)
		{
			_roleManager = roleManager;
		}

		[HttpGet]
		[Extensions.Permission("List_Role")]
		public async Task<IActionResult> Index(int? page, int itemsByPage = 10, string search = null)
		{
			int pageNumber = page ?? 1;

			var roles = await _roleManager.Roles
				.AsNoTracking()
				.Include(x => x.Users)
				.Where(x => string.IsNullOrEmpty(search) || x.Name.Contains(search))
				.ToListAsync();

			var viewModel = Mapper.Map<IEnumerable<RoleViewModel>>(roles);

			return View(viewModel.ToPagedList(pageNumber, itemsByPage));
		}

		[HttpGet("create")]
		[Extensions.Permission("Create_Role")]
		public async Task<IActionResult> Create()
		{
			await GetViewBags();

			return View();
		}

		[HttpPost("create")]
		[Extensions.Permission("Create_Role")]
		public async Task<IActionResult> Create(RoleViewModel viewModel)
		{
			try
			{
				if (!ModelState.IsValid)
				{
					await GetViewBags();
					return View(viewModel);
				}

				var entity = Mapper.Map<ApplicationRole>(viewModel);

				entity.Name = viewModel.Name.RemoveSpecialCharacters();
				entity.NormalizedName = viewModel.Name.ToUpper().RemoveSpecialCharacters();

				await _roleManager.CreateAsync(entity);
				if (!ValidOperation()) return View(viewModel);

				if (viewModel.SelectedPermissions != null)
				{
					foreach (var item in viewModel.SelectedPermissions)
					{
						await _roleManager.AddClaimAsync(entity, new Claim("Permission", item));
					}
				}

				if (!ValidOperation())
				{
					await GetViewBags();
					return View(viewModel);
				}

				return RedirectToAction(nameof(Index));
			}
			catch (Exception ex)
			{
				_errorService.Add(new Error(ex.Message));
				return View(viewModel);
			}
		}

		[HttpGet("edit/{id:guid}")]
		[Extensions.Permission("Update_Role")]
		public async Task<IActionResult> Edit(string id)
		{
			ApplicationRole entity = await _roleManager.FindByIdAsync(id);
			var viewModel = Mapper.Map<RoleViewModel>(entity);

			if (viewModel == null)
			{
				return NotFound();
			}

			var roleClaims = await _roleManager.GetClaimsAsync(entity);

			if (roleClaims != null || roleClaims.Count() > 0)
			{
				viewModel.SelectedPermissions = roleClaims.Where(x => x.Type == "Permission").Select(x => x.Value).ToList() ?? new List<string>();
			}

			await GetViewBags();

			return View(viewModel);
		}

		[HttpPost("edit/{id:guid}")]
		[Extensions.Permission("Update_Role")]
		public async Task<IActionResult> Edit(string id, RoleViewModel viewModel)
		{
			if (id != viewModel.Id) return NotFound();

			if (!ModelState.IsValid)
			{
				await GetViewBags();
				return View(viewModel);
			}

			ApplicationRole entity = await _roleManager.FindByIdAsync(id);
			entity.Name = viewModel.Name.RemoveSpecialCharacters();
			entity.NormalizedName = viewModel.Name.ToUpper().RemoveSpecialCharacters();

			await _roleManager.UpdateAsync(entity);

			if (!ValidOperation())
			{
				await GetViewBags();
				return View(viewModel);
			}

			var roleClaims = await _roleManager.GetClaimsAsync(entity);

			if (roleClaims.Any())
			{
				foreach (var item in roleClaims)
				{
					await _roleManager.RemoveClaimAsync(entity, item);
				}
			}

			if (viewModel.SelectedPermissions != null)
			{
				foreach (var item in viewModel.SelectedPermissions)
				{
					await _roleManager.AddClaimAsync(entity, new Claim("Permission", item));
				}
			}

			if (!ValidOperation())
			{
				await GetViewBags();
				return View(viewModel);
			}

			return RedirectToAction(nameof(Index));
		}

		[HttpPost("delete")]
		[Extensions.Permission("Delete_Role")]
		public async Task<IActionResult> Delete(string id)
		{
			ApplicationRole entity = await _roleManager.FindByIdAsync(id);

			if (entity == null)
			{
				_errorService.Add(new Error("Role not found!"));
				return View();
			}

			var usersInRole = await UserManager.GetUsersInRoleAsync(entity.Name);

			if (usersInRole.Any())
			{
				TempData["FeedbackError"] = $"This feature cannot be deleted because there are users associated with it.";
				return RedirectToAction(nameof(Index));
			}

			await _roleManager.DeleteAsync(entity);

			if (!ValidOperation())
			{
				List<Error> notifications = await Task.FromResult(_errorService.Get());
				StringBuilder message = new();
				notifications.ForEach(x =>
				{
					message.Append($"• {x.Message}");
					message.Append("<br />");
				});

				TempData["FeedbackError"] = message.ToString();
			}
			else
			{
				TempData["FeedbackSuccess"] = $"Role deleted successfully.";
			}

			return RedirectToAction(nameof(Index));
		}

		#region private methods
		private async Task GetViewBags()
		{
			var permissionsGrouped = new List<ListPermissionGroupedMenuDTO>();

			var listPermissions = DefaultPermissions.Permissions.GroupBy(x => x.Menu).ToList();

			foreach (var item in listPermissions)
			{
				permissionsGrouped.Add(new ListPermissionGroupedMenuDTO
				{
					Menu = item.Key,
					Permissions = item.ToList()
				});
			}

			ViewBag.Permissions = permissionsGrouped.Where(x => x.Permissions.Any(y => y.Active)).ToList();
		}
		#endregion
	}
}
