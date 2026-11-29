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

public class PerformanceIndicatorsControllerTests
{
    private readonly FakeMetricsQueryService _queryService = new();
    private readonly PerformanceIndicatorsController _controller;

    public PerformanceIndicatorsControllerTests()
    {
        _controller = new PerformanceIndicatorsController(_queryService, new ProblemDetailsFactory(null!, null!, null!))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [Fact]
    public async Task GetPerformanceIndicatorsAsync_ShouldReturnOkWithPerformanceIndicators()
    {
        // Arrange
        var indicators = new PerformanceIndicators(8m, 2m, 1440m, 90m, 24m, 30m, 336m, 14m, 1);

        _queryService.GetPerformanceIndicatorsHandler = (_, _) => Task.FromResult(Result<PerformanceIndicators>.Success(indicators));

        // Act
        var result = await _controller.GetPerformanceIndicatorsAsync(
            new DateOnly(2026, 11, 10),
            new DateOnly(2026, 11, 10),
            null,
            null,
            CancellationToken.None);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var resource = okResult.Value.Should().BeAssignableTo<PerformanceIndicatorsResource>().Subject;
        resource.TreatedHectares.Should().Be(8m);
        resource.WaterSavedLiters.Should().Be(1440m);
        resource.WaterSavingsPercent.Should().Be(90m);
        resource.CompletedMissionsCount.Should().Be(1);
    }

    [Fact]
    public async Task GetPerformanceIndicatorsAsync_WhenQueryFails_ShouldReturnBadRequest()
    {
        // Arrange
        _queryService.GetPerformanceIndicatorsHandler = (_, _) => Task.FromResult(
            Result<PerformanceIndicators>.Failure(AnalyticsReportingErrors.InvalidDateRange));

        // Act
        var result = await _controller.GetPerformanceIndicatorsAsync(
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
