using Agridron.Backend.API.AnalyticsReporting.Application.Internal.QueryServices;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Queries;
using Agridron.Backend.API.InventoryAndResourceManagement.Interfaces.ACL;
using Agridron.Backend.API.Tests.AnalyticsReporting.Application.Fakes;

namespace Agridron.Backend.API.Tests.AnalyticsReporting.Application;

public class MetricsQueryServiceTests
{
    private readonly FakeExternalFlightService _flightService = new();
    private readonly FakeExternalFieldService _fieldService = new();
    private readonly FakeExternalInventoryService _inventoryService = new();
    private readonly MetricsQueryService _service;

    public MetricsQueryServiceTests()
    {
        _service = new MetricsQueryService(
            new MissionReportQueryService(_flightService, _fieldService),
            _inventoryService);
    }

    [Fact]
    public async Task Handle_GetPerformanceIndicatorsQuery_WhenThereAreNoMissions_ShouldReturnZeroEverywhereAsync()
    {
        // Arrange & Act
        var result = await _service.Handle(new GetPerformanceIndicatorsQuery(null, null, null, null));

        // Assert
        result.IsSuccess.Should().BeTrue();
        var indicators = result.Value!;
        indicators.TreatedHectares.Should().Be(0m);
        indicators.TotalFlightHours.Should().Be(0m);
        indicators.WaterSavedLiters.Should().Be(0m);
        indicators.WaterSavingsPercent.Should().Be(0m);
        indicators.ChemicalSavedLiters.Should().Be(0m);
        indicators.ChemicalSavingsPercent.Should().Be(0m);
        indicators.CostSavedUsd.Should().Be(0m);
        indicators.AverageTimePerHectareMin.Should().Be(0m);
        indicators.CompletedMissionsCount.Should().Be(0);
    }

    [Fact]
    public async Task Handle_GetPerformanceIndicatorsQuery_ShouldAccountOnlyCompletedMissionsAsync()
    {
        // Arrange
        _flightService.Missions.Add(SnapshotBuilder.Completed(1, treatedHectares: 10m, flightHours: 2));
        _flightService.Missions.Add(SnapshotBuilder.Completed(2, treatedHectares: 5m, flightHours: 1));
        _flightService.Missions.Add(SnapshotBuilder.Planned(3));
        _flightService.Missions.Add(SnapshotBuilder.Planned(4, status: "Cancelled"));

        // Act
        var result = await _service.Handle(new GetPerformanceIndicatorsQuery(null, null, null, null));

        // Assert
        var indicators = result.Value!;
        indicators.CompletedMissionsCount.Should().Be(2);
        indicators.TreatedHectares.Should().Be(15m);
        indicators.TotalFlightHours.Should().Be(3m);
        indicators.WaterSavedLiters.Should().Be(2700m);
        indicators.ChemicalSavedLiters.Should().Be(12m);
        indicators.CostSavedUsd.Should().Be(630m);
        indicators.WaterSavingsPercent.Should().Be(90m);
        indicators.ChemicalSavingsPercent.Should().Be(30m);
        indicators.AverageTimePerHectareMin.Should().Be(12m);
    }

    [Fact]
    public async Task Handle_GetPerformanceIndicatorsQuery_WhenFromIsAfterTo_ShouldFailAsync()
    {
        // Arrange & Act
        var result = await _service.Handle(new GetPerformanceIndicatorsQuery(
            new DateOnly(2026, 11, 10), new DateOnly(2026, 11, 1), null, null));

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("InvalidReportDateRange");
    }

    [Fact]
    public async Task Handle_GetOperationalMetricsQuery_ShouldCountMissionsPerStatusAsync()
    {
        // Arrange
        _flightService.Missions.Add(SnapshotBuilder.Planned(1));
        _flightService.Missions.Add(SnapshotBuilder.Planned(2, status: "Authorized"));
        _flightService.Missions.Add(SnapshotBuilder.Planned(3, status: "InProgress"));
        _flightService.Missions.Add(SnapshotBuilder.Planned(4, status: "Paused"));
        _flightService.Missions.Add(SnapshotBuilder.Completed(5, treatedHectares: 6m, flightHours: 1.5));
        _flightService.Missions.Add(SnapshotBuilder.Planned(6, status: "Cancelled"));

        // Act
        var result = await _service.Handle(new GetOperationalMetricsQuery(null, null, null, null));

        // Assert
        var metrics = result.Value!;
        metrics.TotalMissions.Should().Be(6);
        metrics.PlannedMissions.Should().Be(2);
        metrics.InProgressMissions.Should().Be(2);
        metrics.CompletedMissions.Should().Be(1);
        metrics.CancelledMissions.Should().Be(1);
        metrics.TreatedHectares.Should().Be(6m);
        metrics.TotalFlightHours.Should().Be(1.5m);
    }

    [Fact]
    public async Task Handle_GetOperationalMetricsQuery_ShouldSumRealChemicalConsumptionFromCompletedMissionsAsync()
    {
        // Arrange
        _inventoryService.Chemicals.Add(new ChemicalSnapshotDto(
            1, "Fungicida 48%", "Fungicide", 100m, 40m, new DateOnly(2027, 1, 1), false));
        _flightService.Missions.Add(SnapshotBuilder.Completed(1, treatedHectares: 8m, dose: 2.5m, chemicalId: 1));
        _flightService.Missions.Add(SnapshotBuilder.Completed(2, treatedHectares: 4m, dose: 2m, chemicalId: 1));
        // Planned missions have not consumed anything yet.
        _flightService.Missions.Add(SnapshotBuilder.Planned(3) with { ChemicalId = 1 });

        // Act
        var result = await _service.Handle(new GetOperationalMetricsQuery(null, null, null, null));

        // Assert
        var usage = result.Value!.SupplyUsage.Should().ContainSingle().Subject;
        usage.ChemicalId.Should().Be(1);
        usage.AppliedLiters.Should().Be(28m);
        usage.StockLiters.Should().Be(100m);
    }

    [Fact]
    public async Task Handle_GetOperationalMetricsQuery_WhenChemicalWasNeverApplied_ShouldReportZeroAndFlagLowStockAsync()
    {
        // Arrange
        _inventoryService.Chemicals.Add(new ChemicalSnapshotDto(
            9, "Herbicida", "Herbicide", 10m, 10m, new DateOnly(2027, 1, 1), true));

        // Act
        var result = await _service.Handle(new GetOperationalMetricsQuery(null, null, null, null));

        // Assert
        var usage = result.Value!.SupplyUsage.Should().ContainSingle().Subject;
        usage.AppliedLiters.Should().Be(0m);
        usage.IsLowStock.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_GetOperationalMetricsQuery_ShouldIgnoreMissionsOutsideTheDateRangeAsync()
    {
        // Arrange
        _flightService.Missions.Add(SnapshotBuilder.Completed(1, scheduledAt: new DateTimeOffset(2026, 10, 1, 8, 0, 0, TimeSpan.Zero)));
        _flightService.Missions.Add(SnapshotBuilder.Completed(2, scheduledAt: new DateTimeOffset(2026, 11, 10, 8, 0, 0, TimeSpan.Zero)));

        // Act
        var result = await _service.Handle(new GetOperationalMetricsQuery(
            new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30), null, null));

        // Assert
        result.Value!.TotalMissions.Should().Be(1);
    }
}
