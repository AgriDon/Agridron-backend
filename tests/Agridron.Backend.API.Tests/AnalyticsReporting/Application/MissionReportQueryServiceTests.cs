using Agridron.Backend.API.AnalyticsReporting.Application.Internal.QueryServices;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Queries;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ValueObjects;
using Agridron.Backend.API.FieldManagement.Interfaces.ACL;
using Agridron.Backend.API.Shared.Application.Model;
using Agridron.Backend.API.Shared.Domain.Model;
using Agridron.Backend.API.Tests.AnalyticsReporting.Application.Fakes;

namespace Agridron.Backend.API.Tests.AnalyticsReporting.Application;

public class MissionReportQueryServiceTests
{
    private readonly FakeExternalFlightService _flightService = new();
    private readonly FakeExternalFieldService _fieldService = new();
    private readonly MissionReportQueryService _service;

    public MissionReportQueryServiceTests()
    {
        _service = new MissionReportQueryService(_flightService, _fieldService);
    }

    private static GetMissionReportsQuery ReportsQuery(
        DateOnly? from = null,
        DateOnly? to = null,
        string? status = null,
        long? farmId = null,
        long? parcelId = null,
        PaginationParameters? pagination = null) =>
        new(from, to, status, farmId, parcelId, pagination ?? PaginationParameters.Unpaged);

    [Fact]
    public async Task Handle_GetMissionReportsQuery_ShouldReturnNewestFirstAsync()
    {
        // Arrange
        _flightService.Missions.Add(SnapshotBuilder.Planned(1, scheduledAt: SnapshotBuilder.Day.AddDays(-5)));
        _flightService.Missions.Add(SnapshotBuilder.Planned(2, scheduledAt: SnapshotBuilder.Day));
        _flightService.Missions.Add(SnapshotBuilder.Planned(3, scheduledAt: SnapshotBuilder.Day.AddDays(-2)));

        // Act
        var result = await _service.Handle(ReportsQuery());

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Select(r => r.MissionId).Should().Equal(2, 3, 1);
    }

    [Fact]
    public async Task Handle_GetMissionReportsQuery_WhenMissionIsCompleted_ShouldComputeAppliedVolumeAndFlightHoursAsync()
    {
        // Arrange
        _flightService.Missions.Add(SnapshotBuilder.Completed(1, treatedHectares: 8m, dose: 2.5m, flightHours: 2));

        // Act
        var result = await _service.Handle(ReportsQuery());

        // Assert
        var report = result.Value!.Items.Should().ContainSingle().Subject;
        report.Status.Should().Be(ReportStatus.Completed);
        report.AreaHectares.Should().Be(8m);
        report.AppliedVolumeLiters.Should().Be(20m);
        report.FlightHours.Should().Be(2m);
    }

    [Fact]
    public async Task Handle_GetMissionReportsQuery_WhenMissionIsNotCompleted_ShouldReportPlannedAreaAndNoAppliedVolumeAsync()
    {
        // Arrange
        _flightService.Missions.Add(SnapshotBuilder.Planned(1));

        // Act
        var result = await _service.Handle(ReportsQuery());

        // Assert
        var report = result.Value!.Items.Should().ContainSingle().Subject;
        report.AreaHectares.Should().Be(10m);
        report.AppliedVolumeLiters.Should().Be(0m);
        report.FlightHours.Should().Be(0m);
    }

    [Theory]
    [InlineData("Authorized", ReportStatus.Planned)]
    [InlineData("Paused", ReportStatus.InProgress)]
    [InlineData("InProgress", ReportStatus.InProgress)]
    [InlineData("Cancelled", ReportStatus.Cancelled)]
    public async Task Handle_GetMissionReportsQuery_ShouldGroupMissionStatusesIntoReportStatusAsync(
        string missionStatus,
        ReportStatus expected)
    {
        // Arrange
        _flightService.Missions.Add(SnapshotBuilder.Planned(1, status: missionStatus));

        // Act
        var result = await _service.Handle(ReportsQuery());

        // Assert
        var report = result.Value!.Items.Should().ContainSingle().Subject;
        report.Status.Should().Be(expected);
        report.MissionStatus.Should().Be(missionStatus);
    }

    [Fact]
    public async Task Handle_GetMissionReportsQuery_WhenStatusFilterIsInProgress_ShouldIncludePausedMissionsAsync()
    {
        // Arrange
        _flightService.Missions.Add(SnapshotBuilder.Planned(1, status: "InProgress"));
        _flightService.Missions.Add(SnapshotBuilder.Planned(2, status: "Paused"));
        _flightService.Missions.Add(SnapshotBuilder.Planned(3, status: "Planned"));

        // Act
        var result = await _service.Handle(ReportsQuery(status: "IN_PROGRESS"));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Select(r => r.MissionId).Should().BeEquivalentTo(new long[] { 1, 2 });
    }

    [Fact]
    public async Task Handle_GetMissionReportsQuery_WhenStatusFilterIsSpanishLabel_ShouldFilterAsync()
    {
        // Arrange
        _flightService.Missions.Add(SnapshotBuilder.Completed(1));
        _flightService.Missions.Add(SnapshotBuilder.Planned(2));

        // Act
        var result = await _service.Handle(ReportsQuery(status: "Completado"));

        // Assert
        result.Value!.Items.Should().ContainSingle().Which.MissionId.Should().Be(1);
    }

    [Fact]
    public async Task Handle_GetMissionReportsQuery_WhenStatusFilterIsUnknown_ShouldFailWithValidationErrorAsync()
    {
        // Arrange
        _flightService.Missions.Add(SnapshotBuilder.Planned(1));

        // Act
        var result = await _service.Handle(ReportsQuery(status: "bogus"));

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("InvalidReportStatusFilter");
        result.Error.Type.Should().Be(ErrorType.Validation);
    }

    [Fact]
    public async Task Handle_GetMissionReportsQuery_WhenFromIsAfterTo_ShouldFailWithValidationErrorAsync()
    {
        // Arrange & Act
        var result = await _service.Handle(
            ReportsQuery(from: new DateOnly(2026, 11, 10), to: new DateOnly(2026, 11, 1)));

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("InvalidReportDateRange");
    }

    [Fact]
    public async Task Handle_GetMissionReportsQuery_ShouldTreatDatesAsInclusiveUtcDaysAsync()
    {
        // Arrange
        var day = new DateOnly(2026, 11, 10);
        _flightService.Missions.Add(SnapshotBuilder.Planned(1, scheduledAt: new DateTimeOffset(2026, 11, 10, 23, 30, 0, TimeSpan.Zero)));
        _flightService.Missions.Add(SnapshotBuilder.Planned(2, scheduledAt: new DateTimeOffset(2026, 11, 11, 0, 30, 0, TimeSpan.Zero)));

        // Act
        var result = await _service.Handle(ReportsQuery(from: day, to: day));

        // Assert
        result.Value!.Items.Should().ContainSingle().Which.MissionId.Should().Be(1);
        _flightService.LastFilter!.From.Should().Be(new DateTimeOffset(2026, 11, 10, 0, 0, 0, TimeSpan.Zero));
    }

    [Fact]
    public async Task Handle_GetMissionReportsQuery_WhenFarmAndParcelAreGiven_ShouldForwardThemToFlightOperationsAsync()
    {
        // Arrange
        _flightService.Missions.Add(SnapshotBuilder.Planned(1, farmId: 1, parcelId: 10));
        _flightService.Missions.Add(SnapshotBuilder.Planned(2, farmId: 2, parcelId: 20));

        // Act
        var result = await _service.Handle(ReportsQuery(farmId: 2, parcelId: 20));

        // Assert
        result.Value!.Items.Should().ContainSingle().Which.MissionId.Should().Be(2);
    }

    [Fact]
    public async Task Handle_GetMissionReportsQuery_WhenParcelIsKnown_ShouldUseParcelNameAsync()
    {
        // Arrange
        _fieldService.Parcels[1] = new ParcelSnapshotDto(1, 1, 1, "Lote 3 Sur", "Maiz", 10m, true);
        _flightService.Missions.Add(SnapshotBuilder.Planned(1, parcelId: 1));

        // Act
        var result = await _service.Handle(ReportsQuery());

        // Assert
        var report = result.Value!.Items.Should().ContainSingle().Subject;
        report.ParcelName.Should().Be("Lote 3 Sur");
        report.FarmName.Should().Be("Parcela Norte");
    }

    [Fact]
    public async Task Handle_GetMissionReportsQuery_WhenParcelIsUnknown_ShouldFallBackToMissionLabelAsync()
    {
        // Arrange
        _flightService.Missions.Add(SnapshotBuilder.Planned(1, parcelId: 99));

        // Act
        var result = await _service.Handle(ReportsQuery());

        // Assert
        result.Value!.Items.Should().ContainSingle().Which.ParcelName.Should().Be("Parcela Norte");
    }

    [Fact]
    public async Task Handle_GetMissionReportsQuery_ShouldFetchEachDistinctParcelOnceAsync()
    {
        // Arrange
        _flightService.Missions.Add(SnapshotBuilder.Planned(1, parcelId: 5));
        _flightService.Missions.Add(SnapshotBuilder.Planned(2, parcelId: 5));
        _flightService.Missions.Add(SnapshotBuilder.Planned(3, parcelId: 6));

        // Act
        await _service.Handle(ReportsQuery());

        // Assert
        _fieldService.FetchedParcelIds.Should().BeEquivalentTo(new long[] { 5, 6 });
    }

    [Fact]
    public async Task Handle_GetMissionReportsQuery_WhenPaged_ShouldReturnRequestedPageAndTotalAsync()
    {
        // Arrange
        for (var i = 1; i <= 5; i++)
        {
            _flightService.Missions.Add(SnapshotBuilder.Planned(i, scheduledAt: SnapshotBuilder.Day.AddDays(-i)));
        }

        // Act
        var result = await _service.Handle(ReportsQuery(pagination: PaginationParameters.Create(1, 2)));

        // Assert
        result.Value!.TotalCount.Should().Be(5);
        result.Value.Items.Select(r => r.MissionId).Should().Equal(3, 4);
    }

    [Fact]
    public async Task Handle_GetMissionHistoryQuery_ShouldReturnSameOrderingAndFiltersAsync()
    {
        // Arrange
        _flightService.Missions.Add(SnapshotBuilder.Completed(1, scheduledAt: SnapshotBuilder.Day.AddDays(-3)));
        _flightService.Missions.Add(SnapshotBuilder.Planned(2));

        // Act
        var result = await _service.Handle(new GetMissionHistoryQuery(
            null, null, "COMPLETED", null, null, PaginationParameters.Unpaged));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Should().ContainSingle().Which.MissionId.Should().Be(1);
    }

    [Fact]
    public async Task Handle_GetMissionReportByIdQuery_WhenMissionExists_ShouldReturnReportAsync()
    {
        // Arrange
        _fieldService.Parcels[1] = new ParcelSnapshotDto(1, 1, 1, "Lote 3 Sur", "Maiz", 10m, true);
        _flightService.Missions.Add(SnapshotBuilder.Completed(7, treatedHectares: 4m, dose: 3m));

        // Act
        var result = await _service.Handle(new GetMissionReportByIdQuery(7));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.MissionId.Should().Be(7);
        result.Value.ParcelName.Should().Be("Lote 3 Sur");
        result.Value.AppliedVolumeLiters.Should().Be(12m);
    }

    [Fact]
    public async Task Handle_GetMissionReportByIdQuery_WhenMissionDoesNotExist_ShouldFailWithNotFoundAsync()
    {
        // Arrange & Act
        var result = await _service.Handle(new GetMissionReportByIdQuery(404));

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("MissionReportNotFound");
        result.Error.Type.Should().Be(ErrorType.NotFound);
    }
}
