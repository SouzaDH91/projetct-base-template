using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectBaseNetCore10.Domain.Models.DTO.NotificationDTO
{
	public class NotificationPayloadDTO
	{
		public string? Title { get; set; }
		public string? Message { get; set; }
		public string? Type { get; set; } = "info";
	}
}
