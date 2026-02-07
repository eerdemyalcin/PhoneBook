using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReportService.Core.Dtos;
using ReportService.Core.Interfaces;

namespace ReportService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("contacts")]
        public async Task<ActionResult<IEnumerable<ContactDto>>> GetAllContacts()
        {
            var contacts = await _reportService.GetAllContactsAsync();
            return Ok(contacts);
        }

        [HttpGet("contacts/{id:guid}")]
        public async Task<ActionResult<ContactDto>> GetContactDetail(Guid id)
        {
            var contact = await _reportService.GetContactDetailAsync(id);
            if (contact == null)
                return NotFound();

            return Ok(contact);
        }
    }
}
