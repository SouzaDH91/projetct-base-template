using FluentValidation;
using Microsoft.AspNetCore.Identity;
using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Extensions;
using ProjectBaseNetCore10.Domain.Interfaces;
using ProjectBaseNetCore10.Domain.Interfaces.Entities;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;

namespace ProjectBaseNetCore10.Service.Service.Base
{
	public abstract class BaseService
	{
		protected readonly IErrorService ErrorService;
		private readonly INotificationBroadcaster _broadcaster;

		protected BaseService(IErrorService errorService, INotificationBroadcaster broadcaster)
		{
			ErrorService = errorService;
			_broadcaster = broadcaster;
		}

		protected bool ValidOperation()
		{
			return !ErrorService.Exists();
		}

		protected bool RunValidation<TV, TE>(TV validation, TE entity) where TV : AbstractValidator<TE> where TE : IEntity
		{
			FluentValidation.Results.ValidationResult validator = validation.Validate(entity);

			if (validator.IsValid) return true;

			foreach (FluentValidation.Results.ValidationFailure error in validator.Errors)
			{
				ErrorService.Add(new Error(error.ErrorMessage));
			}

			return false;
		}

		protected bool RunValidation<TV, TE>(TV validation, IEnumerable<TE> entities) where TV : AbstractValidator<TE> where TE : IEntity
		{
			foreach (TE entity in entities)
			{
				FluentValidation.Results.ValidationResult validator = validation.Validate(entity);
				if (!validator.IsValid)
				{
					foreach (FluentValidation.Results.ValidationFailure error in validator.Errors)
					{
						ErrorService.Add(new Error(error.ErrorMessage));
					}
					return false;
				}
			}

			return true;
		}

		protected void HandleErrors(ApplicationUser applicationUser, IdentityResult result)
		{
			result.Errors.ToList().ForEach(x =>
			{
				switch (x.Code)
				{
					case "DuplicateUserName":
						ErrorService.Add(new Error($"The username '{applicationUser.UserName}' is already in use."));
						break;

					default:
						ErrorService.Add(new Error(x.Description));
						break;
				}
			});
		}

		protected void PathDelete(string path)
		{
			path = $"{Directory.GetCurrentDirectory()}\\wwwroot\\{path.Replace("/", "\\")}";
			if (File.Exists(path)) File.Delete(path);
		}

		protected async Task SendNotificationAsync(Notification entity, string? userId = null, string? role = null)
		{
			if (!string.IsNullOrEmpty(userId))
			{
				await _broadcaster.SendToUserAsync(userId, new
				{
					id = entity.Id,
					title = entity.Title,
					message = entity.Message,
					created = entity.Created.ToString("yyyy-MM-ddTHH:mm:ss"),
					type = entity.Type
				});
			}
			else if (!string.IsNullOrEmpty(role))
			{
				await _broadcaster.SendToGroupAsync($"Role_{role}", new
				{
					id = entity.Id,
					title = entity.Title,
					message = entity.Message,
					created = entity.Created.ToString("yyyy-MM-ddTHH:mm:ss"),
					type = entity.Type
				});
			}
			else
			{
				await _broadcaster.SendToAllAsync(new
				{
					id = entity.Id,
					title = entity.Title,
					message = entity.Message,
					created = entity.Created.ToString("yyyy-MM-ddTHH:mm:ss"),
					type = entity.Type
				});
			}
		}
	}
}
