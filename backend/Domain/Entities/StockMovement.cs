using CrmAi.Api.Domain.Enums;

namespace CrmAi.Api.Domain.Entities;

public class StockMovement : BaseEntity
{
    public int Quantity { get; set; }
    public StockMovementType Type { get; set; }
    public string? Reason { get; set; }
    public string? Reference { get; set; }

    // Foreign Keys
    public Guid ProductId { get; set; }

    // Navigation
    public Product Product { get; set; } = null!;
}
