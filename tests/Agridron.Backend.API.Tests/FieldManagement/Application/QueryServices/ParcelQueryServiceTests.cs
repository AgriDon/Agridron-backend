using Agridron.Backend.API.FieldManagement.Application.Internal.QueryServices;
using Agridron.Backend.API.FieldManagement.Domain.Model.Errors;
using Agridron.Backend.API.FieldManagement.Domain.Model.Aggregates;
using Agridron.Backend.API.FieldManagement.Domain.Model.Queries;
using Agridron.Backend.API.FieldManagement.Domain.Model.ValueObjects;
using Agridron.Backend.API.FieldManagement.Domain.Repositories;
using Agridron.Backend.API.Shared.Application.Model;
using Agridron.Backend.API.Shared.Domain.Model;
using Agridron.Backend.API.Tests.FieldManagement;

namespace Agridron.Backend.API.Tests.FieldManagement.Application.QueryServices;

public class ParcelQueryServiceTests
{
    private readonly InMemoryParcelRepository _parcelRepository = new();
    private readonly ParcelQueryService _queryService;

    public ParcelQueryServiceTests()
    {
        _queryService = new ParcelQueryService(_parcelRepository);
    }

    [Fact]
    public async Task Handle_WithCropFilter_ShouldReturnOnlyParcelsOfThatCropAsync()
    {
        // Arrange
        var parcelA = new Parcel(new FarmId(1), new CropId(1), "Lote A", TestGeometry.Square(-78.50, -0.20, -78.49, -0.19));
        var parcelB = new Parcel(new FarmId(1), new CropId(2), "Lote B", TestGeometry.Square(-78.50, -0.20, -78.49, -0.19));
        await _parcelRepository.AddAsync(parcelA);
        await _parcelRepository.AddAsync(parcelB);

        // Act
        var result = await _queryService.Handle(new GetParcelsByFarmIdQuery(
            FarmId: 1,
            Pagination: PaginationParameters.Unpaged,
            CropId: 2));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Should().ContainSingle();
        result.Value.Items.Should().OnlyContain(p => p.CropId == new CropId(2));
    }

    [Fact]
    public async Task Handle_WithStatusFilter_ShouldReturnOnlyActiveOrInactiveParcelsAsync()
    {
        // Arrange
        var parcel = new Parcel(new FarmId(1), new CropId(1), "Lote Activo", TestGeometry.Square(-78.50, -0.20, -78.49, -0.19));
        await _parcelRepository.AddAsync(parcel);
        parcel.Deactivate();

        // Act - active only
        var activeResult = await _queryService.Handle(new GetParcelsByFarmIdQuery(
            FarmId: 1,
            Pagination: PaginationParameters.Unpaged,
            Status: true));

        // Act - inactive only
        var inactiveResult = await _queryService.Handle(new GetParcelsByFarmIdQuery(
            FarmId: 1,
            Pagination: PaginationParameters.Unpaged,
            Status: false));

        // Assert
        activeResult.IsSuccess.Should().BeTrue();
        activeResult.Value!.Items.Should().BeEmpty();

        inactiveResult.IsSuccess.Should().BeTrue();
        inactiveResult.Value!.Items.Should().ContainSingle();
        inactiveResult.Value.Items.Should().OnlyContain(p => !p.IsActive);
    }

    [Fact]
    public async Task Handle_WithAreaRange_ShouldFilterByTreatedAreaAsync()
    {
        // Arrange - one large (~79 ha) and one small (~11 ha) parcel
        var large = new Parcel(new FarmId(1), new CropId(1), "Lote Grande", TestGeometry.Square(-78.50, -0.20, -78.492, -0.192));
        var small = new Parcel(new FarmId(1), new CropId(1), "Lote Pequeño", TestGeometry.Square(-78.50, -0.20, -78.497, -0.197));
        await _parcelRepository.AddAsync(large);
        await _parcelRepository.AddAsync(small);

        // Act - only parcels between 50 and 100 hectares
        var result = await _queryService.Handle(new GetParcelsByFarmIdQuery(
            FarmId: 1,
            Pagination: PaginationParameters.Unpaged,
            MinArea: 50m,
            MaxArea: 100m));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Should().ContainSingle();
        result.Value.Items.Should().OnlyContain(p => p.AreaHectares >= 50m && p.AreaHectares <= 100m);
    }

    [Fact]
    public async Task Handle_WithCropAndStatusFilters_ShouldCombineAsync()
    {
        // Arrange
        var parcel = new Parcel(new FarmId(1), new CropId(1), "Lote Conjunto", TestGeometry.Square(-78.50, -0.20, -78.49, -0.19));
        await _parcelRepository.AddAsync(parcel);
        parcel.Deactivate();

        // Act - crop 1 AND inactive
        var result = await _queryService.Handle(new GetParcelsByFarmIdQuery(
            FarmId: 1,
            Pagination: PaginationParameters.Unpaged,
            CropId: 1,
            Status: false));

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Should().ContainSingle();
        result.Value.Items.Should().OnlyContain(p => !p.IsActive);
    }

    [Fact]
    public async Task Handle_WithInvalidAreaRange_ShouldFailWithValidationErrorAsync()
    {
        // Arrange & Act
        var result = await _queryService.Handle(new GetParcelsByFarmIdQuery(
            FarmId: 1,
            Pagination: PaginationParameters.Unpaged,
            MinArea: 100m,
            MaxArea: 10m));

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("ParcelAreaRangeInvalid");
        result.Error.Type.Should().Be(ErrorType.Validation);
    }

    /// <summary>
    ///     In-memory parcel repository used by the query service unit tests.
    /// </summary>
    private sealed class InMemoryParcelRepository : IParcelRepository
    {
        private readonly List<Parcel> _items = [];
        private long _nextId = 1;

        public Task AddAsync(Parcel entity, CancellationToken cancellationToken = default)
        {
            if (entity.Id.Value <= 0)
            {
                TestGeometry.WithId(entity, new ParcelId(_nextId++));
            }

            _items.Add(entity);
            return Task.CompletedTask;
        }

        public Task<Parcel?> FindByIdAsync(long id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.FirstOrDefault(p => p.Id.Value == id));

        public void Update(Parcel entity)
        {
        }

        public void Remove(Parcel entity) => _items.Remove(entity);

        public Task<IEnumerable<Parcel>> ListAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IEnumerable<Parcel>>(_items.ToList());

        public Task<IReadOnlyList<Parcel>> ListByFarmIdAsync(
            FarmId farmId,
            bool onlyActive = true,
            CancellationToken cancellationToken = default)
        {
            var query = _items.Where(p => p.FarmId == farmId);
            if (onlyActive)
            {
                query = query.Where(p => p.IsActive);
            }

            return Task.FromResult<IReadOnlyList<Parcel>>(query.OrderBy(p => p.Name).ToList());
        }

        public Task<int> CountByFarmIdAsync(
            FarmId farmId,
            bool onlyActive = true,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.Count(p => p.FarmId == farmId && (!onlyActive || p.IsActive)));

        public Task<int> CountByCropIdAsync(
            CropId cropId,
            bool onlyActive = true,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.Count(p => p.CropId == cropId && (!onlyActive || p.IsActive)));
    }
}
