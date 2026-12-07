using System.Text.Json;
using AwesomeAssertions;

namespace Wasl.Web.Tests;

public class PwaManifestTests
{
    private static JsonElement LoadManifest()
    {
        using var document = JsonDocument.Parse(
            File.ReadAllText(Path.Combine(RepoPaths.WebRoot, "manifest.webmanifest")));
        return document.RootElement.Clone();
    }

    [Fact]
    public void Manifest_declares_what_installation_requires()
    {
        // Arrange
        // Act
        var manifest = LoadManifest();

        // Assert
        manifest.GetProperty("name").GetString().Should().Be("Wasl");
        manifest.GetProperty("short_name").GetString().Should().NotBeNullOrWhiteSpace();
        manifest.GetProperty("start_url").GetString().Should().NotBeNullOrWhiteSpace();
        manifest.GetProperty("display").GetString().Should().Be("standalone");
        manifest.GetProperty("theme_color").GetString().Should().MatchRegex("^#[0-9a-fA-F]{6}$");
        manifest.GetProperty("background_color").GetString().Should().MatchRegex("^#[0-9a-fA-F]{6}$");
    }

    [Fact]
    public void Manifest_icons_cover_192_512_and_maskable()
    {
        // Arrange
        var manifest = LoadManifest();

        // Act
        var icons = manifest.GetProperty("icons").EnumerateArray().ToList();

        // Assert
        icons.Should().Contain(icon => icon.GetProperty("sizes").GetString() == "192x192");
        icons.Should().Contain(icon =>
            icon.GetProperty("sizes").GetString() == "512x512" && icon.GetProperty("purpose").GetString() == "any");
        icons.Should().Contain(icon => icon.GetProperty("purpose").GetString() == "maskable");
    }

    [Fact]
    public void Manifest_icon_files_exist()
    {
        // Arrange
        var manifest = LoadManifest();

        // Act
        var missing = manifest.GetProperty("icons").EnumerateArray()
            .Select(icon => icon.GetProperty("src").GetString()!)
            .Where(source => !File.Exists(Path.Combine(RepoPaths.WebRoot, source)))
            .ToList();

        // Assert
        missing.Should().BeEmpty();
    }

    [Fact]
    public void Index_html_links_the_manifest_and_registers_the_service_worker()
    {
        // Arrange
        var html = File.ReadAllText(Path.Combine(RepoPaths.WebRoot, "index.html"));

        // Act
        // Assert
        html.Should().Contain("rel=\"manifest\"");
        html.Should().Contain("serviceWorker");
        html.Should().Contain("service-worker.js");
    }

    [Fact]
    public void Service_worker_exists_in_both_variants()
    {
        // Arrange
        var development = Path.Combine(RepoPaths.WebRoot, "service-worker.js");
        var published = Path.Combine(RepoPaths.WebRoot, "service-worker.published.js");

        // Act
        // Assert
        File.Exists(development).Should().BeTrue();
        File.Exists(published).Should().BeTrue();
    }

    [Fact]
    public void Published_service_worker_caches_the_app_and_waits_for_the_user_to_accept_updates()
    {
        // Arrange
        var published = File.ReadAllText(Path.Combine(RepoPaths.WebRoot, "service-worker.published.js"));

        // Act
        // Assert
        published.Should().Contain("assetsManifest");
        published.Should().Contain("SKIP_WAITING");
    }
}
