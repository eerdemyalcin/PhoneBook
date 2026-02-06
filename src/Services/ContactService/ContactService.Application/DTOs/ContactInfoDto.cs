using System;
using ContactService.Core.Entities;

namespace ContactService.Application.DTOs;

public class ContactInfoDto
{
    public Guid Id { get; set; }
    public Guid ContactId { get; set; }
    public InfoType InfoType { get; set; }
    public string InfoContent { get; set; } = string.Empty;
}
