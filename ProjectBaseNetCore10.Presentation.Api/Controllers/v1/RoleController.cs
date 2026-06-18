using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Infrastructure.Data.Context;
using ProjectBaseNetCore10.Presentation.Api.Extensions;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.Base;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.ApplicationRole;
using System.Security.Claims;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Presentation.Api.Controllers.v1
{
	[ApiVersion("1.0")]
	[Route("api/v{version:apiVersion}/roles")]
	public class RoleController : BaseController
	{
		private readonly RoleManager<ApplicationRole> _roleManager;
		private readonly ApplicationDbContext _context;

		public RoleController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService, RoleManager<ApplicationRole> roleManager, ApplicationDbContext context) : base(mapper, userManager, errorService)
		{
			_roleManager = roleManager;
			_context = context;
		}

		/// <summary>
		/// Get roles
		/// </summary>
		/// <returns></returns>
		/// <response code="200"></response>
		/// <response code="403"></response>
		[HttpGet("get")]
		[ProducesResponseType(typeof(ResponseListViewModel<ApplicationRoleViewModel>), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status403Forbidden)]
		[Permission("List_Role")]
		public async Task<IActionResult> Get([FromQuery] string search)
		{
			var searchTerm = search == "null" ? null : search;

			// 1. Busca apenas as roles filtradas (1º Select)
			var roles = await _roleManager.Roles
				.Where(x => x.DBStatus != DBStatus.Excluded &&
							(string.IsNullOrEmpty(searchTerm) || x.Name.Contains(searchTerm)))
				.ToListAsync();

			var rolesIds = roles.Select(x => x.Id).ToList();

			// 2. Busca TODAS as claims dessas roles filtradas de uma só vez (2º Select)
			var claimsGrouped = await _context.RoleClaims
				.Where(rc => rolesIds.Contains(rc.RoleId))
				.ToListAsync();

			// Agrupa na memória: Chave é o RoleId, Valor é a lista de strings (claims)
			var claimsLookup = claimsGrouped
				.GroupBy(x => x.RoleId)
				.ToDictionary(g => g.Key, g => g.Select(c => c.ClaimValue).ToList());

			// 3. Mapeia para a ViewModel
			var rolesVM = Mapper.Map<IEnumerable<ApplicationRoleViewModel>>(roles);

			// 4. Associa as listas na memória (operação em cache/O(1) de velocidade, sem ir ao banco)
			foreach (var item in rolesVM)
			{
				item.PermissionsSelected = claimsLookup.ContainsKey(item.Id)
					? claimsLookup[item.Id]
					: new List<string>();
			}

			return Ok(new ResponseListViewModel<ApplicationRoleViewModel>
			{
				Success = true,
				TotalItems = roles.Count,
				Data = rolesVM
			});
		}

		/// <summary>
		/// Get role by id
		/// </summary>
		/// <returns></returns>
		/// <response code="200"></response>
		/// <response code="404"></response>
		[ProducesResponseType(typeof(ResponseViewModel<ApplicationRoleViewModel>), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[HttpGet("get/{id:guid}")]
		[Permission("Show_Role")]
		public async Task<IActionResult> GetById([FromRoute] string id)
		{
			ApplicationRole entity = await _roleManager.FindByIdAsync(id);
			if (entity == null)
			{
				ErrorService.Add(new Error("Role not found!"));
				return CustomBadRequest();
			}

			var roleClaims = await _roleManager.GetClaimsAsync(entity);

			List<string> permissions = new List<string>();

			if (roleClaims.Any())
			{
				foreach (var item in roleClaims)
				{
					permissions.Add(item.Value);
				}
			}

			var viewModelList = Mapper.Map<ApplicationRoleViewModel>(entity);
			viewModelList.PermissionsSelected = permissions;

			return entity == null
				? NotFound()
				: Ok(new ResponseViewModel<ApplicationRoleViewModel>
				{
					Success = true,
					Data = viewModelList
				});
		}

		/// <summary>
		/// Create role
		/// </summary>
		/// <returns></returns>
		/// <response code="201"></response>
		/// <response code="400"></response>
		[ProducesResponseType(typeof(ResponseViewModel<ApplicationRoleViewModel>), StatusCodes.Status201Created)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpPost("create")]
		[Permission("Create_Role")]
		public async Task<IActionResult> Insert([FromBody] ApplicationRoleInsertViewModel insertViewModel)
		{
			var useLogged = await GetUserLoggedIn();

			if (!ModelState.IsValid) return ModelStateInvalid(ModelState);

			if (insertViewModel.Name.Contains(" "))
			{
				insertViewModel.Name = insertViewModel.Name.Replace(" ", "");
			}

			ApplicationRole entity = Mapper.Map<ApplicationRole>(insertViewModel);

			entity.Created = DateTime.Now;
			entity.LastUpdated = entity.Created;

			await _roleManager.CreateAsync(entity);
			if (!ValidOperation()) return CustomBadRequest();

			if (insertViewModel.PermissionsSelected != null)
			{
				foreach (var item in insertViewModel.PermissionsSelected)
				{
					await _roleManager.AddClaimAsync(entity, new Claim("Permission", item));
				}
			}

			entity = await _roleManager.FindByIdAsync(entity.Id);

			return CreatedAtAction(nameof(Insert), new ResponseViewModel<ApplicationRoleViewModel>
			{
				Success = true,
				Data = Mapper.Map<ApplicationRoleViewModel>(entity)
			});
		}

		/// <summary>
		/// Edit role
		/// </summary>
		/// <returns></returns>
		/// <response code="204"></response>
		/// <response code="400"></response>
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpPut("update/{id:guid}")]
		[Permission("Update_Role")]
		public async Task<IActionResult> Update([FromRoute] string id, [FromBody] ApplicationRoleViewModel updateViewModel)
		{
			var userLogged = await GetUserLoggedIn();

			if (!ModelState.IsValid) return ModelStateInvalid(ModelState);

			if (updateViewModel.Name.Contains(" "))
			{
				updateViewModel.Name = updateViewModel.Name.Replace(" ", "");
			}

			ApplicationRole entity = await _roleManager.FindByIdAsync(id);
			if (!ValidOperation()) return CustomBadRequest();

			entity.Name = updateViewModel.Name;
			entity.NormalizedName = updateViewModel.Name.ToUpper();
			entity.LastUpdated = DateTime.Now;

			await _roleManager.UpdateAsync(entity);

			if (!ValidOperation()) return CustomBadRequest();

			await DeleteClaimsRole(entity);

			if (updateViewModel.PermissionsSelected != null)
			{
				foreach (var item in updateViewModel.PermissionsSelected)
				{
					await _roleManager.AddClaimAsync(entity, new Claim("Permission", item));
				}
			}

			return CreatedAtAction(nameof(Update), new ResponseViewModel<ApplicationRoleViewModel>
			{
				Success = true,
				Data = Mapper.Map<ApplicationRoleViewModel>(entity)
			});
		}

		/// <summary>
		/// Delete role
		/// </summary>
		/// <returns></returns>
		/// <response code="204"></response>
		/// <response code="400"></response>
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpDelete("delete/{id:guid}")]
		[Permission("Delete_Role")]
		public async Task<IActionResult> Delete([FromRoute] string id)
		{
			ApplicationRole entity = await _roleManager.FindByIdAsync(id);
			if (entity == null)
			{
				ErrorService.Add(new Error("Role not found!"));
				return CustomBadRequest();
			}

			var users = await UserManager.GetUsersInRoleAsync(entity.Name);

			bool hasUsers = users.Any();

			if (hasUsers)
			{
				ErrorService.Add(new Error($"The {entity.Name} role cannot be deleted because there are users associated with it"));
				return CustomBadRequest();
			}

			await DeleteClaimsRole(entity);

			var prex = Guid.NewGuid().ToString().Substring(0, 4);

			entity.DBStatus = DBStatus.Excluded;
			entity.Name = $"exc_{prex}_{entity.Name}";
			entity.NormalizedName = $"exc_{prex}_{entity.NormalizedName}";

			await _roleManager.UpdateAsync(entity);

			return !ValidOperation() ? CustomBadRequest() : NoContent();
		}

		#region private methods
		private async Task DeleteClaimsRole(ApplicationRole entity)
		{
			var roleClaims = await _roleManager.GetClaimsAsync(entity);

			if (roleClaims.Any())
			{
				foreach (var item in roleClaims)
				{
					await _roleManager.RemoveClaimAsync(entity, item);
				}
			}
		}
		#endregion
	}
}
