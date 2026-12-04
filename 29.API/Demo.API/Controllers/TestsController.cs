using Dome.Core.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Demo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestsController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public TestsController(IEmailService emailService)
        {
            _emailService = emailService;
        }
        [HttpGet]
        public IActionResult Get()
        {
            throw new NotImplementedException();
        }

        [HttpGet("testAuthorize")]
        [Authorize]
        public IActionResult Authorize()
        {
            return Ok(User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value);
        }

        [HttpPost("email")]
        public async Task<IActionResult> SendEmail(string email, string body)
        {
            await _emailService.SendAsync([email], "test subject from my api demo", body);
            return Ok();
        }
    }
}
