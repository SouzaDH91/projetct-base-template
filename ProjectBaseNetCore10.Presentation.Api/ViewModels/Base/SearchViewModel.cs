namespace ProjectBaseNetCore10.Presentation.Api.ViewModels
{
    public class SearchViewModel
    {
        public string Search { get; set; }
        public int? Skip { get; set; }
        public int? Take { get; set; }
        public string Orderkey { get; set; }
        public string Order { get; set; }
    }
}
