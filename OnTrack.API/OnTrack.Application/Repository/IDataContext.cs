using OnTrack.Domain.Common;

namespace OnTrack.Application.Repository;

public interface IDataContext : IDisposable
{
    IDataSet<T> Get<T>() where T : class, IEntity;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<IDataTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);

    Task<ICollection<T>> ExecuteProcedureCollectionAsync<T>(string procedureName,
                                                            IDictionary<string, object> paramaters,
                                                            CancellationToken cancellationToken = default) where T : new();
    Task<T?> ExecuteProcedureAsync<T>(string procedureName,
                                      IDictionary<string, object> parameters,
                                      CancellationToken cancellationToken = default) where T : new();
}