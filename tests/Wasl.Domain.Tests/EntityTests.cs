using AutoFixture;
using AwesomeAssertions;

namespace Wasl.Domain.Tests;

public class EntityTests
{
    private sealed class Sample : Entity;

    private readonly Fixture _fixture = new();

    [Fact]
    public void New_entities_get_a_unique_non_empty_id()
    {
        // Arrange
        var count = _fixture.Create<byte>() + 10;

        // Act
        var ids = Enumerable.Range(0, count).Select(_ => new Sample().Id).ToList();

        // Assert
        ids.Should().NotContain(Guid.Empty);
        ids.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Ids_are_version_7_so_they_sort_by_creation_time()
    {
        // Arrange
        var entity = new Sample();

        // Act
        var version = entity.Id.Version;

        // Assert
        version.Should().Be(7);
    }

    [Fact]
    public void A_new_entity_is_not_deleted()
    {
        // Arrange
        var entity = new Sample();

        // Act
        var isDeleted = entity.IsDeleted;

        // Assert
        isDeleted.Should().BeFalse();
    }

    [Fact]
    public void IsDeleted_becomes_true_once_DeletedAt_is_set()
    {
        // Arrange
        var entity = new Sample();

        // Act
        entity.DeletedAt = _fixture.Create<DateTimeOffset>();

        // Assert
        entity.IsDeleted.Should().BeTrue();
    }
}
