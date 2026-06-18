using AutoMapper;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.Base;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Domain.Models.DTO.PermissionDTO;

namespace ProjectBaseNetCore10.Presentation.Api.Controllers.v1
{
	[ApiVersion("1.0")]
	[Route("api/v{version:apiVersion}/permissions")]
	public class PermissionController : BaseController
	{
		private readonly RoleManager<ApplicationRole> _roleManager;

		public PermissionController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService, RoleManager<ApplicationRole> roleManager) : base(mapper, userManager, errorService)
		{
			_roleManager = roleManager;
		}

		/// <summary>
		/// List permissions
		/// </summary>
		/// <returns></returns>
		/// <response code="200">returns all permissions</response>
		/// <response code="400">invalid request</response>
		[ProducesResponseType(typeof(ResponseListViewModel<PermissionDTO>), StatusCodes.Status200OK)]
		[HttpGet("get-all")]
		public async Task<IActionResult> GetAll()
		{
			var listPermissions = DefaultPermissions.Permissions.GroupBy(x => x.Menu).ToList();

			List<ListPermissionGroupedDTO> permissions = new List<ListPermissionGroupedDTO>();

			foreach (var item in listPermissions)
			{
				var permission = new ListPermissionGroupedDTO
				{
					PermissionName = item.Key,
					Permissions = item.ToList()
				};

				permissions.Add(permission);
			}

			return Ok(new ResponseListViewModel<ListPermissionGroupedDTO>
			{
				Success = true,
				TotalItems = permissions.Count(),
				Data = permissions
			});
		}

		/// <summary>
		/// List permissions user
		/// </summary>
		/// <returns></returns>
		/// <response code="200">returns all permissions ser</response>
		/// <response code="400">invalid request</response>
		[ProducesResponseType(typeof(ResponseListViewModel<string>), StatusCodes.Status200OK)]
		[HttpGet("list-permissions-user")]
		public async Task<IActionResult> ListPermissionsUser()
		{
			var user = await GetUserLoggedIn();

			if (user.RoleId == null)
			{
				ErrorService.Add(new Domain.Models.Error("User does not have a role assigned."));
				return CustomBadRequest();
			}

			var role = await _roleManager.FindByIdAsync(user.RoleId);

			var roleClaims = await _roleManager.GetClaimsAsync(role);

			List<string> permissions = new List<string>();

			foreach (var claim in roleClaims)
			{
				if (claim.Type == "Permission")
				{
					permissions.Add(claim.Value);
				}
			}

			return Ok(new ResponseListViewModel<string>
			{
				Success = true,
				Data = permissions
			});
		}
	}
}
