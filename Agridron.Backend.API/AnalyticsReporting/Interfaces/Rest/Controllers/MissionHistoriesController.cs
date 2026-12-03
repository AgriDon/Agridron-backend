using System.Globalization;
using Agridron.Backend.API.AnalyticsReporting.Application.QueryServices;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.Queries;
using Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Resources;
using Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Transform;
using Agridron.Backend.API.Shared.Application.Model;
using Agridron.Backend.API.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[SwaggerTag("Available Mission History Endpoints.")]
public class MissionHistoriesController(
    IMissionReportQueryService missionReportQueryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    [HttpGet]
    [SwaggerOperation(
        Summary = "Get mission history",
        Description = "Retrieves a light row per mission, newest first. Dates are inclusive UTC days (yyyy-MM-dd). Status accepts PLANNED, IN_PROGRESS, COMPLETED or CANCELLED.",
        OperationId = "GetMissionHistories")]
    [SwaggerResponse(StatusCodes.Status200OK, "Mission history retrieved successfully", typeof(IEnumerable<MissionHistoryResource>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid filters")]
    public async Task<IActionResult> GetMissionHistoriesAsync(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] string? status,
        [FromQuery] long? farmId,
        [FromQuery] long? parcelId,
        [FromQuery] int? page,
        [FromQuery] int? size,
        CancellationToken cancellationToken)
    {
        var pagination = PaginationParameters.Create(page, size);
        var query = new GetMissionHistoryQuery(from, to, status, farmId, parcelId, pagination);
        var result = await missionReportQueryService.Handle(query, cancellationToken);

        if (result.IsFailure)
        {
            return problemDetailsFactory.CreateProblemDetails(this, result.Error!);
        }

        if (pagination.IsPaged)
        {
            Response.Headers.Append(
                "X-Total-Count",
                result.Value!.TotalCount.ToString(CultureInfo.InvariantCulture));
        }

        return Ok(result.Value!.Items.Select(MissionReportAssembler.ToHistoryResourceFrom));
    }
}
