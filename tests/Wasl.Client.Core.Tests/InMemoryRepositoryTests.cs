using AutoFixture;
using AwesomeAssertions;
using Wasl.Client.Core.Storage;
using Wasl.Domain;

namespace Wasl.Client.Core.Tests;

public class InMemoryRepositoryTests
{
    private sealed class Sample : Entity
    {
        public string Label { get; set; } = string.Empty;
    }

    /// <summary>Horloge dont l'heure est fixée par le test et qu'on peut faire avancer.</summary>
    private sealed class ControlledTimeProvider(DateTimeOffset start) : TimeProvider
    {
        private DateTimeOffset _now = start;

        public void Advance(TimeSpan duration) => _now += duration;

        public override DateTimeOffset GetUtcNow() => _now;
    }

    private readonly Fixture _fixture = new();
    private readonly DateTimeOffset _start = new(2026, 12, 6, 10, 0, 0, TimeSpan.Zero);

    private Sample NewSample() => new() { Label = _fixture.Create<string>() };

    private (InMemoryRepository<Sample> Repository, ControlledTimeProvider Clock) CreateSut()
    {
        var clock = new ControlledTimeProvider(_start);
        return (new InMemoryRepository<Sample>(clock), clock);
    }

    [Fact]
    public async Task AddAsync_sets_creation_and_modification_dates_to_now()
    {
        // Arrange
        var (repository, _) = CreateSut();
        var sample = NewSample();

        // Act
        await repository.AddAsync(sample);

        // Assert
        sample.CreatedAt.Should().Be(_start);
        sample.UpdatedAt.Should().Be(_start);
        sample.DeletedAt.Should().BeNull();
    }

    [Fact]
    public async Task AddAsync_makes_the_entity_readable_by_id()
    {
        // Arrange
        var (repository, _) = CreateSut();
        var sample = NewSample();

        // Act
        await repository.AddAsync(sample);
        var found = await repository.GetAsync(sample.Id);

        // Assert
        found.Should().NotBeNull();
        found!.Label.Should().Be(sample.Label);
    }

    [Fact]
    public async Task AddAsync_rejects_an_id_that_already_exists()
    {
        // Arrange
        var (repository, _) = CreateSut();
        var sample = NewSample();
        await repository.AddAsync(sample);

        // Act
        var add = () => repository.AddAsync(sample);

        // Assert
        await add.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task GetAsync_returns_null_for_an_unknown_id()
    {
        // Arrange
        var (repository, _) = CreateSut();
        var unknownId = _fixture.Create<Guid>();

        // Act
        var found = await repository.GetAsync(unknownId);

        // Assert
        found.Should().BeNull();
    }

    [Fact]
    public async Task ListAsync_returns_every_active_entity()
    {
        // Arrange
        var (repository, _) = CreateSut();
        var first = NewSample();
        var second = NewSample();
        await repository.AddAsync(first);
        await repository.AddAsync(second);

        // Act
        var all = await repository.ListAsync();

        // Assert
        all.Select(s => s.Id).Should().BeEquivalentTo(new[] { first.Id, second.Id });
    }

    [Fact]
    public async Task UpdateAsync_changes_the_stored_values_and_the_modification_date_only()
    {
        // Arrange
        var (repository, clock) = CreateSut();
        var sample = NewSample();
        await repository.AddAsync(sample);
        clock.Advance(TimeSpan.FromHours(1));
        var edited = new Sample { Id = sample.Id, Label = "Nouveau libellé" };

        // Act
        await repository.UpdateAsync(edited);
        var stored = await repository.GetAsync(sample.Id);

        // Assert
        stored!.Label.Should().Be("Nouveau libellé");
        stored.CreatedAt.Should().Be(_start);
        stored.UpdatedAt.Should().Be(_start.AddHours(1));
    }

    [Fact]
    public async Task UpdateAsync_throws_when_the_entity_does_not_exist()
    {
        // Arrange
        var (repository, _) = CreateSut();
        var unknown = NewSample();

        // Act
        var update = () => repository.UpdateAsync(unknown);

        // Assert
        await update.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_hides_the_entity_from_reads()
    {
        // Arrange
        var (repository, _) = CreateSut();
        var sample = NewSample();
        var other = NewSample();
        await repository.AddAsync(sample);
        await repository.AddAsync(other);

        // Act
        await repository.DeleteAsync(sample.Id);

        // Assert
        (await repository.GetAsync(sample.Id)).Should().BeNull();
        (await repository.ListAsync()).Select(s => s.Id).Should().BeEquivalentTo(new[] { other.Id });
    }

    [Fact]
    public async Task DeleteAsync_is_logical_and_stamps_the_deletion_date()
    {
        // Arrange
        var (repository, clock) = CreateSut();
        var sample = NewSample();
        await repository.AddAsync(sample);
        clock.Advance(TimeSpan.FromMinutes(5));

        // Act
        await repository.DeleteAsync(sample.Id);

        // Assert
        sample.IsDeleted.Should().BeTrue();
        sample.DeletedAt.Should().Be(_start.AddMinutes(5));
        sample.UpdatedAt.Should().Be(_start.AddMinutes(5));
    }

    [Fact]
    public async Task DeleteAsync_does_nothing_for_an_unknown_id()
    {
        // Arrange
        var (repository, _) = CreateSut();
        var unknownId = _fixture.Create<Guid>();

        // Act
        var delete = () => repository.DeleteAsync(unknownId);

        // Assert
        await delete.Should().NotThrowAsync();
    }

    [Fact]
    public async Task UpdateAsync_throws_for_an_entity_that_was_deleted()
    {
        // Arrange
        var (repository, _) = CreateSut();
        var sample = NewSample();
        await repository.AddAsync(sample);
        await repository.DeleteAsync(sample.Id);

        // Act
        var update = () => repository.UpdateAsync(sample);

        // Assert
        await update.Should().ThrowAsync<KeyNotFoundException>();
    }
}
