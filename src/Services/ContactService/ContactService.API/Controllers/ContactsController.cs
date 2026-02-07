using ContactService.Application.DTOs;
using ContactService.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ContactService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _contactService;

        public ContactsController(IContactService contactService)
        {
            _contactService = contactService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContactDto>>> GetAll()
        {
            var contacts = await _contactService.GetAllContactsAsync();
            return Ok(contacts);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ContactDto>> GetById(Guid id)
        {
            var contact = await _contactService.GetContactByIdAsync(id);
            if (contact == null)
                return NotFound();

            return Ok(contact);
        }

        [HttpGet("{id:guid}/detail")]
        public async Task<ActionResult<ContactDto>> GetWithInfo(Guid id)
        {
            var contact = await _contactService.GetContactWithInfoAsync(id);
            if (contact == null)
                return NotFound();

            return Ok(contact);
        }

        [HttpPost]
        public async Task<ActionResult<ContactDto>> Create([FromBody] ContactDto dto)
        {
            var created = await _contactService.CreateContactAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _contactService.DeleteContactAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
