using ProjectBaseNetCore10.Domain.Models;

namespace ProjectBaseNetCore10.Domain.Interfaces.Services.Base
{
	public interface IErrorService
	{
		bool Exists();
		List<Error> Get();
		void Add(Error error);
	}
}
