using CrmAi.Api.Domain.Enums;

namespace CrmAi.Api.Domain.Entities;

public class Deal : BaseEntity
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public decimal Value { get; set; }
    public DealStatus Status { get; set; }
    public DateTime? ExpectedCloseDate { get; set; }
    public DateTime? ActualCloseDate { get; set; }
    public string? LostReason { get; set; }

    // Foreign Keys
    public Guid? ContactId { get; set; }
    public Guid? LeadId { get; set; }

    // Navigation
    public Contact? Contact { get; set; }
    public Lead? Lead { get; set; }
}
