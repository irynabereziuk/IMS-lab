using IMS.Application.Interfaces;

namespace IMS.Infrastructure.Repositories;

public class InMemoryRepository<T> : IRepository<T>
{
    private readonly Dictionary<int, T> _storage = new();

    public void Add(T entity)
    {
        int id = _storage.Count + 1;
        _storage[id] = entity;
    }

    public T? Get(int id)
        => _storage.TryGetValue(id, out var value) ? value : default;
}