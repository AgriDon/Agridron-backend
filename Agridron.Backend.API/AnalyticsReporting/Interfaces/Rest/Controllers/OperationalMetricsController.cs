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
[SwaggerTag("Available Operational Metrics Endpoints.")]
public class OperationalMetricsController(
    IMetricsQueryService metricsQueryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    [HttpGet]
    [SwaggerOperation(
        Summary = "Get operational metrics",
        Description = "Retrieves mission counts per status, treated hectares, flight hours and real chemical consumption. Dates are inclusive UTC days (yyyy-MM-dd).",
        OperationId = "GetOperationalMetrics")]
    [SwaggerResponse(StatusCodes.Status200OK, "Operational metrics retrieved successfully", typeof(OperationalMetricsResource))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid filters")]
    public async Task<IActionResult> GetOperationalMetricsAsync(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] long? farmId,
        [FromQuery] long? parcelId,
        CancellationToken cancellationToken)
    {
        var result = await metricsQueryService.Handle(
            new GetOperationalMetricsQuery(from, to, farmId, parcelId),
            cancellationToken);

        return result.IsSuccess
            ? Ok(MetricsAssembler.ToResourceFrom(result.Value!))
            : problemDetailsFactory.CreateProblemDetails(this, result.Error!);
    }
}
