using System;
using System.Net;
using System.Text.Json;
using FluentAssertions;
using ReportService.Core.Dtos;
using ReportService.Infrastructure;

namespace ReportService.UnitTests;

public class ContactServiceClientTests
{
    [Fact]
    public async Task GetAllContactsAsync_ShouldReturnContacts()
    {
        var contacts = new List<ContactDto>
        {
            new ContactDto { Id = Guid.NewGuid(), Name = "Erdem", Surname = "Yalçın" },
            new ContactDto { Id = Guid.NewGuid(), Name = "Ebru", Surname = "Duru" }
        };

        var httpClient = CreateMockHttpClient(contacts, HttpStatusCode.OK);
        var client = new ContactServiceClient(httpClient);

        var result = await client.GetAllContactsAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllContactsAsync_WhenEmpty_ShouldReturnEmptyList()
    {
        var httpClient = CreateMockHttpClient(new List<ContactDto>(), HttpStatusCode.OK);
        var client = new ContactServiceClient(httpClient);

    
        var result = await client.GetAllContactsAsync();

        
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetContactDetailAsync_WithValidId_ShouldReturnContact()
    {
        
        var contactId = Guid.NewGuid();
        var contact = new ContactDto 
        { 
            Id = contactId, 
            Name = "Erdem", 
            Surname = "Yalçın",
            ContactInformation = new List<ContactInfoDto>
            {
                new ContactInfoDto { Id = Guid.NewGuid(), InfoType = 1, InfoContent = "123456789" }
            }
        };

        var httpClient = CreateMockHttpClient(contact, HttpStatusCode.OK);
        var client = new ContactServiceClient(httpClient);

        var result = await client.GetContactDetailAsync(contactId);

        
        result.Should().NotBeNull();
        result!.Name.Should().Be("Erdem");
        result.ContactInformation.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetContactDetailAsync_WithInvalidId_ShouldReturnNull()
    {
        
        var handler = new MockHttpMessageHandler(null, HttpStatusCode.NotFound);
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5001") };
        var client = new ContactServiceClient(httpClient);

        
        var result = await client.GetContactDetailAsync(Guid.NewGuid());

        
        result.Should().BeNull();
    }

    private static HttpClient CreateMockHttpClient<T>(T responseContent, HttpStatusCode statusCode)
    {
        var handler = new MockHttpMessageHandler(responseContent, statusCode);
        return new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5001") };
    }
}

// Helper class to mock HttpMessageHandler
public class MockHttpMessageHandler : HttpMessageHandler
{
    private readonly object? _responseContent;
    private readonly HttpStatusCode _statusCode;

    public MockHttpMessageHandler(object? responseContent, HttpStatusCode statusCode)
    {
        _responseContent = responseContent;
        _statusCode = statusCode;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = new HttpResponseMessage(_statusCode);
        
        if (_responseContent != null && _statusCode == HttpStatusCode.OK)
        {
            var json = JsonSerializer.Serialize(_responseContent);
            response.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        }

        return Task.FromResult(response);
    }
}
