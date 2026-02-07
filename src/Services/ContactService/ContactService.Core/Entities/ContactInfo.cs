using System;

namespace ContactService.Core.Entities;

public class ContactInfo
{
    public Guid Id { get; set; }
    public Guid ContactId { get; set; }
    public InfoType InfoType { get; set; }
    public string InfoContent { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation property back to Contact
    public Contact Contact { get; set; } = null!;
}
