using CrmAi.Api.Domain.Enums;

namespace CrmAi.Api.Domain.Entities;

public class Ticket : BaseEntity
{
    public required string Subject { get; set; }
    public string? Description { get; set; }
    public TicketStatus Status { get; set; }
    public TicketPriority Priority { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string? Resolution { get; set; }

    // Foreign Keys
    public Guid? ContactId { get; set; }

    // Navigation
    public Contact? Contact { get; set; }
}
