using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ValueObjects;
using Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Resources;

namespace Agridron.Backend.API.AnalyticsReporting.Interfaces.Rest.Transform;

/// <summary>
///     Maps mission reports to the REST layer.
/// </summary>
public static class MissionReportAssembler
{
    /// <summary>External (JSON) value of a report status.</summary>
    public static string ToExternalString(this ReportStatus status) => status switch
    {
        ReportStatus.Planned => "PLANNED",
        ReportStatus.InProgress => "IN_PROGRESS",
        ReportStatus.Completed => "COMPLETED",
        ReportStatus.Cancelled => "CANCELLED",
        _ => status.ToString().ToUpperInvariant()
    };

    public static MissionReportResource ToResourceFrom(MissionReport report)
    {
        ArgumentNullException.ThrowIfNull(report);

        return new MissionReportResource(
            report.MissionId,
            report.Code,
            report.MissionId,
            report.FarmId,
            report.ParcelId,
            report.FarmName,
            report.ParcelName,
            report.Crop,
            report.Date,
            report.Status.ToExternalString(),
            report.MissionStatus,
            report.AreaHectares,
            report.OperatorName,
            report.TreatmentType,
            report.Product,
            report.DoseLitersPerHectare,
            report.AppliedVolumeLiters,
            report.Progress,
            report.Observations,
            report.StartedAt,
            report.CompletedAt,
            report.FlightHours);
    }

    public static MissionHistoryResource ToHistoryResourceFrom(MissionReport report)
    {
        ArgumentNullException.ThrowIfNull(report);

        return new MissionHistoryResource(
            report.MissionId,
            report.Code,
            report.Date,
            report.Status.ToExternalString(),
            report.FarmName,
            report.ParcelName,
            report.Crop,
            report.AreaHectares,
            report.OperatorName,
            report.Progress);
    }
}
