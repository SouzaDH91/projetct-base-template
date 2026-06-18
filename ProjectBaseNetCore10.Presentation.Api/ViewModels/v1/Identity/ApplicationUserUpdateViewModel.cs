namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Identity
{
	public class ApplicationUserUpdateViewModel
	{
		public string Name { get; set; }
		public string Email { get; set; }

		public IFormFile SelectAvatar { get; set; }
	}
}
