using System;
using ContactService.Application.DTOs;
using ContactService.Application.Services;
using ContactService.Core.Entities;
using ContactService.Core.Interfaces;
using FluentAssertions;
using Moq;

namespace ContactService.UnitTests;

public class ContactInfoServiceTests
{
    private readonly Mock<IContactInformationRepository> _mockContactInfoRepository;
    private readonly Mock<IContactRepository> _mockContactRepository;
    private readonly ContactInfoService _contactInfoService;

    public ContactInfoServiceTests()
    {
        _mockContactInfoRepository = new Mock<IContactInformationRepository>();
        _mockContactRepository = new Mock<IContactRepository>();
        _contactInfoService = new ContactInfoService(_mockContactInfoRepository.Object, _mockContactRepository.Object);
    }

    [Fact]
    public async Task GetByContactIdAsync_ShouldReturnContactInfoList()
    {
        var contactId = Guid.NewGuid();
        var infos = new List<ContactInfo>
        {
            new ContactInfo { Id = Guid.NewGuid(), ContactId = contactId, InfoType = InfoType.PhoneNumber, InfoContent = "123456789" },
            new ContactInfo { Id = Guid.NewGuid(), ContactId = contactId, InfoType = InfoType.Email, InfoContent = "erdem@gmail.com" }
        };
        _mockContactInfoRepository.Setup(r => r.GetByContactIdAsync(contactId)).ReturnsAsync(infos);

        var result = await _contactInfoService.GetByContactIdAsync(contactId);

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task AddContactInfoAsync_WithValidContact_ShouldAddInfo()
    {
        // Arrange
        var contactId = Guid.NewGuid();
        var contact = new Contact { Id = contactId, Name = "Erdem", Surname = "Yalçın" };
        var dto = new ContactInfoDto { InfoType = InfoType.PhoneNumber, InfoContent = "123456789" };
        var createdInfo = new ContactInfo 
        { 
            Id = Guid.NewGuid(), 
            ContactId = contactId, 
            InfoType = InfoType.PhoneNumber, 
            InfoContent = "123456789" 
        };

        _mockContactRepository.Setup(r => r.GetByIdAsync(contactId)).ReturnsAsync(contact);
        _mockContactInfoRepository.Setup(r => r.AddAsync(It.IsAny<ContactInfo>())).ReturnsAsync(createdInfo);

        var result = await _contactInfoService.AddContactInfoAsync(contactId, dto);

        // Assert
        result.Should().NotBeNull();
        result.InfoContent.Should().Be("123456789");
        _mockContactInfoRepository.Verify(r => r.AddAsync(It.IsAny<ContactInfo>()), Times.Once);
    }

    [Fact]
    public async Task AddContactInfoAsync_WithInvalidContact_ShouldThrowException()
    {
        var contactId = Guid.NewGuid();
        var dto = new ContactInfoDto { InfoType = InfoType.PhoneNumber, InfoContent = "123456789" };
        _mockContactRepository.Setup(r => r.GetByIdAsync(contactId)).ReturnsAsync((Contact?)null);

        //  Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _contactInfoService.AddContactInfoAsync(contactId, dto));
    }

    [Fact]
    public async Task DeleteContactInfoAsync_WithValidId_ShouldReturnTrue()
    {
        var infoId = Guid.NewGuid();
        var info = new ContactInfo { Id = infoId, ContactId = Guid.NewGuid(), InfoType = InfoType.Email, InfoContent = "erdem@gmail.com" };
        _mockContactInfoRepository.Setup(r => r.GetByIdAsync(infoId)).ReturnsAsync(info);
        _mockContactInfoRepository.Setup(r => r.DeleteAsync(infoId)).Returns(Task.CompletedTask);

        var result = await _contactInfoService.DeleteContactInfoAsync(infoId);

        // Assert
        result.Should().BeTrue();
    }
}