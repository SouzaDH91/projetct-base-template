using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Presentation.Api.Extensions;
using ProjectBaseNetCore10.Presentation.Api.ViewModels;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.Base;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Identity;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Presentation.Api.Controllers.v1
{
	[ApiVersion("1.0", Deprecated = false)]
	[Route("api/v{version:apiVersion}/administrators")]
	public class AdministratorController : BaseController
	{
		private readonly IApplicationUserRepository _repository;
		private readonly IApplicationUserService _service;
		private readonly RoleManager<ApplicationRole> _roleManager;

		public AdministratorController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService, IApplicationUserRepository repository, IApplicationUserService service, RoleManager<ApplicationRole> roleManager) : base(mapper, userManager, errorService)
		{
			_repository = repository;
			_service = service;
			_roleManager = roleManager;
		}

		/// <summary>
		/// Get list administrators
		/// </summary>
		/// <returns></returns>
		/// <response code="200"></response>
		[ProducesResponseType(typeof(ResponseListViewModel<ApplicationUserViewModel>), StatusCodes.Status200OK)]
		//[Claims(new ClaimType[] { ClaimType.Webmaster, ClaimType.AdminOrg })]
		[HttpGet("get")]
		[Permission("List_Admin")]
		public async Task<IActionResult> Get([FromQuery] SearchViewModel searchViewModel)
		{
			var rolesAdmin = await _roleManager.Roles.Where(r => r.Name == Role.SuperAdmin.ToString() || r.Name == Role.Admin.ToString()).ToListAsync();

			List<string> rolesIdAdmin = new List<string>();

			foreach (var item in rolesAdmin)
			{
				rolesIdAdmin.Add(item.Id);
			}

			IEnumerable<ApplicationUser> users = await _repository.Get(
														search: searchViewModel.Search,
														skip: searchViewModel.Skip,
														take: searchViewModel.Take,
														orderkey: searchViewModel.Orderkey,
														order: searchViewModel.Order);
			
			users = users.Where(u => rolesIdAdmin.Contains(u.RoleId)).ToList();

			var viewModel = Mapper.Map<IEnumerable<ApplicationUserViewModel>>(users);

			return Ok(new ResponseListViewModel<ApplicationUserViewModel>
			{
				Success = true,
				TotalItems = viewModel.Count(),
				Data = viewModel
			});
		}

		/// <summary>
		/// Get administrator by id
		/// </summary>
		/// <returns></returns>
		/// <response code="200"></response>
		/// <response code="404"></response>
		[ProducesResponseType(typeof(ResponseViewModel<ApplicationUserViewModel>), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[HttpGet("get/{id:guid}")]
		[Permission("Show_Admin")]
		public async Task<IActionResult> GetById([FromRoute] string id)
		{
			var entity = await _repository.Get(id);

			return entity == null
				? NotFound()
				: Ok(new ResponseViewModel<ApplicationUserViewModel>
				{
					Success = true,
					Data = Mapper.Map<ApplicationUserViewModel>(entity)
				});
		}

		/// <summary>
		/// create administrator
		/// </summary>
		/// <returns></returns>
		/// <response code="201"></response>
		/// <response code="400"></response>
		[ProducesResponseType(typeof(ResponseViewModel<bool>), StatusCodes.Status201Created)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[Consumes("multipart/form-data")]
		[HttpPost("create")]
		[Permission("Create_Admin")]
		public async Task<IActionResult> Insert([FromForm] ApplicationUserCreateViewModel model)
		{
			var userLogged = await GetUserLoggedIn();

			if (!ModelState.IsValid) return ModelStateInvalid(ModelState);

			if (await ExistsEmail(model.Email))
			{
				return BadRequest(new BadRequestViewModel
				{
					Success = false,
					Errors = new List<string>() { "Email address already registered" }
				});
			}

			var pwd = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 8);

			var user = new ApplicationUser()
			{
				Name = model.Name,
				Email = model.Email,
				UserName = model.Email,
				NormalizedUserName = model.Email.ToUpper(),
				EmailConfirmed = true
			};

			var role = await _roleManager.FindByNameAsync(Role.Admin.ToString());
			if (role == null) return NotFound();

			await _service.InsertAsync(user, pwd, role.Name, model.SelectAvatar);
			if (!ValidOperation()) return CustomBadRequest();

			user = await _repository.Get(user.Id);

			user.RoleId = role.Id;

			await _service.UpdateAsync(user);
			if (!ValidOperation()) return CustomBadRequest();

			return CreatedAtAction(nameof(Insert), new ResponseViewModel<ApplicationUserViewModel>
			{
				Success = true,
				Data = Mapper.Map<ApplicationUserViewModel>(user)
			});
		}

		/// <summary>
		/// Update administrator
		/// </summary>
		/// <returns></returns>
		/// <response code="200"></response>
		/// <response code="400"></response>
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpPut("update/{id:guid}")]
		[Consumes("multipart/form-data")]
		[Permission("Update_Admin")]
		public async Task<IActionResult> Update([FromRoute] string id, [FromForm] ApplicationUserUpdateViewModel viewModel)
		{
			if (!ModelState.IsValid) return ModelStateInvalid(ModelState);

			var result = await _repository.Get(id);
			if (!ValidOperation()) return CustomBadRequest();

			result.Name = viewModel.Name;
			result.Email = viewModel.Email.ToLower();
			result.UserName = viewModel.Email.ToLower();
			result.NormalizedUserName = viewModel.Email.ToUpper();

			await _service.UpdateAsync(result, null, viewModel.SelectAvatar);
			if (!ValidOperation()) return CustomBadRequest();

			return CreatedAtAction(nameof(Update), new ResponseViewModel<ApplicationUserViewModel>
			{
				Success = true,
				Data = Mapper.Map<ApplicationUserViewModel>(result)
			});
		}

		/// <summary>
		/// Update status administrator
		/// </summary>
		/// <returns></returns>
		/// <response code="200"></response>
		/// <response code="400"></response>
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpPut("update-status/{id:guid}")]
		[Permission("UpdateStatus_Admin")]
		public async Task<IActionResult> UpdateStatus([FromRoute] string id)
		{
			await _service.UpdateStatus(id);
			if (!ValidOperation()) return CustomBadRequest();

			return Ok(new ResponseViewModel<string>
			{
				Success = true,
				Data = "Status successfully updated!"
			});
		}

		/// <summary>
		/// Reset passoed administrator
		/// </summary>
		/// <returns></returns>
		/// <response code="200"></response>
		/// <response code="400"></response>
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpPut("reset-password/{id:guid}")]
		[Permission("ResetPassword_Admin")]
		public async Task<IActionResult> ResetPassword([FromRoute] string id)
		{
			await _service.ResetPasswordAsync(id);
			if (!ValidOperation()) return CustomBadRequest();

			return Ok(new ResponseViewModel<string>
			{
				Success = true,
				Data = "The new password has been sent to the email address."
			});
		}

		/// <summary>
		/// Delete administrator
		/// </summary>
		/// <returns></returns>
		/// <response code="204"></response>
		/// <response code="400"></response>
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpDelete("delete/{id:guid}")]
		[Permission("Delete_Admin")]
		public async Task<IActionResult> Delete([FromRoute] string id)
		{
			await _service.DeleteAsync(id);

			return !ValidOperation() ? CustomBadRequest() : NoContent();
		}
	}
}
