using ProjectBaseNetCore10.Domain.Interfaces.Entities;
using System.Linq.Expressions;

namespace ProjectBaseNetCore10.Domain.Interfaces.Repositories.Base
{
	public interface IBaseRepository<TEntity> : IDisposable where TEntity : IEntity
	{
		Task InsertAsync(TEntity entity);

		Task InsertAsync(IEnumerable<TEntity> entity);

		Task UpdateAsync(TEntity entity);

		Task UpdateAsync(IEnumerable<TEntity> entity);

		Task DeleteAsync(TEntity entity);

		Task DeleteAsync(IEnumerable<TEntity> entities);

		Task<TEntity> GetById(string id);

		Task<TEntity> GetById(int id);

		Task<IEnumerable<TEntity>> GetAll();

		Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> expression);

		Task<IEnumerable<TEntity>> WhereAsync(Expression<Func<TEntity, bool>> expression);

		bool Any(Expression<Func<TEntity, bool>> expression);

		Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression);

		int Count(Expression<Func<TEntity, bool>> expression);

		Task<int> CountAsync(Expression<Func<TEntity, bool>> expression);

		Task<int> SaveChanges();
	}
}
