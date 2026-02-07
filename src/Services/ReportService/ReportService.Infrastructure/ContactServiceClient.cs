using System;
using System.Net.Http.Json;
using ReportService.Core.Dtos;
using ReportService.Core.Interfaces;

namespace ReportService.Infrastructure;

public class ContactServiceClient : IReportService
{
    private readonly HttpClient _httpClient;

    public ContactServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<ContactDto>> GetAllContactsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<IEnumerable<ContactDto>>("api/contacts");
        return response ?? Enumerable.Empty<ContactDto>();
    }

    public async Task<ContactDto?> GetContactDetailAsync(Guid id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<ContactDto>($"api/contacts/{id}/detail");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}