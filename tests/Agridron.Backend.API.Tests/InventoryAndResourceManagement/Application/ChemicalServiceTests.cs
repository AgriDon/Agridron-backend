using Agridron.Backend.API.InventoryAndResourceManagement.Application.Internal.CommandServices;
using Agridron.Backend.API.InventoryAndResourceManagement.Application.Internal.QueryServices;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.Commands;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.Errors;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.Queries;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.ValueObjects.ValueObjects;
using Agridron.Backend.API.Tests.InventoryAndResourceManagement.Application.Fakes;

namespace Agridron.Backend.API.Tests.InventoryAndResourceManagement.Application;

public class ChemicalServiceTests
{
    private readonly FakeChemicalRepository _repository = new();
    private readonly FakeInventoryUnitOfWork _unitOfWork = new();
    private readonly ChemicalCommandService _commandService;
    private readonly ChemicalQueryService _queryService;

    public ChemicalServiceTests()
    {
        _commandService = new ChemicalCommandService(_repository, _unitOfWork);
        _queryService = new ChemicalQueryService(_repository);
    }

    [Fact]
    public async Task Handle_CreateChemical_WithValidData_ShouldPersistAndReturnSuccessAsync()
    {
        var command = new CreateChemicalCommand(
            "Glifosato 48%",
            ChemicalType.Herbicide,
            80m,
            20m,
            new DateOnly(2027, 6, 15));

        var result = await _commandService.Handle(command);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Value.Should().Be(1);
        result.Value.Name.Should().Be("Glifosato 48%");
        result.Value.IsActive.Should().BeTrue();
        _unitOfWork.CompletedCalls.Should().Be(1);
    }

    [Fact]
    public async Task Handle_CreateChemical_WithEmptyName_ShouldReturnValidationFailureAsync()
    {
        var command = new CreateChemicalCommand(
            "   ",
            ChemicalType.Fungicide,
            10m,
            5m,
            new DateOnly(2027, 1, 1));

        var result = await _commandService.Handle(command);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(InventoryErrors.ChemicalNameRequired);
        _unitOfWork.CompletedCalls.Should().Be(0);
    }

    [Fact]
    public async Task Handle_UpdateChemical_WhenActive_ShouldUpdateDetailsAsync()
    {
        var created = await _commandService.Handle(
            new CreateChemicalCommand("Inicial", ChemicalType.Herbicide, 50m, 10m, new DateOnly(2027, 3, 1)));

        var updated = await _commandService.Handle(
            new UpdateChemicalCommand(created.Value!.Id.Value, "Actualizado", ChemicalType.Fertilizer, 95m, 25m, new DateOnly(2028, 1, 10)));

        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Name.Should().Be("Actualizado");
        updated.Value.Type.Should().Be(ChemicalType.Fertilizer);
        updated.Value.StockLiters.Should().Be(95m);
    }

    [Fact]
    public async Task Handle_UpdateChemical_WhenMissingOrInactive_ShouldReturnNotFoundAsync()
    {
        var created = await _commandService.Handle(
            new CreateChemicalCommand("Temporal", ChemicalType.Insecticide, 30m, 10m, new DateOnly(2027, 4, 1)));
        await _commandService.Handle(new DeleteChemicalCommand(created.Value!.Id.Value));

        var updateMissing = await _commandService.Handle(
            new UpdateChemicalCommand(999, "X", ChemicalType.Herbicide, 10m, 5m, new DateOnly(2027, 4, 1)));
        var updateInactive = await _commandService.Handle(
            new UpdateChemicalCommand(created.Value.Id.Value, "X", ChemicalType.Herbicide, 10m, 5m, new DateOnly(2027, 4, 1)));

        updateMissing.IsFailure.Should().BeTrue();
        updateMissing.Error!.Code.Should().Be("ChemicalNotFound");
        updateInactive.IsFailure.Should().BeTrue();
        updateInactive.Error!.Code.Should().Be("ChemicalNotFound");
    }

    [Fact]
    public async Task Handle_DeleteChemical_WhenActive_ShouldSoftDeleteAsync()
    {
        var created = await _commandService.Handle(
            new CreateChemicalCommand("Fungicida", ChemicalType.Fungicide, 40m, 10m, new DateOnly(2027, 8, 1)));

        var deleteResult = await _commandService.Handle(new DeleteChemicalCommand(created.Value!.Id.Value));
        var queryResult = await _queryService.Handle(new GetChemicalByIdQuery(created.Value.Id.Value));

        deleteResult.IsSuccess.Should().BeTrue();
        created.Value.IsActive.Should().BeFalse();
        queryResult.IsFailure.Should().BeTrue();
        queryResult.Error!.Code.Should().Be("ChemicalNotFound");
    }

    [Fact]
    public async Task Handle_RestockChemical_WithValidAndInvalidAmounts_ShouldBehaveCorrectlyAsync()
    {
        var created = await _commandService.Handle(
            new CreateChemicalCommand("Abamectina", ChemicalType.Insecticide, 15m, 20m, new DateOnly(2027, 9, 1)));

        var restockOk = await _commandService.Handle(new RestockChemicalCommand(created.Value!.Id.Value, 25m));
        var restockBad = await _commandService.Handle(new RestockChemicalCommand(created.Value.Id.Value, 0m));

        restockOk.IsSuccess.Should().BeTrue();
        restockOk.Value!.StockLiters.Should().Be(40m);
        restockBad.IsFailure.Should().BeTrue();
        restockBad.Error.Should().Be(InventoryErrors.ChemicalRestockAmountInvalid);
    }

    [Fact]
    public async Task Handle_GetAllChemicals_WithOptionalTypeFilter_ShouldReturnMatchingActiveItemsAsync()
    {
        var first = await _commandService.Handle(
            new CreateChemicalCommand("Herb A", ChemicalType.Herbicide, 50m, 10m, new DateOnly(2027, 5, 1)));
        await _commandService.Handle(
            new CreateChemicalCommand("Fung B", ChemicalType.Fungicide, 60m, 10m, new DateOnly(2027, 5, 1)));
        await _commandService.Handle(new DeleteChemicalCommand(first.Value!.Id.Value));

        var allActive = await _queryService.Handle(new GetAllChemicalsQuery(null));
        var onlyHerbicides = await _queryService.Handle(new GetAllChemicalsQuery(ChemicalType.Herbicide));

        allActive.IsSuccess.Should().BeTrue();
        allActive.Value.Should().ContainSingle().Which.Name.Should().Be("Fung B");
        onlyHerbicides.IsSuccess.Should().BeTrue();
        onlyHerbicides.Value.Should().BeEmpty();
    }
}
