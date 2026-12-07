using Microsoft.Extensions.DependencyInjection;

namespace Wasl.Application;

public static class DependencyInjection
{
    /// <summary>Enregistre les services de la couche application (aucun pour l'instant : les cas d'usage arrivent avec les US).</summary>
    public static IServiceCollection AddWaslApplication(this IServiceCollection services)
    {
        return services;
    }
}
