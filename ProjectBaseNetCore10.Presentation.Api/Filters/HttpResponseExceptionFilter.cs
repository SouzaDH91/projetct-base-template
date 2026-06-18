using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace ProjectBaseNetCore10.Presentation.Api.Filters
{
    public class HttpResponseExceptionFilter : IActionFilter, IOrderedFilter
    {
        public int Order => int.MaxValue - 10;

        public void OnActionExecuting(ActionExecutingContext context) { }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Exception is Exception ex)
            {
                context.Result = new ObjectResult(ex.Message)
                {
                    StatusCode = 500,
                    Value = new
                    {
                        Success = false,
                        Errors = new List<string> { JsonConvert.SerializeObject(ex) }
                    }
                };

                context.ExceptionHandled = true;
            }
        }
    }
}