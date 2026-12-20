using Birdbox.DTOs;
using Birdbox.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Birdbox.Controllers
{
    [ApiController]
    [Route("api/recipients")]
    public class RecipientsController : ControllerBase
    {
        private readonly IRecipientService _recipientService;

        public RecipientsController(IRecipientService recipientService)
        {
            _recipientService = recipientService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateRecipientDto dto)
        {
            var recipient = await _recipientService.CreateAsync(dto);

            return StatusCode(StatusCodes.Status201Created, recipient);
        }
    }
}