using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Entities.Identity;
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
	public class NotificationService : BaseService, INotificationService
	{
		private readonly INotificationRepository _repository;
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly RoleManager<ApplicationRole> _roleManager;

		public NotificationService(IErrorService errorService, INotificationBroadcaster broadcaster, INotificationRepository repository, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager) : base(errorService, broadcaster)
		{
			_repository = repository;
			_userManager = userManager;
			_roleManager = roleManager;
		}

		public virtual async Task InsertAsync(Notification entity)
		{
			entity.Created = DateTime.Now;

			if (!RunValidation(new NotificationValidation(), entity)) return;

			await _repository.InsertAsync(entity);

			await SendNotificationAsync(entity: entity, userId: entity.UserId);
		}

		public virtual async Task UpdateAsync(Notification entity)
		{
			entity.LastUpdated = DateTime.Now;

			if (!RunValidation(new NotificationValidation(), entity)) return;

			await _repository.UpdateAsync(entity);
		}

		public virtual async Task DeleteAsync(string id)
		{
			Notification entity = await _repository.GetById(id);
			if (entity == null)
			{
				ErrorService.Add(new Error("Notification not found!"));
				return;
			}

			entity.DBStatus = DBStatus.Excluded;

			await _repository.UpdateAsync(entity);

			//await _categoryRepository.DeleteAsync(category);
		}

		public async Task<Notification> GetById(string id)
		{
			Notification entity = await _repository.GetById(id);
			if (entity == null)
			{
				ErrorService.Add(new Error("Notification not found!"));
			}

			return entity;
		}

		public async Task SaveAndSendToAllAsync(Notification entity)
		{
			// Busca o ID de todos os usuários ativos no sistema
			var userIds = await _userManager.Users.Select(u => u.Id).ToListAsync();

			var notifications = new List<Notification>();
			foreach (var userId in userIds)
			{
				notifications.Add(new Notification(userId, entity.Title, entity.Message, entity.Type));
			}

			// Salva em lote no banco de dados (Alta Performance)
			if (notifications.Any())
			{
				await _repository.InsertAsync(notifications);
			}

			// Dispara via SignalR em tempo real para todo mundo que está conectado
			await SendNotificationAsync(entity: entity);
		}

		public async Task SaveAndSendToRoleAsync(string roleName, Notification entity)
		{
			// Busca apenas os usuários que pertencem à Role informada (Ex: "Admin")
			var usersInRole = await _userManager.GetUsersInRoleAsync(roleName);
			var userIds = usersInRole.Select(u => u.Id).ToList();

			var notifications = new List<Notification>();
			foreach (var userId in userIds)
			{
				notifications.Add(new Notification(userId, entity.Title, entity.Message, entity.Type));
			}

			// Salva em lote no banco de dados
			if (notifications.Any())
			{
				await _repository.InsertAsync(notifications);
			}

			// Dispara via SignalR apenas para o grupo daquela Role na tela
			await SendNotificationAsync(entity: entity, role: roleName);
		}

		public async Task MarkAsReadAsync(string notificationId, string userId)
		{
			var entity = await _repository.GetNotificationUser(notificationId, userId);

			if (entity != null)
			{
				entity.MarkAsRead();
				entity.LastUpdated = DateTime.Now;
				await _repository.UpdateAsync(entity);
			}
		}

		public async Task MarkAllAsReadAsync(string userId)
		{
			var unreadNotifications = await _repository.GetUserNotificationsUnreadAsync(userId);

			if (unreadNotifications.Any())
			{
				foreach (var item in unreadNotifications)
				{
					item.LastUpdated = DateTime.Now;
					item.MarkAsRead();
				}

				await _repository.UpdateAsync(unreadNotifications);
			}
		}

		public void Dispose()
		{
			_repository.Dispose();
		}
	}
}