using System;
using ContactService.Application.DTOs;
using ContactService.Application.Services;
using ContactService.Core.Entities;
using ContactService.Core.Interfaces;
using FluentAssertions;
using Moq;

namespace ContactService.UnitTests;

public class ContactsServiceTests
{
    private readonly Mock<IContactRepository> _mockContactRepository;
    private readonly ContactsService _contactsService;

    public ContactsServiceTests()
    {
        _mockContactRepository = new Mock<IContactRepository>();
        _contactsService = new ContactsService(_mockContactRepository.Object);
    }

    [Fact]
    public async Task GetAllContactsAsync_ShouldReturnAllContacts()
    {
        var contacts = new List<Contact>
        {
            new Contact { Id = Guid.NewGuid(), Name = "Erdem", Surname = "Yalçın", Company = "Ibtech" },
            new Contact { Id = Guid.NewGuid(), Name = "Ercan", Surname = "Yalçın", Company = "Aselsan" }
        };
        _mockContactRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(contacts);

        var result = await _contactsService.GetAllContactsAsync();

        // Assert
        result.Should().HaveCount(2);
        _mockContactRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetContactByIdAsync_WithValidId_ShouldReturnContact()
    {
        var contactId = Guid.NewGuid();
        var contact = new Contact 
        { 
            Id = contactId, 
            Name = "Erdem", 
            Surname = "Yalçın", 
            Company = "Ibtech",
            CreatedAt = DateTime.UtcNow
        };
        _mockContactRepository.Setup(r => r.GetByIdAsync(contactId)).ReturnsAsync(contact);

        var result = await _contactsService.GetContactByIdAsync(contactId);

        result.Should().NotBeNull();
        result!.Name.Should().Be("Erdem");
        result.Surname.Should().Be("Yalçın");
    }

    [Fact]
    public async Task GetContactByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        var contactId = Guid.NewGuid();
        _mockContactRepository.Setup(r => r.GetByIdAsync(contactId)).ReturnsAsync((Contact?)null);

        var result = await _contactsService.GetContactByIdAsync(contactId);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateContactAsync_ShouldCreateAndReturnContact()
    {
        
        var dto = new ContactDto { Name = "Erdem", Surname = "Yalçın", Company = "Ibtech" };
        var createdContact = new Contact 
        { 
            Id = Guid.NewGuid(), 
            Name = "Erdem", 
            Surname = "Yalçın", 
            Company = "Ibtech",
            CreatedAt = DateTime.UtcNow
        };
        _mockContactRepository.Setup(r => r.AddAsync(It.IsAny<Contact>())).ReturnsAsync(createdContact);

    
        var result = await _contactsService.CreateContactAsync(dto);

        
        result.Should().NotBeNull();
        result.Name.Should().Be("Erdem");
        result.Id.Should().NotBeEmpty();
        _mockContactRepository.Verify(r => r.AddAsync(It.IsAny<Contact>()), Times.Once);
    }

    [Fact]
    public async Task DeleteContactAsync_WithValidId_ShouldReturnTrue()
    {
        var contactId = Guid.NewGuid();
        var contact = new Contact { Id = contactId, Name = "Erdem", Surname = "Yalçın" };
        _mockContactRepository.Setup(r => r.GetByIdAsync(contactId)).ReturnsAsync(contact);
        _mockContactRepository.Setup(r => r.DeleteAsync(contactId)).Returns(Task.CompletedTask);

        var result = await _contactsService.DeleteContactAsync(contactId);

        result.Should().BeTrue();
        _mockContactRepository.Verify(r => r.DeleteAsync(contactId), Times.Once);
    }

    [Fact]
    public async Task DeleteContactAsync_WithInvalidId_ShouldReturnFalse()
    {
        var contactId = Guid.NewGuid();
        _mockContactRepository.Setup(r => r.GetByIdAsync(contactId)).ReturnsAsync((Contact?)null);

        var result = await _contactsService.DeleteContactAsync(contactId);

        result.Should().BeFalse();
        _mockContactRepository.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }
}

