using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhoneBook.Web.Models;
using PhoneBook.Web.Services;

namespace PhoneBook.Web.Pages
{
    public class DetailsModel : PageModel
    {
        private readonly ContactApiService _contactService;
        private readonly ReportApiService _reportService;

        public DetailsModel(ContactApiService contactService, ReportApiService reportService)
        {
            _contactService = contactService;
            _reportService = reportService;
        }

        public ContactViewModel? Contact { get; set; }

        [BindProperty]
        public ContactInfoViewModel NewInfo { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            Contact = await _reportService.GetContactDetailAsync(id);
            if (Contact == null)
                return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAddInfoAsync(Guid id)
        {
            await _contactService.AddContactInfoAsync(id, NewInfo);
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostDeleteInfoAsync(Guid id, Guid infoId)
        {
            await _contactService.DeleteContactInfoAsync(id, infoId);
            return RedirectToPage(new { id });
        }

    }
}
