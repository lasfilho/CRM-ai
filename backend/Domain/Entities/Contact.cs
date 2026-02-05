namespace CrmAi.Api.Domain.Entities;

public class Contact : BaseEntity
{
    public required string Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string? Position { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public ICollection<Lead> Leads { get; set; } = [];
    public ICollection<Deal> Deals { get; set; } = [];
    public ICollection<Ticket> Tickets { get; set; } = [];
}
