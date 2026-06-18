using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Interfaces;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Service.Service.Base;
using ProjectBaseNetCore10.Service.Validations;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Service
{
	public class LanguageService : BaseService, ILanguageService
	{
		private readonly ILanguageRepository _repository;

		public LanguageService(IErrorService errorService, INotificationBroadcaster broadcaster, ILanguageRepository repository) : base(errorService, broadcaster)
		{
			_repository = repository;
		}

		public virtual async Task InsertAsync(Language entity)
		{
			if (!RunValidation(new LanguageValidation(), entity)) return;

			await _repository.InsertAsync(entity);
		}

		public virtual async Task UpdateAsync(Language entity)
		{
			if (!RunValidation(new LanguageValidation(), entity)) return;

			await _repository.UpdateAsync(entity);
		}

		public virtual async Task DeleteAsync(string id)
		{
			Language entity = await _repository.GetById(id);
			if (entity == null)
			{
				ErrorService.Add(new Error("Language not found!"));
				return;
			}

			entity.DBStatus = DBStatus.Excluded;

			await _repository.UpdateAsync(entity);

			//await _categoryRepository.DeleteAsync(category);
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
	}
}