using Demo.API.Errors;
using Demo.Core.Abstractions;
using Demo.Core.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Demo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthContoller : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        public AuthContoller(UserManager<AppUser> userManager, ITokenService tokenService, IConfiguration configuration)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _configuration = configuration;
        }

        [HttpPost("login")]

        public async Task<IActionResult> Login(string email, string password)
        {
            AppUser? user = await _userManager.FindByEmailAsync(email);

            //if (user is null || !await _userManager.CheckPasswordAsync(user, password))
            //    return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized, "Invalid email or password"));

            if (user is null)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized, "Invalid email or password"));

            if (!user.EmailConfirmed)
            {
                // send verfication to the user throw his email
                // service 
                // 1. email
                // 2. generate otp
                // 3. send via email service

                string token = await _userManager.GenerateEmailConfirmationTokenAsync(user);


                // i had sent it via email
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(token);
                Console.ResetColor();


                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "U need to confrim ur email check ur inbox"));
            }


            bool isValidPassword = await _userManager.CheckPasswordAsync(user, password);

            if (!isValidPassword)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized, "Invalid email or password"));

            // i need to generate the token 
            var loginModel = await _tokenService.CreateTokenAsync(user);

            return Ok(loginModel);
        }

        [HttpPost("Refresh-Token")]
        public async Task<IActionResult> RefreshToken(string refreshToken)
        {
            var loginModel = await _tokenService.RefreshTokenAsync(refreshToken);

            if (loginModel is null)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized, "Invalid or expired refresh token"));

            return Ok(loginModel);
        }

        [HttpGet("Email-verefication/{userId}")]
        public async Task<IActionResult> EmailVerfication(string userId, string token)
        {
            AppUser? user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized, "Invalid user"));
            IdentityResult result = await _userManager.ConfirmEmailAsync(user, token);

            if (result.Succeeded) return Ok();

            ApiResponse response = new ApiResponse(StatusCodes.Status400BadRequest, result.Errors.Select(e => e.Description).ToList());

            return BadRequest(response);
        }

        //---

        [HttpGet("request-password-change")]

        public async Task<IActionResult> RequestPasswordChange(string email)
        {
            AppUser? user = await _userManager.FindByEmailAsync(email);

            if (user is null)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized, "Invalid email"));

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            // send via email as encoded url (make duble incoding)

            string encodedToken = Uri.EscapeDataString(Uri.EscapeDataString(token));
            string encodedEmail = Uri.EscapeDataString(email);

            // Replace with your frontend reset-password page URL.
            string baseUrl = $"{_configuration["BaseUrl"]}/reset-password";

            string resetUrl = $"{baseUrl}?email={encodedEmail}&token={encodedToken}";


            return Ok(token);
        }


        [HttpGet("reset-password")]

        public async Task<IActionResult> ResetPassword(string email, string token)
        {
            AppUser? user = await _userManager.FindByEmailAsync(email);

            if (user is null)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized, "Invalid email"));

            string decodedToken = Uri.UnescapeDataString(token);

            IdentityResult result = await _userManager.ResetPasswordAsync(user, decodedToken, "ADMIN@123Admin");

            if (result.Succeeded) return Ok();

            ApiResponse response = new ApiResponse(StatusCodes.Status400BadRequest, result.Errors.Select(e => e.Description).ToList());

            return BadRequest(response);
        }
    }
}
