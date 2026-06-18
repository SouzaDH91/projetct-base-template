namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.Base
{
    public class ResponseListViewModel<T>
    {
        public bool Success { get; set; }
		public int TotalItems { get; set; }
		public IEnumerable<T> Data { get; set; }
    }
}
