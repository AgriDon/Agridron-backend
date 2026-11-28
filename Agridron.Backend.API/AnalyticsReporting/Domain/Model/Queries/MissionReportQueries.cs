using Agridron.Backend.API.Shared.Application.Model;

namespace Agridron.Backend.API.AnalyticsReporting.Domain.Model.Queries;

/// <summary>Lists mission reports. Dates are inclusive and interpreted as UTC days.</summary>
public sealed record GetMissionReportsQuery(
    DateOnly? From,
    DateOnly? To,
    string? Status,
    long? FarmId,
    long? ParcelId,
    PaginationParameters Pagination);

/// <summary>Gets the report of one mission.</summary>
public sealed record GetMissionReportByIdQuery(long MissionId);

/// <summary>Lists the mission history. Dates are inclusive and interpreted as UTC days.</summary>
public sealed record GetMissionHistoryQuery(
    DateOnly? From,
    DateOnly? To,
    string? Status,
    long? FarmId,
    long? ParcelId,
    PaginationParameters Pagination);
