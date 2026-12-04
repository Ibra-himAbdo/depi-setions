using Demo.Core.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Demo.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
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

        [HttpGet("AuthorizeEndpoint")]
        [Authorize(Roles = "Admin,User")]
        public IActionResult AuthorizeEndpoint()
        {
            var user = User.Claims.FirstOrDefault(e => e.Type == ClaimTypes.NameIdentifier);
            return Ok("hi from AuthorizeEndpoint");
        }

        [HttpPost("send-email")]
        public async Task<IActionResult> SendEmail(string email, string body)
        {
            await _emailService.SendAsync([email], "test from my api demo", body);
            return Ok();
        }

    }
}
