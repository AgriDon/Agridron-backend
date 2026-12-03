using Agridron.Backend.API.FlightOperations.Application.ACL;
using Agridron.Backend.API.FlightOperations.Application.Internal.QueryServices;
using Agridron.Backend.API.FlightOperations.Domain.Model.Aggregates;
using Agridron.Backend.API.FlightOperations.Interfaces.ACL;
using Agridron.Backend.API.Tests.FlightOperations.Application.Fakes;

namespace Agridron.Backend.API.Tests.FlightOperations.Application;

public class FlightOperationsContextFacadeTests
{
    private readonly FakeMissionRepository _missionRepository = new();
    private readonly FlightOperationsContextFacade _facade;

    public FlightOperationsContextFacadeTests()
    {
        _facade = new FlightOperationsContextFacade(new MissionQueryService(_missionRepository));
    }

    [Fact]
    public async Task FetchMissionsAsync_WhenFilterIsEmpty_ShouldReturnEveryActiveMissionAsync()
    {
        // Arrange
        await _missionRepository.AddAsync(NewMission("MS-001"));
        await _missionRepository.AddAsync(NewMission("MS-002"));

        // Act
        var snapshots = await _facade.FetchMissionsAsync(new MissionSnapshotFilter());

        // Assert
        snapshots.Should().HaveCount(2);
        snapshots.Select(s => s.Code).Should().BeEquivalentTo("MS-001", "MS-002");
    }

    [Fact]
    public async Task FetchMissionsAsync_WhenMissionIsInactive_ShouldExcludeItAsync()
    {
        // Arrange
        var inactive = NewMission("MS-INACTIVE");
        inactive.Deactivate();
        await _missionRepository.AddAsync(inactive);
        await _missionRepository.AddAsync(NewMission("MS-ACTIVE"));

        // Act
        var snapshots = await _facade.FetchMissionsAsync(new MissionSnapshotFilter());

        // Assert
        snapshots.Should().ContainSingle().Which.Code.Should().Be("MS-ACTIVE");
    }

    [Fact]
    public async Task FetchMissionsAsync_WhenStatusIsCompleted_ShouldReturnOnlyCompletedMissionsAsync()
    {
        // Arrange
        var completed = NewMission("MS-DONE");
        completed.Start(DateTimeOffset.UtcNow.AddHours(-2));
        completed.Complete(DateTimeOffset.UtcNow, 4.5m);
        await _missionRepository.AddAsync(completed);
        await _missionRepository.AddAsync(NewMission("MS-PLANNED"));

        // Act
        var snapshots = await _facade.FetchMissionsAsync(new MissionSnapshotFilter(Status: "Completed"));

        // Assert
        snapshots.Should().ContainSingle();
        snapshots[0].Code.Should().Be("MS-DONE");
        snapshots[0].Status.Should().Be("Completed");
    }

    [Fact]
    public async Task FetchMissionsAsync_WhenFarmIdIsGiven_ShouldReturnOnlyThatFarmAsync()
    {
        // Arrange
        await _missionRepository.AddAsync(NewMission("MS-F1", farmId: 1));
        await _missionRepository.AddAsync(NewMission("MS-F2", farmId: 2));

        // Act
        var snapshots = await _facade.FetchMissionsAsync(new MissionSnapshotFilter(FarmId: 2));

        // Assert
        snapshots.Should().ContainSingle().Which.Code.Should().Be("MS-F2");
    }

    [Fact]
    public async Task FetchMissionsAsync_WhenDateRangeIsGiven_ShouldReturnOnlyMissionsInsideItAsync()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        await _missionRepository.AddAsync(NewMission("MS-OLD", scheduledAt: now.AddDays(-30)));
        await _missionRepository.AddAsync(NewMission("MS-RECENT", scheduledAt: now.AddDays(-2)));

        // Act
        var snapshots = await _facade.FetchMissionsAsync(
            new MissionSnapshotFilter(From: now.AddDays(-7), To: now));

        // Assert
        snapshots.Should().ContainSingle().Which.Code.Should().Be("MS-RECENT");
    }

    [Fact]
    public async Task FetchMissionByIdAsync_WhenMissionExists_ShouldMapEveryFieldAsync()
    {
        // Arrange
        var scheduledAt = new DateTimeOffset(2026, 11, 7, 6, 0, 0, TimeSpan.Zero);
        var mission = new Mission(
            "MS-MAP",
            1,
            5,
            "Lote 3",
            "Uva",
            scheduledAt,
            12.5m,
            "Carlos Mendoza",
            "Fungicida",
            "Fungicida 48%",
            2.5m,
            "Aplicacion preventiva");
        mission.Start(scheduledAt);
        mission.Complete(scheduledAt.AddHours(3), 12m);
        await _missionRepository.AddAsync(mission);

        // Act
        var snapshot = await _facade.FetchMissionByIdAsync(mission.Id.Value);

        // Assert
        snapshot.Should().NotBeNull();
        snapshot!.MissionId.Should().Be(mission.Id.Value);
        snapshot.Code.Should().Be("MS-MAP");
        snapshot.FarmId.Should().Be(1);
        snapshot.ParcelId.Should().Be(5);
        snapshot.FarmArea.Should().Be("Lote 3");
        snapshot.CropType.Should().Be("Uva");
        snapshot.OperatorName.Should().Be("Carlos Mendoza");
        snapshot.TreatmentType.Should().Be("Fungicida");
        snapshot.ProductName.Should().Be("Fungicida 48%");
        snapshot.ProductDose.Should().Be(2.5m);
        snapshot.Status.Should().Be("Completed");
        snapshot.ScheduledAt.Should().Be(scheduledAt);
        snapshot.PlannedAreaHectares.Should().Be(12.5m);
        snapshot.TreatedAreaHectares.Should().Be(12m);
        snapshot.Progress.Should().Be(100);
        snapshot.StartedAt.Should().Be(scheduledAt);
        snapshot.CompletedAt.Should().Be(scheduledAt.AddHours(3));
    }

    [Fact]
    public async Task FetchMissionByIdAsync_WhenMissionDoesNotExist_ShouldReturnNullAsync()
    {
        // Arrange & Act
        var snapshot = await _facade.FetchMissionByIdAsync(999);

        // Assert
        snapshot.Should().BeNull();
    }

    private static Mission NewMission(string code, long farmId = 1, DateTimeOffset? scheduledAt = null) =>
        new(code, farmId, 1, "Parcela Norte", "Maiz", scheduledAt ?? DateTimeOffset.UtcNow, 5m);
}
