using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Presentation.Api.Extensions;
using ProjectBaseNetCore10.Presentation.Api.ViewModels;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.Base;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Shortcut;

namespace ProjectBaseNetCore10.Presentation.Api.Controllers.v1
{
	[ApiVersion("1.0", Deprecated = false)]
	[Route("api/v{version:apiVersion}/shortcuts")]
	public class ShortcutController : BaseController
	{
		private readonly IShortcutRepository _repository;
		private readonly IShortcutService _service;

		public ShortcutController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService, IShortcutRepository repository, IShortcutService service) : base(mapper, userManager, errorService)
		{
			_repository = repository;
			_service = service;
		}

		/// <summary>
		/// Get list shortcuts
		/// </summary>
		/// <returns></returns>
		/// <response code="200"></response>
		[ProducesResponseType(typeof(ResponseListViewModel<ShortcutViewModel>), StatusCodes.Status200OK)]
		//[Claims(new ClaimType[] { ClaimType.Webmaster, ClaimType.AdminOrg })]
		[HttpGet("get")]
		[Permission("List_Shortcut")]
		public async Task<IActionResult> Get([FromQuery] SearchViewModel searchViewModel)
		{
			searchViewModel.Search = searchViewModel.Search == "null" ? null : searchViewModel.Search;

			IEnumerable<Shortcut> shortcuts = await _repository.Get(
														search: searchViewModel.Search,
														skip: searchViewModel.Skip,
														take: searchViewModel.Take,
														orderkey: searchViewModel.Orderkey,
														order: searchViewModel.Order);

			var viewModel = Mapper.Map<IEnumerable<ShortcutViewModel>>(shortcuts);

			return Ok(new ResponseListViewModel<ShortcutViewModel>
			{
				Success = true,
				TotalItems = viewModel.Count(),
				Data = viewModel
			});
		}

		/// <summary>
		/// Get shortcut by id
		/// </summary>
		/// <returns></returns>
		/// <response code="200"></response>
		/// <response code="404"></response>
		[ProducesResponseType(typeof(ResponseViewModel<ShortcutViewModel>), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[HttpGet("get/{id:guid}")]
		[Permission("Show_Shortcut")]
		public async Task<IActionResult> GetById([FromRoute] string id)
		{
			Shortcut entity = await _repository.Get(id);
			if (entity == null)
			{
				ErrorService.Add(new Error("Shortcut not found"));
				return CustomBadRequest();
			}

			return entity == null
				? NotFound()
				: Ok(new ResponseViewModel<ShortcutViewModel>
				{
					Success = true,
					Data = Mapper.Map<ShortcutViewModel>(entity)
				});
		}

		/// <summary>
		/// Create shortcut
		/// </summary>
		/// <returns></returns>
		/// <response code="201"></response>
		/// <response code="400"></response>
		[ProducesResponseType(typeof(ResponseViewModel<ShortcutViewModel>), StatusCodes.Status201Created)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpPost("create")]
		[Permission("Create_Shortcut")]
		public async Task<IActionResult> Insert([FromBody] ShortcutInsertViewModel insertViewModel)
		{
			if (!ModelState.IsValid) return ModelStateInvalid(ModelState);

			Shortcut entity = Mapper.Map<Shortcut>(insertViewModel);

			await _service.InsertAsync(entity);

			if (!ValidOperation()) return CustomBadRequest();

			entity = await _repository.GetById(entity.Id);

			return CreatedAtAction(nameof(Insert), new ResponseViewModel<ShortcutViewModel>
			{
				Success = true,
				Data = Mapper.Map<ShortcutViewModel>(entity)
			});
		}

		/// <summary>
		/// Update shortcut
		/// </summary>
		/// <returns></returns>
		/// <response code="200"></response>
		/// <response code="400"></response>
		[ProducesResponseType(typeof(ResponseViewModel<ShortcutViewModel>), StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpPut("update/{id:guid}")]
		[Permission("Update_Shortcut")]
		public async Task<IActionResult> Update([FromRoute] string id, [FromBody] ShortcutUpdateViewModel updateViewModel)
		{
			if (!ModelState.IsValid) return ModelStateInvalid(ModelState);

			Shortcut entity = await _repository.GetById(id);
			if (!ValidOperation()) return CustomBadRequest();

			entity.Title = updateViewModel.Title;
			entity.Icon = updateViewModel.Icon;
			entity.Link = updateViewModel.Link;

			await _service.UpdateAsync(entity);
			if (!ValidOperation()) return CustomBadRequest();

			entity = await _repository.GetById(entity.Id);

			return Ok(new ResponseViewModel<ShortcutViewModel>
			{
				Success = true,
				Data = Mapper.Map<ShortcutViewModel>(entity)
			});
		}

		/// <summary>
		/// Delete shortcut
		/// </summary>
		/// <returns></returns>
		/// <response code="204"></response>
		/// <response code="400"></response>
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpDelete("delete/{id:guid}")]
		[Permission("Delete_Shortcut")]
		public async Task<IActionResult> Delete([FromRoute] string id)
		{
			await _service.DeleteAsync(id);

			return !ValidOperation() ? CustomBadRequest() : NoContent();
		}
	}
}
