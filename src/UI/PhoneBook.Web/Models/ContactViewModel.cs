using System;

namespace PhoneBook.Web.Models;

public class ContactViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? Company { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<ContactInfoViewModel> ContactInformation { get; set; } = new();
}