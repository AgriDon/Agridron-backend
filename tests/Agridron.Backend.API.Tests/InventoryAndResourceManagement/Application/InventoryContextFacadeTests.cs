using Agridron.Backend.API.InventoryAndResourceManagement.Application.ACL;
using Agridron.Backend.API.InventoryAndResourceManagement.Application.Internal.QueryServices;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.Aggregates;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.ValueObjects.ValueObjects;
using Agridron.Backend.API.Tests.InventoryAndResourceManagement.Application.Fakes;

namespace Agridron.Backend.API.Tests.InventoryAndResourceManagement.Application;

public class InventoryContextFacadeTests
{
    private readonly FakeChemicalRepository _chemicalRepository = new();
    private readonly InventoryContextFacade _facade;

    public InventoryContextFacadeTests()
    {
        _facade = new InventoryContextFacade(new ChemicalQueryService(_chemicalRepository));
    }

    [Fact]
    public async Task FetchActiveChemicalsAsync_WhenThereAreNoChemicals_ShouldReturnEmptyListAsync()
    {
        // Arrange & Act
        var snapshots = await _facade.FetchActiveChemicalsAsync();

        // Assert
        snapshots.Should().BeEmpty();
    }

    [Fact]
    public async Task FetchActiveChemicalsAsync_ShouldMapEveryFieldAsync()
    {
        // Arrange
        var expiration = new DateOnly(2027, 5, 20);
        var chemical = new Chemical("Fungicida 48%", ChemicalType.Fungicide, 120m, 40m, expiration);
        await _chemicalRepository.AddAsync(chemical);

        // Act
        var snapshots = await _facade.FetchActiveChemicalsAsync();

        // Assert
        var snapshot = snapshots.Should().ContainSingle().Subject;
        snapshot.ChemicalId.Should().Be(chemical.Id.Value);
        snapshot.Name.Should().Be("Fungicida 48%");
        snapshot.Type.Should().Be("Fungicide");
        snapshot.StockLiters.Should().Be(120m);
        snapshot.MinimumStockLiters.Should().Be(40m);
        snapshot.ExpirationDate.Should().Be(expiration);
        snapshot.IsLowStock.Should().BeFalse();
    }

    [Fact]
    public async Task FetchActiveChemicalsAsync_WhenStockIsAtMinimum_ShouldFlagLowStockAsync()
    {
        // Arrange
        await _chemicalRepository.AddAsync(
            new Chemical("Herbicida", ChemicalType.Herbicide, 30m, 30m, new DateOnly(2027, 1, 1)));

        // Act
        var snapshots = await _facade.FetchActiveChemicalsAsync();

        // Assert
        snapshots.Should().ContainSingle().Which.IsLowStock.Should().BeTrue();
    }

    [Fact]
    public async Task FetchActiveChemicalsAsync_WhenChemicalIsInactive_ShouldExcludeItAsync()
    {
        // Arrange
        var inactive = new Chemical("Retirado", ChemicalType.Insecticide, 10m, 5m, new DateOnly(2027, 1, 1));
        inactive.Deactivate();
        await _chemicalRepository.AddAsync(inactive);
        await _chemicalRepository.AddAsync(
            new Chemical("Vigente", ChemicalType.Insecticide, 10m, 5m, new DateOnly(2027, 1, 1)));

        // Act
        var snapshots = await _facade.FetchActiveChemicalsAsync();

        // Assert
        snapshots.Should().ContainSingle().Which.Name.Should().Be("Vigente");
    }
}
