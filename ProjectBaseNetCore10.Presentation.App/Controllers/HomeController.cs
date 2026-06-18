using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Presentation.App.ViewModels;
using System.Diagnostics;

namespace ProjectBaseNetCore10.Presentation.App.Controllers
{
	public class HomeController : BaseController
	{
		public HomeController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService, ILanguageRepository languageRepository, ITranslationRepository translationRepository) : base(mapper, userManager, errorService, languageRepository, translationRepository)
		{
		}

		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet("change-language")]
		public IActionResult ChangeLanguage(string culture, string returnUrl)
		{
			Response.Cookies.Append(
				CookieRequestCultureProvider.DefaultCookieName,
				CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
				new CookieOptions
				{
					Expires = DateTimeOffset.UtcNow.AddDays(7)
				}
			);

			return LocalRedirect(returnUrl);
		}

		[HttpGet("erro/{id:length(3,3)}")]
		public IActionResult Error(int id) => id switch
		{
			403 => View(new ErrorViewModel
			{
				ErroCode = 403,
				Title = "Deny access...",
				Message = "You do not have permission to access this page."
			}),
			404 => View(new ErrorViewModel
			{
				ErroCode = 404,
				Title = "Page not found.",
				Message = "The page you're looking for doesn't exist!"
			}),
			_ => View(new ErrorViewModel
			{
				ErroCode = 500,
				Title = "Internal Server Error.",
				Message = "The server encountered something unexpected that didn't allow the request to be completed."
			}),
		};
	}
}
