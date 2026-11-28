namespace Agridron.Backend.API.AnalyticsReporting.Domain.Model.ValueObjects;

/// <summary>
///     Assumptions used to estimate savings of drone spraying against manual spraying.
/// </summary>
/// <remarks>
///     These values are business assumptions, not measurements. They are applied to the hectares
///     actually treated, so a report with no completed missions shows zero savings instead of an
///     invented figure.
/// </remarks>
public static class SavingsBaseline
{
    /// <summary>Share of water saved against manual spraying, in percent.</summary>
    public const decimal WaterSavingsPercent = 90m;

    /// <summary>Liters of water saved per treated hectare.</summary>
    public const decimal WaterSavedLitersPerHectare = 180m;

    /// <summary>Share of chemical product saved against manual spraying, in percent.</summary>
    public const decimal ChemicalSavingsPercent = 30m;

    /// <summary>Liters of chemical product saved per treated hectare.</summary>
    public const decimal ChemicalSavedLitersPerHectare = 0.8m;

    /// <summary>Cost saved per treated hectare, in US dollars.</summary>
    public const decimal CostSavedUsdPerHectare = 42m;
}
