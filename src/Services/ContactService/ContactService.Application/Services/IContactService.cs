using System;
using ContactService.Application.DTOs;

namespace ContactService.Application.Services;

public interface IContactService
{
    Task<IEnumerable<ContactDto>> GetAllContactsAsync();
    Task<ContactDto?> GetContactByIdAsync(Guid id);
    Task<ContactDto?> GetContactWithInfoAsync(Guid id);
    Task<ContactDto> CreateContactAsync(ContactDto dto);
    Task<bool> DeleteContactAsync(Guid id);
}
