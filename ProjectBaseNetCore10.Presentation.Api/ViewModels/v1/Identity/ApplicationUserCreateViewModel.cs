namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Identity
{
	public class ApplicationUserCreateViewModel
	{
		public string Name { get; set; }
		public IFormFile SelectAvatar { get; set; }
		public string Email { get; set; }
	}
}
