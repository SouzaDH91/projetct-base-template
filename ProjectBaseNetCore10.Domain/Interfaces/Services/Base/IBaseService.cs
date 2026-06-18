using ProjectBaseNetCore10.Domain.Interfaces.Entities;

namespace ProjectBaseNetCore10.Domain.Interfaces.Services.Base
{
	public interface IBaseService<TEntity> : IDisposable where TEntity : IEntity
	{
		Task InsertAsync(TEntity entity);

		Task UpdateAsync(TEntity entity);

		Task DeleteAsync(string id);

		Task<TEntity> GetById(string id);
	}
}
