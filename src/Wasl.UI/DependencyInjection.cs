using Microsoft.Extensions.DependencyInjection;

namespace Wasl.UI;

public static class DependencyInjection
{
    /// <summary>Enregistre les services de l'interface (traductions pour l'instant).</summary>
    public static IServiceCollection AddWaslUi(this IServiceCollection services)
    {
        services.AddLocalization();
        return services;
    }
}
