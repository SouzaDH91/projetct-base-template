using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;

namespace ProjectBaseNetCore10.Service.Service.Base
{
	public class ErrorService : IErrorService
	{
		private readonly List<Error> _errors;

		public ErrorService()
		{
			_errors = new List<Error>();
		}
		public bool Exists()
		{
			return _errors.Any();
		}

		public List<Error> Get()
		{
			return _errors;
		}

		public void Add(Error erro)
		{
			_errors.Add(erro);
		}
	}
}
