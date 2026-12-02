using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Service;

namespace ProjectBaseNetCore10.Presentation.App.Controllers
{
    [Authorize]
    public abstract class BaseController : Controller
    {
        protected readonly IMapper Mapper;
        protected readonly UserManager<ApplicationUser> UserManager;
        protected readonly IErrorService _errorService;
		private readonly ILanguageRepository _languageRepository;
		private readonly ITranslationRepository _translationRepository;

		protected BaseController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService, ILanguageRepository languageRepository, ITranslationRepository translationRepository)
		{
			Mapper = mapper;
			UserManager = userManager;
			_errorService = errorService;
			_languageRepository = languageRepository;
			_translationRepository = translationRepository;
		}

		protected bool ValidOperation()
        {
            return !_errorService.Exists();
        }

        protected async Task<ApplicationUser> GetUser()
        {
            if (!User.Identity.IsAuthenticated) return null;

            return await UserManager.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
        }

		public async Task<HtmlString> Localize(string keyName, params object[] args)
		{
			var currentCulture = Thread.CurrentThread.CurrentUICulture.Name;

			var language = _languageRepository.GetByCulture(currentCulture);
			if (language != null)
			{
				var stringResource = await _translationRepository.GetByLangIdKeyName(language.Result.Id, keyName);
				if (stringResource == null || string.IsNullOrEmpty(stringResource.Value))
				{
					return new HtmlString(keyName);
				}

				return new HtmlString((args == null || args.Length == 0)
					? stringResource.Value
					: string.Format(stringResource.Value, args));
			}

			return new HtmlString(keyName);
		}
	}
}