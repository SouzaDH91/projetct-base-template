namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.v1.Auth
{
    public class AuthTokenViewModel
    {
        public string AccessToken { get; set; }
		public string RefreshToken { get; set; }
		public double ExpiresIn { get; set; }
		public DateTime ValidTo { get; set; }
	}
}
