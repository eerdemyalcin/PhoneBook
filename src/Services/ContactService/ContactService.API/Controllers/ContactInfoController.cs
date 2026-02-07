using ContactService.Application.DTOs;
using ContactService.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ContactService.API.Controllers
{
    [ApiController]
    [Route("api/contacts/{contactId:guid}/info")]
    public class ContactInfoController : ControllerBase
    {
        private readonly IContactInfoService _contactInfoService;

        public ContactInfoController(IContactInfoService contactInfoService)
        {
            _contactInfoService = contactInfoService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContactInfoDto>>> GetByContactId(Guid contactId)
        {
            var infos = await _contactInfoService.GetByContactIdAsync(contactId);
            return Ok(infos);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ContactInfoDto>> GetById(Guid contactId, Guid id)
        {
            var info = await _contactInfoService.GetByIdAsync(id);
            if (info == null || info.ContactId != contactId)
                return NotFound();

            return Ok(info);
        }

        [HttpPost]
        public async Task<ActionResult<ContactInfoDto>> Create(Guid contactId, [FromBody] ContactInfoDto dto)
        {
            try
            {
                var created = await _contactInfoService.AddContactInfoAsync(contactId, dto);
                return CreatedAtAction(nameof(GetById), new { contactId, id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid contactId, Guid id)
        {
            var info = await _contactInfoService.GetByIdAsync(id);
            if (info == null || info.ContactId != contactId)
                return NotFound();

            await _contactInfoService.DeleteContactInfoAsync(id);
            return NoContent();
        }
    }
}