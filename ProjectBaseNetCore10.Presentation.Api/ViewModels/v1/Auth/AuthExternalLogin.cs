using System.ComponentModel.DataAnnotations;

namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Auth
{
    public class AuthExternalLogin
    {
        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public string LoginProvider { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public string ProviderKey { get; set; }
    }
}
