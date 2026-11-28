namespace Agridron.Backend.API.AnalyticsReporting.Domain.Model.ValueObjects;

/// <summary>
///     Lifecycle status of a mission as shown in reports. It groups the finer-grained statuses of
///     Flight Operations into the four states a report reader cares about.
/// </summary>
public enum ReportStatus
{
    /// <summary>Scheduled but not started yet (planned or authorized).</summary>
    Planned = 1,

    /// <summary>Executing in the field or temporarily paused.</summary>
    InProgress = 2,

    /// <summary>Finished and closed with flight logs.</summary>
    Completed = 3,

    /// <summary>Cancelled before completion.</summary>
    Cancelled = 4
}
