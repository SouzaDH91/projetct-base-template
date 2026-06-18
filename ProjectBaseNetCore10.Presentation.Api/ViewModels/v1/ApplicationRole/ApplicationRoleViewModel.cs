using ProjectBaseNetCore10.Presentation.Api.ViewModels.Base;

namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.ApplicationRole
{
	public class ApplicationRoleViewModel : BaseViewModel
	{
		public string Name { get; set; }
		public List<string> PermissionsSelected { get; set; }

		public ApplicationRoleViewModel()
		{
			Id = Guid.NewGuid().ToString();
		}
	}
}
