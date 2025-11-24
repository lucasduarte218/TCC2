using Microsoft.EntityFrameworkCore.Storage;
using OnTrack.Application.Repository;

namespace OnTrack.Infrastructure.Persistence;

public class DataTransaction(IDbContextTransaction transaction, string? savePointName = null) : IDataTransaction
{
    private readonly IDbContextTransaction _transaction = transaction ?? throw new ArgumentNullException(nameof(transaction));
    private readonly string? _savePointName = savePointName;
    private bool _disposed = false;

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_savePointName is null)
        {
            await _transaction.CommitAsync(cancellationToken);
        }
        else
        {
            await _transaction.ReleaseSavepointAsync(_savePointName, cancellationToken);
        }
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_savePointName is null)
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
        else
        {
            await _transaction.RollbackToSavepointAsync(_savePointName, cancellationToken);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCore();
        Dispose(disposing: false);
        GC.SuppressFinalize(this);
    }

    protected virtual async ValueTask DisposeAsyncCore()
    {
        if (!_disposed && _transaction != null && _savePointName is null)
        {
            await _transaction.DisposeAsync();
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing && _savePointName is null)
        {
            _transaction?.Dispose();
        }

        _disposed = true;
    }
}
