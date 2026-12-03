using System.ComponentModel;
using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Presentation.App.ViewModels.Base
{
	public abstract class BaseViewModel
	{
		public virtual string Id { get; set; }

		[DisplayName("Created at")]
		public DateTime CreatedAt { get; set; }

		[DisplayName("Updated at")]
		public DateTime UpdatedAt { get; set; }

		public DBStatus DBStatus { get; set; }

		protected BaseViewModel()
		{
			Id = Guid.NewGuid().ToString();
			CreatedAt = DateTime.Now;
			UpdatedAt = DateTime.MinValue;
		}
	}
}
