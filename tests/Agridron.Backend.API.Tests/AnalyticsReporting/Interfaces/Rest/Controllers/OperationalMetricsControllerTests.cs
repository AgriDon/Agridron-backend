using Agridron.Backend.API.AnalyticsReporting.Application.QueryServices;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Errors;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Queries;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;
using Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Controllers;
using Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Resources;
using Agridron.Backend.API.Shared.Application.Model;
using Agridron.Backend.API.Shared.Domain.Model;
using Agridron.Backend.API.Shared.Interfaces.Rest.ProblemDetails;
using Agridron.Backend.API.Tests.AnalyticsReporting.Application.Fakes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Agridron.Backend.API.Tests.AnalyticsReporting.Interfaces.Rest.Controllers;

public class OperationalMetricsControllerTests
{
    private readonly FakeMetricsQueryService _queryService = new();
    private readonly OperationalMetricsController _controller;

    public OperationalMetricsControllerTests()
    {
        _controller = new OperationalMetricsController(_queryService, new ProblemDetailsFactory(null!, null!, null!))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [Fact]
    public async Task GetOperationalMetricsAsync_ShouldReturnOkWithOperationalMetrics()
    {
        // Arrange
        var metrics = new OperationalMetrics(1, 0, 0, 1, 0, 8m, 2m, []);

        _queryService.GetOperationalMetricsHandler = (_, _) => Task.FromResult(Result<OperationalMetrics>.Success(metrics));

        // Act
        var result = await _controller.GetOperationalMetricsAsync(
            new DateOnly(2026, 11, 10),
            new DateOnly(2026, 11, 10),
            null,
            null,
            CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var resource = okResult.Value.Should().BeAssignableTo<OperationalMetricsResource>().Subject;
        resource.TotalMissions.Should().Be(1);
        resource.CompletedMissions.Should().Be(1);
        resource.TreatedHectares.Should().Be(8m);
        resource.TotalFlightHours.Should().Be(2m);
    }

    [Fact]
    public async Task GetOperationalMetricsAsync_WhenQueryFails_ShouldReturnBadRequest()
    {
        // Arrange
        _queryService.GetOperationalMetricsHandler = (_, _) => Task.FromResult(
            Result<OperationalMetrics>.Failure(AnalyticsReportingErrors.InvalidDateRange));

        // Act
        var result = await _controller.GetOperationalMetricsAsync(
            new DateOnly(2026, 11, 10),
            new DateOnly(2026, 11, 1),
            null,
            null,
            CancellationToken.None);

        // Assert
        var statusCodeResult = result.Should().BeOfType<StatusCodeResult>().Subject;
        statusCodeResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }
}
