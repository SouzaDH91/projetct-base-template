using System.ComponentModel.DataAnnotations;

namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.v1
{
    public class ResetPasswordViewModel
    {
        public string Code { get; set; }
        public string Email { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Compare("Password", ErrorMessage = "the passwords don't match.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
