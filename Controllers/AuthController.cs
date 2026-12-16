using System.Security.Claims;
using BlumbitMktC.Authorization;
using BlumbitMktC.Dto;
using BlumbitMktC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlumbitMktC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        private readonly IAuthService _authService = authService;
    

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto request)
        {
            var response = await _authService.LoginAsync(request);
            return Ok(response);
        }

        [HttpGet("me")]
        public async Task<ActionResult<AuthResponseDto>> Me()
        {   
            var email = User.FindFirstValue(AuthClaims.Email);
            var response = await _authService.GetCurrentUserAsync(email);
            return Ok(response);
        }
    }
}
