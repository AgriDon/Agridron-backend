namespace Agridron.Backend.API.InventoryAndResourceManagement.Interfaces.ACL;

/// <summary>
///     Read-only snapshot of an agrochemical product exposed to other bounded contexts.
/// </summary>
/// <param name="ChemicalId">Database identifier of the chemical.</param>
/// <param name="Name">Commercial name of the product.</param>
/// <param name="Type">
///     Category name: <c>Herbicide</c>, <c>Insecticide</c>, <c>Fungicide</c> or <c>Fertilizer</c>.
/// </param>
/// <param name="StockLiters">Liters currently in stock.</param>
/// <param name="MinimumStockLiters">Stock level that triggers a low-stock warning.</param>
/// <param name="ExpirationDate">Expiration date of the current batch.</param>
/// <param name="IsLowStock">Whether the stock is at or below the minimum.</param>
public sealed record ChemicalSnapshotDto(
    long ChemicalId,
    string Name,
    string Type,
    decimal StockLiters,
    decimal MinimumStockLiters,
    DateOnly ExpirationDate,
    bool IsLowStock);
