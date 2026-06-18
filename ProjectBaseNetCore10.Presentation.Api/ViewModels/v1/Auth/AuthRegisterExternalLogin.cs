using System.ComponentModel.DataAnnotations;

namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Auth
{
    public class AuthRegisterExternalLogin
    {
        public string Name { get; set; }
        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public string UserName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public string LoginProvider { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public string ProviderKey { get; set; }
    }
}
