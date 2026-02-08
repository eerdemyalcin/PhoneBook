using System;

namespace PhoneBook.Web.Models;

public class ContactInfoViewModel
{
    public Guid Id { get; set; }
    public Guid ContactId { get; set; }
    public int InfoType { get; set; }
    public string InfoContent { get; set; } = string.Empty;
}