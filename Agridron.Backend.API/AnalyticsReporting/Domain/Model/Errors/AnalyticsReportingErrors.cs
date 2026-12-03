using Agridron.Backend.API.Shared.Domain.Model;

namespace Agridron.Backend.API.AnalyticsReporting.Domain.Model.Errors;

/// <summary>
///     Error catalog of the Analytics and Reporting bounded context.
/// </summary>
public static class AnalyticsReportingErrors
{
    public static readonly Error InvalidDateRange =
        Error.Validation("InvalidReportDateRange", "The 'from' date cannot be later than the 'to' date.");

    public static Error InvalidStatusFilter(string status) =>
        Error.Validation(
            "InvalidReportStatusFilter",
            $"'{status}' is not a valid status. Use PLANNED, IN_PROGRESS, COMPLETED or CANCELLED.");

    public static Error MissionReportNotFound(long missionId) =>
        Error.NotFound("MissionReportNotFound", $"No report exists for mission with id {missionId}.");
}
