using CrmAi.Api.Domain.Enums;

namespace CrmAi.Api.Domain.Entities;

public class Lead : BaseEntity
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public LeadSource Source { get; set; }
    public decimal? EstimatedValue { get; set; }

    // Foreign Keys
    public Guid? ContactId { get; set; }

    // Navigation
    public Contact? Contact { get; set; }
    public ICollection<Deal> Deals { get; set; } = [];
}
