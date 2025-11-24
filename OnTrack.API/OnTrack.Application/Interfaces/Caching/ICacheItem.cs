namespace OnTrack.Application.Interfaces.Caching;

public interface IItemCache
{
    T? Get<T>(object key);
    void Set<T>(object key, T value);
}