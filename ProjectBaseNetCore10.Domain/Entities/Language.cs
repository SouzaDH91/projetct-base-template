using ProjectBaseNetCore10.Domain.Entities.Base;

namespace ProjectBaseNetCore10.Domain.Entities
{
	public class Language : Entity
	{
		public string Name { get; set; }
		public string Flag { get; set; }
		public string Culture { get; set; }

		/** Relations **/
		public IEnumerable<Translation> Translations { get; set; }
	}
}
