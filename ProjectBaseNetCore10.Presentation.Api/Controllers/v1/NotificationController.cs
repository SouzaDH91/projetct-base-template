using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models.DTO.NotificationDTO;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.Base;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Notification;
using System.Security.Claims;

namespace ProjectBaseNetCore10.Presentation.Api.Controllers.v1
{
	[ApiVersion("1.0", Deprecated = false)]
	[Route("api/v{version:apiVersion}/notifications")]
	public class NotificationController : BaseController
	{
		private readonly INotificationRepository _notificationRepository;
		private readonly INotificationService _notificationService;
		private readonly INotificationBroadcaster _notificationBroadcaster;

		public NotificationController(IMapper mapper, UserManager<ApplicationUser> userManager, IErrorService errorService, INotificationService notificationService, INotificationBroadcaster notificationBroadcaster, INotificationRepository notificationRepository) : base(mapper, userManager, errorService)
		{
			_notificationService = notificationService;
			_notificationBroadcaster = notificationBroadcaster;
			_notificationRepository = notificationRepository;
		}

		/// <summary>
		/// Get all notifications for the authenticated user
		/// </summary>
		[ProducesResponseType(typeof(ResponseListViewModel<NotificationViewModel>), StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpGet("get-all")]
		public async Task<IActionResult> GetMyNotifications()
		{
			try
			{
				var user = await GetUserLoggedIn();
				if (string.IsNullOrEmpty(user?.Id)) return Unauthorized();

				var notifications = Mapper.Map<IEnumerable<NotificationViewModel>>(await _notificationRepository.GetUserNotificationsAsync(user.Id));
				if (!ValidOperation()) return CustomBadRequest();
				 
				return Ok(new ResponseListViewModel<NotificationViewModel>
				{
					Success = true,
					TotalItems = notifications.Count(),
					Data = notifications
				});
			}
			catch (Exception ex)
			{
				// Força o retorno do erro real do banco de dados/infraestrutura para o console do Angular
				return BadRequest(new ResponseListViewModel<string>
				{
					Success = false,
					Data = new List<string> { ex.Message, ex.InnerException?.Message ?? "" }
				});
			}
		}

		/// <summary>
		/// Mark a specific notification as read
		/// </summary>
		[ProducesResponseType(typeof(ResponseViewModel<string>), StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpPut("{id:guid}/read")]
		public async Task<IActionResult> MarkAsRead([FromRoute] string id)
		{
			var user = await GetUserLoggedIn();
			if (string.IsNullOrEmpty(user.Id)) return Unauthorized();

			await _notificationService.MarkAsReadAsync(id, user.Id);
			if (!ValidOperation()) return CustomBadRequest();

			return Ok(new ResponseViewModel<string>
			{
				Success = true,
				Data = "Notification marked as read."
			});
		}

		/// <summary>
		/// Mark all notifications of the user as read
		/// </summary>
		[ProducesResponseType(typeof(ResponseViewModel<string>), StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpPut("read-all")]
		public async Task<IActionResult> MarkAllAsRead()
		{
			var user = await GetUserLoggedIn();
			if (string.IsNullOrEmpty(user.Id)) return Unauthorized();

			await _notificationService.MarkAllAsReadAsync(user.Id);
			if (!ValidOperation()) return CustomBadRequest();

			return Ok(new ResponseViewModel<string>
			{
				Success = true,
				Data = "All notifications marked as read."
			});
		}

		/// <summary>
		/// Send notification for all users
		/// </summary>
		/// <response code="200"></response>
		/// <response code="400"></response>
		[ProducesResponseType(typeof(ResponseViewModel<string>), StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpPost("send-all")]
		public async Task<IActionResult> SendToAll([FromBody] NotificationPayloadDTO payload)
		{
			var entity = new Notification
			{
				Title = payload.Title,
				Message = payload.Message,
				Type = payload.Type ?? "info"
			};

			await _notificationService.SaveAndSendToAllAsync(entity);
			if (!ValidOperation()) return CustomBadRequest();

			return Ok(new ResponseViewModel<string>
			{
				Success = true,
				Data = "Sent and saved to everyone."
			});
		}

		/// <summary>
		/// Send for specific user by UserId
		/// </summary>
		/// <response code="200"></response>
		/// <response code="400"></response>
		[ProducesResponseType(typeof(ResponseViewModel<string>), StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpPost("send-to-user")]
		public async Task<IActionResult> SendToUser([FromBody] UserNotificationDTO payload)
		{
			var entity = new Notification
			{
				UserId = payload.UserId,
				Title = payload.Title,
				Message = payload.Message,
				Type = payload.Type ?? "info"
			};

			await _notificationService.InsertAsync(entity);
			if (!ValidOperation()) return CustomBadRequest();

			return Ok(new ResponseViewModel<string>
			{
				Success = true,
				Data = $"Sent to user {payload.UserId}."
			});
		}

		/// <summary>
		/// Send for user logged in
		/// </summary>
		/// <response code="200"></response>
		/// <response code="400"></response>
		[ProducesResponseType(typeof(ResponseViewModel<string>), StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpPost("send-to-me")]
		public async Task<IActionResult> SendToMe([FromBody] NotificationPayloadDTO payload)
		{
			var user = await GetUserLoggedIn();
			if (string.IsNullOrEmpty(user?.Id)) return Unauthorized();

			var entity = new Notification
			{
				UserId = user.Id,
				Title = payload.Title,
				Message = payload.Message,
				Type = payload.Type ?? "success"
			};

			await _notificationService.InsertAsync(entity);
			if (!ValidOperation()) return CustomBadRequest();

			return Ok(new ResponseViewModel<string>
			{
				Success = true,
				Data = "Sent to you."
			});
		}

		/// <summary>
		/// Send for condition: Only for a specific role (Ex: Admin)
		/// </summary>
		/// <response code="200"></response>
		/// <response code="400"></response>
		[ProducesResponseType(typeof(ResponseViewModel<string>), StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(BadRequestViewModel), StatusCodes.Status400BadRequest)]
		[HttpPost("send-to-role/{roleName}")]
		public async Task<IActionResult> SendToRole([FromRoute] string roleName, [FromBody] NotificationPayloadDTO payload)
		{
			var entity = new Notification
			{
				Title = payload.Title,
				Message = payload.Message,
				Type = payload.Type ?? "info"
			};

			await _notificationService.SaveAndSendToRoleAsync(roleName, entity);
			if (!ValidOperation()) return CustomBadRequest();

			return Ok(new ResponseViewModel<string>
			{
				Success = true,
				Data = $"Sent and saved to all users in role: {roleName}."
			});
		}
	}
}
