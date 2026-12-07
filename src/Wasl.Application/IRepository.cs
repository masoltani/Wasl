using Wasl.Domain;

namespace Wasl.Application;

/// <summary>
/// Accès aux entités d'un type. Le contrat est le même quel que soit le stockage (mémoire, IndexedDB, SQLite sous MAUI,
/// base distante) : les cas d'usage n'en connaissent pas d'autre.
/// </summary>
/// <remarks>
/// La suppression est logique : une entité supprimée garde son identifiant et reçoit <see cref="Entity.DeletedAt"/>,
/// pour que la suppression se propage lors de la synchronisation. Les lectures n'exposent jamais une entité supprimée.
/// </remarks>
public interface IRepository<T> where T : Entity
{
    /// <summary>Entité active portant cet identifiant, ou null si elle n'existe pas ou a été supprimée.</summary>
    Task<T?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Toutes les entités actives.</summary>
    Task<IReadOnlyList<T>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>Ajoute l'entité et renseigne ses dates de création et de modification.</summary>
    /// <exception cref="InvalidOperationException">Une entité porte déjà cet identifiant.</exception>
    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>Enregistre les modifications de l'entité et met à jour sa date de modification.</summary>
    /// <exception cref="KeyNotFoundException">Aucune entité active ne porte cet identifiant.</exception>
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>Supprime logiquement l'entité. Sans effet si elle n'existe pas ou est déjà supprimée.</summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
