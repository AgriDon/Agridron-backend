namespace Agridron.Backend.API.AnalyticsReporting.Domain.Model.ReadModels;

/// <summary>
///     Stock of an agrochemical product, as needed to report its usage.
/// </summary>
/// <param name="ChemicalId">Identifier of the chemical.</param>
/// <param name="Name">Commercial name.</param>
/// <param name="Type">Category name.</param>
/// <param name="StockLiters">Liters in stock.</param>
/// <param name="MinimumStockLiters">Low-stock threshold.</param>
/// <param name="ExpirationDate">Expiration date of the current batch.</param>
public sealed record ChemicalStock(
    long ChemicalId,
    string Name,
    string Type,
    decimal StockLiters,
    decimal MinimumStockLiters,
    DateOnly ExpirationDate);

/// <summary>
///     Consumption of one agrochemical product over the reported missions.
/// </summary>
/// <param name="ChemicalId">Identifier of the chemical.</param>
/// <param name="Name">Commercial name.</param>
/// <param name="Type">Category name.</param>
/// <param name="AppliedLiters">Liters applied by completed missions.</param>
/// <param name="StockLiters">Liters in stock.</param>
/// <param name="MinimumStockLiters">Low-stock threshold.</param>
/// <param name="ExpirationDate">Expiration date of the current batch.</param>
/// <param name="IsLowStock">Whether stock is at or below the minimum.</param>
public sealed record SupplyUsage(
    long ChemicalId,
    string Name,
    string Type,
    decimal AppliedLiters,
    decimal StockLiters,
    decimal MinimumStockLiters,
    DateOnly ExpirationDate,
    bool IsLowStock);
