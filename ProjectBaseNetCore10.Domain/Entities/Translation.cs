using ProjectBaseNetCore10.Domain.Entities.Base;

namespace ProjectBaseNetCore10.Domain.Entities
{
	public class Translation : Entity
	{
		public string LanguageId { get; set; }
		public string KeyName { get; set; }
		public string Value { get; set; }
		public string Sector { get; set; }

		/** Relations **/
		public Language Language { get; set; }
	}
}
