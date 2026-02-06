using System;
using ContactService.Application.DTOs;

namespace ContactService.Application.Services;

public interface IContactInfoService
{
    Task<ContactInfoDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<ContactInfoDto>> GetByContactIdAsync(Guid contactId);
    Task<ContactInfoDto> AddContactInfoAsync(Guid contactId, ContactInfoDto dto);
    Task<bool> DeleteContactInfoAsync(Guid id);
}
