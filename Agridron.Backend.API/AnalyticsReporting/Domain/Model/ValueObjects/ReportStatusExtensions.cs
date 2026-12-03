namespace Agridron.Backend.API.AnalyticsReporting.Domain.Model.ValueObjects;

/// <summary>
///     Conversions between Flight Operations mission statuses, report statuses and the labels
///     clients send as filters.
/// </summary>
public static class ReportStatusExtensions
{
    /// <summary>
    ///     Groups a Flight Operations mission status into a report status.
    /// </summary>
    /// <param name="missionStatus">
    ///     Mission status name: <c>Planned</c>, <c>Authorized</c>, <c>InProgress</c>, <c>Paused</c>,
    ///     <c>Completed</c> or <c>Cancelled</c>.
    /// </param>
    /// <returns>The report status.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     When the status is unknown. A new mission status must be mapped here on purpose rather
    ///     than silently reported under the wrong state.
    /// </exception>
    public static ReportStatus FromMissionStatus(string missionStatus)
    {
        ArgumentNullException.ThrowIfNull(missionStatus);

        return missionStatus.Trim().ToLowerInvariant() switch
        {
            "planned" or "authorized" => ReportStatus.Planned,
            "inprogress" or "paused" => ReportStatus.InProgress,
            "completed" => ReportStatus.Completed,
            "cancelled" => ReportStatus.Cancelled,
            _ => throw new ArgumentOutOfRangeException(
                nameof(missionStatus),
                missionStatus,
                "Unknown mission status.")
        };
    }

    /// <summary>
    ///     Parses a status filter sent by a client. Case, spaces, underscores and hyphens are
    ///     ignored, and the Spanish labels used by the first frontend are accepted.
    /// </summary>
    /// <param name="value">The raw filter, e.g. <c>COMPLETED</c>, <c>in_progress</c> or <c>En curso</c>.</param>
    /// <param name="status">The parsed status when the method returns true.</param>
    /// <returns>True when the value is a known status.</returns>
    public static bool TryParse(string? value, out ReportStatus status)
    {
        status = default;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var normalized = new string(value
            .Where(c => c is not (' ' or '_' or '-'))
            .ToArray()).ToLowerInvariant();

        switch (normalized)
        {
            case "planned":
            case "authorized":
            case "programado":
            case "programada":
            case "planificado":
            case "planificada":
                status = ReportStatus.Planned;
                return true;
            case "inprogress":
            case "paused":
            case "encurso":
            case "enprogreso":
            case "pausada":
            case "pausado":
                status = ReportStatus.InProgress;
                return true;
            case "completed":
            case "completado":
            case "completada":
                status = ReportStatus.Completed;
                return true;
            case "cancelled":
            case "canceled":
            case "cancelado":
            case "cancelada":
                status = ReportStatus.Cancelled;
                return true;
            default:
                return false;
        }
    }
}
