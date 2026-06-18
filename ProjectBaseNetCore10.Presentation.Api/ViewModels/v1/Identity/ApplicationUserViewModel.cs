using Microsoft.OpenApi;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.Base;
using ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.ApplicationRole;

namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Identity
{
    public class ApplicationUserViewModel : BaseViewModel
    {
		public string RoleId { get; set; }
		public string Name { get; set; }
        public string Avatar { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
		public string RoleName { get; set; }
		public string _Status { get => DBStatus.GetDisplayName(); }

		public ApplicationRoleViewModel Role { get; set; }
	}
}
