using Agridron.Backend.API.Shared.Domain.Model;

namespace Agridron.Backend.API.WeatherIntegration.Domain.Model.Errors;

/// <summary>
///     Error catalog of the Weather Integration bounded context.
/// </summary>
/// <remarks>
///     Every code is unique inside the bounded context and is part of the HTTP contract.
/// </remarks>
public static class WeatherIntegrationErrors
{
    public static readonly Error MissionIdInvalid =
        Error.Validation("MissionIdInvalid", "The mission identifier must be greater than zero.");

    public static readonly Error MissionCodeRequired =
        Error.Validation("MissionCodeRequired", "The mission code is required.");

    public static readonly Error MissionCodeTooLong =
        Error.Validation("MissionCodeTooLong", "The mission code cannot exceed 50 characters.");

    public static readonly Error ParcelIdInvalid =
        Error.Validation("ParcelIdInvalid", "The parcel identifier must be greater than zero.");

    public static readonly Error ParcelNameRequired =
        Error.Validation("ParcelNameRequired", "The parcel name is required.");

    public static readonly Error ParcelNameTooLong =
        Error.Validation("ParcelNameTooLong", "The parcel name cannot exceed 120 characters.");

    public static readonly Error LatitudeOutOfRange =
        Error.Validation("LatitudeOutOfRange", "The latitude must be between -90 and 90.");

    public static readonly Error LongitudeOutOfRange =
        Error.Validation("LongitudeOutOfRange", "The longitude must be between -180 and 180.");

    public static readonly Error HumidityOutOfRange =
        Error.Validation("HumidityOutOfRange", "The humidity must be between 0 and 100.");

    public static readonly Error WindSpeedNegative =
        Error.Validation("WindSpeedNegative", "The wind speed cannot be negative.");

    public static readonly Error PrecipitationNegative =
        Error.Validation("PrecipitationNegative", "The precipitation cannot be negative.");

    public static readonly Error PrecipitationProbabilityOutOfRange =
        Error.Validation(
            "PrecipitationProbabilityOutOfRange",
            "The precipitation probability must be between 0 and 100.");

    public static readonly Error DateRangeInvalid =
        Error.Validation("DateRangeInvalid", "The start date cannot be later than the end date.");

    public static Error WeatherRecordNotFound(long id)
    {
        return Error.NotFound("WeatherRecordNotFound", $"Weather record with id {id} was not found.");
    }

    public static Error WeatherRecordAlreadyExists(long missionId)
    {
        return Error.Conflict(
            "WeatherRecordAlreadyExists",
            $"Mission with id {missionId} already has a weather record.");
    }
}
