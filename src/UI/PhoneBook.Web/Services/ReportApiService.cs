using System;
using PhoneBook.Web.Models;

namespace PhoneBook.Web.Services;

public class ReportApiService
{
    private readonly HttpClient _httpClient;

    public ReportApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ContactViewModel>> GetAllContactsAsync()
    {
        var result = await _httpClient.GetFromJsonAsync<List<ContactViewModel>>("api/reports/contacts");
        return result ?? new List<ContactViewModel>();
    }

    public async Task<ContactViewModel?> GetContactDetailAsync(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<ContactViewModel>($"api/reports/contacts/{id}");
    }
}