using ProjectBaseNetCore10.Domain.Entities.Base;

namespace ProjectBaseNetCore10.Domain.Entities
{
	public class Shortcut : Entity
	{
		public string Title { get; set; }
		public string Icon { get; set; }
		public string Link { get; set; }
	}
}
