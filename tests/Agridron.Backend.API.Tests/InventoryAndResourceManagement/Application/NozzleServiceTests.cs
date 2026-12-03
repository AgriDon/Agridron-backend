using Agridron.Backend.API.InventoryAndResourceManagement.Application.Internal.CommandServices;
using Agridron.Backend.API.InventoryAndResourceManagement.Application.Internal.QueryServices;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.Commands;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.Errors;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.Queries;
using Agridron.Backend.API.InventoryAndResourceManagement.Domain.Model.ValueObjects.ValueObjects;
using Agridron.Backend.API.Tests.InventoryAndResourceManagement.Application.Fakes;

namespace Agridron.Backend.API.Tests.InventoryAndResourceManagement.Application;

public class NozzleServiceTests
{
    private readonly FakeNozzleRepository _repository = new();
    private readonly FakeInventoryUnitOfWork _unitOfWork = new();
    private readonly NozzleCommandService _commandService;
    private readonly NozzleQueryService _queryService;

    public NozzleServiceTests()
    {
        _commandService = new NozzleCommandService(_repository, _unitOfWork);
        _queryService = new NozzleQueryService(_repository);
    }

    [Fact]
    public async Task Handle_CreateNozzle_WithValidData_ShouldPersistAndReturnSuccessAsync()
    {
        var result = await _commandService.Handle(new CreateNozzleCommand(NozzleType.FlatFan, 2.5m, 12, NozzleStatus.Good));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Value.Should().Be(1);
        result.Value.Type.Should().Be(NozzleType.FlatFan);
        result.Value.Status.Should().Be(NozzleStatus.Good);
        _unitOfWork.CompletedCalls.Should().Be(1);
    }

    [Fact]
    public async Task Handle_CreateNozzle_WithNonPositiveDiameter_ShouldReturnValidationFailureAsync()
    {
        var result = await _commandService.Handle(new CreateNozzleCommand(NozzleType.HollowCone, 0m, 5, NozzleStatus.Good));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(InventoryErrors.NozzleDiameterInvalid);
        _unitOfWork.CompletedCalls.Should().Be(0);
    }

    [Fact]
    public async Task Handle_UpdateAndToggleNozzle_ShouldPersistChangesAsync()
    {
        var created = await _commandService.Handle(new CreateNozzleCommand(NozzleType.FlatFan, 1.5m, 10, NozzleStatus.Good));

        var updated = await _commandService.Handle(
            new UpdateNozzleCommand(created.Value!.Id.Value, NozzleType.HollowCone, 3.0m, 8, NozzleStatus.Good));
        var toggled = await _commandService.Handle(new ToggleNozzleStatusCommand(created.Value.Id.Value));

        updated.IsSuccess.Should().BeTrue();
        updated.Value!.DiameterMm.Should().Be(3.0m);
        toggled.IsSuccess.Should().BeTrue();
        toggled.Value!.Status.Should().Be(NozzleStatus.Worn);
    }

    [Fact]
    public async Task Handle_DeleteNozzle_WhenActive_ShouldSoftDeleteAndHideFromQueriesAsync()
    {
        var created = await _commandService.Handle(new CreateNozzleCommand(NozzleType.FlatFan, 2.0m, 4, NozzleStatus.Good));

        var deleted = await _commandService.Handle(new DeleteNozzleCommand(created.Value!.Id.Value));
        var getById = await _queryService.Handle(new GetNozzleByIdQuery(created.Value.Id.Value));
        var deleteAgain = await _commandService.Handle(new DeleteNozzleCommand(created.Value.Id.Value));

        deleted.IsSuccess.Should().BeTrue();
        getById.IsFailure.Should().BeTrue();
        getById.Error!.Code.Should().Be("NozzleNotFound");
        deleteAgain.IsFailure.Should().BeTrue();
        deleteAgain.Error!.Code.Should().Be("NozzleNotFound");
    }

    [Fact]
    public async Task Handle_GetAllNozzles_WithStatusFilter_ShouldFilterActiveNozzlesAsync()
    {
        await _commandService.Handle(new CreateNozzleCommand(NozzleType.FlatFan, 1.5m, 6, NozzleStatus.Good));
        await _commandService.Handle(new CreateNozzleCommand(NozzleType.HollowCone, 2.0m, 3, NozzleStatus.Worn));

        var all = await _queryService.Handle(new GetAllNozzlesQuery(null));
        var wornOnly = await _queryService.Handle(new GetAllNozzlesQuery(NozzleStatus.Worn));

        all.IsSuccess.Should().BeTrue();
        all.Value.Should().HaveCount(2);
        wornOnly.IsSuccess.Should().BeTrue();
        wornOnly.Value.Should().ContainSingle().Which.Type.Should().Be(NozzleType.HollowCone);
    }
}
