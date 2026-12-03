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

public class ChemicalsControllerTests
{
    private readonly ChemicalsController _controller;

    public ChemicalsControllerTests()
    {
        var repository = new FakeChemicalRepository();
        var unitOfWork = new FakeInventoryUnitOfWork();
        _controller = new ChemicalsController(
            new ChemicalCommandService(repository, unitOfWork),
            new ChemicalQueryService(repository),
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
        typeof(ChemicalsController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateAndGetChemical_WithValidPayload_ShouldReturnCreatedThenOkAsync()
    {
        var createResult = await _controller.CreateChemicalAsync(
            new CreateChemicalResource("Glifosato", "herbicide", 75m, 15m, "2027-08-30"),
            CancellationToken.None);

        var created = createResult.Should().BeOfType<CreatedAtRouteResult>().Subject;
        var resource = created.Value.Should().BeOfType<ChemicalResource>().Subject;
        resource.Name.Should().Be("Glifosato");
        resource.Type.Should().Be("herbicide");

        var listResult = await _controller.GetChemicalsAsync("herbicide", CancellationToken.None);
        var okList = listResult.Should().BeOfType<OkObjectResult>().Subject;
        okList.Value.Should().BeAssignableTo<IEnumerable<ChemicalResource>>().Subject.Should().ContainSingle();
    }

    [Fact]
    public async Task GetAndCreateChemical_WithInvalidParameters_ShouldReturnBadRequestObjectResultAsync()
    {
        var badFilter = await _controller.GetChemicalsAsync("invalid-type", CancellationToken.None);
        var badType = await _controller.CreateChemicalAsync(
            new CreateChemicalResource("X", "unknown", 10m, 5m, "2027-01-01"),
            CancellationToken.None);
        var badDate = await _controller.CreateChemicalAsync(
            new CreateChemicalResource("X", "fungicide", 10m, 5m, "not-a-date"),
            CancellationToken.None);

        badFilter.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badType.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        badDate.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public async Task UpdateRestockAndDeleteChemical_ShouldHandleSuccessAndNotFoundAsync()
    {
        var created = ((CreatedAtRouteResult)await _controller.CreateChemicalAsync(
            new CreateChemicalResource("Cobre", "fungicide", 20m, 5m, "2027-12-01"),
            CancellationToken.None)).Value.Should().BeOfType<ChemicalResource>().Subject;

        var updateOk = await _controller.UpdateChemicalAsync(
            created.Id,
            new UpdateChemicalResource("Cobre Plus", "fungicide", 25m, 10m, "2028-01-01"),
            CancellationToken.None);
        var restockOk = await _controller.RestockChemicalAsync(created.Id, new RestockChemicalResource(15m), CancellationToken.None);
        var deleteOk = await _controller.DeleteChemicalAsync(created.Id, CancellationToken.None);
        var getDeleted = await _controller.GetChemicalByIdAsync(created.Id, CancellationToken.None);

        updateOk.Should().BeOfType<OkObjectResult>().Which.Value.Should().BeOfType<ChemicalResource>().Which.Name.Should().Be("Cobre Plus");
        restockOk.Should().BeOfType<OkObjectResult>().Which.Value.Should().BeOfType<ChemicalResource>().Which.StockLiters.Should().Be(40m);
        deleteOk.Should().BeOfType<NoContentResult>();
        getDeleted.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(StatusCodes.Status404NotFound);
    }
}
