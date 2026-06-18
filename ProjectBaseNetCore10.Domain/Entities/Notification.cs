using ProjectBaseNetCore10.Domain.Entities.Base;
using ProjectBaseNetCore10.Domain.Entities.Identity;

namespace ProjectBaseNetCore10.Domain.Entities
{
	public class Notification : Entity
	{
		public string UserId { get; set; }
		public string Title { get; set; }
		public string Message { get; set; }
		public string Type { get; set; } // success, warning, danger, info
		public bool IsRead { get; set; }

		public ApplicationUser User { get; set; }

		// Construtor para o Entity Framework
		public Notification() { }

		public Notification(string userId, string title, string message, string type)
		{
			UserId = userId;
			Title = title;
			Message = message;
			Type = type;
			IsRead = false;
		}

		public void MarkAsRead()
		{
			IsRead = true;
		}
	}
}
