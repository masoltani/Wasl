using System.Reflection;

namespace Wasl.Domain;

/// <summary>Identité de l'application : nom et version, affichés dans l'écran « À propos ».</summary>
public static class AppInfo
{
    public const string Name = "Wasl";

    /// <summary>
    /// Version de l'application, lue dans l'assembly (propriété <c>Version</c> de <c>Directory.Build.props</c>).
    /// Le suffixe « +hash » ajouté par le SDK est retiré.
    /// </summary>
    public static string Version { get; } = ReadVersion();

    private static string ReadVersion()
    {
        var informational = typeof(AppInfo).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

        if (string.IsNullOrWhiteSpace(informational))
        {
            return "0.0.0";
        }

        var plus = informational.IndexOf('+');
        return plus < 0 ? informational : informational[..plus];
    }
}
