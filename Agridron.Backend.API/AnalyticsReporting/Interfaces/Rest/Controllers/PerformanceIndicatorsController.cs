using Agridron.Backend.API.AnalyticsReporting.Application.QueryServices;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Queries;
using Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Resources;
using Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Transform;
using Agridron.Backend.API.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[SwaggerTag("Available Performance Indicator Endpoints.")]
public class PerformanceIndicatorsController(
    IMetricsQueryService metricsQueryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    [HttpGet]
    [SwaggerOperation(
        Summary = "Get performance indicators",
        Description = "Retrieves efficiency and estimated savings of completed missions. Savings are estimated over the treated hectares and are zero when there are no completed missions. Dates are inclusive UTC days (yyyy-MM-dd).",
        OperationId = "GetPerformanceIndicators")]
    [SwaggerResponse(StatusCodes.Status200OK, "Performance indicators retrieved successfully", typeof(PerformanceIndicatorsResource))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid filters")]
    public async Task<IActionResult> GetPerformanceIndicatorsAsync(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] long? farmId,
        [FromQuery] long? parcelId,
        CancellationToken cancellationToken)
    {
        var result = await metricsQueryService.Handle(
            new GetPerformanceIndicatorsQuery(from, to, farmId, parcelId),
            cancellationToken);

        return result.IsSuccess
            ? Ok(MetricsAssembler.ToResourceFrom(result.Value!))
            : problemDetailsFactory.CreateProblemDetails(this, result.Error!);
    }
}
