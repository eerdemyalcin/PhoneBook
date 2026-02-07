using System;
using ReportService.Core.Dtos;

namespace ReportService.Core.Interfaces;

public interface IReportService
{
    Task<IEnumerable<ContactDto>> GetAllContactsAsync();
    Task<ContactDto?> GetContactDetailAsync(Guid id);
}