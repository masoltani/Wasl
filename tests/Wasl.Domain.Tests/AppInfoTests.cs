using AwesomeAssertions;

namespace Wasl.Domain.Tests;

public class AppInfoTests
{
    [Fact]
    public void Name_is_Wasl()
    {
        // Arrange
        // Act
        var name = AppInfo.Name;

        // Assert
        name.Should().Be("Wasl");
    }

    [Fact]
    public void Version_is_a_readable_version_without_build_metadata()
    {
        // Arrange
        // Act
        var version = AppInfo.Version;

        // Assert
        version.Should().NotBeNullOrWhiteSpace();
        version.Should().NotContain("+");
        Version.TryParse(version, out _).Should().BeTrue();
    }
}
