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
	public class ShortcutService : BaseService, IShortcutService
	{
		private readonly IShortcutRepository _repository;

		public ShortcutService(IErrorService errorService, INotificationBroadcaster broadcaster, IShortcutRepository repository) : base(errorService, broadcaster)
		{
			_repository = repository;
		}

		public virtual async Task InsertAsync(Shortcut entity)
		{
			if (!RunValidation(new ShortcutValidation(), entity)) return;

			await _repository.InsertAsync(entity);
		}

		public virtual async Task UpdateAsync(Shortcut entity)
		{
			if (!RunValidation(new ShortcutValidation(), entity)) return;

			await _repository.UpdateAsync(entity);
		}

		public virtual async Task DeleteAsync(string id)
		{
			Shortcut entity = await _repository.GetById(id);
			if (entity == null)
			{
				ErrorService.Add(new Error("Shortcut not found!"));
				return;
			}

			await _repository.DeleteAsync(entity);
		}

		public async Task<Shortcut> GetById(string id)
		{
			Shortcut entity = await _repository.GetById(id);
			if (entity == null)
			{
				ErrorService.Add(new Error("Shortcut not found!"));
			}

			return entity;
		}

		public void Dispose()
		{
			_repository.Dispose();
		}
	}
}