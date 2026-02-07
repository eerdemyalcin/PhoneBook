using System;

namespace ReportService.Core.Dtos;

public class ContactInfoDto
{
    public Guid Id { get; set; }
    public Guid ContactId { get; set; }
    public int InfoType { get; set; }
    public string InfoContent { get; set; } = string.Empty;
}
