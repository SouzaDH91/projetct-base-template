using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;

namespace ProjectBaseNetCore10.Presentation.App.Controllers.Base
{
	public abstract class CustomBaseViewPage<TModel> : RazorPage<TModel>
	{
		[RazorInject]
		public ILanguageRepository LanguageRepository { get; set; }

		[RazorInject]
		public ITranslationRepository TranslationRepository { get; set; }

		public delegate HtmlString Localizer(string resourceKey, params object[] args);
		private Localizer _localizer;

		public Localizer Localize
		{
			get
			{
				if (_localizer == null)
				{
					var currentCulture = Thread.CurrentThread.CurrentUICulture.Name;

					var language = LanguageRepository.GetByCulture(currentCulture);
					if (language != null)
					{
						_localizer = (keyName, args) =>
						{
							var stringResource = TranslationRepository.GetByLangIdKeyName(language.Result.Id, keyName);

							if (stringResource == null || string.IsNullOrEmpty(stringResource.Result.Value))
							{
								return new HtmlString(keyName);
							}

							return new HtmlString((args == null || args.Length == 0)
								? stringResource.Result.Value
								: string.Format(stringResource.Result.Value, args));
						};
					}
				}
				return _localizer;
			}
		}
	}

	public abstract class CustomBaseViewPage : CustomBaseViewPage<dynamic>
	{ }
}
