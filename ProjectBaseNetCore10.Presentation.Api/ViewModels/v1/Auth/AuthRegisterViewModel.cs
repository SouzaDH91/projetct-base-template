using System.ComponentModel.DataAnnotations;

namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Auth
{
    public class AuthRegisterViewModel
    {
        public string Name { get; set; }
        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public string UserName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Confirm Password")]
        [Compare("Password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
