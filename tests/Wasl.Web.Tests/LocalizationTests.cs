using System.Text.RegularExpressions;
using System.Xml.Linq;
using AwesomeAssertions;

namespace Wasl.Web.Tests;

public partial class LocalizationTests
{
    [GeneratedRegex("""L\["(?<key>[A-Za-z0-9_]+)"\]""")]
    private static partial Regex KeyUsage();

    private static HashSet<string> DefinedKeys() =>
        XDocument.Load(Path.Combine(RepoPaths.UiRoot, "Resources", "Strings.resx"))
            .Descendants("data")
            .Select(data => data.Attribute("name")!.Value)
            .ToHashSet();

    private static IEnumerable<string> UsedKeys() =>
        Directory.EnumerateFiles(RepoPaths.UiRoot, "*.razor", SearchOption.AllDirectories)
            .SelectMany(file => KeyUsage().Matches(File.ReadAllText(file)).Select(match => match.Groups["key"].Value))
            .Distinct();

    [Fact]
    public void Every_key_used_in_a_page_exists_in_the_resource_file()
    {
        // Arrange
        var defined = DefinedKeys();

        // Act
        var missing = UsedKeys().Where(key => !defined.Contains(key)).ToList();

        // Assert
        missing.Should().BeEmpty("chaque texte affiché doit venir de Strings.resx");
    }

    [Fact]
    public void Every_key_in_the_resource_file_is_used_somewhere()
    {
        // Arrange
        var used = UsedKeys().ToHashSet();

        // Act
        var unused = DefinedKeys().Where(key => !used.Contains(key)).ToList();

        // Assert
        unused.Should().BeEmpty("une clé inutilisée est un texte oublié");
    }
}
