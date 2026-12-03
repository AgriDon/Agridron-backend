namespace Agridron.Backend.API.AnalyticsReporting.Domain.Model.Queries;

/// <summary>Gets the operational summary. Dates are inclusive and interpreted as UTC days.</summary>
public sealed record GetOperationalMetricsQuery(
    DateOnly? From,
    DateOnly? To,
    long? FarmId,
    long? ParcelId);

/// <summary>Gets efficiency and savings indicators. Dates are inclusive and interpreted as UTC days.</summary>
public sealed record GetPerformanceIndicatorsQuery(
    DateOnly? From,
    DateOnly? To,
    long? FarmId,
    long? ParcelId);
