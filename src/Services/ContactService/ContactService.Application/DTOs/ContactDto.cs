using System;

namespace ContactService.Application.DTOs;

public class ContactDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? Company { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<ContactInfoDto> ContactInformation { get; set; } = new();
}

