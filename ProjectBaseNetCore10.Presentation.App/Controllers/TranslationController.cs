using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Presentation.App.ViewModels;

namespace ProjectBaseNetCore10.Presentation.App.Controllers
{
	[Route("{langId}/translations")]
	public class TranslationController : BaseController
	{
		private readonly ITranslationRepository _repository;
		private readonly ITranslationService _service;

		public TranslationController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService, ILanguageRepository languageRepository, ITranslationRepository translationRepository, ITranslationRepository repository, ITranslationService service) : base(mapper, userManager, errorService, languageRepository, translationRepository)
		{
			_repository = repository;
			_service = service;
		}

		[HttpGet]
		public async Task<IActionResult> Index(string langId)
		{
			List<SectorTranslationViewModel> response = new List<SectorTranslationViewModel>();
			var translations = await _repository.GroupBySector(langId);

			foreach (var item in translations)
			{
				response.Add(new SectorTranslationViewModel
				{
					Sector = item.Key,
					Translations = Mapper.Map<List<TranslationViewModel>>(item.ToList()),
				});
			}

			ViewBag.LangId = langId;

			return View(response);
		}

		[HttpPost]
		public async Task<IActionResult> Index(List<SectorTranslationViewModel> viewModel, string langId)
		{
			try
			{
				if (!ModelState.IsValid)
				{
					ViewBag.LangId = langId;
					return View(viewModel);
				}

				foreach (var item in viewModel)
				{
					if (item.Translations == null) continue;

					foreach (var translation in item.Translations)
					{
						var entity = await _repository.GetById(translation.Id);
						if (entity == null) continue;

						entity.LanguageId = langId;
						entity.Value = translation.Value;
						entity.Sector = entity.Sector;

						await _service.UpdateAsync(entity);
						if (!ValidOperation())
						{
							ViewBag.LangId = langId;
							return View(viewModel);
						}
					}
				}

				return RedirectToAction(nameof(Index), new { langId });
			}
			catch (Exception ex)
			{
				_errorService.Add(new Error(ex.Message));
				ViewBag.LangId = langId;
				return View(viewModel);
			}
		}
	}
}
