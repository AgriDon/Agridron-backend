using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;
using Agridron.Backend.API.AnalyticsReporting.Domain.Model.ValueObjects;
using Agridron.Backend.API.FieldManagement.Interfaces.ACL;
using Agridron.Backend.API.FlightOperations.Interfaces.ACL;

namespace Agridron.Backend.API.AnalyticsReporting.Application.Internal;

/// <summary>
///     Builds a <see cref="MissionReport" /> from the snapshots other contexts expose.
/// </summary>
internal static class MissionReportFactory
{
    /// <summary>
    ///     Creates the report of a mission.
    /// </summary>
    /// <param name="mission">The mission snapshot.</param>
    /// <param name="parcel">The parcel snapshot, when the mission references a known parcel.</param>
    /// <returns>The report.</returns>
    public static MissionReport Create(MissionSnapshotDto mission, ParcelSnapshotDto? parcel)
    {
        ArgumentNullException.ThrowIfNull(mission);

        var status = ReportStatusExtensions.FromMissionStatus(mission.Status);
        var isCompleted = status == ReportStatus.Completed;

        var area = isCompleted ? mission.TreatedAreaHectares : mission.PlannedAreaHectares;
        var appliedVolume = isCompleted && mission.ProductDose.HasValue
            ? Round(mission.ProductDose.Value * mission.TreatedAreaHectares)
            : 0m;

        return new MissionReport(
            mission.MissionId,
            mission.Code,
            mission.FarmId,
            mission.ParcelId,
            mission.ChemicalId,
            mission.FarmArea,
            parcel?.Name ?? mission.FarmArea,
            mission.CropType,
            mission.ScheduledAt,
            status,
            mission.Status,
            area,
            mission.OperatorName,
            mission.TreatmentType,
            mission.ProductName,
            mission.ProductDose,
            appliedVolume,
            mission.Progress,
            mission.Notes,
            mission.StartedAt,
            mission.CompletedAt,
            FlightHours(mission));
    }

    private static decimal FlightHours(MissionSnapshotDto mission)
    {
        if (mission.StartedAt is not { } started
            || mission.CompletedAt is not { } completed
            || completed < started)
        {
            return 0m;
        }

        return Round((decimal)(completed - started).TotalHours);
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
