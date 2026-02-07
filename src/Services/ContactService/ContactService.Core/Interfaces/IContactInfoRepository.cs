using System;
using ContactService.Core.Entities;

namespace ContactService.Core.Interfaces;

public interface IContactInformationRepository
{
    Task<ContactInfo?> GetByIdAsync(Guid id);
    Task<IEnumerable<ContactInfo>> GetByContactIdAsync(Guid contactId);
    Task<ContactInfo> AddAsync(ContactInfo contactInfo);
    Task DeleteAsync(Guid id);
}

