using Agridron.Backend.API.Shared.Application.Model;
using Agridron.Backend.API.Shared.Domain.Repositories;
using Agridron.Backend.API.WeatherIntegration.Application.Internal.CommandServices;
using Agridron.Backend.API.WeatherIntegration.Application.Internal.QueryServices;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Aggregates;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Commands;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Queries;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;
using Agridron.Backend.API.WeatherIntegration.Domain.Repositories;

namespace Agridron.Backend.API.Tests.WeatherIntegration.Application;

public class WeatherRecordServicesTests
{
    [Fact]
    public async Task CommandService_ShouldPersistRecordAndCompleteUnitOfWork_WhenValidAndUnique()
    {
        var repository = new InMemoryWeatherRecordRepository();
        var unitOfWork = new FakeUnitOfWork();
        var service = new WeatherRecordCommandService(repository, unitOfWork);
        var command = new CreateWeatherRecordCommand(
            MissionId: 10,
            MissionCode: "MIS-010",
            ParcelId: 2,
            ParcelName: "Lote Sur",
            Latitude: -14.07,
            Longitude: -75.73,
            Temperature: 23.5,
            Humidity: 68,
            WindSpeed: 8.0,
            Precipitation: 0,
            PrecipitationProbability: 15,
            ObservedAt: DateTimeOffset.UtcNow);

        var result = await service.Handle(command);

        result.IsSuccess.Should().BeTrue();
        result.Value!.MissionId.Should().Be(10);
        result.Value.AlertLevel.Should().Be(AlertLevel.Favorable);
        repository.Records.Should().HaveCount(1);
        unitOfWork.CompleteCalls.Should().Be(1);
    }

    [Fact]
    public async Task CommandService_ShouldFailWithConflict_WhenMissionAlreadyHasWeatherRecord()
    {
        var repository = new InMemoryWeatherRecordRepository();
        repository.Records.Add(CreateRecord(missionId: 10));
        var unitOfWork = new FakeUnitOfWork();
        var service = new WeatherRecordCommandService(repository, unitOfWork);
        var command = new CreateWeatherRecordCommand(
            10, "MIS-010", 2, "Lote Sur", -14.07, -75.73, 24, 65, 5, 0, 10, DateTimeOffset.UtcNow);

        var result = await service.Handle(command);

        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("WeatherRecordAlreadyExists");
        unitOfWork.CompleteCalls.Should().Be(0);
    }

    [Fact]
    public async Task CommandService_ShouldFailWithDomainError_WhenCommandHasInvalidValues()
    {
        var repository = new InMemoryWeatherRecordRepository();
        var unitOfWork = new FakeUnitOfWork();
        var service = new WeatherRecordCommandService(repository, unitOfWork);
        var command = new CreateWeatherRecordCommand(
            0, "MIS-010", 2, "Lote Sur", -14.07, -75.73, 24, 65, 5, 0, 10, DateTimeOffset.UtcNow);

        var result = await service.Handle(command);

        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("MissionIdInvalid");
        unitOfWork.CompleteCalls.Should().Be(0);
    }

    [Fact]
    public async Task QueryService_ShouldReturnNotFound_WhenRecordDoesNotExist()
    {
        var repository = new InMemoryWeatherRecordRepository();
        var service = new WeatherRecordQueryService(repository);

        var result = await service.Handle(new GetWeatherRecordByIdQuery(99));

        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("WeatherRecordNotFound");
    }

    [Fact]
    public async Task QueryService_ShouldReturnValidationFailure_WhenDateRangeIsInverted()
    {
        var repository = new InMemoryWeatherRecordRepository();
        var service = new WeatherRecordQueryService(repository);
        var from = DateTimeOffset.UtcNow;
        var to = from.AddDays(-1);
        var query = new GetAllWeatherRecordsQuery(from, to, null, PaginationParameters.Create(1, 10));

        var result = await service.Handle(query);

        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("DateRangeInvalid");
    }

    [Fact]
    public async Task QueryService_ShouldReturnFilteredPagedRecords_WhenQueryIsValid()
    {
        var repository = new InMemoryWeatherRecordRepository();
        repository.Records.Add(CreateRecord(missionId: 1, windSpeed: 6));
        repository.Records.Add(CreateRecord(missionId: 2, windSpeed: 18));
        var service = new WeatherRecordQueryService(repository);
        var query = new GetAllWeatherRecordsQuery(null, null, AlertLevel.High, PaginationParameters.Create(0, 5));

        var result = await service.Handle(query);

        result.IsSuccess.Should().BeTrue();
        result.Value!.TotalCount.Should().Be(1);
        result.Value.Items.Should().ContainSingle(r => r.MissionId == 2);
    }

    private static WeatherRecord CreateRecord(long missionId, double windSpeed = 6) =>
        new(missionId, $"MIS-{missionId:000}", 1, "Lote 1", -14.0, -75.7, 24, 65, windSpeed, 0, 10, DateTimeOffset.UtcNow);

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int CompleteCalls { get; private set; }

        public Task CompleteAsync(CancellationToken cancellationToken = default)
        {
            CompleteCalls++;
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryWeatherRecordRepository : IWeatherRecordRepository
    {
        public List<WeatherRecord> Records { get; } = [];

        public Task AddAsync(WeatherRecord entity, CancellationToken cancellationToken = default)
        {
            Records.Add(entity);
            return Task.CompletedTask;
        }

        public Task<WeatherRecord?> FindByIdAsync(long id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Records.FirstOrDefault(r => r.MissionId == id));

        public void Update(WeatherRecord entity)
        {
        }

        public void Remove(WeatherRecord entity) => Records.Remove(entity);

        public Task<IEnumerable<WeatherRecord>> ListAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IEnumerable<WeatherRecord>>(Records);

        public Task<bool> ExistsByMissionIdAsync(long missionId, CancellationToken cancellationToken = default) =>
            Task.FromResult(Records.Any(r => r.MissionId == missionId));

        public Task<int> CountAsync(
            DateTimeOffset? from,
            DateTimeOffset? to,
            AlertLevel? alertLevel,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(ApplyFilter(from, to, alertLevel).Count());

        public Task<IReadOnlyList<WeatherRecord>> ListAsync(
            DateTimeOffset? from,
            DateTimeOffset? to,
            AlertLevel? alertLevel,
            int skip,
            int? take,
            CancellationToken cancellationToken = default)
        {
            IEnumerable<WeatherRecord> query = ApplyFilter(from, to, alertLevel)
                .OrderByDescending(r => r.RecordedAt)
                .Skip(skip);
            if (take.HasValue)
            {
                query = query.Take(take.Value);
            }

            return Task.FromResult<IReadOnlyList<WeatherRecord>>(query.ToList());
        }

        private IEnumerable<WeatherRecord> ApplyFilter(DateTimeOffset? from, DateTimeOffset? to, AlertLevel? alertLevel)
        {
            IEnumerable<WeatherRecord> query = Records;
            if (from.HasValue) query = query.Where(r => r.RecordedAt >= from.Value);
            if (to.HasValue) query = query.Where(r => r.RecordedAt <= to.Value);
            if (alertLevel.HasValue) query = query.Where(r => r.AlertLevel == alertLevel.Value);
            return query;
        }
    }
}
