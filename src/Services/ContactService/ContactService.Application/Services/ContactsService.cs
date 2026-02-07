using System;
using ContactService.Application.DTOs;
using ContactService.Core.Entities;
using ContactService.Core.Interfaces;

namespace ContactService.Application.Services;

public class ContactsService : IContactService
{
    private readonly IContactRepository _contactRepository;

    public ContactsService(IContactRepository contactRepository)
    {
        _contactRepository = contactRepository;
    }

    public async Task<IEnumerable<ContactDto>> GetAllContactsAsync()
    {
        var contacts = await _contactRepository.GetAllAsync();
        return contacts.Select(MapToDto);
    }

    public async Task<ContactDto?> GetContactByIdAsync(Guid id)
    {
        var contact = await _contactRepository.GetByIdAsync(id);
        return contact == null ? null : MapToDto(contact);
    }

    public async Task<ContactDto?> GetContactWithInfoAsync(Guid id)
    {
        var contact = await _contactRepository.GetByIdWithInfoAsync(id);
        return contact == null ? null : MapToDtoWithInfo(contact);
    }

    public async Task<ContactDto> CreateContactAsync(ContactDto dto)
    {
        var contact = new Contact
        {
            Name = dto.Name,
            Surname = dto.Surname,
            Company = dto.Company
        };

        var created = await _contactRepository.AddAsync(contact);
        return MapToDto(created);
    }

    public async Task<bool> DeleteContactAsync(Guid id)
    {
        var contact = await _contactRepository.GetByIdAsync(id);
        if (contact == null)
            return false;

        await _contactRepository.DeleteAsync(id);
        return true;
    }

    private static ContactDto MapToDto(Contact contact)
    {
        return new ContactDto
        {
            Id = contact.Id,
            Name = contact.Name,
            Surname = contact.Surname,
            Company = contact.Company,
            CreatedAt = contact.CreatedAt
        };
    }

    private static ContactDto MapToDtoWithInfo(Contact contact)
    {
        return new ContactDto
        {
            Id = contact.Id,
            Name = contact.Name,
            Surname = contact.Surname,
            Company = contact.Company,
            CreatedAt = contact.CreatedAt,
            ContactInformation = contact.ContactInformation.Select(ci => new ContactInfoDto
            {
                Id = ci.Id,
                ContactId = ci.ContactId,
                InfoType = ci.InfoType,
                InfoContent = ci.InfoContent
            }).ToList()
        };
    }

}
