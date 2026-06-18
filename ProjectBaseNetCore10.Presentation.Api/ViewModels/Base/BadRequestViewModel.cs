namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.Base
{
    public class BadRequestViewModel
    {
        public bool Success { get; set; }
        public IEnumerable<string> Errors { get; set; }
    }
}
