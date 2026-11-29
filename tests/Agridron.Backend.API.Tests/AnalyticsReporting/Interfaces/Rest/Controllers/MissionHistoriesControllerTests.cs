using Agridron.Backend.API.AnalyticsReporting.Application.QueryServices;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Errors;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Queries;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ValueObjects;
using Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Controllers;
using Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Resources;
using Agridron.Backend.API.Shared.Application.Model;
using Agridron.Backend.API.Shared.Domain.Model;
using Agridron.Backend.API.Shared.Interfaces.Rest.ProblemDetails;
using Agridron.Backend.API.Tests.AnalyticsReporting.Application.Fakes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Agridron.Backend.API.Tests.AnalyticsReporting.Interfaces.Rest.Controllers;

public class MissionHistoriesControllerTests
{
    private readonly FakeMissionReportQueryService _queryService = new();
    private readonly MissionHistoriesController _controller;

    public MissionHistoriesControllerTests()
    {
        _controller = new MissionHistoriesController(_queryService, new ProblemDetailsFactory(null!, null!, null!))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [Fact]
    public async Task GetMissionHistoriesAsync_ShouldReturnOkWithMissionHistories()
    {
        // Arrange
        var report = new MissionReport(
            2,
            "MS-002",
            1,
            2,
            null,
            "Parcela Norte",
            "Lote 3 Sur",
            "Maiz",
            new DateTimeOffset(2026, 11, 10, 8, 0, 0, TimeSpan.Zero),
            ReportStatus.Planned,
            "Planned",
            10m,
            "Carlos Mendoza",
            "Fungicida",
            "Fungicida 48%",
            2.5m,
            0m,
            0,
            null,
            null,
            null,
            0m);

        _queryService.GetMissionHistoryHandler = (_, _) => Task.FromResult(
            Result<PagedResult<MissionReport>>.Success(PagedResult<MissionReport>.Create([report], 1, PaginationParameters.Unpaged)));

        // Act
        var result = await _controller.GetMissionHistoriesAsync(
            new DateOnly(2026, 11, 10),
            new DateOnly(2026, 11, 10),
            "PLANNED",
            null,
            null,
            null,
            null,
            CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var items = okResult.Value.Should().BeAssignableTo<IEnumerable<MissionHistoryResource>>().Subject;
        items.Should().ContainSingle();
        items.Should().ContainSingle().Which.Status.Should().Be("PLANNED");
        items.Should().ContainSingle().Which.Id.Should().Be(2);
    }

    [Fact]
    public async Task GetMissionHistoriesAsync_WhenQueryFails_ShouldReturnBadRequest()
    {
        // Arrange
        _queryService.GetMissionHistoryHandler = (_, _) => Task.FromResult(
            Result<PagedResult<MissionReport>>.Failure(AnalyticsReportingErrors.InvalidDateRange));

        // Act
        var result = await _controller.GetMissionHistoriesAsync(
            new DateOnly(2026, 11, 10),
            new DateOnly(2026, 11, 1),
            null,
            null,
            null,
            null,
            null,
            CancellationToken.None);

        // Assert
        var statusCodeResult = result.Should().BeOfType<StatusCodeResult>().Subject;
        statusCodeResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }
}
