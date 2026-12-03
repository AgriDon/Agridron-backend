namespace Agridron.Backend.API.AnalyticsReporting.Application.Internal;

/// <summary>
///     Converts inclusive UTC day boundaries into the moments used to filter missions.
/// </summary>
internal static class ReportDateRange
{
    /// <summary>Start of the given UTC day, or null when no date was given.</summary>
    public static DateTimeOffset? Start(DateOnly? from) =>
        from.HasValue
            ? new DateTimeOffset(from.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc))
            : null;

    /// <summary>End of the given UTC day, or null when no date was given.</summary>
    public static DateTimeOffset? End(DateOnly? to) =>
        to.HasValue
            ? new DateTimeOffset(to.Value.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc))
            : null;
}
