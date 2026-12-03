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
[SwaggerTag("Available Mission Report Endpoints.")]
public class MissionReportsController(
    IMissionReportQueryService missionReportQueryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    [HttpGet]
    [SwaggerOperation(
        Summary = "Get mission reports",
        Description = "Retrieves the phytosanitary service report of each mission, newest first. Dates are inclusive UTC days (yyyy-MM-dd). Status accepts PLANNED, IN_PROGRESS, COMPLETED or CANCELLED.",
        OperationId = "GetMissionReports")]
    [SwaggerResponse(StatusCodes.Status200OK, "Mission reports retrieved successfully", typeof(IEnumerable<MissionReportResource>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid filters")]
    public async Task<IActionResult> GetMissionReportsAsync(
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
        var query = new GetMissionReportsQuery(from, to, status, farmId, parcelId, pagination);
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

        return Ok(result.Value!.Items.Select(MissionReportAssembler.ToResourceFrom));
    }

    [HttpGet("{missionId:long}")]
    [SwaggerOperation(
        Summary = "Get mission report by mission ID",
        Description = "Retrieves the full phytosanitary service report of one mission.",
        OperationId = "GetMissionReportByMissionId")]
    [SwaggerResponse(StatusCodes.Status200OK, "Mission report found", typeof(MissionReportResource))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Mission not found")]
    public async Task<IActionResult> GetMissionReportByMissionIdAsync(
        long missionId,
        CancellationToken cancellationToken)
    {
        var result = await missionReportQueryService.Handle(
            new GetMissionReportByIdQuery(missionId),
            cancellationToken);

        return result.IsSuccess
            ? Ok(MissionReportAssembler.ToResourceFrom(result.Value!))
            : problemDetailsFactory.CreateProblemDetails(this, result.Error!);
    }
}
