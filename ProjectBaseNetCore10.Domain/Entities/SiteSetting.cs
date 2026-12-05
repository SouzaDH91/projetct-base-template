using ProjectBaseNetCore10.Domain.Entities.Base;

namespace ProjectBaseNetCore10.Domain.Entities
{
	public class SiteSetting : Entity
	{
		public string Name { get; set; }
		public string Email { get; set; }
		public string Phone { get; set; }
		public string Document { get; set; }
		public string Address { get; set; }
	}
}
