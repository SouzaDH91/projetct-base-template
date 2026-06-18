using ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Identity;

namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Auth
{
    public class AuthUserTokenViewModel
    {
        public ApplicationUserViewModel User { get; set; }
        public AuthTokenViewModel Token { get; set; }
    }
}
