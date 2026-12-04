using System.Globalization;
using Agridron.Backend.API.Shared.Application.Model;
using Agridron.Backend.API.Shared.Interfaces.Rest.ProblemDetails;
using Agridron.Backend.API.WeatherIntegration.Application.CommandServices;
using Agridron.Backend.API.WeatherIntegration.Application.QueryServices;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Queries;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;
using Agridron.Backend.API.WeatherIntegration.Interfaces.Rest.Resources;
using Agridron.Backend.API.WeatherIntegration.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Agridron.Backend.API.WeatherIntegration.Interfaces.Rest.Controllers;

/// <summary>
///     HTTP endpoints for the weather records saved when missions are started.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[SwaggerTag("Available Weather Record Endpoints.")]
public class WeatherRecordsController(
    IWeatherRecordCommandService weatherRecordCommandService,
    IWeatherRecordQueryService weatherRecordQueryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>Lists the weather records, newest first.</summary>
    [HttpGet]
    [SwaggerOperation(
        Summary = "Get all weather records",
        Description = "Retrieves the weather records saved when missions were started, newest first. "
                      + "They can be filtered by save date range and by alert level, with pagination support.",
        OperationId = "GetWeatherRecords")]
    [SwaggerResponse(
        StatusCodes.Status200OK,
        "List of weather records retrieved successfully",
        typeof(IEnumerable<WeatherRecordResource>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid query parameters")]
    public async Task<IActionResult> GetWeatherRecordsAsync(
        [FromQuery] DateTimeOffset? from,
        [FromQuery] DateTimeOffset? to,
        [FromQuery] AlertLevel? alertLevel,
        [FromQuery] int? page,
        [FromQuery] int? size,
        CancellationToken cancellationToken)
    {
        var pagination = PaginationParameters.Create(page, size);
        var query = new GetAllWeatherRecordsQuery(from, to, alertLevel, pagination);
        var result = await weatherRecordQueryService.Handle(query, cancellationToken);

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

        return Ok(result.Value!.Items.Select(WeatherRecordAssembler.ToResourceFrom));
    }

    /// <summary>Finds a weather record by its identifier.</summary>
    [HttpGet("{id:long}", Name = "GetWeatherRecordById")]
    [SwaggerOperation(
        Summary = "Get weather record by ID",
        Description = "Retrieves a weather record by its unique identifier.",
        OperationId = "GetWeatherRecordById")]
    [SwaggerResponse(StatusCodes.Status200OK, "Weather record found successfully", typeof(WeatherRecordResource))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Weather record not found")]
    public async Task<IActionResult> GetWeatherRecordByIdAsync(long id, CancellationToken cancellationToken)
    {
        var query = new GetWeatherRecordByIdQuery(id);
        var result = await weatherRecordQueryService.Handle(query, cancellationToken);

        return result.IsSuccess
            ? Ok(WeatherRecordAssembler.ToResourceFrom(result.Value!))
            : problemDetailsFactory.CreateProblemDetails(this, result.Error!);
    }

    /// <summary>Saves the weather of a parcel when its mission is started.</summary>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Create weather record",
        Description = "Saves the weather that the frontend read for the center of the parcel when the mission "
                      + "was started. The alerts and the alert level are evaluated by the backend. "
                      + "A mission can only have one weather record.",
        OperationId = "CreateWeatherRecord")]
    [SwaggerResponse(
        StatusCodes.Status201Created,
        "Weather record created successfully",
        typeof(WeatherRecordResource))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid weather record payload")]
    [SwaggerResponse(StatusCodes.Status409Conflict, "The mission already has a weather record")]
    public async Task<IActionResult> CreateWeatherRecordAsync(
        [FromBody] CreateWeatherRecordResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateWeatherRecordCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await weatherRecordCommandService.Handle(command, cancellationToken);

        if (result.IsFailure)
        {
            return problemDetailsFactory.CreateProblemDetails(this, result.Error!);
        }

        var weatherRecordResource = WeatherRecordAssembler.ToResourceFrom(result.Value!);
        return CreatedAtRoute("GetWeatherRecordById", new { id = weatherRecordResource.Id }, weatherRecordResource);
    }
}
