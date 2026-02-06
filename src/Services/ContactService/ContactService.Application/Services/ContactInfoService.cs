using System;
using ContactService.Application.DTOs;
using ContactService.Core.Entities;
using ContactService.Core.Interfaces;

namespace ContactService.Application.Services;

public class ContactInfoService : IContactInfoService
{
    private readonly IContactInformationRepository _contactInfoRepository;
    private readonly IContactRepository _contactRepository;

    public ContactInfoService(
        IContactInformationRepository contactInfoRepository,
        IContactRepository contactRepository)
    {
        _contactInfoRepository = contactInfoRepository;
        _contactRepository = contactRepository;
    }

    public async Task<ContactInfoDto?> GetByIdAsync(Guid id)
    {
        var info = await _contactInfoRepository.GetByIdAsync(id);
        return info == null ? null : MapToDto(info);
    }

    public async Task<IEnumerable<ContactInfoDto>> GetByContactIdAsync(Guid contactId)
    {
        var infos = await _contactInfoRepository.GetByContactIdAsync(contactId);
        return infos.Select(MapToDto);
    }

    public async Task<ContactInfoDto> AddContactInfoAsync(Guid contactId, ContactInfoDto dto)
    {
        var contact = await _contactRepository.GetByIdAsync(contactId);
        if (contact == null)
            throw new ArgumentException($"Contact with id {contactId} not found");

        var contactInfo = new ContactInfo
        {
            ContactId = contactId,
            InfoType = dto.InfoType,
            InfoContent = dto.InfoContent
        };

        var created = await _contactInfoRepository.AddAsync(contactInfo);
        return MapToDto(created);
    }

    public async Task<bool> DeleteContactInfoAsync(Guid id)
    {
        var info = await _contactInfoRepository.GetByIdAsync(id);
        if (info == null)
            return false;

        await _contactInfoRepository.DeleteAsync(id);
        return true;
    }

    private static ContactInfoDto MapToDto(ContactInfo info)
    {
        return new ContactInfoDto
        {
            Id = info.Id,
            ContactId = info.ContactId,
            InfoType = info.InfoType,
            InfoContent = info.InfoContent
        };
    }
}
