using AutoMapper;
using KissLog.RestClient.Requests.CreateRequestLog;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectBaseNetCore10.Domain.Entities;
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
	[Route("languages")]
	public class LanguageController : BaseController
	{
		private readonly ILanguageRepository _repository;
		private readonly ILanguageService _service;

		public LanguageController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService, ILanguageRepository languageRepository, ITranslationRepository translationRepository, ILanguageRepository repository, ILanguageService service) : base(mapper, userManager, errorService, languageRepository, translationRepository)
		{
			_repository = repository;
			_service = service;
		}

		[HttpGet]
		[Permission("List_Language")]
		public async Task<IActionResult> Index(int? page, int itemsByPage = 10, string search = null)
		{
			int pageNumber = page ?? 1;

			var viewModel = Mapper.Map<IEnumerable<LanguageViewModel>>(await _repository.Get(search: search));

			return View(viewModel.ToPagedList(pageNumber, itemsByPage));
		}

		[HttpGet("create")]
		[Permission("Create_Language")]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost("create")]
		[Permission("Create_Language")]
		public async Task<IActionResult> Create(LanguageViewModel viewModel)
		{
			try
			{
				if (!ModelState.IsValid) return View(viewModel);

				var entity = Mapper.Map<Language>(viewModel);

				await _service.InsertAsync(entity, viewModel.SelectFlag);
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
		[Permission("Update_Language")]
		public async Task<IActionResult> Edit(string id)
		{
			var entity = await _repository.GetById(id);

			if (entity == null)
			{
				return NotFound();
			}

			LanguageViewModel viewModel = Mapper.Map<LanguageViewModel>(entity);

			return View(viewModel);
		}

		[HttpPost("edit/{id:guid}")]
		[Permission("Update_Language")]
		public async Task<IActionResult> Edit(string id, LanguageViewModel viewModel)
		{
			try
			{
				if (!ModelState.IsValid) return View(viewModel);

				var entity = await _repository.GetById(id);
				entity.Name = viewModel.Name;
				entity.Culture = viewModel.Culture;

				await _service.UpdateAsync(entity, viewModel.SelectFlag);
				if (!ValidOperation()) return View(viewModel);

				return RedirectToAction(nameof(Index));
			}
			catch (Exception ex)
			{
				_errorService.Add(new Error(ex.Message));
				return View(viewModel);
			}
		}

		[HttpPost("delete")]
		[Permission("Delete_Language")]
		public async Task<IActionResult> Delete(string id)
		{
			await _service.DeleteAsync(id);
			if (!ValidOperation()) return View();

			return RedirectToAction(nameof(Index));
		}

		[HttpPost("update-status")]
		[Permission("UpdateStatus_Language")]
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
	}
}
