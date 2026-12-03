using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Extensions;
using ProjectBaseNetCore10.Domain.Interfaces;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Service.Service.Base;
using ProjectBaseNetCore10.Service.Validations;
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

		public LanguageService(IErrorService errorService, INotificationBroadcaster broadcaster, ILanguageRepository repository, ITranslationService translationService, ITranslationRepository translationRepository) : base(errorService, broadcaster)
		{
			_repository = repository;
			_translationService = translationService;
			_translationRepository = translationRepository;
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

					entity.DBStatus = DBStatus.Excluded;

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

		public void Dispose()
		{
			_repository.Dispose();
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
	}
}