using Microsoft.AspNetCore.Mvc;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using System.Text;

namespace ProjectBaseNetCore10.Presentation.App.ViewComponents
{
	public class FeedbackViewComponent : ViewComponent
	{
		private readonly IErrorService _errorService;

		public FeedbackViewComponent(IErrorService errorService)
		{
			_errorService = errorService;
		}

		public async Task<IViewComponentResult> InvokeAsync()
		{
			foreach (var item in ViewData.ModelState.Values)
			{
				foreach (var erro in item.Errors)
				{
					_errorService.Add(new Error(erro.ErrorMessage));
				}
			}

			if (_errorService.Exists())
			{
				var mensagem = new StringBuilder();

				var erros = await Task.FromResult(_errorService.Get());
				erros.ForEach(x =>
				{
					mensagem.Append($"• {x.Message}");
					mensagem.Append("<br />");
				});

				TempData["FeedbackError"] = mensagem.ToString();
			}

			return View();
		}
	}
}
