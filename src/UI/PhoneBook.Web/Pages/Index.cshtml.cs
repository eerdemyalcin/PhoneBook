using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhoneBook.Web.Models;
using PhoneBook.Web.Services;

namespace PhoneBook.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ContactApiService _contactService;

    public IndexModel(ContactApiService contactService)
    {
        _contactService = contactService;
    }

    public List<ContactViewModel> Contacts { get; set; } = new();

    [BindProperty]
    public ContactViewModel NewContact { get; set; } = new();

    public async Task OnGetAsync()
    {
        Contacts = await _contactService.GetAllContactsAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        await _contactService.CreateContactAsync(NewContact);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        await _contactService.DeleteContactAsync(id);
        return RedirectToPage();
    }
}

