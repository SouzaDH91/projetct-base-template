using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Presentation.App.Extensions;
using ProjectBaseNetCore10.Presentation.App.ViewModels;

namespace ProjectBaseNetCore10.Presentation.App.Controllers
{
	[Route("settings")]
	public class SiteSettingController : BaseController
	{
		private readonly ISiteSettingRepository _repository;
		private readonly ISiteSettingService _service;

		public SiteSettingController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService, ILanguageRepository languageRepository, ITranslationRepository translationRepository, ISiteSettingRepository repository, ISiteSettingService service) : base(mapper, userManager, errorService, languageRepository, translationRepository)
		{
			_repository = repository;
			_service = service;
		}

		[HttpGet]
		[Permission("Update_System")]
		public async Task<IActionResult> Index()
		{
			var viewModel = new SiteSettingViewModel();

			var system = await _repository.First();
			viewModel.System = new SystemViewModel 
			{
				Name = system.Name,
				Email = system.Email,
				Phone = system.Phone != null ? system.Phone.AddPhoneMask() : null,
				Document = system.Document != null ? system.Document.AddDocumentMask() : null,
				Address = system.Address
			};

			return View(viewModel);
		}

		[HttpPost]
		[Permission("Update_System")]
		public async Task<IActionResult> Index(SiteSettingViewModel viewModel)
		{
			try
			{
				if (!ModelState.IsValid) return View(viewModel);

				var entity = await _repository.First();
				entity.Name = viewModel.System.Name;
				entity.Email = viewModel.System.Email != null ? viewModel.System.Email.ToLower() : null;
				entity.Phone = viewModel.System.Phone != null ? viewModel.System.Phone.RemoveMask() : null;
				entity.Document = viewModel.System.Document != null ? viewModel.System.Document.RemoveMask() : null;
				entity.Address = viewModel.System.Address;

				await _service.UpdateAsync(entity);
				if (!ValidOperation()) return View(viewModel);

				return RedirectToAction(nameof(Index));
			}
			catch (Exception ex)
			{
				_errorService.Add(new Error(ex.Message));
				return View(viewModel);
			}
		}

		[HttpPost("update-logos")]
		[Permission("UpdateLogos_System")]
		public async Task<IActionResult> UpdateLogos(SiteSettingViewModel viewModel)
		{
			try
			{
				if (!ModelState.IsValid) return View(viewModel);

				await _service.UpdateLogosAsync(viewModel.SystemLogos.SelectLogoLight, viewModel.SystemLogos.SelectLogoSm, viewModel.SystemLogos.SelectLogoDark, viewModel.SystemLogos.SelectLogoSmDark, viewModel.SystemLogos.SelectFavicon);
				if (!ValidOperation()) return View(viewModel);

				return RedirectToAction(nameof(Index));
			}
			catch (Exception ex)
			{
				_errorService.Add(new Error(ex.Message));
				return View(viewModel);
			}
		}
	}
}
