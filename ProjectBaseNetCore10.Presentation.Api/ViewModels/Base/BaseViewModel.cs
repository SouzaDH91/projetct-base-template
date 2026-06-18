using static ProjectBaseNetCore10.Domain.Models.Enumerators;

namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.Base
{
    public class BaseViewModel
    {
        public string Id { get; set; }
		public DBStatus DBStatus { get; set; }
		public DateTime Created { get; set; }
	}
}
