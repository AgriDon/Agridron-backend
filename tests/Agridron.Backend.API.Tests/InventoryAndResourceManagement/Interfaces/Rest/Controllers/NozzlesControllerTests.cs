using Agridron.Backend.API.InventoryAndResourceManagement.Application.Internal.CommandServices;
using Agridron.Backend.API.InventoryAndResourceManagement.Application.Internal.QueryServices;
using Agridron.Backend.API.InventoryAndResourceManagement.Interfaces.Rest.Controllers;
using Agridron.Backend.API.InventoryAndResourceManagement.Interfaces.Rest.Resources;
using Agridron.Backend.API.Shared.Interfaces.Rest.ProblemDetails;
using Agridron.Backend.API.Tests.InventoryAndResourceManagement.Application.Fakes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Agridron.Backend.API.Tests.InventoryAndResourceManagement.Interfaces.Rest.Controllers;

public class NozzlesControllerTests
{
    private readonly NozzlesController _controller;

    public NozzlesControllerTests()
    {
        var repository = new FakeNozzleRepository();
        var unitOfWork = new FakeInventoryUnitOfWork();
        _controller = new NozzlesController(
            new NozzleCommandService(repository, unitOfWork),
            new NozzleQueryService(repository),
            new ProblemDetailsFactory(null!, null!, null!))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [Fact]
    public void Controller_ShouldRequireAuthorization()
    {
        typeof(NozzlesController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateAndGetNozzles_WithValidPayload_ShouldReturnCreatedThenOkAsync()
    {
        var createResult = await _controller.CreateNozzleAsync(
            new CreateNozzleResource("flat-fan", 2.0m, 10, "good"),
            CancellationToken.None);

        var created = createResult.Should().BeOfType<CreatedAtRouteResult>().Subject;
        var resource = created.Value.Should().BeOfType<NozzleResource>().Subject;
        resource.Type.Should().Be("flat-fan");
        resource.Status.Should().Be("good");

        var listResult = await _controller.GetNozzlesAsync("good", CancellationToken.None);
        var okList = listResult.Should().BeOfType<OkObjectResult>().Subject;
        okList.Value.Should().BeAssignableTo<IEnumerable<NozzleResource>>().Subject.Should().ContainSingle();
    }

    [Fact]
    public async Task GetAndCreateNozzle_WithInvalidValues_ShouldReturnBadRequestObjectResultAsync()
    {
        var badStatusFilter = await _controller.GetNozzlesAsync("broken", CancellationToken.None);
        var badType = await _controller.CreateNozzleAsync(
            new CreateNozzleResource("cone", 2.0m, 5, "good"),
            CancellationToken.None);
        var badStatus = await _controller.CreateNozzleAsync(
            new CreateNozzleResource("hollow-cone", 2.0m, 5, "damaged"),
            CancellationToken.None);

        badStatusFilter.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badType.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badStatus.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public async Task UpdateToggleAndDeleteNozzle_ShouldHandleSuccessAndNotFoundAsync()
    {
        var created = ((CreatedAtRouteResult)await _controller.CreateNozzleAsync(
            new CreateNozzleResource("hollow-cone", 1.8m, 6, null),
            CancellationToken.None)).Value.Should().BeOfType<NozzleResource>().Subject;

        var toggled = await _controller.ToggleNozzleStatusAsync(created.Id, CancellationToken.None);
        var updated = await _controller.UpdateNozzleAsync(
            created.Id,
            new UpdateNozzleResource("flat-fan", 2.2m, 8, "worn"),
            CancellationToken.None);
        var deleted = await _controller.DeleteNozzleAsync(created.Id, CancellationToken.None);
        var getDeleted = await _controller.GetNozzleByIdAsync(created.Id, CancellationToken.None);

        toggled.Should().BeOfType<OkObjectResult>().Which.Value.Should().BeOfType<NozzleResource>().Which.Status.Should().Be("worn");
        updated.Should().BeOfType<OkObjectResult>().Which.Value.Should().BeOfType<NozzleResource>().Which.DiameterMm.Should().Be(2.2m);
        deleted.Should().BeOfType<NoContentResult>();
        getDeleted.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(StatusCodes.Status404NotFound);
    }
}
