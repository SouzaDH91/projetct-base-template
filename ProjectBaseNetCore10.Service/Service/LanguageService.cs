using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Extensions;
using ProjectBaseNetCore10.Domain.Interfaces;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Service.Service.Base;
using ProjectBaseNetCore10.Service.Validations;
using System.Text.RegularExpressions;
using System.Transactions;
using static ProjectBaseNetCore10.Domain.Extensions.UploadExtension;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Service
{
	public class LanguageService : BaseService, ILanguageService
	{
		private readonly ILanguageRepository _repository;
		private readonly string _defaultPath = "/assets/images/flags/{0}";
		private readonly ITranslationService _translationService;
		private readonly ITranslationRepository _translationRepository;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public LanguageService(IErrorService errorService, INotificationBroadcaster broadcaster, ILanguageRepository repository, ITranslationService translationService, ITranslationRepository translationRepository, IHttpContextAccessor httpContextAccessor) : base(errorService, broadcaster)
		{
			_repository = repository;
			_translationService = translationService;
			_translationRepository = translationRepository;
			_httpContextAccessor = httpContextAccessor;
		}

		public virtual async Task InsertAsync(Language entity, IFormFile image = null)
		{
			using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
			{
				try
				{
					if (image != null)
					{
						entity.Flag = string.Format(_defaultPath, $"{image.FileName}");

						Response result = await image.Upload(Path.GetDirectoryName(entity.Flag), Path.GetFileName(entity.Flag));
						if (!result.Success)
						{
							ErrorService.Add(new Error(result.Error));

							return;
						}
					}

					if (!RunValidation(new LanguageValidation(), entity)) return;

					await _repository.InsertAsync(entity);
					if (!ValidOperation()) return;

					var translations = TranslationNewLanguage.Translations.ToList();

					foreach (var item in translations)
					{
						await _translationService.InsertAsync(new Translation
						{
							LanguageId = entity.Id,
							KeyName = item.KeyName,
							Sector = item.Sector,
						});
					}
					if (!ValidOperation()) return;

					scope.Complete();
				}
				catch (Exception ex)
				{
					scope.Dispose();
					ErrorService.Add(new Error(ex.Message));
					return;
				}
			}
		}

		public virtual async Task UpdateAsync(Language entity, IFormFile image = null)
		{
			using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
			{
				try
				{
					string oldPath = entity.Flag;
					if (image != null)
					{
						entity.Flag = string.Format(_defaultPath, $"{image.FileName}");
						Response result = await image.Upload(Path.GetDirectoryName(entity.Flag), Path.GetFileName(entity.Flag));
						if (!result.Success)
						{
							ErrorService.Add(new Error(result.Error));
							return;
						}
					}

					if (!RunValidation(new LanguageValidation(), entity))
					{
						PathDelete(entity.Flag);
						return;
					}

					await _repository.UpdateAsync(entity);
					if (!ValidOperation())
					{
						PathDelete(entity.Flag);
						return;
					}
					else
					{
						if (image != null && oldPath != null)
						{
							PathDelete(oldPath);
						}
					}

					scope.Complete();
				}
				catch (Exception ex)
				{
					scope.Dispose();
					ErrorService.Add(new Error(ex.Message));
					return;
				}
			}
		}

		public async Task UpdateStatus(string id)
		{
			using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
			{
				try
				{
					Language entity = await GetById(id);

					if (entity == null)
					{
						ErrorService.Add(new Error("Language not found"));
						return;
					}

					if (entity.DBStatus == DBStatus.Active)
					{
						entity.DBStatus = DBStatus.Inactive;
					}
					else
					{
						entity.DBStatus = DBStatus.Active;
					}

					await _repository.UpdateAsync(entity);

					scope.Complete();
				}
				catch (Exception ex)
				{
					scope.Dispose();
					ErrorService.Add(new Error(ex.Message));
					return;
				}
			}
		}

		public virtual async Task DeleteAsync(string id)
		{
			using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
			{
				try
				{
					Language entity = await _repository.GetById(id);
					if (entity == null)
					{
						ErrorService.Add(new Error("Language not found!"));
						return;
					}

					var currentCulture = GetSelectedCulture();

					if (!string.IsNullOrEmpty(currentCulture) && string.Equals(entity.Culture, currentCulture, StringComparison.OrdinalIgnoreCase))
					{
						var allLanguages = await GetLanguages();
						var getLastLanguage = allLanguages.Where(x => x.DBStatus != DBStatus.Inactive && x.Culture != entity.Culture)?.LastOrDefault();

						await ChangeLanguage(getLastLanguage.Culture);
					}

					var translations = await _translationRepository.GetByLanguageId(entity.Id);

					foreach (var item in translations)
					{
						await _translationService.DeleteAsync(item.Id);
					}

					await _repository.DeleteAsync(entity);

					scope.Complete();
				}
				catch (Exception ex)
				{
					scope.Dispose();
					ErrorService.Add(new Error(ex.Message));
					return;
				}
			}
		}

		public async Task<Language> GetById(string id)
		{
			Language entity = await _repository.GetById(id);
			if (entity == null)
			{
				ErrorService.Add(new Error("Language not found!"));
			}

			return entity;
		}

		public async Task<IEnumerable<Language>> GetLanguages() => await _repository.GetAll();

		public async Task ChangeLanguage(string culture)
		{
			_httpContextAccessor.HttpContext?.Response.Cookies.Append(
				CookieRequestCultureProvider.DefaultCookieName,
				CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
				new CookieOptions
				{
					Expires = DateTimeOffset.UtcNow.AddDays(7)
				}
			);
		}

		public void Dispose()
		{
			_repository.Dispose();
		}

		#region private methods
		private string? GetSelectedCulture()
		{
			var cookieValue = _httpContextAccessor.HttpContext?.Request.Cookies[CookieRequestCultureProvider.DefaultCookieName];
			if (string.IsNullOrWhiteSpace(cookieValue))
				return null;

			var parsed = CookieRequestCultureProvider.ParseCookieValue(cookieValue);
			return parsed?.UICultures.FirstOrDefault().Value; // ou .Cultures.FirstOrDefault().Value
		}

		[Obsolete]
		public Task InsertAsync(Language entity)
		{
			throw new NotImplementedException();
		}

		[Obsolete]
		public virtual Task UpdateAsync(Language entity)
		{
			throw new NotImplementedException();
		}
		#endregion
	}
}