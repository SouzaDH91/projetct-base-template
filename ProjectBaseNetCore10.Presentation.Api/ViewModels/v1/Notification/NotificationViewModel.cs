using ProjectBaseNetCore10.Presentation.Api.ViewModels.Base;

namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Notification
{
	public class NotificationViewModel : BaseViewModel
	{
		public string UserId { get; set; }
		public string Title { get; set; }
		public string Message { get; set; }
		public string Type { get; set; } // success, warning, danger, info
		public bool IsRead { get; set; }
	}
}
