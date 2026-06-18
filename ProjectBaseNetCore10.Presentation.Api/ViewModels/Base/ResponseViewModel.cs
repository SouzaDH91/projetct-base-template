namespace ProjectBaseNetCore10.Presentation.Api.ViewModels.Base
{
    public class ResponseViewModel<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; }
    }
}
