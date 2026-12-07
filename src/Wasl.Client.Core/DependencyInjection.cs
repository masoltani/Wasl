using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Wasl.Application;
using Wasl.Client.Core.Storage;
using Wasl.Domain;

namespace Wasl.Client.Core;

public static class DependencyInjection
{
    /// <summary>Enregistre les services du client : horloge système. Les dépôts s'ajoutent avec <see cref="AddRepository{T}"/>.</summary>
    public static IServiceCollection AddWaslClientCore(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services;
    }

    /// <summary>
    /// Enregistre le dépôt d'un type d'entité. Provisoirement en mémoire ; l'US-004 le remplacera par IndexedDB
    /// sans changer les appelants.
    /// </summary>
    public static IServiceCollection AddRepository<T>(this IServiceCollection services) where T : Entity
    {
        services.TryAddSingleton<IRepository<T>, InMemoryRepository<T>>();
        return services;
    }
}
