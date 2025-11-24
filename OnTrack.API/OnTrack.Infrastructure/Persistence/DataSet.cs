using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Repository;
using OnTrack.Domain.Common;
using System.Collections;
using System.Linq.Expressions;

namespace OnTrack.Infrastructure.Persistence;

public class DataSet<T>(DbSet<T> dbSet) : IDataSet<T> where T : class, IEntity
{
    Type IQueryable.ElementType => AsIQueryable().ElementType;
    Expression IQueryable.Expression => AsIQueryable().Expression;
    IQueryProvider IQueryable.Provider => AsIQueryable().Provider;
    IEnumerator<T> IEnumerable<T>.GetEnumerator() => AsIQueryable().GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => AsIQueryable().GetEnumerator();
    protected IQueryable<T> AsIQueryable() => dbSet;
    public virtual async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await dbSet.AddAsync(entity, cancellationToken);
    }

    public virtual void Update(T entity) => dbSet.Update(entity);
    public virtual void Remove(T entity) => dbSet.Remove(entity);
}