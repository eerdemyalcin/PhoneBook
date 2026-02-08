using System;
using PhoneBook.Web.Models;

namespace PhoneBook.Web.Services;

public class ContactApiService
{
    private readonly HttpClient _httpClient;

    public ContactApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ContactViewModel>> GetAllContactsAsync()
    {
        var result = await _httpClient.GetFromJsonAsync<List<ContactViewModel>>("api/contacts");
        return result ?? new List<ContactViewModel>();
    }

    public async Task<ContactViewModel?> GetContactDetailAsync(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<ContactViewModel>($"api/contacts/{id}/detail");
    }

    public async Task<ContactViewModel?> CreateContactAsync(ContactViewModel model)
    {
        var response = await _httpClient.PostAsJsonAsync("api/contacts", model);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<ContactViewModel>();
        return null;
    }

    public async Task<bool> DeleteContactAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"api/contacts/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<ContactInfoViewModel?> AddContactInfoAsync(Guid contactId, ContactInfoViewModel model)
    {
        var response = await _httpClient.PostAsJsonAsync($"api/contacts/{contactId}/info", model);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<ContactInfoViewModel>();
        return null;
    }

    public async Task<bool> DeleteContactInfoAsync(Guid contactId, Guid infoId)
    {
        var response = await _httpClient.DeleteAsync($"api/contacts/{contactId}/info/{infoId}");
        return response.IsSuccessStatusCode;
    }
}
