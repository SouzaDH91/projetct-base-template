using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectBaseNetCore10.Domain.Interfaces
{
	public interface INotificationBroadcaster
	{
		Task SendToUserAsync(string userId, object payload);
		Task SendToAllAsync(object payload);
		Task SendToGroupAsync(string groupName, object payload);
	}
}
