using Agridron.Backend.API.AnalyticsReporting.Application.QueryServices;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Queries;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ValueObjects;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Errors;
using Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Controllers;
using Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Resources;
using Agridron.Backend.API.Shared.Application.Model;
using Agridron.Backend.API.Shared.Domain.Model;
using Agridron.Backend.API.Shared.Interfaces.Rest.ProblemDetails;
using Agridron.Backend.API.Tests.AnalyticsReporting.Application.Fakes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Agridron.Backend.API.Tests.AnalyticsReporting.Interfaces.Rest.Controllers;

public class MissionReportsControllerTests
{
    private readonly FakeMissionReportQueryService _queryService = new();
    private readonly MissionReportsController _controller;

    public MissionReportsControllerTests()
    {
        _controller = new MissionReportsController(_queryService, new ProblemDetailsFactory(null!, null!, null!))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [Fact]
    public async Task GetMissionReportsAsync_ShouldReturnOkWithMissionReports()
    {
        // Arrange
        var report = new MissionReport(
            1,
            "MS-001",
            1,
            1,
            null,
            "Parcela Norte",
            "Lote 3 Sur",
            "Maiz",
            new DateTimeOffset(2026, 11, 10, 8, 0, 0, TimeSpan.Zero),
            ReportStatus.Completed,
            "Completed",
            8m,
            "Carlos Mendoza",
            "Fungicida",
            "Fungicida 48%",
            2.5m,
            20m,
            100,
            "Nota",
            null,
            null,
            2m);

        _queryService.GetMissionReportsHandler = (_, _) => Task.FromResult(
            Result<PagedResult<MissionReport>>.Success(PagedResult<MissionReport>.Create([report], 1, PaginationParameters.Unpaged)));

        // Act
        var result = await _controller.GetMissionReportsAsync(
            new DateOnly(2026, 11, 10),
            new DateOnly(2026, 11, 10),
            "COMPLETED",
            1,
            1,
            null,
            null,
            CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var items = okResult.Value.Should().BeAssignableTo<IEnumerable<MissionReportResource>>().Subject;
        items.Should().ContainSingle();
        items.Should().ContainSingle().Which.Status.Should().Be("COMPLETED");
        items.Should().ContainSingle().Which.AppliedVolume.Should().Be(20m);
    }

    [Fact]
    public async Task GetMissionReportsAsync_WhenQueryFails_ShouldReturnBadRequest()
    {
        // Arrange
        _queryService.GetMissionReportsHandler = (_, _) => Task.FromResult(
            Result<PagedResult<MissionReport>>.Failure(AnalyticsReportingErrors.InvalidStatusFilter("bogus")));

        // Act
        var result = await _controller.GetMissionReportsAsync(
            null,
            null,
            "bogus",
            null,
            null,
            null,
            null,
            CancellationToken.None);

        // Assert
        var statusCodeResult = result.Should().BeOfType<StatusCodeResult>().Subject;
        statusCodeResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public async Task GetMissionReportByMissionIdAsync_WhenMissionExists_ShouldReturnOk()
    {
        // Arrange
        var report = new MissionReport(
            7,
            "MS-007",
            2,
            3,
            null,
            "Parcela Norte",
            "Lote 3 Sur",
            "Maiz",
            new DateTimeOffset(2026, 11, 10, 8, 0, 0, TimeSpan.Zero),
            ReportStatus.Completed,
            "Completed",
            12m,
            "Carlos Mendoza",
            "Fungicida",
            "Fungicida 48%",
            2.5m,
            30m,
            100,
            "Nota",
            null,
            null,
            2m);

        _queryService.GetMissionReportByIdHandler = (_, _) => Task.FromResult(Result<MissionReport>.Success(report));

        // Act
        var result = await _controller.GetMissionReportByMissionIdAsync(7, CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var resource = okResult.Value.Should().BeAssignableTo<MissionReportResource>().Subject;
        resource.MissionId.Should().Be(7);
        resource.AppliedVolume.Should().Be(30m);
    }

    [Fact]
    public async Task GetMissionReportByMissionIdAsync_WhenMissionDoesNotExist_ShouldReturnNotFound()
    {
        // Arrange
        _queryService.GetMissionReportByIdHandler = (_, _) => Task.FromResult(
            Result<MissionReport>.Failure(AnalyticsReportingErrors.MissionReportNotFound(999)));

        // Act
        var result = await _controller.GetMissionReportByMissionIdAsync(999, CancellationToken.None);

        // Assert
        var statusCodeResult = result.Should().BeOfType<StatusCodeResult>().Subject;
        statusCodeResult.StatusCode.Should().Be(StatusCodes.Status404NotFound);
    }
}
