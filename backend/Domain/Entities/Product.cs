namespace CrmAi.Api.Domain.Entities;

public class Product : BaseEntity
{
    public required string Name { get; set; }
    public required string Sku { get; set; }
    public string? Description { get; set; }
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
    public int MinStockLevel { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<StockMovement> StockMovements { get; set; } = [];
}
