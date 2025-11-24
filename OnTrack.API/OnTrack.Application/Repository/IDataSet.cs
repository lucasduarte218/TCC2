using OnTrack.Domain.Common;

namespace OnTrack.Application.Repository;

public interface IDataSet<T> : IQueryable<T> where T : class, IEntity
{
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    void Update(T entity);
    void Remove(T entity);
}