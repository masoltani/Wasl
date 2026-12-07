using System.Collections.Concurrent;
using Wasl.Application;
using Wasl.Domain;

namespace Wasl.Client.Core.Storage;

/// <summary>
/// Dépôt en mémoire : sert aux tests et de stockage provisoire avant l'arrivée d'IndexedDB (US-004).
/// Les données disparaissent au rechargement de la page.
/// </summary>
public sealed class InMemoryRepository<T>(TimeProvider timeProvider) : IRepository<T> where T : Entity
{
    private readonly ConcurrentDictionary<Guid, T> _items = new();

    public Task<T?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var found = _items.TryGetValue(id, out var item) && !item.IsDeleted ? item : null;
        return Task.FromResult(found);
    }

    public Task<IReadOnlyList<T>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<T> active = _items.Values.Where(item => !item.IsDeleted).ToList();
        return Task.FromResult(active);
    }

    public Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        var now = timeProvider.GetUtcNow();
        entity.CreatedAt = now;
        entity.UpdatedAt = now;

        if (!_items.TryAdd(entity.Id, entity))
        {
            throw new InvalidOperationException($"Une entité porte déjà l'identifiant {entity.Id}.");
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        if (!_items.TryGetValue(entity.Id, out var existing) || existing.IsDeleted)
        {
            throw new KeyNotFoundException($"Aucune entité active ne porte l'identifiant {entity.Id}.");
        }

        entity.CreatedAt = existing.CreatedAt;
        entity.UpdatedAt = timeProvider.GetUtcNow();
        _items[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (_items.TryGetValue(id, out var existing) && !existing.IsDeleted)
        {
            var now = timeProvider.GetUtcNow();
            existing.DeletedAt = now;
            existing.UpdatedAt = now;
        }

        return Task.CompletedTask;
    }
}
