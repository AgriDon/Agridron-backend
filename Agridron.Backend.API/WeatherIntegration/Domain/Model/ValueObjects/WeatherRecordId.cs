namespace Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;

/// <summary>
///     Value object that identifies a WeatherRecord aggregate.
/// </summary>
/// <param name="Value">The database identifier. It is 0 until the record is saved.</param>
public record WeatherRecordId(long Value)
{
    /// <summary>
    ///     Empty constructor used by the aggregate before it is saved and by Entity Framework Core.
    /// </summary>
    public WeatherRecordId() : this(0)
    {
    }
}
