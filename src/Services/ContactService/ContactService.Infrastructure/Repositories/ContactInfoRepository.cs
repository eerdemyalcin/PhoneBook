using System;
using ContactService.Core.Entities;
using ContactService.Core.Interfaces;
using ContactService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ContactService.Infrastructure.Repositories;

public class ContactInfoRepository : IContactInformationRepository
{
    private readonly ContactDbContext _context;

    public ContactInfoRepository(ContactDbContext context)
    {
        _context = context;
    }

    public async Task<ContactInfo?> GetByIdAsync(Guid id)
    {
        return await _context.ContactInformation.FindAsync(id);
    }

    public async Task<IEnumerable<ContactInfo>> GetByContactIdAsync(Guid contactId)
    {
        return await _context.ContactInformation
            .Where(ci => ci.ContactId == contactId)
            .ToListAsync();
    }

    public async Task<ContactInfo> AddAsync(ContactInfo contactInfo)
    {
        contactInfo.Id = Guid.NewGuid();
        contactInfo.CreatedAt = DateTime.UtcNow;
        
        await _context.ContactInformation.AddAsync(contactInfo);
        await _context.SaveChangesAsync();
        
        return contactInfo;
    }

    public async Task DeleteAsync(Guid id)
    {
        var contactInfo = await _context.ContactInformation.FindAsync(id);
        if (contactInfo != null)
        {
            _context.ContactInformation.Remove(contactInfo);
            await _context.SaveChangesAsync();
        }
    }
}