namespace Agridron.Backend.API.WeatherIntegration.Domain.Model.Queries;

/// <summary>
///     Query to find a weather record by its identifier.
/// </summary>
public sealed record GetWeatherRecordByIdQuery(long Id);
