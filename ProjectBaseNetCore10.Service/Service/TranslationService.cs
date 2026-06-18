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
	public class TranslationService : BaseService, ITranslationService
	{
		private readonly ITranslationRepository _repository;

		public TranslationService(IErrorService errorService, INotificationBroadcaster broadcaster, ITranslationRepository repository) : base(errorService, broadcaster)
		{
			_repository = repository;
		}

		public virtual async Task InsertAsync(Translation entity)
		{
			if (!RunValidation(new TranslationValidation(), entity)) return;

			await _repository.InsertAsync(entity);
		}

		public virtual async Task UpdateAsync(Translation entity)
		{
			if (!RunValidation(new TranslationValidation(), entity)) return;

			await _repository.UpdateAsync(entity);
		}

		public virtual async Task DeleteAsync(string id)
		{
			Translation entity = await _repository.GetById(id);
			if (entity == null)
			{
				ErrorService.Add(new Error("Translation not found!"));
				return;
			}

			entity.DBStatus = DBStatus.Excluded;

			await _repository.UpdateAsync(entity);

			//await _categoryRepository.DeleteAsync(category);
		}

		public async Task<Translation> GetById(string id)
		{
			Translation entity = await _repository.GetById(id);
			if (entity == null)
			{
				ErrorService.Add(new Error("Translation not found!"));
			}

			return entity;
		}

		public void Dispose()
		{
			_repository.Dispose();
		}
	}
}